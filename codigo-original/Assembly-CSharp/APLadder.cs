using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[AddComponentMenu("Advanced Platformer 2D/Ladder")]
public class APLadder : MonoBehaviour
{
	[Serializable]
	public class Settings
	{
		public float m_maxSpeed = 5f;

		public float m_acceleration = 30f;

		public float m_deceleration = 30f;

		public bool m_canJump = true;

		public Vector2 m_jumpExitPower = new Vector2(4f, 15f);

		public string m_animClimbUp = string.Empty;

		public string m_animClimbDown = string.Empty;
	}

	private enum MoveDir
	{
		undefined,
		up,
		down
	}

	public string m_playerName = "Player";

	public bool m_autoCatch;

	public bool m_canExitRight;

	public bool m_canExitLeft;

	public bool m_canExitDown;

	public bool m_usePlayerSettings = true;

	public Settings m_customSettings;

	private APCharacterController m_player;

	private APCharacterMotor m_motor;

	private BoxCollider2D m_boxCollider;

	private bool m_isControlling;

	private Vector2 m_boxMin;

	private Vector2 m_boxMax;

	private Vector2 m_axisStart;

	private Vector2 m_axisEnd;

	private Vector2 m_axisDir;

	private float m_axisLength;

	private float m_minTimeOnLadder = 0.3f;

	private float m_timeOnLadder;

	private float m_minTimeBetweenCatch = 0.3f;

	private float m_timeForNextCatch;

	private bool m_releaseJump;

	private Vector2 m_heroBoxMin;

	private Vector2 m_heroBoxMax;

	private bool m_heroBoxComputed;

	private bool m_defaultExitDir;

	private MoveDir m_moveDir;

	private void Awake()
	{
		m_boxCollider = GetComponent<BoxCollider2D>();
		Vector2 vector = new Vector2(0f, 0.5f * m_boxCollider.size.y);
		m_axisStart = base.transform.TransformPoint(m_boxCollider.offset - vector);
		m_axisEnd = base.transform.TransformPoint(m_boxCollider.offset + vector);
		m_axisDir = m_axisEnd - m_axisStart;
		m_axisLength = m_axisDir.magnitude;
		m_axisDir /= m_axisLength;
		Vector2 lhs = base.transform.TransformPoint(m_boxCollider.offset - 0.5f * m_boxCollider.size);
		Vector2 rhs = base.transform.TransformPoint(m_boxCollider.offset + 0.5f * m_boxCollider.size);
		m_boxMin = Vector2.Min(lhs, rhs);
		m_boxMax = Vector2.Max(lhs, rhs);
	}

	private void ClearRuntimeValues()
	{
		m_isControlling = false;
		m_timeForNextCatch = 0f;
		m_timeOnLadder = 0f;
		m_releaseJump = false;
		m_heroBoxComputed = false;
		m_defaultExitDir = false;
		m_moveDir = MoveDir.undefined;
	}

	private void Start()
	{
		ClearRuntimeValues();
		GameObject gameObject = GameObject.Find(m_playerName);
		if (gameObject != null)
		{
			m_player = gameObject.GetComponent<APCharacterController>();
			if (m_player != null)
			{
				m_motor = m_player.GetMotor();
				if (m_motor == null)
				{
					Debug.LogWarning("Ladder : player does not have any motor");
				}
			}
			else
			{
				Debug.LogWarning("Ladder : player does not have any CharacterController");
			}
		}
		else
		{
			Debug.LogWarning("Ladder : could not find any game object with name " + m_playerName);
		}
	}

	private void FixedUpdate()
	{
		if (APSettings.m_fixedUpdate)
		{
			UpdateLadder();
		}
	}

	private void Update()
	{
		if (!APSettings.m_fixedUpdate)
		{
			UpdateLadder();
		}
	}

	private void LateUpdate()
	{
		if (!m_isControlling)
		{
			return;
		}
		Settings settings = GetSettings();
		float num = Mathf.Abs(m_motor.m_velocity.y);
		float num2 = ((!(settings.m_maxSpeed > Mathf.Epsilon)) ? 0f : (num / settings.m_maxSpeed));
		m_player.GetAnim().speed = num2;
		MoveDir moveDir = m_moveDir;
		string stateName = settings.m_animClimbUp;
		if (num2 < 0.001f)
		{
			m_player.GetAnim().speed = 0f;
			if (m_moveDir == MoveDir.undefined)
			{
				m_moveDir = MoveDir.up;
			}
		}
		else if (m_motor.m_velocity.y > 0f)
		{
			stateName = settings.m_animClimbUp;
			m_moveDir = MoveDir.up;
		}
		else
		{
			stateName = settings.m_animClimbDown;
			m_moveDir = MoveDir.down;
		}
		if (moveDir != m_moveDir)
		{
			m_player.GetAnim().Play(stateName, 0, 0f);
		}
	}

	private Settings GetSettings()
	{
		if (m_usePlayerSettings && m_player != null)
		{
			return m_player.m_ladder;
		}
		return m_customSettings;
	}

	private void UpdateLadder()
	{
		m_heroBoxComputed = false;
		if (m_player == null || m_motor == null)
		{
			return;
		}
		if (m_isControlling)
		{
			Settings settings = GetSettings();
			float value = m_player.m_inputs.m_axisX.GetValue();
			if (value > 0f)
			{
				m_defaultExitDir = true;
			}
			else if (value < 0f)
			{
				m_defaultExitDir = false;
			}
			if (m_player.m_jump.m_button.IsSpecified())
			{
				bool button = m_player.m_jump.m_button.GetButton();
				m_releaseJump |= !button;
				if (m_releaseJump && button && GetSettings().m_canJump)
				{
					ReleaseControl(bJump: true);
					return;
				}
			}
			m_motor.m_velocity.x = 0f;
			m_motor.m_velocity.y = APInputJoystick.Update(m_motor.m_velocity.y, settings.m_maxSpeed * m_player.m_inputs.m_axisY.GetValue(), bSnap: true, settings.m_acceleration, settings.m_deceleration, Time.deltaTime);
			HandleExit();
			m_motor.Move();
		}
		else
		{
			if (m_timeForNextCatch > 0f)
			{
				m_timeForNextCatch -= Time.deltaTime;
			}
			TryTakecontrol();
		}
	}

	private void HandleExit()
	{
		ComputeHeroBox();
		float num = (m_boxMax.y - m_heroBoxMax.y) / Time.deltaTime;
		if (m_motor.m_velocity.y > num)
		{
			m_motor.m_velocity.y = num;
		}
		float num2 = (m_boxMin.y - m_heroBoxMin.y) / Time.deltaTime;
		if (m_motor.m_velocity.y < num2)
		{
			if (m_canExitDown && m_motor.m_velocity.y < 0f)
			{
				ReleaseControl(bJump: false);
			}
			else
			{
				m_motor.m_velocity.y = num2;
			}
		}
		m_timeOnLadder -= Time.deltaTime;
		if (m_timeOnLadder < 0f)
		{
			float value = m_player.m_inputs.m_axisX.GetValue();
			if (m_canExitLeft && value < -0.5f)
			{
				ReleaseControl(bJump: false);
			}
			else if (m_canExitRight && value > 0.5f)
			{
				ReleaseControl(bJump: false);
			}
		}
	}

	private void ComputeHeroBox()
	{
		if (!m_heroBoxComputed)
		{
			BoxCollider2D boxCollider = m_motor.GetBoxCollider();
			Vector2 lhs = m_player.transform.TransformPoint(boxCollider.offset - 0.5f * boxCollider.size);
			Vector2 rhs = m_player.transform.TransformPoint(boxCollider.offset + 0.5f * boxCollider.size);
			m_heroBoxMin = Vector2.Min(lhs, rhs);
			m_heroBoxMax = Vector2.Max(lhs, rhs);
			m_heroBoxComputed = true;
		}
	}

	private void TryTakecontrol()
	{
		if (!(m_timeForNextCatch > 0f) && !m_player.IsControlled && (m_autoCatch || GetCatchInput()))
		{
			ComputeHeroBox();
			bool flag = m_heroBoxMax.x >= m_boxMin.x && m_heroBoxMax.y >= m_boxMin.y && m_heroBoxMin.x <= m_boxMax.x && m_heroBoxMin.y <= m_boxMax.y;
			if (flag & (m_heroBoxMax.y <= m_boxMax.y && m_heroBoxMin.y >= m_boxMin.y))
			{
				Takecontrol();
			}
		}
	}

	private bool GetCatchInput()
	{
		float value = m_player.m_inputs.m_axisY.GetValue();
		return Mathf.Abs(value) > 0.5f;
	}

	private void Takecontrol()
	{
		if (!m_isControlling)
		{
			m_moveDir = MoveDir.undefined;
			m_timeOnLadder = m_minTimeOnLadder;
			m_isControlling = true;
			m_player.IsControlled = true;
			m_releaseJump = !m_player.m_jump.m_button.IsSpecified() || !m_player.m_jump.m_button.GetButton();
			m_defaultExitDir = m_motor.m_faceRight;
			if (!m_motor.m_faceRight)
			{
				m_motor.Flip();
			}
			Vector2 vector = m_motor.transform.position;
			Vector2 lhs = vector - m_axisStart;
			float value = Vector2.Dot(lhs, m_axisDir);
			Vector2 vector2 = m_axisStart + m_axisDir * Mathf.Clamp(value, 0f, m_axisLength);
			m_motor.m_velocity = (vector2 - vector) / Time.deltaTime;
			m_motor.Move();
			m_player.EventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnLadderCatch(this);
			});
		}
	}

	private void ReleaseControl(bool bJump)
	{
		if (!m_isControlling)
		{
			return;
		}
		m_timeForNextCatch = m_minTimeBetweenCatch;
		m_isControlling = false;
		m_player.IsControlled = false;
		if (bJump)
		{
			float value = m_player.m_inputs.m_axisX.GetValue();
			float num = ((value != 0f) ? Mathf.Sign(value) : ((!m_defaultExitDir) ? (-1f) : 1f));
			m_motor.m_velocity = GetSettings().m_jumpExitPower;
			m_motor.m_velocity.x *= num;
			if ((num > 0f && !m_motor.FaceRight) || (num < 0f && m_motor.FaceRight))
			{
				m_motor.Flip();
			}
		}
		m_player.EventListeners.ForEach(delegate(APCharacterEventListener e)
		{
			e.OnLadderRelease(this);
		});
	}
}

using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[AddComponentMenu("Advanced Platformer 2D/Railings")]
public class APRailings : MonoBehaviour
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

		public string m_animClimbRight = string.Empty;

		public string m_animClimbDown = string.Empty;

		public string m_animClimbLeft = string.Empty;
	}

	private class Box
	{
		public Vector2 m_min;

		public Vector2 m_max;
	}

	private enum MoveDir
	{
		undefined,
		up,
		down,
		right,
		left
	}

	public string m_playerName = "Player";

	public bool m_autoCatch;

	public bool m_canExitRight;

	public bool m_canExitLeft;

	public bool m_canExitDown;

	public bool m_usePlayerSettings = true;

	public Settings m_customSettings;

	private Box[] m_boxes;

	private APCharacterController m_player;

	private APCharacterMotor m_motor;

	private bool m_isControlling;

	private float m_minTimeBetweenCatch = 0.3f;

	private float m_maxMoveTolerance = 0.1f;

	private float m_timeForNextCatch;

	private bool m_releaseJump;

	private Vector2 m_heroBoxMin;

	private Vector2 m_heroBoxMax;

	private bool m_heroBoxComputed;

	private bool m_defaultExitDir;

	private MoveDir m_moveDir;

	private void Awake()
	{
		m_boxes = null;
		BoxCollider2D[] components = GetComponents<BoxCollider2D>();
		if (components.Length > 0)
		{
			m_boxes = new Box[components.Length];
			for (int i = 0; i < components.Length; i++)
			{
				BoxCollider2D boxCollider2D = components[i];
				Vector2 lhs = base.transform.TransformPoint(boxCollider2D.offset - 0.5f * boxCollider2D.size);
				Vector2 rhs = base.transform.TransformPoint(boxCollider2D.offset + 0.5f * boxCollider2D.size);
				Box box = new Box();
				box.m_min = Vector2.Min(lhs, rhs);
				box.m_max = Vector2.Max(lhs, rhs);
				m_boxes[i] = box;
			}
		}
	}

	private void ClearRuntimeValues()
	{
		m_isControlling = false;
		m_timeForNextCatch = 0f;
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
					Debug.LogWarning("Railings : player does not have any motor");
				}
			}
			else
			{
				Debug.LogWarning("Railings : player does not have any CharacterController");
			}
		}
		else
		{
			Debug.LogWarning("Railings : could not find any game object with name " + m_playerName);
		}
	}

	private void FixedUpdate()
	{
		if (APSettings.m_fixedUpdate)
		{
			UpdateRailings();
		}
	}

	private void Update()
	{
		if (!APSettings.m_fixedUpdate)
		{
			UpdateRailings();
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
		float num2 = Mathf.Abs(m_motor.m_velocity.x);
		float num3 = ((!(settings.m_maxSpeed > Mathf.Epsilon)) ? 0f : (Mathf.Max(num, num2) / settings.m_maxSpeed));
		m_player.GetAnim().speed = num3;
		MoveDir moveDir = m_moveDir;
		string stateName = settings.m_animClimbUp;
		if (num3 < 0.001f)
		{
			m_player.GetAnim().speed = 0f;
			if (m_moveDir == MoveDir.undefined)
			{
				m_moveDir = MoveDir.up;
			}
		}
		else if (num2 > num)
		{
			if (m_motor.m_velocity.x > 0f)
			{
				stateName = settings.m_animClimbRight;
				m_moveDir = MoveDir.right;
			}
			else
			{
				stateName = settings.m_animClimbLeft;
				m_moveDir = MoveDir.left;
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
			return m_player.m_railings;
		}
		return m_customSettings;
	}

	private void UpdateRailings()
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
			m_motor.m_velocity.x = APInputJoystick.Update(m_motor.m_velocity.x, settings.m_maxSpeed * m_player.m_inputs.m_axisX.GetValue(), bSnap: true, settings.m_acceleration, settings.m_deceleration, Time.deltaTime);
			m_motor.m_velocity.y = APInputJoystick.Update(m_motor.m_velocity.y, settings.m_maxSpeed * m_player.m_inputs.m_axisY.GetValue(), bSnap: true, settings.m_acceleration, settings.m_deceleration, Time.deltaTime);
			m_motor.m_velocity = Vector2.ClampMagnitude(m_motor.m_velocity, settings.m_maxSpeed);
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
		float num = ComputeMaxMoveUp();
		if (m_motor.m_velocity.y > num)
		{
			m_motor.m_velocity.y = num;
		}
		float num2 = ComputeMaxMoveDown();
		if (m_motor.m_velocity.y < num2)
		{
			if (m_canExitDown && m_motor.m_velocity.y < 0f)
			{
				ReleaseControl(bJump: false);
				return;
			}
			m_motor.m_velocity.y = num2;
		}
		float num3 = ComputeMaxMoveRight();
		if (m_motor.m_velocity.x > num3)
		{
			if (m_canExitRight && m_motor.m_velocity.x > 0f)
			{
				ReleaseControl(bJump: false);
				return;
			}
			m_motor.m_velocity.x = num3;
		}
		float num4 = ComputeMaxMoveLeft();
		if (m_motor.m_velocity.x < num4)
		{
			if (m_canExitLeft && m_motor.m_velocity.x < 0f)
			{
				ReleaseControl(bJump: false);
			}
			else
			{
				m_motor.m_velocity.x = num4;
			}
		}
	}

	private float ComputeMaxMoveUp()
	{
		ComputeHeroBox();
		float num = float.MinValue;
		for (int i = 0; i < m_boxes.Length; i++)
		{
			Box box = m_boxes[i];
			if (m_heroBoxMax.x <= box.m_max.x + m_maxMoveTolerance && m_heroBoxMin.x >= box.m_min.x - m_maxMoveTolerance && m_heroBoxMin.y >= box.m_min.y - m_maxMoveTolerance)
			{
				num = Mathf.Max((box.m_max.y - m_heroBoxMax.y) / Time.deltaTime, num);
			}
		}
		return num;
	}

	private float ComputeMaxMoveDown()
	{
		ComputeHeroBox();
		float num = float.MaxValue;
		for (int i = 0; i < m_boxes.Length; i++)
		{
			Box box = m_boxes[i];
			if (m_heroBoxMax.x <= box.m_max.x + m_maxMoveTolerance && m_heroBoxMin.x >= box.m_min.x - m_maxMoveTolerance && m_heroBoxMax.y <= box.m_max.y + m_maxMoveTolerance)
			{
				num = Mathf.Min((box.m_min.y - m_heroBoxMin.y) / Time.deltaTime, num);
			}
		}
		return num;
	}

	private float ComputeMaxMoveRight()
	{
		ComputeHeroBox();
		float num = float.MinValue;
		for (int i = 0; i < m_boxes.Length; i++)
		{
			Box box = m_boxes[i];
			if (m_heroBoxMax.y <= box.m_max.y + m_maxMoveTolerance && m_heroBoxMin.y >= box.m_min.y - m_maxMoveTolerance && m_heroBoxMin.x >= box.m_min.x - m_maxMoveTolerance)
			{
				num = Mathf.Max((box.m_max.x - m_heroBoxMax.x) / Time.deltaTime, num);
			}
		}
		return num;
	}

	private float ComputeMaxMoveLeft()
	{
		ComputeHeroBox();
		float num = float.MaxValue;
		for (int i = 0; i < m_boxes.Length; i++)
		{
			Box box = m_boxes[i];
			if (m_heroBoxMax.y <= box.m_max.y + m_maxMoveTolerance && m_heroBoxMin.y >= box.m_min.y - m_maxMoveTolerance && m_heroBoxMax.x <= box.m_max.x + m_maxMoveTolerance)
			{
				num = Mathf.Min((box.m_min.x - m_heroBoxMin.x) / Time.deltaTime, num);
			}
		}
		return num;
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
		if (!(m_timeForNextCatch > 0f) && !m_player.IsControlled && (m_autoCatch || GetCatchInput()) && IsInside())
		{
			Takecontrol();
		}
	}

	private bool IsInside()
	{
		ComputeHeroBox();
		for (int i = 0; i < m_boxes.Length; i++)
		{
			Box box = m_boxes[i];
			if (m_heroBoxMax.x <= box.m_max.x && m_heroBoxMax.y <= box.m_max.y && m_heroBoxMin.x >= box.m_min.x && m_heroBoxMin.y >= box.m_min.y)
			{
				return true;
			}
		}
		return false;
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
			m_isControlling = true;
			m_player.IsControlled = true;
			m_releaseJump = !m_player.m_jump.m_button.IsSpecified() || !m_player.m_jump.m_button.GetButton();
			m_defaultExitDir = m_motor.m_faceRight;
			if (!m_motor.m_faceRight)
			{
				m_motor.Flip();
			}
			m_motor.m_velocity = Vector2.zero;
			m_player.EventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnRailingsCatch(this);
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
			e.OnRailingsRelease(this);
		});
	}
}

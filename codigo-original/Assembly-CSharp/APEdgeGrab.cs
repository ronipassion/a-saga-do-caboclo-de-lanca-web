using System;
using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/EdgeGrab")]
public class APEdgeGrab : MonoBehaviour
{
	public enum Direction
	{
		Right,
		Left
	}

	[Serializable]
	public class GrabInAirDesc
	{
		public bool m_enabled;

		public Vector3 m_handle = Vector2.zero;

		public float m_handleRadius = 0.1f;

		public string m_anim;
	}

	[Serializable]
	public class ExitClimbUpDesc
	{
		public bool m_enabled;

		public APInputButton m_button;

		public string m_anim;

		public float m_maxExitInput = 1f;

		public float m_maxExitPower;

		public float m_maxExitPowerAnimTime = 0.5f;
	}

	[Serializable]
	public class GrabFromTopDesc
	{
		public bool m_enabled;

		public Vector3 m_handle = Vector2.zero;

		public float m_handleRadius = 0.1f;

		public APInputButton m_button;

		public string m_anim;
	}

	private enum ExitType
	{
		Inputs,
		Jump,
		ClimbExit
	}

	public Direction m_direction;

	public GrabInAirDesc m_grabInAir;

	public GrabFromTopDesc m_grabFromTop;

	public ExitClimbUpDesc m_exitClimbUp;

	public float m_inputExitFront = 1f;

	public float m_inputExitBack = 1f;

	public float m_inputExitDown = 0.5f;

	public bool m_jumpExit = true;

	public Vector2 m_jumpExitPower = new Vector2(4f, 15f);

	public float m_minGrabTime = 0.1f;

	private APCharacterController m_controlled;

	private float m_grabTime;

	private float m_releaseTime;

	private bool m_isClimbUpExit;

	private CircleCollider2D m_colliderAligned;

	private CircleCollider2D m_colliderFromTop;

	private Vector2 m_curGrabHandle;

	private bool m_bPhysicAnim;

	private Vector2 m_initPhysicAnimPos;

	private float m_curExitPower;

	private void ClearRuntimeValues()
	{
		m_grabTime = Time.time;
		m_releaseTime = 0f;
		m_isClimbUpExit = false;
		m_curGrabHandle = Vector2.zero;
		m_bPhysicAnim = false;
		m_initPhysicAnimPos = Vector2.zero;
		m_curExitPower = 0f;
	}

	private void Awake()
	{
		m_controlled = null;
	}

	private void Start()
	{
		ClearRuntimeValues();
		if (m_grabInAir.m_enabled)
		{
			CreateTrigger(ref m_colliderAligned, m_grabInAir.m_handle, m_grabInAir.m_handleRadius);
		}
		if (m_grabFromTop.m_enabled)
		{
			CreateTrigger(ref m_colliderFromTop, m_grabFromTop.m_handle, m_grabFromTop.m_handleRadius);
		}
	}

	private void CreateTrigger(ref CircleCollider2D collider, Vector3 pos, float radius)
	{
		collider = base.gameObject.AddComponent<CircleCollider2D>();
		collider.isTrigger = true;
		collider.offset = pos;
		collider.radius = radius;
	}

	private void FixedUpdate()
	{
		if (!m_controlled)
		{
			return;
		}
		MatchGrabAnchor();
		if (m_isClimbUpExit)
		{
			float normalizedTime = m_controlled.GetAnim().GetCurrentAnimatorStateInfo(0).normalizedTime;
			if (m_exitClimbUp.m_maxExitPower > 0f && normalizedTime >= m_exitClimbUp.m_maxExitPowerAnimTime)
			{
				float clampedInput = GetClampedInput();
				m_curExitPower += Time.deltaTime * Time.deltaTime * m_exitClimbUp.m_maxExitPower * clampedInput;
			}
			if (normalizedTime >= 1f)
			{
				m_isClimbUpExit = false;
				ReleaseControl(ExitType.ClimbExit);
			}
			return;
		}
		float normalizedTime2 = m_controlled.GetAnim().GetCurrentAnimatorStateInfo(0).normalizedTime;
		if (!(Time.time - m_grabTime < m_minGrabTime) && !(normalizedTime2 < 1f))
		{
			float value = m_controlled.m_inputs.m_axisX.GetValue();
			float value2 = m_controlled.m_inputs.m_axisY.GetValue();
			if (!base.enabled || (m_controlled.IsFacingRight() && value < 0f - m_inputExitBack) || (m_controlled.IsFacingRight() && value > m_inputExitFront) || (!m_controlled.IsFacingRight() && value > m_inputExitBack) || (!m_controlled.IsFacingRight() && value < 0f - m_inputExitFront) || value2 < 0f - m_inputExitDown)
			{
				ReleaseControl(ExitType.Inputs);
			}
			else if (m_jumpExit && m_controlled.m_jump.m_button.GetButtonDown())
			{
				ReleaseControl(ExitType.Jump);
			}
			else if (m_exitClimbUp.m_enabled && m_exitClimbUp.m_button.IsSpecified() && m_exitClimbUp.m_button.GetButton())
			{
				m_isClimbUpExit = true;
				InitPhysAnimation(base.transform.TransformPoint(m_grabInAir.m_handle));
				StartAnimation(m_exitClimbUp.m_anim);
			}
		}
	}

	private void LateUpdate()
	{
		if ((bool)m_controlled && m_bPhysicAnim && (bool)m_controlled.GetPhysicAnim())
		{
			Vector2 vector = m_controlled.GetPhysicAnim().transform.localPosition;
			if (m_direction == Direction.Left)
			{
				vector.x = 0f - vector.x;
			}
			vector.x += m_curExitPower;
			m_curGrabHandle = m_initPhysicAnimPos + vector;
		}
	}

	private void MatchGrabAnchor()
	{
		Vector2 vector = m_curGrabHandle - (Vector2)m_controlled.transform.position;
		if (vector.sqrMagnitude > 0.0001f)
		{
			m_controlled.GetRigidBody().velocity = vector / Time.fixedDeltaTime;
		}
		else
		{
			m_controlled.GetRigidBody().velocity = Vector2.zero;
		}
	}

	public bool TryTakeControl(APCharacterController controlled, Collider2D otherCollider)
	{
		if (base.enabled && !m_controlled)
		{
			if (otherCollider == m_colliderFromTop && m_grabFromTop.m_enabled && m_grabFromTop.m_button.IsSpecified())
			{
				if (m_grabFromTop.m_button.GetButton())
				{
					if (controlled.IsFacingRight() != (m_direction == Direction.Right))
					{
						controlled.GetMotor().Flip();
					}
					StartGrab(controlled, m_grabFromTop.m_anim, m_grabFromTop.m_handle);
					return true;
				}
			}
			else if (otherCollider == m_colliderAligned && m_grabInAir.m_enabled)
			{
				if (Time.time - m_releaseTime < controlled.m_edgeGrab.m_minTimeBetweenEdgeGrabs)
				{
					return false;
				}
				if ((m_direction == Direction.Right && controlled.IsFacingRight()) || (m_direction == Direction.Left && !controlled.IsFacingRight()))
				{
					StartGrab(controlled, m_grabInAir.m_anim, m_grabInAir.m_handle);
					return true;
				}
			}
		}
		return false;
	}

	private void StartGrab(APCharacterController controlled, string sAnim, Vector2 grabHandle)
	{
		ClearRuntimeValues();
		m_controlled = controlled;
		m_controlled.IsControlled = true;
		m_curGrabHandle = base.transform.TransformPoint(grabHandle);
		MatchGrabAnchor();
		m_controlled.GetMotor().m_velocity = Vector2.zero;
		InitPhysAnimation(m_curGrabHandle);
		StartAnimation(sAnim);
		m_controlled.EventListeners.ForEach(delegate(APCharacterEventListener e)
		{
			e.OnEdgeGrabStart(this);
		});
	}

	private void StartAnimation(string sAnim)
	{
		m_controlled.PlayAnim(sAnim, 0f);
	}

	private void InitPhysAnimation(Vector2 refPos)
	{
		if ((bool)m_controlled.GetPhysicAnim())
		{
			m_bPhysicAnim = true;
			m_initPhysicAnimPos = refPos;
		}
	}

	private void ReleaseControl(ExitType EExitType)
	{
		if (!m_controlled)
		{
			return;
		}
		m_bPhysicAnim = false;
		if (EExitType != ExitType.ClimbExit)
		{
			m_releaseTime = Time.time;
		}
		m_controlled.EventListeners.ForEach(delegate(APCharacterEventListener e)
		{
			e.OnEdgeGrabEnd(this);
		});
		m_controlled.IsControlled = false;
		switch (EExitType)
		{
		case ExitType.Jump:
		{
			APCharacterMotor motor = m_controlled.GetMotor();
			motor.m_velocity = m_jumpExitPower;
			float value = m_controlled.m_inputs.m_axisX.GetValue();
			motor.m_velocity.x *= value;
			if ((motor.m_velocity.x > 0f && !motor.FaceRight) || (motor.m_velocity.x < 0f && motor.FaceRight))
			{
				motor.Flip();
			}
			break;
		}
		case ExitType.ClimbExit:
		{
			float clampedInput = GetClampedInput();
			float num = m_controlled.ComputeMaxGroundSpeed();
			m_controlled.GetMotor().m_velocity = Vector2.right * clampedInput * num;
			m_controlled.m_inputs.m_axisX.ResetValue(clampedInput);
			break;
		}
		}
		m_controlled = null;
	}

	private float GetClampedInput()
	{
		float value = m_controlled.m_inputs.m_axisX.GetValue();
		float num = Mathf.Clamp01(m_exitClimbUp.m_maxExitInput);
		return (m_direction != 0) ? Mathf.Max(Mathf.Min(0f, value), 0f - num) : Mathf.Min(Mathf.Max(0f, value), num);
	}
}

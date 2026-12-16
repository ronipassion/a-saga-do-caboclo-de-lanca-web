using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(APCharacterMotor))]
[AddComponentMenu("Advanced Platformer 2D/CharacterController")]
public class APCharacterController : MonoBehaviour
{
	[Serializable]
	public class Inputs
	{
		public APInputJoystick m_axisX = new APInputJoystick("Horizontal", bHorizontal: true);

		public APInputJoystick m_axisY = new APInputJoystick("Vertical", bHorizontal: false);

		public APInputButton m_runButton;
	}

	public enum eAutoMove
	{
		Disabled,
		Right,
		Left
	}

	[Serializable]
	public class Settings
	{
		public bool m_alwaysRun = true;

		public float m_walkSpeed = 5f;

		public float m_runSpeed = 8f;

		public float m_walkSpeedBackward;

		public float m_runSpeedBackward;

		public float m_acceleration = 30f;

		public float m_deceleration = 20f;

		public bool m_stopOnRotate = true;

		public float m_frictionDynamic = 1f;

		public float m_frictionStatic = 1f;

		public bool m_autoRotate = true;

		public float m_gravity = 50f;

		public float m_airPower = 10f;

		public float m_groundFlipMaxSpeed = -1f;

		public float m_airFlipMaxSpeed = -1f;

		public float m_maxAirSpeed = 8f;

		public float m_maxFallSpeed = 20f;

		public bool m_enableCrouch = true;

		public float m_crouchSizePercent = 0.5f;

		public float m_uncrouchMinSpeed;

		public bool m_enableCrouchedRotate = true;

		public eAutoMove m_autoMove;

		public string m_haltAutoMove;

		public float m_edgeSlideFactor;

		public int m_edgeSlideMinRayOut = 2;

		public AnimationCurve m_slopeSpeedMultiplier = new AnimationCurve(new Keyframe(-90f, 1f), new Keyframe(0f, 1f), new Keyframe(45f, 1f), new Keyframe(70f, 1f), new Keyframe(70f, 0f), new Keyframe(90f, 0f));
	}

	[Serializable]
	public class GroundAlign
	{
		public bool m_groundAlign;

		public bool m_jumpAlign;

		public bool m_alignAirMove;

		public bool m_forceInAirVerticalAlign = true;

		public float m_maxAngle = 80f;

		public float m_rotateSpeed = 360f;

		public LayerMask m_oneWayLayer = 0;

		public bool m_oneWayDownJump;

		public APInputButton m_oneWayGroundDownJumpButton;
	}

	[Serializable]
	public class DownSlopeSliding
	{
		public bool m_enabled;

		public float m_slidingPower = 1f;

		public float m_slopeMinAngle = 20f;
	}

	[Serializable]
	public class Advanced
	{
		public float m_groundSnapAngle = 60f;

		public float m_groundSnapMaxHeight = 0.2f;

		public float m_maxVerticalVelForSnap = 0.01f;

		public float m_minTimeBetweenTwoJumps = 0.3f;

		public float m_maxVelDamping = 1f;

		public float m_maxAirVelDamping = 1f;

		public uint m_carryRayIndex;

		public float m_groundAlignDeltaAngleMin = 1f;

		public float m_groundAlignDeltaAngleMax = 60f;

		public float m_groundAlignUpdatePosThreshold = 0.2f;

		public float m_groundAlignPenetrationThreshold = 0.5f;

		public int m_groundAlignUpdateFrame = 2;

		public bool m_debugDraw;
	}

	[Serializable]
	public class Animations
	{
		public string m_stand;

		public string m_run;

		public string m_runBackward;

		public string m_walk;

		public string m_walkBackward;

		public string m_crouch;

		public string m_jump;

		public string m_inAir;

		public string m_inAirDown;

		public string m_wallJump;

		public string m_wallSlide;

		public string m_glide;

		public float m_minAirTime;

		public bool m_walkAnimFromInput = true;

		public bool m_stopOnFrontWall = true;

		public AnimationCurve m_animFromInput = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		public AnimationCurve m_animFromSpeed = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(8f, 1f));
	}

	[Serializable]
	public class SettingsJump
	{
		public bool m_enabled = true;

		public APInputButton m_button;

		public bool m_jumpWithVerticalAxis;

		public float m_minHeight = 3f;

		public float m_maxHeight = 3f;

		public int m_airJumpCount;

		public float m_airJumpHorizontalPower = 8f;
	}

	[Serializable]
	public class SettingsWallJump
	{
		public bool m_enabled;

		public Vector2 m_jumpPower = new Vector2(10f, 8f);

		public float m_horizontalBooster = 5f;

		public float m_timeBeforeJump = 0.1f;

		public float m_timeBeforeFlip = 0.1f;

		public float m_disableAutoRotateTime = 0.3f;

		public int[] m_rayIndexes;
	}

	[Serializable]
	public class SettingsWallSlide
	{
		public bool m_enabled;

		public float m_friction = 8f;

		public float m_minSpeed = 0.1f;

		public float m_minTime;

		public bool m_mustMoveForwardToStick = true;

		public bool m_mustMoveBackwardToUnstick;

		public float m_exitPushTime = 0.5f;

		public int[] m_rayIndexes;
	}

	[Serializable]
	public class SettingsAttacks
	{
		public bool m_enabled;

		public APAttack[] m_attacks;
	}

	[Serializable]
	public class SettingsGlide
	{
		public bool m_enabled;

		public APInputButton m_button;

		public float m_gravityFactor = 0.5f;

		public float m_lateralMoveFactor = 0.5f;

		public float m_maxDuration = 3f;

		public int m_maxCount = 1;

		public float m_minAirTimeBeforeGlide = 0.1f;
	}

	[Serializable]
	public class Shift
	{
		public APInputButton m_button;

		public float m_moveAngle;

		public float m_pauseTime = 0.5f;

		public float m_moveLength = 2f;

		public float m_moveSpeed = 3f;

		public float m_exitSpeed;

		public bool m_inAirOnly = true;

		public bool m_stopOnHit = true;

		public string m_anim;
	}

	[Serializable]
	public class SettingsShift
	{
		public bool m_enabled;

		public int m_maxCountInAir = 1;

		public Shift[] m_shifts;
	}

	[Serializable]
	public class SettingsEdgeGrab
	{
		public bool m_enabled;

		public APUnityLayer m_layer;

		public float m_sensorRadius = 0.1f;

		public float m_minTimeBetweenEdgeGrabs = 0.1f;
	}

	public enum State
	{
		Standard,
		Crouch,
		WallJump,
		WallJumpInAir,
		Attack,
		Glide,
		WallSlide,
		Shift
	}

	private class Fsm : APFsm
	{
		public APCharacterController m_controller;

		public override void OnStateUpdate(APFsmStateEvent eEvent, uint a_oState)
		{
			switch ((State)a_oState)
			{
			case State.Standard:
				m_controller.StateStandard(eEvent);
				break;
			case State.Crouch:
				m_controller.StateCrouch(eEvent);
				break;
			case State.WallJump:
				m_controller.StateWallJump(eEvent);
				break;
			case State.WallJumpInAir:
				m_controller.StateWallJumpInAir(eEvent);
				break;
			case State.Attack:
				m_controller.StateAttack(eEvent);
				break;
			case State.Glide:
				m_controller.StateGlide(eEvent);
				break;
			case State.WallSlide:
				m_controller.StateWallSlide(eEvent);
				break;
			case State.Shift:
				m_controller.StateShift(eEvent);
				break;
			}
		}
	}

	private enum AnimId
	{
		empty,
		stand,
		walk,
		walkBackward,
		run,
		runBackward,
		jump,
		inair
	}

	public GameObject m_physicAnim;

	public Inputs m_inputs;

	public Settings m_basic;

	public DownSlopeSliding m_downSlopeSliding;

	public GroundAlign m_groundAlign;

	public Animations m_animations;

	public SettingsJump m_jump;

	public SettingsWallJump m_wallJump;

	public SettingsWallSlide m_wallSlide;

	public APLadder.Settings m_ladder;

	public APRailings.Settings m_railings;

	public SettingsAttacks m_attacks;

	public SettingsGlide m_glide;

	public SettingsShift m_shift;

	public SettingsEdgeGrab m_edgeGrab;

	public Advanced m_advanced;

	private APCharacterMotor m_motor;

	private Rigidbody2D m_rigidBody;

	private Animator m_anim;

	private Fsm m_fsm = new Fsm();

	private Collider2D[] m_overlapResult = new Collider2D[8];

	private List<APCharacterEventListener> m_eventListeners = new List<APCharacterEventListener>(1);

	private float m_groundSpeed;

	private bool m_isControlled;

	private bool m_onGround;

	private float m_fGroundAngleSigned;

	private float m_speedFactor;

	private bool m_sliding;

	private GameObject m_lastGround;

	private bool m_isInStand;

	private bool m_bForceDefer;

	private AnimId m_curAnimId;

	private float m_lastJumpTime;

	private float m_animAirTime;

	private float m_airTime;

	private int m_airJumpCount;

	private bool m_deferJump;

	private float m_deferJumpMinHeight;

	private float m_deferJumpMaxHeight;

	private float m_jumpMinHeight;

	private float m_jumpMaxHeight;

	private bool m_stopExtraJump;

	private bool m_hasPushedJumpAxis;

	private float m_timePushedJumpAxis;

	private bool m_needReleaseJumpAxis;

	private float m_crouchBoxOriginalSize;

	private float m_crouchBoxOriginalCenter;

	private bool m_needUncrouch;

	private APCarrier m_carrier;

	private bool m_wallJumpFlipDone;

	private bool m_wallJumpAutoRotate;

	private APAttack m_curAttack;

	private int m_curAttackAnimHash;

	private bool m_attackCrouched;

	private bool m_attackNoMove;

	private APAttack.ContextId m_rangedContextId;

	private State m_attackExitState;

	private bool m_bWallSlideStick;

	private float m_wallSlideExitPushTime;

	private int m_glideCount;

	private bool m_deferImpulse;

	private bool m_deferVelocity;

	private Vector2 m_deferImpulsePower;

	private Vector2 m_deferedVelocity;

	private Shift m_curShift;

	private float m_shiftDuration;

	private bool m_shiftLaunched;

	private int m_airShiftCount;

	private Vector3 m_groundAlignLastPos;

	private int m_groundAlignFrameCount;

	private Vector2 m_groundAlignAxis;

	private GameObject m_edgeGrabSensor;

	public bool IsControlled
	{
		get
		{
			return m_isControlled;
		}
		set
		{
			if (m_isControlled != value)
			{
				if (!value)
				{
					ResetController();
				}
				else
				{
					m_rigidBody.velocity = Vector2.zero;
					m_rigidBody.angularVelocity = 0f;
					m_fsm.StopFsm();
				}
			}
			m_isControlled = value;
		}
	}

	public List<APCharacterEventListener> EventListeners => m_eventListeners;

	public APCharacterMotor GetMotor()
	{
		return m_motor;
	}

	public Animator GetAnim()
	{
		return m_anim;
	}

	public Rigidbody2D GetRigidBody()
	{
		return m_rigidBody;
	}

	public float GetGroundSpeed()
	{
		return m_groundSpeed;
	}

	public bool IsCrouched()
	{
		return GetState() == State.Crouch || GetRequestedState() == State.Crouch || IsAttackingCrouched();
	}

	public bool IsShifting()
	{
		return GetState() == State.Shift && m_shiftLaunched;
	}

	public GameObject GetPhysicAnim()
	{
		return m_physicAnim;
	}

	public bool IsCarried()
	{
		return m_onGround && m_carrier != null && m_carrier.enabled;
	}

	public APCarrier GetCarrier()
	{
		return m_carrier;
	}

	public bool IsFacingRight()
	{
		return m_motor.m_faceRight;
	}

	private void Awake()
	{
		m_motor = GetComponent<APCharacterMotor>();
		m_anim = GetComponent<Animator>();
		m_fsm.m_controller = this;
		m_rigidBody = GetComponent<Rigidbody2D>();
		if (m_edgeGrab.m_enabled)
		{
			m_edgeGrabSensor = new GameObject("EdgeGrabSensor");
			m_edgeGrabSensor.layer = m_edgeGrab.m_layer.LayerIndex;
			m_edgeGrabSensor.AddComponent<APEdgeGrabTrigger>().SetCharacter(this);
			CircleCollider2D circleCollider2D = m_edgeGrabSensor.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			circleCollider2D.radius = m_edgeGrab.m_sensorRadius;
			m_edgeGrabSensor.transform.parent = base.transform;
			m_edgeGrabSensor.transform.localPosition = Vector3.zero;
		}
	}

	private void OnDisable()
	{
		m_rigidBody.velocity = Vector2.zero;
		m_rigidBody.angularVelocity = 0f;
		m_fsm.StopFsm();
	}

	private void ClearRuntimeValues()
	{
		m_carrier = null;
		m_isControlled = false;
		m_onGround = false;
		m_isInStand = false;
		m_animAirTime = m_animations.m_minAirTime;
		m_airTime = 0f;
		m_speedFactor = 1f;
		m_lastJumpTime = 0f;
		m_groundAlignAxis = base.transform.up;
		m_crouchBoxOriginalSize = 1f;
		m_crouchBoxOriginalCenter = 0f;
		m_groundAlignLastPos = base.transform.position;
		m_groundAlignFrameCount = 0;
		m_fGroundAngleSigned = 0f;
		m_groundSpeed = 0f;
		m_sliding = false;
		m_curAttack = null;
		m_rangedContextId = APAttack.ContextId.eStand;
		m_attackCrouched = false;
		m_attackNoMove = false;
		m_airJumpCount = 0;
		m_lastGround = null;
		m_deferJump = false;
		m_bForceDefer = true;
		m_deferJumpMinHeight = (m_deferJumpMaxHeight = 0f);
		m_deferImpulse = false;
		m_deferVelocity = false;
		m_deferedVelocity = Vector2.zero;
		m_glideCount = 0;
		m_airShiftCount = 0;
		m_deferImpulsePower = Vector2.zero;
		m_needUncrouch = false;
		m_curShift = null;
		m_curAnimId = AnimId.empty;
		m_bWallSlideStick = false;
		m_wallSlideExitPushTime = 0f;
		m_stopExtraJump = false;
		m_jumpMinHeight = (m_jumpMaxHeight = 0f);
		m_hasPushedJumpAxis = false;
		m_needReleaseJumpAxis = false;
		m_timePushedJumpAxis = 0f;
		m_curAttackAnimHash = 0;
		m_rigidBody.velocity = Vector2.zero;
		m_rigidBody.angularVelocity = 0f;
		SetState(State.Standard);
	}

	private void OnEnable()
	{
		ResetController();
	}

	private void ResetController()
	{
		ClearRuntimeValues();
		m_motor.ClearRuntimeValues();
		m_motor.Move();
		UpdateGroundStatus();
	}

	private void FixedUpdate()
	{
		if (APSettings.m_fixedUpdate)
		{
			UpdateController();
			RefreshInputs(bSet: false);
		}
	}

	private void Update()
	{
		if (APSettings.m_fixedUpdate)
		{
			RefreshInputs(bSet: true);
			return;
		}
		RefreshInputs(bSet: true);
		UpdateController();
		RefreshInputs(bSet: false);
	}

	private void LateUpdate()
	{
		if (!m_isControlled)
		{
			HandleAnimation();
		}
	}

	private void UpdateController()
	{
		if (Time.deltaTime != 0f)
		{
			HandleInputFilter();
			HandleCarry();
			m_bForceDefer = false;
			if (m_deferJump)
			{
				Jump(m_deferJumpMinHeight, m_deferJumpMaxHeight);
				m_deferJump = false;
			}
			if (m_deferImpulse)
			{
				AddImpulse(m_deferImpulsePower);
				m_deferImpulse = false;
				m_deferImpulsePower = Vector2.zero;
			}
			if (m_deferVelocity)
			{
				SetVelocity(m_deferedVelocity);
				m_deferVelocity = false;
				m_deferedVelocity = Vector2.zero;
			}
			if (!IsControlled)
			{
				m_fsm.UpdateFsm(Time.deltaTime);
				m_bForceDefer = true;
				m_motor.Move();
			}
			UpdateGroundStatus();
			if (m_groundAlign.m_groundAlign && m_groundAlignFrameCount > 0)
			{
				m_groundAlignFrameCount--;
			}
		}
	}

	private void RefreshInputs(bool bSet)
	{
		m_jump.m_button.Refresh(bSet);
		m_glide.m_button.Refresh(bSet);
		m_inputs.m_runButton.Refresh(bSet);
		m_groundAlign.m_oneWayGroundDownJumpButton.Refresh(bSet);
		if (bSet)
		{
			bool flag = IsPushingJumpAxis();
			if (m_needReleaseJumpAxis)
			{
				m_needReleaseJumpAxis = flag;
			}
			else if (flag)
			{
				m_hasPushedJumpAxis = true;
				m_timePushedJumpAxis = Time.time;
				m_needReleaseJumpAxis = true;
			}
		}
		else if (Time.time >= m_timePushedJumpAxis + APInputButton.m_downPushDuration)
		{
			m_hasPushedJumpAxis = false;
		}
		if (m_attacks.m_enabled)
		{
			APAttack[] attacks = m_attacks.m_attacks;
			foreach (APAttack aPAttack in attacks)
			{
				aPAttack.m_button.Refresh(bSet, aPAttack.m_autoFire);
			}
		}
		if (m_shift.m_enabled)
		{
			Shift[] shifts = m_shift.m_shifts;
			foreach (Shift shift in shifts)
			{
				shift.m_button.Refresh(bSet);
			}
		}
	}

	private void StateStandard(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eUpdate:
			ApplyGravity();
			HandleCrouch();
			HandleHorizontalMove();
			HandleGlide();
			HandleWallSlide();
			HandleWallJump();
			HandleJump();
			HandleAttack();
			HandleShift();
			HandleAutoRotate();
			if (!IsNewStateRequested())
			{
				HandleStandardAnimation();
			}
			break;
		case APFsmStateEvent.eLeave:
			m_anim.speed = 1f;
			m_curAnimId = AnimId.empty;
			break;
		}
	}

	private void StateGlide(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
			m_glideCount++;
			m_animAirTime = m_animations.m_minAirTime;
			PlayAnim(m_animations.m_glide, 0f);
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnGlideStart();
			});
			break;
		case APFsmStateEvent.eUpdate:
			if (m_fsm.GetFsmStateTime() >= m_glide.m_maxDuration || !m_glide.m_button.GetButton() || m_onGround)
			{
				SetState(State.Standard);
			}
			ApplyGravity();
			HandleHorizontalMove();
			HandleWallSlide();
			HandleWallJump();
			HandleJump();
			HandleAttack();
			HandleShift();
			HandleAutoRotate();
			break;
		case APFsmStateEvent.eLeave:
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnGlideEnd();
			});
			break;
		}
	}

	private void StateWallSlide(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
			m_wallSlideExitPushTime = 0f;
			m_bWallSlideStick = false;
			break;
		case APFsmStateEvent.eUpdate:
		{
			float wallFriction = 0f;
			if (ShouldWallSlide(out wallFriction))
			{
				float fsmStateTime = m_fsm.GetFsmStateTime();
				if (fsmStateTime >= m_wallSlide.m_minTime)
				{
					if (!m_bWallSlideStick)
					{
						m_wallSlideExitPushTime = 0f;
						m_bWallSlideStick = true;
						PlayAnim(m_animations.m_wallSlide, 0f);
						m_eventListeners.ForEach(delegate(APCharacterEventListener e)
						{
							e.OnWallSlideStart();
						});
					}
					float y = ApplyDamping(m_motor.m_velocity.y, wallFriction);
					m_motor.m_velocity.y = y;
				}
			}
			else
			{
				SetState(State.Standard);
			}
			ApplyGravity();
			if (!m_bWallSlideStick)
			{
				HandleHorizontalMove();
			}
			HandleWallJump();
			if (!m_bWallSlideStick)
			{
				HandleAutoRotate();
			}
			break;
		}
		case APFsmStateEvent.eLeave:
			m_bWallSlideStick = false;
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnWallSlideEnd();
			});
			break;
		}
	}

	private void StateCrouch(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
		{
			State previousState = GetPreviousState();
			PlayAnim(m_animations.m_crouch, (previousState != State.Attack) ? 0f : 1f);
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnCrouchStart();
			});
			break;
		}
		case APFsmStateEvent.eUpdate:
			ApplyGravity();
			HandleCrouch();
			HandleHorizontalMove();
			HandleJump();
			HandleAttack();
			if (m_basic.m_enableCrouchedRotate)
			{
				HandleAutoRotate();
			}
			break;
		case APFsmStateEvent.eLeave:
		{
			Vector2 size = new Vector2(m_motor.GetBoxCollider().size.x, m_crouchBoxOriginalSize);
			Vector2 offset = new Vector2(m_motor.GetBoxCollider().offset.x, m_crouchBoxOriginalCenter);
			m_motor.GetBoxCollider().size = size;
			m_motor.GetBoxCollider().offset = offset;
			m_motor.Scale = Vector2.one;
			m_motor.ScaleOffset = Vector2.zero;
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnCrouchEnd();
			});
			break;
		}
		}
	}

	private void StateWallJump(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
			PlayAnim(m_animations.m_wallJump, 0f);
			m_wallJumpAutoRotate = m_basic.m_autoRotate;
			m_airJumpCount = 0;
			m_glideCount = 0;
			m_airShiftCount = 0;
			m_lastJumpTime = Time.time;
			m_jumpMaxHeight = 0f;
			m_jumpMinHeight = 0f;
			m_stopExtraJump = true;
			m_animAirTime = m_animations.m_minAirTime;
			if (m_wallJumpAutoRotate)
			{
				m_basic.m_autoRotate = false;
			}
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnWallJumpStart();
			});
			break;
		case APFsmStateEvent.eUpdate:
			m_motor.m_velocity = Vector2.zero;
			if (m_fsm.GetFsmStateTime() >= m_wallJump.m_timeBeforeJump)
			{
				m_motor.m_velocity.y = m_wallJump.m_jumpPower.y;
				if ((m_motor.FaceRight && m_inputs.m_axisX.GetValue() < 0f) || (!m_motor.FaceRight && m_inputs.m_axisX.GetValue() > 0f))
				{
					m_motor.m_velocity.x = (m_wallJump.m_jumpPower.x + m_wallJump.m_horizontalBooster) * ((!m_motor.FaceRight) ? 1f : (-1f));
				}
				else
				{
					m_motor.m_velocity.x = m_wallJump.m_jumpPower.x * ((!m_motor.FaceRight) ? 1f : (-1f));
				}
				SetState(State.WallJumpInAir);
			}
			break;
		case APFsmStateEvent.eLeave:
			m_basic.m_autoRotate = m_wallJumpAutoRotate;
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnWallJumpEnd();
			});
			break;
		}
	}

	private void StateWallJumpInAir(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
			m_wallJumpAutoRotate = m_basic.m_autoRotate;
			m_wallJumpFlipDone = false;
			if (m_wallJumpAutoRotate)
			{
				m_basic.m_autoRotate = false;
			}
			break;
		case APFsmStateEvent.eUpdate:
		{
			if (m_onGround)
			{
				SetState(State.Standard);
				break;
			}
			bool flag = m_wallJump.m_timeBeforeFlip >= 0f;
			if (!m_wallJumpFlipDone && flag && m_fsm.GetFsmStateTime() >= m_wallJump.m_timeBeforeFlip)
			{
				m_motor.Flip();
				m_wallJumpFlipDone = true;
			}
			if (m_wallJumpAutoRotate && !m_basic.m_autoRotate && m_fsm.GetFsmStateTime() >= m_wallJump.m_disableAutoRotateTime && (m_wallJumpFlipDone || !flag))
			{
				m_basic.m_autoRotate = true;
			}
			if ((!flag || m_wallJumpFlipDone) && (!m_wallJumpAutoRotate || m_basic.m_autoRotate))
			{
				SetState(State.Standard);
			}
			ApplyGravity();
			HandleHorizontalMove();
			HandleAutoRotate();
			break;
		}
		case APFsmStateEvent.eLeave:
			m_basic.m_autoRotate = m_wallJumpAutoRotate;
			break;
		}
	}

	private void HandleAttack()
	{
		if (!m_attacks.m_enabled || (!IsCrouched() && GetState() != 0) || IsNewStateRequested())
		{
			return;
		}
		for (int i = 0; i < m_attacks.m_attacks.Length; i++)
		{
			APAttack aPAttack = m_attacks.m_attacks[i];
			if (aPAttack.m_button.GetButtonDown() && InitAttack(aPAttack))
			{
				SetState(State.Attack);
				break;
			}
		}
	}

	public void LaunchAttack(APAttack attackToLaunch)
	{
		if (InitAttack(attackToLaunch))
		{
			SetState(State.Attack);
		}
	}

	private bool InitAttack(APAttack newAttack)
	{
		APAttack.AttackContext attackContext = null;
		bool flag = IsCrouched();
		if (flag)
		{
			attackContext = newAttack.m_contextCrouched;
			m_rangedContextId = APAttack.ContextId.eCrouched;
		}
		else if (m_onGround)
		{
			if (m_isInStand)
			{
				attackContext = newAttack.m_contextStand;
				m_rangedContextId = APAttack.ContextId.eStand;
			}
			else
			{
				attackContext = newAttack.m_contextRun;
				m_rangedContextId = APAttack.ContextId.eRun;
			}
		}
		else
		{
			attackContext = newAttack.m_contextInAir;
			m_rangedContextId = APAttack.ContextId.eInAir;
		}
		if (!attackContext.m_enabled)
		{
			return false;
		}
		m_attackNoMove = attackContext.m_stopOnGround;
		m_curAttack = newAttack;
		m_attackCrouched = flag;
		if (!string.IsNullOrEmpty(attackContext.m_anim))
		{
			m_curAttackAnimHash = Animator.StringToHash(attackContext.m_anim);
		}
		else
		{
			m_curAttackAnimHash = 0;
		}
		return true;
	}

	private void StateAttack(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
		{
			PlayAnim(m_curAttackAnimHash, 0f);
			APHitZone[] hitZones2 = m_curAttack.m_hitZones;
			foreach (APHitZone aPHitZone2 in hitZones2)
			{
				aPHitZone2.attackHits.Clear();
			}
			if (GetPreviousState() != State.Attack)
			{
				m_attackExitState = GetPreviousState();
			}
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnAttackStart(m_curAttack);
			});
			break;
		}
		case APFsmStateEvent.eUpdate:
		{
			ApplyGravity();
			HandleCrouch();
			HandleHorizontalMove();
			HandleGlide();
			HandleWallJump();
			HandleJump();
			HandleShift();
			HandleAutoRotate();
			APHitZone[] hitZones = m_curAttack.m_hitZones;
			foreach (APHitZone aPHitZone in hitZones)
			{
				if (!aPHitZone.m_active || !aPHitZone.gameObject.activeInHierarchy)
				{
					continue;
				}
				Vector2 point = aPHitZone.transform.position;
				int num = Physics2D.OverlapCircleNonAlloc(point, aPHitZone.m_radius, m_overlapResult, m_motor.m_rayLayer);
				for (int j = 0; j < num; j++)
				{
					Collider2D collider2D = m_overlapResult[j];
					APHitable hitable = collider2D.GetComponent<APHitable>();
					if (hitable != null && !aPHitZone.attackHits.Contains(hitable) && hitable.OnMeleeAttackHit(this, aPHitZone))
					{
						m_eventListeners.ForEach(delegate(APCharacterEventListener e)
						{
							e.OnAttackMeleeHit(m_curAttack, hitable);
						});
						aPHitZone.attackHits.Add(hitable);
					}
				}
			}
			float normalizedTime = m_anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
			if (normalizedTime >= 1f && !IsNewStateRequested())
			{
				if (m_curAttack.m_button.GetButtonDown() && InitAttack(m_curAttack))
				{
					SetState(State.Attack);
				}
				else
				{
					SetState(m_attackExitState);
				}
			}
			break;
		}
		case APFsmStateEvent.eLeave:
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnAttackEnd(m_curAttack);
			});
			break;
		}
	}

	private void FireRangedAttack()
	{
		if (GetState() == State.Attack)
		{
			m_curAttack.FireBullet(this, m_rangedContextId);
		}
	}

	public bool IsAttacking()
	{
		State state = GetState();
		State requestedState = GetRequestedState();
		return state == State.Attack || requestedState == State.Attack;
	}

	public bool IsAttackingStopped()
	{
		return IsAttacking() && m_attackNoMove;
	}

	public bool IsAttackingCrouched()
	{
		return IsAttacking() && m_attackCrouched;
	}

	public void SetState(State newState)
	{
		m_fsm.SetRequestedState((uint)newState);
	}

	public State GetState()
	{
		return (State)m_fsm.GetState();
	}

	public State GetRequestedState()
	{
		return (State)m_fsm.GetRequestedState();
	}

	public State GetPreviousState()
	{
		return (State)m_fsm.GetPreviousState();
	}

	private void ApplyGravity()
	{
		float num = ((GetState() != State.Glide || !(m_motor.m_velocity.y <= 0f)) ? 1f : m_glide.m_gravityFactor);
		if (!m_onGround)
		{
			float num2 = m_basic.m_gravity * Time.deltaTime * num;
			if (m_motor.m_velocity.y > 0f - m_basic.m_maxFallSpeed)
			{
				m_motor.m_velocity.y = Mathf.Max(0f - m_basic.m_maxFallSpeed, m_motor.m_velocity.y - num2);
			}
		}
	}

	private void HandleInputFilter()
	{
		m_inputs.m_axisX.Update(Time.deltaTime);
		m_inputs.m_axisY.Update(Time.deltaTime);
		if (m_basic.m_autoMove != 0)
		{
			bool flag = !string.IsNullOrEmpty(m_basic.m_haltAutoMove) && Input.GetButton(m_basic.m_haltAutoMove);
			m_inputs.m_axisX.SetForcedValue(enabled: true, flag ? 0f : ((m_basic.m_autoMove != eAutoMove.Right) ? (-1f) : 1f));
		}
		else
		{
			m_inputs.m_axisX.SetForcedValue(enabled: false, 0f);
		}
	}

	private void UpdateGroundStatus()
	{
		bool flag = false;
		if (m_motor.TouchGround)
		{
			if (!m_onGround)
			{
				float num = Vector2.Dot(m_motor.m_velocity, m_motor.GetGroundNormal());
				if (num < m_advanced.m_maxVerticalVelForSnap && m_motor.GetDistanceToGround() < 0.01f)
				{
					flag = true;
				}
			}
			else
			{
				Vector2 groundNormalLs = m_motor.GetGroundNormalLs();
				if (m_lastJumpTime == 0f && (m_motor.GetDistanceToGround() < 0.01f || (m_motor.GetDistanceToGround() < m_advanced.m_groundSnapMaxHeight && groundNormalLs.y > Mathf.Cos(m_advanced.m_groundSnapAngle) && m_lastGround == m_motor.GetGroundGameObject())))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_lastGround = m_motor.GetGroundGameObject();
			if (!IsControlled && (GetState() == State.Standard || IsCrouched()))
			{
				base.transform.position -= base.transform.up * m_motor.GetDistanceToGround();
			}
			if (!IsControlled && m_groundAlign.m_groundAlign && m_groundAlignFrameCount <= 0 && (base.transform.position - m_groundAlignLastPos).sqrMagnitude > m_advanced.m_groundAlignUpdatePosThreshold * m_advanced.m_groundAlignUpdatePosThreshold)
			{
				m_groundAlignFrameCount = m_advanced.m_groundAlignUpdateFrame;
				m_groundAlignLastPos = base.transform.position;
				Vector2 vector = Vector2.zero;
				uint num2 = 0u;
				APCharacterMotor.CharacterRay2D[] raysGround = m_motor.m_RaysGround;
				foreach (APCharacterMotor.CharacterRay2D characterRay2D in raysGround)
				{
					if ((bool)characterRay2D.m_hitInfo.m_collider && characterRay2D.m_hitInfo.m_penetration < m_advanced.m_groundAlignPenetrationThreshold)
					{
						vector += characterRay2D.m_hitInfo.m_normal;
						num2++;
					}
				}
				if (num2 != 0)
				{
					vector /= (float)num2;
				}
				else
				{
					vector = m_motor.GetGroundNormal();
				}
				float num3 = Vector2.Angle(m_groundAlignAxis, vector);
				if (num3 >= m_advanced.m_groundAlignDeltaAngleMin && num3 <= m_advanced.m_groundAlignDeltaAngleMax)
				{
					float num4 = Vector2.Angle(Vector2.up, vector);
					if (num4 <= m_groundAlign.m_maxAngle)
					{
						m_groundAlignAxis = vector;
					}
				}
			}
			if (flag != m_onGround)
			{
				if (!IsControlled)
				{
					m_motor.m_velocity.y = 0f;
				}
				m_animAirTime = 0f;
				m_airJumpCount = 0;
				m_lastJumpTime = 0f;
				m_airTime = 0f;
				m_glideCount = 0;
				m_airShiftCount = 0;
			}
		}
		else
		{
			m_lastGround = null;
			m_animAirTime += Time.deltaTime;
			m_airTime += Time.deltaTime;
			if (!IsControlled && m_groundAlign.m_forceInAirVerticalAlign)
			{
				m_groundAlignAxis = Vector2.up;
			}
		}
		if (!IsControlled)
		{
			AlignGroundAxis();
		}
		if (m_onGround == flag)
		{
			return;
		}
		m_onGround = flag;
		if (m_onGround)
		{
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnTouchGround();
			});
		}
		else if (m_lastJumpTime == 0f)
		{
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnLeaveGround();
			});
		}
	}

	private void AlignGroundAxis()
	{
		float num = Vector2.Angle(base.transform.up, m_groundAlignAxis);
		float num2 = 1f;
		if (Vector3.Cross(base.transform.up, m_groundAlignAxis).z < 0f)
		{
			num2 = -1f;
		}
		m_rigidBody.angularVelocity = num2 * Mathf.Min(num / Time.deltaTime, m_groundAlign.m_rotateSpeed);
	}

	private void HandleAutoRotate()
	{
		if (!m_basic.m_autoRotate)
		{
			return;
		}
		float num = ((!m_onGround) ? m_basic.m_airFlipMaxSpeed : m_basic.m_groundFlipMaxSpeed);
		if (num >= 0f)
		{
			float num2 = num + 0.001f;
			float num3 = Vector2.Dot(m_motor.m_velocity, base.transform.right);
			if ((m_motor.FaceRight && num3 > num2) || (!m_motor.FaceRight && num3 < 0f - num2))
			{
				return;
			}
		}
		if (m_inputs.m_axisX.GetValue() > 0f && !m_motor.FaceRight)
		{
			m_motor.Flip();
		}
		else if (m_inputs.m_axisX.GetValue() < 0f && m_motor.FaceRight)
		{
			m_motor.Flip();
		}
	}

	private bool GetInputRunning()
	{
		return m_basic.m_alwaysRun || (m_inputs.m_runButton.IsSpecified() && m_inputs.m_runButton.GetButton());
	}

	public float ComputeMaxSpeed()
	{
		if (!m_onGround)
		{
			return m_basic.m_maxAirSpeed;
		}
		return ComputeMaxGroundSpeed();
	}

	public float ComputeMaxGroundSpeed()
	{
		if (GetInputRunning())
		{
			return (m_basic.m_autoRotate || !IsMovingBackward() || !(m_basic.m_runSpeedBackward > 0f)) ? m_basic.m_runSpeed : m_basic.m_runSpeedBackward;
		}
		return (m_basic.m_autoRotate || !IsMovingBackward() || !(m_basic.m_walkSpeedBackward > 0f)) ? m_basic.m_walkSpeed : m_basic.m_walkSpeedBackward;
	}

	private void HandleHorizontalMove()
	{
		m_sliding = false;
		float num = ComputeMaxSpeed();
		float num2 = Mathf.Abs(m_inputs.m_axisX.GetValue());
		float num3 = ((m_inputs.m_axisX.GetValue() != 0f) ? Mathf.Sign(m_inputs.m_axisX.GetValue()) : ((!m_motor.FaceRight) ? (-1f) : 1f));
		m_speedFactor = 1f;
		bool flag = false;
		if (m_onGround)
		{
			float num4 = 57.29578f * Mathf.Acos(m_motor.GetGroundNormal().y);
			m_fGroundAngleSigned = ((num3 == Mathf.Sign(m_motor.GetGroundNormal().x)) ? (0f - num4) : num4);
			if (m_downSlopeSliding.m_enabled && GetState() == State.Standard && num2 == 0f && num4 >= m_downSlopeSliding.m_slopeMinAngle)
			{
				num3 = Mathf.Sign(m_motor.GetGroundNormal().x);
				num2 = m_downSlopeSliding.m_slidingPower;
				m_sliding = true;
				flag = true;
				m_motor.m_velocity.x = ((!(num3 > 0f)) ? Mathf.Min(0f, m_motor.m_velocity.x) : Mathf.Max(0f, m_motor.m_velocity.x));
			}
			else
			{
				m_speedFactor = Mathf.Clamp01(m_basic.m_slopeSpeedMultiplier.Evaluate(m_fGroundAngleSigned));
			}
		}
		if (m_onGround && GetState() == State.Standard && !flag && m_basic.m_edgeSlideFactor > num2)
		{
			float num5 = HandleEdgeSlide();
			if (num5 != 0f && num5 == num3)
			{
				num2 = Mathf.Min(m_basic.m_edgeSlideFactor, 1f);
				m_inputs.m_axisX.SetForcedValue(enabled: true, num2 * num3);
			}
		}
		Vector2 vector = new Vector2(num3, 0f);
		float num6 = num2 * num * m_speedFactor;
		bool flag2 = IsCrouched();
		bool flag3 = IsAttackingStopped();
		if (m_onGround)
		{
			float f = Vector2.Dot(vector, m_motor.GetGroundNormal());
			if (Mathf.Abs(f) > float.Epsilon)
			{
				Vector3 rhs = Vector3.Cross(vector, m_motor.GetGroundNormal());
				vector = Vector3.Cross(m_motor.GetGroundNormal(), rhs);
				vector.Normalize();
			}
			if (!flag && (flag2 || flag3))
			{
				num6 = 0f;
			}
		}
		else if (m_groundAlign.m_alignAirMove)
		{
			vector = base.transform.TransformDirection(vector);
		}
		if (m_onGround)
		{
			ComputeFrictions(out var fDynFriction, out var fStaticFriction);
			bool flag4 = !flag2 && !flag3 && num2 > 0f;
			if ((flag4 && fDynFriction < 1f) || (!flag4 && fStaticFriction < 1f))
			{
				m_sliding = true;
			}
			float num7 = Vector2.Dot(m_motor.m_velocity, vector);
			float fValue = num7;
			if (m_sliding && !flag)
			{
				if (flag4)
				{
					float num8 = num - num7;
					if (num8 > 0f)
					{
						fValue = num7 + Mathf.Min(num8, num2 * fDynFriction * Time.deltaTime * 20f);
					}
				}
				else
				{
					fValue = ApplyDamping(num7, fStaticFriction * 5f);
				}
			}
			else
			{
				float fDecel = ((flag || (!flag2 && !flag3)) ? m_basic.m_deceleration : (m_basic.m_deceleration * 2f));
				fValue = APInputJoystick.Update(num7, num6, m_basic.m_stopOnRotate, m_basic.m_acceleration, fDecel, Time.deltaTime);
			}
			if (m_needUncrouch && Mathf.Abs(fValue) < m_basic.m_uncrouchMinSpeed)
			{
				fValue = m_basic.m_uncrouchMinSpeed;
				m_needUncrouch = false;
			}
			ClampValueWithDamping(ref fValue, m_advanced.m_maxVelDamping, 0f - num, num);
			m_motor.m_velocity = vector * fValue;
			m_groundSpeed = m_motor.m_velocity.magnitude;
		}
		else
		{
			float num9 = Vector2.Dot(m_motor.m_velocity, vector);
			float value = num6 - num9;
			float num10 = m_basic.m_airPower * Time.deltaTime * ((GetState() != State.Glide) ? 1f : m_glide.m_lateralMoveFactor);
			value = Mathf.Clamp(value, 0f - num10, num10);
			m_motor.m_velocity += vector * value;
			ClampValueWithDamping(ref m_motor.m_velocity.x, m_advanced.m_maxAirVelDamping, 0f - m_basic.m_maxAirSpeed, m_basic.m_maxAirSpeed);
			ClampValueWithDamping(ref m_motor.m_velocity.y, m_advanced.m_maxAirVelDamping, 0f - m_basic.m_maxFallSpeed, float.MaxValue);
			m_groundSpeed = 0f;
		}
	}

	private void ComputeFrictions(out float fDynFriction, out float fStaticFriction)
	{
		fDynFriction = 0f;
		fStaticFriction = 0f;
		bool flag = false;
		for (int i = 0; i < m_motor.m_RaysGround.Length; i++)
		{
			if ((bool)m_motor.m_RaysGround[i].m_hitInfo.m_collider)
			{
				APMaterial material = m_motor.m_RaysGround[i].m_hitInfo.m_material;
				if (material != null && material.m_overrideFriction)
				{
					flag = true;
					fDynFriction = Mathf.Max(fDynFriction, material.m_dynFriction);
					fStaticFriction = Mathf.Max(fStaticFriction, material.m_staticFriction);
				}
			}
		}
		if (!flag)
		{
			fDynFriction = m_basic.m_frictionDynamic;
			fStaticFriction = m_basic.m_frictionStatic;
		}
	}

	private void ClampValueWithDamping(ref float fValue, float fDamping, float fMin, float fMax)
	{
		if (fValue > fMax)
		{
			fValue = Mathf.Max(fMax, ApplyDamping(fValue, fDamping));
		}
		else if (fValue < fMin)
		{
			fValue = Mathf.Min(fMin, ApplyDamping(fValue, fDamping));
		}
	}

	private float ApplyDamping(float fValue, float fDampingValue)
	{
		float num = Mathf.Exp((0f - fDampingValue) * Time.deltaTime);
		return fValue * num;
	}

	private void HandleCarry()
	{
		m_carrier = null;
		if (!m_onGround)
		{
			return;
		}
		for (int i = 0; i < m_motor.m_RaysGround.Length; i++)
		{
			if ((bool)m_motor.m_RaysGround[i].m_hitInfo.m_collider)
			{
				APCarrier component = m_motor.m_RaysGround[i].m_hitInfo.m_collider.GetComponent<APCarrier>();
				if (component != null && (m_carrier == null || i == m_advanced.m_carryRayIndex))
				{
					m_carrier = component;
				}
			}
		}
	}

	private void HandleGlide()
	{
		if (m_glide.m_enabled && !IsNewStateRequested() && !m_onGround && ((m_glideCount != 0) ? m_glide.m_button.GetButtonDown() : m_glide.m_button.GetButton()) && m_glideCount < m_glide.m_maxCount && m_airTime >= m_glide.m_minAirTimeBeforeGlide)
		{
			SetState(State.Glide);
		}
	}

	private void HandleJump()
	{
		if (m_groundAlign.m_oneWayDownJump && m_groundAlign.m_oneWayGroundDownJumpButton.GetButtonDown() && GetMotor().IgnoreOnOneWayGround())
		{
			Uncrouch();
		}
		else if (m_jump.m_enabled && HasPushedJump() && Time.time - m_lastJumpTime > m_advanced.m_minTimeBetweenTwoJumps && (m_onGround || m_jump.m_airJumpCount > m_airJumpCount) && (!IsCrouched() || CanUncrouch()))
		{
			if (!m_onGround)
			{
				m_airJumpCount++;
			}
			Uncrouch();
			Jump(m_jump.m_minHeight, m_jump.m_maxHeight);
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnJump();
			});
		}
		else
		{
			if (!(m_lastJumpTime > 0f) || m_stopExtraJump)
			{
				return;
			}
			m_stopExtraJump = !IsPushingJump() || m_motor.TouchHead || m_onGround;
			if (!m_stopExtraJump)
			{
				float num = ComputeJumpVerticalSpeed(m_jumpMinHeight);
				if (num > Mathf.Epsilon && Time.time < m_lastJumpTime + (m_jumpMaxHeight - m_jumpMinHeight) / num)
				{
					m_motor.m_velocity += Vector2.up * m_basic.m_gravity * Time.deltaTime;
				}
			}
		}
	}

	private bool IsPushingJumpAxis()
	{
		return m_inputs.m_axisY.GetValue() > 0.1f;
	}

	private bool IsPushingJump()
	{
		return m_jump.m_button.GetButton() || (m_jump.m_jumpWithVerticalAxis && IsPushingJumpAxis());
	}

	private bool HasPushedJump()
	{
		return m_jump.m_button.GetButtonDown() || (m_jump.m_jumpWithVerticalAxis && m_hasPushedJumpAxis);
	}

	public void AddImpulse(Vector2 impulse)
	{
		if (m_bForceDefer)
		{
			m_deferImpulse = true;
			m_deferImpulsePower += impulse;
		}
		else
		{
			LeaveAnyState();
			m_onGround = false;
			m_motor.m_velocity += impulse;
		}
	}

	public void SetVelocity(Vector2 velocity)
	{
		if (m_bForceDefer)
		{
			m_deferVelocity = true;
			m_deferedVelocity = velocity;
		}
		else
		{
			LeaveAnyState();
			m_onGround = false;
			m_motor.m_velocity = velocity;
		}
	}

	public Vector2 GetVelocity()
	{
		return m_motor.m_velocity;
	}

	public void Jump(float fMinHeight, float fMaxHeight)
	{
		if (m_bForceDefer)
		{
			m_deferJump = true;
			m_deferJumpMinHeight = fMinHeight;
			m_deferJumpMaxHeight = fMaxHeight;
			return;
		}
		m_lastJumpTime = Time.time;
		m_animAirTime = m_animations.m_minAirTime;
		m_jumpMinHeight = fMinHeight;
		m_jumpMaxHeight = fMaxHeight;
		m_stopExtraJump = false;
		float num = ComputeJumpVerticalSpeed(m_jumpMinHeight);
		if (m_groundAlign.m_jumpAlign && m_onGround)
		{
			float num2 = Vector2.Dot(m_motor.GetGroundNormal(), m_motor.m_velocity);
			m_motor.m_velocity += m_motor.GetGroundNormal() * (num - num2);
		}
		else
		{
			m_motor.m_velocity.y = num;
		}
		if (IsCarried())
		{
			m_motor.m_velocity.x += m_carrier.ComputeVelocityAt(base.transform.position).x;
		}
		if (!m_onGround && Mathf.Abs(m_inputs.m_axisX.GetValue()) > 0f)
		{
			m_motor.m_velocity.x = ((!IsFacingRight()) ? Mathf.Min(0f - m_jump.m_airJumpHorizontalPower, m_motor.m_velocity.x) : Mathf.Max(m_jump.m_airJumpHorizontalPower, m_motor.m_velocity.x));
		}
		PlayAnim((!string.IsNullOrEmpty(m_animations.m_jump)) ? m_animations.m_jump : m_animations.m_inAir, 0f);
		m_curAnimId = AnimId.jump;
		LeaveAnyState();
		m_onGround = false;
	}

	public void LeaveAnyState()
	{
		if (GetState() == State.Standard || (IsNewStateRequested() && GetRequestedState() == State.Standard))
		{
			return;
		}
		if (IsCrouched())
		{
			if (CanUncrouch())
			{
				Uncrouch();
			}
		}
		else
		{
			SetState(State.Standard);
		}
	}

	private void HandleWallJump()
	{
		if (!m_jump.m_button.IsSpecified() || !HasPushedJump() || IsCrouched() || m_onGround || IsNewStateRequested())
		{
			return;
		}
		bool flag = false;
		uint num = 0u;
		APMaterial.BoolValue boolValue = APMaterial.BoolValue.Default;
		for (int i = 0; i < m_motor.m_RaysFront.Length; i++)
		{
			bool flag2 = m_wallJump.m_rayIndexes.Length == 0;
			for (int j = 0; j < m_wallJump.m_rayIndexes.Length; j++)
			{
				if (m_wallJump.m_rayIndexes[j] == i)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2 || !m_motor.m_RaysFront[i].m_hitInfo.m_collider)
			{
				continue;
			}
			num++;
			APMaterial material = m_motor.m_RaysFront[i].m_hitInfo.m_material;
			if (material != null)
			{
				if (material.m_wallJump == APMaterial.BoolValue.True)
				{
					boolValue = APMaterial.BoolValue.True;
				}
				else if (material.m_wallJump == APMaterial.BoolValue.False && boolValue != APMaterial.BoolValue.True)
				{
					boolValue = APMaterial.BoolValue.False;
				}
			}
		}
		if (!((m_wallJump.m_rayIndexes.Length != 0) ? (num == m_wallJump.m_rayIndexes.Length) : (num == m_motor.m_RaysFront.Length)))
		{
			return;
		}
		switch (boolValue)
		{
		default:
			if (!m_wallJump.m_enabled)
			{
				break;
			}
			goto case APMaterial.BoolValue.True;
		case APMaterial.BoolValue.True:
			if (Time.time - m_lastJumpTime > m_advanced.m_minTimeBetweenTwoJumps)
			{
				SetState(State.WallJump);
			}
			break;
		case APMaterial.BoolValue.False:
			break;
		}
	}

	private void HandleWallSlide()
	{
		if (!IsNewStateRequested() && ShouldWallSlide(out var _))
		{
			SetState(State.WallSlide);
		}
	}

	private bool ShouldWallSlide(out float wallFriction)
	{
		wallFriction = 0f;
		if (IsCrouched() || m_onGround || (!m_bWallSlideStick && m_motor.m_velocity.y > 0f - m_wallSlide.m_minSpeed))
		{
			return false;
		}
		bool flag = IsMovingForward();
		bool flag2 = IsMovingBackward();
		if (!m_bWallSlideStick && m_wallSlide.m_mustMoveForwardToStick && !flag)
		{
			return false;
		}
		bool flag3 = false;
		uint num = 0u;
		bool flag4 = false;
		APMaterial.BoolValue boolValue = APMaterial.BoolValue.Default;
		float num2 = 0f;
		for (int i = 0; i < m_motor.m_RaysFront.Length; i++)
		{
			bool flag5 = m_wallSlide.m_rayIndexes.Length == 0;
			int[] rayIndexes = m_wallSlide.m_rayIndexes;
			foreach (int num3 in rayIndexes)
			{
				if (num3 == i)
				{
					flag5 = true;
					break;
				}
			}
			if (!flag5 || !m_motor.m_RaysFront[i].m_hitInfo.m_collider)
			{
				continue;
			}
			num++;
			APMaterial material = m_motor.m_RaysFront[i].m_hitInfo.m_material;
			if (material != null)
			{
				if (material.m_wallFriction.m_override)
				{
					flag4 = true;
					num2 = Mathf.Max(num2, material.m_wallFriction.m_value);
				}
				if (material.m_wallSlide == APMaterial.BoolValue.True)
				{
					boolValue = APMaterial.BoolValue.True;
				}
				else if (material.m_wallSlide == APMaterial.BoolValue.False && boolValue != APMaterial.BoolValue.True)
				{
					boolValue = APMaterial.BoolValue.False;
				}
			}
		}
		flag3 = ((m_wallSlide.m_rayIndexes.Length != 0) ? (num == m_wallSlide.m_rayIndexes.Length) : (num == m_motor.m_RaysFront.Length));
		flag3 &= boolValue switch
		{
			APMaterial.BoolValue.True => true, 
			APMaterial.BoolValue.False => false, 
			_ => m_wallSlide.m_enabled, 
		};
		wallFriction = ((!flag4) ? m_wallSlide.m_friction : num2);
		if (flag3 && m_bWallSlideStick)
		{
			if ((m_wallSlide.m_mustMoveBackwardToUnstick && flag2) || (!m_wallSlide.m_mustMoveBackwardToUnstick && !flag && m_wallSlide.m_mustMoveForwardToStick))
			{
				m_wallSlideExitPushTime += Time.deltaTime;
				if (m_wallSlideExitPushTime >= m_wallSlide.m_exitPushTime)
				{
					return false;
				}
			}
			else
			{
				m_wallSlideExitPushTime = 0f;
			}
		}
		return flag3;
	}

	private bool GetInputCrouch()
	{
		return m_basic.m_enableCrouch && m_inputs.m_axisY.GetValue() < -0.5f;
	}

	private void HandleCrouch()
	{
		if (IsNewStateRequested() || string.IsNullOrEmpty(m_animations.m_crouch))
		{
			return;
		}
		m_needUncrouch = false;
		bool flag = IsCrouched();
		bool inputCrouch = GetInputCrouch();
		if (!flag && m_onGround && inputCrouch)
		{
			Crouch();
		}
		else if (flag && !inputCrouch)
		{
			if (CanUncrouch())
			{
				Uncrouch();
			}
			else
			{
				m_needUncrouch = true;
			}
		}
	}

	private bool CanUncrouch()
	{
		Vector2 vector = new Vector2(m_motor.GetBoxCollider().size.x, m_crouchBoxOriginalSize);
		Vector2 vector2 = new Vector2(m_motor.GetBoxCollider().offset.x, m_crouchBoxOriginalCenter);
		float num = 0.75f;
		float y = (vector2 + 0.5f * vector * m_motor.m_autoBuilder.m_rayYBoxScale.y).y;
		Vector2 vector3 = m_motor.GetBoxCollider().offset + Vector2.Scale(m_motor.GetBoxCollider().size * num, new Vector2(-0.5f, 0.5f));
		Vector2 vector4 = new Vector2(vector3.x + m_motor.GetBoxCollider().size.x * num, y);
		vector3 = base.transform.TransformPoint(vector3);
		vector4 = base.transform.TransformPoint(vector4);
		if (m_advanced.m_debugDraw)
		{
			Debug.DrawLine(vector3, new Vector2(vector3.x, vector4.y), Color.red);
			Debug.DrawLine(new Vector2(vector3.x, vector4.y), vector4, Color.red);
			Debug.DrawLine(vector4, new Vector2(vector4.x, vector3.y), Color.red);
			Debug.DrawLine(new Vector2(vector4.x, vector3.y), vector3, Color.red);
		}
		int num2 = Physics2D.OverlapAreaNonAlloc(vector3, vector4, m_overlapResult, m_motor.m_rayLayer);
		for (int i = 0; i < num2; i++)
		{
			if (!(m_overlapResult[i] == GetComponent<Collider2D>()) && !m_overlapResult[i].isTrigger && !m_motor.IsIgnoredCollider(m_overlapResult[i]) && !m_motor.IsOneWayGround(m_overlapResult[i]))
			{
				return false;
			}
		}
		return true;
	}

	private void Crouch()
	{
		if (!IsCrouched())
		{
			Vector2 size = m_motor.GetBoxCollider().size;
			Vector2 offset = m_motor.GetBoxCollider().offset;
			m_crouchBoxOriginalSize = size.y;
			m_crouchBoxOriginalCenter = offset.y;
			Vector2 size2 = new Vector2(size.x, size.y * m_basic.m_crouchSizePercent);
			m_motor.GetBoxCollider().size = size2;
			Vector2 offset2 = offset;
			float num = offset.y - size.y * 0.5f;
			offset2.y -= num;
			offset2.y *= m_basic.m_crouchSizePercent;
			offset2.y += num;
			m_motor.GetBoxCollider().offset = offset2;
			m_motor.Scale = new Vector2(1f, m_basic.m_crouchSizePercent);
			m_motor.ScaleOffset = new Vector2(0f, num);
			SetState(State.Crouch);
		}
	}

	private void Uncrouch()
	{
		if (IsCrouched())
		{
			SetState(State.Standard);
		}
	}

	private float ComputeJumpVerticalSpeed(float targetJumpHeight)
	{
		return Mathf.Sqrt(2f * targetJumpHeight * m_basic.m_gravity);
	}

	private void HandleShift()
	{
		if (!m_shift.m_enabled || IsNewStateRequested() || (!m_onGround && m_airShiftCount >= m_shift.m_maxCountInAir))
		{
			return;
		}
		Shift[] shifts = m_shift.m_shifts;
		foreach (Shift shift in shifts)
		{
			if (shift.m_button.GetButtonDown() && (!shift.m_inAirOnly || !m_onGround))
			{
				m_curShift = shift;
				SetState(State.Shift);
				break;
			}
		}
	}

	private void StateShift(APFsmStateEvent eEvent)
	{
		switch (eEvent)
		{
		case APFsmStateEvent.eEnter:
			if (!m_onGround)
			{
				m_airShiftCount++;
			}
			m_motor.m_velocity = Vector2.zero;
			m_shiftLaunched = false;
			m_shiftDuration = ((!(m_curShift.m_moveSpeed > Mathf.Epsilon)) ? 0f : (m_curShift.m_pauseTime + m_curShift.m_moveLength / m_curShift.m_moveSpeed));
			PlayAnim(m_curShift.m_anim, 0f);
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnShiftStart();
			});
			break;
		case APFsmStateEvent.eUpdate:
			if (!m_shiftLaunched && m_fsm.GetFsmStateTime() >= m_curShift.m_pauseTime)
			{
				m_shiftLaunched = true;
			}
			if (m_shiftLaunched)
			{
				float f = -(float)Math.PI / 180f * m_curShift.m_moveAngle;
				Vector2 vector = new Vector2(Mathf.Cos(f), 0f - Mathf.Sin(f));
				if ((IsFacingRight() && vector.x < 0f) || (!IsFacingRight() && vector.x > 0f))
				{
					vector.x = 0f - vector.x;
				}
				vector = base.transform.TransformDirection(vector);
				m_motor.m_velocity = vector * m_curShift.m_moveSpeed;
				bool flag = false;
				if (m_curShift.m_stopOnHit)
				{
					flag = CheckOppositeHit(m_motor.m_RaysBack) || CheckOppositeHit(m_motor.m_RaysFront) || CheckOppositeHit(m_motor.m_RaysGround) || CheckOppositeHit(m_motor.m_RaysUp);
				}
				if (m_fsm.GetFsmStateTime() >= m_shiftDuration + m_curShift.m_pauseTime || flag)
				{
					m_motor.m_velocity = vector * m_curShift.m_exitSpeed;
					SetState(State.Standard);
				}
			}
			break;
		case APFsmStateEvent.eLeave:
			m_eventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnShiftEnd();
			});
			break;
		}
	}

	private bool CheckOppositeHit(APCharacterMotor.CharacterRay2D[] rays)
	{
		foreach (APCharacterMotor.CharacterRay2D characterRay2D in rays)
		{
			if ((bool)characterRay2D.m_hitInfo.m_collider && characterRay2D.m_hitInfo.m_penetration < 0.01f && Vector2.Dot(characterRay2D.m_hitInfo.m_normal, m_motor.m_velocity) < 0f)
			{
				return true;
			}
		}
		return false;
	}

	private float HandleEdgeSlide()
	{
		if (m_basic.m_edgeSlideMinRayOut > 0)
		{
			APCharacterMotor motor = GetMotor();
			GameObject groundGameObject = m_motor.GetGroundGameObject();
			int num = 0;
			float num2 = 0f;
			Vector2 vector = Vector2.zero;
			APCharacterMotor.CharacterRay2D[] raysGround = motor.m_RaysGround;
			foreach (APCharacterMotor.CharacterRay2D characterRay2D in raysGround)
			{
				if (characterRay2D.m_hitInfo.m_collider == null || characterRay2D.m_hitInfo.m_collider.gameObject != groundGameObject)
				{
					num++;
					Vector2 vector2 = motor.GetRayPositionWs(characterRay2D) - (Vector2)base.transform.position;
					vector2.y = 0f;
					float sqrMagnitude = vector2.sqrMagnitude;
					if (sqrMagnitude > num2 + Mathf.Epsilon)
					{
						num2 = sqrMagnitude;
						vector = vector2;
					}
				}
			}
			if (num >= m_basic.m_edgeSlideMinRayOut)
			{
				return Mathf.Sign(vector.x);
			}
		}
		return 0f;
	}

	private bool IsTouchingFrontWall()
	{
		APCharacterMotor.CharacterRay2D[] raysFront = GetMotor().m_RaysFront;
		foreach (APCharacterMotor.CharacterRay2D characterRay2D in raysFront)
		{
			if (characterRay2D.m_hitInfo.m_collider != null && characterRay2D.m_hitInfo.m_penetration < 0.01f && characterRay2D.m_hitInfo.m_normal.y < 0.1f)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsMovingForward()
	{
		return (m_inputs.m_axisX.GetValue() > 0.5f && m_motor.m_faceRight) || (m_inputs.m_axisX.GetValue() < -0.5f && !m_motor.m_faceRight);
	}

	public bool IsMovingBackward()
	{
		return (m_inputs.m_axisX.GetValue() > 0.5f && !m_motor.m_faceRight) || (m_inputs.m_axisX.GetValue() < -0.5f && m_motor.m_faceRight);
	}

	private void HandleAnimation()
	{
		m_anim.SetFloat("VerticalSpeed", Vector2.Dot(m_motor.m_velocity, base.transform.up));
		m_anim.SetBool("OnGround", m_onGround);
		m_anim.SetFloat("GroundSpeed", m_groundSpeed);
		m_anim.SetFloat("GroundAngleSigned", m_fGroundAngleSigned);
		m_anim.SetInteger("State", (int)GetState());
	}

	private void HandleStandardAnimation()
	{
		m_isInStand = false;
		if (m_onGround || m_animAirTime < m_animations.m_minAirTime)
		{
			bool flag = m_animations.m_stopOnFrontWall && IsTouchingFrontWall();
			float time = Mathf.Abs(m_inputs.m_axisX.GetSmoothValue());
			if (m_animations.m_walkAnimFromInput)
			{
				float num = m_animations.m_animFromInput.Evaluate(time);
				if (num < 0.001f || flag)
				{
					if (m_curAnimId != AnimId.stand)
					{
						m_curAnimId = AnimId.stand;
						m_anim.speed = 1f;
						PlayAnim(m_animations.m_stand);
					}
					m_isInStand = true;
					return;
				}
				bool inputRunning = GetInputRunning();
				if (inputRunning)
				{
					if (!m_basic.m_autoRotate && IsMovingBackward())
					{
						if (m_curAnimId != AnimId.runBackward)
						{
							PlayAnim(m_animations.m_runBackward);
							m_curAnimId = AnimId.runBackward;
						}
					}
					else if (m_curAnimId != AnimId.run)
					{
						PlayAnim(m_animations.m_run);
						m_curAnimId = AnimId.run;
					}
				}
				else if (!inputRunning)
				{
					if (!m_basic.m_autoRotate && IsMovingBackward())
					{
						if (m_curAnimId != AnimId.walkBackward)
						{
							PlayAnim(m_animations.m_walkBackward);
							m_curAnimId = AnimId.walkBackward;
						}
					}
					else if (m_curAnimId != AnimId.walk)
					{
						PlayAnim(m_animations.m_walk);
						m_curAnimId = AnimId.walk;
					}
				}
				m_anim.speed = Mathf.Abs(num);
				return;
			}
			float time2 = ((!m_onGround) ? Mathf.Abs(m_motor.m_velocity.x) : m_motor.ComputeVelocityOnGround().magnitude);
			float num2 = m_animations.m_animFromInput.Evaluate(time);
			float num3 = m_animations.m_animFromSpeed.Evaluate(time2);
			if (flag || (num2 < 0.001f && m_sliding) || (!m_sliding && num3 < 0.001f && m_inputs.m_axisX.GetValue() == 0f))
			{
				if (m_curAnimId != AnimId.stand)
				{
					m_curAnimId = AnimId.stand;
					m_anim.speed = 1f;
					PlayAnim(m_animations.m_stand);
				}
				m_isInStand = true;
				return;
			}
			bool inputRunning2 = GetInputRunning();
			if (inputRunning2 && m_curAnimId != AnimId.run)
			{
				PlayAnim(m_animations.m_run);
				m_curAnimId = AnimId.run;
			}
			else if (!inputRunning2 && m_curAnimId != AnimId.walk)
			{
				PlayAnim(m_animations.m_walk);
				m_curAnimId = AnimId.walk;
			}
			float num4 = 0f;
			num4 = ((!m_sliding) ? num3 : num2);
			m_anim.speed = Mathf.Abs(num4);
		}
		else if (m_curAnimId != AnimId.jump && m_curAnimId != AnimId.inair)
		{
			PlayAnim(m_animations.m_inAir, 0f);
			m_anim.speed = 1f;
			m_curAnimId = AnimId.inair;
		}
	}

	public void PlayAnim(string sAnim)
	{
		if (!string.IsNullOrEmpty(sAnim))
		{
			m_anim.Play(sAnim);
		}
	}

	public void PlayAnim(string sAnim, float fNormalizedTime)
	{
		if (!string.IsNullOrEmpty(sAnim))
		{
			m_anim.Play(sAnim, 0, fNormalizedTime);
		}
	}

	public void PlayAnim(int iAnimHash)
	{
		if (iAnimHash != 0)
		{
			m_anim.Play(iAnimHash);
		}
	}

	public void PlayAnim(int iAnimHash, float fNormalizedTime)
	{
		if (iAnimHash != 0)
		{
			m_anim.Play(iAnimHash, 0, fNormalizedTime);
		}
	}

	public bool IsNewStateRequested()
	{
		return m_fsm.IsNewStateRequested();
	}
}

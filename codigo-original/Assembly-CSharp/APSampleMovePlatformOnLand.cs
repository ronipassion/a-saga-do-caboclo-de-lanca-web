using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleMovePlatformOnLand")]
public class APSampleMovePlatformOnLand : APHitable
{
	public float m_timeBeforeStartsMove = 2f;

	public string m_anim = "Move";

	private bool m_moving;

	private bool m_hasTouched;

	private float m_touchTime;

	private Animation m_animation;

	private void Start()
	{
		m_moving = false;
		m_hasTouched = false;
		m_touchTime = 0f;
		m_animation = GetComponent<Animation>();
		APCarrier component = GetComponent<APCarrier>();
		if (component != null)
		{
			component.m_animationMode = true;
		}
	}

	private void Update()
	{
		if (m_hasTouched && !m_moving)
		{
			m_touchTime += Time.deltaTime;
			if (m_touchTime >= m_timeBeforeStartsMove)
			{
				m_moving = true;
				m_animation.Play(m_anim);
			}
		}
	}

	public override bool OnCharacterTouch(APCharacterController character, APCharacterMotor.RayType rayType, RaycastHit2D hit, float penetration, APMaterial hitMaterial)
	{
		if (m_moving || m_hasTouched || penetration > 0.1f)
		{
			return true;
		}
		if (rayType == APCharacterMotor.RayType.Ground)
		{
			m_hasTouched = true;
			m_touchTime = 0f;
		}
		return true;
	}
}

using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleFallingPlatform")]
public class APSampleFallingPlatform : APHitable
{
	public float m_timeBeforeFall = 2f;

	public float m_fallingPower = 10f;

	public float m_maxFallLength = 50f;

	private float m_startPosY;

	private float m_velY;

	private bool m_hasBeenTouched;

	private bool m_isFalling;

	private float m_touchedTime;

	private bool m_pause;

	private void Start()
	{
		m_startPosY = base.transform.position.y;
		m_velY = 0f;
		m_hasBeenTouched = false;
		m_pause = false;
		m_isFalling = false;
		m_touchedTime = 0f;
	}

	private void FixedUpdate()
	{
		if (m_pause)
		{
			return;
		}
		if (!m_isFalling && m_hasBeenTouched && Time.time >= m_touchedTime + m_timeBeforeFall)
		{
			m_isFalling = true;
		}
		if (m_isFalling)
		{
			m_velY += (0f - m_fallingPower) * Time.deltaTime;
			Vector2 vector = base.transform.position;
			vector.y += m_velY * Time.deltaTime;
			base.transform.position = vector;
			if (Mathf.Abs(vector.y - m_startPosY) >= m_maxFallLength)
			{
				m_pause = true;
			}
		}
	}

	public override bool OnCharacterTouch(APCharacterController character, APCharacterMotor.RayType rayType, RaycastHit2D hit, float penetration, APMaterial hitMaterial)
	{
		if (m_pause || m_hasBeenTouched || penetration > 0.1f)
		{
			return true;
		}
		if (!m_hasBeenTouched && rayType == APCharacterMotor.RayType.Ground)
		{
			m_hasBeenTouched = true;
			m_touchedTime = Time.time;
		}
		return true;
	}
}

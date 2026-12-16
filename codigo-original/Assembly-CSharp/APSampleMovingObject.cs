using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleMovingObject")]
public class APSampleMovingObject : MonoBehaviour
{
	public bool m_moveHorizontal = true;

	public float m_minOffset = 5f;

	public float m_maxOffset = 5f;

	public float m_speedMax = 5f;

	public float m_acceleration = 50f;

	public bool m_moveRightOrUp = true;

	public bool m_flip;

	private float m_startPosX;

	private float m_startPosY;

	private float m_curSpeed;

	private Rigidbody2D m_rigidBody;

	private void Start()
	{
		m_startPosX = base.transform.position.x;
		m_startPosY = base.transform.position.y;
		m_curSpeed = 0f;
		m_rigidBody = GetComponent<Rigidbody2D>();
		APCarrier component = GetComponent<APCarrier>();
		if (component != null)
		{
			component.m_animationMode = false;
		}
	}

	private void FixedUpdate()
	{
		m_curSpeed += ((!m_moveRightOrUp) ? (0f - m_acceleration) : m_acceleration) * Time.deltaTime;
		m_curSpeed = Mathf.Clamp(m_curSpeed, 0f - m_speedMax, m_speedMax);
		Vector2 vector = base.transform.position;
		float num = m_curSpeed * Time.deltaTime;
		if (m_moveHorizontal)
		{
			if (vector.x + num >= m_startPosX + m_maxOffset)
			{
				num = vector.x - (m_startPosX + m_maxOffset);
				m_curSpeed = 0f;
				m_moveRightOrUp = !m_moveRightOrUp;
				Flip();
			}
			else if (vector.x + num <= m_startPosX - m_minOffset)
			{
				num = vector.x - (m_startPosX - m_minOffset);
				m_curSpeed = 0f;
				m_moveRightOrUp = !m_moveRightOrUp;
				Flip();
			}
		}
		else if (vector.y + num >= m_startPosY + m_maxOffset)
		{
			num = vector.y - (m_startPosY + m_maxOffset);
			m_curSpeed = 0f;
			m_moveRightOrUp = !m_moveRightOrUp;
		}
		else if (vector.y + num <= m_startPosY - m_minOffset)
		{
			num = vector.y - (m_startPosY - m_minOffset);
			m_curSpeed = 0f;
			m_moveRightOrUp = !m_moveRightOrUp;
		}
		if (m_rigidBody != null)
		{
			float num2 = num / Time.deltaTime;
			Vector2 velocity = ((!m_moveHorizontal) ? new Vector2(0f, num2) : new Vector2(num2, 0f));
			m_rigidBody.velocity = velocity;
			return;
		}
		if (m_moveHorizontal)
		{
			vector.x += num;
		}
		else
		{
			vector.y += num;
		}
		base.transform.position = vector;
	}

	private void Flip()
	{
		if (m_flip)
		{
			Vector3 localScale = base.transform.localScale;
			localScale.x *= -1f;
			base.transform.localScale = localScale;
		}
	}
}

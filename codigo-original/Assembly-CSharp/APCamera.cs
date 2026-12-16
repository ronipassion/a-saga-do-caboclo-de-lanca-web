using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Camera")]
public class APCamera : MonoBehaviour
{
	public enum FaceLeadMode
	{
		Input,
		CharacterSpeed
	}

	public float m_marginX = 1f;

	public float m_marginY = 2f;

	public Vector2 m_offset = Vector2.zero;

	public float m_faceLead;

	public float m_faceLeadPower = 5f;

	public FaceLeadMode m_faceLeadMode;

	public bool m_NoBackward;

	public AnimationCurve m_speed = new AnimationCurve(new Keyframe(0f, 15f), new Keyframe(15f, 50f));

	public bool m_clampEnabled;

	public Vector2 m_minPos = Vector2.zero;

	public Vector2 m_maxPos = Vector2.zero;

	public float m_clampUpdateSpeed = 100f;

	public Transform player;

	public APParallaxScrolling[] m_parallaxScrollings;

	private APCharacterController m_character;

	private float m_dynOffset;

	private Vector2 m_curMinPos;

	private Vector2 m_curMaxPos;

	private void Awake()
	{
		m_curMinPos = m_minPos;
		m_curMaxPos = m_maxPos;
		m_dynOffset = 0f;
		m_character = player.GetComponent<APCharacterController>();
		for (int i = 0; i < m_parallaxScrollings.Length; i++)
		{
			m_parallaxScrollings[i].Init(this);
		}
	}

	private void FixedUpdate()
	{
		if (APSettings.m_fixedUpdate)
		{
			UpdateCamera();
		}
	}

	private void LateUpdate()
	{
		if (!APSettings.m_fixedUpdate)
		{
			UpdateCamera();
		}
	}

	private void UpdateCamera()
	{
		float x = base.transform.position.x;
		float y = base.transform.position.y;
		float num = 0f;
		float num2 = 0f;
		Vector2 vector = player.position - base.transform.position;
		vector += m_offset;
		if ((bool)m_character)
		{
			float num3 = 0.1f;
			if ((m_faceLeadMode == FaceLeadMode.Input && m_character.m_inputs.m_axisX.GetValue() > 0f) || (m_faceLeadMode == FaceLeadMode.CharacterSpeed && m_character.GetMotor().m_velocity.x > num3))
			{
				m_dynOffset += Time.deltaTime * m_faceLeadPower;
				m_dynOffset = Mathf.Min(m_faceLead, m_dynOffset);
			}
			else if (!m_NoBackward && ((m_faceLeadMode == FaceLeadMode.Input && m_character.m_inputs.m_axisX.GetValue() < 0f) || (m_faceLeadMode == FaceLeadMode.CharacterSpeed && m_character.GetMotor().m_velocity.x < 0f - num3)))
			{
				m_dynOffset -= Time.deltaTime * m_faceLeadPower;
				m_dynOffset = Mathf.Max(0f - m_faceLead, m_dynOffset);
			}
			vector.x += m_dynOffset;
		}
		if (vector.x > m_marginX)
		{
			num = vector.x - m_marginX;
		}
		else if (vector.x < 0f - m_marginX)
		{
			num = vector.x + m_marginX;
		}
		if (vector.y > m_marginY)
		{
			num2 = vector.y - m_marginY;
		}
		else if (vector.y < 0f - m_marginY)
		{
			num2 = vector.y + m_marginY;
		}
		if (m_NoBackward)
		{
			num = Mathf.Max(0f, num);
		}
		float time = Mathf.Abs(num);
		float fSpeed = m_speed.Evaluate(time);
		x = Move(x, x + num, fSpeed);
		float time2 = Mathf.Abs(num2);
		float fSpeed2 = m_speed.Evaluate(time2);
		y = Move(y, y + num2, fSpeed2);
		if (m_clampEnabled)
		{
			if (!m_curMinPos.Equals(m_minPos))
			{
				m_curMinPos.x = Move(m_curMinPos.x, m_minPos.x, m_clampUpdateSpeed);
				m_curMinPos.y = Move(m_curMinPos.y, m_minPos.y, m_clampUpdateSpeed);
			}
			if (!m_curMaxPos.Equals(m_maxPos))
			{
				m_curMaxPos.x = Move(m_curMaxPos.x, m_maxPos.x, m_clampUpdateSpeed);
				m_curMaxPos.y = Move(m_curMaxPos.y, m_maxPos.y, m_clampUpdateSpeed);
			}
			x = Mathf.Clamp(x, m_curMinPos.x, m_maxPos.x);
			y = Mathf.Clamp(y, m_curMinPos.y, m_maxPos.y);
		}
		SetCameraPosition(x, y);
	}

	private void SetCameraPosition(float fPosX, float fPosY)
	{
		base.transform.position = new Vector3(fPosX, fPosY, base.transform.position.z);
		for (int i = 0; i < m_parallaxScrollings.Length; i++)
		{
			m_parallaxScrollings[i].Update();
		}
	}

	private float Move(float fFrom, float fTo, float fSpeed)
	{
		float num = fTo - fFrom;
		float num2 = fSpeed * Time.deltaTime;
		num2 = ((!(num2 > Mathf.Abs(num))) ? (num2 * Mathf.Sign(num)) : num);
		return fFrom + num2;
	}
}

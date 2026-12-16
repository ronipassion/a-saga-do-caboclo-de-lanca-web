using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Ranged Attack/Bullet")]
public class APBullet : MonoBehaviour
{
	public float m_hitDamage = 1f;

	public float m_velocity = 10f;

	public float m_acceleration;

	public float m_lifeTime = 10f;

	public bool m_stopOnExplode = true;

	public bool m_explodeOnTouch = true;

	public float m_destroyTimer;

	public bool m_ignoreTrigger = true;

	public string m_animStateExplode;

	public bool m_faceRight = true;

	public GameObject aeer;

	private Vector2 m_curVel;

	private float m_spawnDuration;

	private bool m_alive;

	private APCharacterController m_launcher;

	private Rigidbody2D m_rigidBody;

	private Animator m_anim;

	public void Setup(APCharacterController launcher, Vector2 startPos, Vector2 moveDir)
	{
		m_anim = GetComponent<Animator>();
		m_launcher = launcher;
		m_alive = true;
		m_spawnDuration = 0f;
		m_curVel = moveDir * m_velocity;
		m_rigidBody = GetComponent<Rigidbody2D>();
		if ((bool)m_rigidBody)
		{
			m_rigidBody.velocity = m_curVel;
		}
		if (launcher.GetMotor().FaceRight != m_faceRight)
		{
			Vector3 localScale = base.transform.localScale;
			localScale.x *= -1f;
			localScale.y *= -1f;
			base.transform.localScale = localScale;
			Quaternion localRotation = base.transform.localRotation;
			Vector3 eulerAngles = localRotation.eulerAngles;
			eulerAngles.z *= -1f;
			localRotation.eulerAngles = eulerAngles;
			base.transform.localRotation = localRotation;
		}
	}

	private void FixedUpdate()
	{
		if (m_acceleration != 0f)
		{
			m_curVel += m_curVel * m_acceleration * Time.deltaTime;
			if ((bool)m_rigidBody)
			{
				m_rigidBody.velocity = m_curVel;
			}
		}
		if (!m_rigidBody)
		{
			Vector2 vector = base.transform.position;
			vector += m_curVel * Time.deltaTime;
			base.transform.position = vector;
		}
	}

	private void Update()
	{
		if (m_alive)
		{
			m_spawnDuration += Time.deltaTime;
			if (m_lifeTime > 0f && m_spawnDuration >= m_lifeTime)
			{
				m_alive = false;
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (!m_alive || !(otherCollider.gameObject != m_launcher.gameObject) || otherCollider.isTrigger == m_ignoreTrigger)
		{
			return;
		}
		APHitable component = otherCollider.GetComponent<APHitable>();
		if (component != null && !component.OnBulletHit(m_launcher, this))
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_animStateExplode))
		{
			m_anim.Play(m_animStateExplode);
		}
		if (!m_explodeOnTouch)
		{
			return;
		}
		if (m_stopOnExplode)
		{
			m_curVel = Vector2.zero;
			if ((bool)m_rigidBody)
			{
				m_rigidBody.velocity = Vector2.zero;
			}
		}
		m_alive = false;
		Object.Destroy(base.gameObject, m_destroyTimer);
	}
}

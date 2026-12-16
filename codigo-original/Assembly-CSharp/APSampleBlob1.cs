using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleBlob")]
public class APSampleBlob1 : APHitable
{
	public float m_life = 2f;

	public float m_touchDamage = 1f;

	public float m_jumpRatioInputReleased = 0.5f;

	public float m_jumpRatioInputPushed = 1f;

	public bool m_moveHorizontal = true;

	public float m_moveMinOffset = 5f;

	public float m_moveMaxOffset = 5f;

	public float m_moveSpeed = 5f;

	public bool m_faceRightOrUp = true;

	public Image healthBar;

	public GameObject canvass;

	public GameObject lapadinha;

	public GameObject ativa;

	public GameObject caju;

	public GameObject caju2;

	public GameObject caju3;

	public GameObject offdamage;

	public GameObject enemyy;

	public GameObject explosaoEbomb;

	public GameObject sommorrendo;

	public GameObject botaofelicidade;

	private float m_minTimeBetweenTwoReceivedHits = 0.1f;

	private float m_jumpHitPenetrationTolerance = 0.4f;

	private float m_hitPenetrationTolerance = -0.1f;

	private float timeLeft = 10f;

	public Text text;

	public GameObject bomba;

	private float m_startPosX;

	private float m_startPosY;

	private bool m_pause;

	private bool m_shouldDisable;

	private Animator m_anim;

	private float m_lastHitTime;

	private void Start()
	{
		m_lastHitTime = 0f;
		m_startPosX = base.transform.position.x;
		m_startPosY = base.transform.position.y;
		m_anim = GetComponent<Animator>();
		m_pause = false;
		m_shouldDisable = false;
	}

	private void FixedUpdate()
	{
		timeLeft -= Time.deltaTime;
		text.text = string.Empty + Mathf.Round(timeLeft);
		if (timeLeft < 0f)
		{
			botaofelicidade.SetActive(value: true);
			Object.Destroy(lapadinha);
			enemyy.GetComponent<SpriteRenderer>().enabled = false;
			m_life = 0f;
			bomba.SetActive(value: true);
			explosaoEbomb.SetActive(value: true);
			canvass.SetActive(value: false);
			if ((bool)m_anim)
			{
				m_anim.Play("die3", 0, 0f);
			}
		}
		if (m_pause)
		{
			return;
		}
		if (m_moveHorizontal)
		{
			Vector2 vector = base.transform.position;
			vector.x += ((!m_faceRightOrUp) ? (0f - m_moveSpeed) : m_moveSpeed) * Time.deltaTime;
			if (vector.x >= m_startPosX + m_moveMaxOffset)
			{
				vector.x = m_startPosX + m_moveMaxOffset;
				Flip();
			}
			else if (vector.x <= m_startPosX - m_moveMinOffset)
			{
				vector.x = m_startPosX - m_moveMinOffset;
				Flip();
			}
			base.transform.position = vector;
		}
		else
		{
			Vector2 vector2 = base.transform.position;
			vector2.y += ((!m_faceRightOrUp) ? (0f - m_moveSpeed) : m_moveSpeed) * Time.deltaTime;
			if (vector2.y >= m_startPosY + m_moveMaxOffset)
			{
				vector2.y = m_startPosY + m_moveMaxOffset;
				m_faceRightOrUp = !m_faceRightOrUp;
			}
			else if (vector2.y <= m_startPosY - m_moveMinOffset)
			{
				vector2.y = m_startPosY - m_moveMinOffset;
				m_faceRightOrUp = !m_faceRightOrUp;
			}
			base.transform.position = vector2;
		}
	}

	private void LateUpdate()
	{
		if (m_shouldDisable)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void Flip()
	{
		Vector3 localScale = base.transform.localScale;
		localScale.x *= -1f;
		base.transform.localScale = localScale;
		m_faceRightOrUp = !m_faceRightOrUp;
	}

	private void Pause()
	{
		m_pause = true;
	}

	private void UnPause()
	{
		m_pause = false;
	}

	public bool IsDead()
	{
		return m_life <= 0f;
	}

	public override bool OnMeleeAttackHit(APCharacterController character, APHitZone hitZone)
	{
		StartCoroutine(hi());
		lapadinha.SetActive(value: true);
		APSamplePlayer component = character.GetComponent<APSamplePlayer>();
		if ((bool)component && component.IsGodModeEnabled())
		{
			return false;
		}
		return AddHitDamage(hitZone.m_damage);
	}

	public override bool OnBulletHit(APCharacterController launcher, APBullet bullet)
	{
		lapadinha.SetActive(value: true);
		return AddHitDamage(bullet.m_hitDamage);
	}

	public override bool OnCharacterTouch(APCharacterController character, APCharacterMotor.RayType rayType, RaycastHit2D hit, float penetration, APMaterial hitMaterial)
	{
		if (IsDead())
		{
			return false;
		}
		APSamplePlayer component = character.GetComponent<APSamplePlayer>();
		if ((bool)component && component.IsGodModeEnabled())
		{
			return false;
		}
		bool flag = false;
		if (rayType == APCharacterMotor.RayType.Ground && penetration <= m_jumpHitPenetrationTolerance)
		{
			float num = m_jumpRatioInputReleased;
			if (character.m_jump.m_button.IsSpecified() && character.m_jump.m_button.GetButton())
			{
				num = m_jumpRatioInputPushed;
			}
			if (num > 0f)
			{
				character.Jump(character.m_jump.m_minHeight * num, character.m_jump.m_maxHeight * num);
			}
			if ((bool)component)
			{
				AddHitDamage(component.m_jumpDamage);
			}
			flag = true;
		}
		else if (penetration <= m_hitPenetrationTolerance)
		{
			if ((bool)component)
			{
				component.OnHit(m_touchDamage, base.transform.position);
			}
			flag = true;
		}
		if (flag)
		{
			if (Time.time < m_lastHitTime + m_minTimeBetweenTwoReceivedHits)
			{
				return false;
			}
			m_lastHitTime = Time.time;
		}
		return false;
	}

	private bool AddHitDamage(float hitAmount)
	{
		if (IsDead() || hitAmount <= 0f || m_pause)
		{
			return false;
		}
		healthBar.fillAmount -= 1.5f * Time.deltaTime;
		m_life -= hitAmount;
		if (m_life <= 0f)
		{
			Object.Destroy(lapadinha);
			StartCoroutine(hii());
			ativa.SetActive(value: true);
			canvass.SetActive(value: false);
			sommorrendo.SetActive(value: true);
			m_life = 0f;
			if ((bool)m_anim)
			{
				m_anim.Play("die3", 0, 0f);
			}
		}
		else if ((bool)m_anim)
		{
			m_anim.Play("hit3", 0, 0f);
		}
		return true;
	}

	private void Disable()
	{
		m_shouldDisable = true;
	}

	private IEnumerator hi()
	{
		offdamage.GetComponent<BoxCollider2D>().enabled = false;
		yield return new WaitForSeconds(0.2f);
		offdamage.GetComponent<BoxCollider2D>().enabled = true;
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(0.7f);
		caju.SetActive(value: true);
		caju2.SetActive(value: true);
		caju3.SetActive(value: true);
	}
}

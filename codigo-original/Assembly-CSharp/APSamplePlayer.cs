using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(APCharacterController))]
[AddComponentMenu("Advanced Platformer 2D/Samples/APSamplePlayer")]
public class APSamplePlayer : MonoBehaviour
{
	public float m_life = 10f;

	public int m_score;

	public int m_scorePerLife;

	public float m_jumpDamage = 1f;

	public float m_godModeTimeWhenHit = 3f;

	public Vector2 m_hitImpulse = new Vector2(8f, 12f);

	public float m_waitTimeAfterDie;

	public string m_animDie;

	public GameObject amorte;

	public GameObject renderr;

	public GameObject arma;

	private APCharacterController m_player;

	private Animator m_anim;

	private bool m_godMode;

	private float m_godModeTime;

	private APSampleGUI m_gui;

	private bool m_refreshGui;

	public Image healthBar;

	public Image ammow;

	public GameObject aeer;

	public GameObject renderrr;

	public GameObject lancachamas;

	public GameObject cameraoff;

	public APSampleGUI GetGUI()
	{
		return m_gui;
	}

	public bool IsGodModeEnabled()
	{
		return m_godMode;
	}

	private void Start()
	{
		m_player = GetComponent<APCharacterController>();
		m_anim = GetComponent<Animator>();
		m_godMode = false;
		m_godModeTime = 0f;
		m_refreshGui = true;
		m_gui = Object.FindObjectOfType<APSampleGUI>();
		RefreshGUI();
	}

	private void Update()
	{
		RefreshGUI();
		if (m_godMode && Time.time > m_godModeTime + m_godModeTimeWhenHit)
		{
			if ((bool)m_anim)
			{
				m_anim.SetBool("GodMode", value: false);
			}
			m_godMode = false;
		}
	}

	private void RefreshGUI()
	{
		if ((bool)m_gui && m_refreshGui)
		{
			m_refreshGui = false;
			if (m_player.m_attacks.m_attacks.Length > 0)
			{
				m_gui.SetAmmoCount(m_player.m_attacks.m_attacks[0].m_ammo);
			}
			m_gui.SetLife(Mathf.RoundToInt(m_life));
			m_gui.SetScore(m_score);
		}
	}

	public void AddLife(float life)
	{
		healthBar.fillAmount += 2.1f * Time.deltaTime;
		if (m_life < 8f)
		{
			m_life += life;
		}
	}

	public void AddScore(int score)
	{
		m_score += score;
		m_refreshGui = true;
	}

	public void AddAmmo(int ammo, int rangedAttackIndex)
	{
		if (m_player.m_attacks.m_attacks.Length >= rangedAttackIndex)
		{
			ammow.fillAmount += 50f * Time.deltaTime;
			m_player.m_attacks.m_attacks[rangedAttackIndex].m_ammo += ammo;
		}
	}

	public bool IsDead()
	{
		return m_life <= 0f;
	}

	public void OnHit(float fDamage, Vector3 hitPos)
	{
		healthBar.fillAmount -= 2.1f * Time.deltaTime;
		if (IsDead() || fDamage <= 0f)
		{
			return;
		}
		if (fDamage >= m_life)
		{
			Kill();
			return;
		}
		m_life -= fDamage;
		m_refreshGui = true;
		if (!m_godMode)
		{
			m_godMode = true;
			m_godModeTime = Time.time;
			if ((bool)m_anim)
			{
				m_anim.SetBool("GodMode", value: true);
			}
			Vector2 vector = base.transform.position - hitPos;
			m_player.SetVelocity(new Vector2(((!(vector.x > 0f)) ? (-1f) : 1f) * m_hitImpulse.x, m_hitImpulse.y));
		}
	}

	public void Kill()
	{
		m_life = 0f;
		aeer.SetActive(value: false);
		m_player.IsControlled = true;
		m_refreshGui = true;
		renderr.SetActive(value: false);
		arma.SetActive(value: true);
		Object.Destroy(renderrr);
		Object.Destroy(lancachamas);
		cameraoff.GetComponent<Camera2DFollow>().enabled = false;
		Object.Instantiate(amorte, base.transform.position, base.transform.rotation);
		if (!string.IsNullOrEmpty(m_animDie))
		{
			m_player.PlayAnim(m_animDie);
		}
		StartCoroutine("RestartLevel");
	}

	private IEnumerator RestartLevel()
	{
		yield return new WaitForSeconds(m_waitTimeAfterDie);
		if ((bool)m_gui)
		{
			m_gui.LoadLevel(Application.loadedLevelName);
		}
		base.gameObject.SetActive(value: false);
	}
}

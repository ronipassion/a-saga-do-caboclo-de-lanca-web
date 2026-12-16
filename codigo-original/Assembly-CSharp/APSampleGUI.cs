using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleGUI")]
public class APSampleGUI : APCharacterEventListener
{
	public bool m_showLife = true;

	public bool m_showAmmo = true;

	public bool m_showScore = true;

	public GUIStyle m_text;

	public GUIStyle m_icon;

	public Texture m_textureLife;

	public Texture m_textureAmmo;

	public Texture m_textureScore;

	public Texture2D m_textureFade;

	public float m_fadeDuration = 1.5f;

	public Image ammow;

	private int m_ammoCount;

	private int m_lifeCount;

	private int m_scoreCount;

	private bool m_fadeToBlack;

	private float m_fadeAlpha;

	private string m_levelToLoad;

	private float m_timeToLoad;

	private APCharacterController m_character;

	public void SetAmmoCount(int ammo)
	{
		m_ammoCount = ammo;
	}

	public void SetLife(int life)
	{
		m_lifeCount = life;
	}

	public void SetScore(int score)
	{
		m_scoreCount = score;
	}

	private void Awake()
	{
		m_character = Object.FindObjectOfType<APCharacterController>();
	}

	private void Start()
	{
		m_fadeToBlack = false;
		m_fadeAlpha = 0f;
		m_timeToLoad = 0f;
		if ((bool)m_character)
		{
			m_character.EventListeners.Add(this);
		}
	}

	private void OnGUI()
	{
		GUILayout.BeginHorizontal();
		if (m_showLife)
		{
			GUILayout.Box(m_textureLife, m_icon);
			GUILayout.Label(m_lifeCount.ToString(), m_text);
		}
		if (m_showAmmo)
		{
			GUILayout.Box(m_textureAmmo, m_icon);
			GUILayout.Label(m_ammoCount.ToString(), m_text);
		}
		if (m_showScore)
		{
			GUILayout.Box(m_textureScore, m_icon);
			GUILayout.Label(m_scoreCount.ToString(), m_text);
		}
		GUILayout.EndHorizontal();
		if (m_fadeToBlack)
		{
			Color white = Color.white;
			white.a = m_fadeAlpha;
			GUI.color = white;
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), m_textureFade);
		}
	}

	public void Update()
	{
		if (m_fadeToBlack)
		{
			m_fadeAlpha = Mathf.MoveTowards(m_fadeAlpha, 1f, (!(m_fadeDuration > Mathf.Epsilon)) ? float.MaxValue : (Time.deltaTime / m_fadeDuration));
			if (m_fadeAlpha >= 1f)
			{
				Application.LoadLevel(m_levelToLoad);
			}
		}
	}

	public void LoadLevel(string levelToLoad, float timeToLoad = 0f)
	{
		m_levelToLoad = levelToLoad;
		m_timeToLoad = timeToLoad;
		StartCoroutine("LoadLevelRoutine");
	}

	private IEnumerator LoadLevelRoutine()
	{
		yield return new WaitForSeconds(m_timeToLoad);
		m_fadeToBlack = true;
		m_fadeAlpha = 0f;
	}

	public override void OnAttackBulletFired(APAttack attack, APBullet bullet)
	{
		m_ammoCount = attack.m_ammo;
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class APAttack
{
	public enum ContextId
	{
		eStand,
		eRun,
		eCrouched,
		eInAir
	}

	[Serializable]
	public class AttackContext
	{
		public bool m_enabled;

		public string m_anim = string.Empty;

		public Vector2 m_bulletStartPosition;

		public float m_bulletDirection;

		public bool m_stopOnGround = true;
	}

	public APInputButton m_button;

	public int m_ammo = 10;

	public bool m_infiniteAmmo;

	public bool m_autoFire;

	public APBullet m_bullet;

	public APHitZone[] m_hitZones;

	public GameObject ativa;

	public AttackContext m_contextStand;

	public AttackContext m_contextRun;

	public AttackContext m_contextCrouched;

	public AttackContext m_contextInAir;

	public Image ammow;

	public void FireBullet(APCharacterController launcher, ContextId contextId)
	{
		if ((m_ammo == 1 || m_infiniteAmmo) && m_bullet != null)
		{
			ammow.fillAmount -= 100f * Time.deltaTime;
		}
		if ((m_ammo > 15 || m_infiniteAmmo) && m_bullet != null)
		{
			m_ammo = 15;
		}
		if ((m_ammo > 0 || m_infiniteAmmo) && m_bullet != null)
		{
			ativa.SetActive(value: true);
			ammow.fillAmount -= 3.7f * Time.deltaTime;
			if (!m_infiniteAmmo)
			{
				m_ammo--;
			}
			AttackContext attackContext = m_contextStand;
			switch (contextId)
			{
			case ContextId.eRun:
				attackContext = m_contextRun;
				break;
			case ContextId.eInAir:
				attackContext = m_contextInAir;
				break;
			case ContextId.eCrouched:
				attackContext = m_contextCrouched;
				break;
			}
			float f = (float)Math.PI / 180f * attackContext.m_bulletDirection;
			Vector2 vector = new Vector2(Mathf.Cos(f), 0f - Mathf.Sin(f));
			if ((launcher.GetMotor().m_faceRight && vector.x < 0f) || (!launcher.GetMotor().m_faceRight && vector.x > 0f))
			{
				vector.x = 0f - vector.x;
			}
			Vector2 vector2 = launcher.transform.TransformPoint(attackContext.m_bulletStartPosition);
			vector2 += Time.deltaTime * launcher.GetMotor().m_velocity;
			APBullet newBullet = UnityEngine.Object.Instantiate(m_bullet, vector2, Quaternion.identity);
			vector = launcher.transform.TransformDirection(vector);
			newBullet.Setup(launcher, vector2, vector);
			launcher.EventListeners.ForEach(delegate(APCharacterEventListener e)
			{
				e.OnAttackBulletFired(this, newBullet);
			});
		}
	}
}

using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleCollectable1")]
public class APSampleCollectable1 : APHitable
{
	public float m_lifePoints;

	public int m_ammoPoints;

	public int m_rangedAttackIndex = 1;

	public int m_scorePoints;

	public bool m_bulletCanCatch;

	public bool m_meleeAttackCanCatch;

	private bool m_catched;

	private void Start()
	{
		m_catched = false;
	}

	public override bool OnMeleeAttackHit(APCharacterController character, APHitZone hitZone)
	{
		if (m_meleeAttackCanCatch)
		{
			HandleCatch(character);
		}
		return false;
	}

	public override bool OnBulletHit(APCharacterController character, APBullet bullet)
	{
		if (m_bulletCanCatch)
		{
			HandleCatch(character);
			return true;
		}
		return false;
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		APCharacterController component = otherCollider.GetComponent<APCharacterController>();
		if ((bool)component)
		{
			HandleCatch(component);
		}
	}

	private void HandleCatch(APCharacterController character)
	{
		if (!m_catched)
		{
			m_catched = true;
			APSamplePlayer component = character.GetComponent<APSamplePlayer>();
			if (component != null)
			{
				component.AddScore(m_scorePoints);
				component.AddAmmo(m_ammoPoints, m_rangedAttackIndex);
			}
			Object.Destroy(base.gameObject);
		}
	}
}

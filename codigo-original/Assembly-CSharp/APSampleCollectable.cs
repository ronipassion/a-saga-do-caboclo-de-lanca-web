using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleCollectable")]
public class APSampleCollectable : APHitable
{
	public float m_lifePoints;

	public int m_ammoPoints;

	public int m_rangedAttackIndex = 1;

	public int m_scorePoints;

	public bool m_bulletCanCatch;

	public bool m_meleeAttackCanCatch = true;

	public GameObject efeito;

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
			Object.Instantiate(efeito, base.transform.position, base.transform.rotation);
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
				component.AddLife(m_lifePoints);
			}
			Object.Destroy(base.gameObject);
		}
	}
}

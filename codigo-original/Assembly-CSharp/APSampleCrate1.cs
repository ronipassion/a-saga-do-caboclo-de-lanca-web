using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleCrate")]
public class APSampleCrate1 : APHitable
{
	private int m_hitCount;

	private bool m_shouldDisable;

	private Animator m_anim;

	private bool m_shiftHit;

	public GameObject coletavel;

	private void Start()
	{
		m_hitCount = 1;
		m_anim = GetComponent<Animator>();
		m_shouldDisable = false;
		m_shiftHit = false;
	}

	private void FixedUpdate()
	{
		if (m_shiftHit)
		{
			HandleHit();
			m_shiftHit = false;
		}
	}

	private void LateUpdate()
	{
		if (m_shouldDisable)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private bool IsDead()
	{
		return m_hitCount <= 0;
	}

	public override bool OnMeleeAttackHit(APCharacterController character, APHitZone hitZone)
	{
		return HandleHit();
	}

	public override bool OnBulletHit(APCharacterController launcher, APBullet bullet)
	{
		return HandleHit();
	}

	public override bool OnCharacterTouch(APCharacterController launcher, APCharacterMotor.RayType rayType, RaycastHit2D hit, float penetration, APMaterial hitMaterial)
	{
		if (IsDead())
		{
			return false;
		}
		if (!m_shiftHit && launcher.IsShifting() && launcher.GetMotor().m_velocity.y < 0f && ((rayType == APCharacterMotor.RayType.Ground && penetration < 0.1f) || (rayType != 0 && penetration < 0f)))
		{
			m_shiftHit = true;
		}
		if (m_shiftHit)
		{
			return false;
		}
		return true;
	}

	private bool HandleHit()
	{
		if (IsDead())
		{
			return false;
		}
		m_hitCount--;
		if (m_hitCount <= 0)
		{
			Object.Instantiate(coletavel, base.transform.position, base.transform.rotation);
			Object.Destroy(base.gameObject);
			m_hitCount = 0;
			if ((bool)m_anim)
			{
				m_anim.Play("explode", 0, 0f);
			}
		}
		else if ((bool)m_anim)
		{
			m_anim.Play("hit", 0, 0f);
		}
		return true;
	}

	private void Disable()
	{
		m_shouldDisable = true;
	}
}

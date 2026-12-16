using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Hitable")]
public class APHitable : MonoBehaviour
{
	public virtual bool OnMeleeAttackHit(APCharacterController launcher, APHitZone hitZone)
	{
		return false;
	}

	public virtual bool OnBulletHit(APCharacterController launcher, APBullet bullet)
	{
		return false;
	}

	public virtual bool OnCharacterTouch(APCharacterController launcher, APCharacterMotor.RayType rayType, RaycastHit2D hit, float penetration, APMaterial hitMaterial)
	{
		return true;
	}
}

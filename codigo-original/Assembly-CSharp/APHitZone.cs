using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/HitZone")]
public class APHitZone : MonoBehaviour
{
	public float m_radius = 0.1f;

	public float m_damage = 1f;

	public bool m_active;

	private List<APHitable> m_attackHits = new List<APHitable>(4);

	public List<APHitable> attackHits
	{
		get
		{
			return m_attackHits;
		}
		set
		{
			m_attackHits = value;
		}
	}
}

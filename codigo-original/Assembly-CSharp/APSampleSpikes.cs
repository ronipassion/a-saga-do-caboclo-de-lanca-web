using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleSpikes")]
public class APSampleSpikes : MonoBehaviour
{
	public float m_touchDamage = 1f;

	private float m_minTimeBetweenTwoReceivedHits = 0.1f;

	private float m_lastHitTime;

	private void Start()
	{
		m_lastHitTime = 0f;
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		APSamplePlayer component = otherCollider.GetComponent<APSamplePlayer>();
		if ((bool)component && !component.IsGodModeEnabled() && !(Time.time < m_lastHitTime + m_minTimeBetweenTwoReceivedHits))
		{
			m_lastHitTime = Time.time;
			component.OnHit(m_touchDamage, base.transform.position);
		}
	}
}

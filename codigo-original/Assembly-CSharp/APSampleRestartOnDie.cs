using UnityEngine;

[RequireComponent(typeof(APSamplePlayer))]
[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleRestartOnDie")]
public class APSampleRestartOnDie : MonoBehaviour
{
	public float m_minHeight = -100f;

	private APSamplePlayer m_player;

	private void Start()
	{
		m_player = GetComponent<APSamplePlayer>();
	}

	private void Update()
	{
		if ((bool)m_player && base.transform.position.y <= m_minHeight)
		{
			m_player.Kill();
		}
	}
}

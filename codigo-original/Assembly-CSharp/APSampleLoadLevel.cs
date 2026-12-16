using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleLoadLevel")]
public class APSampleLoadLevel : MonoBehaviour
{
	public string m_levelName;

	public float m_timeToLoad;

	private bool m_launched;

	private void Start()
	{
		m_launched = false;
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		APSamplePlayer component = otherCollider.GetComponent<APSamplePlayer>();
		if (!m_launched && (bool)component && (bool)component.GetGUI() && !string.IsNullOrEmpty(m_levelName))
		{
			m_launched = true;
			component.GetGUI().LoadLevel(m_levelName, m_timeToLoad);
		}
	}
}

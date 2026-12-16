using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleDoor")]
public class APSampleDoor : MonoBehaviour
{
	public APSampleBlob[] m_blobs;

	private bool m_isOpened;

	private void Start()
	{
		m_isOpened = false;
	}

	private void Update()
	{
		if (m_isOpened || m_blobs.Length == 0)
		{
			return;
		}
		int num = 0;
		APSampleBlob[] blobs = m_blobs;
		foreach (APSampleBlob aPSampleBlob in blobs)
		{
			if (aPSampleBlob.IsDead())
			{
				num++;
			}
		}
		if (num == m_blobs.Length)
		{
			m_isOpened = true;
			GetComponent<Animator>().Play("liftdoorup");
		}
	}
}

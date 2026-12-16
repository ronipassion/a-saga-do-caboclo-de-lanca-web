using UnityEngine;

public class municon : MonoBehaviour
{
	public GameObject reloaded;

	private void Awake()
	{
		Object.Instantiate(reloaded, base.transform.position, base.transform.rotation);
	}
}

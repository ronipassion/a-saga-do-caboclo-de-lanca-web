using System.Collections;
using UnityEngine;

public class EnableControl : MonoBehaviour
{
	public GameObject aeer;

	private void Start()
	{
		StartCoroutine(hii());
	}

	private void Update()
	{
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(1.4f);
		aeer.GetComponent<APCharacterController>().enabled = true;
	}
}

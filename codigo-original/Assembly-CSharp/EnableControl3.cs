using System.Collections;
using UnityEngine;

public class EnableControl3 : MonoBehaviour
{
	public GameObject aeer;

	private void FixedUpdate()
	{
		StartCoroutine(hii());
	}

	private void Update()
	{
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(0f);
		aeer.GetComponent<APCharacterController>().enabled = false;
	}
}

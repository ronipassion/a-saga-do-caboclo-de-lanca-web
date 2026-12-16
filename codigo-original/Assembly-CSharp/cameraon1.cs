using System.Collections;
using UnityEngine;

public class cameraon1 : MonoBehaviour
{
	public GameObject aeer;

	public GameObject aeer1;

	private void OnTriggerEnter2D(Collider2D col)
	{
		if (col.gameObject.tag == "Player")
		{
			aeer.SetActive(value: true);
			aeer1.SetActive(value: false);
			StartCoroutine(hii());
		}
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(0.2f);
		aeer1.SetActive(value: true);
	}
}

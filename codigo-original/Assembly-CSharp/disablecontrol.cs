using System.Collections;
using UnityEngine;

public class disablecontrol : MonoBehaviour
{
	public GameObject aeer;

	private void OnTriggerEnter2D(Collider2D col)
	{
		if (col.gameObject.tag == "Player")
		{
			StartCoroutine(hii());
		}
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(1.4f);
		aeer.GetComponent<APCharacterController>().enabled = false;
	}
}

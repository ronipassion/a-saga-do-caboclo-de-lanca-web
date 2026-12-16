using System.Collections;
using UnityEngine;

public class EnableControl2 : MonoBehaviour
{
	public GameObject aeer;

	public GameObject aeer1;

	public GameObject aeer3;

	public GameObject fala;

	private void Start()
	{
		StartCoroutine(hii());
	}

	private void Update()
	{
	}

	private IEnumerator hii()
	{
		yield return new WaitForSeconds(1f);
		fala.SetActive(value: true);
		yield return new WaitForSeconds(1f);
		aeer.GetComponent<APCharacterController>().enabled = true;
		aeer1.GetComponent<Animator>().enabled = true;
		yield return new WaitForSeconds(1f);
		aeer3.GetComponent<Animator>().enabled = true;
	}
}

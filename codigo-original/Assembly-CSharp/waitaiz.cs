using System.Collections;
using UnityEngine;

public class waitaiz : MonoBehaviour
{
	private void Awake()
	{
		StartCoroutine("espera");
	}

	private void FixedUpdate()
	{
	}

	private IEnumerator espera()
	{
		while (true)
		{
			yield return new WaitForSeconds(0.35f);
			GetComponent<AiZ>().enabled = true;
			GetComponent<waitaiz>().enabled = false;
		}
	}
}

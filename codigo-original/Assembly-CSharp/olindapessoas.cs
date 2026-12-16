using UnityEngine;

public class olindapessoas : MonoBehaviour
{
	public GameObject some;

	public GameObject nevoa;

	public GameObject triste;

	public GameObject feliz;

	private void OnTriggerEnter2D(Collider2D col)
	{
		if (col.gameObject.tag == "Player")
		{
			some.SetActive(value: true);
			nevoa.SetActive(value: false);
			triste.SetActive(value: false);
			feliz.SetActive(value: true);
		}
	}
}

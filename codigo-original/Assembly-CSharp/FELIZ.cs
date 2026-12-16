using UnityEngine;

public class FELIZ : MonoBehaviour
{
	public GameObject felizativar;

	private void Awake()
	{
		felizativar.SetActive(value: true);
	}
}

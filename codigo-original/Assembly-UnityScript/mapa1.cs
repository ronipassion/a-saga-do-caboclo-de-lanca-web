using System;
using UnityEngine;

[Serializable]
public class mapa1 : MonoBehaviour
{
	public bool isCreated;

	public Transform som;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			teste();
			Application.LoadLevel("loadingmapa");
		}
	}

	public virtual void teste()
	{
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som, transform.position, transform.rotation);
		}
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class mapa : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("mapa");
		}
	}

	public virtual void Main()
	{
	}
}

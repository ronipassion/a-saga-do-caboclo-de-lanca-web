using System;
using UnityEngine;

[Serializable]
public class recife2pra3 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("recife3");
		}
	}

	public virtual void Main()
	{
	}
}

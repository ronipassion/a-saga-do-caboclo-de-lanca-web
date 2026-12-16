using System;
using UnityEngine;

[Serializable]
public class recife1pra2 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("recife2");
		}
	}

	public virtual void Main()
	{
	}
}

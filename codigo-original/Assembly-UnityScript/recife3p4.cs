using System;
using UnityEngine;

[Serializable]
public class recife3p4 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("recife4");
		}
	}

	public virtual void Main()
	{
	}
}

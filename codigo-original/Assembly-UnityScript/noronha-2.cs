using System;
using UnityEngine;

[Serializable]
public class noronha_00202 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("noronha2");
		}
	}

	public virtual void Main()
	{
	}
}

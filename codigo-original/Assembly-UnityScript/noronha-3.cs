using System;
using UnityEngine;

[Serializable]
public class noronha_00203 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("noronha3");
		}
	}

	public virtual void Main()
	{
	}
}

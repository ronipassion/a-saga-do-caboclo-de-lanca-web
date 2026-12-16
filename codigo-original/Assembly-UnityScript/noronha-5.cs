using System;
using UnityEngine;

[Serializable]
public class noronha_00205 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("noronha5");
		}
	}

	public virtual void Main()
	{
	}
}

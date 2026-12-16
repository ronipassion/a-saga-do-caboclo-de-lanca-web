using System;
using UnityEngine;

[Serializable]
public class noronha_00204 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("noronha4");
		}
	}

	public virtual void Main()
	{
	}
}

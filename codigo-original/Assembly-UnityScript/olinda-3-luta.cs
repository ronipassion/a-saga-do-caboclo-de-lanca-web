using System;
using UnityEngine;

[Serializable]
public class olinda_00203_0020luta : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("olindaluta");
		}
	}

	public virtual void Main()
	{
	}
}

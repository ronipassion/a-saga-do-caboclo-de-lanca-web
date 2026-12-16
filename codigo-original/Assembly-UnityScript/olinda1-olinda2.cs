using System;
using UnityEngine;

[Serializable]
public class olinda1_0020olinda2 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("olinda2");
		}
	}

	public virtual void Main()
	{
	}
}

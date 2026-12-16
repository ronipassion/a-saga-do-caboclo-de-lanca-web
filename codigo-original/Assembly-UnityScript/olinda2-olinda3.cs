using System;
using UnityEngine;

[Serializable]
public class olinda2_0020olinda3 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("olinda3");
		}
	}

	public virtual void Main()
	{
	}
}

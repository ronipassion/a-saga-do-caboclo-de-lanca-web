using System;
using UnityEngine;

[Serializable]
public class nazare3_0020nazare4 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("loadingnazare4.1");
		}
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class nazare2_0020nazare3 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("nazare3");
		}
	}

	public virtual void Main()
	{
	}
}

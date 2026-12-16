using System;
using UnityEngine;

[Serializable]
public class nazare1_0020nazare2 : MonoBehaviour
{
	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			Application.LoadLevel("nazare2");
		}
	}

	public virtual void Main()
	{
	}
}

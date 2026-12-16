using System;
using UnityEngine;

[Serializable]
public class TriggerFala3 : MonoBehaviour
{
	public GameObject fala;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			fala.gameObject.active = true;
		}
	}

	public virtual void OnTriggerExit2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			fala.gameObject.active = false;
		}
	}

	public virtual void Main()
	{
	}
}

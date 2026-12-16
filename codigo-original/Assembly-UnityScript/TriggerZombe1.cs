using System;
using UnityEngine;

[Serializable]
public class TriggerZombe1 : MonoBehaviour
{
	public GameObject on;

	public GameObject off;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			on.gameObject.active = true;
			off.gameObject.active = false;
		}
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class TriggerCameraON : MonoBehaviour
{
	public GameObject on;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (!(other.tag == "Player"))
		{
		}
	}

	public virtual void Main()
	{
	}
}

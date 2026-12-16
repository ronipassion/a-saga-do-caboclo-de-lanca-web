using System;
using UnityEngine;

[Serializable]
public class TriggerCameraOFF : MonoBehaviour
{
	public GameObject on;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			((SmoothFollow)on.GetComponent(typeof(SmoothFollow))).enabled = false;
		}
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class TriggerCameraOFF1 : MonoBehaviour
{
	public GameObject on2;

	public GameObject on3;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			on3.gameObject.active = true;
			((ativar2)on2.GetComponent(typeof(ativar2))).enabled = true;
		}
	}

	public virtual void Main()
	{
	}
}

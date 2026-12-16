using System;
using UnityEngine;

[Serializable]
public class ONeOFF : MonoBehaviour
{
	public GameObject go;

	public virtual void FixedUpdate()
	{
		dbug();
	}

	public virtual void dbug()
	{
		go.gameObject.active = false;
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class destroyCLONE1 : MonoBehaviour
{
	public virtual void Awake()
	{
		dbug();
	}

	public virtual void dbug()
	{
		UnityEngine.Object.Destroy(gameObject, 2.5f);
	}

	public virtual void Main()
	{
	}
}

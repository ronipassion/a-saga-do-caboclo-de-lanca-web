using System;
using UnityEngine;

[Serializable]
public class destroyCLONE : MonoBehaviour
{
	public virtual void Awake()
	{
		dbug();
	}

	public virtual void dbug()
	{
		UnityEngine.Object.Destroy(gameObject, 1f);
	}

	public virtual void Main()
	{
	}
}

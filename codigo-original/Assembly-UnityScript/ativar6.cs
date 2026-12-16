using System;
using UnityEngine;

[Serializable]
public class ativar6 : MonoBehaviour
{
	public GameObject myCube;

	public virtual void Awake()
	{
		dbug();
	}

	public virtual void dbug()
	{
		UnityEngine.Object.Instantiate(myCube, transform.position, transform.rotation);
	}

	public virtual void Main()
	{
	}
}

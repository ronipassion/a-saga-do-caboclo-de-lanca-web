using System;
using UnityEngine;

[Serializable]
public class ativar4 : MonoBehaviour
{
	public GameObject triste1;

	public virtual void Awake()
	{
		dbug();
	}

	public virtual void dbug()
	{
		triste1.gameObject.active = false;
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class ativarfinal : MonoBehaviour
{
	public GameObject ativar;

	public virtual void Awake()
	{
		dbug();
	}

	public virtual void dbug()
	{
		ativar.gameObject.active = true;
	}

	public virtual void Main()
	{
	}
}

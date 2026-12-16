using System;
using UnityEngine;

[Serializable]
public class ativar19 : MonoBehaviour
{
	public GameObject arma;

	public virtual void FixedUpdate()
	{
		dbug();
	}

	public virtual void dbug()
	{
		((carangaaparece2)arma.GetComponent(typeof(carangaaparece2))).enabled = false;
	}

	public virtual void Main()
	{
	}
}

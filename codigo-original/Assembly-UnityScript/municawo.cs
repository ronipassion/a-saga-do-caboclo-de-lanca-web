using System;
using UnityEngine;

[Serializable]
public class municawo : MonoBehaviour
{
	public GameObject ammow;

	public virtual void Awake()
	{
	}

	public virtual void FixedUpdate()
	{
		UnityEngine.Object.Instantiate(ammow, transform.position, transform.rotation);
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class DestroyTrilha1 : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void Awake()
	{
		UnityEngine.Object.Destroy(GameObject.FindWithTag("xanha2"));
	}

	public virtual void Main()
	{
	}
}

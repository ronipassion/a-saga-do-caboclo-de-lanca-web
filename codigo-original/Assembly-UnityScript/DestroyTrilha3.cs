using System;
using UnityEngine;

[Serializable]
public class DestroyTrilha3 : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void Awake()
	{
		UnityEngine.Object.Destroy(GameObject.FindWithTag("xanha4"));
	}

	public virtual void Main()
	{
	}
}

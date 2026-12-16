using System;
using UnityEngine;

[Serializable]
public class DestroyTrilha2 : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void Awake()
	{
		UnityEngine.Object.Destroy(GameObject.FindWithTag("xanha3"));
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class DestroyTrilha : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void Awake()
	{
		UnityEngine.Object.Destroy(GameObject.FindWithTag("xanha"));
	}

	public virtual void Main()
	{
	}
}

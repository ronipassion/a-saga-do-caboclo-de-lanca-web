using System;
using UnityEngine;

[Serializable]
public class Trilha : MonoBehaviour
{
	public virtual void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
	}

	public virtual void Main()
	{
	}
}

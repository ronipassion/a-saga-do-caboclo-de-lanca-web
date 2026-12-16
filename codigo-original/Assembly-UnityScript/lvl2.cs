using System;
using UnityEngine;

[Serializable]
public class lvl2 : MonoBehaviour
{
	public virtual void Awake()
	{
		PlayerPrefs.SetInt("SavedLevel2", 2);
		Debug.Log("SavedLevel = 2");
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}

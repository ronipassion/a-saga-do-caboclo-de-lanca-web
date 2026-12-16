using System;
using UnityEngine;

[Serializable]
public class lvl1 : MonoBehaviour
{
	public virtual void Awake()
	{
		PlayerPrefs.SetInt("SavedLevel1", 1);
		Debug.Log("SavedLevel = 1");
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}

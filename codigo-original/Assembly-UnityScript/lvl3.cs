using System;
using UnityEngine;

[Serializable]
public class lvl3 : MonoBehaviour
{
	public virtual void Awake()
	{
		PlayerPrefs.SetInt("SavedLevel3", 3);
		Debug.Log("SavedLevel = 3");
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class lvl4 : MonoBehaviour
{
	public virtual void Awake()
	{
		PlayerPrefs.SetInt("SavedLevel4", 4);
		Debug.Log("SavedLevel = 4");
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}

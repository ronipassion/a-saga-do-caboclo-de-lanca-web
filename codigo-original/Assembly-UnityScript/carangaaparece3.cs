using System;
using UnityEngine;

[Serializable]
public class carangaaparece3 : MonoBehaviour
{
	public virtual void Update()
	{
		if (Input.GetKey("escape"))
		{
			Application.LoadLevel("menu");
		}
		if (Input.GetKey("joystick button 1"))
		{
			Application.LoadLevel("menu");
		}
	}

	public virtual void Main()
	{
	}
}

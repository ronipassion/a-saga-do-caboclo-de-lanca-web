using System;
using UnityEngine;

[Serializable]
public class carangaaparece2 : MonoBehaviour
{
	public GameObject on;

	public virtual void Update()
	{
		if (Input.GetKeyDown("s"))
		{
			on.gameObject.active = true;
		}
		if (Input.GetKeyUp("s"))
		{
			on.gameObject.active = false;
		}
		if (Input.GetKeyDown("joystick button 1"))
		{
			on.gameObject.active = true;
		}
		if (Input.GetKeyUp("joystick button 1"))
		{
			on.gameObject.active = false;
		}
		if (Input.GetKeyDown("joystick button 5"))
		{
			on.gameObject.active = true;
		}
		if (Input.GetKeyUp("joystick button 5"))
		{
			on.gameObject.active = false;
		}
	}

	public virtual void entendi()
	{
		on.gameObject.active = true;
	}

	public virtual void talig()
	{
		on.gameObject.active = false;
	}

	public virtual void Main()
	{
	}
}

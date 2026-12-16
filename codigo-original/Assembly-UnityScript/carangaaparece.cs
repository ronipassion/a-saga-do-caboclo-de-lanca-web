using System;
using UnityEngine;

[Serializable]
public class carangaaparece : MonoBehaviour
{
	public GameObject on;

	public GameObject off;

	public GameObject off1;

	public virtual void OnTriggerStay2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			if (Input.GetKey("d"))
			{
				on.gameObject.active = true;
				off.gameObject.active = false;
				off1.gameObject.active = false;
			}
			mobile();
			if (Input.GetKey("joystick button 3"))
			{
				on.gameObject.active = true;
				off.gameObject.active = false;
				off1.gameObject.active = false;
			}
		}
	}

	public virtual void mobile()
	{
		on.gameObject.active = true;
		off.gameObject.active = false;
		off1.gameObject.active = false;
	}

	public virtual void Main()
	{
	}
}

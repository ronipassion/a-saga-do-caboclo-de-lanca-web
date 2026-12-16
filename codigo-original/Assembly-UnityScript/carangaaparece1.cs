using System;
using UnityEngine;

[Serializable]
public class carangaaparece1 : MonoBehaviour
{
	public GameObject on;

	public GameObject off;

	public GameObject off1;

	public GameObject estrelas;

	public GameObject animatore;

	public GameObject some;

	public virtual void OnTriggerStay2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			on.gameObject.active = true;
			off.gameObject.active = false;
			off1.gameObject.active = false;
			some.gameObject.active = false;
			estrelas.gameObject.active = true;
			((Animator)animatore.GetComponent(typeof(Animator))).enabled = true;
			if (Input.GetKey("joystick button 3"))
			{
				on.gameObject.active = true;
				off.gameObject.active = false;
				off1.gameObject.active = false;
				estrelas.gameObject.active = true;
				some.gameObject.active = false;
				((Animator)animatore.GetComponent(typeof(Animator))).enabled = true;
			}
		}
	}

	public virtual void Main()
	{
	}
}

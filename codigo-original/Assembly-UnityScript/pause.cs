using System;
using UnityEngine;

[Serializable]
public class pause : MonoBehaviour
{
	public GameObject ligando;

	public bool isCreated;

	public Transform som;

	public virtual void Update()
	{
		if (Input.GetKey("escape"))
		{
			Time.timeScale = 0f;
			ligando.gameObject.active = true;
		}
		if (Input.GetKey("joystick button 7"))
		{
			Time.timeScale = 0f;
			ligando.gameObject.active = true;
		}
	}

	public virtual void pause()
	{
	}

	public virtual void voltar()
	{
		Time.timeScale = 1f;
		ligando.gameObject.active = false;
	}

	public virtual void mapa()
	{
		Time.timeScale = 1f;
		Application.LoadLevel("loadingmapa");
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void Main()
	{
	}
}

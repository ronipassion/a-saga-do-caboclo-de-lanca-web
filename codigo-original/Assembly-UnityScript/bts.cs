using System;
using UnityEngine;

[Serializable]
public class bts : MonoBehaviour
{
	public bool isCreated;

	public Transform som;

	public Transform som2;

	public Transform som3;

	public Transform som4;

	public Transform carregando;

	public virtual void nazare()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("casa");
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void olinda()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("loading 1");
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som2, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void noronha()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("loading 2");
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som3, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void recife()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("loading 3");
		if (!isCreated)
		{
			UnityEngine.Object.Instantiate(som4, transform.position, transform.rotation);
			isCreated = true;
		}
	}

	public virtual void lowres()
	{
		Screen.SetResolution(800, 480, fullscreen: false);
	}

	public virtual void highres()
	{
		Screen.SetResolution(1280, 768, fullscreen: false);
	}

	public virtual void mapa()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("mapa");
	}

	public virtual void caruaru()
	{
		carregando.gameObject.active = true;
		Application.LoadLevel("loading 4");
	}

	public virtual void sair()
	{
		Application.Quit();
	}

	public virtual void Main()
	{
	}
}

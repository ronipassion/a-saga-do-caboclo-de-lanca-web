using System;
using UnityEngine;

[Serializable]
public class bts2 : MonoBehaviour
{
	public GameObject off;

	public GameObject grupo;

	public GameObject grupoff;

	public GameObject agradece;

	public GameObject renderon;

	public GameObject renderoff;

	public virtual void sim()
	{
		if (ScoreMoeda.scoremoeda >= 100)
		{
			ScoreMoeda.scoremoeda -= 100;
			PlayerPrefs.DeleteKey("moeda");
			grupo.gameObject.active = true;
			grupoff.gameObject.active = false;
			renderon.gameObject.active = true;
			agradece.gameObject.active = true;
			renderoff.gameObject.active = false;
			off.gameObject.active = false;
		}
	}

	public virtual void nao()
	{
		off.gameObject.active = false;
	}

	public virtual void Main()
	{
	}
}

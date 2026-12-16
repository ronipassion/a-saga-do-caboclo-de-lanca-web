using System;
using UnityEngine;

[Serializable]
public class bts1 : MonoBehaviour
{
	public GameObject off;

	public GameObject agradece;

	public GameObject renderon;

	public GameObject renderoff;

	public virtual void sim()
	{
		if (ScoreMoeda.scoremoeda >= 30)
		{
			ScoreMoeda.scoremoeda -= 30;
			PlayerPrefs.DeleteKey("moeda");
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

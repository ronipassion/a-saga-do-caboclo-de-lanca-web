using System;
using UnityEngine;

[Serializable]
public class ScoreMoeda2 : MonoBehaviour
{
	[NonSerialized]
	public static int scoremoeda;

	public virtual void Awake()
	{
	}

	public virtual void Start()
	{
		scoremoeda = PlayerPrefs.GetInt("moeda");
	}

	public virtual void Update()
	{
		teste();
	}

	public virtual void OnGUI()
	{
	}

	public virtual void teste()
	{
		if (scoremoeda > PlayerPrefs.GetInt("moeda"))
		{
			PlayerPrefs.SetInt("moeda", scoremoeda);
		}
	}

	public virtual void Main()
	{
	}
}

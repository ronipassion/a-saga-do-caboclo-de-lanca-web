using System;
using UnityEngine;

[Serializable]
public class pegandoCAJU : MonoBehaviour
{
	public GameObject go;

	public GameObject efeito;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			ScoreMoeda1.moedaview++;
			ScoreMoeda.scoremoeda++;
			ScoreMoeda2.scoremoeda++;
			UnityEngine.Object.Instantiate(efeito, transform.position, transform.rotation);
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}

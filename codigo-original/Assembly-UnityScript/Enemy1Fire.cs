using System;
using UnityEngine;

[Serializable]
public class Enemy1Fire : MonoBehaviour
{
	public float fireFreq;

	public GameObject enemyLaser;

	public GameObject efeito;

	private float lastShot;

	public virtual void Update()
	{
		if (!(Time.time <= lastShot + fireFreq))
		{
			Fire();
		}
	}

	public virtual void Fire()
	{
		lastShot = Time.time;
		UnityEngine.Object.Instantiate(enemyLaser, transform.position, transform.rotation);
		UnityEngine.Object.Instantiate(efeito, transform.position, transform.rotation);
	}

	public virtual void Main()
	{
	}
}

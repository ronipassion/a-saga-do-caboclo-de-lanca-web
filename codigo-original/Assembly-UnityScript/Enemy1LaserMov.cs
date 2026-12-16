using System;
using UnityEngine;

[Serializable]
public class Enemy1LaserMov : MonoBehaviour
{
	public float laserSpeed;

	public virtual void Update()
	{
		transform.Translate(Vector3.right * laserSpeed * Time.deltaTime);
		if (!(transform.position.y >= -50f))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}

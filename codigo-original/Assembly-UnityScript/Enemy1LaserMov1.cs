using System;
using UnityEngine;

[Serializable]
public class Enemy1LaserMov1 : MonoBehaviour
{
	public float laserSpeed;

	public virtual void Update()
	{
		transform.Translate(Vector3.down * laserSpeed * Time.deltaTime);
		if (!(transform.position.y >= -50f))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}

using System;
using UnityEngine;

[Serializable]
public class ColisaoBalaEnemy1 : MonoBehaviour
{
	public GameObject efeito;

	public virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "colisao")
		{
			UnityEngine.Object.Instantiate(efeito, transform.position, transform.rotation);
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}

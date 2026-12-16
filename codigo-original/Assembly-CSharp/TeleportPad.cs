using UnityEngine;

public class TeleportPad : MonoBehaviour
{
	public int code;

	private float disableTimer;

	public GameObject caju;

	private void update()
	{
		if (disableTimer > 0f)
		{
			disableTimer -= Time.deltaTime;
		}
	}

	private void OnTriggerEnter2D(Collider2D collider)
	{
		if (!(collider.gameObject.name == "Player") || !(disableTimer <= 0f))
		{
			return;
		}
		caju.SetActive(value: true);
		TeleportPad[] array = Object.FindObjectsOfType<TeleportPad>();
		foreach (TeleportPad teleportPad in array)
		{
			if (teleportPad.code == code && teleportPad != this)
			{
				teleportPad.disableTimer = 2f;
				Vector3 position = teleportPad.gameObject.transform.position;
				position.y += 2f;
				collider.gameObject.transform.position = position;
			}
		}
	}
}

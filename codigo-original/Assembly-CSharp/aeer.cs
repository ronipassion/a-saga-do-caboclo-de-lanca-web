using UnityEngine;

public class aeer : MonoBehaviour
{
	public float radius = 10f;

	public float speed = 1f;

	public bool offsetIsCenter = true;

	public Vector3 offset;

	private void Start()
	{
		if (offsetIsCenter)
		{
			offset = base.transform.position;
		}
	}

	private void Update()
	{
		base.transform.position = new Vector3(radius * Mathf.Cos(Time.time * speed) + offset.x, radius * Mathf.Sin(Time.time * speed) + offset.y, offset.z);
	}
}

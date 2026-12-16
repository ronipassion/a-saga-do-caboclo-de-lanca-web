using UnityEngine;

public class AiZ : MonoBehaviour
{
	public Transform target;

	public float speed = 3f;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.LookAt(target.position);
		base.transform.Rotate(new Vector2(0f, -90f), Space.Self);
		if (Vector3.Distance(base.transform.position, target.position) > 1f)
		{
			base.transform.Translate(new Vector3(speed * Time.deltaTime, 0f, 0f));
		}
	}
}

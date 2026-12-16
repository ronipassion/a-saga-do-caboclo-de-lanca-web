using UnityEngine;

public class FollowCamera : MonoBehaviour
{
	public float interpVelocity;

	public float minDistance;

	public float followDistance;

	public GameObject target;

	public Vector3 offset;

	private Vector3 targetPos;

	private void Start()
	{
		targetPos = base.transform.position;
	}

	private void FixedUpdate()
	{
		if ((bool)target)
		{
			Vector3 position = base.transform.position;
			position.z = target.transform.position.z;
			Vector3 vector = target.transform.position - position;
			interpVelocity = vector.magnitude * 5f;
			targetPos = base.transform.position + vector.normalized * interpVelocity * Time.deltaTime;
			base.transform.position = Vector3.Lerp(base.transform.position, targetPos + offset, 0.25f);
		}
	}
}

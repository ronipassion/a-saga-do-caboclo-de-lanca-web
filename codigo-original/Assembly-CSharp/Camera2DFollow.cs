using UnityEngine;

public class Camera2DFollow : MonoBehaviour
{
	public Transform target;

	public float damping = 1f;

	public float lookAheadFactor = 3f;

	public float lookAheadReturnSpeed = 0.5f;

	public float lookAheadMoveThreshold = 0.1f;

	public float yPosRestriction = -1f;

	private float offsetZ;

	private Vector3 lastTargetPosition;

	private Vector3 currentVelocity;

	private Vector3 lookAheadPos;

	private float nextTimeToSearch;

	private void Start()
	{
		lastTargetPosition = target.position;
		offsetZ = (base.transform.position - target.position).z;
		base.transform.parent = null;
	}

	private void Update()
	{
		if (target == null)
		{
			FindPlayer();
			return;
		}
		float x = (target.position - lastTargetPosition).x;
		if (Mathf.Abs(x) > lookAheadMoveThreshold)
		{
			lookAheadPos = lookAheadFactor * Vector3.right * Mathf.Sign(x);
		}
		else
		{
			lookAheadPos = Vector3.MoveTowards(lookAheadPos, Vector3.zero, Time.deltaTime * lookAheadReturnSpeed);
		}
		Vector3 vector = target.position + lookAheadPos + Vector3.forward * offsetZ;
		Vector3 vector2 = Vector3.SmoothDamp(base.transform.position, vector, ref currentVelocity, damping);
		vector2 = new Vector3(vector2.x, Mathf.Clamp(vector2.y, yPosRestriction, float.PositiveInfinity), vector2.z);
		base.transform.position = vector2;
		lastTargetPosition = target.position;
	}

	private void FindPlayer()
	{
		if (nextTimeToSearch <= Time.time)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				target = gameObject.transform;
			}
			nextTimeToSearch = Time.time + 0.5f;
		}
	}
}

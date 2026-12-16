using System;
using UnityEngine;

[Serializable]
public class camerafollowY : MonoBehaviour
{
	public GameObject cameraTarget;

	public float smoothTime;

	public bool cameraFollowX;

	public bool cameraFollowY;

	public bool cameraFollowHeight;

	public float cameraHeight;

	public Vector2 velocity;

	private Transform thisTransform;

	public camerafollowY()
	{
		smoothTime = 0.1f;
		cameraFollowX = true;
		cameraFollowY = true;
		cameraHeight = 2.5f;
	}

	public virtual void Start()
	{
		thisTransform = transform;
	}

	public virtual void Update()
	{
		if (cameraFollowX)
		{
			float x = Mathf.SmoothDamp(thisTransform.position.x, cameraTarget.transform.position.x, ref velocity.x, smoothTime);
			Vector3 position = thisTransform.position;
			float num = (position.x = x);
			Vector3 vector2 = (thisTransform.position = position);
		}
		if (cameraFollowY)
		{
			float y = Mathf.SmoothDamp(thisTransform.position.y, cameraTarget.transform.position.y, ref velocity.y, smoothTime);
			Vector3 position2 = thisTransform.position;
			float num2 = (position2.y = y);
			Vector3 vector4 = (thisTransform.position = position2);
		}
		if (!cameraFollowY && cameraFollowHeight)
		{
			float y2 = cameraHeight;
			Vector3 position3 = GetComponent<Camera>().transform.position;
			float num3 = (position3.y = y2);
			Vector3 vector6 = (GetComponent<Camera>().transform.position = position3);
		}
	}

	public virtual void Main()
	{
	}
}

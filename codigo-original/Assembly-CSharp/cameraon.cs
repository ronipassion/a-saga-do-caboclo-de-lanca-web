using UnityEngine;

public class cameraon : MonoBehaviour
{
	public GameObject aeer;

	private void OnTriggerStay2D(Collider2D col)
	{
		if (col.gameObject.tag == "Player")
		{
			aeer.GetComponent<Camera2DFollow>().enabled = true;
		}
	}
}

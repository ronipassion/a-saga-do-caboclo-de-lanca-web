using UnityEngine;

public class cameraoff : MonoBehaviour
{
	public GameObject aeer;

	private void OnTriggerEnter2D(Collider2D col)
	{
		if (col.gameObject.tag == "Player")
		{
			aeer.GetComponent<Camera2DFollow>().enabled = false;
		}
	}
}

using UnityEngine;

public class Parallaxing : MonoBehaviour
{
	public Transform[] backgrounds;

	private float[] parallaxScales;

	public float smoothing = 1f;

	private Transform cam;

	private Vector3 previousCamPos;

	private void Awake()
	{
		cam = Camera.main.transform;
	}

	private void Start()
	{
		previousCamPos = cam.position;
		parallaxScales = new float[backgrounds.Length];
		for (int i = 0; i < backgrounds.Length; i++)
		{
			parallaxScales[i] = backgrounds[i].position.z * -1f;
		}
	}

	private void Update()
	{
		for (int i = 0; i < backgrounds.Length; i++)
		{
			float num = (previousCamPos.x - cam.position.x) * parallaxScales[i];
			float x = backgrounds[i].position.x + num;
			Vector3 b = new Vector3(x, backgrounds[i].position.y, backgrounds[i].position.z);
			backgrounds[i].position = Vector3.Lerp(backgrounds[i].position, b, smoothing * Time.deltaTime);
		}
		previousCamPos = cam.position;
	}
}

using UnityEngine;

public class TargetFrameRate : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Awake()
	{
		Application.targetFrameRate = 200;
	}
}

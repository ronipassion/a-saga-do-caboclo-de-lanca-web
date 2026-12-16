using UnityEngine;
using UnityEngine.UI;

public class timer : MonoBehaviour
{
	private float timeLeft = 10f;

	public Text text;

	public GameObject bomba;

	private void Update()
	{
		timeLeft -= Time.deltaTime;
		text.text = string.Empty + Mathf.Round(timeLeft);
		if (timeLeft < -1f)
		{
			bomba.SetActive(value: true);
		}
	}
}

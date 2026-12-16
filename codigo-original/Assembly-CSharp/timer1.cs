using UnityEngine;
using UnityEngine.UI;

public class timer1 : MonoBehaviour
{
	private float timeLeft = 3f;

	public Text text;

	public GameObject bomba;

	private void Update()
	{
		timeLeft -= Time.deltaTime;
		text.text = string.Empty + Mathf.Round(timeLeft);
		if (timeLeft < 0f)
		{
			bomba.SetActive(value: true);
		}
	}
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class CENANOVO1 : MonoBehaviour
{
	public string levelToLoad;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.tag == "Player")
		{
			SceneManager.LoadScene(levelToLoad);
		}
	}
}

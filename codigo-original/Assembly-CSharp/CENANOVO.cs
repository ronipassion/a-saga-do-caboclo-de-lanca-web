using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CENANOVO : MonoBehaviour
{
	public string levelToLoad;

	private void Start()
	{
		StartCoroutine(aeer());
	}

	private void Update()
	{
	}

	private IEnumerator aeer()
	{
		yield return new WaitForSeconds(4f);
		SceneManager.LoadScene(levelToLoad);
	}
}

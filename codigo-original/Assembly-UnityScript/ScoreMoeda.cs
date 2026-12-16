using System;
using UnityEngine;

[Serializable]
public class ScoreMoeda : MonoBehaviour
{
	[NonSerialized]
	public static int scoremoeda;

	public GUISkin guiSkin;

	[NonSerialized]
	public static bool gameOverScore;

	[NonSerialized]
	public static bool gameOver;

	public Texture2D textureToDisplay;

	public virtual void Awake()
	{
		gameOver = false;
		gameOverScore = true;
	}

	public virtual void Start()
	{
		scoremoeda = PlayerPrefs.GetInt("moeda");
	}

	public virtual void Update()
	{
	}

	public virtual void OnGUI()
	{
		if (gameOver)
		{
		}
		if (gameOverScore)
		{
			float width = Screen.width / 7;
			float height = Screen.width / 7;
			float x = (float)Screen.width / 1.24f;
			float y = Screen.height / 16;
			GUI.skin = guiSkin;
			GUI.Label(new Rect(x, y, width, height), textureToDisplay);
			float width2 = Screen.width / 13;
			float height2 = Screen.width / 13;
			float x2 = (float)Screen.width / 1.15f;
			float y2 = Screen.height / 8;
			GUI.skin = guiSkin;
			GUI.Label(new Rect(x2, y2, width2, height2), scoremoeda.ToString());
		}
		if (scoremoeda > PlayerPrefs.GetInt("moeda"))
		{
			PlayerPrefs.SetInt("moeda", scoremoeda);
		}
	}

	public virtual void Main()
	{
	}
}

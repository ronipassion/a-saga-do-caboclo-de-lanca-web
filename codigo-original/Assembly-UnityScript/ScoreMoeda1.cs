using System;
using UnityEngine;

[Serializable]
public class ScoreMoeda1 : MonoBehaviour
{
	[NonSerialized]
	public static int moedaview;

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
		moedaview = 0;
	}

	public virtual void Start()
	{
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
			float width = Screen.width / 10;
			float height = Screen.width / 10;
			float x = (float)Screen.width / 1.3f;
			float y = Screen.height / 20;
			GUI.contentColor = Color.white;
			GUI.skin = guiSkin;
			GUI.Label(new Rect(x, y, width, height), textureToDisplay);
			float width2 = Screen.width / 10;
			float height2 = Screen.width / 10;
			float x2 = (float)Screen.width / 1.172f;
			float y2 = (float)Screen.height / 7.5f;
			GUI.contentColor = Color.white;
			GUI.skin = guiSkin;
			GUI.Label(new Rect(x2, y2, width2, height2), moedaview.ToString());
		}
	}

	public virtual void Main()
	{
	}
}

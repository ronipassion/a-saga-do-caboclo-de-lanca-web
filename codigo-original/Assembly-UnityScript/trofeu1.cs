using System;
using UnityEngine;

[Serializable]
public class trofeu1 : MonoBehaviour
{
	public virtual void Awake()
	{
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hitInfo = default(RaycastHit);
			if (Physics.Raycast(ray, out hitInfo, 20f) && hitInfo.collider.name == "1" && ScoreMoeda.scoremoeda >= 50)
			{
				ScoreMoeda.scoremoeda -= 50;
				PlayerPrefs.DeleteKey("moeda");
				PlayerPrefs.SetInt("SavedLevel1", 1);
				Debug.Log("SavedLevel = 1");
				Application.LoadLevel("tapioca");
			}
		}
	}

	public virtual void Main()
	{
	}
}

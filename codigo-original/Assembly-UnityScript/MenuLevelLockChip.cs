using System;
using UnityEngine;

[Serializable]
public class MenuLevelLockChip : MonoBehaviour
{
	public GameObject level1;

	public GameObject level2;

	public GameObject level3;

	public GameObject level4;

	public int levelReached1;

	public int levelReached2;

	public int levelReached3;

	public int levelReached4;

	public virtual void Update()
	{
		if (levelReached1 == 1)
		{
			level1.gameObject.active = true;
		}
		else if (levelReached1 != 0)
		{
		}
		if (levelReached2 == 2)
		{
			level2.gameObject.active = true;
		}
		else if (levelReached2 != 0)
		{
		}
		if (levelReached3 == 3)
		{
			level3.gameObject.active = true;
		}
		else if (levelReached3 != 0)
		{
		}
		if (levelReached4 == 4)
		{
			level4.gameObject.active = true;
		}
		else if (levelReached4 != 0)
		{
		}
	}

	public virtual void Main()
	{
		levelReached1 = PlayerPrefs.GetInt("SavedLevel1");
		levelReached2 = PlayerPrefs.GetInt("SavedLevel2");
		levelReached3 = PlayerPrefs.GetInt("SavedLevel3");
		levelReached4 = PlayerPrefs.GetInt("SavedLevel4");
	}
}

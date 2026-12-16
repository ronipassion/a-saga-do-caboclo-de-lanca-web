using System;
using UnityEngine;

[Serializable]
public abstract class APInputButtonPlugin : MonoBehaviour
{
	public abstract bool GetButton();

	public abstract bool GetButtonDown();

	public abstract bool GetButtonUp();
}

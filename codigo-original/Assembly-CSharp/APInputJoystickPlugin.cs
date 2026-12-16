using System;
using UnityEngine;

[Serializable]
public abstract class APInputJoystickPlugin : MonoBehaviour
{
	public abstract float GetAxisX();

	public abstract float GetAxisY();
}

using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(ETCJoystick))]
[AddComponentMenu("Advanced Platformer 2D/Inputs/EasyTouchJoystick")]
public class APEasyTouchJoystick : APInputJoystickPlugin
{
	private ETCJoystick m_joystick;

	private void Awake()
	{
		m_joystick = GetComponent<ETCJoystick>();
	}

	public override float GetAxisX()
	{
		return m_joystick.axisX.axisValue;
	}

	public override float GetAxisY()
	{
		return m_joystick.axisY.axisValue;
	}
}

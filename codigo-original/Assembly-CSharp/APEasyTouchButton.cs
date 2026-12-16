using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(ETCButton))]
[AddComponentMenu("Advanced Platformer 2D/Inputs/EasyTouchButton")]
public class APEasyTouchButton : APInputButtonPlugin
{
	private ETCButton m_button;

	private void Awake()
	{
		m_button = GetComponent<ETCButton>();
	}

	public override bool GetButton()
	{
		return m_button.axis.axisState == ETCAxis.AxisState.Down || m_button.axis.axisState == ETCAxis.AxisState.Press;
	}

	public override bool GetButtonDown()
	{
		return m_button.axis.axisState == ETCAxis.AxisState.Down;
	}

	public override bool GetButtonUp()
	{
		return m_button.axis.axisState == ETCAxis.AxisState.Up;
	}
}

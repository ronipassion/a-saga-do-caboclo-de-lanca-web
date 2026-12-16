using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Advanced Platformer 2D/Inputs/PlayMakerJoystick")]
public class APPlayMakerJoystick : APInputJoystickPlugin
{
	private float m_axisX;

	private float m_axisY;

	public float axisX
	{
		get
		{
			return m_axisX;
		}
		set
		{
			m_axisX = value;
		}
	}

	public float axisY
	{
		get
		{
			return m_axisY;
		}
		set
		{
			m_axisY = value;
		}
	}

	private void Awake()
	{
		m_axisX = 0f;
		m_axisY = 0f;
	}

	private void Update()
	{
		m_axisX = 0f;
		m_axisY = 0f;
	}

	public override float GetAxisX()
	{
		return m_axisX;
	}

	public override float GetAxisY()
	{
		return m_axisY;
	}
}

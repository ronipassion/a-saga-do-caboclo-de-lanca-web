using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Advanced Platformer 2D/Inputs/PlayMakerButton")]
public class APPlayMakerButton : APInputButtonPlugin
{
	private bool m_pushed;

	private uint m_pushFrameCount;

	private bool m_down;

	private bool m_up;

	public bool pushed
	{
		get
		{
			return m_pushed;
		}
		set
		{
			m_pushed = value;
		}
	}

	private void Awake()
	{
		m_pushFrameCount = 0u;
		m_pushed = false;
		m_down = false;
		m_up = false;
	}

	private void Update()
	{
		m_up = false;
		m_down = false;
		if (m_pushed)
		{
			if (m_pushFrameCount == 0)
			{
				m_down = true;
			}
			m_pushFrameCount++;
			m_pushed = false;
		}
		else if (m_pushFrameCount != 0)
		{
			m_pushFrameCount = 0u;
			m_up = true;
		}
	}

	public override bool GetButton()
	{
		return m_pushed || m_down;
	}

	public override bool GetButtonDown()
	{
		return m_down;
	}

	public override bool GetButtonUp()
	{
		return m_up;
	}
}

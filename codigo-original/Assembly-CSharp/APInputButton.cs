using System;
using UnityEngine;

[Serializable]
public class APInputButton
{
	public string m_name;

	public APInputButtonPlugin m_plugin;

	public string[] m_holders;

	public string[] m_releasers;

	public APInputConstrainedAxis[] m_axis;

	private bool m_bDown;

	private bool m_bUp;

	private float m_timeDown;

	public static float m_downPushDuration = 0.1f;

	public APInputButton()
	{
		m_bDown = false;
		m_bUp = false;
		m_timeDown = 0f;
	}

	public bool IsSpecified()
	{
		return !string.IsNullOrEmpty(m_name) || m_plugin != null;
	}

	public bool Holders()
	{
		string[] holders = m_holders;
		foreach (string text in holders)
		{
			if (!string.IsNullOrEmpty(text) && !Input.GetButton(text))
			{
				return false;
			}
		}
		return true;
	}

	public bool Releasers()
	{
		string[] releasers = m_releasers;
		foreach (string text in releasers)
		{
			if (!string.IsNullOrEmpty(text) && Input.GetButton(text))
			{
				return false;
			}
		}
		return true;
	}

	public bool AllAxisConstraintsValid()
	{
		APInputConstrainedAxis[] axis = m_axis;
		foreach (APInputConstrainedAxis aPInputConstrainedAxis in axis)
		{
			if (!aPInputConstrainedAxis.IsConstraintValid())
			{
				return false;
			}
		}
		return true;
	}

	public bool GetButton()
	{
		bool flag = !string.IsNullOrEmpty(m_name) && Input.GetButton(m_name) && Holders() && Releasers() && AllAxisConstraintsValid();
		if (m_plugin != null)
		{
			flag |= m_plugin.GetButton();
		}
		return flag;
	}

	public bool GetButtonDown()
	{
		return m_bDown;
	}

	public bool GetButtonUp()
	{
		return m_bUp;
	}

	public void Refresh(bool bSet, bool bAutoFire = false)
	{
		if (bSet)
		{
			if (InternalGetButtonDown())
			{
				m_bDown = true;
				m_timeDown = Time.time;
			}
			if (InternalGetButtonUp())
			{
				m_bUp = true;
			}
		}
		else
		{
			if (Time.time >= m_timeDown + m_downPushDuration && (!bAutoFire || !GetButton()))
			{
				m_bDown = false;
			}
			m_bUp = false;
		}
	}

	private bool InternalGetButtonDown()
	{
		bool flag = !string.IsNullOrEmpty(m_name) && Input.GetButtonDown(m_name) && Holders() && Releasers() && AllAxisConstraintsValid();
		if (m_plugin != null)
		{
			flag |= m_plugin.GetButtonDown();
		}
		return flag;
	}

	private bool InternalGetButtonUp()
	{
		bool flag = !string.IsNullOrEmpty(m_name) && Input.GetButtonUp(m_name);
		if (m_plugin != null)
		{
			flag |= m_plugin.GetButtonUp();
		}
		return flag;
	}
}

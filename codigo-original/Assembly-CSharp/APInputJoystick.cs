using System;
using UnityEngine;

[Serializable]
public class APInputJoystick
{
	public string m_name = "axis";

	public float m_acceleration = 10f;

	public float m_deceleration = 10f;

	public bool m_snap = true;

	public bool m_forceDigital = true;

	public float m_deadZone = 0.3f;

	public APInputJoystickPlugin m_plugin;

	[HideInInspector]
	public bool m_horizontal = true;

	private float m_value;

	private float m_forcedValue = float.MinValue;

	public bool isHorizontal => m_horizontal;

	public APInputJoystick(string sName, bool bHorizontal)
	{
		m_name = sName;
		m_horizontal = bHorizontal;
	}

	public void ResetValue(float fValue)
	{
		m_value = Mathf.Clamp(fValue, -1f, 1f);
	}

	public void Update(float dt)
	{
		m_value = Update(m_value, GetValue(), m_snap, m_acceleration, m_deceleration, dt);
		m_value = Mathf.Clamp(m_value, -1f, 1f);
	}

	public static float Update(float fCurValue, float fNewVal, bool bSnap, float fAccel, float fDecel, float dt)
	{
		float num = Mathf.Sign(fNewVal);
		float num2 = Mathf.Sign(fCurValue);
		if (bSnap && fNewVal != 0f && num != num2)
		{
			fCurValue = 0f;
		}
		float num3 = fNewVal - fCurValue;
		num3 = ((fCurValue >= 0f) ? ((num3 >= 0f) ? Mathf.Min(num3, fAccel * dt) : ((!(num3 < 0f - fCurValue)) ? Mathf.Max(num3, (0f - fDecel) * dt) : ((!(fCurValue > fDecel * dt)) ? (Mathf.Max(num3 + fCurValue, (0f - fAccel) * dt) - fCurValue) : ((0f - fDecel) * dt)))) : ((num3 <= 0f) ? Mathf.Max(num3, (0f - fAccel) * dt) : ((!(num3 > 0f - fCurValue)) ? Mathf.Min(num3, fDecel * dt) : ((!(fCurValue < (0f - fDecel) * dt)) ? (Mathf.Min(num3 + fCurValue, fAccel * dt) - fCurValue) : (fDecel * dt)))));
		return fCurValue + num3;
	}

	public float GetSmoothValue()
	{
		return m_value;
	}

	public float GetValue()
	{
		float num = 0f;
		if (m_forcedValue == float.MinValue)
		{
			if (!string.IsNullOrEmpty(m_name))
			{
				num = Input.GetAxisRaw(m_name);
			}
			if (m_plugin != null)
			{
				float num2 = ((!m_horizontal) ? m_plugin.GetAxisY() : m_plugin.GetAxisX());
				if (Mathf.Abs(num2) > Mathf.Abs(num))
				{
					num = num2;
				}
			}
			if (Mathf.Abs(num) <= m_deadZone)
			{
				num = 0f;
			}
			if (m_forceDigital && num != 0f)
			{
				num = Mathf.Sign(num);
			}
		}
		else
		{
			num = m_forcedValue;
		}
		return num;
	}

	public void SetForcedValue(bool enabled, float value)
	{
		if (enabled)
		{
			m_forcedValue = value;
		}
		else
		{
			m_forcedValue = float.MinValue;
		}
	}
}

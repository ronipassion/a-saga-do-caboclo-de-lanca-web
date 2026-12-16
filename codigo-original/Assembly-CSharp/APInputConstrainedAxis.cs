using System;
using UnityEngine;

[Serializable]
public class APInputConstrainedAxis
{
	public enum Compare
	{
		Equal,
		NotEqual,
		LessThan,
		MoreThan,
		LessOrEqualThan,
		MoreOrEqualThan
	}

	public string m_name;

	public Compare m_compare;

	public float m_value;

	public bool IsConstraintValid()
	{
		if (!string.IsNullOrEmpty(m_name))
		{
			float axisRaw = Input.GetAxisRaw(m_name);
			switch (m_compare)
			{
			case Compare.Equal:
				return axisRaw == m_value;
			case Compare.NotEqual:
				return axisRaw != m_value;
			case Compare.LessThan:
				return axisRaw < m_value;
			case Compare.MoreThan:
				return axisRaw > m_value;
			case Compare.LessOrEqualThan:
				return axisRaw <= m_value;
			case Compare.MoreOrEqualThan:
				return axisRaw >= m_value;
			}
		}
		return true;
	}
}

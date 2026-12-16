using System;
using UnityEngine;

[Serializable]
public class APParallaxScrolling
{
	public float m_Ratio = 1f;

	public float m_RatioVertical;

	public Transform m_Target;

	private float m_StartPosX;

	private float m_initOffsetX;

	private float m_StartPosY;

	private float m_initOffsetY;

	private APCamera m_Camera;

	public void Init(APCamera oCamera)
	{
		m_Camera = oCamera;
		m_StartPosX = ((!(m_Target != null)) ? 0f : m_Target.transform.position.x);
		m_initOffsetX = m_Camera.transform.position.x - m_StartPosX;
		m_StartPosY = ((!(m_Target != null)) ? 0f : m_Target.transform.position.y);
		m_initOffsetY = m_Camera.transform.position.y - m_StartPosY;
	}

	public void Update()
	{
		if ((bool)m_Camera && (bool)m_Target)
		{
			Vector3 position = m_Target.transform.position;
			float x = Mathf.Lerp(m_StartPosX, m_Camera.transform.position.x - m_initOffsetX, m_Ratio);
			float y = Mathf.Lerp(m_StartPosY, m_Camera.transform.position.y - m_initOffsetY, m_RatioVertical);
			m_Target.transform.position = new Vector3(x, y, position.z);
		}
	}
}

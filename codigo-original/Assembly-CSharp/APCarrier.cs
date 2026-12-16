using System;
using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Carrier")]
public class APCarrier : MonoBehaviour
{
	public bool m_animationMode = true;

	private bool m_bNextUpdate;

	private bool m_bUpdate;

	private Vector2 m_prevPos;

	private Quaternion m_prevRot;

	private Vector2 m_nextPos;

	private Quaternion m_nextRot;

	private Vector2 m_linearVel;

	private Vector3 m_angularVel;

	public Vector2 ComputeVelocityAt(Vector2 worldPoint)
	{
		Vector3 rhs = (Vector3)worldPoint - base.transform.position;
		return m_linearVel + (Vector2)Vector3.Cross(m_angularVel, rhs);
	}

	private void Start()
	{
		m_prevPos = base.transform.position;
		m_prevRot = base.transform.rotation;
		m_linearVel = Vector2.zero;
		m_angularVel = Vector3.zero;
		m_bNextUpdate = false;
		m_bUpdate = false;
	}

	private void FixedUpdate()
	{
		if (!m_animationMode)
		{
			UpdateVelocities();
			return;
		}
		if (m_bNextUpdate)
		{
			m_bNextUpdate = false;
			base.transform.position = m_nextPos;
			base.transform.rotation = m_nextRot;
		}
		UpdateVelocities();
		m_bUpdate = true;
	}

	private void Update()
	{
		if (m_animationMode && m_bUpdate)
		{
			m_bUpdate = false;
			m_bNextUpdate = true;
			m_nextPos = base.transform.position;
			m_nextRot = base.transform.rotation;
			base.transform.position = m_prevPos;
			base.transform.rotation = m_prevRot;
		}
	}

	private void UpdateVelocities()
	{
		m_linearVel = ((Vector2)base.transform.position - m_prevPos) / Time.fixedDeltaTime;
		float num = Quaternion.Angle(m_prevRot, base.transform.rotation);
		Vector3 lhs = m_prevRot * Vector3.up;
		Vector3 rhs = base.transform.rotation * Vector3.up;
		if (Vector3.Cross(lhs, rhs).z < 0f)
		{
			num = 0f - num;
		}
		m_angularVel.z = (float)Math.PI / 180f * num / Time.fixedDeltaTime;
		m_prevPos = base.transform.position;
		m_prevRot = base.transform.rotation;
	}
}

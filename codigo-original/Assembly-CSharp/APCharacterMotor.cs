using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[AddComponentMenu("Advanced Platformer 2D/CharacterMotor")]
public class APCharacterMotor : MonoBehaviour
{
	[Serializable]
	public class CharacterRay2D
	{
		public Vector2 m_position = Vector2.zero;

		public float m_penetration;

		public float m_extraDistance = 0.1f;

		public RayHitInfo m_hitInfo;
	}

	[Serializable]
	public struct RayHitInfo
	{
		public Collider2D m_collider;

		public APMaterial m_material;

		public Vector2 m_normal;

		public float m_penetration;
	}

	[Serializable]
	public class AutoBuilder
	{
		public int m_rayCountX = 2;

		public int m_rayCountY = 3;

		public float m_extraDistanceFront = 0.1f;

		public float m_extraDistanceBack = 0.1f;

		public float m_extraDistanceUp = 0.1f;

		public float m_extraDistanceDown = 0.1f;

		public Vector2 m_rayXBoxScale = new Vector2(0.9f, 0.6f);

		public Vector2 m_rayYBoxScale = new Vector2(0f, 0.8f);
	}

	public enum RayType
	{
		Ground,
		Up,
		Front,
		Back
	}

	private class OneWayCollider
	{
		public Collider2D m_collider;

		public bool m_bOverlap;

		public OneWayCollider(Collider2D collider)
		{
			m_collider = collider;
			m_bOverlap = true;
		}
	}

	private class IgnoreCollider
	{
		public Collider2D m_collider;

		public float m_duration;

		public float m_curTime;
	}

	public CharacterRay2D[] m_RaysGround;

	public CharacterRay2D[] m_RaysUp;

	public CharacterRay2D[] m_RaysFront;

	public CharacterRay2D[] m_RaysBack;

	public Vector2 m_velocity = Vector2.zero;

	public bool m_faceRight = true;

	public LayerMask m_rayLayer = -5;

	public bool m_DrawRays;

	public AutoBuilder m_autoBuilder = new AutoBuilder();

	private RaycastHit2D[] m_rayResults = new RaycastHit2D[8];

	private float m_PosErrorMaxVel = 100f;

	private float m_allowedPenetration = 0.01f;

	private BoxCollider2D m_boxCollider;

	private APCharacterController m_character;

	private Rigidbody2D m_rigidBody;

	private Vector2 m_curPos;

	private Vector2 m_posError;

	private bool m_touchGround;

	private bool m_touchHead;

	private bool m_touchFront;

	private bool m_touchBack;

	private Vector2 m_scaleOffset = Vector2.zero;

	private Vector2 m_scale = Vector2.one;

	private Vector2 m_groundNormal;

	private Vector2 m_groundNormalLs;

	private float m_distToGround;

	private GameObject m_groundGameObject;

	private Vector2 m_carrierVel;

	private List<OneWayCollider> m_oneWayColliders = new List<OneWayCollider>();

	private List<IgnoreCollider> m_ignoreColliders = new List<IgnoreCollider>(8);

	public bool TouchGround => m_touchGround;

	public bool TouchHead => m_touchHead;

	public bool TouchFront => m_touchFront;

	public bool TouchBack => m_touchBack;

	public bool FaceRight => m_faceRight;

	public Vector2 ScaleOffset
	{
		get
		{
			return m_scaleOffset;
		}
		set
		{
			m_scaleOffset = value;
		}
	}

	public Vector2 Scale
	{
		get
		{
			return m_scale;
		}
		set
		{
			m_scale = value;
		}
	}

	public Vector2 ComputeVelocityOnGround()
	{
		return ProjectOnGround(m_velocity);
	}

	public BoxCollider2D GetBoxCollider()
	{
		return m_boxCollider;
	}

	public Vector2 GetGroundNormal()
	{
		return m_groundNormal;
	}

	public Vector2 GetGroundNormalLs()
	{
		return m_groundNormalLs;
	}

	public float GetDistanceToGround()
	{
		return m_distToGround;
	}

	public GameObject GetGroundGameObject()
	{
		return m_groundGameObject;
	}

	public Vector2 GetRayPositionWs(CharacterRay2D ray)
	{
		return base.transform.TransformPoint(Vector2.Scale(ray.m_position - m_scaleOffset, m_scale) + m_scaleOffset);
	}

	private void Awake()
	{
		m_boxCollider = GetComponent<BoxCollider2D>();
		m_character = GetComponent<APCharacterController>();
		m_rigidBody = GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		ClearRuntimeValues();
	}

	private void FixedUpdate()
	{
		RefreshIgnoreColliders();
	}

	public void ClearRuntimeValues()
	{
		m_velocity = Vector2.zero;
		m_curPos = Vector2.zero;
		m_posError = Vector2.zero;
		m_touchGround = false;
		m_touchHead = false;
		m_touchFront = false;
		m_touchBack = false;
		m_groundNormal = Vector2.up;
		m_groundNormalLs = Vector2.up;
		m_distToGround = 0f;
		m_scaleOffset = Vector2.zero;
		m_scale = Vector2.one;
		m_groundGameObject = null;
		m_ignoreColliders.Clear();
		m_carrierVel = Vector2.zero;
		m_oneWayColliders.Clear();
	}

	public void AddIgnoreCollider(Collider2D collider, float duration)
	{
		IgnoreCollider ignoreCollider = new IgnoreCollider();
		ignoreCollider.m_collider = collider;
		ignoreCollider.m_duration = duration;
		ignoreCollider.m_curTime = 0f;
		m_ignoreColliders.Add(ignoreCollider);
	}

	private void RefreshIgnoreColliders()
	{
		m_ignoreColliders.ForEach(delegate(IgnoreCollider t)
		{
			t.m_curTime += Time.deltaTime;
		});
		m_ignoreColliders.RemoveAll(ShouldRemoveIgnoreCollider);
	}

	private bool ShouldRemoveIgnoreCollider(IgnoreCollider collider)
	{
		return collider.m_duration > 0f && collider.m_curTime > collider.m_duration;
	}

	public bool IsIgnoredCollider(Collider2D collider)
	{
		return m_ignoreColliders.Exists((IgnoreCollider x) => x.m_collider == collider);
	}

	private Vector2 ProjectOnGround(Vector2 proj)
	{
		Vector2 vector = Vector2.right;
		float f = Vector2.Dot(vector, m_groundNormal);
		if (Mathf.Abs(f) > float.Epsilon)
		{
			Vector3 rhs = Vector3.Cross(vector, m_groundNormal);
			vector = Vector3.Cross(m_groundNormal, rhs);
			vector.Normalize();
		}
		return vector * Vector2.Dot(proj, vector);
	}

	private LayerMask BuildRayLayer()
	{
		LayerMask rayLayer = m_rayLayer;
		if ((bool)m_character && (int)m_character.m_groundAlign.m_oneWayLayer != 0)
		{
			rayLayer.value |= m_character.m_groundAlign.m_oneWayLayer;
		}
		return rayLayer;
	}

	public void Flip()
	{
		m_faceRight = !m_faceRight;
		Vector3 localScale = base.transform.localScale;
		localScale.x *= -1f;
		base.transform.localScale = localScale;
	}

	public void Move()
	{
		Vector2 moveOffset = m_velocity * Time.deltaTime;
		if (m_character.IsCarried())
		{
			m_carrierVel = m_character.GetCarrier().ComputeVelocityAt(base.transform.position);
			moveOffset += m_carrierVel * Time.deltaTime;
		}
		m_curPos = base.transform.position;
		m_posError = Vector2.zero;
		m_touchHead = false;
		m_touchFront = false;
		m_touchBack = false;
		m_oneWayColliders.RemoveAll((OneWayCollider t) => !t.m_bOverlap);
		m_oneWayColliders.ForEach(delegate(OneWayCollider t)
		{
			t.m_bOverlap = false;
		});
		ClearRaysCollisionInfo(m_RaysGround);
		ClearRaysCollisionInfo(m_RaysUp);
		ClearRaysCollisionInfo(m_RaysFront);
		ClearRaysCollisionInfo(m_RaysBack);
		Vector2 curPos = m_curPos;
		bool flag = MoveVertical(ref moveOffset, bDown: false, bCorrectPos: true);
		bool flag2 = MoveHorizontal(ref moveOffset, bFront: true, bCorrectPos: true);
		MoveHorizontal(ref moveOffset, bFront: false, !flag2);
		MoveVertical(ref moveOffset, bDown: true, !flag);
		if (Time.deltaTime > Mathf.Epsilon)
		{
			m_rigidBody.velocity = (m_curPos - curPos) / Time.deltaTime;
			m_velocity = (m_curPos - curPos - m_posError) / Time.deltaTime;
		}
		else
		{
			m_rigidBody.velocity = Vector2.zero;
			m_velocity = Vector2.zero;
		}
		if (m_DrawRays)
		{
			Vector3 vector = m_rigidBody.velocity;
			Debug.DrawLine(base.transform.position, base.transform.position + vector, Color.green);
		}
	}

	private void ClearRaysCollisionInfo(CharacterRay2D[] rays)
	{
		foreach (CharacterRay2D characterRay2D in rays)
		{
			characterRay2D.m_hitInfo.m_collider = null;
			characterRay2D.m_hitInfo.m_material = null;
		}
	}

	public bool IsOneWayGround(Collider2D collider)
	{
		int num = 1 << collider.gameObject.layer;
		return (bool)m_character && (m_character.m_groundAlign.m_oneWayLayer.value & num) != 0;
	}

	public bool IgnoreOnOneWayGround()
	{
		bool result = false;
		CharacterRay2D[] raysGround = m_RaysGround;
		foreach (CharacterRay2D characterRay2D in raysGround)
		{
			if (characterRay2D.m_hitInfo.m_collider != null && characterRay2D.m_hitInfo.m_penetration < 0.1f && IsOneWayGround(characterRay2D.m_hitInfo.m_collider))
			{
				result = true;
				AddIgnoreCollider(characterRay2D.m_hitInfo.m_collider, 0.5f);
			}
		}
		return result;
	}

	private bool MoveVertical(ref Vector2 moveOffset, bool bDown, bool bCorrectPos)
	{
		bool flag = false;
		float num = 0f;
		Vector2 vector = ((!bDown) ? base.transform.up : (-base.transform.up));
		float num2 = Vector2.Dot(moveOffset, vector);
		float num3 = Mathf.Abs(num2);
		bool flag2 = num2 > 0f;
		float num4 = 0f;
		float num5 = float.MaxValue;
		Vector2 vector2 = base.transform.position;
		base.transform.position = m_curPos;
		if (bDown)
		{
			m_touchGround = false;
			m_groundGameObject = null;
			m_distToGround = 0f;
		}
		CharacterRay2D[] array = ((!bDown) ? m_RaysUp : m_RaysGround);
		CharacterRay2D[] array2 = array;
		foreach (CharacterRay2D characterRay2D in array2)
		{
			float num6 = characterRay2D.m_penetration * Mathf.Abs(base.transform.lossyScale.y) * m_scale.y;
			float num7 = num6 + Mathf.Max(characterRay2D.m_extraDistance, 1f);
			if (flag2)
			{
				num7 += Mathf.Abs(num2);
			}
			Vector2 rayPositionWs = GetRayPositionWs(characterRay2D);
			if (m_DrawRays)
			{
				Debug.DrawLine(rayPositionWs, rayPositionWs + vector * num7);
			}
			int num8 = Physics2D.RaycastNonAlloc(rayPositionWs, vector, m_rayResults, num7, BuildRayLayer());
			float num9 = float.MaxValue;
			for (int j = 0; j < num8; j++)
			{
				RaycastHit2D hit = m_rayResults[j];
				if (hit.rigidbody == m_rigidBody || (hit.collider != null && (hit.collider.isTrigger || IsIgnoredCollider(hit.collider))))
				{
					continue;
				}
				float num10 = hit.fraction * num7;
				float num11 = num10 - num6;
				APMaterial aPMaterial = null;
				if (hit.collider != null)
				{
					if (IsOneWayGround(hit.collider))
					{
						HandleOneWayGround(num11, num6, hit.collider);
						if (!bDown || (bDown && (hit.normal.y < 0f || m_oneWayColliders.Exists((OneWayCollider x) => x.m_collider == hit.collider))))
						{
							continue;
						}
					}
					aPMaterial = hit.collider.GetComponent<APMaterial>();
					APHitable component = hit.collider.GetComponent<APHitable>();
					if ((bool)component && (bool)m_character && !component.OnCharacterTouch(m_character, (!bDown) ? RayType.Up : RayType.Ground, hit, num11, aPMaterial))
					{
						continue;
					}
				}
				if (hit.fraction == 0f)
				{
					continue;
				}
				Vector2 vector3 = base.transform.InverseTransformDirection(hit.normal);
				if ((bDown && vector3.y <= 0f) || (!bDown && vector3.y >= 0f))
				{
					continue;
				}
				if (m_DrawRays)
				{
					Debug.DrawLine(hit.point, hit.point + hit.normal * 0.1f, Color.red);
				}
				if (num11 + m_allowedPenetration < num)
				{
					flag = true;
					num = num11;
				}
				if (flag2)
				{
					num3 = Mathf.Min(num3, num10 - num6);
					num3 = Mathf.Max(0f, num3);
				}
				if (bDown)
				{
					m_touchGround = true;
					if (num11 < num5)
					{
						m_groundNormal = hit.normal;
						num5 = num11;
						m_groundGameObject = hit.collider.gameObject;
						m_distToGround = num11;
						if (aPMaterial != null)
						{
							num4 = Mathf.Max(num4, aPMaterial.m_groundBounciness);
						}
					}
				}
				else
				{
					m_touchHead = true;
				}
				if (hit.fraction < num9)
				{
					num9 = hit.fraction;
					characterRay2D.m_hitInfo.m_collider = hit.collider;
					characterRay2D.m_hitInfo.m_normal = hit.normal;
					characterRay2D.m_hitInfo.m_penetration = num11;
					characterRay2D.m_hitInfo.m_material = aPMaterial;
				}
			}
		}
		Vector2 curPos = m_curPos;
		if (flag2)
		{
			moveOffset += vector * (num3 - num2);
			m_curPos += vector * num3;
			if (m_character.IsCarried())
			{
				float num12 = Vector2.Dot(m_carrierVel, vector);
				m_posError += vector * num12 * Time.deltaTime;
			}
		}
		if (flag && bCorrectPos)
		{
			Vector2 vector4 = Mathf.Max(num, (0f - m_PosErrorMaxVel) * Time.deltaTime) * vector;
			m_curPos += vector4;
			m_posError += vector4;
		}
		if (bDown && m_touchGround)
		{
			m_groundNormalLs = base.transform.InverseTransformDirection(m_groundNormal);
			m_distToGround += Vector2.Dot(curPos - m_curPos, vector);
		}
		if (bDown)
		{
			CharacterRay2D[] raysGround = m_RaysGround;
			foreach (CharacterRay2D characterRay2D2 in raysGround)
			{
				if ((bool)characterRay2D2.m_hitInfo.m_collider)
				{
					characterRay2D2.m_hitInfo.m_penetration += Vector2.Dot(curPos - m_curPos, vector);
				}
			}
		}
		else
		{
			CharacterRay2D[] raysUp = m_RaysUp;
			foreach (CharacterRay2D characterRay2D3 in raysUp)
			{
				if ((bool)characterRay2D3.m_hitInfo.m_collider)
				{
					characterRay2D3.m_hitInfo.m_penetration += Vector2.Dot(curPos - m_curPos, vector);
				}
			}
		}
		if (m_distToGround < 0.01f && num4 > 0f)
		{
			Vector2 groundNormal = m_groundNormal;
			m_character.AddImpulse(groundNormal * num4 * 30f);
		}
		base.transform.position = vector2;
		return flag;
	}

	private bool MoveHorizontal(ref Vector2 moveOffset, bool bFront, bool bCorrectPos)
	{
		bool flag = false;
		float num = 0f;
		bool flag2 = (m_faceRight && bFront) || (!m_faceRight && !bFront);
		Vector2 vector = ((!flag2) ? (-base.transform.right) : base.transform.right);
		float num2 = Vector2.Dot(moveOffset, vector);
		bool flag3 = num2 > 0f;
		float num3 = Mathf.Abs(num2);
		Vector2 vector2 = base.transform.position;
		base.transform.position = m_curPos;
		CharacterRay2D[] array = ((!bFront) ? m_RaysBack : m_RaysFront);
		CharacterRay2D[] array2 = array;
		foreach (CharacterRay2D characterRay2D in array2)
		{
			float num4 = characterRay2D.m_penetration * Mathf.Abs(base.transform.lossyScale.x) * m_scale.x;
			float num5 = num4 + characterRay2D.m_extraDistance;
			if (flag3)
			{
				num5 += Mathf.Abs(num2);
			}
			Vector2 rayPositionWs = GetRayPositionWs(characterRay2D);
			if (m_DrawRays)
			{
				Debug.DrawLine(rayPositionWs, rayPositionWs + vector * num5);
			}
			int num6 = Physics2D.RaycastNonAlloc(rayPositionWs, vector, m_rayResults, num5, BuildRayLayer());
			float num7 = float.MaxValue;
			for (int j = 0; j < num6; j++)
			{
				RaycastHit2D hit = m_rayResults[j];
				if (hit.rigidbody == m_rigidBody || (hit.collider != null && (hit.collider.isTrigger || IsIgnoredCollider(hit.collider))))
				{
					continue;
				}
				float num8 = hit.fraction * num5;
				float num9 = num8 - num4;
				APMaterial aPMaterial = null;
				if (hit.collider != null)
				{
					if (IsOneWayGround(hit.collider))
					{
						HandleOneWayGround(num9, num4, hit.collider);
						continue;
					}
					aPMaterial = hit.collider.GetComponent<APMaterial>();
					APHitable component = hit.collider.GetComponent<APHitable>();
					if ((bool)component && (bool)m_character && !component.OnCharacterTouch(m_character, (!bFront) ? RayType.Back : RayType.Front, hit, num9, aPMaterial))
					{
						continue;
					}
				}
				if (hit.fraction == 0f)
				{
					continue;
				}
				Vector2 vector3 = base.transform.InverseTransformDirection(hit.normal);
				if ((!flag2 || !(vector3.x > 0f)) && (flag2 || !(vector3.x < 0f)))
				{
					if (m_DrawRays)
					{
						Debug.DrawLine(hit.point, hit.point + hit.normal * 0.1f, Color.red);
					}
					if (bFront)
					{
						m_touchFront = true;
					}
					else
					{
						m_touchBack = true;
					}
					if (num9 + m_allowedPenetration < num)
					{
						flag = true;
						num = num9;
					}
					if (hit.fraction < num7)
					{
						num7 = hit.fraction;
						characterRay2D.m_hitInfo.m_collider = hit.collider;
						characterRay2D.m_hitInfo.m_normal = hit.normal;
						characterRay2D.m_hitInfo.m_penetration = num9;
						characterRay2D.m_hitInfo.m_material = aPMaterial;
					}
					if (flag3)
					{
						num3 = Mathf.Min(num3, num8 - num4);
						num3 = Mathf.Max(0f, num3);
					}
				}
			}
		}
		Vector2 curPos = m_curPos;
		if (flag3)
		{
			moveOffset += vector * (num3 - num2);
			m_curPos += vector * num3;
			if (m_character.IsCarried())
			{
				float num10 = Vector2.Dot(m_carrierVel, vector);
				m_posError += vector * num10 * Time.deltaTime;
			}
		}
		if (flag && bCorrectPos)
		{
			Vector2 vector4 = Mathf.Max(num, (0f - m_PosErrorMaxVel) * Time.deltaTime) * vector;
			m_curPos += vector4;
			m_posError += vector4;
		}
		if (bFront)
		{
			CharacterRay2D[] raysFront = m_RaysFront;
			foreach (CharacterRay2D characterRay2D2 in raysFront)
			{
				if ((bool)characterRay2D2.m_hitInfo.m_collider)
				{
					characterRay2D2.m_hitInfo.m_penetration += Vector2.Dot(curPos - m_curPos, vector);
				}
			}
		}
		else
		{
			CharacterRay2D[] raysBack = m_RaysBack;
			foreach (CharacterRay2D characterRay2D3 in raysBack)
			{
				if ((bool)characterRay2D3.m_hitInfo.m_collider)
				{
					characterRay2D3.m_hitInfo.m_penetration += Vector2.Dot(curPos - m_curPos, vector);
				}
			}
		}
		base.transform.position = vector2;
		return flag;
	}

	private void HandleOneWayGround(float fPen, float fRayPen, Collider2D collider)
	{
		if (fPen < 0f)
		{
			OneWayCollider oneWayCollider = m_oneWayColliders.Find((OneWayCollider x) => x.m_collider == collider);
			if (oneWayCollider != null)
			{
				oneWayCollider.m_bOverlap = true;
			}
			else if (fPen < -0.75f * fRayPen)
			{
				m_oneWayColliders.Add(new OneWayCollider(collider));
			}
		}
	}
}

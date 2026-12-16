using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[AddComponentMenu("Advanced Platformer 2D/Jumper")]
public class APJumper : MonoBehaviour
{
	public enum EImpulseMode
	{
		Impulse,
		Jump
	}

	public EImpulseMode m_mode;

	public float m_impulsePower = 20f;

	public float m_impulseDirection = 90f;

	public float m_jumpMinHeight = 3f;

	public float m_jumpMaxHeight = 4f;

	public string m_animation = "Impulse";

	private bool m_playing;

	private Animator m_anim;

	private int m_animHash;

	private void Awake()
	{
		m_anim = GetComponent<Animator>();
	}

	private void ClearRuntimeValues()
	{
		m_playing = false;
		m_animHash = Animator.StringToHash(m_animation);
	}

	private void Start()
	{
		ClearRuntimeValues();
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (!base.enabled)
		{
			return;
		}
		if (m_playing)
		{
			float normalizedTime = m_anim.GetCurrentAnimatorStateInfo(0).normalizedTime;
			if (!(normalizedTime >= 1f))
			{
				return;
			}
			m_playing = false;
		}
		APCharacterController component = otherCollider.GetComponent<APCharacterController>();
		if (component != null)
		{
			m_playing = true;
			m_anim.Play(m_animHash, 0, 0f);
			if (m_mode == EImpulseMode.Impulse)
			{
				float f = -(float)Math.PI / 180f * m_impulseDirection;
				Vector2 vector = new Vector2(Mathf.Cos(f), 0f - Mathf.Sin(f));
				vector = base.transform.TransformDirection(vector);
				Vector2 velocity = component.GetVelocity();
				float num = Vector2.Dot(velocity, vector);
				velocity += vector * (m_impulsePower - num);
				component.SetVelocity(velocity);
			}
			else
			{
				component.Jump(m_jumpMinHeight, m_jumpMaxHeight);
			}
		}
	}
}

using UnityEngine;

[AddComponentMenu("Advanced Platformer 2D/Samples/APSampleAudio")]
public class APSampleAudio : APCharacterEventListener
{
	public AudioSource m_jump;

	private APCharacterController m_character;

	private void Awake()
	{
		m_character = Object.FindObjectOfType<APCharacterController>();
	}

	private void Start()
	{
		if ((bool)m_character)
		{
			m_character.EventListeners.Add(this);
		}
	}

	public override void OnJump()
	{
		m_jump.Play();
	}
}

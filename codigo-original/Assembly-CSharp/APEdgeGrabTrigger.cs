using UnityEngine;

public class APEdgeGrabTrigger : MonoBehaviour
{
	private APCharacterController m_character;

	public void SetCharacter(APCharacterController character)
	{
		m_character = character;
	}

	private void HandleEdgeGrab(Collider2D otherCollider)
	{
		if (!m_character || !m_character.m_edgeGrab.m_enabled || m_character.IsNewStateRequested() || m_character.IsControlled)
		{
			return;
		}
		APEdgeGrab component = otherCollider.GetComponent<APEdgeGrab>();
		if (component == null)
		{
			return;
		}
		APCharacterController.State[] array = new APCharacterController.State[6]
		{
			APCharacterController.State.Crouch,
			APCharacterController.State.Standard,
			APCharacterController.State.Attack,
			APCharacterController.State.Glide,
			APCharacterController.State.WallSlide,
			APCharacterController.State.Shift
		};
		APCharacterController.State state = m_character.GetState();
		bool flag = false;
		APCharacterController.State[] array2 = array;
		foreach (APCharacterController.State state2 in array2)
		{
			if (state == state2)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			component.TryTakeControl(m_character, otherCollider);
		}
	}

	public void OnTriggerStay2D(Collider2D otherCollider)
	{
		HandleEdgeGrab(otherCollider);
	}

	public void OnTriggerEnter2D(Collider2D otherCollider)
	{
		HandleEdgeGrab(otherCollider);
	}
}

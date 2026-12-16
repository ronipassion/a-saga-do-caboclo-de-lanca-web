public abstract class APFsm
{
	private static uint mc_noState = uint.MaxValue;

	private uint m_oCurrentState;

	private uint m_oRequestedState;

	private uint m_oPreviousState;

	private float m_fDeltaTime;

	private float m_fCurrentTime;

	private bool m_bIsInUpdate;

	public APFsm()
	{
		m_oCurrentState = mc_noState;
		m_oRequestedState = mc_noState;
		m_oPreviousState = mc_noState;
		m_fCurrentTime = 0f;
		m_fDeltaTime = 0f;
		m_bIsInUpdate = false;
	}

	public abstract void OnStateUpdate(APFsmStateEvent a_oEvent, uint a_oState);

	public void StartFsm(uint a_newState)
	{
		SetRequestedState(a_newState);
	}

	public void UpdateFsm(float a_fDeltaTime)
	{
		m_bIsInUpdate = true;
		m_fDeltaTime = a_fDeltaTime;
		m_fCurrentTime += a_fDeltaTime;
		_SwitchState();
		if (m_oCurrentState != mc_noState)
		{
			_UpdateState();
		}
		_SwitchState();
		m_bIsInUpdate = false;
	}

	public void StopFsm()
	{
		SetRequestedState(mc_noState);
	}

	public uint GetState()
	{
		return m_oCurrentState;
	}

	public uint GetPreviousState()
	{
		return m_oPreviousState;
	}

	public uint GetRequestedState()
	{
		return m_oRequestedState;
	}

	public void SetRequestedState(uint a_oState)
	{
		_SetRequestedState(a_oState);
		if (!m_bIsInUpdate)
		{
			_SwitchState();
		}
	}

	public bool IsNewStateRequested()
	{
		return m_oRequestedState != mc_noState;
	}

	public float GetFsmStateTime()
	{
		return m_fCurrentTime;
	}

	public float GetFsmDeltaTime()
	{
		return m_fDeltaTime;
	}

	private void _SwitchState()
	{
		if (m_oRequestedState != mc_noState)
		{
			_Leave();
			m_fCurrentTime = 0f;
			_Enter();
			m_oRequestedState = mc_noState;
		}
	}

	private void _Enter()
	{
		m_oPreviousState = m_oCurrentState;
		m_oCurrentState = m_oRequestedState;
		if (m_oCurrentState != mc_noState)
		{
			OnStateUpdate(APFsmStateEvent.eEnter, m_oCurrentState);
		}
	}

	private void _Leave()
	{
		if (m_oCurrentState != mc_noState)
		{
			OnStateUpdate(APFsmStateEvent.eLeave, m_oCurrentState);
		}
	}

	private void _SetRequestedState(uint a_oState)
	{
		m_oRequestedState = a_oState;
	}

	private void _UpdateState()
	{
		OnStateUpdate(APFsmStateEvent.eUpdate, m_oCurrentState);
	}
}

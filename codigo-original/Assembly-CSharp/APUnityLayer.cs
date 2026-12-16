using System;
using UnityEngine;

[Serializable]
public class APUnityLayer
{
	[SerializeField]
	private int m_layerIndex;

	public int LayerIndex => m_layerIndex;

	public int Mask => 1 << m_layerIndex;

	public void Set(int _layerIndex)
	{
		if (_layerIndex >= 0 && _layerIndex < 32)
		{
			m_layerIndex = _layerIndex;
		}
	}
}

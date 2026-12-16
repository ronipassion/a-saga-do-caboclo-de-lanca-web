using UnityEngine;
using UnityEngine.EventSystems;

public class mudando2 : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public GameObject oni;

	public GameObject offi;

	public GameObject offii;

	public GameObject offiii;

	public void OnSelect(BaseEventData data)
	{
		oni.SetActive(value: true);
		offi.SetActive(value: false);
		offii.SetActive(value: false);
		offiii.SetActive(value: false);
	}
}

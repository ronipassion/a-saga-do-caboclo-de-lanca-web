using UnityEngine;
using UnityEngine.EventSystems;

public class mudando4 : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public GameObject oni;

	public GameObject offi;

	public GameObject offii;

	public GameObject offiii;

	public GameObject offiiii;

	public void OnSelect(BaseEventData data)
	{
		oni.SetActive(value: true);
		offi.SetActive(value: false);
		offii.SetActive(value: false);
		offiii.SetActive(value: false);
		offiiii.SetActive(value: false);
	}
}

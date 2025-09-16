using UnityEngine;
using UnityEngine.Events;

public class AnimEvent : MonoBehaviour
{
	public UnityEvent animEvent;

	public UnityEvent transitionEvent;

	public void OnTransition()
	{
		transitionEvent?.Invoke();
	}

	public void OnEvent()
	{
		animEvent.Invoke();
	}
}

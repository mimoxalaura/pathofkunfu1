using System.Collections.Generic;
using ActionFrame.Runtime;
using UnityEngine;

public class EventAIController : MonoBehaviour
{
	public static EventAIController Singleton;

	private Queue<EventAI> EventAIQueue;

	private List<IEventAIListener> EventAIListeners;

	private void Awake()
	{
		OnLoad();
	}

	public void OnLoad()
	{
		Singleton = this;
		EventAIQueue = new Queue<EventAI>();
		EventAIListeners = new List<IEventAIListener>();
	}

	public void AddListener(IEventAIListener _Listener)
	{
		EventAIListeners.Add(_Listener);
	}

	public void RemoveListener(IEventAIListener _Listener)
	{
		EventAIListeners.Remove(_Listener);
	}

	public void PushEventAI(EventAI _EventAI)
	{
		EventAIQueue.Enqueue(_EventAI);
	}

	public void SendEvent(int ID, ESkeletonAnimation Hero)
	{
		ID.IfTrue((int id) => id != 0, delegate(int id)
		{
			new EventAI().Set(delegate(EventAI e)
			{
				e.EventID = id;
				e.hero = Hero;
			}).Let(Singleton.PushEventAI);
		});
	}

	public void SendEvent(int ID, int VALUE, ESkeletonAnimation Hero)
	{
		ID.IfTrue((int id) => id != 0, delegate(int id)
		{
			new EventAI().Set(delegate(EventAI e)
			{
				e.EventID = id;
				e.hero = Hero;
				e.ExtraValue = VALUE;
			}).Let(Singleton.PushEventAI);
		});
	}

	private void Update()
	{
		if (EventAIQueue.Count == 0 || EventAIListeners.Count == 0)
		{
			return;
		}
		EventAI e = EventAIQueue.Dequeue();
		foreach (IEventAIListener eventAIListener in EventAIListeners)
		{
			eventAIListener.OnEventAITrigger(e);
		}
	}
}

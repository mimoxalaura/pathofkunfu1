public interface IMTaskTriggerable
{
	string guid { get; set; }

	bool isActive { get; set; }

	bool showTriggerTip { get; set; }

	MTaskTriggerInfo triggerInfo { get; set; }

	void Evolut(string inportName = null)
	{
	}

	bool CanTrigger()
	{
		return true;
	}
}

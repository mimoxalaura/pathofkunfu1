using System;

[Serializable]
public class MyTaskData
{
	public long taskId { get; set; }

	public int taskValue { get; set; }

	public bool finish { get; set; }

	public bool fail { get; set; }

	public int taskJump { get; set; }
}

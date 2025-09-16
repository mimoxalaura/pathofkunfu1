using MiniExcelLibs.Attributes;
using UnityEngine;

public class EscortAgencyData
{
	public int id { get; set; }

	public string name { get; set; }

	public string mapName { get; set; }

	public int mapId { get; set; }

	public string posStr { get; set; }

	public string cartGenPosStr { get; set; }

	public string oldBuildName { get; set; }

	public string newBuildName { get; set; }

	public string touchId { get; set; }

	public string touchSceneId { get; set; }

	public int touchSceneOrder { get; set; }

	public string touchScenePosStr { get; set; }

	[ExcelIgnore(true)]
	public Vector2 touchScenePos { get; set; }

	public int escortTaskIntervalTime { get; set; }

	public void OnInit()
	{
		if (!string.IsNullOrEmpty(touchScenePosStr))
		{
			string[] array = touchScenePosStr.Split();
			if (array.Length >= 2)
			{
				touchScenePos = new Vector2(array[0].ToFloat(), array[1].ToFloat());
			}
		}
	}
}

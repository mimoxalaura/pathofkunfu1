using System;
using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class TaskProcessData
{
	[ExcelIgnore(true)]
	private List<int> listNpcIds;

	[ExcelIgnore(true)]
	private List<(int, int)> listNpcData;

	[ExcelIgnore(true)]
	private List<(int, int)> listNpcDataOther;

	[ExcelIgnore(true)]
	private List<int> listNpcIdOther;

	[ExcelIgnore(true)]
	public List<(int, int)> listNpcCheckStatus;

	[ExcelIgnore(true)]
	public List<(int, int, int, int)> listNpcCheckPos;

	[ExcelIgnore(true)]
	public List<(TaskConditionType, string)> listCondition;

	public int id { get; set; }

	public string name { get; set; }

	public int taskProcessCondition { get; set; }

	public string npcIds { get; set; }

	[ExcelIgnore(true)]
	public List<int> GetListNpcIds
	{
		get
		{
			if (listNpcIds == null)
			{
				listNpcIds = npcIds.ToIntList();
			}
			return listNpcIds;
		}
		set
		{
			listNpcIds = value;
			npcIds = string.Join(',', listNpcIds);
		}
	}

	public string npcData { get; set; }

	[ExcelIgnore(true)]
	public List<(int, int)> GetListNpcData
	{
		get
		{
			if (listNpcData == null)
			{
				string[] array = npcData.ToStringArray(';');
				listNpcData = new List<(int, int)>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					listNpcData.Add(array[i].ToIntValueTuple());
				}
			}
			return listNpcData;
		}
		set
		{
			listNpcData = value;
			npcData = string.Empty;
			for (int i = 0; i < listNpcData.Count; i++)
			{
				npcData += $"{listNpcData[i].Item1},{listNpcData[i].Item2};";
			}
		}
	}

	public string npcDataOther { get; set; }

	[ExcelIgnore(true)]
	public List<(int, int)> GetListNpcDataOther
	{
		get
		{
			if (listNpcDataOther == null)
			{
				string[] array = npcDataOther.ToStringArray(';');
				listNpcDataOther = new List<(int, int)>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					listNpcDataOther.Add(array[i].ToIntValueTuple());
				}
			}
			return listNpcDataOther;
		}
		set
		{
			listNpcDataOther = value;
			npcDataOther = string.Empty;
			for (int i = 0; i < listNpcDataOther.Count; i++)
			{
				npcDataOther += $"{listNpcDataOther[i].Item1},{listNpcDataOther[i].Item2};";
			}
		}
	}

	public string npcIdsOther { get; set; }

	[ExcelIgnore(true)]
	public List<int> GetListNpcIdOther
	{
		get
		{
			if (listNpcIdOther == null)
			{
				listNpcIdOther = npcIdsOther.ToIntList();
			}
			return listNpcIdOther;
		}
		set
		{
			listNpcIdOther = value;
			npcIdsOther = string.Join(',', listNpcIdOther);
		}
	}

	public string mapPos { get; set; }

	public string value { get; set; }

	public string otherData { get; set; }

	public string npcCheckStatus { get; set; }

	[ExcelIgnore(true)]
	public List<(int, int)> GetListCheckStatus
	{
		get
		{
			if (listNpcCheckStatus == null)
			{
				string[] array = npcCheckStatus.ToStringArray(';');
				listNpcCheckStatus = new List<(int, int)>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					listNpcCheckStatus.Add(array[i].ToIntValueTuple());
				}
			}
			return listNpcCheckStatus;
		}
		set
		{
			listNpcCheckStatus = value;
			npcCheckStatus = string.Empty;
			for (int i = 0; i < listNpcCheckStatus.Count; i++)
			{
				npcCheckStatus += $"{listNpcCheckStatus[i].Item1},{listNpcCheckStatus[i].Item2};";
			}
		}
	}

	public string npcCheckPos { get; set; }

	[ExcelIgnore(true)]
	public List<(int, int, int, int)> GetListNpcCheckPos
	{
		get
		{
			if (listNpcCheckPos == null)
			{
				string[] array = npcCheckPos.ToStringArray(';');
				listNpcCheckPos = new List<(int, int, int, int)>(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					listNpcCheckPos.Add(array[i].ToIntValueTuple4());
				}
			}
			return listNpcCheckPos;
		}
		set
		{
			listNpcCheckPos = value;
			npcCheckPos = string.Empty;
			for (int i = 0; i < listNpcCheckPos.Count; i++)
			{
				npcCheckPos += $"{listNpcCheckPos[i].Item1},{listNpcCheckPos[i].Item2},{listNpcCheckPos[i].Item3},{listNpcCheckPos[i].Item4};";
			}
		}
	}

	public string condition { get; set; }

	[ExcelIgnore(true)]
	public List<(TaskConditionType, string)> GetListCondition
	{
		get
		{
			if (listCondition == null)
			{
				listCondition = new List<(TaskConditionType, string)>();
			}
			else
			{
				listCondition.Clear();
			}
			if (!string.IsNullOrEmpty(condition))
			{
				string[] array = condition.Split(';', StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = null;
				for (int i = 0; i < array.Length; i++)
				{
					array2 = array[i].Split(':', StringSplitOptions.RemoveEmptyEntries);
					if (array2 != null && array2.Length > 1)
					{
						listCondition.Add(((TaskConditionType)array2[0].ToInt(), array2[1]));
					}
				}
			}
			return listCondition;
		}
		set
		{
			listCondition = value;
			condition = string.Empty;
			foreach (var item in listCondition)
			{
				condition += $"{(int)item.Item1}:{item.Item2};";
			}
		}
	}

	public int GetTaskId()
	{
		return id - id % 100;
	}

	public bool IsMainTask()
	{
		if (id < 200000)
		{
			return true;
		}
		return false;
	}
}

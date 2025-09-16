using System;
using System.Collections.Generic;
using MiniExcelLibs.Attributes;
using UnityEngine;

public class TaskData
{
	[ExcelIgnore(true)]
	public List<(TaskConditionType, string)> listCondition;

	[ExcelIgnore(true)]
	private List<string> listProcessTip;

	[ExcelIgnore(true)]
	private List<int> listProcessData;

	[ExcelIgnore(true)]
	private Dictionary<int, List<int>> dicProcessData;

	[ExcelIgnore(true)]
	public List<string> listAward;

	public int id { get; set; }

	public int taskType { get; set; }

	public string name { get; set; }

	public string des { get; set; }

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

	public string otherData { get; set; }

	public string processTip { get; set; }

	[ExcelIgnore(true)]
	public List<string> GetListProcessTip
	{
		get
		{
			if (listProcessTip == null)
			{
				listProcessTip = processTip.ToStringList("[;]", StringSplitOptions.None);
			}
			return listProcessTip;
		}
		set
		{
			listProcessTip = value;
			processTip = string.Join("[;]", listProcessTip);
		}
	}

	public string processData { get; set; }

	[ExcelIgnore(true)]
	public Dictionary<int, List<int>> GetDicProcessData
	{
		get
		{
			if (dicProcessData == null)
			{
				RefreshDicProcessData();
			}
			return dicProcessData;
		}
		set
		{
			dicProcessData = value;
			SaveProcessData();
		}
	}

	public int active { get; set; }

	public string award { get; set; }

	[ExcelIgnore(true)]
	public List<string> GetListAward
	{
		get
		{
			if (listAward == null)
			{
				listAward = award.ToStringList(';');
			}
			return listAward;
		}
		set
		{
			listAward = value;
			award = string.Join(';', listAward);
		}
	}

	public void AddEmptyProcessTip()
	{
		List<string> getListProcessTip = GetListProcessTip;
		Dictionary<int, List<int>> getDicProcessData = GetDicProcessData;
		while (getListProcessTip.Count < getDicProcessData.Count)
		{
			getListProcessTip.Add(string.Empty);
		}
		GetListProcessTip = getListProcessTip;
		Debug.LogError("AddEmptyProcessTip Count:" + GetListProcessTip.Count);
	}

	public bool ContainProcessData(int processDataId)
	{
		Dictionary<int, List<int>> getDicProcessData = GetDicProcessData;
		for (int i = 0; i < getDicProcessData.Count; i++)
		{
			if (getDicProcessData[i].Contains(processDataId))
			{
				return true;
			}
		}
		return false;
	}

	public void DeleteProcessData(int processDataId)
	{
		Dictionary<int, List<int>> getDicProcessData = GetDicProcessData;
		if (getDicProcessData.Count == 0)
		{
			return;
		}
		List<int> list = null;
		int num = -1;
		for (int i = 0; i < getDicProcessData.Count; i++)
		{
			list = getDicProcessData[i];
			num = list.IndexOf(processDataId);
			if (num != -1)
			{
				list.RemoveAt(num);
				GetDicProcessData = getDicProcessData;
				if (list.Count == 0)
				{
					RefreshDicProcessData();
				}
				break;
			}
		}
	}

	public void RefreshDicProcessData()
	{
		if (dicProcessData == null)
		{
			dicProcessData = new Dictionary<int, List<int>>();
		}
		else
		{
			dicProcessData.Clear();
		}
		if (!string.IsNullOrWhiteSpace(processData))
		{
			string[] array = processData.ToStringArray();
			List<int> list = null;
			for (int i = 0; i < array.Length; i++)
			{
				list = array[i].ToIntList(';');
				dicProcessData[i] = list;
			}
		}
	}

	public void SaveProcessData()
	{
		if (dicProcessData == null)
		{
			processData = string.Empty;
			return;
		}
		int count = dicProcessData.Count;
		if (count == 0)
		{
			processData = string.Empty;
			return;
		}
		string[] array = new string[count];
		List<int> list = null;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			list = GetListProcessDataByIndex(i);
			if (list.Count == 0)
			{
				List<string> getListProcessTip = GetListProcessTip;
				if (getListProcessTip.Count > num)
				{
					getListProcessTip.RemoveAt(num);
					GetListProcessTip = getListProcessTip;
				}
			}
			else
			{
				string text = string.Join(';', list);
				array[num] = text;
				num++;
			}
		}
		processData = string.Join(',', array);
	}

	public List<int> GetListProcessDataByIndex(int index)
	{
		List<int> value = null;
		if (dicProcessData == null)
		{
			RefreshDicProcessData();
		}
		dicProcessData.TryGetValue(index, out value);
		return value;
	}
}

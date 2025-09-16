using System.Collections.Generic;
using MiniExcelLibs.Attributes;

public class TalkData
{
	[ExcelIgnore(true)]
	private List<string> listAction;

	public int id { get; set; }

	public int taskId { get; set; }

	[ExcelColumnWidth(15.0)]
	public string name { get; set; }

	public string option { get; set; }

	[ExcelColumnWidth(15.0)]
	public string processName { get; set; }

	public int parentId { get; set; }

	[ExcelColumnWidth(15.0)]
	public string childIds { get; set; }

	[ExcelIgnore(true)]
	public List<int> ListChildIds
	{
		get
		{
			if (string.IsNullOrEmpty(childIds))
			{
				return new List<int>();
			}
			return childIds.ToIntList();
		}
		set
		{
			childIds = value.ConvertToString();
		}
	}

	[ExcelColumnWidth(20.0)]
	public string talk { get; set; }

	public string image { get; set; }

	public int imageSetType { get; set; }

	public string audio { get; set; }

	public string action { get; set; }

	[ExcelIgnore(true)]
	public List<string> GetListAction
	{
		get
		{
			if (listAction == null)
			{
				listAction = action.ToStringList(';');
			}
			return listAction;
		}
		set
		{
			listAction = value;
			action = string.Join(';', listAction);
		}
	}
}

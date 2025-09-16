using MiniExcelLibs.Attributes;

public class AvatarData
{
	public int id { get; set; }

	public int avatarId { get; set; }

	public bool isFineTuning { get; set; }

	public int sex { get; set; }

	public int nameStart { get; set; }

	public string imageAll { get; set; }

	[ExcelIgnore(true)]
	public int count_all
	{
		get
		{
			if (string.IsNullOrEmpty(imageAll))
			{
				return 0;
			}
			return imageAll.ToInt();
		}
	}

	public string noShowImage { get; set; }

	public string noShowImageIndex { get; set; }

	public int GetIdByIndex(int index)
	{
		int result = index + nameStart;
		if (avatarId - 1 == 11 && index > 99)
		{
			result = nameStart + 1000 - index + 99;
		}
		return result;
	}
}

public class GSpineAnimationItem
{
	public enum PlayTime
	{
		击中前 = -1,
		击中,
		击中后
	}

	public string value { get; set; }

	public string[] strArray { get; private set; }

	public string name
	{
		get
		{
			if (strArray != null && strArray.Length != 0)
			{
				return strArray[0];
			}
			return string.Empty;
		}
	}

	public int total
	{
		get
		{
			if (strArray != null && strArray.Length > 1)
			{
				return strArray[1].ToInt();
			}
			return 0;
		}
	}

	public PlayTime playTime
	{
		get
		{
			if (strArray != null && strArray.Length > 2)
			{
				return (PlayTime)strArray[2].ToInt();
			}
			return PlayTime.击中;
		}
	}

	public int frame
	{
		get
		{
			if (strArray != null && strArray.Length > 3)
			{
				return strArray[3].ToInt();
			}
			return 0;
		}
	}

	public int[] skillAttackTimes
	{
		get
		{
			if (strArray != null && strArray.Length > 2)
			{
				int[] array = new int[strArray.Length - 2];
				for (int i = 2; i < strArray.Length; i++)
				{
					array[i - 2] = strArray[i].ToInt();
				}
				return array;
			}
			return new int[1];
		}
	}

	public int attackFrame
	{
		get
		{
			if (strArray != null && strArray.Length > 2)
			{
				return strArray[2].ToInt();
			}
			return 0;
		}
	}

	public GSpineAnimationItem(string _value)
	{
		value = _value;
		if (string.IsNullOrEmpty(value))
		{
			strArray = null;
		}
		else
		{
			strArray = value.ToStringArray();
		}
	}
}

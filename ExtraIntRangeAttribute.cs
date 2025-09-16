using System;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class ExtraIntRangeAttribute : Attribute
{
	public int minNum;

	public int maxNum;

	public ExtraIntRangeAttribute(int minNum, int maxNum)
	{
		this.minNum = minNum;
		this.maxNum = maxNum;
	}
}

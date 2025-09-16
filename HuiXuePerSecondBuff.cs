using ActionFrame.Runtime;
using UnityEngine;

public class HuiXuePerSecondBuff : BattleBuffBase
{
	public string strValue;

	public bool isBoss;

	public int value;

	public HuiXuePerSecondBuff()
	{
		showName = null;
	}

	public override bool IsActiveBuff()
	{
		return value >= 0;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		SetValue(hero);
		if (IsAliveAllTime)
		{
			showName = null;
			Debug.LogError("Error:配置了一个永久 回血buff");
		}
	}

	public void SetValue(ESkeletonAnimation hero)
	{
		if (!isBoss)
		{
			value = 0;
		}
		if (!(hero != null) || string.IsNullOrWhiteSpace(strValue))
		{
			return;
		}
		int num = 0;
		if (strValue.Contains("#气血上限*"))
		{
			string[] array = strValue.Split("#");
			if (array.Length >= 3)
			{
				string[] array2 = array[1].Split("*");
				float result = 0f;
				float.TryParse(array2[1], out result);
				num = (int)((float)hero.battleDataBehaviour.hpMax * result);
				strValue = array[0] + num + array[2];
			}
		}
		value = (int)hero.battleDataBehaviour.battleData.GetValueFloat(strValue);
	}

	public override void ResetBuff()
	{
		value = 0;
		strValue = null;
		IsAliveAllTime = false;
	}
}

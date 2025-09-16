using ActionFrame.Runtime;

public class BossAddBuff : BattleBuffBase
{
	public int value;

	public float value_f;

	public string myShowName = "";

	public float bloodShowBuffer;

	public float chuFaTimes = 1f;

	public bool bufferIsActive;

	public float aliveMyTime;

	public BossAddBuff()
	{
		ResetBuff();
		showName = null;
	}

	public override bool IsActiveBuff()
	{
		return bufferIsActive;
	}

	public override void InitValue(ESkeletonAnimation hero)
	{
		base.InitValue(hero);
		myBloodShowBuffer = bloodShowBuffer;
		if (bloodShowBuffer == 0f)
		{
			SetValue(hero);
		}
	}

	public bool SetValue(ESkeletonAnimation hero)
	{
		if (chuFaTimes > 0f)
		{
			switch (bossBuffType)
			{
			case BossBuffType.BossBuffType_QXZ:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.气血值 += value;
				}
				break;
			case BossBuffType.BossBuffType_CSZQ:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.真气 += value;
				}
				break;
			case BossBuffType.BossBuffType_FY:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.外功防御 += value;
				}
				break;
			case BossBuffType.BossBuffType_GJL:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.外功攻击 += value;
					DeBugHelper.Log("BossBuff=>攻击力 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_HFQX:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.气血恢复 += value;
					DeBugHelper.Log("BossBuff=>气血恢复 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_MZ:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.命中 += value;
					DeBugHelper.Log("BossBuff=>命中 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_SB:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.闪避 += value;
					DeBugHelper.Log("BossBuff=>闪避 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_SD:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.移动速度 += value;
					DeBugHelper.Log("BossBuff=>移动速度 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_XX:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.吸血 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>吸血 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_FS:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.反伤 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>反伤 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_NJZZ:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.内劲增长 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>内劲增长 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_BJ:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.暴击 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>暴击 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_MB:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.免暴 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>免暴 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_BS:
				if (value_f > 0f)
				{
					hero.battleDataBehaviour.battleData.暴伤 += (int)(value_f * 100f);
					DeBugHelper.Log("BossBuff=>暴伤 == " + value_f);
				}
				break;
			case BossBuffType.BossBuffType_WL:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.武力 += value;
					DeBugHelper.Log("BossBuff=>武力 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_JG:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.筋骨 += value;
					DeBugHelper.Log("BossBuff=>筋骨 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_SF:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.身法 += value;
					DeBugHelper.Log("BossBuff=>身法 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_NX:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.内息 += value;
					DeBugHelper.Log("BossBuff=>内息 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_WX:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.武力 += value;
					DeBugHelper.Log("BossBuff=>武力 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_TLHF:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.体力恢复 += value;
					DeBugHelper.Log("BossBuff=>体力恢复 == " + value);
				}
				break;
			case BossBuffType.BossBuffType_TLSX:
				if (value > 0)
				{
					hero.battleDataBehaviour.battleData.体力上限 += value;
					DeBugHelper.Log("BossBuff=>体力上限 == " + value);
				}
				break;
			}
			if (aliveMyTime != 0f)
			{
				aliveTime = aliveMyTime;
				IsAliveAllTime = false;
			}
			else
			{
				IsAliveAllTime = true;
			}
			chuFaTimes -= 1f;
			bufferIsActive = true;
			if (!string.IsNullOrEmpty(myShowName))
			{
				showName = myShowName;
			}
			return true;
		}
		return false;
	}

	public override void ResetBuff()
	{
		bufferIsActive = false;
	}

	public override void OnRemoveBuff(ESkeletonAnimation hero)
	{
		bufferIsActive = false;
		switch (bossBuffType)
		{
		case BossBuffType.BossBuffType_QXZ:
			if (value > 0)
			{
				if (hero.battleDataBehaviour.battleData.气血值 > value)
				{
					hero.battleDataBehaviour.battleData.气血值 -= value;
				}
				else
				{
					hero.battleDataBehaviour.battleData.气血值--;
				}
			}
			break;
		case BossBuffType.BossBuffType_CSZQ:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.真气 -= value;
			}
			break;
		case BossBuffType.BossBuffType_FY:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.外功防御 -= value;
			}
			break;
		case BossBuffType.BossBuffType_GJL:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.外功攻击 -= value;
				DeBugHelper.Log("移除BossBuff=>攻击力 == " + value);
			}
			break;
		case BossBuffType.BossBuffType_HFQX:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.气血恢复 -= value;
			}
			break;
		case BossBuffType.BossBuffType_MZ:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.命中 -= value;
			}
			break;
		case BossBuffType.BossBuffType_SB:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.闪避 -= value;
			}
			break;
		case BossBuffType.BossBuffType_SD:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.移动速度 -= value;
			}
			break;
		case BossBuffType.BossBuffType_XX:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.吸血 -= (int)(value_f * 100f);
			}
			break;
		case BossBuffType.BossBuffType_FS:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.反伤 -= (int)(value_f * 100f);
			}
			break;
		case BossBuffType.BossBuffType_NJZZ:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.内劲增长 -= (int)(value_f * 100f);
				DeBugHelper.Log("移除BossBuff=>内劲增长 == " + value_f);
			}
			break;
		case BossBuffType.BossBuffType_BJ:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.暴击 -= (int)(value_f * 100f);
			}
			break;
		case BossBuffType.BossBuffType_MB:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.免暴 -= (int)(value_f * 100f);
			}
			break;
		case BossBuffType.BossBuffType_BS:
			if (value_f > 0f)
			{
				hero.battleDataBehaviour.battleData.暴伤 -= (int)(value_f * 100f);
			}
			break;
		case BossBuffType.BossBuffType_WL:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.武力 -= value;
			}
			break;
		case BossBuffType.BossBuffType_JG:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.筋骨 -= value;
			}
			break;
		case BossBuffType.BossBuffType_SF:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.身法 -= value;
			}
			break;
		case BossBuffType.BossBuffType_NX:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.内息 -= value;
			}
			break;
		case BossBuffType.BossBuffType_WX:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.武力 -= value;
			}
			break;
		case BossBuffType.BossBuffType_TLHF:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.体力恢复 -= value;
			}
			break;
		case BossBuffType.BossBuffType_TLSX:
			if (value > 0)
			{
				hero.battleDataBehaviour.battleData.体力上限 -= value;
			}
			break;
		}
	}
}

using System;

[Flags]
public enum ItemType
{
	普通 = 0,
	道具 = 1,
	武功 = 2,
	技艺 = 4,
	消耗品 = 8,
	装备 = 0x10,
	材料 = 0x20,
	任务道具 = 0x40,
	功能道具 = 0x80
}

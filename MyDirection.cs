using System;

[Flags]
public enum MyDirection
{
	None = 0,
	Up = 1,
	Right = 2,
	Down = 4,
	Left = 8,
	UP_Right = 0x10,
	Right_Down = 0x20,
	Left_Down = 0x40,
	UP_Left = 0x80
}

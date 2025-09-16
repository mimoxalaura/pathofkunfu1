using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct BrothelTalkData
{
	public enum TalkType
	{
		None,
		Door,
		DancingGir
	}
}

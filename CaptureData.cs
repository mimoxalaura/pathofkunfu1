using Newtonsoft.Json;

public class CaptureData
{
	public int npcId;

	public int captivityId;

	public int mapId;

	public bool isChouDiBefore;

	public CaptureState captureState = CaptureState.OnBag;

	[JsonIgnore]
	public NPCData npcData => FunTool.GetNpcData(npcId);

	public void DieOfHunger()
	{
		if (npcData != null)
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip(Singleton<LanguageManager>.Instance.GetTextByKey("Capture_DieOfHungerTipTitle"), Singleton<LanguageManager>.Instance.GetTextByKey("Capture_DieOfHungerTipContent", npcData.name), null, null, hideCancelBtn: true);
			npcData.Kill(NpcDeathType.Starve);
		}
	}
}

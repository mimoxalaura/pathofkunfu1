using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIJiaoQingItem : MonoBehaviour, ICell
{
	public void Init(int id)
	{
		IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id);
		if (jiaoQingableById == null)
		{
			Debug.LogError("交情NPC没有数据");
			return;
		}
		base.transform.GetComponent<SetRoleAvatar>().SetData(jiaoQingableById.avatarName, RoleAvatarShowStrle.HeadFrame_5, (!jiaoQingableById.IsAlive()) ? 1 : (-1));
		base.transform.SetUIGray(!jiaoQingableById.IsAlive());
		Text component = base.transform.Find("name").GetComponent<Text>();
		component.gameObject.SetActive(value: true);
		component.text = jiaoQingableById.GetOriginName();
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.tipTriggerDelayTime = 0.1f;
		tipsShowContect.m_title = jiaoQingableById.GetName();
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_1", jiaoQingableById.GetAttributeName());
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(jiaoQingableById.sect);
		string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_2", sectName);
		string text = MapManager.GetMapName(jiaoQingableById.IsPartner() ? MapManager.Instance.GetCurrMapId() : jiaoQingableById.GetMapId());
		if (string.IsNullOrEmpty(text))
		{
			text = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_default4");
		}
		string textByKey3 = Singleton<LanguageManager>.Instance.GetTextByKey("RansomJiaoQingTip_4", text);
		tipsShowContect.m_content = string.Format(textByKey + "\n" + textByKey2 + "\n" + textByKey3);
		base.transform.Find("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}
}

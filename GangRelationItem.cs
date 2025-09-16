using UnityEngine;
using UnityEngine.UI;

public class GangRelationItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("txt_name")]
	private Text txt_name;

	[SerializeField]
	[BindField("txt_headName")]
	private Text txt_headName;

	[SerializeField]
	[BindField("txt_type")]
	private Text txt_type;

	[SerializeField]
	[BindField("txt_lv")]
	private Text txt_lv;

	[SerializeField]
	[BindField("txt_relation")]
	private Text txt_relation;

	[SerializeField]
	[BindField("myGang")]
	private GameObject go_myGang;

	[SerializeField]
	[BindField("btn_setMain")]
	private Button btn_setMain;

	private RuntimeGangData gang;

	private GangGroup group;

	public void RefreshView(RuntimeGangData gang)
	{
		this.gang = gang;
		group = GangGroup.Get(gang);
		SetDetail();
	}

	private void SetDetail()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		ButtonExtension.Get(txt_headName).RemoveAllClick().AddClick(OnClickHear);
		txt_name.text = gang.NameWithCity;
		txt_headName.text = group.GetHeader()?.GetOriginName();
		txt_type.text = GangNameData.GetGroupGangTypeTitle(GangGroup.GetTypeWithGroup(playerData.gang, gang.gangDataId));
		txt_relation.text = GangGroup.GetGroupRelation(gang.gangDataId).ToString();
		txt_lv.text = gang.gangLv.ToString();
		go_myGang.SetActive(playerData.IsMyGroupGang(gang.gangDataId));
		btn_setMain.gameObject.SetActive(playerData.IsMyGroupGang(gang.gangDataId) && gang.typeOnGroup == GroupGangType.SubGang && gang.IsPlayOwn);
		btn_setMain.onClick.RemoveAllListeners();
		btn_setMain.onClick.AddListener(OnClickSetMain);
	}

	private void OnClickHear()
	{
		if (group.GetHeader() is NPCData nPCData)
		{
			nPCData.ShowDetailView();
		}
	}

	private void OnClickSetMain()
	{
		int cost = 1000;
		UIManager.Instance.ShowUI<UITip>().ShowTip("", Singleton<LanguageManager>.Instance.GetTextByKey("GangChangeMainStationConfirm", NumTool.GetGoldShow2(cost)), delegate
		{
			if (group.Money < cost)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangChangeMainStationTip_lowMoney"), 0L);
			}
			else if (gang.typeOnGroup == GroupGangType.MainGang)
			{
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangChangeMainStationTip_alreadyMain"), 0L);
			}
			else
			{
				group.GetMainGang().MoneyAdd(-cost);
				group.ChangMainStation(gang);
				UIGang.OnChangeMainStation(gang.gangDataId);
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("GangChangeMainStationTip"), 0L);
			}
		}, null);
	}
}

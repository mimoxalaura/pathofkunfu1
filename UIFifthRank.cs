using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFifthRank : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Btn_Bg")]
	private Button btn_Bg;

	[SerializeField]
	[BindField("Txt_FifthRankName")]
	private Text txt_FifthRankName;

	[SerializeField]
	[BindField("Trans_Content")]
	private Transform trans_Content;

	[SerializeField]
	[BindField("Btn_Close")]
	private Button btn_Close;

	private int gangId;

	private int style;

	private List<int> npcIdList;

	private void Start()
	{
		btn_Bg.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
		});
		btn_Close.onClick.AddListener(delegate
		{
			base.gameObject.SetActive(value: false);
		});
	}

	public void RefreshView(int gangId, int style, List<int> npcIdList)
	{
		this.gangId = gangId;
		this.style = style;
		this.npcIdList = npcIdList;
		RefreshName();
		RefreshItem();
	}

	private void RefreshName()
	{
		GangNameData gangNameData = Singleton<GDataManager>.Instance.m_gangNameDataDic[style];
		txt_FifthRankName.text = gangNameData.fifthName;
	}

	private void RefreshItem()
	{
		int num = npcIdList.Count;
		RuntimeGangData runtimeGangData = GamePlaySingleton<GangManager>.Instance.GetRuntimeGangData(gangId);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		bool needShowPlayer = false;
		if (runtimeGangData.IsPlayJoin && playerData.gangLv == 5)
		{
			needShowPlayer = true;
			num++;
		}
		trans_Content.SimplePool(num, delegate(Transform transItem, int index)
		{
			string avatarData;
			string text;
			if (needShowPlayer)
			{
				if (index == 0)
				{
					avatarData = playerData.avatarData;
					text = playerData.GetName();
				}
				else
				{
					index--;
					NPCData npcData = FunTool.GetNpcData(npcIdList[index]);
					avatarData = npcData.avatarName;
					text = npcData.name;
				}
			}
			else
			{
				NPCData npcData2 = FunTool.GetNpcData(npcIdList[index]);
				avatarData = npcData2.avatarName;
				text = npcData2.name;
			}
			transItem.GetComponentInChildren<SetRoleAvatar>().SetData(avatarData, RoleAvatarShowStrle.HeadFrame_5);
			transItem.GetComponentInChildren<Text>().text = text;
		});
	}
}

using Manager;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIGangRankMemberItem : MonoBehaviour, ICell
{
	public void Init(int index, int id, int rank, int gangId, RecyclableScrollRect scrollRect, Transform trans_Content, GangRankItem parentItem)
	{
		bool isGangRuler = Singleton<GDataManager>.Instance.playerData.IsGangRuler;
		IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(id);
		if (jiaoQingableById == null)
		{
			Debug.LogError("交情NPC没有数据");
			return;
		}
		string avatarName = jiaoQingableById.avatarName;
		string originName = jiaoQingableById.GetOriginName();
		base.transform.GetComponentInChildren<SetRoleAvatar>().SetData(avatarName, RoleAvatarShowStrle.HeadFrame_5);
		bool flag = id == 1;
		base.transform.Find("isMe").gameObject.SetActive(flag);
		Text component = base.transform.Find("Txt_Name").GetComponent<Text>();
		component.text = originName;
		component.color = (flag ? Color.yellow : Color.white);
		base.transform.Find("chase").gameObject.SetActive(GangGroup.IsSameGangGroup(jiaoQingableById.chaseGang, gangId));
		base.transform.Find("capture").gameObject.SetActive(jiaoQingableById.IsCaptureOnGang());
		base.transform.Find("battle").gameObject.SetActive(jiaoQingableById.IsGoOutGangBattle);
		base.transform.GetComponent<UIRankItemDragHandle>().Set(scrollRect, trans_Content, rank, _isItem: true, index).SetDragEnable(isGangRuler)
			.SetOnBeginDragCall(parentItem.OnBeginDragMember);
		ButtonExtension.Get(base.transform).RemoveAllClick().AddClick(delegate
		{
			parentItem.OnClickMember(id);
		});
		ButtonExtension.Get(base.transform).RemoveAllEnter().AddEnter(delegate
		{
			parentItem.OnEnterMember(id, base.transform);
		});
		ButtonExtension.Get(base.transform).RemoveAllExit().AddExit(delegate
		{
			parentItem.OnExitMember(id);
		});
	}
}

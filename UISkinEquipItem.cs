using GProject;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UISkinEquipItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("imgIcon")]
	private Image m_imgIcon;

	[SerializeField]
	[BindField("imgQuality")]
	private Image m_imgQuality;

	[SerializeField]
	[BindField("BtnChange")]
	private Button m_btnChange;

	[SerializeField]
	private Sprite[] qualitySprites;

	private int m_skinID;

	private NPCData _npcData;

	public void InitSkinData(int skinID = 0, NPCData npcData = null)
	{
		m_skinID = skinID;
		_npcData = npcData;
		ShowSkinIcon(skinID != 0);
		if (skinID != 0)
		{
			UpEquip(skinID);
		}
		m_btnChange.onClick.RemoveAllListeners();
		m_btnChange.onClick.AddListener(delegate
		{
			if (m_skinID != 0 && (npcData == null || npcData.inTeam != PlayerTeamType.None) && (npcData == null || npcData.AgeState == NpcAgeState.Adult))
			{
				ShowSkinIcon(isShow: false);
				EventSystem.Fire(EventName.OnDownSkinEquip, m_skinID);
			}
		});
	}

	private void UpEquip(int skinID)
	{
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(skinID);
		Singleton<GDataManager>.Instance.LoadIcon(m_imgIcon, gItemDataById.icon);
		m_imgQuality.sprite = qualitySprites[gItemDataById.quality - 1];
		m_btnChange.GetComponent<CommonTips>().SetUiData(new TipsShowContect
		{
			m_title = gItemDataById.道具名,
			m_content = gItemDataById.text,
			m_itemId = gItemDataById.id,
			m_myData = _npcData
		});
	}

	private void ShowSkinIcon(bool isShow)
	{
		m_imgIcon.gameObject.SetActive(isShow);
		m_imgQuality.gameObject.SetActive(isShow);
		m_btnChange.gameObject.SetActive(isShow);
	}
}

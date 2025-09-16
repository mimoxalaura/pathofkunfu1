using System.Drawing;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UI_WulinReady : MonoBehaviour
{
	public GameObject Card;

	public GameObject LastPanel;

	public GameObject LastPanelNew;

	public CommonTips Tips;

	private RoleAttributeViewData _viewData;

	private void Start()
	{
		LastPanel.SetActive(value: false);
		if (UIExtraManager.Singleton.GetBiwuNpcList() != null)
		{
			SetNpc();
		}
		else
		{
			UIManager.Instance.ShowTipOnlyOne("因人数不足，武林大会暂时无法开启。");
		}
		TipsShowContect tipsShowContect = new TipsShowContect
		{
			isYanChiShow = false,
			tipTriggerDelayTime = 2f
		};
		if (WordManager.Singleton.Open)
		{
			tipsShowContect.m_title = "Game Rules";
			tipsShowContect.m_content = "<b>1. Event Period</b>\r\nEarly January to Late March every year\r\n\r\n<b>2. Tournament Rounds</b>\r\nFive rounds in total: Top 16, Quarterfinals, Semifinals, Regional Champions, and Martial Arts Champion!\r\n\r\n<b>3. Ranking Rewards</b>\r\nMartial Arts Champion\r\nRewards: \"Martial Crown\"*1 + Rare Items*3 + Prestige + Silver\r\n\r\nRegional Champions\r\nRewards: \"Martial Spirit\"*1 + Rare Items*2 + Prestige + Silver\r\n\r\nTop 4\r\nRewards: \"Martial Essence\"*1 + Rare Item*1 + Prestige + Silver\r\n\r\nTop 8\r\nRewards: \"Martial Mark\"*1 + Prestige + Silver\r\n\r\nTop 16\r\nRewards: Prestige + Silver\r\n\r\nNon-participants & Unqualified\r\nNo rewards";
		}
		else
		{
			tipsShowContect.m_title = "玩法说明";
			tipsShowContect.m_content = "<b>1.举办时间段</b>\r\n每年1月初 - 3月底\r\n\r\n<b>2.比赛轮次</b>\r\n共五轮，依次角逐出十六强-八强-四强-半区魁首-武林盟主！\r\n\r\n<b>3.武斗排名奖励</b>\r\n武林盟主\r\n奖励：\"武斗桂冠\"*1+珍稀道具*3+声望+银两\r\n\r\n半区魁首\r\n奖励：\"武斗之魂\"*1+珍稀道具*2+声望+银两\r\n\r\n四强\r\n奖励：\"武斗精意\"*1+珍稀道具*1+声望+银两\r\n\r\n八强\r\n奖励：\"武斗印记\"*1+声望+银两\r\n\r\n十六强\r\n奖励：声望+银两\r\n\r\n未入围&未参赛\r\n无奖励";
		}
		Tips.SetUiData(tipsShowContect);
	}

	public void SetNpc()
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel == null || wulinModel.ThisBiwuList == null)
		{
			Debug.LogError("武林数据异常");
			return;
		}
		Transform parent = Card.transform.parent;
		foreach (Transform item in parent)
		{
			if (item.name != "Card")
			{
				Object.Destroy(item.gameObject);
			}
		}
		foreach (NPCData value in wulinModel.ThisBiwuList.Values)
		{
			GameObject obj = Object.Instantiate(Card, parent);
			obj.SetActive(value: true);
			Text component = obj.transform.Find("Name").GetComponent<Text>();
			Text component2 = obj.transform.Find("Level").GetComponent<Text>();
			component.text = value.name;
			component2.text = GetLevel(value.attribute);
			obj.transform.Find("CommonRoleAvatar").GetComponent<SetRoleAvatar>().SetData(value.avatarName, RoleAvatarShowStrle.HeadFrame_3);
		}
	}

	public string GetLevel(int ID)
	{
		if (WordManager.Singleton.Open)
		{
			string[] array = new string[10] { "Elementary", "Novice", "Adept", "Skilled", "Proficient", "Advanced", "Expert", "Master", "Grandmaster", "Legendary" };
			if (ID < 1 || ID > array.Length)
			{
				return "Skilled";
			}
			return array[ID - 1];
		}
		string[] array2 = new string[10] { "粗通皮毛", "略有小成", "心领神会", "出类拔萃", "登堂入室", "融会贯通", "炉火纯青", "登峰造极", "震古烁今", "返璞归真" };
		if (ID < 1 || ID > array2.Length)
		{
			return "出类拔萃";
		}
		return array2[ID - 1];
	}

	public void FindEntrance()
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel != null && wulinModel.StartThisYear)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "本次武林大会已然结束，无法报名。", 0L);
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.noCanKuaiSuChuanSong == 1)
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "当前剧情中传送功能暂不可用", 0L);
			return;
		}
		if (!Singleton<GDataManager>.Instance.playerData.m_allMapId.Contains(24000))
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "尚未抵达过京城，无法传送至报名处。", 0L);
			return;
		}
		UIManager.Instance.ShowUI<UITip>().ShowTip("提示", WordManager.Singleton.Open ? "Go?" : "群雄毕至，一年一度的武林大会即将开办，是否前往京城参赛？", delegate
		{
			UIManager.Instance.CloseUI<UI_WulinReady>();
			GoMap(24000, new Point(7, 26));
		}, null);
	}

	public void Hide()
	{
		UIManager.Instance.CloseUI<UI_WulinReady>(destroy: true);
	}

	public void ShowRoleAttribute(int pageIndex, NPCData npcData = null)
	{
		if (_viewData == null)
		{
			_viewData = new RoleAttributeViewData();
		}
		_viewData.NpcData = npcData;
		_viewData.OpenType = 1;
		_viewData.PageIndex = pageIndex;
		UIManager.Instance.OpenUI<UIRoleAttribute>(_viewData);
	}

	private void GoMap(int mapId, Point point)
	{
		if (Singleton<GDataManager>.Instance.GetMapConfigById(mapId) == null)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "地图配置异常", 0L);
			return;
		}
		if (!MapManager.Instance.GetMapRectangle(mapId).Contains(point))
		{
			point = MapManager.GetMapDefaultPoint(mapId);
		}
		GameManager.Instance.GoToMapPos(mapId, point.X, point.Y, delegate
		{
			UIManager.Instance.GetUI<UIMain>()?.CloseTalkUI();
		});
		GameManager.Instance.StartLoading();
	}

	public void CheckLast()
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel == null || !(wulinModel.LastBiwuList?.Count > 0))
		{
			UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "首次武林大会尚未举办，无法查看。", 0L);
		}
		else
		{
			LastPanel.SetActive(value: true);
		}
	}
}

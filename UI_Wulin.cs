using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UI_Wulin : MonoBehaviour
{
	public GameObject PanelMain;

	public GameObject Panel1;

	public GameObject Panel2;

	public GameObject Panel3;

	public GameObject ResultPanel;

	public GameObject ResultPanelNew;

	public int CurBattleID = 32;

	public CommonTips Tips;

	public GameObject BreatheEffect;

	public List<Text> _32PlayerNameText;

	public List<Text> _16PlayerNameText;

	public List<Text> _8PlayerNameText;

	public List<Text> _4PlayerNameText;

	public List<Text> _2PlayerNameText;

	public List<Text> _2PlayerNameText2;

	public List<Text> _1PlayerNameText;

	public List<Text> _1PlayerNameText2;

	public List<int> _32Player = Enumerable.Repeat(0, 32).ToList();

	public List<int> _16Player = Enumerable.Repeat(0, 16).ToList();

	public List<int> _8Player = Enumerable.Repeat(0, 8).ToList();

	public List<int> _4Player = Enumerable.Repeat(0, 4).ToList();

	public List<int> _2Player = Enumerable.Repeat(0, 2).ToList();

	public List<int> _1Player = Enumerable.Repeat(0, 1).ToList();

	private bool _isProcessingBattle;

	public int OppoID;

	private RoleAttributeViewData _viewData;

	public Text DuizhenText;

	public ScrollRect ScrollView1;

	private void OnEnable()
	{
		InitializeTournament();
		SetPlayerData();
		UpdatePanel();
		Panel1.SetActive(value: true);
		Panel2.SetActive(value: false);
		Panel3.SetActive(value: false);
	}

	private void Start()
	{
		TipsShowContect uiData = new TipsShowContect
		{
			isYanChiShow = false,
			m_title = "玩法说明",
			m_content = "<b>1.举办时间段</b>\r\n每年1月初 - 3月底\r\n\r\n<b>2.比赛轮次</b>\r\n共五轮，依次角逐出十六强-八强-四强-半区魁首-武林盟主！\r\n\r\n<b>3.武斗排名奖励</b>\r\n武林盟主\r\n奖励：\"武斗桂冠\"*1+珍稀道具*3+声望+银两\r\n\r\n半区魁首\r\n奖励：\"武斗之魂\"*1+珍稀道具*2+声望+银两\r\n\r\n四强\r\n奖励：\"武斗精意\"*1+珍稀道具*1+声望+银两\r\n\r\n八强\r\n奖励：\"武斗印记\"*1+声望+银两\r\n\r\n十六强\r\n奖励：声望+银两\r\n\r\n未入围&未参赛\r\n无奖励",
			tipTriggerDelayTime = 2f
		};
		Tips.SetUiData(uiData);
	}

	private void InitializeTournament()
	{
		_32Player = Enumerable.Repeat(0, 32).ToList();
		_16Player = Enumerable.Repeat(0, 16).ToList();
		_8Player = Enumerable.Repeat(0, 8).ToList();
		_4Player = Enumerable.Repeat(0, 4).ToList();
		_2Player = Enumerable.Repeat(0, 2).ToList();
		_1Player = Enumerable.Repeat(0, 1).ToList();
		CurBattleID = 32;
	}

	private void SetPlayerData()
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel;
		if (wulinModel?.ThisBiwuList == null)
		{
			Debug.LogWarning("初始化新比武数据");
			wulinModel = new WulinModel();
			wulinModel.ThisBiwuList = UIExtraManager.Singleton.GetBiwuNpcList() ?? new Dictionary<int, NPCData>();
			Singleton<GDataManager>.Instance.playerData.WulinModel = wulinModel;
		}
		List<int> list = wulinModel.ThisBiwuList.Keys.Where((int k) => k != 9999999).Take(31).Concat(new int[1] { 9999999 })
			.Reverse()
			.ToList();
		while (list.Count < 32)
		{
			list.Insert(0, 0);
		}
		_32Player = list.GetRange(0, 32);
	}

	public void CalcBattleBtn()
	{
		PanelMain.SetActive(value: false);
		if (!_isProcessingBattle)
		{
			if (CurBattleID > 1)
			{
				CurBattleID /= 2;
				StartCoroutine(ProcessNormalBattle(CurBattleID));
			}
			else
			{
				FinalizeTournament();
			}
		}
	}

	public void BattleZhunbei()
	{
		ShowRoleAttribute(1);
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

	public void CalcBattleBtn(bool win, int ID)
	{
		PanelMain.SetActive(value: false);
		if (!_isProcessingBattle && ID == 9999999)
		{
			if (CurBattleID > 1)
			{
				CurBattleID /= 2;
				StartCoroutine(ProcessSpecialBattle(CurBattleID, ID));
			}
			else
			{
				FinalizeTournament();
			}
		}
	}

	private IEnumerator ProcessNormalBattle(int order)
	{
		_isProcessingBattle = true;
		switch (order)
		{
		case 16:
			yield return ProcessRound(16, _32Player, _16Player);
			break;
		case 8:
			yield return ProcessRound(8, _16Player, _8Player);
			break;
		case 4:
			yield return ProcessRound(4, _8Player, _4Player);
			break;
		case 2:
			yield return ProcessRound(2, _4Player, _2Player);
			break;
		case 1:
			yield return ProcessFinal();
			break;
		}
		UpdatePanel();
		_isProcessingBattle = false;
	}

	private IEnumerator ProcessSpecialBattle(int order, int specialID)
	{
		_isProcessingBattle = true;
		switch (order)
		{
		case 16:
			yield return ProcessSpecialRound(16, _32Player, _16Player, specialID);
			break;
		case 8:
			yield return ProcessSpecialRound(8, _16Player, _8Player, specialID);
			break;
		case 4:
			yield return ProcessSpecialRound(4, _8Player, _4Player, specialID);
			break;
		case 2:
			yield return ProcessSpecialRound(2, _4Player, _2Player, specialID);
			break;
		case 1:
			yield return ProcessSpecialFinal(specialID);
			break;
		}
		UpdatePanel();
		_isProcessingBattle = false;
	}

	private IEnumerator ProcessRound(int matches, List<int> source, List<int> target)
	{
		for (int i = 0; i < matches; i++)
		{
			int num = i * 2;
			int num2 = source[num];
			int num3 = source[num + 1];
			int value;
			if (num2 == 0 && num3 == 0)
			{
				value = 0;
			}
			else if (num2 == 0)
			{
				value = num3;
			}
			else if (num3 == 0)
			{
				value = num2;
			}
			else
			{
				int level = GetLevel(num2);
				int level2 = GetLevel(num3);
				value = ((level > level2) ? num2 : ((level >= level2) ? ((UnityEngine.Random.Range(0, 2) == 0) ? num2 : num3) : num3));
			}
			target[i] = value;
			yield return null;
		}
	}

	private IEnumerator ProcessSpecialRound(int matches, List<int> source, List<int> target, int specialID)
	{
		for (int i = 0; i < matches; i++)
		{
			int num = i * 2;
			int num2 = source[num];
			int num3 = source[num + 1];
			if (num2 == specialID || num3 == specialID)
			{
				OppoID = ((num2 == specialID) ? num3 : num2);
				Debug.Log($"{GetStageName(matches)} 特殊对战开始：{specialID} vs {OppoID}");
				bool result = false;
				yield return StartCoroutine(ExecuteBattle(OppoID, delegate(bool r)
				{
					result = r;
				}));
				target[i] = (result ? specialID : OppoID);
				continue;
			}
			int value;
			if (num2 == 0 && num3 == 0)
			{
				value = 0;
			}
			else if (num2 == 0)
			{
				value = num3;
			}
			else if (num3 == 0)
			{
				value = num2;
			}
			else
			{
				int level = GetLevel(num2);
				int level2 = GetLevel(num3);
				value = ((level > level2) ? num2 : ((level >= level2) ? ((UnityEngine.Random.Range(0, 2) == 0) ? num2 : num3) : num3));
			}
			target[i] = value;
		}
	}

	private IEnumerator ProcessFinal()
	{
		if (_2Player.Count >= 2)
		{
			_1Player[0] = ((UnityEngine.Random.Range(0, 2) == 0) ? _2Player[0] : _2Player[1]);
		}
		yield return null;
	}

	private IEnumerator ProcessSpecialFinal(int specialID)
	{
		if (_2Player.Count < 2)
		{
			yield break;
		}
		int num = _2Player[0];
		int num2 = _2Player[1];
		if (num == specialID || num2 == specialID)
		{
			OppoID = ((num == specialID) ? num2 : num);
			Debug.Log($"决赛特殊对战开始：{specialID} vs {OppoID}");
			bool result = false;
			yield return StartCoroutine(ExecuteBattle(OppoID, delegate(bool r)
			{
				result = r;
			}));
			_1Player[0] = (result ? specialID : OppoID);
		}
		else
		{
			_1Player[0] = ((UnityEngine.Random.Range(0, 2) == 0) ? num : num2);
		}
	}

	private IEnumerator ExecuteBattle(int oppoID, Action<bool> callback)
	{
		bool completed = false;
		bool result = false;
		UIExtraManager.Singleton.HasJoin = true;
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.ContainsKey(oppoID))
		{
			Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(Singleton<GDataManager>.Instance.playerData.m_nPCDataDic[oppoID], jqNpc: false, delegate(bool isWin)
			{
				result = isWin;
				completed = true;
				PanelMain.SetActive(value: true);
				if (!isWin)
				{
					StartCoroutine(DelayedDefeatCoroutine());
				}
			}, isDropGear: false, 1037, isNoPartner: true);
		}
		else
		{
			Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(Singleton<GDataManager>.Instance.playerData.m_touch[oppoID], jqNpc: false, delegate(bool isWin)
			{
				result = isWin;
				completed = true;
				PanelMain.SetActive(value: true);
				if (!isWin)
				{
					StartCoroutine(DelayedDefeatCoroutine());
				}
			}, isDropGear: false, 1037, isNoPartner: true);
		}
		while (!completed)
		{
			yield return null;
		}
		callback(result);
	}

	private IEnumerator ExecuteBattleFinal(int oppoID, Action<bool> callback)
	{
		bool completed = false;
		bool result = false;
		Singleton<NpcManager>.Instance.GoToBattleGeDouNPC(Singleton<GDataManager>.Instance.playerData.m_nPCDataDic[oppoID], jqNpc: false, delegate(bool isWin)
		{
			result = isWin;
			completed = true;
			PanelMain.SetActive(value: true);
			if (!isWin)
			{
				StartCoroutine(DelayedDefeatCoroutine());
			}
		}, isDropGear: false, 1037, isNoPartner: true);
		while (!completed)
		{
			yield return null;
		}
		callback(result);
	}

	private string GetStageName(int matches)
	{
		return matches switch
		{
			16 => "32进16", 
			8 => "16进8", 
			4 => "8进4", 
			2 => "4进2", 
			1 => "2进1", 
			_ => "未知阶段", 
		};
	}

	private void FinalizeTournament()
	{
		SaveRankingData();
		Debug.Log("比赛结束，冠军产生");
		ResultPanel.SetActive(value: true);
	}

	private void SaveRankingData()
	{
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel ?? new WulinModel();
		wulinModel.ThisBiwuListRank = new Dictionary<int, int>();
		RecordEliminatedPlayers(_32Player, _16Player, 32);
		RecordEliminatedPlayers(_16Player, _8Player, 16);
		RecordEliminatedPlayers(_8Player, _4Player, 8);
		RecordEliminatedPlayers(_4Player, _2Player, 4);
		RecordFinalists();
		if (_1Player.Count > 0 && _1Player[0] != 0)
		{
			wulinModel.ThisBiwuListRank[_1Player[0]] = 1;
		}
		wulinModel.StartThisYear = true;
		Singleton<GDataManager>.Instance.playerData.WulinModel = wulinModel;
		Debug.Log($"已保存{wulinModel.ThisBiwuListRank.Count}个参赛者排名数据");
	}

	private void RecordEliminatedPlayers(List<int> currentStage, List<int> nextStage, int rank)
	{
		HashSet<int> hashSet = new HashSet<int>(nextStage.Where((int id) => id != 0));
		foreach (int item in currentStage.Where((int id) => id != 0))
		{
			if (!hashSet.Contains(item))
			{
				Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank[item] = rank;
			}
		}
	}

	private void RecordFinalists()
	{
		if (_2Player.Count < 2)
		{
			return;
		}
		int champion = ((_1Player.Count > 0) ? _1Player[0] : 0);
		foreach (int item in _2Player.Where((int id) => id != 0 && id != champion))
		{
			Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank[item] = 2;
		}
	}

	public void UpdatePanel()
	{
		ScrollView1.verticalNormalizedPosition = 1f;
		Debug.Log("当前比赛：" + CurBattleID);
		switch (CurBattleID)
		{
		case 32:
			DuizhenText.text = "入围赛";
			break;
		case 16:
			DuizhenText.text = "初赛";
			break;
		case 8:
			DuizhenText.text = "复赛";
			break;
		case 4:
			DuizhenText.text = "半决赛";
			break;
		case 2:
			DuizhenText.text = "决赛";
			break;
		}
		for (int i = 0; i < 32; i++)
		{
			_32PlayerNameText[i].text = FormatName(_32Player[i]);
			bool flag = CurBattleID <= 16 && _32Player[i] != 0 && !_16Player.Contains(_32Player[i]);
			_32PlayerNameText[i].color = (flag ? Color.grey : Color.white);
		}
		for (int j = 0; j < 16; j++)
		{
			_16PlayerNameText[j].text = FormatName(_16Player[j]);
			bool flag2 = CurBattleID <= 8 && _16Player[j] != 0 && !_8Player.Contains(_16Player[j]);
			_16PlayerNameText[j].color = (flag2 ? Color.grey : Color.white);
		}
		for (int k = 0; k < 8; k++)
		{
			_8PlayerNameText[k].text = FormatName(_8Player[k]);
			bool flag3 = CurBattleID <= 4 && _8Player[k] != 0 && !_4Player.Contains(_8Player[k]);
			_8PlayerNameText[k].color = (flag3 ? Color.grey : Color.white);
		}
		for (int l = 0; l < 4; l++)
		{
			_4PlayerNameText[l].text = FormatName(_4Player[l]);
			bool flag4 = CurBattleID <= 2 && _4Player[l] != 0 && !_2Player.Contains(_4Player[l]);
			_4PlayerNameText[l].color = (flag4 ? Color.grey : Color.white);
		}
		if (CurBattleID <= 2)
		{
			ScrollView1.verticalNormalizedPosition = 0.5f;
			for (int m = 0; m < 2; m++)
			{
				_2PlayerNameText[m].text = FormatName(_2Player[m]);
				_2PlayerNameText2[m].text = FormatName(_2Player[m]);
				Color color = ((CurBattleID <= 1 && _2Player[m] != 0 && !_1Player.Contains(_2Player[m])) ? Color.grey : Color.white);
				_2PlayerNameText[m].color = color;
				_2PlayerNameText2[m].color = color;
			}
			_1PlayerNameText[0].text = FormatName(_1Player[0]);
			_1PlayerNameText2[0].text = FormatName(_1Player[0]);
			_1PlayerNameText[0].color = Color.white;
			_1PlayerNameText2[0].color = Color.white;
		}
		if (CurBattleID == 1)
		{
			FinalizeTournament();
		}
		if (CurBattleID == 32)
		{
			_2PlayerNameText[0].text = "待定";
			_2PlayerNameText2[0].text = "待定";
			_2PlayerNameText[1].text = "待定";
			_2PlayerNameText2[1].text = "待定";
			_1PlayerNameText[0].text = "待定";
		}
	}

	public void OnPlayerDefeated()
	{
		Debug.Log("玩家比武失败，生成最终排名");
		Dictionary<int, int> dictionary = SimulateFullTournament();
		WulinModel wulinModel = Singleton<GDataManager>.Instance.playerData.WulinModel ?? new WulinModel();
		wulinModel.ThisBiwuListRank = dictionary;
		wulinModel.StartThisYear = true;
		Singleton<GDataManager>.Instance.playerData.WulinModel = wulinModel;
		ResultPanel.SetActive(value: true);
		Debug.Log($"最终排名生成完毕，共{dictionary.Count}人");
		foreach (KeyValuePair<int, int> item in dictionary.OrderBy((KeyValuePair<int, int> x) => x.Value))
		{
			Debug.Log(string.Format("第{0}名：{1} ID:{2}", item.Value, (item.Key == 9999999) ? "玩家" : "NPC", item.Key));
		}
	}

	private Dictionary<int, int> SimulateFullTournament()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		HashSet<int> hashSet = new HashSet<int>(_32Player.Where((int id) => id != 0));
		List<List<int>> list = new List<List<int>>
		{
			new List<int>(_32Player),
			new List<int>(_16Player),
			new List<int>(_8Player),
			new List<int>(_4Player),
			new List<int>(_2Player),
			new List<int>(_1Player)
		};
		int num = CurBattleID switch
		{
			32 => 0, 
			16 => 1, 
			8 => 2, 
			4 => 3, 
			2 => 4, 
			_ => 5, 
		};
		for (int num2 = 0; num2 < num; num2++)
		{
			List<int> list2 = list[num2];
			HashSet<int> hashSet2 = new HashSet<int>(list[num2 + 1].Where((int id) => id != 0));
			foreach (int item2 in list2)
			{
				if (item2 != 0 && !hashSet2.Contains(item2) && !dictionary.ContainsKey(item2))
				{
					dictionary.Add(item2, GetStageRanking(num2));
				}
			}
		}
		for (int num3 = num; num3 < 5; num3++)
		{
			List<int> list3 = list[num3];
			List<int> list4 = new List<int>();
			for (int num4 = 0; num4 < list3.Count && num4 + 1 < list3.Count; num4 += 2)
			{
				int num5 = list3[num4];
				int num6 = list3[num4 + 1];
				int item = ((UnityEngine.Random.Range(0, 2) == 0) ? num5 : num6);
				list4.Add(item);
			}
			HashSet<int> hashSet3 = new HashSet<int>(list4);
			foreach (int item3 in list3)
			{
				if (item3 != 0 && !hashSet3.Contains(item3) && !dictionary.ContainsKey(item3))
				{
					dictionary.Add(item3, GetStageRanking(num3));
				}
			}
			if (num3 + 1 < list.Count)
			{
				list[num3 + 1] = list4;
			}
		}
		if (list[5].Count > 0 && list[5][0] != 0 && !dictionary.ContainsKey(list[5][0]))
		{
			dictionary.Add(list[5][0], 1);
		}
		foreach (int item4 in hashSet)
		{
			if (!dictionary.ContainsKey(item4))
			{
				dictionary.Add(item4, 99);
			}
		}
		return dictionary;
	}

	private int GetStageRanking(int stageIndex)
	{
		return stageIndex switch
		{
			0 => 32, 
			1 => 16, 
			2 => 8, 
			3 => 4, 
			4 => 2, 
			_ => 1, 
		};
	}

	private IEnumerator DelayedDefeatCoroutine()
	{
		yield return new WaitForSeconds(1f);
		OnPlayerDefeated();
	}

	private string FormatName(int id)
	{
		switch (id)
		{
		case 0:
			return "待定";
		case 9999999:
			return Singleton<GDataManager>.Instance.playerData.firstName + Singleton<GDataManager>.Instance.playerData.lastName;
		default:
			if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.ContainsKey(id))
			{
				return Singleton<GDataManager>.Instance.playerData.m_nPCDataDic[id].name;
			}
			return Singleton<GDataManager>.Instance.playerData.m_touch[id].name;
		}
	}

	public void SetDuizhenText()
	{
	}

	private int GetLevel(int id)
	{
		if (id == 0)
		{
			return 0;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_nPCDataDic.TryGetValue(id, out var value))
		{
			return value.attribute;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_touch.TryGetValue(id, out var value2))
		{
			return value2.attribute;
		}
		return 0;
	}

	public void Suc()
	{
		UIManager.Instance.ShowUI<UITip>().ShowTip("提示", "刀兵无眼，群雄争锋，眼下正是扬名良机，是否登擂？", delegate
		{
			CalcBattleBtn(win: true, 9999999);
		}, null);
	}

	public void Fail()
	{
		CalcBattleBtn(win: false, 9999999);
	}

	public void Close()
	{
		UIManager.Instance.CloseUI<UI_Wulin>();
	}

	public void SwitchArea()
	{
		Panel1.SetActive(!Panel1.activeSelf);
		Panel2.SetActive(!Panel2.activeSelf);
	}
}

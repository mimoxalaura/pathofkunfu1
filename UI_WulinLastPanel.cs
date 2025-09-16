using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UI_WulinLastPanel : MonoBehaviour
{
	public List<GameObject> RankList;

	public Text MyText;

	public bool Last = true;

	public void Hide()
	{
		if (Last)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		base.gameObject.SetActive(value: false);
		UIManager.Instance.CloseUI<UI_Wulin>();
	}

	public void OnEnable()
	{
		SetUI();
	}

	public void ShowLastInfo()
	{
		string value = Singleton<GDataManager>.Instance.playerData.firstName + Singleton<GDataManager>.Instance.playerData.lastName;
		if (Singleton<GDataManager>.Instance.playerData.WulinModel == null || Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuList == null || Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuListRank == null)
		{
			Debug.Log("暂无上届比武大会数据");
			return;
		}
		var list = Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuListRank.OrderBy((KeyValuePair<int, int> kv) => kv.Value).Take(32).Select((KeyValuePair<int, int> kv, int index) => new
		{
			NPCId = kv.Key,
			Rank = index + 1
		})
			.ToList();
		StringBuilder stringBuilder = new StringBuilder("----- 上届比武大会排名 -----\n");
		foreach (var item in list)
		{
			if (Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuList.TryGetValue(item.NPCId, out var value2))
			{
				string text = value2.name;
				bool flag = text.Equals(value, StringComparison.Ordinal);
				stringBuilder.AppendLine($"第{item.Rank}名：{text}" + (flag ? "（玩家）" : ""));
			}
			else
			{
				stringBuilder.AppendLine($"第{item.Rank}名：<数据缺失>");
			}
		}
		Debug.Log(stringBuilder.ToString());
	}

	public string GetRankTitle(int rank)
	{
		if (rank < 1)
		{
			return "未上榜";
		}
		if (rank <= 16)
		{
			if (rank <= 4)
			{
				return rank switch
				{
					1 => "武林盟主", 
					2 => "武林亚军", 
					_ => "四强", 
				};
			}
			if (rank <= 8)
			{
				return "八强";
			}
			return "十六强";
		}
		if (rank <= 32)
		{
			return "未入围";
		}
		return "未上榜";
	}

	public int GetRank(int rank)
	{
		Debug.LogError(rank + "DDD");
		if (rank < 1)
		{
			return 0;
		}
		if (rank <= 16)
		{
			if (rank <= 4)
			{
				return rank switch
				{
					1 => 1, 
					2 => 2, 
					_ => 4, 
				};
			}
			if (rank <= 8)
			{
				return 8;
			}
			return 16;
		}
		if (rank <= 32)
		{
			return 32;
		}
		return 0;
	}

	public int[,] ParseTo2DArray(string data)
	{
		string[] array = data.Split(';');
		int[,] array2 = new int[array.Length, 2];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split(',');
			if (array3.Length >= 2)
			{
				int.TryParse(array3[0], out array2[i, 0]);
				int.TryParse(array3[1], out array2[i, 1]);
			}
		}
		return array2;
	}

	public void SetItem(int result)
	{
		string rankTitle = GetRankTitle(result);
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		string text = "";
		List<int> list = new List<int>();
		int num = 0;
		switch (rankTitle)
		{
		case "武林盟主":
		{
			Debug.LogError("给玩家1强奖励");
			num = Data_Wulin.Singleton.GetTimes(1);
			if (num != 0)
			{
				text = Data_Wulin.Singleton.GetItem1(1);
				list = GetAward(num, text);
				for (int m = 0; m < list.Count; m++)
				{
					playerData.AddItem(list[m], UnityEngine.Random.Range(Data_Wulin.Singleton.GetItem1_Count_Min(1), Data_Wulin.Singleton.GetItem1_Count_Max(1)));
				}
			}
			else
			{
				Debug.LogError("没有奖励！");
			}
			int[,] array3 = ParseTo2DArray(Data_Wulin.Singleton.GetConstDrop(1));
			for (int n = 0; n < array3.GetLength(0); n++)
			{
				playerData.AddItem(array3[n, 0], array3[n, 1]);
			}
			break;
		}
		case "武林亚军":
		{
			Debug.LogError("给玩家2强奖励");
			num = Data_Wulin.Singleton.GetTimes(2);
			if (num != 0)
			{
				text = Data_Wulin.Singleton.GetItem1(2);
				list = GetAward(num, text);
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					playerData.AddItem(list[num2], UnityEngine.Random.Range(Data_Wulin.Singleton.GetItem1_Count_Min(2), Data_Wulin.Singleton.GetItem1_Count_Max(2)));
				}
			}
			else
			{
				Debug.LogError("没有奖励！");
			}
			int[,] array4 = ParseTo2DArray(Data_Wulin.Singleton.GetConstDrop(2));
			for (int num3 = 0; num3 < array4.GetLength(0); num3++)
			{
				playerData.AddItem(array4[num3, 0], array4[num3, 1]);
			}
			break;
		}
		case "四强":
		{
			Debug.LogError("给玩家4强奖励");
			num = Data_Wulin.Singleton.GetTimes(3);
			if (num != 0)
			{
				text = Data_Wulin.Singleton.GetItem1(3);
				list = GetAward(num, text);
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					playerData.AddItem(list[num4], UnityEngine.Random.Range(Data_Wulin.Singleton.GetItem1_Count_Min(3), Data_Wulin.Singleton.GetItem1_Count_Max(3)));
				}
			}
			else
			{
				Debug.LogError("没有奖励！");
			}
			int[,] array5 = ParseTo2DArray(Data_Wulin.Singleton.GetConstDrop(3));
			for (int num5 = 0; num5 < array5.GetLength(0); num5++)
			{
				playerData.AddItem(array5[num5, 0], array5[num5, 1]);
			}
			break;
		}
		case "八强":
		{
			Debug.LogError("给玩家8强奖励");
			num = Data_Wulin.Singleton.GetTimes(4);
			if (num != 0)
			{
				text = Data_Wulin.Singleton.GetItem1(4);
				list = GetAward(num, text);
				for (int k = 0; k < list.Count; k++)
				{
					playerData.AddItem(list[k], UnityEngine.Random.Range(Data_Wulin.Singleton.GetItem1_Count_Min(4), Data_Wulin.Singleton.GetItem1_Count_Max(4)));
				}
			}
			else
			{
				Debug.LogError("没有奖励！");
			}
			int[,] array2 = ParseTo2DArray(Data_Wulin.Singleton.GetConstDrop(4));
			for (int l = 0; l < array2.GetLength(0); l++)
			{
				playerData.AddItem(array2[l, 0], array2[l, 1]);
			}
			break;
		}
		case "十六强":
		{
			Debug.LogError("给玩家16强奖励");
			num = Data_Wulin.Singleton.GetTimes(5);
			if (num != 0)
			{
				text = Data_Wulin.Singleton.GetItem1(5);
				list = GetAward(num, text);
				for (int i = 0; i < list.Count; i++)
				{
					playerData.AddItem(list[i], UnityEngine.Random.Range(Data_Wulin.Singleton.GetItem1_Count_Min(5), Data_Wulin.Singleton.GetItem1_Count_Max(5)));
				}
			}
			else
			{
				Debug.LogError("没有奖励！");
			}
			int[,] array = ParseTo2DArray(Data_Wulin.Singleton.GetConstDrop(5));
			for (int j = 0; j < array.GetLength(0); j++)
			{
				playerData.AddItem(array[j, 0], array[j, 1]);
			}
			break;
		}
		case "未入围":
			Debug.LogError("没有奖励！");
			break;
		}
	}

	public List<int> GetAward(int Times, string Pool)
	{
		if (Times == 0)
		{
			return null;
		}
		List<int> list = new List<int>();
		List<int> list2 = Pool.Split(',').Select(int.Parse).ToList();
		System.Random random = new System.Random();
		int num = list2.Count;
		while (num > 1)
		{
			num--;
			int index = random.Next(num + 1);
			int value = list2[index];
			list2[index] = list2[num];
			list2[num] = value;
		}
		list = list2.Take(Times).ToList();
		foreach (int item in list)
		{
			Debug.LogError("玩家获得奖励：" + item);
		}
		return list;
	}

	public void SetUI()
	{
		string value = Singleton<GDataManager>.Instance.playerData.firstName + Singleton<GDataManager>.Instance.playerData.lastName;
		if (Last)
		{
			Debug.LogError("打印上届数据");
			if (Singleton<GDataManager>.Instance.playerData.WulinModel == null || Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuList == null || Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuListRank == null)
			{
				Debug.LogWarning("无有效上届数据");
				return;
			}
			List<KeyValuePair<int, int>> list = Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuListRank.OrderBy((KeyValuePair<int, int> kv) => kv.Value).Take(RankList.Count).ToList();
			for (int num = 0; num < RankList.Count; num++)
			{
				Text component = RankList[num].transform.Find("Name").GetComponent<Text>();
				if (num >= list.Count)
				{
					component.text = $"第{num + 1}名：空缺";
					continue;
				}
				int key = list[num].Key;
				if (Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuList.TryGetValue(key, out var value2))
				{
					string text = value2.name;
					text.Equals(value);
					component.text = text;
				}
				else
				{
					component.text = "未知";
				}
				if (key == 9999999)
				{
					component.text = Singleton<GDataManager>.Instance.playerData.GetName();
					MyText.text = GetRankTitle(num + 1);
				}
			}
			Debug.Log(111);
			return;
		}
		Debug.LogError("打印本届数据");
		UIExtraManager.Singleton.BiwuOpen = false;
		if (Singleton<GDataManager>.Instance.playerData.WulinModel == null || Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuList == null || Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank == null)
		{
			Debug.LogWarning("无有效本届数据");
			return;
		}
		List<KeyValuePair<int, int>> list2 = Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank.OrderBy((KeyValuePair<int, int> kv) => kv.Value).Take(RankList.Count).ToList();
		for (int num2 = 0; num2 < RankList.Count; num2++)
		{
			Text component2 = RankList[num2].transform.Find("Name").GetComponent<Text>();
			if (num2 >= list2.Count)
			{
				component2.text = $"第{num2 + 1}名：空缺";
				continue;
			}
			int key2 = list2[num2].Key;
			if (Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuList.TryGetValue(key2, out var value3))
			{
				string text2 = value3.name;
				text2.Equals(value);
				component2.text = text2;
			}
			else
			{
				component2.text = "未知";
			}
			if (key2 == 9999999)
			{
				component2.text = Singleton<GDataManager>.Instance.playerData.GetName();
				MyText.text = GetRankTitle(num2 + 1);
				SetItem(num2 + 1);
			}
		}
		Debug.Log(222);
		Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuList = Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuList;
		Singleton<GDataManager>.Instance.playerData.WulinModel.LastBiwuListRank = Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank;
		Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuList = null;
		Singleton<GDataManager>.Instance.playerData.WulinModel.ThisBiwuListRank = null;
		Singleton<GDataManager>.Instance.playerData.WulinModel.HasJoin = true;
		Singleton<GDataManager>.Instance.playerData.WulinModel.StartThisYear = true;
	}
}

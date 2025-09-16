using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

public class UIAcupointManager : Singleton<UIAcupointManager>
{
	public List<GameObject> m_allNodeItem = new List<GameObject>();

	public List<GameObject> m_allAcupointFinishNode = new List<GameObject>();

	private List<string> m_allPosName = new List<string>
	{
		"A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
		"K", "L", "M"
	};

	private float m_nodeStartPosX = -417f;

	private float m_nodeStatrPosY = 389f;

	private List<string> m_auxiliayPos = new List<string>();

	private Dictionary<Vector2, HexagonItem> m_allNodeObj = new Dictionary<Vector2, HexagonItem>();

	private List<int> m_allNodeXPos = new List<int>();

	private List<int> m_allNodeYPos = new List<int>();

	private Dictionary<Vector2, bool> m_allHexagonChongHole = new Dictionary<Vector2, bool>();

	public void CreateTendonsItem(Transform nodeParent, int source, CollateralsData collateralsConfig, NPCData npcData = null, UnityAction<int> callBack = null)
	{
		m_allNodeItem.Clear();
		string[] ids = collateralsConfig.acupointId.Split(";");
		nodeParent.SimplePool(ids.Length, delegate(Transform nodeItem, int i)
		{
			int result = 0;
			int.TryParse(ids[i], out result);
			nodeItem.name = result.ToString();
			AcupointItem component = nodeItem.GetComponent<AcupointItem>();
			int num4 = 0;
			component.InitUIData(source == 1, npcData);
			if (source == 1)
			{
				if (GetAcupointNodeState(ids[i], npcData))
				{
					num4 = 2;
				}
				else if (i != 0)
				{
					num4 = 1;
				}
				component.m_AcupointClickCallBack = callBack;
				component.SetUIInfo(num4, isShowTips: true, Singleton<GDataManager>.Instance.m_acupointDataDic[result]);
				if (ids.Length > 1 && i + 1 < ids.Length)
				{
					bool isShow = num4 == 2 && GetAcupointNodeState(ids[i + 1], npcData);
					component.LineState(isShow);
				}
				m_allNodeItem.Add(nodeItem.gameObject);
			}
			else if (source == 2)
			{
				component.SetUIInfo(2, isShowTips: false);
				if (ids.Length > 1 && i + 1 < ids.Length)
				{
					component.LineState(isShow: true);
				}
				m_allAcupointFinishNode.Add(nodeItem.gameObject);
			}
			component.SetNodePosition(Singleton<GDataManager>.Instance.m_acupointDataDic[result].vector3);
		});
		for (int num = 0; num < nodeParent.childCount; num++)
		{
			Transform child = nodeParent.GetChild(num);
			bool num2 = num + 1 >= nodeParent.childCount;
			child.Find("LineItem").gameObject.SetActive(value: false);
			if (!num2)
			{
				Transform child2 = nodeParent.GetChild(num + 1);
				if (child2.gameObject.activeSelf)
				{
					child.Find("LineItem").gameObject.SetActive(value: true);
					Vector3 normalized = (child2.localPosition - child.localPosition).normalized;
					float num3 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
					num3 = ((num3 < 0f) ? (num3 + 360f) : num3);
					child.localRotation = Quaternion.AngleAxis(num3, Vector3.forward);
				}
			}
		}
	}

	public bool MusclesOrVeinsChongHoleState(CollateralsData collateralsConfig, NPCData npcData = null)
	{
		List<int> list = ((npcData == null) ? Singleton<GDataManager>.Instance.playerData.acupointDataList : npcData.acupointDataList);
		string[] array = collateralsConfig.acupointId.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			if (!list.Contains(int.Parse(array[i])))
			{
				return false;
			}
		}
		return true;
	}

	private bool GetAcupointNodeState(string id, NPCData npcData = null)
	{
		return Singleton<UIRoleAttributeDataManager>.Instance.GetAcupointData(Convert.ToInt32(id), npcData);
	}

	public int GetMusclesOrVeinsChongHoleState(CollateralsData collateralsConfig, NPCData npcData = null)
	{
		List<int> list = ((npcData == null) ? Singleton<GDataManager>.Instance.playerData.acupointJlDataList : npcData.acupointJlDataList);
		if (list == null)
		{
			list = new List<int>();
		}
		if (list.Contains(collateralsConfig.id))
		{
			return 2;
		}
		bool flag = true;
		string[] array = collateralsConfig.acupointId.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			if (!GetAcupointNodeState(array[i], npcData))
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return 0;
		}
		return 1;
	}

	public int GetNPCMusclesOrVeinsChongHoleRemainXW(int id, NPCData npcData)
	{
		if (npcData.acupointJlDataList == null)
		{
			npcData.acupointJlDataList = new List<int>();
		}
		if (npcData.acupointDataList == null)
		{
			npcData.acupointDataList = new List<int>();
		}
		if (npcData.acupointJlDataList.Contains(id))
		{
			return 0;
		}
		int num = 0;
		Singleton<GDataManager>.Instance.m_collateralsDataDic.TryGetValue(id, out var value);
		if (value == null)
		{
			return 0;
		}
		foreach (int item in value.acupointId.ToIntList(';'))
		{
			if (!npcData.acupointDataList.Contains(item))
			{
				Singleton<GDataManager>.Instance.m_acupointDataDic.TryGetValue(item, out var value2);
				if (value2 != null)
				{
					num += value2.ChongHoleCount;
				}
			}
		}
		return num;
	}

	public void SetAcupointPos(AcupointData acupointData, Transform nodeItem, Transform itemParent, UnityAction<HexagonItem> callBack = null, Action endCallBack = null)
	{
		m_allNodeObj.Clear();
		m_auxiliayPos.Clear();
		m_allNodeXPos.Clear();
		m_allNodeYPos.Clear();
		if (acupointData.pos.Split(",").Length < 2)
		{
			return;
		}
		string[] strauxiliaryPosList = null;
		if (acupointData.auxiliary != null)
		{
			strauxiliaryPosList = acupointData.auxiliary.Split(";");
		}
		string[] acupointPos = acupointData.StartOrEndPos.Split(";");
		Dictionary<int, AuxiliaryData> strauxiliaryConfig = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		for (int i = 0; i < strauxiliaryPosList.Length; i++)
		{
			if (!string.IsNullOrEmpty(strauxiliaryPosList[i]))
			{
				int key = int.Parse(strauxiliaryPosList[i]);
				if (strauxiliaryConfig.ContainsKey(key))
				{
					m_auxiliayPos.Add(strauxiliaryConfig[key].pos);
				}
			}
		}
		string[] allAuxiliayPos = m_auxiliayPos.ToArray();
		SetAcupointPos(allAuxiliayPos);
		SetAcupointPos(acupointPos);
		string[] acupointPos2 = acupointData.noMove.Split(";");
		SetAcupointPos(acupointPos2);
		StringBuilder stringBuilder = new StringBuilder();
		itemParent.SimplePool(m_allNodeXPos.Count, delegate(Transform item, int index)
		{
			stringBuilder.AppendFormat($"{m_allNodeXPos[index]},{m_allNodeYPos[index]}");
			item.name = stringBuilder.ToString();
			item.SetParent(itemParent);
			item.localPosition = GetNodePosition(index);
			HexagonItem component = item.GetComponent<HexagonItem>();
			if (component != null)
			{
				int num = 0;
				AuxiliaryData auxiliaryData = null;
				if (index < allAuxiliayPos.Length)
				{
					num = 1;
					auxiliaryData = strauxiliaryConfig[int.Parse(strauxiliaryPosList[index])];
					component.HexagonID = auxiliaryData.id;
				}
				else if (index < allAuxiliayPos.Length + 1)
				{
					num = 2;
				}
				else if (index < allAuxiliayPos.Length + 2)
				{
					num = 3;
				}
				component.HexagonStyle = num;
				component.LineStyle = GetRandomLineStyle(num, acupointData.AcupointStyle);
				component.InitUIData();
				SetHexagonTips(num, item, auxiliaryData);
				component.LineStyleActive = num != 0;
				component.m_OpenHexagon = callBack;
			}
			stringBuilder.Length = 0;
			m_allNodeObj.TryAdd(new Vector2(m_allNodeXPos[index], m_allNodeYPos[index]), component);
			stringBuilder.Clear();
		});
	}

	public int GetRandomLineStyle(int style = 0, string randomStr = null)
	{
		if (style != 0 && !string.IsNullOrEmpty(randomStr))
		{
			return randomStr.ToIntList()[0] - 1;
		}
		int num = UnityEngine.Random.Range(1, 100);
		if (num <= 1)
		{
			return 11;
		}
		if (num <= 3)
		{
			return 10;
		}
		if (num <= 7)
		{
			return 9;
		}
		if (num <= 11)
		{
			return 8;
		}
		if (num <= 15)
		{
			return 7;
		}
		if (num <= 25)
		{
			return 6;
		}
		if (num <= 35)
		{
			return 5;
		}
		if (num <= 45)
		{
			return 4;
		}
		if (num <= 55)
		{
			return 3;
		}
		if (num <= 70)
		{
			return 2;
		}
		if (num <= 85)
		{
			return 1;
		}
		_ = 100;
		return 0;
	}

	private void SetHexagonTips(int style, Transform item, AuxiliaryData auxiliaryData = null)
	{
		if (style == 0)
		{
			return;
		}
		TipsShowContect tipsShowContect = new TipsShowContect();
		if (style == 1)
		{
			if (auxiliaryData == null)
			{
				return;
			}
			tipsShowContect.m_title = auxiliaryData.name;
			tipsShowContect.m_content = auxiliaryData.tip;
		}
		else
		{
			string content = ((style == 2) ? Singleton<LanguageManager>.Instance.GetTextByKey("StartPosTip") : Singleton<LanguageManager>.Instance.GetTextByKey("EndPosTip"));
			tipsShowContect.m_content = content;
		}
		item.Find("BtnClick").GetComponent<CommonTips>().SetUiData(tipsShowContect);
	}

	public HexagonItem GetSelfRoundHexagon(Vector2 v2)
	{
		if (!m_allNodeObj.TryGetValue(v2, out var value))
		{
			return null;
		}
		return value;
	}

	public List<Vector2> GetAuxiliaryHexagonV2()
	{
		return (from v2 in m_allNodeObj.Keys.ToList()
			where m_allNodeObj[v2].HexagonStyle == 1
			select v2).ToList();
	}

	public int GetAuxiliaryHexagonID(Vector2 v2)
	{
		if (!m_allNodeObj.TryGetValue(v2, out var value))
		{
			return 0;
		}
		return value.HexagonID;
	}

	private void SetAcupointPos(string[] posList)
	{
		for (int i = 0; i < m_allPosName.Count; i++)
		{
			for (int j = 0; j < posList.Length; j++)
			{
				if (posList[j].Contains(m_allPosName[i]))
				{
					m_allNodeXPos.Add(i + 1);
					string[] array = posList[j].Split(m_allPosName[i]);
					m_allNodeYPos.Add(int.Parse(array[1]));
				}
			}
		}
	}

	private Vector3 GetNodePosition(int index)
	{
		float x = m_nodeStartPosX + (float)((m_allNodeXPos[index] - 1) * 68);
		int num = ((m_allNodeXPos[index] % 2 == 0) ? (40 + (m_allNodeYPos[index] - 1) * 78) : ((m_allNodeYPos[index] - 1) * 78));
		float y = m_nodeStatrPosY - (float)num;
		return new Vector3(x, y);
	}

	public void ChangeHexagonChongHole(NPCData npcData = null)
	{
		m_allHexagonChongHole.Clear();
		Dictionary<int, bool> dictionary = ((npcData == null) ? Singleton<GDataManager>.Instance.playerData.m_auxiliaryState : npcData.m_auxiliaryState);
		List<Vector2> list = m_allNodeObj.Keys.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			HexagonItem hexagonItem = m_allNodeObj[list[i]];
			if (!hexagonItem.LineStyleActive)
			{
				continue;
			}
			if (hexagonItem.CheckHexagonChongHole())
			{
				m_allHexagonChongHole.TryAdd(list[i], value: true);
			}
			if (hexagonItem.HexagonID == 0)
			{
				continue;
			}
			if (dictionary.ContainsKey(hexagonItem.HexagonID))
			{
				if (hexagonItem.HexagonChongHoleState)
				{
					dictionary[hexagonItem.HexagonID] = true;
				}
				else
				{
					dictionary.Remove(hexagonItem.HexagonID);
				}
			}
			else if (hexagonItem.HexagonChongHoleState)
			{
				dictionary.TryAdd(hexagonItem.HexagonID, value: true);
			}
		}
	}

	public bool AllHexagonChongHoleFinsh()
	{
		List<Vector2> list = m_allHexagonChongHole.Keys.ToList();
		List<Vector2> list2 = m_allNodeObj.Keys.ToList();
		Vector2 key = list2.Find((Vector2 v2) => m_allNodeObj[v2].HexagonStyle == 2);
		Vector2 vector = list2.Find((Vector2 v2) => m_allNodeObj[v2].HexagonStyle == 3);
		if (!m_allNodeObj[key].HexagonChongHoleState)
		{
			return false;
		}
		if (!m_allNodeObj[vector].HexagonChongHoleState)
		{
			return false;
		}
		Dictionary<Vector2, bool> dictionary = new Dictionary<Vector2, bool>();
		dictionary.Add(key, value: false);
		int num = 0;
		while (!dictionary.ContainsKey(vector))
		{
			num++;
			bool flag = false;
			List<Vector2> list3 = dictionary.Keys.ToList();
			for (int num2 = 0; num2 < list3.Count; num2++)
			{
				if (dictionary[list3[num2]])
				{
					continue;
				}
				flag = true;
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					if (!(list[num3] == list3[num2]) && m_allNodeObj[list3[num2]].CheckSelectHexagonChongHole(list[num3], m_allNodeObj[list[num3]]))
					{
						if (list[num3] == vector)
						{
							return true;
						}
						if (!dictionary.ContainsKey(list[num3]))
						{
							dictionary[list[num3]] = false;
						}
					}
				}
				dictionary[list3[num2]] = true;
			}
			if (!flag || num > 1000000)
			{
				break;
			}
		}
		return false;
	}

	public bool AllAuxiliaryHexagonChongHoleFinsh(Vector2 startV2, NPCData npcData = null)
	{
		List<Vector2> list = m_allNodeObj.Keys.ToList();
		List<Vector2> list2 = m_allHexagonChongHole.Keys.ToList();
		Vector2 vector = list.Find((Vector2 v2) => m_allNodeObj[v2].HexagonStyle == 3);
		Dictionary<Vector2, bool> dictionary = new Dictionary<Vector2, bool>();
		dictionary.Add(startV2, value: false);
		int num = 0;
		while (!dictionary.ContainsKey(vector))
		{
			num++;
			bool flag = false;
			List<Vector2> list3 = dictionary.Keys.ToList();
			for (int num2 = 0; num2 < list3.Count; num2++)
			{
				if (dictionary[list3[num2]])
				{
					continue;
				}
				flag = true;
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					if (!(list2[num3] == list3[num2]) && m_allNodeObj[list3[num2]].CheckSelectHexagonChongHole(list2[num3], m_allNodeObj[list2[num3]]))
					{
						if (list2[num3] == vector)
						{
							return true;
						}
						if (!dictionary.ContainsKey(list2[num3]))
						{
							dictionary[list2[num3]] = false;
						}
					}
				}
				dictionary[list3[num2]] = true;
			}
			if (!flag || num > 1000000)
			{
				break;
			}
		}
		return false;
	}

	public void SaveMusclesOrVeinsChongHoleData(NPCData npcData)
	{
		if (npcData == null)
		{
			return;
		}
		List<CollateralsData> list = Singleton<GDataManager>.Instance.m_collateralsDataDic.Values.ToList();
		if (npcData.acupointJlDataList == null)
		{
			npcData.acupointJlDataList = new List<int>();
		}
		npcData.acupointJlDataList = npcData.acupointJlDataList.Distinct().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (npcData.acupointJlDataList.Contains(list[i].id) || npcData.acupointDataList.Count <= 0)
			{
				continue;
			}
			string[] array = list[i].acupointId.Split(";");
			bool flag = true;
			for (int j = 0; j < array.Length; j++)
			{
				int item = int.Parse(array[j]);
				if (!npcData.acupointDataList.Contains(item))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				npcData.acupointJlDataList.Add(list[i].id);
			}
		}
	}
}

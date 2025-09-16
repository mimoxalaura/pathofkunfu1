using System;
using System.Collections.Generic;
using Manager;
using UnityEngine;
using UnityEngine.UI;

[Obsolete("已被 UINewJiaoQing 替换")]
public class UINewJiaoQingNpc : MonoBehaviour
{
	public SetRoleAvatar m_myRole;

	public Transform listParent;

	public GameObject listPerfab;

	public GameObject roleAvatar;

	private NPCData m_nPCData;

	private Dictionary<string, Transform> roleParent;

	public void SetData(NPCData data)
	{
		m_nPCData = data;
		SetUiData();
		InitUI();
		InitData();
	}

	private void SetUiData()
	{
		m_myRole.SetData(m_nPCData.avatarName, RoleAvatarShowStrle.HeadFrame_3);
		m_myRole.transform.FindChildByName("name").GetComponent<Text>().text = m_nPCData.name;
	}

	private void InitUI()
	{
		Dictionary<string, FriendshipData> dicFriendship = Singleton<GDataManager>.Instance.dicFriendship;
		Dictionary<int, Transform> dictionary = new Dictionary<int, Transform>();
		roleParent = new Dictionary<string, Transform>();
		if (listParent.childCount > 0)
		{
			listParent.RemoveAllChild();
		}
		foreach (KeyValuePair<string, FriendshipData> item in dicFriendship)
		{
			if (!dictionary.ContainsKey(item.Value.array))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(listPerfab, listParent);
				gameObject.SetActive(value: true);
				roleParent.Add(item.Value.property, gameObject.transform);
				dictionary.Add(item.Value.array, gameObject.transform);
				gameObject.transform.Find("Name").GetComponent<Text>().text = item.Value.txt;
				ColorUtility.TryParseHtmlString(item.Value.color, out var color);
				gameObject.transform.Find("Image").GetComponent<Image>().color = color;
			}
			else
			{
				roleParent.Add(item.Value.property, dictionary[item.Value.array]);
			}
		}
	}

	private void InitData()
	{
		GameObject gameObject = null;
		try
		{
			if (m_nPCData.JiaoQing == null)
			{
				return;
			}
			_ = Singleton<GDataManager>.Instance.playerData;
			foreach (KeyValuePair<string, List<int>> item in m_nPCData.JiaoQing)
			{
				foreach (int item2 in item.Value)
				{
					gameObject = UnityEngine.Object.Instantiate(roleAvatar, roleParent[item.Key].Find("Root"));
					IJiaoQingable jiaoQingableById = Singleton<NpcDataManager>.Instance.GetJiaoQingableById(item2);
					if (jiaoQingableById == null)
					{
						Debug.LogError("交情NPC没有数据");
						gameObject.SetActive(value: false);
						continue;
					}
					SetRoleAvatar component = gameObject.GetComponent<SetRoleAvatar>();
					gameObject.SetActive(value: true);
					component.SetData(jiaoQingableById.avatarName, RoleAvatarShowStrle.HeadFrame_6);
					component.transform.FindChildByName("name").GetComponent<Text>().text = jiaoQingableById.GetName();
					SetTData(jiaoQingableById, gameObject.transform);
				}
				roleParent[item.Key].Find("Scroll/Viewport/Content").GetComponent<RectTransform>().sizeDelta = new Vector2(0f, item.Value.Count * 180);
			}
		}
		catch (Exception)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	private void SetTData(IJiaoQingable npcData, Transform tran)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(npcData.sect);
		string attributeName = npcData.GetAttributeName();
		if (tipsShowContect != null)
		{
			tipsShowContect.tipTriggerDelayTime = 0.1f;
			tipsShowContect.m_title = npcData.GetName();
			tipsShowContect.m_content = "境界：" + attributeName + "\n门派：" + sectName + "\n";
			tran.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
		tran.SetUIGray(!npcData.IsAlive());
		Text component = tran.Find("name").GetComponent<Text>();
		component.gameObject.SetActive(value: true);
		component.text = npcData.GetName();
	}
}

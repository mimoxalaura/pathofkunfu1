using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Obsolete("已被 UINewJiaoQing 替换")]
public class UIJiaoQing : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Main/CommonRoleAvatar")]
	private SetRoleAvatar m_myRole;

	[SerializeField]
	[BindField("Main/Gx/Fm/CommonRoleAvatarF")]
	private SetRoleAvatar m_fRole;

	[SerializeField]
	[BindField("Main/Gx/Fm/CommonRoleAvatarM")]
	private SetRoleAvatar m_mRole;

	[SerializeField]
	[BindField("Main/Gx/Po/CommonRoleAvatar")]
	private SetRoleAvatar m_poRole;

	[SerializeField]
	[BindField("Main/Gx/Sf/CommonRoleAvatar")]
	private SetRoleAvatar m_sfRole;

	[SerializeField]
	[BindField("Main/Gx/Fm/Image")]
	private RectTransform m_fmTranRect;

	[SerializeField]
	[BindField("Main/Gx/Po/Image")]
	private RectTransform m_poTranRect;

	[SerializeField]
	[BindField("Main/Gx/Zn/Image")]
	private RectTransform m_znTranRect;

	[SerializeField]
	[BindField("Main/Gx/Tb/Image")]
	private RectTransform m_tbTranRect;

	[SerializeField]
	[BindField("Main/Gx/Sf/Image")]
	private RectTransform m_sfTranRect;

	[SerializeField]
	[BindField("Main/Gx/Td/Image")]
	private RectTransform m_tdTranRect;

	[SerializeField]
	[BindField("Main/Gx/Jul/Image")]
	private RectTransform m_julTranRect;

	[SerializeField]
	[BindField("Main/Gx/Jl/Image")]
	private RectTransform m_jlTranRect;

	[SerializeField]
	[BindField("Main/Gx/Cd/Image")]
	private RectTransform m_cdTranRect;

	[SerializeField]
	[BindField("Main/Gx/Jl/List")]
	private Transform m_jlTran;

	[SerializeField]
	[BindField("Main/Gx/Jl/List")]
	private GameObject m_jlTranList;

	[SerializeField]
	[BindField("Main/Gx/Tb/List")]
	private Transform m_tbTran;

	[SerializeField]
	[BindField("Main/Gx/Tb/List")]
	private GameObject m_tbTranList;

	[SerializeField]
	[BindField("Main/Gx/Jul/List")]
	private Transform m_julTran;

	[SerializeField]
	[BindField("Main/Gx/Jul/List")]
	private GameObject m_julTranList;

	[SerializeField]
	[BindField("Main/Gx/Zn/List")]
	private Transform m_znlTran;

	[SerializeField]
	[BindField("Main/Gx/Zn/List")]
	private GameObject m_znTranList;

	[SerializeField]
	[BindField("Main/Gx/Td/List")]
	private Transform m_tdlTran;

	[SerializeField]
	[BindField("Main/Gx/Td/List")]
	private GameObject m_tdTranList;

	[SerializeField]
	[BindField("Main/Gx/Cd/List")]
	private Transform m_cdlTran;

	[SerializeField]
	[BindField("Main/Gx/Cd/List")]
	private GameObject m_cdTranList;

	[SerializeField]
	[BindField("Main/ScrollViewOption/Viewport/ContentOption")]
	private Transform m_itemZTran;

	[SerializeField]
	[BindField("Main/ScrollViewOption/Viewport/ContentOption/ItemZ")]
	private GameObject m_itemZ;

	private List<NPCData> JlList = new List<NPCData>();

	private List<NPCData> TbList = new List<NPCData>();

	private List<NPCData> JuanLList = new List<NPCData>();

	private List<NPCData> ZinList = new List<NPCData>();

	private List<NPCData> TudList = new List<NPCData>();

	private List<NPCData> ChoudList = new List<NPCData>();

	private int m_maxItem;

	private List<GameObject> m_allObjList = new List<GameObject>();

	public UnityAction<bool, NPCData> m_jiaoQinAction;

	private bool m_hasPlayer;

	private NPCData m_npcData;

	private void Awake()
	{
		m_jiaoQinAction = InitUIData;
	}

	private void OnEnable()
	{
		m_hasPlayer = true;
		SetUiData();
	}

	private void InitUIData(bool isPlayer, NPCData npcData)
	{
		m_npcData = npcData;
		m_hasPlayer = isPlayer;
		SetUiData();
	}

	private void SetUiData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		string avatarData = (m_hasPlayer ? playerData.avatarData : m_npcData.avatarName);
		m_myRole.SetData(avatarData, RoleAvatarShowStrle.HeadFrame_5);
		string text = (m_hasPlayer ? (playerData.firstName + playerData.lastName) : m_npcData.name);
		m_myRole.transform.FindChildByName("name").GetComponent<Text>().text = text;
		if (m_hasPlayer)
		{
			SetUIData(playerData.m_jiaoQing, playerData);
		}
		else
		{
			SetUIData(m_npcData.m_jiaoQing);
		}
	}

	private void SetUIData(JiaoQingData jiaoQingData, PlayerData playerData = null)
	{
		if (jiaoQingData == null)
		{
			jiaoQingData = new JiaoQingData();
			return;
		}
		if (m_hasPlayer && playerData.m_nPCDataDic == null)
		{
			playerData.m_nPCDataDic = new Dictionary<int, NPCData>();
		}
		if (playerData.m_nPCDataDic == null)
		{
			playerData.m_nPCDataDic = new Dictionary<int, NPCData>();
			return;
		}
		JlList.Clear();
		TbList.Clear();
		JuanLList.Clear();
		ZinList.Clear();
		TudList.Clear();
		ChoudList.Clear();
		foreach (int key in playerData.m_nPCDataDic.Keys)
		{
			if (playerData.m_jiaoQing.peiO != 0 && playerData.m_jiaoQing.peiO == playerData.m_nPCDataDic[key].id)
			{
				m_poRole.SetData(playerData.m_nPCDataDic[key].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_nPCDataDic[key].name;
				m_poRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_nPCDataDic[key], m_poRole.transform);
			}
			if (playerData.m_jiaoQing.ShiF != 0 && playerData.m_jiaoQing.ShiF == playerData.m_nPCDataDic[key].id)
			{
				m_sfRole.SetData(playerData.m_nPCDataDic[key].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_nPCDataDic[key].name;
				m_sfRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_nPCDataDic[key], m_sfRole.transform);
			}
			if (playerData.m_jiaoQing.JinL != null && playerData.m_jiaoQing.JinL.Contains(playerData.m_nPCDataDic[key].id))
			{
				JlList.Add(playerData.m_nPCDataDic[key]);
			}
			if (playerData.m_jiaoQing.TongB != null && playerData.m_jiaoQing.TongB.Contains(playerData.m_nPCDataDic[key].id))
			{
				TbList.Add(playerData.m_nPCDataDic[key]);
			}
			if (playerData.m_jiaoQing.JuanL != null && playerData.m_jiaoQing.JuanL.Contains(playerData.m_nPCDataDic[key].id))
			{
				JuanLList.Add(playerData.m_nPCDataDic[key]);
			}
			if (playerData.m_jiaoQing.Zin != null && playerData.m_jiaoQing.Zin.Contains(playerData.m_nPCDataDic[key].id))
			{
				ZinList.Add(playerData.m_nPCDataDic[key]);
			}
			if (playerData.m_jiaoQing.TuD != null && playerData.m_jiaoQing.TuD.Contains(playerData.m_nPCDataDic[key].id))
			{
				TudList.Add(playerData.m_nPCDataDic[key]);
			}
			if (playerData.m_jiaoQing.ChouD != null && playerData.m_jiaoQing.ChouD.Contains(playerData.m_nPCDataDic[key].id))
			{
				ChoudList.Add(playerData.m_nPCDataDic[key]);
			}
		}
		foreach (int key2 in playerData.m_touch.Keys)
		{
			if (playerData.m_jiaoQing.peiO != 0 && playerData.m_jiaoQing.peiO == playerData.m_touch[key2].touchId)
			{
				m_poRole.SetData(playerData.m_touch[key2].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[key2].name;
				m_poRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_touch[key2], m_poRole.transform);
			}
			if (playerData.m_jiaoQing.ShiF != 0 && playerData.m_jiaoQing.ShiF == playerData.m_touch[key2].touchId)
			{
				m_sfRole.SetData(playerData.m_touch[key2].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[key2].name;
				m_sfRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_touch[key2], m_sfRole.transform);
			}
			if (playerData.m_jiaoQing.JinL != null && playerData.m_jiaoQing.JinL.Contains(playerData.m_touch[key2].touchId))
			{
				JlList.Add(playerData.m_touch[key2]);
			}
			if (playerData.m_jiaoQing.JuanL != null && playerData.m_jiaoQing.JuanL.Contains(playerData.m_touch[key2].touchId))
			{
				JuanLList.Add(playerData.m_touch[key2]);
			}
			if (playerData.m_jiaoQing.TuD != null && playerData.m_jiaoQing.TuD.Contains(playerData.m_touch[key2].touchId))
			{
				TudList.Add(playerData.m_touch[key2]);
			}
			if (playerData.m_jiaoQing.ChouD != null && playerData.m_jiaoQing.ChouD.Contains(playerData.m_touch[key2].touchId))
			{
				ChoudList.Add(playerData.m_touch[key2]);
			}
		}
		List<int> list = new List<int>();
		list.Add(JlList.Count);
		list.Add(TbList.Count);
		list.Add(JuanLList.Count);
		list.Add(ZinList.Count);
		list.Add(TudList.Count);
		list.Add(ChoudList.Count);
		list.SortUp();
		m_jlTranList.SetActive(JlList.Count > 0);
		m_tbTranList.SetActive(TbList.Count > 0);
		m_julTranList.SetActive(JuanLList.Count > 0);
		m_znTranList.SetActive(ZinList.Count > 0);
		m_tdTranList.SetActive(TudList.Count > 0);
		m_cdTranList.SetActive(ChoudList.Count > 0);
		m_maxItem = list[list.Count - 1];
		StartCoroutine("CreaterLocalData");
		StartBgAnmationShow();
	}

	private void OnDisable()
	{
		StopCoroutine("CreaterLocalData");
	}

	private void SetTData(NPCData npcData, Transform tran)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(npcData.attribute);
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(npcData.sect);
		string text = jingjieData.name;
		if (tipsShowContect != null)
		{
			tipsShowContect.m_title = "";
			tipsShowContect.m_content = "境界：" + text + "\n门派：" + sectName + "\n";
			tran.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
	}

	private void StartBgAnmationShow()
	{
		float num = 100f;
		float num2 = 85f;
		m_znTranRect.sizeDelta = new Vector2(100f, num + (float)ZinList.Count * num2);
		m_tbTranRect.sizeDelta = new Vector2(100f, num + (float)TbList.Count * num2);
		m_znTranRect.sizeDelta = new Vector2(100f, num + (float)ZinList.Count * num2);
		m_julTranRect.sizeDelta = new Vector2(100f, num + (float)JuanLList.Count * num2);
		m_jlTranRect.sizeDelta = new Vector2(100f, num + (float)JlList.Count * num2);
		m_cdTranRect.sizeDelta = new Vector2(100f, num + (float)ChoudList.Count * num2);
		m_tdTranRect.sizeDelta = new Vector2(100f, num + (float)TudList.Count * num2);
		m_allObjList.ClearObjList();
		for (int i = 0; i < m_maxItem; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_itemZ);
			gameObject.transform.SetParent(m_itemZTran, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(value: true);
			m_allObjList.Add(gameObject);
		}
	}

	private IEnumerator CreaterLocalData()
	{
		int jiaoQingNum = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[44].c1;
		yield return null;
		m_jlTran.SimplePool((JlList.Count >= jiaoQingNum) ? jiaoQingNum : JlList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(JlList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = JlList[index].name;
			SetTData(JlList[index], item.transform);
		});
		yield return null;
		m_tbTran.SimplePool((TbList.Count >= jiaoQingNum) ? jiaoQingNum : TbList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(TbList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = TbList[index].name;
			SetTData(TbList[index], item.transform);
		});
		yield return null;
		m_julTran.SimplePool((JuanLList.Count >= jiaoQingNum) ? jiaoQingNum : JuanLList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(JuanLList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = JuanLList[index].name;
			SetTData(JuanLList[index], item.transform);
		});
		yield return null;
		m_znlTran.SimplePool((ZinList.Count >= jiaoQingNum) ? jiaoQingNum : ZinList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(ZinList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = ZinList[index].name;
			SetTData(ZinList[index], item.transform);
		});
		yield return null;
		m_tdlTran.SimplePool((TudList.Count >= jiaoQingNum) ? jiaoQingNum : TudList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(TudList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = TudList[index].name;
			SetTData(TudList[index], item.transform);
		});
		yield return null;
		m_cdlTran.SimplePool((ChoudList.Count >= jiaoQingNum) ? jiaoQingNum : ChoudList.Count, delegate(Transform item, int index)
		{
			item.GetComponent<SetRoleAvatar>().SetData(ChoudList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
			item.transform.FindChildByName("name").GetComponent<Text>().text = ChoudList[index].name;
			SetTData(ChoudList[index], item.transform);
		});
	}
}

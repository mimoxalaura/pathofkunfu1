using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Obsolete("已被 UINewJiaoQing 替换")]
public class UIJiaoQingNpc : ViewMonoBehaviour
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

	private int JlListZ;

	private int TbListZ;

	private int JuanLListZ;

	private int ZinListZ;

	private int TudListZ;

	private int ChoudListZ;

	private int m_maxItem;

	private List<GameObject> m_allObjList = new List<GameObject>();

	private NPCData m_nPCData = new NPCData();

	public void SetData(NPCData data)
	{
		m_nPCData = data;
		SetUiData();
	}

	private void SetUiData()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		m_myRole.SetData(m_nPCData.avatarName, RoleAvatarShowStrle.HeadFrame_3);
		m_myRole.transform.FindChildByName("name").GetComponent<Text>().text = m_nPCData.GetOriginName();
		if (m_nPCData.m_jiaoQing == null)
		{
			m_nPCData.m_jiaoQing = new JiaoQingData();
			return;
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
		if (m_nPCData.touchId != 0)
		{
			if (m_nPCData.m_jiaoQing.peiO != 0)
			{
				if (m_nPCData.m_jiaoQing.peiO == 1)
				{
					m_poRole.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_6);
					m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.firstName + playerData.lastName;
					m_poRole.gameObject.SetActive(value: true);
					SetRoleTData(m_poRole.transform);
				}
				else
				{
					m_poRole.SetData(playerData.m_touch[m_nPCData.m_jiaoQing.peiO].avatarName, RoleAvatarShowStrle.HeadFrame_6);
					m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[m_nPCData.m_jiaoQing.peiO].name;
					m_poRole.gameObject.SetActive(value: true);
					SetTData(playerData.m_touch[m_nPCData.m_jiaoQing.peiO], m_poRole.transform);
				}
			}
			if (m_nPCData.m_jiaoQing.father != 0)
			{
				m_fRole.SetData(playerData.m_touch[m_nPCData.m_jiaoQing.father].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_fRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[m_nPCData.m_jiaoQing.father].name;
				m_fRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_touch[m_nPCData.m_jiaoQing.father], m_fRole.transform);
			}
			if (m_nPCData.m_jiaoQing.mother != 0)
			{
				m_mRole.SetData(playerData.m_touch[m_nPCData.m_jiaoQing.mother].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				m_mRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[m_nPCData.m_jiaoQing.mother].name;
				m_mRole.gameObject.SetActive(value: true);
				SetTData(playerData.m_touch[m_nPCData.m_jiaoQing.mother], m_mRole.transform);
			}
			if (m_nPCData.m_jiaoQing.ShiF != 0)
			{
				if (m_nPCData.m_jiaoQing.ShiF == 1)
				{
					m_sfRole.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_6);
					m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.firstName + playerData.lastName;
					m_sfRole.gameObject.SetActive(value: true);
					SetRoleTData(m_sfRole.transform);
				}
				else
				{
					m_sfRole.SetData(playerData.m_touch[m_nPCData.m_jiaoQing.ShiF].avatarName, RoleAvatarShowStrle.HeadFrame_6);
					m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_touch[m_nPCData.m_jiaoQing.ShiF].name;
					m_sfRole.gameObject.SetActive(value: true);
					SetTData(playerData.m_touch[m_nPCData.m_jiaoQing.ShiF], m_sfRole.transform);
				}
			}
			if (m_nPCData.m_jiaoQing.TuD != null)
			{
				foreach (int item in m_nPCData.m_jiaoQing.TuD)
				{
					if (item == 1)
					{
						TudListZ = 1;
					}
					else
					{
						TudList.Add(playerData.m_touch[item]);
					}
				}
			}
			if (m_nPCData.m_jiaoQing.Zin != null)
			{
				foreach (int item2 in m_nPCData.m_jiaoQing.Zin)
				{
					ZinList.Add(playerData.m_touch[item2]);
				}
			}
			if (m_nPCData.m_jiaoQing.TongB != null)
			{
				foreach (int item3 in m_nPCData.m_jiaoQing.TongB)
				{
					TbList.Add(playerData.m_touch[item3]);
				}
			}
			if (m_nPCData.m_jiaoQing.JuanL != null)
			{
				foreach (int item4 in m_nPCData.m_jiaoQing.JuanL)
				{
					if (item4 == 1)
					{
						JuanLListZ = 1;
					}
					else
					{
						JuanLList.Add(playerData.m_touch[item4]);
					}
				}
			}
			if (m_nPCData.m_jiaoQing.JinL != null)
			{
				foreach (int item5 in m_nPCData.m_jiaoQing.JinL)
				{
					if (item5 == 1)
					{
						JlListZ = 1;
					}
					else
					{
						JlList.Add(playerData.m_touch[item5]);
					}
				}
			}
			if (m_nPCData.m_jiaoQing.ChouD != null)
			{
				foreach (int item6 in m_nPCData.m_jiaoQing.ChouD)
				{
					if (item6 == 1)
					{
						ChoudListZ = 1;
					}
					else
					{
						ChoudList.Add(playerData.m_touch[item6]);
					}
				}
			}
		}
		else
		{
			foreach (int key in playerData.m_nPCDataDic.Keys)
			{
				if (m_nPCData.m_jiaoQing.peiO == 1 || m_nPCData.m_jiaoQing.peiO == playerData.m_nPCDataDic[key].id)
				{
					if (m_nPCData.m_jiaoQing.peiO == 1)
					{
						m_poRole.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_6);
						m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.firstName + playerData.lastName;
						m_poRole.gameObject.SetActive(value: true);
						SetRoleTData(m_poRole.transform);
					}
					else
					{
						m_poRole.SetData(playerData.m_nPCDataDic[key].avatarName, RoleAvatarShowStrle.HeadFrame_6);
						m_poRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_nPCDataDic[key].name;
						m_poRole.gameObject.SetActive(value: true);
						SetTData(playerData.m_nPCDataDic[key], m_poRole.transform);
					}
				}
				if (m_nPCData.m_jiaoQing.ShiF == 1 || m_nPCData.m_jiaoQing.ShiF == playerData.m_nPCDataDic[key].id)
				{
					if (m_nPCData.m_jiaoQing.ShiF == 1)
					{
						m_sfRole.SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_6);
						m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.firstName + playerData.lastName;
						m_sfRole.gameObject.SetActive(value: true);
						SetRoleTData(m_sfRole.transform);
					}
					else
					{
						m_sfRole.SetData(playerData.m_nPCDataDic[key].avatarName, RoleAvatarShowStrle.HeadFrame_6);
						m_sfRole.transform.FindChildByName("name").GetComponent<Text>().text = playerData.m_nPCDataDic[key].name;
						m_sfRole.gameObject.SetActive(value: true);
						SetTData(playerData.m_nPCDataDic[key], m_sfRole.transform);
					}
				}
				if (m_nPCData.m_jiaoQing.JinL != null)
				{
					if (m_nPCData.m_jiaoQing.JinL.Contains(1) && JlListZ == 0)
					{
						JlListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.JinL.Contains(playerData.m_nPCDataDic[key].id))
					{
						JlList.Add(playerData.m_nPCDataDic[key]);
					}
				}
				if (m_nPCData.m_jiaoQing.TongB != null)
				{
					if (m_nPCData.m_jiaoQing.TongB.Contains(1) && TbListZ == 0)
					{
						TbListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.TongB.Contains(playerData.m_nPCDataDic[key].id) && !TbList.Contains(playerData.m_nPCDataDic[key]))
					{
						TbList.Add(playerData.m_nPCDataDic[key]);
					}
				}
				if (m_nPCData.m_jiaoQing.JuanL != null)
				{
					if (m_nPCData.m_jiaoQing.JuanL.Contains(1) && JuanLListZ == 0)
					{
						JuanLListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.JuanL.Contains(playerData.m_nPCDataDic[key].id) && !JuanLList.Contains(playerData.m_nPCDataDic[key]))
					{
						JuanLList.Add(playerData.m_nPCDataDic[key]);
					}
				}
				if (m_nPCData.m_jiaoQing.Zin != null)
				{
					if (m_nPCData.m_jiaoQing.Zin.Contains(1) && ZinListZ == 0)
					{
						ZinListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.Zin.Contains(playerData.m_nPCDataDic[key].id) && !ZinList.Contains(playerData.m_nPCDataDic[key]))
					{
						ZinList.Add(playerData.m_nPCDataDic[key]);
					}
				}
				if (m_nPCData.m_jiaoQing.TuD != null)
				{
					if (m_nPCData.m_jiaoQing.TuD.Contains(1) && TudListZ == 0)
					{
						TudListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.TuD.Contains(playerData.m_nPCDataDic[key].id) && !TudList.Contains(playerData.m_nPCDataDic[key]))
					{
						TudList.Add(playerData.m_nPCDataDic[key]);
					}
				}
				if (m_nPCData.m_jiaoQing.ChouD != null)
				{
					if (m_nPCData.m_jiaoQing.ChouD.Contains(1) && ChoudListZ == 0)
					{
						ChoudListZ = 1;
					}
					if (m_nPCData.m_jiaoQing.ChouD.Contains(playerData.m_nPCDataDic[key].id) && !ChoudList.Contains(playerData.m_nPCDataDic[key]))
					{
						ChoudList.Add(playerData.m_nPCDataDic[key]);
					}
				}
			}
		}
		List<int> list = new List<int>();
		list.Add(JlList.Count + JlListZ);
		list.Add(TbList.Count + TbListZ);
		list.Add(JuanLList.Count + JuanLListZ);
		list.Add(ZinList.Count + ZinListZ);
		list.Add(TudList.Count + TudListZ);
		list.Add(ChoudList.Count + ChoudListZ);
		list.SortUp();
		m_jlTranList.SetActive(JlList.Count + JlListZ > 0);
		m_tbTranList.SetActive(TbList.Count + TbListZ > 0);
		m_julTranList.SetActive(JuanLList.Count + JuanLListZ > 0);
		m_znTranList.SetActive(ZinList.Count + ZinListZ > 0);
		m_tdTranList.SetActive(TudList.Count + TudListZ > 0);
		m_cdTranList.SetActive(ChoudList.Count + ChoudListZ > 0);
		m_maxItem = list[list.Count - 1];
		StartBgAnmationShow();
	}

	private void OnEnable()
	{
		StartCoroutine("CreaterLocalData");
	}

	private void OnDisable()
	{
		StopCoroutine("CreaterLocalData");
	}

	private void SetTData(NPCData npcData, Transform tran)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		LichangData lichangDataByNum = Singleton<UIRoleAttributeDataManager>.Instance.GetLichangDataByNum(npcData.lichang);
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(npcData.attribute);
		string text = lichangDataByNum.name;
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(npcData.sect);
		string text2 = jingjieData.name;
		if (tipsShowContect != null)
		{
			tipsShowContect.m_title = npcData.name;
			tipsShowContect.m_content = "境界：" + text2 + "\n门派：" + sectName + "\n立场：" + text + "\n";
			tran.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
	}

	private void SetTData(PlayerData npcData, Transform tran)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(npcData.attribute);
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(npcData.sect);
		string text = jingjieData.name;
		if (tipsShowContect != null)
		{
			tipsShowContect.m_title = npcData.GetName();
			tipsShowContect.m_content = "境界：" + text + "\n门派：" + sectName + "\n";
			tran.FindChildByName("GoBtn").GetComponent<CommonTips>().SetUiData(tipsShowContect);
		}
	}

	private void SetRoleTData(Transform tran)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		TipsShowContect tipsShowContect = new TipsShowContect();
		AttributeData jingjieData = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(playerData.attribute);
		string sectName = GamePlaySingleton<WorldEvolutionManager>.Instance.GetSectName(playerData.sect);
		string text = jingjieData.name;
		if (tipsShowContect != null)
		{
			tipsShowContect.m_title = playerData.GetName();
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

	private void SetPlayerInfo(Transform item)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		item.GetComponent<SetRoleAvatar>().SetData(playerData.avatarData, RoleAvatarShowStrle.HeadFrame_6);
		item.transform.FindChildByName("name").GetComponent<Text>().text = playerData.firstName + playerData.lastName;
		SetTData(playerData, item.transform);
	}

	private IEnumerator CreaterLocalData()
	{
		int jiaoQingNum = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[44].c1;
		yield return null;
		m_jlTran.SimplePool((JlList.Count >= jiaoQingNum) ? jiaoQingNum : (JlList.Count + JlListZ), delegate(Transform item, int index)
		{
			if (index < JlList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(JlList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = JlList[index].name;
				SetTData(JlList[index], item.transform);
			}
			else if (JlListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
		yield return null;
		m_tbTran.SimplePool((TbList.Count >= jiaoQingNum) ? jiaoQingNum : (TbList.Count + TbListZ), delegate(Transform item, int index)
		{
			if (index < TbList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(TbList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = TbList[index].name;
				SetTData(TbList[index], item.transform);
			}
			else if (TbListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
		yield return null;
		m_julTran.SimplePool((JuanLList.Count >= jiaoQingNum) ? jiaoQingNum : (JuanLList.Count + JuanLListZ), delegate(Transform item, int index)
		{
			if (index < JuanLList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(JuanLList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = JuanLList[index].name;
				SetTData(JuanLList[index], item.transform);
			}
			else if (JuanLListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
		yield return null;
		m_znlTran.SimplePool((ZinList.Count >= jiaoQingNum) ? jiaoQingNum : (ZinList.Count + ZinListZ), delegate(Transform item, int index)
		{
			if (index < ZinList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(ZinList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = ZinList[index].name;
				SetTData(ZinList[index], item.transform);
			}
			else if (ZinListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
		yield return null;
		m_tdlTran.SimplePool((TudList.Count >= jiaoQingNum) ? jiaoQingNum : (TudList.Count + TudListZ), delegate(Transform item, int index)
		{
			if (index < TudList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(TudList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = TudList[index].name;
				SetTData(TudList[index], item.transform);
			}
			else if (TudListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
		yield return null;
		m_cdlTran.SimplePool((ChoudList.Count >= jiaoQingNum) ? jiaoQingNum : (ChoudList.Count + ChoudListZ), delegate(Transform item, int index)
		{
			if (index < ChoudList.Count)
			{
				item.GetComponent<SetRoleAvatar>().SetData(ChoudList[index].avatarName, RoleAvatarShowStrle.HeadFrame_6);
				item.transform.FindChildByName("name").GetComponent<Text>().text = ChoudList[index].name;
				SetTData(ChoudList[index], item.transform);
			}
			else if (ChoudListZ != 0)
			{
				SetPlayerInfo(item);
			}
		});
	}
}

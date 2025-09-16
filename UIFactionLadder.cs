using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFactionLadder : MonoBehaviour
{
	public Text[] callText;

	public Text nameText;

	public Text levelText;

	public Text fundText;

	public Transform[] itemPanent;

	public GameObject itemPrefab;

	private List<GameObject> objPool;

	private Dictionary<string, ExplainData> exp = Singleton<GDataManager>.Instance.m_explainDataDic;

	public void UpdateInfo(RuntimeGangData data)
	{
		base.gameObject.SetActive(value: true);
		nameText.text = data.GangName;
		levelText.text = data.GangData.lv.ToString();
		fundText.text = data.GangData.id.ToString();
		Dictionary<int, GangNameData> gangNameDataDic = Singleton<GDataManager>.Instance.m_gangNameDataDic;
		callText[0].text = gangNameDataDic[data.Style].firstName;
		callText[1].text = gangNameDataDic[data.Style].sencondName;
		callText[2].text = gangNameDataDic[data.Style].thirdName;
		callText[3].text = gangNameDataDic[data.Style].fourthName;
		callText[4].text = gangNameDataDic[data.Style].fifthName;
		foreach (KeyValuePair<int, List<int>> item in data.GangAllNpc)
		{
			foreach (int item2 in item.Value)
			{
				NPCData npc = GetNpc(item2);
				if (npc != null)
				{
					UpdateItem(npc, itemPanent[item.Key]);
				}
			}
		}
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.gang == data.GangData.id)
		{
			UpdatePlayerItem(playerData, itemPanent[playerData.gangLv]);
		}
	}

	private void UpdatePlayerItem(PlayerData data, Transform parent)
	{
		GameObject obj = CreateItem(parent);
		obj.transform.Find("name").GetComponent<Text>().text = data.GetName();
		obj.transform.Find("info/Mp").GetComponent<Text>().text = ((data.sect == 0) ? "无" : GamePlaySingleton<WorldEvolutionManager>.Instance.GetAllSectData(data.sect).SectName);
		obj.transform.Find("info/Jj").GetComponent<Text>().text = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(data.attribute).name;
		obj.transform.Find("Avatar").GetComponent<SetRoleAvatar>().SetData(data.avatarData, RoleAvatarShowStrle.HeadFrame_3);
		obj.transform.Find("info/ShowTips").GetComponent<Button>().onClick.RemoveAllListeners();
		obj.transform.Find("info/ShowTips").GetComponent<Button>().onClick.AddListener(delegate
		{
			UIManager.Instance.ShowUI<UITip>().ShowTip("提示", exp["noAttackSelf"].txt, null, null);
		});
	}

	private void UpdateItem(NPCData data, Transform parent)
	{
		GameObject obj = CreateItem(parent);
		obj.transform.Find("name").GetComponent<Text>().text = data.name;
		obj.transform.Find("info/Mp").GetComponent<Text>().text = ((data.sect == 0) ? "无" : GamePlaySingleton<WorldEvolutionManager>.Instance.GetAllSectData(data.sect).SectName);
		obj.transform.Find("info/Jj").GetComponent<Text>().text = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(data.attribute).name;
		obj.transform.Find("Avatar").GetComponent<SetRoleAvatar>().SetData(data.avatarName, RoleAvatarShowStrle.HeadFrame_3);
		obj.transform.Find("info/ShowTips").GetComponent<Button>().onClick.RemoveAllListeners();
		Dictionary<int, CityData> m_cityDataDic = Singleton<GDataManager>.Instance.m_cityDataDic;
		obj.transform.Find("info/ShowTips").GetComponent<Button>().onClick.AddListener(delegate
		{
			if (Singleton<GDataManager>.Instance.playerData.gang == data.gang)
			{
				string content = string.Format(exp["checkTips"].txt, m_cityDataDic[data.birthplace].name);
				UIManager.Instance.ShowUI<UITip>().ShowTip("提示", content, null, null);
			}
			else
			{
				UIManager.Instance.ShowUI<UITip>().ShowTip("提示", exp["joinGangTips2"].txt, null, null);
			}
		});
	}

	private GameObject CreateItem(Transform parent)
	{
		if (objPool == null)
		{
			objPool = new List<GameObject>();
		}
		foreach (GameObject item in objPool)
		{
			if (!item.activeSelf)
			{
				item.transform.SetParent(parent);
				item.transform.localPosition = Vector2.zero;
				item.SetActive(value: true);
				return item;
			}
		}
		GameObject gameObject = Object.Instantiate(itemPrefab, parent);
		gameObject.SetActive(value: true);
		objPool.Add(gameObject);
		return gameObject;
	}

	private void OnDisable()
	{
		if (objPool == null)
		{
			return;
		}
		foreach (GameObject item in objPool)
		{
			item.SetActive(value: false);
		}
	}

	private NPCData GetNpc(int id)
	{
		foreach (KeyValuePair<int, NPCData> item in Singleton<GDataManager>.Instance.playerData.m_nPCDataDic)
		{
			if (item.Value.id == id)
			{
				return item.Value;
			}
		}
		return null;
	}
}

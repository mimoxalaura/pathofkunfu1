using System.Collections.Generic;
using GProject.Data;
using UnityEngine;
using UnityEngine.UI;

public class UISorcery : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	private Transform _transform;

	private GameObject _gameObject;

	private Transform transPartnerList;

	private PlayerData playerData;

	private MonsterData selectPartner;

	private int selectPartnerIndex;

	private List<int> listTeam;

	private List<MySorcery> listMySorcery;

	private List<MySorcery> listMySorceryPartner;

	private List<MySorcery> listMySorceryEmpty;

	private MySorcery selectSorcery;

	private int totalCost = 100;

	private int cost;

	private MySorcery selectMySorcery;

	private int countListMySorceryPartner;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		listMySorcery = null;
		if (listMySorceryPartner != null)
		{
			listMySorceryPartner.Clear();
			listMySorceryPartner = null;
		}
		_transform = null;
		_gameObject = null;
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		InitPartnerList();
		ShowData();
	}

	private void OnDisable()
	{
	}

	private void InitEvent()
	{
		transPartnerList = transforms[0];
	}

	private void InitPartnerList()
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		List<MonsterData> partners = playerData.GetPartners();
		listTeam = playerData.GetListTeamByTeamId(playerData.teamId);
		transPartnerList.SimplePool(partners.Count, delegate(Transform item, int index)
		{
			MonsterData monsterData = partners[index];
			if (monsterData != null)
			{
				Image component = item.FindChildByName("Image").GetComponent<Image>();
				PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(monsterData.id);
				if (partnerDataNewById != null)
				{
					Singleton<GDataManager>.Instance.LoadHeader(component, partnerDataNewById.icon);
				}
				if ((bool)item.Find("CommonRoleAvatar"))
				{
					SetRoleAvatar component2 = item.Find("CommonRoleAvatar").GetComponent<SetRoleAvatar>();
					if ((bool)component2)
					{
						component2.SetData(Singleton<GDataManager>.Instance.playerData.avatarData, RoleAvatarShowStrle.HeadFrame_4);
					}
				}
				item.FindChildByName("TextName").GetComponent<Text>().text = monsterData.name;
				item.FindChildByName("TextOn").gameObject.SetActive(listTeam.Contains(monsterData.id));
				item.FindChildByName("ImageSelect").gameObject.SetActive(selectPartnerIndex == index);
				Button button = item.GetComponent<Button>();
				Button.ButtonClickedEvent onClick = button.onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					UIManager.Instance.EnableButtonFalse(button);
					if (selectPartnerIndex != index)
					{
						if (selectPartnerIndex >= 0 && selectPartnerIndex < partners.Count)
						{
							transPartnerList.GetChild(selectPartnerIndex).Find("ImageSelect").gameObject.SetActive(value: false);
						}
						selectPartnerIndex = index;
						item.FindChildByName("ImageSelect").gameObject.SetActive(value: true);
						selectPartner = monsterData;
						ShowListSorceryPartner();
					}
				});
			}
		});
		if (selectPartnerIndex < partners.Count)
		{
			selectPartner = partners[selectPartnerIndex];
		}
		else if (partners.Count > 0)
		{
			selectPartnerIndex = 0;
			selectPartner = partners[0];
		}
	}

	private void ShowData()
	{
		if (listMySorcery == null)
		{
			listMySorcery = playerData.GetListMySorcery();
		}
		ShowListMySorceryEmypty();
		ShowListSorceryPartner();
	}

	private void GetListSorceryPartner()
	{
		if (listMySorceryPartner == null)
		{
			listMySorceryPartner = new List<MySorcery>();
		}
		else
		{
			listMySorceryPartner.Clear();
		}
		if (selectPartner == null || listMySorcery == null)
		{
			return;
		}
		for (int i = 0; i < listMySorcery.Count; i++)
		{
			if (listMySorcery[i].wear == selectPartner.id)
			{
				listMySorceryPartner.Add(listMySorcery[i]);
			}
		}
	}

	private void GetListMySorceryEmypty()
	{
		if (listMySorceryEmpty == null)
		{
			listMySorceryEmpty = new List<MySorcery>();
		}
		else
		{
			listMySorceryEmpty.Clear();
		}
		if (listMySorcery == null)
		{
			return;
		}
		for (int i = 0; i < listMySorcery.Count; i++)
		{
			if (listMySorcery[i].wear == 0)
			{
				listMySorceryEmpty.Add(listMySorcery[i]);
			}
		}
	}

	private void ShowListMySorceryEmypty()
	{
		GetListMySorceryEmypty();
		texts[1].text = string.Empty;
		transforms[2].SimplePool(listMySorceryEmpty.Count, delegate(Transform item, int index)
		{
			MySorcery mySorcery = listMySorceryEmpty[index];
			SorceryData sorceryDataById = Singleton<GDataManager>.Instance.GetSorceryDataById(mySorcery.id);
			if (sorceryDataById == null)
			{
				item.gameObject.SetActive(value: false);
			}
			else
			{
				if (index == 0 && selectSorcery == null)
				{
					selectSorcery = mySorcery;
				}
				if (selectSorcery == mySorcery)
				{
					texts[1].text = sorceryDataById.textEffect;
				}
				item.FindChildByName("ObjEquip/Select").gameObject.SetActive(selectSorcery == mySorcery);
				Transform transform = item.FindChildByName("Button");
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, sorceryDataById.icon);
				Button button = transform.GetComponent<Button>();
				Button.ButtonClickedEvent onClick = button.onClick;
				item.FindChildByName("TextTitle").GetComponent<Text>().text = sorceryDataById.name;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					button.enabled = false;
					if (selectSorcery == mySorcery)
					{
						selectMySorcery = selectSorcery;
						selectSorcery.wear = selectPartner.id;
						selectSorcery = null;
						ShowListMySorceryEmypty();
						ShowListSorceryPartner();
					}
					else
					{
						selectSorcery = mySorcery;
						ShowListMySorceryEmypty();
					}
					button.enabled = true;
				});
			}
		});
	}

	public Button GetBtnSelectSorcery()
	{
		int num = 0;
		if (listMySorcery != null && selectSorcery != null)
		{
			num = listMySorcery.IndexOf(selectSorcery);
			if (num == -1)
			{
				num = 0;
			}
		}
		if (num >= transforms[2].childCount)
		{
			num = 0;
		}
		return transforms[2].GetChild(num).Find("Button").GetComponent<Button>();
	}

	private void ShowListSorceryPartner()
	{
		GetListSorceryPartner();
		cost = 0;
		countListMySorceryPartner = listMySorceryPartner.Count;
		if (listMySorceryEmpty.Count == 0 && selectMySorcery == null && countListMySorceryPartner > 0)
		{
			selectMySorcery = listMySorceryPartner[0];
		}
		transforms[1].SimplePool(listMySorceryPartner.Count, delegate(Transform item, int index)
		{
			MySorcery mySorcery = listMySorceryPartner[index];
			SorceryData sorceryDataById = Singleton<GDataManager>.Instance.GetSorceryDataById(mySorcery.id);
			if (sorceryDataById == null)
			{
				item.gameObject.SetActive(value: false);
			}
			else
			{
				if (selectMySorcery == mySorcery)
				{
					texts[1].text = sorceryDataById.textEffect;
				}
				item.FindChildByName("ObjEquip/Select").gameObject.SetActive(selectMySorcery == mySorcery);
				Transform transform = item.FindChildByName("Button");
				Image component = transform.GetComponent<Image>();
				Singleton<GDataManager>.Instance.LoadIcon(component, sorceryDataById.icon);
				cost += sorceryDataById.cost;
				Button button = transform.GetComponent<Button>();
				Button.ButtonClickedEvent onClick = button.onClick;
				item.FindChildByName("TextTitle").GetComponent<Text>().text = sorceryDataById.name;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					button.enabled = false;
					if (selectMySorcery == mySorcery)
					{
						selectMySorcery.wear = 0;
						selectMySorcery = null;
						ShowListSorceryPartner();
						ShowListMySorceryEmypty();
					}
					else
					{
						selectMySorcery = mySorcery;
						ShowListSorceryPartner();
					}
					button.enabled = true;
				});
			}
		});
		texts[0].text = $"{totalCost - cost}/{totalCost}";
		images[0].fillAmount = (float)(totalCost - cost) * 1f / (float)totalCost;
	}
}

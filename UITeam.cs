using System.Collections.Generic;
using GProject;
using GProject.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UITeam : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public Transform[] transPos;

	public Transform transTeamSeatObject;

	private Transform _transform;

	private GameObject _gameObject;

	private Transform _transSelectObj;

	private Transform transPartnerList;

	private Vector3 posSelectImage;

	private PlayerData playerData;

	private List<int> listTeam;

	private int selectTeamId;

	private int selectPosIndex = -1;

	private bool needShowAnimationChange;

	private List<int> listTeamIds;

	private TeamData teamData;

	private Vector3 localScalePartner = Vector3.one * 0.2f;

	private MonsterData selectPartner;

	private int selectPartnerIndex;

	private List<MonsterData> partners;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitEvent();
	}

	private void OnDestroy()
	{
		partners = null;
		_transform = null;
		_gameObject = null;
	}

	private void SetActiveLeaveObj(bool active)
	{
		objs[0].SetActive(active);
	}

	public void OnClose()
	{
		_gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		if (playerData == null)
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
		}
		selectPartnerIndex = 0;
		needShowAnimationChange = false;
		listTeamIds = playerData.GetListTeamIds();
		selectTeamId = playerData.teamId;
		listTeam = playerData.GetListTeamByTeamId(selectTeamId);
		ShowTeamList();
		ShowTeam();
	}

	private void OnDisable()
	{
	}

	private void InitEvent()
	{
		transPartnerList = transforms[2];
		posSelectImage = transforms[1].localPosition;
		buttons[0].onClick.RemoveAllListeners();
		buttons[0].enabled = true;
		buttons[0].onClick.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[0]);
			if (selectPosIndex >= 0)
			{
				if (selectPartner.id == 1)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "主角不能离阵", 0L);
				}
				else
				{
					listTeam[selectPosIndex] = 0;
					ShowTeam();
				}
			}
		});
		buttons[1].onClick.RemoveAllListeners();
		buttons[1].enabled = true;
		buttons[1].onClick.AddListener(delegate
		{
			UIManager.Instance.EnableButtonFalse(buttons[1]);
			if (teamData != null && teamData.count > 0)
			{
				int num = 0;
				for (int i = 0; i < listTeam.Count; i++)
				{
					if (listTeam[i] > 0)
					{
						num++;
					}
				}
				if (num < teamData.count)
				{
					UIManager.Instance.ShowGetItemAddToList(null, $"启用阵法需要{teamData.count}人", 0L);
					return;
				}
			}
			if (playerData.teamId == selectTeamId)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "阵法已启用", 0L);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "启用阵法成功", 0L);
				playerData.teamId = selectTeamId;
				ShowTeamList();
				needShowAnimationChange = false;
				ShowSelectActive(needShowAnimationChange);
				ShowTeamSeatObj();
			}
		});
	}

	private void ShowTeamList()
	{
		_ = listTeamIds.Count;
		_ = 1;
		transforms[3].SimplePool(listTeamIds.Count, delegate(Transform trans, int index)
		{
			int teamId = listTeamIds[index];
			TeamData teamDataById = Singleton<GDataManager>.Instance.GetTeamDataById(teamId);
			if (teamDataById == null)
			{
				trans.gameObject.SetActive(value: false);
			}
			else
			{
				trans.Find("TextName").GetComponent<Text>().text = teamDataById.name;
				GameObject obj = trans.Find("SelectBackground").gameObject;
				Toggle component = trans.Find("ToggleTeam").GetComponent<Toggle>();
				GameObject gameObject = trans.Find("ToggleTeam/ImageApply").gameObject;
				obj.SetActive(selectTeamId == teamId);
				component.isOn = selectTeamId == teamId;
				gameObject.SetActive(playerData.teamId == teamId);
				Button button = trans.GetComponent<Button>();
				button.enabled = true;
				Button.ButtonClickedEvent onClick = button.onClick;
				onClick.RemoveAllListeners();
				onClick.AddListener(delegate
				{
					UIManager.Instance.EnableButtonFalse(button);
					if (selectTeamId != teamId)
					{
						selectTeamId = teamId;
						listTeam = playerData.GetListTeamByTeamId(selectTeamId);
						ShowTeamList();
						ShowTeam();
					}
				});
			}
		});
	}

	private void ShowSelectActive(bool active)
	{
		objs[0].SetActive(active);
	}

	private void ShowTeam()
	{
		ShowSelectActive(active: false);
		InitPartnerList();
		ShowTeamSeatObj();
	}

	private void SetBackPartnerObj()
	{
		int childCount = transTeamSeatObject.childCount;
		Transform transform = null;
		for (int i = 0; i < childCount; i++)
		{
			transform = transTeamSeatObject.GetChild(i).Find("Seat");
			if (transform != null && transform.childCount > 0)
			{
				for (int num = transform.childCount - 1; num >= 0; num--)
				{
					UIManager.Instance.BackPartnerAnimationUI(transform.GetChild(num));
				}
			}
		}
	}

	private Transform SetBackPartnerObj(Transform transSeat, string modeUI)
	{
		Transform result = null;
		if (transSeat != null && transSeat.childCount > 0)
		{
			Transform transform = null;
			for (int num = transSeat.childCount - 1; num >= 0; num--)
			{
				transform = transSeat.GetChild(num);
				if (transform.name.Equals(modeUI))
				{
					result = transform;
				}
				else
				{
					UIManager.Instance.BackPartnerAnimationUI(transform);
				}
			}
		}
		return result;
	}

	private void ShowTeamSeatObj()
	{
		teamData = Singleton<GDataManager>.Instance.GetTeamDataById(selectTeamId);
		List<bool> listPosAble = teamData.GetListPosAble();
		texts[0].text = teamData.textTip;
		texts[1].text = teamData.textEffect;
		texts[2].text = teamData.textLimit;
		texts[3].text = teamData.name;
		transTeamSeatObject.SimplePool(listTeam.Count, delegate(Transform trans, int index)
		{
			Transform transform = trans.Find("Seat");
			GameObject obj = trans.Find("ImageSeatOn").gameObject;
			GameObject gameObject = trans.Find("BtnSeat").gameObject;
			GameObject gameObject2 = trans.Find("BtnSeatPartner").gameObject;
			Button btnSeat = gameObject.GetComponent<Button>();
			Button btnSeatPartner = gameObject2.GetComponent<Button>();
			GameObject gameObject3 = trans.Find("ImageTeamPoint").gameObject;
			btnSeat.enabled = true;
			btnSeatPartner.enabled = true;
			obj.SetActive(listPosAble[index]);
			MonsterData Partner = null;
			if (listTeam[index] > 0)
			{
				Partner = playerData.GetPartner(listTeam[index]);
				if (Partner != null)
				{
					gameObject3.SetActive(value: false);
					Transform transform2 = SetBackPartnerObj(transform, Partner.GetModelUI());
					if (transform2 == null)
					{
						transform2 = UIManager.Instance.GetPartnerAnimationUI(Partner.GetModelUI());
					}
					transform2.localScale = localScalePartner;
					transform2.localPosition = new Vector3(0f, 136f);
					transform2.SetParent(transform, worldPositionStays: false);
					SkeletonGraphicPlayAnimationAtEvent component = transform2.GetComponent<SkeletonGraphicPlayAnimationAtEvent>();
					if (component != null)
					{
						if (Partner == playerData.GetPartner(1))
						{
							if (playerData.GetSkinOnBody(selectPartner.id, GProject.SkinType.衣服) == null)
							{
								component.skeletonGraphic.Skeleton.SetSkin(component.skeletonGraphic.SkeletonData.GetSkinNameByIndex(1));
							}
							else
							{
								component.skeletonGraphic.Skeleton.SetSkin(component.skeletonGraphic.SkeletonData.GetSkinNameByIndex(2));
							}
							component.skeletonGraphic.Skeleton.SetSlotsToSetupPose();
						}
						component.PlayAnimationLooping(Partner.GetSpineUIAnimationName());
					}
				}
			}
			if (Partner == null)
			{
				gameObject3.SetActive(listPosAble[index] && needShowAnimationChange);
				SetBackPartnerObj(transform, null);
			}
			gameObject2.SetActive(Partner != null);
			UnityAction call = delegate
			{
				btnSeat.enabled = false;
				btnSeatPartner.enabled = false;
				if (Partner == null)
				{
					ShowSelectActive(active: false);
					for (int i = 0; i < listTeam.Count; i++)
					{
						if (listTeam[i] == selectPartner.id)
						{
							listTeam[i] = 0;
							break;
						}
					}
					listTeam[index] = selectPartner.id;
					ShowTeamSeatObj();
					InitPartnerList();
				}
				else
				{
					selectPosIndex = index;
					selectPartner = Partner;
					selectPartnerIndex = 0;
					if (partners != null)
					{
						selectPartnerIndex = partners.IndexOf(selectPartner);
					}
					needShowAnimationChange = true;
					InitPartnerList();
					ShowTeamSeatObj();
					ShowSelectActive(active: true);
				}
				btnSeat.enabled = true;
				btnSeatPartner.enabled = true;
			};
			btnSeat.onClick.RemoveAllListeners();
			btnSeatPartner.onClick.RemoveAllListeners();
			if (listPosAble[index])
			{
				btnSeat.onClick.AddListener(call);
				btnSeatPartner.onClick.AddListener(call);
			}
		});
	}

	public Button GetAEmptySeat()
	{
		if (teamData == null)
		{
			return null;
		}
		List<bool> listPosAble = teamData.GetListPosAble();
		int index = 0;
		if (listTeam[index] > 0 || !listPosAble[index])
		{
			index = 5;
			if (listTeam[index] > 0 || !listPosAble[index])
			{
				for (int i = 1; i < listTeam.Count; i++)
				{
					if (i != 5 && listTeam[i] == 0 && listPosAble[i])
					{
						index = i;
						break;
					}
				}
			}
		}
		return transTeamSeatObject.GetChild(index).Find("BtnSeat").GetComponent<Button>();
	}

	private void InitPartnerList()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		partners = playerData.GetPartners();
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
					if (selectPartnerIndex == index)
					{
						selectPosIndex = listTeam.IndexOf(selectPartner.id);
						needShowAnimationChange = !needShowAnimationChange;
						ShowSelectActive(needShowAnimationChange && selectPosIndex >= 0);
						ShowTeamSeatObj();
					}
					else
					{
						if (selectPartnerIndex >= 0 && selectPartnerIndex < partners.Count)
						{
							transPartnerList.GetChild(selectPartnerIndex).Find("ImageSelect").gameObject.SetActive(value: false);
						}
						selectPartnerIndex = index;
						item.FindChildByName("ImageSelect").gameObject.SetActive(value: true);
						needShowAnimationChange = true;
						selectPartner = monsterData;
						selectPosIndex = listTeam.IndexOf(selectPartner.id);
						ShowSelectActive(needShowAnimationChange && selectPosIndex >= 0);
						ShowTeamSeatObj();
					}
				});
			}
		});
		if (selectPartnerIndex < partners.Count)
		{
			selectPartner = partners[selectPartnerIndex];
			selectPosIndex = listTeam.IndexOf(selectPartner.id);
		}
		else if (partners.Count > 0)
		{
			selectPartnerIndex = 0;
			selectPartner = partners[0];
			selectPosIndex = listTeam.IndexOf(selectPartner.id);
		}
	}

	public Button GetBtnPartnerIsNotCurrentTeamMember()
	{
		Button button = null;
		MonsterData monsterData = null;
		for (int i = 0; i < partners.Count; i++)
		{
			monsterData = partners[i];
			if (!listTeam.Contains(monsterData.id))
			{
				button = transPartnerList.GetChild(i).GetComponent<Button>();
				break;
			}
		}
		if (button == null)
		{
			button = transPartnerList.GetChild(0).GetComponent<Button>();
		}
		return button;
	}

	private void SetSelectTransPos(int posIndex, Transform trans)
	{
		if (_transSelectObj != null)
		{
			_transSelectObj.position = Vector3.zero;
			_transSelectObj.SetParent(transPos[posIndex], worldPositionStays: false);
		}
	}
}

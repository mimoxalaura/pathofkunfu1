using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using GProject;
using GProject.Data;
using IEvent;
using UI.UIRoleAttribute;
using UnityEngine;
using UnityEngine.UI;

public class GuideManager : GamePlaySingleton<GuideManager>
{
	private GuideData guideData;

	public int m_guideEquipWuxueId;

	public int m_guideEquipZbId;

	public bool StartRunTile;

	private Type myType;

	private Button selectButton;

	public bool IsOnGuide { get; internal set; }

	public void Init()
	{
		EventSystem.Bind(EventName.OnClickGuideArea, OnClickGuideArea);
		EventSystem.Bind(EventName.OnClickTile, OnClickTile);
		EventSystem.Bind(EventName.OnJumpGuide, OnJumpGuide);
		myType = typeof(GuideManager);
	}

	public void Destroy()
	{
		EventSystem.UnBind(EventName.OnClickGuideArea, OnClickGuideArea);
		EventSystem.UnBind(EventName.OnClickTile, OnClickTile);
		EventSystem.UnBind(EventName.OnJumpGuide, OnJumpGuide);
		selectButton = null;
		guideData = null;
	}

	private void OnClickTile()
	{
		OnClickGuideArea();
	}

	private void OnJumpGuide()
	{
		GamePlaySingleton<GuideManager>.Instance.IsOnGuide = false;
		if (guideData == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(guideData.endCondition))
		{
			MethodInfo method = myType.GetMethod(guideData.endCondition.Trim());
			if (method != null)
			{
				method.Invoke(GamePlaySingleton<GuideManager>.Instance, null);
			}
		}
		guideData = null;
	}

	public void OnReachTile()
	{
		if (StartRunTile && guideData != null && guideData.guideType == GuideType.ClickTile)
		{
			StartRunTile = false;
			_ = guideData.nextId;
			ShowMainUI();
			OnEndGuide();
		}
	}

	private void OnClickGuideArea()
	{
		selectButton = null;
		if (guideData == null)
		{
			return;
		}
		if (guideData.guideType == GuideType.ClickTile)
		{
			GuideMask.Self.Close();
			List<int> listPosOffset = guideData.GetListPosOffset();
			if (listPosOffset != null && listPosOffset.Count > 1)
			{
				TileView tileView = MapManager.Instance.curretMapView.GetTileView(new Point(listPosOffset[0], listPosOffset[1]));
				if (tileView != null)
				{
					StartRunTile = true;
					MapManager.Instance.RunToTileView(tileView);
				}
			}
		}
		else
		{
			OnEndGuide();
		}
	}

	private void OnEndGuide()
	{
		int nextGuideId = guideData.nextId;
		if (!string.IsNullOrEmpty(guideData.endCondition))
		{
			MethodInfo method = myType.GetMethod(guideData.endCondition.Trim());
			if (method != null && !(bool)method.Invoke(GamePlaySingleton<GuideManager>.Instance, null))
			{
				nextGuideId = guideData.id;
			}
		}
		if (nextGuideId > 0 && Singleton<GDataManager>.Instance.GetGuideDataById(nextGuideId) != null)
		{
			if (guideData.hideMaskWhileDelay == 1)
			{
				GuideMask.Self.SetMaskAlpha(0f);
			}
			UIManager.Instance.DelayDoSomething(guideData.delay, delegate
			{
				StartGuide(nextGuideId);
			});
		}
		else
		{
			GuideMask.Self.Close();
			GamePlaySingleton<GuideManager>.Instance.IsOnGuide = false;
			if (guideData.id == 1004)
			{
				Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon = true;
			}
		}
		guideData = null;
	}

	public void StartGuide(int guideId)
	{
		IsOnGuide = true;
		guideData = Singleton<GDataManager>.Instance.GetGuideDataById(guideId);
		if (guideData != null)
		{
			GuideMask.Self.SetClickFalse();
			if (!string.IsNullOrEmpty(guideData.condition))
			{
				MethodInfo method = myType.GetMethod(guideData.condition.Trim());
				if (method != null && !(bool)method.Invoke(GamePlaySingleton<GuideManager>.Instance, null))
				{
					return;
				}
			}
			if (guideData.guideType == GuideType.ClickUI)
			{
				if (guideData.ui == null)
				{
					return;
				}
				if (string.IsNullOrEmpty(guideData.method))
				{
					Debug.LogErrorFormat("引导 方法为空 guideId:{0}", guideData.id);
					return;
				}
				MethodInfo method2 = myType.GetMethod(guideData.method.Trim());
				if (method2 != null)
				{
					RectTransform rectTransform = method2.Invoke(GamePlaySingleton<GuideManager>.Instance, null) as RectTransform;
					if (rectTransform != null)
					{
						GuideMask.Self.Play(guideData, rectTransform, selectButton, guideData.GetListOffset(), guideData.GetListPosOffset());
						GuideMask.Self.ShowExitGuide(guideData.jump);
					}
				}
				else
				{
					Debug.LogErrorFormat("引导 找不到方法:{0}", guideData.method);
				}
			}
			else if (guideData.guideType == GuideType.ClickTile)
			{
				GuideMask.Self.Close();
				List<int> listPosOffset = guideData.GetListPosOffset();
				if (listPosOffset != null && listPosOffset.Count > 1)
				{
					GuideToTile(listPosOffset);
				}
			}
		}
		else
		{
			Debug.LogErrorFormat("引导表找不到guideId:{0}", guideId);
		}
	}

	public void GuideToTile(List<int> tilePos)
	{
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(new Point(tilePos[0], tilePos[1]));
		if ((bool)tileView)
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (uI != null)
			{
				uI.ShowMainUI(active: false);
			}
			MapManager.Instance.GuideToTile(tileView);
		}
	}

	public void ShowMainUI()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI != null)
		{
			uI.ShowMainUI(active: true);
		}
	}

	public RectTransform GetOnUIMainBtnBag()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.m_AttributeBtn;
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIMainBtnSkill()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.buttons[7];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIMainBtnTeam()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.buttons[8];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIMainBtnPlayer()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.buttons[4];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIMainBtnBox()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.GetButtonTouchViewBox();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIMainBtnOptionFirst()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		selectButton = uI.GetBtnOptionFirst();
		return selectButton.GetComponent<RectTransform>();
	}

	public bool IsBoxEmpty()
	{
		UIBox uI = UIManager.Instance.GetUI<UIBox>();
		if (uI != null)
		{
			if (uI.IsBoxEmpty())
			{
				UIManager.Instance.CloseUI<UIBox>();
				return true;
			}
			return false;
		}
		return true;
	}

	public RectTransform GetOnUIBoxBtnActive()
	{
		RectTransform result = null;
		UIBox uI = UIManager.Instance.GetUI<UIBox>();
		selectButton = uI.GetButtonItemActive();
		if (selectButton != null)
		{
			result = selectButton.GetComponent<RectTransform>();
		}
		return result;
	}

	public RectTransform GetOnUIBoxBtnFirst()
	{
		UIBag uI = UIManager.Instance.GetUI<UIBag>();
		selectButton = uI.GetFirstItemButton();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIBagBtnFirst()
	{
		return UIManager.Instance.GetUI<UIRoleAttribute>().GetPage(1);
	}

	public RectTransform GetBagWeaponPage()
	{
		return UIManager.Instance.GetUI<UIRoleAttribute>().GetBagPage(0);
	}

	public RectTransform GetBagFirstItem()
	{
		RectTransform bagItem = UIManager.Instance.GetUI<UIRoleAttribute>().GetBagItem(0);
		if (bagItem != null)
		{
			selectButton = bagItem.FindChildByName("Button").GetComponent<Button>();
			return bagItem;
		}
		return null;
	}

	public RectTransform GetOnUIBagBtnUse()
	{
		UIBag uI = UIManager.Instance.GetUI<UIBag>();
		selectButton = uI.buttons[0];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIBagBtnClose()
	{
		UIBag uI = UIManager.Instance.GetUI<UIBag>();
		selectButton = uI.buttons[2];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetUIBagOptionBtnBook()
	{
		UIBag uI = UIManager.Instance.GetUI<UIBag>();
		selectButton = uI.GetOptionBtn(GProject.ItemType.秘籍);
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUITipSelectBtnUse()
	{
		UITipSelectPartner uI = UIManager.Instance.GetUI<UITipSelectPartner>();
		selectButton = uI.GetFirstItemButton();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueButtonMagic()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.GetOptionBtn("ButtonMagic");
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueButtonKongfu()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.GetOptionBtn("ButtonKongfu");
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueButtonDodge()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.GetOptionBtn("ButtonDodge");
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueBtnUse()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.buttons[0];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueBtnClose()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.buttons[3];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueBtnLevelUP()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.buttons[1];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUIWuXueBtnAddSpeed()
	{
		UIWuXue uI = UIManager.Instance.GetUI<UIWuXue>();
		selectButton = uI.buttons[2];
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetOnUISorceryBtnSelectSorcery()
	{
		UISorcery uI = UIManager.Instance.GetUI<UISorcery>();
		selectButton = uI.GetBtnSelectSorcery();
		return selectButton.GetComponent<RectTransform>();
	}

	public bool PauseGame()
	{
		Time.timeScale = 0f;
		return true;
	}

	public bool ResumeGame()
	{
		Time.timeScale = 1f;
		return true;
	}

	public bool ResumeBattle()
	{
		Debug.LogError("ResumeBattle");
		ResumeGame();
		if (Battle.Instance != null)
		{
			Battle.Instance.RunAMonster();
			Debug.LogError("ResumeBattle");
		}
		return true;
	}

	public RectTransform GetOnBattleButtonUseSkill()
	{
		RectTransform result = null;
		if (Battle.Instance != null)
		{
			selectButton = Battle.Instance.GetButtonUseSkill();
			result = selectButton.GetComponent<RectTransform>();
		}
		return result;
	}

	public RectTransform GetOnBattleButtonAutoSkill()
	{
		RectTransform result = null;
		selectButton = null;
		if (Battle.Instance != null)
		{
			result = Battle.Instance.GetButtonAutoSkill();
		}
		return result;
	}

	public RectTransform GetUITipSelectItemBtnUse()
	{
		UITipSelectItem uI = UIManager.Instance.GetUI<UITipSelectItem>();
		selectButton = uI.GetBtnUse();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetUITipSelectItemBtnItemFirst()
	{
		UITipSelectItem uI = UIManager.Instance.GetUI<UITipSelectItem>();
		selectButton = uI.GetBtnItemFirst();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetUITeamBtnEmptySeat()
	{
		UITeam uI = UIManager.Instance.GetUI<UITeam>();
		selectButton = uI.GetAEmptySeat();
		return selectButton.GetComponent<RectTransform>();
	}

	public RectTransform GetUITeamIsNotCurrentTeamMember()
	{
		UITeam uI = UIManager.Instance.GetUI<UITeam>();
		selectButton = uI.GetBtnPartnerIsNotCurrentTeamMember();
		return selectButton.GetComponent<RectTransform>();
	}

	public bool OnClickBagFirstWeapon()
	{
		UIManager.Instance.GetUI<UIRoleAttribute>().GetPageView(1);
		MyEuipData myEuipData = Singleton<GDataManager>.Instance.playerData.GetMyEuipData(m_guideEquipZbId);
		if (myEuipData != null)
		{
			GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
			if (gEquipData != null)
			{
				Singleton<PlayerDataManager>.Instance.AddQingJi(gEquipData.子类);
				Singleton<PlayerDataManager>.Instance.AddZhongji(gEquipData.子类);
			}
			EventSystem.Fire(EventName.OnUpEuipData, myEuipData.guid);
			Singleton<PlayerDataManager>.Instance.UpEquip(myEuipData);
			Singleton<PlayerDataManager>.Instance.RemoveItemRed(myEuipData.guid);
			GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Equip);
			return true;
		}
		if (Singleton<GDataManager>.Instance.playerData.myEuipList.ContainsKey(2))
		{
			MyEuipData myEuipData2 = Singleton<GDataManager>.Instance.playerData.myEuipList[2];
			if (myEuipData2 != null)
			{
				GEquipData gEquipData2 = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData2.quipId);
				if (gEquipData2 != null)
				{
					Singleton<PlayerDataManager>.Instance.AddQingJi(gEquipData2.子类);
					Singleton<PlayerDataManager>.Instance.AddZhongji(gEquipData2.子类);
				}
				Singleton<PlayerDataManager>.Instance.RemoveItemRed(myEuipData2.guid);
				GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ERedPointID.XL_Equip);
				return true;
			}
		}
		return false;
	}

	public RectTransform GetBagMijiPage()
	{
		return UIManager.Instance.GetUI<UIRoleAttribute>().GetBagPage(4);
	}

	public RectTransform GetBagSecondItem()
	{
		RectTransform bagItem = UIManager.Instance.GetUI<UIRoleAttribute>().GetBagItem(1);
		selectButton = bagItem.FindChildByName("Button").GetComponent<Button>();
		return bagItem;
	}

	public RectTransform GetOnUIWuxueBtnFirst()
	{
		return UIManager.Instance.GetUI<UIRoleAttribute>().GetPage(4);
	}

	public RectTransform GetUIWuxueDSQRBtnFirst()
	{
		UIWuXueNew martialArts = UIManager.Instance.GetUI<UIRoleAttribute>().GetMartialArts();
		int index = 1;
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(m_guideEquipWuxueId);
		if (gItemDataById != null && gItemDataById.使用效果.Contains("1;"))
		{
			int.TryParse(gItemDataById.使用效果.Split(";")[1], out var result);
			Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
			if (dicBattleWuxueToSkillData.ContainsKey(result))
			{
				index = dicBattleWuxueToSkillData[result].GetWeaponId() - 1;
				if (martialArts.content_wuxue.GetChild(index) == null)
				{
					index = 1;
				}
			}
		}
		return martialArts.content_wuxue.GetChild(index).GetComponent<RectTransform>();
	}

	public RectTransform GetUIWuxueBtnUse()
	{
		RectTransform component = (UIManager.Instance.GetUI<UIRoleAttribute>().GetPageView(4) as UIWuXueNew).btn_wxUse.GetComponent<RectTransform>();
		Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue = true;
		EventSystem.Fire(EventName.OnChengJiu, ChengJiuType.ChengJiu_1);
		return component;
	}

	public bool OnUseMiji()
	{
		MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(m_guideEquipWuxueId);
		Singleton<PlayerDataManager>.Instance.UseItem(myItemData);
		GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(m_guideEquipWuxueId);
		if (gItemDataById != null)
		{
			int.TryParse(gItemDataById.使用效果.Split(";")[1], out var result);
			string[] array = gItemDataById.自动学习招式.Split(";");
			PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
			if (playerData.m_allOnSkillList == null)
			{
				playerData.m_allOnSkillList = new List<string>();
			}
			if (playerData.m_allSkillList == null)
			{
				playerData.m_allSkillList = new Dictionary<int, List<string>>();
			}
			if (playerData.m_allSkillList.ContainsKey(result))
			{
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!playerData.m_allSkillList[result].Contains(text))
					{
						playerData.m_allSkillList[result].Add(text);
						playerData.m_allOnSkillList.Add(text);
						Singleton<PlayerDataManager>.Instance.AddZaoYiByWuXueSkillId(text);
					}
				}
			}
			else
			{
				List<string> list = new List<string>();
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					list.Add(text2);
					playerData.m_allOnSkillList.Add(text2);
					Singleton<PlayerDataManager>.Instance.AddZaoYiByWuXueSkillId(text2);
				}
				playerData.m_allSkillList[result] = list;
			}
		}
		return true;
	}
}

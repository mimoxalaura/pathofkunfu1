using System;
using System.Collections.Generic;
using System.Linq;
using GProject;
using GProject.Data;
using UnityEngine;

public class RedPointManager : GamePlaySingleton<RedPointManager>
{
	public const int IdStep = 1000;

	public const int IdSubStep = 50;

	public const int IdSubStep_SX = 10;

	private Dictionary<ERedPointID, RedPointItem> dicRedPoint;

	private Dictionary<ERedPointID, RedPointItem> dicRedPointNew;

	private List<RedPointItem> nowRedPointItemList;

	private GameObject prefab;

	private bool isInited;

	public void Init()
	{
		if (isInited)
		{
			return;
		}
		isInited = true;
		dicRedPoint = new Dictionary<ERedPointID, RedPointItem>();
		dicRedPointNew = new Dictionary<ERedPointID, RedPointItem>();
		nowRedPointItemList = new List<RedPointItem>();
		prefab = MonoSingleton<ResManager>.Instance.GetObjByName("UIRedPoint");
		if (Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new == null)
		{
			Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new = new Dictionary<string, bool>();
		}
		if (Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new.ContainsKey("init"))
		{
			return;
		}
		Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new["init"] = true;
		foreach (MyItemData listMyItemDatum in Singleton<GDataManager>.Instance.playerData.GetListMyItemData())
		{
			if (listMyItemDatum._guid != null && !Singleton<GDataManager>.Instance.playerData.bagItemRedDic.Contains(listMyItemDatum._guid))
			{
				Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new[listMyItemDatum._guid] = true;
			}
		}
		foreach (MyEuipData item in Singleton<GDataManager>.Instance.playerData.GetAllMyEuip())
		{
			if (!Singleton<GDataManager>.Instance.playerData.bagItemRedDic.Contains(item.guid))
			{
				Singleton<GDataManager>.Instance.playerData.bagItemRedDic_new[item.guid] = true;
			}
		}
		Singleton<GDataManager>.Instance.playerData.bagItemRedDic.Clear();
	}

	public void Clear()
	{
	}

	public RedPointItem AddRedPoint(ERedPointID id, Transform target, ERedPointID parentId = ERedPointID.None, float xOffset = 0f, float yOffset = 0f, Func<ERedPointID, string, bool, bool> checkFunc = null, string param1 = "", bool param2 = false)
	{
		if (dicRedPoint == null)
		{
			return null;
		}
		RedPointItem redPointItem = target.GetComponentInChildren<RedPointItem>(includeInactive: true);
		if (redPointItem == null && prefab != null)
		{
			GameObject obj = UnityEngine.Object.Instantiate(prefab);
			obj.transform.SetParent(target);
			obj.transform.localPosition = new Vector3(xOffset, yOffset, 0f);
			obj.transform.localScale = Vector3.one;
			obj.name = "rp_" + id;
			redPointItem = obj.GetComponent<RedPointItem>();
		}
		else
		{
			redPointItem.transform.SetParent(target);
			redPointItem.transform.localPosition = new Vector3(xOffset, yOffset, 0f);
			redPointItem.transform.localScale = Vector3.one;
			redPointItem.gameObject.name = "rp_" + id;
		}
		dicRedPoint[id] = redPointItem;
		redPointItem.canRemove = false;
		redPointItem.RedPointId = id;
		redPointItem.checkFunc = checkFunc;
		redPointItem.param1 = param1;
		redPointItem.param2 = param2;
		redPointItem.currentShow = false;
		redPointItem.ParentId = ERedPointID.None;
		if (parentId != ERedPointID.None && dicRedPoint.ContainsKey(parentId))
		{
			redPointItem.ParentId = parentId;
			dicRedPoint[parentId].AddChildItem(redPointItem);
		}
		redPointItem.UpdateShowRed(childCall: false, parentCall: false, forceCheck: true);
		return redPointItem;
	}

	public RedPointItem GetRedPointItem(ERedPointID erpid)
	{
		if (dicRedPoint != null && dicRedPoint.ContainsKey(erpid))
		{
			return dicRedPoint[erpid];
		}
		return null;
	}

	public void RemoveRedPoint(Transform trans)
	{
		RedPointItem componentInChildren = trans.GetComponentInChildren<RedPointItem>();
		if (componentInChildren != null)
		{
			componentInChildren.RemoveFromParent();
		}
	}

	public void RemoveAllChild(ERedPointID rpId)
	{
		if (dicRedPoint != null && dicRedPoint.ContainsKey(rpId))
		{
			dicRedPoint[rpId].RemoveAllChild();
		}
	}

	public void UpdateShowRed(ERedPointID rpId, bool childcall = false)
	{
		if (rpId != ERedPointID.None && dicRedPoint != null && dicRedPoint.ContainsKey(rpId) && dicRedPoint[rpId] != null)
		{
			dicRedPoint[rpId].UpdateShowRed(childcall);
		}
	}

	public bool CheckShowRed(ERedPointID rpId)
	{
		if (rpId == ERedPointID.None)
		{
			return false;
		}
		_ = Singleton<GDataManager>.Instance.playerData;
		if (rpId == ERedPointID.MainTopRight)
		{
			if (CheckShowXLMain(ERedPointID.MainXingLiang) || CheckShowWuxueMain(ERedPointID.MainWuxue))
			{
				return true;
			}
			return false;
		}
		if (rpId == ERedPointID.MainXingLiang)
		{
			if (CheckShowXLEquip() || CheckShowXLOther(ERedPointID.XL_Book) || CheckShowXLOther(ERedPointID.XL_Food) || CheckShowXLOther(ERedPointID.XL_Skill) || CheckShowXLOther(ERedPointID.XL_Material) || CheckShowXLOther(ERedPointID.XL_Task) || CheckShowXLOther(ERedPointID.XL_Other) || CheckShowXLOther(ERedPointID.XL_Medicine))
			{
				return true;
			}
			return false;
		}
		if (rpId == ERedPointID.XL_Equip)
		{
			return CheckShowXLEquip();
		}
		if (rpId == ERedPointID.XL_Book || rpId == ERedPointID.XL_Food || rpId == ERedPointID.XL_Skill || rpId == ERedPointID.XL_Medicine || rpId == ERedPointID.XL_Task || rpId == ERedPointID.XL_Other || rpId == ERedPointID.XL_Material)
		{
			return CheckShowXLOther(rpId);
		}
		if (rpId == ERedPointID.MainWuxue)
		{
			return CheckShowWuxueMain(ERedPointID.MainWuxue);
		}
		if (rpId == ERedPointID.WX_SX_Gedang)
		{
			return CheckShowSanxue("格挡");
		}
		if (rpId == ERedPointID.WX_SX_Shanduo)
		{
			return CheckShowSanxue("闪躲");
		}
		if (rpId == ERedPointID.WX_SX_Zongyue)
		{
			return CheckShowSanxue("纵跃");
		}
		if (rpId == ERedPointID.WX_SX_Qingji)
		{
			return CheckShowQingji();
		}
		if (rpId == ERedPointID.WX_SX_Zhongji)
		{
			return CheckShowZhongji();
		}
		if (rpId > ERedPointID.WX_SX_Qingji && rpId < ERedPointID.WX_SX_Zhongji)
		{
			int num = (int)(rpId - 103000);
			num /= 10;
			num++;
			if (num > 6)
			{
				num += 2;
			}
			return CheckShowQingjiByWeapon(num);
		}
		if (rpId > ERedPointID.WX_SX_Zhongji && rpId < ERedPointID.WX_TS_QuanZhang)
		{
			int num2 = (int)(rpId - 104000);
			num2 /= 10;
			num2++;
			if (num2 > 6)
			{
				num2 += 2;
			}
			return CheckShowZhongjiByWeapon(num2);
		}
		if (rpId == ERedPointID.WX_TS_QuanZhang)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.拳掌);
		}
		if (rpId == ERedPointID.WX_TS_Danshouqingren)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.单手轻刃);
		}
		if (rpId == ERedPointID.WX_TS_Zhongren)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.重刃);
		}
		if (rpId == ERedPointID.WX_TS_Changbing)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.长兵);
		}
		if (rpId == ERedPointID.WX_TS_Shanfa)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.扇法);
		}
		if (rpId == ERedPointID.WX_TS_Anqi)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.暗器);
		}
		if (rpId == ERedPointID.WX_TS_Tuijiao)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.腿脚);
		}
		if (rpId == ERedPointID.WX_TS_Shuangshouqingren)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.双手轻刃);
		}
		if (rpId == ERedPointID.WX_TS_Shengbiao)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.绳镖);
		}
		if (rpId == ERedPointID.WX_TS_GongJian)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.弓箭);
		}
		if (rpId == ERedPointID.WX_TS_RuanBian)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.软鞭);
		}
		if (rpId == ERedPointID.WX_TS_HuoQi)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.火器);
		}
		if (rpId == ERedPointID.WX_TS_DuanBin)
		{
			return CheckTongshiByWeapon(WeaponTypeSmall.短兵);
		}
		if (rpId == ERedPointID.WX_YB_QuanZhang)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.拳掌);
		}
		if (rpId == ERedPointID.WX_YB_Danshouqingren)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.单手轻刃);
		}
		if (rpId == ERedPointID.WX_YB_Zhongren)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.重刃);
		}
		if (rpId == ERedPointID.WX_YB_Changbing)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.长兵);
		}
		if (rpId == ERedPointID.WX_YB_Shanfa)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.扇法);
		}
		if (rpId == ERedPointID.WX_YB_Anqi)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.暗器);
		}
		if (rpId == ERedPointID.WX_YB_NeiGong)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.内功);
		}
		if (rpId == ERedPointID.WX_YB_Qinggong)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.轻功);
		}
		if (rpId == ERedPointID.WX_YB_Tuijiao)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.腿脚);
		}
		if (rpId == ERedPointID.WX_YB_Shuangshouqingren)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.双手轻刃);
		}
		if (rpId == ERedPointID.WX_YB_Shengbiao)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.绳镖);
		}
		if (rpId == ERedPointID.WX_YB_GongJian)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.弓箭);
		}
		if (rpId == ERedPointID.WX_YB_RuanBian)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.软鞭);
		}
		if (rpId == ERedPointID.WX_YB_HuoQi)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.火器);
		}
		if (rpId == ERedPointID.WX_YB_DuanBin)
		{
			return CheckYanbenByWeapon(WeaponTypeSmall.短兵);
		}
		if (rpId == ERedPointID.PigeonMsg)
		{
			return CheckShowPigeonMsg();
		}
		if (rpId > ERedPointID.PigeonMsg && rpId <= ERedPointID.PigeonMsgEnd)
		{
			int id = (int)(rpId - 580000);
			return CheckShowPigeonMsgItem(id);
		}
		return false;
	}

	public bool UpdateWuxueRedPoint(ERedPointID rpid, string zsId, bool markRead = true)
	{
		if (dicRedPoint == null)
		{
			return false;
		}
		if (!dicRedPoint.ContainsKey(rpid))
		{
			return false;
		}
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Contains(zsId))
		{
			if (markRead)
			{
				Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Remove(zsId);
				if (dicRedPoint[rpid] != null && dicRedPoint[rpid].gameObject != null)
				{
					dicRedPoint[rpid].UpdateShowRed();
				}
			}
			UpdateShowRed(ERedPointID.MainWuxue);
			return true;
		}
		return false;
	}

	private bool CheckShowWuxueMain(ERedPointID rpId)
	{
		if (CheckZhaoshiDic(ignoreXinJue: true))
		{
			return true;
		}
		return false;
	}

	private bool CheckYanbenByWeapon(WeaponTypeSmall weaponType)
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		List<string> listZhaoshiNew = Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew;
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		Dictionary<int, List<string>> allSkillList = Singleton<GDataManager>.Instance.playerData.m_allSkillList;
		if (allSkillList == null)
		{
			return false;
		}
		List<string> list = new List<string>();
		foreach (string item in listZhaoshiNew)
		{
			foreach (BattleWuxueToSkillData value in dicBattleWuxueToSkillData.Values)
			{
				List<string> listSkill = value.GetListSkill();
				if (listSkill == null || listSkill.Count <= 3 || value.weapon.ToInt() != (int)weaponType)
				{
					continue;
				}
				foreach (string item2 in listSkill)
				{
					if (item2 == item)
					{
						return true;
					}
				}
				if (allSkillList.ContainsKey(value.Id))
				{
					list.AddRange(value.GetListSkill());
				}
			}
		}
		List<int> allXinJue = Singleton<GDataManager>.Instance.playerData.m_allXinJue;
		Dictionary<int, BattleXinJueData> dicBattleXinJueData = Singleton<GDataManager>.Instance.dicBattleXinJueData;
		if (allXinJue != null)
		{
			foreach (int item3 in allXinJue)
			{
				BattleXinJueData battleXinJueData = dicBattleXinJueData[item3];
				if (!listZhaoshiNew.Contains(battleXinJueData.ID.ToString()))
				{
					continue;
				}
				List<string> list2 = battleXinJueData.skill.ToStringList();
				if (list2 == null)
				{
					continue;
				}
				foreach (string item4 in list2)
				{
					if (list.Contains(item4))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckTongshiByWeapon(WeaponTypeSmall weaponType)
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		if (!CheckTongyongDic())
		{
			return false;
		}
		Dictionary<int, BattleWuxueToSkillData> dicBattleWuxueToSkillData = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		List<string> tongYongZhaoShi = Singleton<GDataManager>.Instance.playerData.m_tongYongZhaoShi;
		List<string> listZhaoshiNew = Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew;
		foreach (string item in tongYongZhaoShi)
		{
			foreach (string item2 in listZhaoshiNew)
			{
				if (!(item == item2))
				{
					continue;
				}
				foreach (BattleWuxueToSkillData value in dicBattleWuxueToSkillData.Values)
				{
					if (value.GetWeaponId() == (int)weaponType && value.GetListSkill().Contains(item))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckTongyongDic()
	{
		if (Singleton<GDataManager>.Instance.playerData.m_tongYongZhaoShi == null || Singleton<GDataManager>.Instance.playerData.m_tongYongZhaoShi.Count == 0)
		{
			return false;
		}
		return true;
	}

	private bool CheckShowZhongjiByWeapon(int weaponIdx)
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		foreach (BattleZhongjiSkillData value in Singleton<GDataManager>.Instance.dicBattleZhongjiData.Values)
		{
			if (weaponIdx != value.type)
			{
				continue;
			}
			string[] allZhaoshi = value.GetAllZhaoshi();
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				foreach (string item in Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew)
				{
					if (item == allZhaoshi[i])
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckShowQingjiByWeapon(int weaponIdx)
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		foreach (BattleQingjiSkillData value in Singleton<GDataManager>.Instance.dicBattleQingjiData.Values)
		{
			if (weaponIdx != value.type)
			{
				continue;
			}
			string[] allZhaoshi = value.GetAllZhaoshi();
			for (int i = 0; i < allZhaoshi.Length; i++)
			{
				foreach (string item in Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew)
				{
					if (item == allZhaoshi[i])
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckShowZhongji()
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		Dictionary<int, BattleZhongjiSkillData> dicBattleZhongjiData = Singleton<GDataManager>.Instance.dicBattleZhongjiData;
		foreach (string item in Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew)
		{
			foreach (BattleZhongjiSkillData value in dicBattleZhongjiData.Values)
			{
				string[] allZhaoshi = value.GetAllZhaoshi();
				foreach (string text in allZhaoshi)
				{
					if (item == text)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckShowQingji()
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		Dictionary<int, BattleQingjiSkillData> dicBattleQingjiData = Singleton<GDataManager>.Instance.dicBattleQingjiData;
		foreach (string item in Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew)
		{
			foreach (BattleQingjiSkillData value in dicBattleQingjiData.Values)
			{
				string[] allZhaoshi = value.GetAllZhaoshi();
				if (allZhaoshi == null || allZhaoshi.Length == 0)
				{
					continue;
				}
				string[] allZhaoshi2 = value.GetAllZhaoshi();
				foreach (string text in allZhaoshi2)
				{
					if (item == text)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckShowSanxue(string sanxueName)
	{
		if (!CheckZhaoshiDic())
		{
			return false;
		}
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		foreach (string item in Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew)
		{
			if (dicBattleSkillData.ContainsKey(item) && dicBattleSkillData[item].SanxueName == sanxueName)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckZhaoshiDic(bool ignoreXinJue = false)
	{
		List<string> list = Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew;
		if (list == null)
		{
			list = new List<string>();
			return false;
		}
		if (ignoreXinJue)
		{
			Dictionary<int, BattleXinJueData> dic = Singleton<GDataManager>.Instance.dicBattleXinJueData;
			BattleXinJueData data;
			list = list.Where(delegate(string d)
			{
				if (!int.TryParse(d, out var result))
				{
					return true;
				}
				if (!dic.TryGetValue(result, out data))
				{
					return true;
				}
				return !string.IsNullOrEmpty(data.skill) && data.skill != "0";
			}).ToList();
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		return true;
	}

	private bool CheckShowXLMain(ERedPointID rpId)
	{
		switch (rpId)
		{
		case ERedPointID.MainXingLiang:
			if (CheckShowXLEquip() || CheckShowXLOther(ERedPointID.XL_Book) || CheckShowXLOther(ERedPointID.XL_Food) || CheckShowXLOther(ERedPointID.XL_Skill) || CheckShowXLOther(ERedPointID.XL_Material) || CheckShowXLOther(ERedPointID.XL_Task) || CheckShowXLOther(ERedPointID.XL_Other) || CheckShowXLOther(ERedPointID.XL_Medicine))
			{
				return true;
			}
			return false;
		case ERedPointID.XL_Equip:
			return CheckShowXLEquip();
		case ERedPointID.XL_Medicine:
		case ERedPointID.XL_Food:
		case ERedPointID.XL_Skill:
		case ERedPointID.XL_Book:
		case ERedPointID.XL_Material:
		case ERedPointID.XL_Task:
		case ERedPointID.XL_Other:
			return CheckShowXLOther(rpId);
		default:
			return false;
		}
	}

	private bool CheckShowXLEquip()
	{
		List<MyEuipData> allMyEuip = Singleton<GDataManager>.Instance.playerData.GetAllMyEuip();
		bool result = false;
		foreach (MyEuipData item in allMyEuip)
		{
			if (Singleton<PlayerDataManager>.Instance.CheckItemRedTip(item.guid))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool CheckShowXLOther(ERedPointID rpId)
	{
		bool result = false;
		switch (rpId)
		{
		case ERedPointID.XL_Food:
			result = CheckShowXLByType(GProject.ItemType.食物);
			break;
		case ERedPointID.XL_Medicine:
			result = CheckShowXLByType(GProject.ItemType.药品);
			break;
		case ERedPointID.XL_Book:
			result = CheckShowXLByType(GProject.ItemType.秘籍);
			break;
		case ERedPointID.XL_Material:
			result = CheckShowXLByType(GProject.ItemType.材料);
			break;
		case ERedPointID.XL_Task:
			result = CheckShowXLByType(GProject.ItemType.任务);
			break;
		case ERedPointID.XL_Other:
			result = CheckShowXLByType(GProject.ItemType.其他);
			break;
		case ERedPointID.XL_Skill:
			result = CheckShowXLByType(GProject.ItemType.艺能);
			break;
		}
		return result;
	}

	private bool CheckShowXLByType(GProject.ItemType iType)
	{
		List<MyItemData> listMyItemDataByType = Singleton<GDataManager>.Instance.playerData.GetListMyItemDataByType(iType);
		bool result = false;
		foreach (MyItemData item in listMyItemDataByType)
		{
			if (Singleton<PlayerDataManager>.Instance.CheckItemRedTip(item._guid))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private bool CheckShowPigeonMsg()
	{
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, PigeonMsg> item in Singleton<GDataManager>.Instance.playerData.pigeonMsgDict)
		{
			if (!item.Value.isAlreadyRead)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckShowPigeonMsgItem(int id)
	{
		if (!Singleton<GDataManager>.Instance.playerData.pigeonMsgDict.TryGetValue(id, out var value))
		{
			return false;
		}
		return !value.isAlreadyRead;
	}

	public void ClearRedNew(Transform target)
	{
		RedPointItem[] componentsInChildren = target.GetComponentsInChildren<RedPointItem>();
		if (componentsInChildren != null)
		{
			RedPointItem[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RemoveRed();
			}
		}
	}

	public bool AddRedPointNew(RedData data)
	{
		if (data == null || data.target == null)
		{
			return false;
		}
		RedPointItem[] componentsInChildren = data.target.GetComponentsInChildren<RedPointItem>();
		if (componentsInChildren != null)
		{
			RedPointItem[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RemoveRed();
			}
		}
		if (prefab != null)
		{
			GameObject obj = UnityEngine.Object.Instantiate(prefab);
			obj.transform.SetParent(data.target);
			obj.transform.localPosition = new Vector3(data.xOffset, data.yOffset, 0f);
			obj.transform.localScale = Vector3.one;
			obj.name = "rp_" + data.myId;
			RedPointItem component = obj.GetComponent<RedPointItem>();
			component.SetUIData(data);
			dicRedPointNew[data.myId] = component;
			return true;
		}
		return false;
	}

	public bool CheckRedStatetWuXue(string zsId)
	{
		if (Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew != null)
		{
			return Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Contains(zsId);
		}
		return false;
	}

	public bool CheckRedStatetWuXue(List<string> zsIdList)
	{
		foreach (string zsId in zsIdList)
		{
			if (Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew != null && Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Contains(zsId))
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveRedPointWuXue(ERedPointID rpid, string zsId = "0")
	{
		if (rpid == ERedPointID.MainWuxue)
		{
			UpdateShowRed(ERedPointID.MainWuxue);
			return;
		}
		if (Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew != null && Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Contains(zsId))
		{
			Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Remove(zsId);
			if (rpid > ERedPointID.WX_SX_Zhongji && rpid < ERedPointID.WX_TS_QuanZhang)
			{
				Singleton<GDataManager>.Instance.playerData.m_listZhaoshiNew.Remove((int.Parse(zsId) + 1).ToString());
			}
		}
		RemoveRed(rpid, ERedStyle.RedStyle_WuXue);
	}

	public void RemoveRed(ERedPointID rpid, ERedStyle style)
	{
		if (dicRedPointNew.ContainsKey(rpid) && dicRedPointNew[rpid] != null)
		{
			ERedPointID parentId = dicRedPointNew[rpid].GetMyData().parentId;
			dicRedPointNew[rpid].RemoveRed();
			dicRedPointNew.Remove(rpid);
			if (parentId != ERedPointID.None)
			{
				UpdataAllRed(parentId, style);
			}
		}
	}

	public void UpdataAllRed(ERedPointID rpid, ERedStyle style)
	{
		if (rpid == ERedPointID.MainWuxue)
		{
			UpdateShowRed(ERedPointID.MainWuxue);
		}
		else
		{
			if (!dicRedPointNew.ContainsKey(rpid) || dicRedPointNew[rpid] == null)
			{
				return;
			}
			nowRedPointItemList.Clear();
			foreach (KeyValuePair<ERedPointID, RedPointItem> item in dicRedPointNew)
			{
				if (item.Value.GetMyData().parentId == rpid)
				{
					nowRedPointItemList.Add(item.Value);
				}
			}
			if (nowRedPointItemList.Count == 0 && style == ERedStyle.RedStyle_WuXue)
			{
				RemoveRedPointWuXue(rpid, dicRedPointNew[rpid].GetMyData().strId);
			}
		}
	}

	public void UpDataXingLiangRedData(string itemGuid)
	{
		Singleton<PlayerDataManager>.Instance.RemoveItemRed(itemGuid);
		UpdateShowRed(ERedPointID.MainTopRight);
	}
}

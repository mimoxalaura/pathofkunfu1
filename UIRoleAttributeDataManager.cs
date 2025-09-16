using System.Collections.Generic;
using System.Linq;
using ActionFrame.Runtime;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;

public class UIRoleAttributeDataManager : Singleton<UIRoleAttributeDataManager>
{
	private string[] m_attributeTipName = new string[28]
	{
		"武力", "筋骨", "身法", "内息", "悟性", "攻击", "气血恢复", "防御", "命中", "闪避",
		"速度", "气血", "内劲增长", "暴击伤害", "暴防", "暴击", "暴伤减免", "真气上限", "战斗初始真气", "体力上限",
		"吸血", "反伤", "免伤", "破防", "外功攻击", "内功攻击", "外功防御", "内功防御"
	};

	private BattleData battleData;

	public string GetRoleAttributeName(RoleAttributeType attr)
	{
		return m_attributeTipName[(int)attr];
	}

	public AttributeData GetJingjieData(int id)
	{
		Dictionary<int, AttributeData> attributeDataDic = Singleton<GDataManager>.Instance.m_attributeDataDic;
		if (attributeDataDic.ContainsKey(id + 1))
		{
			return attributeDataDic[id + 1];
		}
		return null;
	}

	public LichangData GetLichangData(int id)
	{
		Dictionary<int, LichangData> lichangDataDic = Singleton<GDataManager>.Instance.m_lichangDataDic;
		if (lichangDataDic.ContainsKey(id))
		{
			return lichangDataDic[id];
		}
		return null;
	}

	public LichangData GetLichangDataByNum(int num)
	{
		Dictionary<int, LichangData> lichangDataDic = Singleton<GDataManager>.Instance.m_lichangDataDic;
		if (lichangDataDic.Values.Count == 0)
		{
			Debug.LogError("立场配置异常");
			return null;
		}
		LichangData lichangData = lichangDataDic.Values.First();
		LichangData lichangData2 = lichangData;
		foreach (LichangData value in lichangDataDic.Values)
		{
			lichangData = ((lichangData.min > value.min) ? value : lichangData);
			lichangData2 = ((lichangData2.max < value.max) ? value : lichangData2);
			if (num >= value.min && num <= value.max)
			{
				return value;
			}
		}
		if (num <= lichangData.max)
		{
			return lichangData;
		}
		if (num >= lichangData2.min)
		{
			return lichangData2;
		}
		return null;
	}

	public InbornData GetInbornDataData(int id)
	{
		Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
		if (inbornDataDic.ContainsKey(id))
		{
			return inbornDataDic[id];
		}
		return null;
	}

	public FriendsData GetFriendsDataData(int id)
	{
		Dictionary<int, FriendsData> friendsDataDic = Singleton<GDataManager>.Instance.m_friendsDataDic;
		if (friendsDataDic.ContainsKey(id))
		{
			return friendsDataDic[id];
		}
		return null;
	}

	public string GetSectLvName(int style, int lv)
	{
		Dictionary<int, SectData> sectDataDic = Singleton<GDataManager>.Instance.m_sectDataDic;
		foreach (int key in sectDataDic.Keys)
		{
			if (sectDataDic[key].style == style && sectDataDic[key].lv == lv)
			{
				return sectDataDic[key].lvName;
			}
		}
		return "";
	}

	public void SetFrameCacheRoleAttributeData()
	{
		battleData = SetRoleAttributeData(Singleton<GDataManager>.Instance.playerData);
	}

	public BattleData GetFrameCacheRoleAttributeData()
	{
		if (SandBoxManager.isSandBoxMode || battleData == null)
		{
			SetFrameCacheRoleAttributeData();
		}
		return battleData;
	}

	public BattleData SetRoleAttributeData(PlayerData playerData, bool isZhanDou = false)
	{
		AttributeBaseData xwData = GetXwData(playerData);
		ResterAllEquip();
		SkillAttributeBaseData equipAllSx = GetEquipAllSx(playerData.myEuipList);
		AttributeBaseData npcTfData = GetNpcTfData(playerData);
		if (battleData == null)
		{
			battleData = new BattleData();
		}
		RoleAttributeData roleAttributeData = new RoleAttributeData();
		roleAttributeData.attributeWl = playerData.roleAttribute.attributeWl;
		roleAttributeData.attributeSf = playerData.roleAttribute.attributeSf;
		roleAttributeData.attributeJg = playerData.roleAttribute.attributeJg;
		roleAttributeData.attributeNx = playerData.roleAttribute.attributeNx;
		roleAttributeData.attributeWx = playerData.roleAttribute.attributeWx;
		playerData.roleAttribute = new RoleAttributeData();
		playerData.roleAttribute.attributeWl = roleAttributeData.attributeWl;
		playerData.roleAttribute.attributeSf = roleAttributeData.attributeSf;
		playerData.roleAttribute.attributeJg = roleAttributeData.attributeJg;
		playerData.roleAttribute.attributeNx = roleAttributeData.attributeNx;
		playerData.roleAttribute.attributeWx = roleAttributeData.attributeWx;
		playerData.attributeWl_Other = xwData.attributeWl + equipAllSx.武力 + playerData.attributeWl_AllTime + npcTfData.attributeWl;
		playerData.attributeSf_Other = xwData.attributeSf + equipAllSx.身法 + playerData.attributeSf_AllTime + npcTfData.attributeSf;
		playerData.attributeJg_Other = xwData.attributeJg + equipAllSx.筋骨 + playerData.attributeJg_AllTime + npcTfData.attributeJg;
		playerData.attributeNx_Other = xwData.attributeNx + equipAllSx.内息 + playerData.attributeNx_AllTime + npcTfData.attributeNx;
		playerData.attributeWx_Other = xwData.attributeWx + equipAllSx.悟性 + playerData.attributeWx_AllTime + npcTfData.attributeWx;
		if (playerData.roleAttribute.attributeWl + playerData.attributeWl_Other < 0)
		{
			playerData.attributeWl_Other = 0;
		}
		if (playerData.roleAttribute.attributeSf + playerData.attributeSf_Other < 0)
		{
			playerData.attributeSf_Other = 0;
		}
		if (playerData.roleAttribute.attributeJg + playerData.attributeJg_Other < 0)
		{
			playerData.attributeJg_Other = 0;
		}
		if (playerData.roleAttribute.attributeNx + playerData.attributeNx_Other < 0)
		{
			playerData.attributeNx_Other = 0;
		}
		if (playerData.roleAttribute.attributeWx + playerData.attributeWx_Other < 0)
		{
			playerData.attributeWx_Other = 0;
		}
		int 武力 = playerData.roleAttribute.attributeWl + playerData.attributeWl_Other;
		int 身法 = playerData.roleAttribute.attributeSf + playerData.attributeSf_Other;
		int 筋骨 = playerData.roleAttribute.attributeJg + playerData.attributeJg_Other;
		int 内息 = playerData.roleAttribute.attributeNx + playerData.attributeNx_Other;
		int 悟性 = playerData.roleAttribute.attributeWx + playerData.attributeWx_Other;
		battleData.SetValue(武力, 身法, 筋骨, 内息, 悟性, 0, 0, 0, 0, playerData.attribute);
		AttributeData jingjieData = GetJingjieData(playerData.attribute);
		playerData.roleAttribute.attack = battleData.外功攻击 + (int)((float)playerData.startRoleAttribute.attack * 0.5f) + (int)((float)jingjieData.gj * 0.5f) + xwData.gj;
		playerData.roleAttribute.attackNei = battleData.内功攻击 + (int)((float)playerData.startRoleAttribute.attack * 0.5f) + (int)((float)jingjieData.gj * 0.5f) + xwData.gjNei;
		playerData.roleAttribute.defensive = battleData.外功防御 + (int)((float)playerData.startRoleAttribute.defensive * 0.5f) + (int)((float)jingjieData.fy * 0.5f) + xwData.fy;
		playerData.roleAttribute.defensiveNei = battleData.内功防御 + (int)((float)playerData.startRoleAttribute.defensive * 0.5f) + (int)((float)jingjieData.fy * 0.5f) + xwData.fyNei;
		playerData.roleAttribute.blood = battleData.hp + playerData.startRoleAttribute.blood + jingjieData.qx + xwData.qx;
		playerData.roleAttribute.move = battleData.移动速度 + Singleton<PlayerDataManager>.Instance.GetWeaponTypeSpeed() + jingjieData.yd + xwData.move;
		playerData.roleAttribute.njgrowth = battleData.内劲增长 + playerData.startRoleAttribute.njgrowth + xwData.njgrowth;
		playerData.roleAttribute.strengthRecovery = battleData.体力恢复 + playerData.startRoleAttribute.strengthRecovery + xwData.strengthRecovery;
		playerData.roleAttribute.bloodRecovery = battleData.气血恢复 + playerData.startRoleAttribute.bloodRecovery + xwData.bloodRecovery;
		playerData.roleAttribute.strength = playerData.startRoleAttribute.strength + battleData.体力上限 + xwData.strength;
		playerData.roleAttribute.zhenQ = playerData.startRoleAttribute.zhenQ + battleData.真气 + xwData.zhenQ;
		playerData.roleAttribute.hit = playerData.startRoleAttribute.hit + jingjieData.mz + xwData.mz + battleData.命中;
		playerData.roleAttribute.dodge = playerData.startRoleAttribute.dodge + jingjieData.sb + xwData.sb + battleData.闪避;
		playerData.roleAttribute.baoJ += xwData.bj;
		playerData.roleAttribute.mBaoJ += xwData.mb;
		playerData.roleAttribute.baoJWai += (float)battleData.暴击 * 0.001f;
		playerData.roleAttribute.mBaoJWai += (float)battleData.免暴 * 0.001f;
		playerData.roleAttribute.mBaoShang = battleData.暴击伤害 * 0.001f + Singleton<GDataManager>.Instance.m_worldParameterDataDic[45].c1 + xwData.mBaoShang;
		playerData.roleAttribute.mJianBao = battleData.暴击减免 * 0.001f + Singleton<GDataManager>.Instance.m_worldParameterDataDic[46].c1 + xwData.mJianBao;
		playerData.roleAttribute.zhenQSx = playerData.startRoleAttribute.zhenQSx + battleData.真气上限 + xwData.zhenQSx;
		playerData.roleAttribute.xiXue += xwData.xiXue;
		playerData.roleAttribute.fanShang += xwData.fanShang;
		playerData.WxNum = battleData.悟性值 + (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[35].c1;
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		_ = Singleton<GDataManager>.Instance.dicSkillGrowData;
		foreach (int key in playerData.m_allSkillList.Keys)
		{
			if (playerData.m_myWxSkillList != null)
			{
				foreach (int key2 in playerData.m_myWxSkillList.Keys)
				{
					if (key != key2)
					{
						continue;
					}
					List<string> list = new List<string>();
					if (playerData.m_allOnSkillList != null)
					{
						for (int i = 0; i < playerData.m_allSkillList[key].Count; i++)
						{
							if (playerData.m_allOnSkillList.Contains(playerData.m_allSkillList[key][i]))
							{
								list.Add(playerData.m_allSkillList[key][i]);
							}
						}
					}
					if (!isZhanDou)
					{
						SkillAttributeBaseData skillAttributeBaseData2 = SetSkillAllSx(list, playerData.roleAttribute, playerData.attribute);
						skillAttributeBaseData.外功攻击 += skillAttributeBaseData2.外功攻击;
						skillAttributeBaseData.外功防御 += skillAttributeBaseData2.外功防御;
						skillAttributeBaseData.内功攻击 += skillAttributeBaseData2.内功攻击;
						skillAttributeBaseData.内功防御 += skillAttributeBaseData2.内功防御;
						skillAttributeBaseData.气血 += skillAttributeBaseData2.气血;
						skillAttributeBaseData.移动 += skillAttributeBaseData2.移动;
						skillAttributeBaseData.内劲增长 += skillAttributeBaseData2.内劲增长;
						skillAttributeBaseData.体力恢复 += skillAttributeBaseData2.体力恢复;
						skillAttributeBaseData.气血恢复 += skillAttributeBaseData2.气血恢复;
						skillAttributeBaseData.命中 += skillAttributeBaseData2.命中;
						skillAttributeBaseData.闪避 += skillAttributeBaseData2.闪避;
						skillAttributeBaseData.暴击 += skillAttributeBaseData2.暴击;
						skillAttributeBaseData.免暴 += skillAttributeBaseData2.免暴;
					}
					SkillAttributeBaseData skillAttributeBaseData3 = SetSkillAllSxChengZhang(list);
					skillAttributeBaseData.外功攻击 += skillAttributeBaseData3.外功攻击;
					skillAttributeBaseData.外功防御 += skillAttributeBaseData3.外功防御;
					skillAttributeBaseData.内功攻击 += skillAttributeBaseData3.内功攻击;
					skillAttributeBaseData.内功防御 += skillAttributeBaseData3.内功防御;
					skillAttributeBaseData.气血 += skillAttributeBaseData3.气血;
					skillAttributeBaseData.移动 += skillAttributeBaseData3.移动;
					skillAttributeBaseData.内劲增长 += skillAttributeBaseData3.内劲增长;
					skillAttributeBaseData.体力恢复 += skillAttributeBaseData3.体力恢复;
					skillAttributeBaseData.气血恢复 += skillAttributeBaseData3.气血恢复;
					skillAttributeBaseData.命中 += skillAttributeBaseData3.命中;
					skillAttributeBaseData.闪避 += skillAttributeBaseData3.闪避;
					skillAttributeBaseData.暴击 += skillAttributeBaseData3.暴击;
					skillAttributeBaseData.免暴 += skillAttributeBaseData3.免暴;
					break;
				}
			}
			if (playerData.m_myNxSkillList != null)
			{
				foreach (int key3 in playerData.m_myNxSkillList.Keys)
				{
					if (key != key3)
					{
						continue;
					}
					List<string> list2 = new List<string>();
					if (playerData.m_allOnSkillList != null)
					{
						for (int j = 0; j < playerData.m_allSkillList[key].Count; j++)
						{
							if (playerData.m_allOnSkillList.Contains(playerData.m_allSkillList[key][j]))
							{
								list2.Add(playerData.m_allSkillList[key][j]);
							}
						}
					}
					if (!isZhanDou)
					{
						SkillAttributeBaseData skillAttributeBaseData4 = SetSkillAllSx(list2, playerData.roleAttribute, playerData.attribute);
						skillAttributeBaseData.外功攻击 += skillAttributeBaseData4.外功攻击;
						skillAttributeBaseData.外功防御 += skillAttributeBaseData4.外功防御;
						skillAttributeBaseData.内功攻击 += skillAttributeBaseData4.内功攻击;
						skillAttributeBaseData.内功防御 += skillAttributeBaseData4.内功防御;
						skillAttributeBaseData.气血 += skillAttributeBaseData4.气血;
						skillAttributeBaseData.移动 += skillAttributeBaseData4.移动;
						skillAttributeBaseData.内劲增长 += skillAttributeBaseData4.内劲增长;
						skillAttributeBaseData.体力恢复 += skillAttributeBaseData4.体力恢复;
						skillAttributeBaseData.气血恢复 += skillAttributeBaseData4.气血恢复;
						skillAttributeBaseData.命中 += skillAttributeBaseData4.命中;
						skillAttributeBaseData.闪避 += skillAttributeBaseData4.闪避;
						skillAttributeBaseData.暴击 += skillAttributeBaseData4.暴击;
						skillAttributeBaseData.免暴 += skillAttributeBaseData4.免暴;
					}
					SkillAttributeBaseData skillAttributeBaseData5 = SetSkillAllSxChengZhang(list2);
					skillAttributeBaseData.外功攻击 += skillAttributeBaseData5.外功攻击;
					skillAttributeBaseData.外功防御 += skillAttributeBaseData5.外功防御;
					skillAttributeBaseData.内功攻击 += skillAttributeBaseData5.内功攻击;
					skillAttributeBaseData.内功防御 += skillAttributeBaseData5.内功防御;
					skillAttributeBaseData.气血 += skillAttributeBaseData5.气血;
					skillAttributeBaseData.移动 += skillAttributeBaseData5.移动;
					skillAttributeBaseData.内劲增长 += skillAttributeBaseData5.内劲增长;
					skillAttributeBaseData.体力恢复 += skillAttributeBaseData5.体力恢复;
					skillAttributeBaseData.气血恢复 += skillAttributeBaseData5.气血恢复;
					skillAttributeBaseData.命中 += skillAttributeBaseData5.命中;
					skillAttributeBaseData.闪避 += skillAttributeBaseData5.闪避;
					skillAttributeBaseData.暴击 += skillAttributeBaseData5.暴击;
					skillAttributeBaseData.免暴 += skillAttributeBaseData5.免暴;
					break;
				}
			}
			if (playerData.m_myQgSkillList == null)
			{
				continue;
			}
			foreach (int key4 in playerData.m_myQgSkillList.Keys)
			{
				if (key != key4)
				{
					continue;
				}
				List<string> list3 = new List<string>();
				if (playerData.m_allOnSkillList != null)
				{
					for (int k = 0; k < playerData.m_allSkillList[key].Count; k++)
					{
						if (playerData.m_allOnSkillList.Contains(playerData.m_allSkillList[key][k]))
						{
							list3.Add(playerData.m_allSkillList[key][k]);
						}
					}
				}
				if (!isZhanDou)
				{
					SkillAttributeBaseData skillAttributeBaseData6 = SetSkillAllSx(list3, playerData.roleAttribute, playerData.attribute);
					skillAttributeBaseData.外功攻击 += skillAttributeBaseData6.外功攻击;
					skillAttributeBaseData.外功防御 += skillAttributeBaseData6.外功防御;
					skillAttributeBaseData.内功攻击 += skillAttributeBaseData6.内功攻击;
					skillAttributeBaseData.内功防御 += skillAttributeBaseData6.内功防御;
					skillAttributeBaseData.气血 += skillAttributeBaseData6.气血;
					skillAttributeBaseData.移动 += skillAttributeBaseData6.移动;
					skillAttributeBaseData.内劲增长 += skillAttributeBaseData6.内劲增长;
					skillAttributeBaseData.体力恢复 += skillAttributeBaseData6.体力恢复;
					skillAttributeBaseData.气血恢复 += skillAttributeBaseData6.气血恢复;
					skillAttributeBaseData.命中 += skillAttributeBaseData6.命中;
					skillAttributeBaseData.闪避 += skillAttributeBaseData6.闪避;
					skillAttributeBaseData.暴击 += skillAttributeBaseData6.暴击;
					skillAttributeBaseData.免暴 += skillAttributeBaseData6.免暴;
				}
				SkillAttributeBaseData skillAttributeBaseData7 = SetSkillAllSxChengZhang(list3);
				skillAttributeBaseData.外功攻击 += skillAttributeBaseData7.外功攻击;
				skillAttributeBaseData.外功防御 += skillAttributeBaseData7.外功防御;
				skillAttributeBaseData.内功攻击 += skillAttributeBaseData7.内功攻击;
				skillAttributeBaseData.内功防御 += skillAttributeBaseData7.内功防御;
				skillAttributeBaseData.气血 += skillAttributeBaseData7.气血;
				skillAttributeBaseData.移动 += skillAttributeBaseData7.移动;
				skillAttributeBaseData.内劲增长 += skillAttributeBaseData7.内劲增长;
				skillAttributeBaseData.体力恢复 += skillAttributeBaseData7.体力恢复;
				skillAttributeBaseData.气血恢复 += skillAttributeBaseData7.气血恢复;
				skillAttributeBaseData.命中 += skillAttributeBaseData7.命中;
				skillAttributeBaseData.闪避 += skillAttributeBaseData7.闪避;
				skillAttributeBaseData.暴击 += skillAttributeBaseData7.暴击;
				skillAttributeBaseData.免暴 += skillAttributeBaseData7.免暴;
				break;
			}
		}
		playerData.roleAttribute.attack += skillAttributeBaseData.外功攻击;
		playerData.roleAttribute.defensive += skillAttributeBaseData.外功防御;
		playerData.roleAttribute.attackNei += skillAttributeBaseData.内功攻击;
		playerData.roleAttribute.defensiveNei += skillAttributeBaseData.内功防御;
		playerData.roleAttribute.blood += skillAttributeBaseData.气血;
		playerData.roleAttribute.move += skillAttributeBaseData.移动;
		playerData.roleAttribute.njgrowth += skillAttributeBaseData.内劲增长;
		playerData.roleAttribute.strengthRecovery += skillAttributeBaseData.体力恢复;
		playerData.roleAttribute.bloodRecovery += skillAttributeBaseData.气血恢复;
		playerData.roleAttribute.hit += skillAttributeBaseData.命中;
		playerData.roleAttribute.dodge += skillAttributeBaseData.闪避;
		playerData.roleAttribute.baoJ += skillAttributeBaseData.暴击;
		playerData.roleAttribute.mBaoJ += skillAttributeBaseData.免暴;
		int ngId = 0;
		int qgId = 0;
		if (playerData.m_myWxSkillList != null)
		{
			foreach (int key5 in playerData.m_myWxSkillList.Keys)
			{
				_ = key5;
			}
		}
		if (playerData.m_myNxSkillList != null)
		{
			foreach (int key6 in playerData.m_myNxSkillList.Keys)
			{
				ngId = key6;
			}
		}
		if (playerData.m_myQgSkillList != null)
		{
			foreach (int key7 in playerData.m_myQgSkillList.Keys)
			{
				qgId = key7;
			}
		}
		SkillAttributeBaseData skillAttributeBaseData8 = null;
		if (playerData.wqzy != null)
		{
			skillAttributeBaseData8 = GetZaoySx(playerData.wqzy, playerData.GetWeaponId(), ngId, qgId);
			playerData.roleAttribute.attack += (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			playerData.roleAttribute.attackNei += (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			playerData.roleAttribute.defensive += (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			playerData.roleAttribute.defensiveNei += (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			playerData.roleAttribute.blood += skillAttributeBaseData8.气血;
			playerData.roleAttribute.move += skillAttributeBaseData8.移动;
			playerData.roleAttribute.njgrowth += skillAttributeBaseData8.内劲增长;
			playerData.roleAttribute.strengthRecovery += skillAttributeBaseData8.体力恢复;
			playerData.roleAttribute.bloodRecovery += skillAttributeBaseData8.气血恢复;
			playerData.roleAttribute.hit += skillAttributeBaseData8.命中;
			playerData.roleAttribute.dodge += skillAttributeBaseData8.闪避;
			playerData.roleAttribute.baoJ += skillAttributeBaseData8.暴击;
			playerData.roleAttribute.mBaoJ += skillAttributeBaseData8.免暴;
			playerData.roleAttribute.strength += skillAttributeBaseData8.体力上限;
		}
		playerData.roleAttribute.attack += equipAllSx.外功攻击;
		playerData.roleAttribute.defensive += equipAllSx.外功防御;
		playerData.roleAttribute.attackNei += equipAllSx.内功攻击;
		playerData.roleAttribute.defensiveNei += equipAllSx.内功防御;
		playerData.roleAttribute.blood += equipAllSx.气血;
		playerData.roleAttribute.move += equipAllSx.移动;
		playerData.roleAttribute.strengthRecovery += equipAllSx.体力恢复;
		playerData.roleAttribute.bloodRecovery += equipAllSx.气血恢复;
		playerData.roleAttribute.hit += equipAllSx.命中;
		playerData.roleAttribute.dodge += equipAllSx.闪避;
		playerData.roleAttribute.baoJWai += (float)equipAllSx.暴击 * 0.01f;
		playerData.roleAttribute.mBaoJWai += (float)equipAllSx.免暴 * 0.01f;
		playerData.roleAttribute.njgrowthWai += (float)equipAllSx.内劲增长 * 0.01f;
		playerData.roleAttribute.xiXueWai += (float)equipAllSx.吸血 * 0.01f;
		playerData.roleAttribute.fanShangWai += (float)equipAllSx.反伤 * 0.01f;
		AttributeBaseData npcMiJuanData = GetNpcMiJuanData(playerData.m_sanCaiBookData);
		playerData.roleAttribute.attack += npcMiJuanData.gj;
		playerData.roleAttribute.defensive += npcMiJuanData.fy;
		playerData.roleAttribute.blood += npcMiJuanData.qx;
		playerData.roleAttribute.move += npcMiJuanData.yd;
		playerData.roleAttribute.njgrowth += npcMiJuanData.njgrowth;
		playerData.roleAttribute.strengthRecovery += npcMiJuanData.strengthRecovery;
		playerData.roleAttribute.bloodRecovery += npcMiJuanData.bloodRecovery;
		playerData.roleAttribute.strength += npcMiJuanData.strength;
		playerData.roleAttribute.zhenQ += npcMiJuanData.zhenQ;
		playerData.roleAttribute.hit += npcMiJuanData.mz;
		playerData.roleAttribute.dodge += npcMiJuanData.sb;
		playerData.roleAttribute.baoJ += npcMiJuanData.bj;
		playerData.roleAttribute.zhenQSx += npcMiJuanData.zhenQSx;
		playerData.roleAttribute.mBaoShang += npcMiJuanData.mBaoShang;
		playerData.roleAttribute.mJianBao += npcMiJuanData.mJianBao;
		playerData.roleAttribute.mBaoJ += npcMiJuanData.mb;
		playerData.roleAttribute.xiXue += npcMiJuanData.xiXue;
		playerData.roleAttribute.fanShang += npcMiJuanData.fanShang;
		playerData.roleAttribute.MianShang += npcMiJuanData.MianShang;
		playerData.roleAttribute.PoJia += npcMiJuanData.PoJia;
		playerData.roleAttribute.attackNei += npcMiJuanData.gjNei;
		playerData.roleAttribute.defensiveNei += npcMiJuanData.fyNei;
		npcTfData = GetNpcTfData(playerData);
		playerData.roleAttribute.attack += npcTfData.gj;
		playerData.roleAttribute.defensive += npcTfData.fy;
		playerData.roleAttribute.attackNei += npcTfData.gjNei;
		playerData.roleAttribute.defensiveNei += npcTfData.fyNei;
		playerData.roleAttribute.blood += npcTfData.qx;
		playerData.roleAttribute.move += npcTfData.yd;
		playerData.roleAttribute.njgrowth += npcTfData.njgrowth;
		playerData.roleAttribute.strengthRecovery += npcTfData.strengthRecovery;
		playerData.roleAttribute.bloodRecovery += npcTfData.bloodRecovery;
		playerData.roleAttribute.strength += npcTfData.strength;
		playerData.roleAttribute.zhenQ += npcTfData.zhenQ;
		playerData.roleAttribute.hit += npcTfData.mz;
		playerData.roleAttribute.dodge += npcTfData.sb;
		playerData.roleAttribute.baoJ += npcTfData.bj;
		playerData.roleAttribute.zhenQSx += npcTfData.zhenQSx;
		playerData.roleAttribute.mBaoShang += npcTfData.mBaoShang;
		playerData.roleAttribute.mJianBao += npcTfData.mJianBao;
		playerData.roleAttribute.mBaoJ += npcTfData.mb;
		playerData.roleAttribute.xiXue += npcTfData.xiXue;
		playerData.roleAttribute.fanShang += npcTfData.fanShang;
		playerData.roleAttribute.MianShang += npcTfData.MianShang;
		playerData.roleAttribute.PoJia += npcTfData.PoJia;
		if (playerData.m_mqxhfList == null || playerData.m_gjOutNeiList == null || playerData.m_mqxhfList.Count < 10 || playerData.m_gjOutNeiList.Count < 10)
		{
			playerData.m_mqxhfList = new Dictionary<int, int>();
			playerData.m_zqsxfList = new Dictionary<int, int>();
			playerData.m_bjshfList = new Dictionary<int, int>();
			playerData.m_bjjmfList = new Dictionary<int, int>();
			playerData.m_xixuefList = new Dictionary<int, int>();
			playerData.m_fanshangfList = new Dictionary<int, int>();
			playerData.m_gjOutNeiList = new Dictionary<int, int>();
			playerData.m_fyOutNeiList = new Dictionary<int, int>();
			for (int l = 1; l < 14; l++)
			{
				playerData.m_mqxhfList[l] = 0;
				playerData.m_zqsxfList[l] = 0;
				playerData.m_bjshfList[l] = 0;
				playerData.m_bjjmfList[l] = 0;
				playerData.m_xixuefList[l] = 0;
				playerData.m_fanshangfList[l] = 0;
				playerData.m_gjOutNeiList[l] = 0;
				playerData.m_fyOutNeiList[l] = 0;
			}
		}
		playerData.m_sdList[10] = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSpeed();
		playerData.m_gjOutList[6] = equipAllSx.外功攻击;
		playerData.m_sdList[6] = equipAllSx.移动;
		playerData.m_qxsxList[6] = equipAllSx.气血;
		playerData.m_fyOutList[6] = equipAllSx.外功防御;
		playerData.m_mzList[6] = equipAllSx.命中;
		playerData.m_sbList[6] = equipAllSx.闪避;
		playerData.m_tizzList[6] = 0;
		playerData.m_tihfList[6] = equipAllSx.体力恢复;
		playerData.m_njzzList[6] = equipAllSx.内劲增长;
		playerData.m_cszqList[6] = 0;
		playerData.m_baojiList[6] = equipAllSx.暴击;
		playerData.m_mbaoList[6] = equipAllSx.免暴;
		playerData.m_mqxhfList[6] = equipAllSx.气血恢复;
		playerData.m_xixuefList[6] = equipAllSx.吸血;
		playerData.m_fanshangfList[6] = equipAllSx.反伤;
		playerData.m_gjOutNeiList[6] = equipAllSx.内功攻击;
		playerData.m_fyOutNeiList[6] = equipAllSx.内功防御;
		playerData.m_gjOutList[8] = npcMiJuanData.gj;
		playerData.m_sdList[8] = npcMiJuanData.yd;
		playerData.m_qxsxList[8] = npcMiJuanData.qx;
		playerData.m_fyOutList[8] = npcMiJuanData.fy;
		playerData.m_mzList[8] = npcMiJuanData.mz;
		playerData.m_sbList[8] = npcMiJuanData.sb;
		playerData.m_tizzList[8] = npcMiJuanData.strength;
		playerData.m_tihfList[8] = npcMiJuanData.strengthRecovery;
		playerData.m_njzzList[8] = npcMiJuanData.njgrowth;
		playerData.m_cszqList[8] = npcMiJuanData.zhenQ;
		playerData.m_baojiList[8] = npcMiJuanData.bj;
		playerData.m_mbaoList[8] = npcMiJuanData.mb;
		playerData.m_mqxhfList[8] = npcMiJuanData.bloodRecovery;
		playerData.m_zqsxfList[8] = npcMiJuanData.zhenQSx;
		playerData.m_xixuefList[8] = npcMiJuanData.xiXue;
		playerData.m_fanshangfList[8] = npcMiJuanData.fanShang;
		playerData.m_bjshfList[8] = (int)(npcMiJuanData.mBaoShang * 10f);
		playerData.m_bjjmfList[8] = (int)(npcMiJuanData.mJianBao * 10f);
		playerData.m_gjOutNeiList[8] = npcMiJuanData.gjNei;
		playerData.m_fyOutNeiList[8] = npcMiJuanData.fyNei;
		playerData.m_gjOutList[7] = skillAttributeBaseData.外功攻击;
		playerData.m_sdList[7] = skillAttributeBaseData.移动;
		playerData.m_qxsxList[7] = skillAttributeBaseData.气血;
		playerData.m_fyOutList[7] = skillAttributeBaseData.外功防御;
		playerData.m_mzList[7] = skillAttributeBaseData.命中;
		playerData.m_sbList[7] = skillAttributeBaseData.闪避;
		playerData.m_tizzList[7] = 0;
		playerData.m_tihfList[7] = skillAttributeBaseData.体力恢复;
		playerData.m_njzzList[7] = skillAttributeBaseData.内劲增长;
		playerData.m_cszqList[7] = 0;
		playerData.m_baojiList[7] = skillAttributeBaseData.暴击;
		playerData.m_mbaoList[7] = skillAttributeBaseData.免暴;
		playerData.m_mqxhfList[7] = skillAttributeBaseData.气血恢复;
		playerData.m_gjOutNeiList[7] = skillAttributeBaseData.内功攻击;
		playerData.m_fyOutNeiList[7] = skillAttributeBaseData.内功防御;
		playerData.m_gjOutList[9] = npcTfData.gj;
		playerData.m_sdList[9] = npcTfData.yd;
		playerData.m_qxsxList[9] = npcTfData.qx;
		playerData.m_fyOutList[9] = npcTfData.fy;
		playerData.m_mzList[9] = npcTfData.mz;
		playerData.m_sbList[9] = npcTfData.sb;
		playerData.m_tizzList[9] = npcTfData.strength;
		playerData.m_tihfList[9] = npcTfData.strengthRecovery;
		playerData.m_njzzList[9] = npcTfData.njgrowth;
		playerData.m_cszqList[9] = npcTfData.zhenQ;
		playerData.m_baojiList[9] = npcTfData.bj;
		playerData.m_mbaoList[9] = npcTfData.mb;
		playerData.m_mqxhfList[9] = npcTfData.bloodRecovery;
		playerData.m_zqsxfList[9] = npcTfData.zhenQSx;
		playerData.m_xixuefList[9] = npcTfData.xiXue;
		playerData.m_fanshangfList[9] = npcTfData.fanShang;
		playerData.m_bjshfList[9] = (int)(npcTfData.mBaoShang * 10f);
		playerData.m_bjjmfList[9] = (int)(npcTfData.mJianBao * 10f);
		playerData.m_gjOutNeiList[9] = npcTfData.gjNei;
		playerData.m_fyOutNeiList[9] = npcTfData.fyNei;
		playerData.m_gjOutList[1] = battleData.外功攻击;
		playerData.m_sdList[3] = battleData.移动速度;
		playerData.m_qxsxList[2] = battleData.hp;
		playerData.m_fyOutList[2] = battleData.外功防御;
		playerData.m_njzzList[4] = battleData.内劲增长;
		playerData.m_tihfList[4] = battleData.体力恢复;
		playerData.m_mzList[3] = battleData.命中;
		playerData.m_sbList[3] = battleData.闪避;
		playerData.m_tizzList[2] = battleData.体力上限;
		playerData.m_cszqList[4] = battleData.真气;
		playerData.m_baojiList[3] = battleData.暴击;
		playerData.m_mbaoList[2] = battleData.免暴;
		playerData.m_mqxhfList[4] = battleData.气血恢复;
		playerData.m_bjshfList[3] = (int)battleData.暴击伤害;
		playerData.m_bjjmfList[2] = (int)battleData.暴击减免;
		playerData.m_gjOutNeiList[4] = battleData.内功攻击;
		playerData.m_fyOutNeiList[4] = battleData.内功防御;
		playerData.m_gjOutList[11] = (int)((float)jingjieData.gj * 0.5f);
		playerData.m_sdList[11] = jingjieData.yd;
		playerData.m_qxsxList[11] = jingjieData.qx;
		playerData.m_fyOutList[11] = (int)((float)jingjieData.fy * 0.5f);
		playerData.m_mzList[11] = jingjieData.mz;
		playerData.m_sbList[11] = jingjieData.sb;
		playerData.m_tizzList[11] = 0;
		playerData.m_tihfList[11] = 0;
		playerData.m_njzzList[11] = 0;
		playerData.m_cszqList[11] = 0;
		playerData.m_baojiList[11] = 0;
		playerData.m_mbaoList[11] = 0;
		playerData.m_zqsxfList[11] = battleData.真气上限;
		playerData.m_gjOutNeiList[11] = (int)((float)jingjieData.gj * 0.5f);
		playerData.m_fyOutNeiList[11] = (int)((float)jingjieData.fy * 0.5f);
		playerData.m_gjOutList[12] = xwData.gj;
		playerData.m_sdList[12] = xwData.yd;
		playerData.m_qxsxList[12] = xwData.qx;
		playerData.m_fyOutList[12] = xwData.fy;
		playerData.m_mzList[12] = xwData.mz;
		playerData.m_sbList[12] = xwData.sb;
		playerData.m_tizzList[12] = xwData.strength;
		playerData.m_tihfList[12] = xwData.strengthRecovery;
		playerData.m_njzzList[12] = xwData.njgrowth;
		playerData.m_cszqList[12] = xwData.zhenQ;
		playerData.m_baojiList[12] = xwData.bj;
		playerData.m_mbaoList[12] = xwData.mb;
		playerData.m_mqxhfList[12] = xwData.bloodRecovery;
		playerData.m_zqsxfList[12] = xwData.zhenQSx;
		playerData.m_xixuefList[12] = xwData.xiXue;
		playerData.m_fanshangfList[12] = xwData.fanShang;
		playerData.m_bjshfList[12] = (int)(xwData.mBaoShang * 10f);
		playerData.m_bjjmfList[12] = (int)(xwData.mJianBao * 10f);
		playerData.m_gjOutNeiList[12] = xwData.gjNei;
		playerData.m_fyOutNeiList[12] = xwData.fyNei;
		if (skillAttributeBaseData8 != null)
		{
			playerData.m_gjOutList[13] = (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			playerData.m_gjOutNeiList[13] = (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			playerData.m_sdList[13] = skillAttributeBaseData8.移动;
			playerData.m_qxsxList[13] = skillAttributeBaseData8.气血;
			playerData.m_fyOutList[13] = (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			playerData.m_fyOutNeiList[13] = (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			playerData.m_mzList[13] = skillAttributeBaseData8.命中;
			playerData.m_sbList[13] = skillAttributeBaseData8.闪避;
			playerData.m_tizzList[13] = skillAttributeBaseData8.体力上限;
			playerData.m_tihfList[13] = skillAttributeBaseData8.体力恢复;
			playerData.m_njzzList[13] = skillAttributeBaseData8.内劲增长;
			playerData.m_cszqList[13] = 0;
			playerData.m_baojiList[13] = skillAttributeBaseData8.暴击;
			playerData.m_mbaoList[13] = skillAttributeBaseData8.免暴;
			playerData.m_mqxhfList[13] = skillAttributeBaseData8.气血恢复;
		}
		return battleData;
	}

	public void SetNpcAttributeData(NPCData npcData, bool isZhanDou = false)
	{
		RoleAttributeData roleAttributeData = new RoleAttributeData();
		if (npcData.roleAttribute == null)
		{
			npcData.roleAttribute = new RoleAttributeData();
		}
		else
		{
			roleAttributeData.attributeWl = npcData.roleAttribute.attributeWl;
			roleAttributeData.attributeSf = npcData.roleAttribute.attributeSf;
			roleAttributeData.attributeJg = npcData.roleAttribute.attributeJg;
			roleAttributeData.attributeNx = npcData.roleAttribute.attributeNx;
			roleAttributeData.attributeWx = npcData.roleAttribute.attributeWx;
		}
		npcData.roleAttribute = new RoleAttributeData();
		npcData.roleAttribute.attributeWl = roleAttributeData.attributeWl;
		npcData.roleAttribute.attributeSf = roleAttributeData.attributeSf;
		npcData.roleAttribute.attributeJg = roleAttributeData.attributeJg;
		npcData.roleAttribute.attributeNx = roleAttributeData.attributeNx;
		npcData.roleAttribute.attributeWx = roleAttributeData.attributeWx;
		AttributeBaseData npcXwData = GetNpcXwData(npcData);
		ResterAllEquip(npcData);
		SkillAttributeBaseData equipAllSx = GetEquipAllSx(npcData.listEquip);
		AttributeBaseData npcTzData = GetNpcTzData(npcData);
		npcData.attributeWl_Other = npcXwData.attributeWl + equipAllSx.武力 + npcData.attributeWl_AllTime + npcTzData.attributeWl;
		npcData.attributeSf_Other = npcXwData.attributeSf + equipAllSx.身法 + npcData.attributeSf_AllTime + npcTzData.attributeSf;
		npcData.attributeJg_Other = npcXwData.attributeJg + equipAllSx.筋骨 + npcData.attributeJg_AllTime + npcTzData.attributeJg;
		npcData.attributeNx_Other = npcXwData.attributeNx + equipAllSx.内息 + npcData.attributeNx_AllTime + npcTzData.attributeNx;
		npcData.attributeWx_Other = npcXwData.attributeWx + equipAllSx.悟性 + npcData.attributeWx_AllTime + npcTzData.attributeWx;
		if (npcData.roleAttribute.attributeWl + npcData.attributeWl_Other < 0)
		{
			npcData.attributeWl_Other = 0;
		}
		if (npcData.roleAttribute.attributeSf + npcData.attributeSf_Other < 0)
		{
			npcData.attributeSf_Other = 0;
		}
		if (npcData.roleAttribute.attributeJg + npcData.attributeJg_Other < 0)
		{
			npcData.attributeJg_Other = 0;
		}
		if (npcData.roleAttribute.attributeNx + npcData.attributeNx_Other < 0)
		{
			npcData.attributeNx_Other = 0;
		}
		if (npcData.roleAttribute.attributeWx + npcData.attributeWx_Other < 0)
		{
			npcData.attributeWx_Other = 0;
		}
		BattleData battleData = new BattleData();
		int 武力 = npcData.roleAttribute.attributeWl + npcXwData.attributeWl + equipAllSx.武力 + npcData.attributeWl_AllTime;
		int 身法 = npcData.roleAttribute.attributeSf + npcXwData.attributeSf + equipAllSx.身法 + npcData.attributeSf_AllTime;
		int 筋骨 = npcData.roleAttribute.attributeJg + npcXwData.attributeJg + equipAllSx.筋骨 + npcData.attributeJg_AllTime;
		int 内息 = npcData.roleAttribute.attributeNx + npcXwData.attributeNx + equipAllSx.内息 + npcData.attributeNx_AllTime;
		int 悟性 = npcData.roleAttribute.attributeWx + npcXwData.attributeWx + equipAllSx.悟性 + npcData.attributeWx_AllTime;
		battleData.SetValue(武力, 身法, 筋骨, 内息, 悟性, 0, 0, 0, 0, npcData.attribute);
		npcData.attribute = ((npcData.attribute > 0 && npcData.attribute <= 10) ? npcData.attribute : 0);
		AttributeData jingjieData = GetJingjieData(npcData.attribute);
		int weaponTypeSpeedNPC = Singleton<PlayerDataManager>.Instance.GetWeaponTypeSpeedNPC((int)npcData.GetWeaponTypeSmall());
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		npcData.roleAttribute.attack = battleData.外功攻击 + (int)((float)playerData.startRoleAttribute.attack * 0.5f) + (int)((float)jingjieData.gj * 0.5f) + npcXwData.gj;
		npcData.roleAttribute.attackNei = battleData.内功攻击 + (int)((float)playerData.startRoleAttribute.attack * 0.5f) + (int)((float)jingjieData.gj * 0.5f) + npcXwData.gjNei;
		npcData.roleAttribute.defensive = battleData.外功防御 + (int)((float)playerData.startRoleAttribute.defensive * 0.5f) + (int)((float)jingjieData.fy * 0.5f) + npcXwData.fy;
		npcData.roleAttribute.defensiveNei = battleData.内功防御 + (int)((float)playerData.startRoleAttribute.defensive * 0.5f) + (int)((float)jingjieData.fy * 0.5f) + npcXwData.fyNei;
		npcData.roleAttribute.blood = battleData.hp + playerData.startRoleAttribute.blood + jingjieData.qx + npcXwData.qx;
		npcData.roleAttribute.move = battleData.移动速度 + weaponTypeSpeedNPC + jingjieData.yd + npcXwData.move;
		npcData.roleAttribute.njgrowth = battleData.内劲增长 + playerData.startRoleAttribute.njgrowth + npcXwData.njgrowth;
		npcData.roleAttribute.strengthRecovery = battleData.体力恢复 + playerData.startRoleAttribute.strengthRecovery + npcXwData.strengthRecovery;
		npcData.roleAttribute.bloodRecovery = battleData.气血恢复 + playerData.startRoleAttribute.bloodRecovery + npcXwData.bloodRecovery;
		npcData.roleAttribute.hit = playerData.startRoleAttribute.hit + jingjieData.mz + npcXwData.mz + battleData.命中;
		npcData.roleAttribute.dodge = playerData.startRoleAttribute.dodge + jingjieData.sb + npcXwData.sb + battleData.闪避;
		npcData.roleAttribute.baoJ += npcXwData.bj;
		npcData.roleAttribute.mBaoJ += npcXwData.mb;
		npcData.roleAttribute.baoJWai += (float)battleData.暴击 * 0.001f;
		npcData.roleAttribute.mBaoJWai += (float)battleData.免暴 * 0.001f;
		npcData.roleAttribute.mBaoShang = battleData.暴击伤害 * 0.001f + Singleton<GDataManager>.Instance.m_worldParameterDataDic[45].c1 + npcXwData.mBaoShang;
		npcData.roleAttribute.mJianBao = battleData.暴击减免 * 0.001f + Singleton<GDataManager>.Instance.m_worldParameterDataDic[46].c1 + npcXwData.mJianBao;
		npcData.roleAttribute.zhenQSx = playerData.startRoleAttribute.zhenQSx + battleData.真气上限 + npcXwData.zhenQSx;
		npcData.roleAttribute.strength = playerData.startRoleAttribute.strength + battleData.体力上限 + npcXwData.strength;
		npcData.roleAttribute.zhenQ = playerData.startRoleAttribute.zhenQ + battleData.真气 + npcXwData.zhenQ;
		npcData.roleAttribute.xiXue += npcXwData.xiXue;
		npcData.roleAttribute.fanShang += npcXwData.fanShang;
		npcData.WxNum = battleData.悟性值 + (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[35].c1;
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		_ = Singleton<GDataManager>.Instance.dicSkillGrowData;
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		if (npcData.m_allSkillList != null)
		{
			foreach (int key2 in npcData.m_allSkillList.Keys)
			{
				if (npcData.m_myWxSkillList != null)
				{
					foreach (int key3 in npcData.m_myWxSkillList.Keys)
					{
						if (key2 != key3)
						{
							continue;
						}
						List<string> list = new List<string>();
						for (int i = 0; i < npcData.m_allSkillList[key2].Count; i++)
						{
							string key = npcData.m_allSkillList[key2][i];
							if (dicBattleSkillData.ContainsKey(key) && npcData.attribute >= dicBattleSkillData[key].attribute)
							{
								list.Add(npcData.m_allSkillList[key2][i]);
							}
						}
						if (!isZhanDou)
						{
							SkillAttributeBaseData skillAttributeBaseData2 = SetSkillAllSx(list, npcData.roleAttribute, npcData.attribute);
							skillAttributeBaseData.外功攻击 += skillAttributeBaseData2.外功攻击;
							skillAttributeBaseData.外功防御 += skillAttributeBaseData2.外功防御;
							skillAttributeBaseData.内功攻击 += skillAttributeBaseData2.内功攻击;
							skillAttributeBaseData.内功防御 += skillAttributeBaseData2.内功防御;
							skillAttributeBaseData.气血 += skillAttributeBaseData2.气血;
							skillAttributeBaseData.移动 += skillAttributeBaseData2.移动;
							skillAttributeBaseData.内劲增长 += skillAttributeBaseData2.内劲增长;
							skillAttributeBaseData.体力恢复 += skillAttributeBaseData2.体力恢复;
							skillAttributeBaseData.气血恢复 += skillAttributeBaseData2.气血恢复;
							skillAttributeBaseData.命中 += skillAttributeBaseData2.命中;
							skillAttributeBaseData.闪避 += skillAttributeBaseData2.闪避;
							skillAttributeBaseData.暴击 += skillAttributeBaseData2.暴击;
							skillAttributeBaseData.免暴 += skillAttributeBaseData2.免暴;
						}
						SkillAttributeBaseData skillAttributeBaseData3 = SetSkillAllSxChengZhang(list);
						skillAttributeBaseData.外功攻击 += skillAttributeBaseData3.外功攻击;
						skillAttributeBaseData.外功防御 += skillAttributeBaseData3.外功防御;
						skillAttributeBaseData.内功攻击 += skillAttributeBaseData3.内功攻击;
						skillAttributeBaseData.内功防御 += skillAttributeBaseData3.内功防御;
						skillAttributeBaseData.气血 += skillAttributeBaseData3.气血;
						skillAttributeBaseData.移动 += skillAttributeBaseData3.移动;
						skillAttributeBaseData.内劲增长 += skillAttributeBaseData3.内劲增长;
						skillAttributeBaseData.体力恢复 += skillAttributeBaseData3.体力恢复;
						skillAttributeBaseData.气血恢复 += skillAttributeBaseData3.气血恢复;
						skillAttributeBaseData.命中 += skillAttributeBaseData3.命中;
						skillAttributeBaseData.闪避 += skillAttributeBaseData3.闪避;
						skillAttributeBaseData.暴击 += skillAttributeBaseData3.暴击;
						skillAttributeBaseData.免暴 += skillAttributeBaseData3.免暴;
						break;
					}
				}
				if (npcData.m_myNxSkillList != null)
				{
					foreach (int key4 in npcData.m_myNxSkillList.Keys)
					{
						if (key2 != key4)
						{
							continue;
						}
						List<string> list2 = new List<string>();
						for (int j = 0; j < npcData.m_allSkillList[key2].Count; j++)
						{
							if (npcData.attribute >= dicBattleSkillData[npcData.m_allSkillList[key2][j]].attribute)
							{
								list2.Add(npcData.m_allSkillList[key2][j]);
							}
						}
						if (!isZhanDou)
						{
							SkillAttributeBaseData skillAttributeBaseData4 = SetSkillAllSx(list2, npcData.roleAttribute, npcData.attribute);
							skillAttributeBaseData.外功攻击 += skillAttributeBaseData4.外功攻击;
							skillAttributeBaseData.外功防御 += skillAttributeBaseData4.外功防御;
							skillAttributeBaseData.内功攻击 += skillAttributeBaseData4.内功攻击;
							skillAttributeBaseData.内功防御 += skillAttributeBaseData4.内功防御;
							skillAttributeBaseData.气血 += skillAttributeBaseData4.气血;
							skillAttributeBaseData.移动 += skillAttributeBaseData4.移动;
							skillAttributeBaseData.内劲增长 += skillAttributeBaseData4.内劲增长;
							skillAttributeBaseData.体力恢复 += skillAttributeBaseData4.体力恢复;
							skillAttributeBaseData.气血恢复 += skillAttributeBaseData4.气血恢复;
							skillAttributeBaseData.命中 += skillAttributeBaseData4.命中;
							skillAttributeBaseData.闪避 += skillAttributeBaseData4.闪避;
							skillAttributeBaseData.暴击 += skillAttributeBaseData4.暴击;
							skillAttributeBaseData.免暴 += skillAttributeBaseData4.免暴;
						}
						SkillAttributeBaseData skillAttributeBaseData5 = SetSkillAllSxChengZhang(list2);
						skillAttributeBaseData.外功攻击 += skillAttributeBaseData5.外功攻击;
						skillAttributeBaseData.外功防御 += skillAttributeBaseData5.外功防御;
						skillAttributeBaseData.内功攻击 += skillAttributeBaseData5.内功攻击;
						skillAttributeBaseData.内功防御 += skillAttributeBaseData5.内功防御;
						skillAttributeBaseData.气血 += skillAttributeBaseData5.气血;
						skillAttributeBaseData.移动 += skillAttributeBaseData5.移动;
						skillAttributeBaseData.内劲增长 += skillAttributeBaseData5.内劲增长;
						skillAttributeBaseData.体力恢复 += skillAttributeBaseData5.体力恢复;
						skillAttributeBaseData.气血恢复 += skillAttributeBaseData5.气血恢复;
						skillAttributeBaseData.命中 += skillAttributeBaseData5.命中;
						skillAttributeBaseData.闪避 += skillAttributeBaseData5.闪避;
						skillAttributeBaseData.暴击 += skillAttributeBaseData5.暴击;
						skillAttributeBaseData.免暴 += skillAttributeBaseData5.免暴;
						break;
					}
				}
				if (npcData.m_myQgSkillList == null)
				{
					continue;
				}
				foreach (int key5 in npcData.m_myQgSkillList.Keys)
				{
					if (key2 != key5)
					{
						continue;
					}
					List<string> list3 = new List<string>();
					for (int k = 0; k < npcData.m_allSkillList[key2].Count; k++)
					{
						if (npcData.attribute >= dicBattleSkillData[npcData.m_allSkillList[key2][k]].attribute)
						{
							list3.Add(npcData.m_allSkillList[key2][k]);
						}
					}
					if (!isZhanDou)
					{
						SkillAttributeBaseData skillAttributeBaseData6 = SetSkillAllSx(list3, npcData.roleAttribute, npcData.attribute);
						skillAttributeBaseData.外功攻击 += skillAttributeBaseData6.外功攻击;
						skillAttributeBaseData.外功防御 += skillAttributeBaseData6.外功防御;
						skillAttributeBaseData.内功攻击 += skillAttributeBaseData6.内功攻击;
						skillAttributeBaseData.内功防御 += skillAttributeBaseData6.内功防御;
						skillAttributeBaseData.气血 += skillAttributeBaseData6.气血;
						skillAttributeBaseData.移动 += skillAttributeBaseData6.移动;
						skillAttributeBaseData.内劲增长 += skillAttributeBaseData6.内劲增长;
						skillAttributeBaseData.体力恢复 += skillAttributeBaseData6.体力恢复;
						skillAttributeBaseData.气血恢复 += skillAttributeBaseData6.气血恢复;
						skillAttributeBaseData.命中 += skillAttributeBaseData6.命中;
						skillAttributeBaseData.闪避 += skillAttributeBaseData6.闪避;
						skillAttributeBaseData.暴击 += skillAttributeBaseData6.暴击;
						skillAttributeBaseData.免暴 += skillAttributeBaseData6.免暴;
					}
					SkillAttributeBaseData skillAttributeBaseData7 = SetSkillAllSxChengZhang(list3);
					skillAttributeBaseData.外功攻击 += skillAttributeBaseData7.外功攻击;
					skillAttributeBaseData.外功防御 += skillAttributeBaseData7.外功防御;
					skillAttributeBaseData.内功攻击 += skillAttributeBaseData7.内功攻击;
					skillAttributeBaseData.内功防御 += skillAttributeBaseData7.内功防御;
					skillAttributeBaseData.气血 += skillAttributeBaseData7.气血;
					skillAttributeBaseData.移动 += skillAttributeBaseData7.移动;
					skillAttributeBaseData.内劲增长 += skillAttributeBaseData7.内劲增长;
					skillAttributeBaseData.体力恢复 += skillAttributeBaseData7.体力恢复;
					skillAttributeBaseData.气血恢复 += skillAttributeBaseData7.气血恢复;
					skillAttributeBaseData.命中 += skillAttributeBaseData7.命中;
					skillAttributeBaseData.闪避 += skillAttributeBaseData7.闪避;
					skillAttributeBaseData.暴击 += skillAttributeBaseData7.暴击;
					skillAttributeBaseData.免暴 += skillAttributeBaseData7.免暴;
					break;
				}
			}
		}
		npcData.roleAttribute.attack += skillAttributeBaseData.外功攻击;
		npcData.roleAttribute.defensive += skillAttributeBaseData.外功防御;
		npcData.roleAttribute.attackNei += skillAttributeBaseData.内功攻击;
		npcData.roleAttribute.defensiveNei += skillAttributeBaseData.内功防御;
		npcData.roleAttribute.blood += skillAttributeBaseData.气血;
		npcData.roleAttribute.move += skillAttributeBaseData.移动;
		npcData.roleAttribute.njgrowth += skillAttributeBaseData.内劲增长;
		npcData.roleAttribute.strengthRecovery += skillAttributeBaseData.体力恢复;
		npcData.roleAttribute.bloodRecovery += skillAttributeBaseData.气血恢复;
		npcData.roleAttribute.hit += skillAttributeBaseData.命中;
		npcData.roleAttribute.dodge += skillAttributeBaseData.闪避;
		npcData.roleAttribute.baoJ += skillAttributeBaseData.暴击;
		npcData.roleAttribute.mBaoJ += skillAttributeBaseData.免暴;
		npcData.roleAttribute.attack += equipAllSx.外功攻击;
		npcData.roleAttribute.defensive += equipAllSx.外功防御;
		npcData.roleAttribute.attackNei += equipAllSx.内功攻击;
		npcData.roleAttribute.defensiveNei += equipAllSx.内功防御;
		npcData.roleAttribute.blood += equipAllSx.气血;
		npcData.roleAttribute.move += equipAllSx.移动;
		npcData.roleAttribute.strengthRecovery += equipAllSx.体力恢复;
		npcData.roleAttribute.bloodRecovery += equipAllSx.气血恢复;
		npcData.roleAttribute.hit += equipAllSx.命中;
		npcData.roleAttribute.dodge += equipAllSx.闪避;
		npcData.roleAttribute.baoJWai += (float)equipAllSx.暴击 * 0.01f;
		npcData.roleAttribute.mBaoJWai += (float)equipAllSx.免暴 * 0.01f;
		npcData.roleAttribute.njgrowthWai += (float)equipAllSx.内劲增长 * 0.01f;
		npcData.roleAttribute.xiXueWai += (float)equipAllSx.吸血 * 0.01f;
		npcData.roleAttribute.fanShangWai += (float)equipAllSx.反伤 * 0.01f;
		AttributeBaseData npcMiJuanData = GetNpcMiJuanData(npcData.m_sanCaiBookData, npcData);
		npcTzData = GetNpcTzData(npcData);
		npcData.roleAttribute.attack += npcTzData.gj;
		npcData.roleAttribute.defensive += npcTzData.fy;
		npcData.roleAttribute.attackNei += npcTzData.gjNei;
		npcData.roleAttribute.defensiveNei += npcTzData.fyNei;
		npcData.roleAttribute.blood += npcTzData.qx;
		npcData.roleAttribute.move += npcTzData.yd;
		npcData.roleAttribute.njgrowth += npcTzData.njgrowth;
		npcData.roleAttribute.strengthRecovery += npcTzData.strengthRecovery;
		npcData.roleAttribute.bloodRecovery += npcTzData.bloodRecovery;
		npcData.roleAttribute.strength += npcTzData.strength;
		npcData.roleAttribute.zhenQ += npcTzData.zhenQ;
		npcData.roleAttribute.hit += npcTzData.mz;
		npcData.roleAttribute.dodge += npcTzData.sb;
		npcData.roleAttribute.baoJ += npcTzData.bj;
		npcData.roleAttribute.zhenQSx += npcTzData.zhenQSx;
		npcData.roleAttribute.mBaoShang += npcTzData.mBaoShang;
		npcData.roleAttribute.mJianBao += npcTzData.mJianBao;
		npcData.roleAttribute.mBaoJ += npcTzData.mb;
		npcData.roleAttribute.xiXue += npcTzData.xiXue;
		npcData.roleAttribute.fanShang += npcTzData.fanShang;
		npcData.roleAttribute.MianShang += npcTzData.MianShang;
		npcData.roleAttribute.PoJia += npcTzData.PoJia;
		int ngId = 0;
		int qgId = 0;
		if (npcData.m_myWxSkillList != null)
		{
			foreach (int key6 in npcData.m_myWxSkillList.Keys)
			{
				_ = key6;
			}
		}
		if (npcData.m_myNxSkillList != null)
		{
			foreach (int key7 in npcData.m_myNxSkillList.Keys)
			{
				ngId = key7;
			}
		}
		if (npcData.m_myQgSkillList != null)
		{
			foreach (int key8 in npcData.m_myQgSkillList.Keys)
			{
				qgId = key8;
			}
		}
		SkillAttributeBaseData skillAttributeBaseData8 = null;
		if (npcData.wqzy != null)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in npcData.wqzyOther)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					dictionary[item.Key] += item.Value;
				}
				else
				{
					dictionary[item.Key] = item.Value;
				}
			}
			foreach (KeyValuePair<int, int> item2 in npcData.wqzy)
			{
				if (dictionary.ContainsKey(item2.Key))
				{
					dictionary[item2.Key] += item2.Value;
				}
				else
				{
					dictionary[item2.Key] = item2.Value;
				}
			}
			skillAttributeBaseData8 = GetZaoySx(dictionary, (int)npcData.GetWeaponTypeSmall(), ngId, qgId);
			npcData.roleAttribute.attack += (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			npcData.roleAttribute.attackNei += (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			npcData.roleAttribute.defensive += (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			npcData.roleAttribute.defensiveNei += (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			npcData.roleAttribute.blood += skillAttributeBaseData8.气血;
			npcData.roleAttribute.move += skillAttributeBaseData8.移动;
			npcData.roleAttribute.njgrowth += skillAttributeBaseData8.内劲增长;
			npcData.roleAttribute.strengthRecovery += skillAttributeBaseData8.体力恢复;
			npcData.roleAttribute.bloodRecovery += skillAttributeBaseData8.气血恢复;
			npcData.roleAttribute.hit += skillAttributeBaseData8.命中;
			npcData.roleAttribute.dodge += skillAttributeBaseData8.闪避;
			npcData.roleAttribute.baoJ += skillAttributeBaseData8.暴击;
			npcData.roleAttribute.mBaoJ += skillAttributeBaseData8.免暴;
			npcData.roleAttribute.strength += skillAttributeBaseData8.体力上限;
		}
		npcData.roleAttribute.attack += npcMiJuanData.gj;
		npcData.roleAttribute.defensive += npcMiJuanData.fy;
		npcData.roleAttribute.blood += npcMiJuanData.qx;
		npcData.roleAttribute.move += npcMiJuanData.yd;
		npcData.roleAttribute.njgrowth += npcMiJuanData.njgrowth;
		npcData.roleAttribute.strengthRecovery += npcMiJuanData.strengthRecovery;
		npcData.roleAttribute.bloodRecovery += npcMiJuanData.bloodRecovery;
		npcData.roleAttribute.strength += npcMiJuanData.strength;
		npcData.roleAttribute.zhenQ += npcMiJuanData.zhenQ;
		npcData.roleAttribute.hit += npcMiJuanData.mz;
		npcData.roleAttribute.dodge += npcMiJuanData.sb;
		npcData.roleAttribute.baoJ += npcMiJuanData.bj;
		npcData.roleAttribute.zhenQSx += npcMiJuanData.zhenQSx;
		npcData.roleAttribute.mBaoShang += npcMiJuanData.mBaoShang;
		npcData.roleAttribute.mJianBao += npcMiJuanData.mJianBao;
		npcData.roleAttribute.mBaoJ += npcMiJuanData.mb;
		npcData.roleAttribute.xiXue += npcMiJuanData.xiXue;
		npcData.roleAttribute.fanShang += npcMiJuanData.fanShang;
		npcData.roleAttribute.MianShang += npcMiJuanData.MianShang;
		npcData.roleAttribute.PoJia += npcMiJuanData.PoJia;
		npcData.roleAttribute.attackNei += npcMiJuanData.gjNei;
		npcData.roleAttribute.defensiveNei += npcMiJuanData.fyNei;
		if (npcData.m_gjOutList == null)
		{
			npcData.m_gjOutList = new Dictionary<int, int>();
		}
		if (npcData.m_fyOutList == null)
		{
			npcData.m_fyOutList = new Dictionary<int, int>();
		}
		if (npcData.m_mzList == null)
		{
			npcData.m_mzList = new Dictionary<int, int>();
		}
		if (npcData.m_sdList == null)
		{
			npcData.m_sdList = new Dictionary<int, int>();
		}
		if (npcData.m_sbList == null)
		{
			npcData.m_sbList = new Dictionary<int, int>();
		}
		if (npcData.m_tizzList == null)
		{
			npcData.m_tizzList = new Dictionary<int, int>();
		}
		if (npcData.m_tihfList == null)
		{
			npcData.m_tihfList = new Dictionary<int, int>();
		}
		if (npcData.m_njzzList == null)
		{
			npcData.m_njzzList = new Dictionary<int, int>();
		}
		if (npcData.m_cszqList == null)
		{
			npcData.m_cszqList = new Dictionary<int, int>();
		}
		if (npcData.m_qxsxList == null)
		{
			npcData.m_qxsxList = new Dictionary<int, int>();
		}
		if (npcData.m_baojiList == null)
		{
			npcData.m_baojiList = new Dictionary<int, int>();
		}
		if (npcData.m_mbaoList == null)
		{
			npcData.m_mbaoList = new Dictionary<int, int>();
		}
		if (npcData.m_zqsxfList == null)
		{
			npcData.m_zqsxfList = new Dictionary<int, int>();
		}
		if (npcData.m_bjshfList == null)
		{
			npcData.m_bjshfList = new Dictionary<int, int>();
		}
		if (npcData.m_bjjmfList == null)
		{
			npcData.m_bjjmfList = new Dictionary<int, int>();
		}
		if (npcData.m_xixuefList == null)
		{
			npcData.m_xixuefList = new Dictionary<int, int>();
		}
		if (npcData.m_fanshangfList == null)
		{
			npcData.m_fanshangfList = new Dictionary<int, int>();
		}
		if (npcData.m_gjOutNeiList == null)
		{
			npcData.m_gjOutNeiList = new Dictionary<int, int>();
		}
		if (npcData.m_fyOutNeiList == null)
		{
			npcData.m_fyOutNeiList = new Dictionary<int, int>();
		}
		if (npcData.m_mqxhfList == null)
		{
			npcData.m_mqxhfList = new Dictionary<int, int>();
		}
		for (int l = 1; l < 14; l++)
		{
			npcData.m_gjOutList[l] = 0;
			npcData.m_fyOutList[l] = 0;
			npcData.m_qxsxList[l] = 0;
			npcData.m_mzList[l] = 0;
			npcData.m_sdList[l] = 0;
			npcData.m_sbList[l] = 0;
			npcData.m_tizzList[l] = 0;
			npcData.m_tihfList[l] = 0;
			npcData.m_njzzList[l] = 0;
			npcData.m_cszqList[l] = 0;
			npcData.m_baojiList[l] = 0;
			npcData.m_mbaoList[l] = 0;
			npcData.m_zqsxfList[l] = 0;
			npcData.m_bjshfList[l] = 0;
			npcData.m_bjjmfList[l] = 0;
			npcData.m_xixuefList[l] = 0;
			npcData.m_fanshangfList[l] = 0;
			npcData.m_gjOutNeiList[l] = 0;
			npcData.m_fyOutNeiList[l] = 0;
			npcData.m_mqxhfList[l] = 0;
		}
		npcData.m_gjOutList[6] = equipAllSx.外功攻击;
		npcData.m_sdList[6] = equipAllSx.移动;
		npcData.m_qxsxList[6] = equipAllSx.气血;
		npcData.m_fyOutList[6] = equipAllSx.外功防御;
		npcData.m_mzList[6] = equipAllSx.命中;
		npcData.m_sbList[6] = equipAllSx.闪避;
		npcData.m_tizzList[6] = 0;
		npcData.m_tihfList[6] = equipAllSx.体力恢复;
		npcData.m_njzzList[6] = equipAllSx.内劲增长;
		npcData.m_cszqList[6] = 0;
		npcData.m_baojiList[6] = equipAllSx.暴击;
		npcData.m_mbaoList[6] = equipAllSx.免暴;
		npcData.m_gjOutNeiList[6] = equipAllSx.内功攻击;
		npcData.m_fyOutNeiList[6] = equipAllSx.内功防御;
		npcData.m_mqxhfList[6] = equipAllSx.气血恢复;
		npcData.m_xixuefList[6] = equipAllSx.吸血;
		npcData.m_fanshangfList[6] = equipAllSx.反伤;
		npcData.m_gjOutList[7] = skillAttributeBaseData.外功攻击;
		npcData.m_sdList[7] = skillAttributeBaseData.移动;
		npcData.m_qxsxList[7] = skillAttributeBaseData.气血;
		npcData.m_fyOutList[7] = skillAttributeBaseData.外功防御;
		npcData.m_mzList[7] = skillAttributeBaseData.命中;
		npcData.m_sbList[7] = skillAttributeBaseData.闪避;
		npcData.m_tizzList[7] = 0;
		npcData.m_tihfList[7] = skillAttributeBaseData.体力恢复;
		npcData.m_njzzList[7] = skillAttributeBaseData.内劲增长;
		npcData.m_cszqList[7] = 0;
		npcData.m_baojiList[7] = skillAttributeBaseData.暴击;
		npcData.m_mbaoList[7] = skillAttributeBaseData.免暴;
		npcData.m_gjOutNeiList[7] = skillAttributeBaseData.内功攻击;
		npcData.m_fyOutNeiList[7] = skillAttributeBaseData.内功防御;
		npcData.m_mqxhfList[7] = skillAttributeBaseData.气血恢复;
		npcData.m_gjOutList[8] = npcMiJuanData.gj;
		npcData.m_sdList[8] = npcMiJuanData.yd;
		npcData.m_qxsxList[8] = npcMiJuanData.qx;
		npcData.m_fyOutList[8] = npcMiJuanData.fy;
		npcData.m_mzList[8] = npcMiJuanData.mz;
		npcData.m_sbList[8] = npcMiJuanData.sb;
		npcData.m_tizzList[8] = npcMiJuanData.strength;
		npcData.m_tihfList[8] = npcMiJuanData.strengthRecovery;
		npcData.m_njzzList[8] = npcMiJuanData.njgrowth;
		npcData.m_cszqList[8] = npcMiJuanData.zhenQ;
		npcData.m_baojiList[8] = npcMiJuanData.bj;
		npcData.m_mbaoList[8] = npcMiJuanData.mb;
		npcData.m_mqxhfList[8] = npcMiJuanData.bloodRecovery;
		npcData.m_zqsxfList[8] = npcMiJuanData.zhenQSx;
		npcData.m_xixuefList[8] = npcMiJuanData.xiXue;
		npcData.m_fanshangfList[8] = npcMiJuanData.fanShang;
		npcData.m_bjshfList[8] = (int)(npcMiJuanData.mBaoShang * 10f);
		npcData.m_bjjmfList[8] = (int)(npcMiJuanData.mJianBao * 10f);
		npcData.m_gjOutNeiList[8] = npcMiJuanData.gjNei;
		npcData.m_fyOutNeiList[8] = npcMiJuanData.fyNei;
		npcData.m_gjOutList[9] = npcTzData.gj;
		npcData.m_sdList[9] = npcTzData.yd;
		npcData.m_qxsxList[9] = npcTzData.qx;
		npcData.m_fyOutList[9] = npcTzData.fy;
		npcData.m_mzList[9] = npcTzData.mz;
		npcData.m_sbList[9] = npcTzData.sb;
		npcData.m_tizzList[9] = npcTzData.strength;
		npcData.m_tihfList[9] = npcTzData.strengthRecovery;
		npcData.m_njzzList[9] = npcTzData.njgrowth;
		npcData.m_cszqList[9] = npcTzData.zhenQ;
		npcData.m_baojiList[9] = npcTzData.bj;
		npcData.m_mbaoList[9] = npcTzData.mb;
		npcData.m_mqxhfList[9] = npcTzData.bloodRecovery;
		npcData.m_zqsxfList[9] = npcTzData.zhenQSx;
		npcData.m_xixuefList[9] = npcTzData.xiXue;
		npcData.m_fanshangfList[9] = npcTzData.fanShang;
		npcData.m_bjshfList[9] = (int)(npcTzData.mBaoShang * 10f);
		npcData.m_bjjmfList[9] = (int)(npcTzData.mJianBao * 10f);
		npcData.m_gjOutNeiList[9] = npcTzData.gjNei;
		npcData.m_fyOutNeiList[9] = npcTzData.fyNei;
		npcData.m_gjOutList[1] = battleData.外功攻击;
		npcData.m_sdList[3] = battleData.移动速度;
		npcData.m_qxsxList[2] = battleData.hp;
		npcData.m_fyOutList[2] = battleData.外功防御;
		npcData.m_njzzList[4] = battleData.内劲增长;
		npcData.m_tihfList[4] = battleData.体力恢复;
		npcData.m_mzList[3] = battleData.命中;
		npcData.m_sbList[3] = battleData.闪避;
		npcData.m_tizzList[3] = battleData.体力;
		npcData.m_cszqList[3] = battleData.真气;
		npcData.m_baojiList[3] = battleData.暴击;
		npcData.m_mbaoList[2] = battleData.免暴;
		npcData.m_bjshfList[2] = (int)battleData.暴击伤害;
		npcData.m_bjjmfList[3] = (int)battleData.暴击减免;
		npcData.m_gjOutNeiList[3] = battleData.内功攻击;
		npcData.m_fyOutNeiList[4] = battleData.内功防御;
		npcData.m_mqxhfList[4] = battleData.气血恢复;
		npcData.m_gjOutList[10] = (int)((float)playerData.startRoleAttribute.attack * 0.5f);
		npcData.m_fyOutList[10] = (int)((float)playerData.startRoleAttribute.defensive * 0.5f);
		npcData.m_qxsxList[10] = playerData.startRoleAttribute.blood;
		npcData.m_mzList[10] = playerData.startRoleAttribute.hit;
		npcData.m_sdList[10] = weaponTypeSpeedNPC;
		npcData.m_sbList[10] = playerData.startRoleAttribute.dodge;
		npcData.m_tizzList[10] = playerData.startRoleAttribute.strength;
		npcData.m_tihfList[10] = playerData.startRoleAttribute.strengthRecovery;
		npcData.m_njzzList[10] = playerData.startRoleAttribute.njgrowth;
		npcData.m_cszqList[10] = playerData.startRoleAttribute.zhenQ;
		npcData.m_zqsxfList[10] = playerData.startRoleAttribute.zhenQSx;
		npcData.m_gjOutNeiList[10] = (int)((float)playerData.startRoleAttribute.attack * 0.5f);
		npcData.m_fyOutNeiList[10] = (int)((float)playerData.startRoleAttribute.defensive * 0.5f);
		npcData.m_bjshfList[10] = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[45].c1 * 10f);
		npcData.m_bjjmfList[10] = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[46].c1 * 10f);
		npcData.m_gjOutList[11] = (int)((float)jingjieData.gj * 0.5f);
		npcData.m_sdList[11] = jingjieData.yd;
		npcData.m_qxsxList[11] = jingjieData.qx;
		npcData.m_fyOutList[11] = (int)((float)jingjieData.fy * 0.5f);
		npcData.m_mzList[11] = jingjieData.mz;
		npcData.m_sbList[11] = jingjieData.sb;
		npcData.m_tizzList[11] = 0;
		npcData.m_tihfList[11] = 0;
		npcData.m_njzzList[11] = 0;
		npcData.m_cszqList[11] = 0;
		npcData.m_baojiList[11] = 0;
		npcData.m_mbaoList[11] = 0;
		npcData.m_zqsxfList[11] = battleData.真气上限;
		npcData.m_gjOutNeiList[11] = (int)((float)jingjieData.gj * 0.5f);
		npcData.m_fyOutNeiList[11] = (int)((float)jingjieData.fy * 0.5f);
		npcData.m_gjOutList[12] = npcXwData.gj;
		npcData.m_sdList[12] = npcXwData.yd;
		npcData.m_qxsxList[12] = npcXwData.qx;
		npcData.m_fyOutList[12] = npcXwData.fy;
		npcData.m_mzList[12] = npcXwData.mz;
		npcData.m_sbList[12] = npcXwData.sb;
		npcData.m_tizzList[12] = npcXwData.strength;
		npcData.m_tihfList[12] = npcXwData.strengthRecovery;
		npcData.m_njzzList[12] = npcXwData.njgrowth;
		npcData.m_cszqList[12] = npcXwData.zhenQ;
		npcData.m_baojiList[12] = npcXwData.bj;
		npcData.m_mbaoList[12] = npcXwData.mb;
		npcData.m_gjOutNeiList[12] = npcXwData.gjNei;
		npcData.m_fyOutNeiList[12] = npcXwData.fyNei;
		npcData.m_mqxhfList[12] = npcXwData.bloodRecovery;
		npcData.m_xixuefList[12] = npcXwData.xiXue;
		if (skillAttributeBaseData8 != null)
		{
			npcData.m_gjOutList[13] = (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			npcData.m_gjOutNeiList[13] = (int)((float)skillAttributeBaseData8.攻击 * 0.5f);
			npcData.m_sdList[13] = skillAttributeBaseData8.移动;
			npcData.m_qxsxList[13] = skillAttributeBaseData8.气血;
			npcData.m_fyOutList[13] = (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			npcData.m_fyOutNeiList[13] = (int)((float)skillAttributeBaseData8.防御 * 0.5f);
			npcData.m_mzList[13] = skillAttributeBaseData8.命中;
			npcData.m_sbList[13] = skillAttributeBaseData8.闪避;
			npcData.m_tizzList[13] = skillAttributeBaseData8.体力上限;
			npcData.m_tihfList[13] = skillAttributeBaseData8.体力恢复;
			npcData.m_njzzList[13] = skillAttributeBaseData8.内劲增长;
			npcData.m_cszqList[13] = 0;
			npcData.m_baojiList[13] = skillAttributeBaseData8.暴击;
			npcData.m_mbaoList[13] = skillAttributeBaseData8.免暴;
			npcData.m_sdList[13] = skillAttributeBaseData8.移动;
			npcData.m_qxsxList[13] = skillAttributeBaseData8.气血;
			npcData.m_mqxhfList[13] = skillAttributeBaseData8.气血恢复;
		}
	}

	private void ResterAllEquip(NPCData npcData = null)
	{
		if (Singleton<GDataManager>.Instance.playerData == null)
		{
			return;
		}
		Dictionary<int, MyEuipData> dictionary = ((npcData == null) ? Singleton<GDataManager>.Instance.playerData.myEuipList : npcData.listEquip);
		if (dictionary == null)
		{
			return;
		}
		foreach (int key in dictionary.Keys)
		{
			if (dictionary[key] != null)
			{
				ResterEquipZhu(dictionary[key]);
			}
		}
		List<MyEuipData> list = ((npcData == null) ? Singleton<GDataManager>.Instance.playerData.listMyEuipData : npcData.listMyEuipData);
		if (list == null)
		{
			return;
		}
		foreach (MyEuipData item in list)
		{
			if (item != null)
			{
				ResterEquipZhu(item);
			}
		}
	}

	public void ResterEquipZhu(MyEuipData myEuipData)
	{
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(myEuipData.quipId);
		List<string> list = new List<string>();
		list = list.GetNumList(gEquipData.主属性, ';');
		myEuipData.addAtributeZhu = new Dictionary<QuipAttributeBaseDataType, int>();
		for (int i = 0; i < list.Count; i++)
		{
			List<string> list2 = new List<string>();
			list2 = list2.GetNumList(list[i], '+');
			if (list2.Count >= 2)
			{
				int result = 0;
				int.TryParse(list2[1], out result);
				result = (int)((float)result * Singleton<GDataManager>.Instance.GetWuQiJiBenShuXingBai(myEuipData.quality));
				if (list2[0].Contains("武力"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.武力] = result;
				}
				else if (list2[0].Contains("筋骨"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.筋骨] = result;
				}
				else if (list2[0].Contains("身法"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.身法] = result;
				}
				else if (list2[0].Contains("内息"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内息] = result;
				}
				else if (list2[0].Contains("悟性"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.悟性] = result;
				}
				else if (list2[0].Contains("攻击力"))
				{
					int num = 0;
					num = ((myEuipData.zhuShuXingType != 1) ? ((int)((float)result * (1f - gEquipData.属性占比))) : ((int)((float)result * gEquipData.属性占比)));
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功攻击] = num;
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功攻击] = result - num;
				}
				else if (list2[0].Contains("防御"))
				{
					int num2 = 0;
					num2 = ((myEuipData.zhuShuXingType != 1) ? ((int)((float)result * (1f - gEquipData.属性占比))) : ((int)((float)result * gEquipData.属性占比)));
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功防御] = num2;
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功防御] = result - num2;
				}
				else if (list2[0].Contains("气血回复"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.气血恢复] = result;
				}
				else if (list2[0].Contains("气血"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.气血] = result;
				}
				else if (list2[0].Contains("命中"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.命中] = result;
				}
				else if (list2[0].Contains("闪避"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.闪避] = result;
				}
				else if (list2[0].Contains("暴击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.暴击] = result;
				}
				else if (list2[0].Contains("免暴"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.免暴] = result;
				}
				else if (list2[0].Contains("体力回复"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.体力恢复] = result;
				}
				else if (list2[0].Contains("内劲增长"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内劲增长] = result;
				}
				else if (list2[0].Contains("速度"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.移动] = result;
				}
				else if (list2[0].Contains("吸血"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.吸血] = result;
				}
				else if (list2[0].Contains("反伤"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.反伤] = result;
				}
				else if (list2[0].Contains("外功攻击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功攻击] = result;
				}
				else if (list2[0].Contains("外功防御"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功防御] = result;
				}
				else if (list2[0].Contains("内功攻击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功攻击] = result;
				}
				else if (list2[0].Contains("内功防御"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功防御] = result;
				}
			}
		}
	}

	public SkillAttributeBaseData GetEquipAllSx(Dictionary<int, MyEuipData> listEquip)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		if (listEquip == null)
		{
			return skillAttributeBaseData;
		}
		foreach (int key in listEquip.Keys)
		{
			if (listEquip[key] == null)
			{
				continue;
			}
			if (listEquip[key].addAtributeZhu != null)
			{
				foreach (QuipAttributeBaseDataType key2 in listEquip[key].addAtributeZhu.Keys)
				{
					SkillAttributeBaseData skillAttributeBaseData2 = SetEquipAllSx(key2, listEquip[key].addAtributeZhu[key2]);
					skillAttributeBaseData.体力恢复 += skillAttributeBaseData2.体力恢复;
					skillAttributeBaseData.免暴 += skillAttributeBaseData2.免暴 * 100;
					skillAttributeBaseData.内劲增长 += skillAttributeBaseData2.内劲增长;
					skillAttributeBaseData.内息 += skillAttributeBaseData2.内息;
					skillAttributeBaseData.反伤 += skillAttributeBaseData2.反伤;
					skillAttributeBaseData.吸血 += skillAttributeBaseData2.吸血;
					skillAttributeBaseData.命中 += skillAttributeBaseData2.命中;
					skillAttributeBaseData.悟性 += skillAttributeBaseData2.悟性;
					skillAttributeBaseData.攻击 += skillAttributeBaseData2.攻击;
					skillAttributeBaseData.暴击 += skillAttributeBaseData2.暴击 * 100;
					skillAttributeBaseData.武力 += skillAttributeBaseData2.武力;
					skillAttributeBaseData.气血 += skillAttributeBaseData2.气血;
					skillAttributeBaseData.气血恢复 += skillAttributeBaseData2.气血恢复;
					skillAttributeBaseData.移动 += skillAttributeBaseData2.移动;
					skillAttributeBaseData.筋骨 += skillAttributeBaseData2.筋骨;
					skillAttributeBaseData.身法 += skillAttributeBaseData2.身法;
					skillAttributeBaseData.闪避 += skillAttributeBaseData2.闪避;
					skillAttributeBaseData.防御 += skillAttributeBaseData2.防御;
					skillAttributeBaseData.外功攻击 += skillAttributeBaseData2.外功攻击;
					skillAttributeBaseData.外功防御 += skillAttributeBaseData2.外功防御;
					skillAttributeBaseData.内功攻击 += skillAttributeBaseData2.内功攻击;
					skillAttributeBaseData.内功防御 += skillAttributeBaseData2.内功防御;
				}
			}
			if (listEquip[key].addAtributeFu == null)
			{
				continue;
			}
			foreach (QuipAttributeBaseDataType key3 in listEquip[key].addAtributeFu.Keys)
			{
				SkillAttributeBaseData skillAttributeBaseData3 = SetEquipAllSx(key3, listEquip[key].addAtributeFu[key3]);
				skillAttributeBaseData.体力恢复 += skillAttributeBaseData3.体力恢复;
				skillAttributeBaseData.免暴 += skillAttributeBaseData3.免暴;
				skillAttributeBaseData.内劲增长 += skillAttributeBaseData3.内劲增长;
				skillAttributeBaseData.内息 += skillAttributeBaseData3.内息;
				skillAttributeBaseData.反伤 += skillAttributeBaseData3.反伤;
				skillAttributeBaseData.吸血 += skillAttributeBaseData3.吸血;
				skillAttributeBaseData.命中 += skillAttributeBaseData3.命中;
				skillAttributeBaseData.悟性 += skillAttributeBaseData3.悟性;
				skillAttributeBaseData.攻击 += skillAttributeBaseData3.攻击;
				skillAttributeBaseData.暴击 += skillAttributeBaseData3.暴击;
				skillAttributeBaseData.武力 += skillAttributeBaseData3.武力;
				skillAttributeBaseData.气血 += skillAttributeBaseData3.气血;
				skillAttributeBaseData.气血恢复 += skillAttributeBaseData3.气血恢复;
				skillAttributeBaseData.移动 += skillAttributeBaseData3.移动;
				skillAttributeBaseData.筋骨 += skillAttributeBaseData3.筋骨;
				skillAttributeBaseData.身法 += skillAttributeBaseData3.身法;
				skillAttributeBaseData.闪避 += skillAttributeBaseData3.闪避;
				skillAttributeBaseData.防御 += skillAttributeBaseData3.防御;
				skillAttributeBaseData.外功攻击 += skillAttributeBaseData3.外功攻击;
				skillAttributeBaseData.外功防御 += skillAttributeBaseData3.外功防御;
				skillAttributeBaseData.内功攻击 += skillAttributeBaseData3.内功攻击;
				skillAttributeBaseData.内功防御 += skillAttributeBaseData3.内功防御;
			}
		}
		return skillAttributeBaseData;
	}

	public SkillAttributeBaseData GetZaoySx(Dictionary<int, int> wqzy, int wxId, int ngId, int qgId)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		Dictionary<int, AptitudeData> dicAptitudeData = Singleton<GDataManager>.Instance.dicAptitudeData;
		_ = Singleton<GDataManager>.Instance.dicBattleWuxueToSkillData;
		List<int> list = new List<int>();
		list.Add(wxId);
		list.Add(7);
		list.Add(8);
		foreach (int key in wqzy.Keys)
		{
			if (!dicAptitudeData.ContainsKey(key) || !list.Contains(key))
			{
				continue;
			}
			string[] array = dicAptitudeData[key].sx.Split('=');
			if (array.Length < 2)
			{
				continue;
			}
			string[] array2 = array[1].Split('*');
			if (array2.Length >= 2)
			{
				float num = float.Parse(array2[0]);
				if (array[0].Contains("攻击"))
				{
					skillAttributeBaseData.攻击 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("防御"))
				{
					skillAttributeBaseData.防御 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("气血上限"))
				{
					skillAttributeBaseData.气血 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("速度"))
				{
					skillAttributeBaseData.移动 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("内劲增长"))
				{
					skillAttributeBaseData.内劲增长 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("体力上限"))
				{
					skillAttributeBaseData.体力上限 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("体力恢复"))
				{
					skillAttributeBaseData.体力恢复 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("气血恢复"))
				{
					skillAttributeBaseData.气血恢复 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("命中"))
				{
					skillAttributeBaseData.命中 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("闪避"))
				{
					skillAttributeBaseData.闪避 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("暴击"))
				{
					skillAttributeBaseData.暴击 += (int)(num * (float)wqzy[key]);
				}
				if (array[0].Contains("免暴"))
				{
					skillAttributeBaseData.免暴 += (int)(num * (float)wqzy[key]);
				}
			}
		}
		return skillAttributeBaseData;
	}

	public SkillAttributeBaseData SetEquipAllSx(QuipAttributeBaseDataType type1, int num)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		switch (type1)
		{
		case QuipAttributeBaseDataType.体力恢复:
			skillAttributeBaseData.体力恢复 = num;
			break;
		case QuipAttributeBaseDataType.免暴:
			skillAttributeBaseData.免暴 = num;
			break;
		case QuipAttributeBaseDataType.内劲增长:
			skillAttributeBaseData.内劲增长 = num;
			break;
		case QuipAttributeBaseDataType.内息:
			skillAttributeBaseData.内息 = num;
			break;
		case QuipAttributeBaseDataType.反伤:
			skillAttributeBaseData.反伤 = num;
			break;
		case QuipAttributeBaseDataType.吸血:
			skillAttributeBaseData.吸血 = num;
			break;
		case QuipAttributeBaseDataType.命中:
			skillAttributeBaseData.命中 = num;
			break;
		case QuipAttributeBaseDataType.悟性:
			skillAttributeBaseData.悟性 = num;
			break;
		case QuipAttributeBaseDataType.攻击:
			skillAttributeBaseData.攻击 = num;
			break;
		case QuipAttributeBaseDataType.暴击:
			skillAttributeBaseData.暴击 = num;
			break;
		case QuipAttributeBaseDataType.武力:
			skillAttributeBaseData.武力 = num;
			break;
		case QuipAttributeBaseDataType.气血:
			skillAttributeBaseData.气血 = num;
			break;
		case QuipAttributeBaseDataType.气血恢复:
			skillAttributeBaseData.气血恢复 = num;
			break;
		case QuipAttributeBaseDataType.移动:
			skillAttributeBaseData.移动 = num;
			break;
		case QuipAttributeBaseDataType.筋骨:
			skillAttributeBaseData.筋骨 = num;
			break;
		case QuipAttributeBaseDataType.身法:
			skillAttributeBaseData.身法 = num;
			break;
		case QuipAttributeBaseDataType.闪避:
			skillAttributeBaseData.闪避 = num;
			break;
		case QuipAttributeBaseDataType.防御:
			skillAttributeBaseData.防御 = num;
			break;
		case QuipAttributeBaseDataType.外功攻击:
			skillAttributeBaseData.外功攻击 = num;
			break;
		case QuipAttributeBaseDataType.外功防御:
			skillAttributeBaseData.外功防御 = num;
			break;
		case QuipAttributeBaseDataType.内功攻击:
			skillAttributeBaseData.内功攻击 = num;
			break;
		case QuipAttributeBaseDataType.内功防御:
			skillAttributeBaseData.内功防御 = num;
			break;
		}
		return skillAttributeBaseData;
	}

	public SkillAttributeBaseData SetSkillAllSx(List<string> skillId, RoleAttributeData roleAttribute, int attribute)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		Dictionary<string, BattleSkillData> dicBattleSkillData = Singleton<GDataManager>.Instance.dicBattleSkillData;
		for (int i = 0; i < skillId.Count; i++)
		{
			BattleSkillData battleSkillData = dicBattleSkillData[skillId[i]];
			if (battleSkillData.ActiveType == BattleSkillActiveType.被动 && !string.IsNullOrEmpty(battleSkillData.SxTs) && battleSkillData.SxTs != "0" && battleSkillData.SxTs != "暂无效果")
			{
				SkillAttributeBaseData skillZsData = GetSkillZsData(battleSkillData.SxTs, roleAttribute, attribute);
				skillAttributeBaseData.攻击 += skillZsData.攻击;
				skillAttributeBaseData.防御 += skillZsData.防御;
				skillAttributeBaseData.气血 += skillZsData.气血;
				skillAttributeBaseData.移动 += skillZsData.移动;
				skillAttributeBaseData.内劲增长 += skillZsData.内劲增长;
				skillAttributeBaseData.体力恢复 += skillZsData.体力恢复;
				skillAttributeBaseData.气血恢复 += skillZsData.气血恢复;
				skillAttributeBaseData.命中 += skillZsData.命中;
				skillAttributeBaseData.闪避 += skillZsData.闪避;
				skillAttributeBaseData.暴击 += skillZsData.暴击;
				skillAttributeBaseData.免暴 += skillZsData.免暴;
			}
		}
		return skillAttributeBaseData;
	}

	public SkillAttributeBaseData SetSkillAllSxChengZhang(List<string> skillId)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < skillId.Count; i++)
		{
			if (!dicSkillGrowData.ContainsKey(skillId[i]))
			{
				continue;
			}
			List<string> list3 = new List<string>();
			list3 = list3.GetNumList(dicSkillGrowData[skillId[i]].effect, ';');
			for (int j = 0; j < list3.Count; j++)
			{
				List<string> list4 = new List<string>();
				list4 = list4.GetNumList(list3[j], '+');
				if (list4.Count >= 2)
				{
					list.Add(list4[0]);
					list2.Add(list4[1]);
				}
			}
		}
		List<string> list5 = new List<string>();
		List<int> list6 = new List<int>();
		for (int k = 0; k < list.Count; k++)
		{
			int result = 0;
			int.TryParse(list2[k], out result);
			if (result == 0)
			{
				DeBugHelper.LogError("加的属性为什么是0===" + k);
			}
			else if (list5.Contains(list[k]))
			{
				for (int l = 0; l < list5.Count; l++)
				{
					if (list5[l] == list[k])
					{
						list6[l] += result;
					}
				}
			}
			else
			{
				list5.Add(list[k]);
				list6.Add(result);
			}
		}
		for (int m = 0; m < list5.Count; m++)
		{
			if (list5[m].Contains("外功攻击"))
			{
				skillAttributeBaseData.外功攻击 += list6[m];
			}
			if (list5[m].Contains("内功攻击"))
			{
				skillAttributeBaseData.内功攻击 += list6[m];
			}
			if (list5[m].Contains("外功防御"))
			{
				skillAttributeBaseData.外功防御 += list6[m];
			}
			if (list5[m].Contains("内功防御"))
			{
				skillAttributeBaseData.内功防御 += list6[m];
			}
			if (list5[m].Contains("气血上限"))
			{
				skillAttributeBaseData.气血 += list6[m];
			}
			if (list5[m].Contains("速度"))
			{
				skillAttributeBaseData.移动 += list6[m];
			}
			if (list5[m].Contains("内劲增长"))
			{
				skillAttributeBaseData.内劲增长 += list6[m];
			}
			if (list5[m].Contains("体力恢复"))
			{
				skillAttributeBaseData.体力恢复 += list6[m];
			}
			if (list5[m].Contains("气血恢复"))
			{
				skillAttributeBaseData.气血恢复 += list6[m];
			}
			if (list5[m].Contains("命中"))
			{
				skillAttributeBaseData.命中 += list6[m];
			}
			if (list5[m].Contains("闪避"))
			{
				skillAttributeBaseData.闪避 += list6[m];
			}
			if (list5[m].Contains("暴击"))
			{
				skillAttributeBaseData.暴击 += list6[m];
			}
			if (list5[m].Contains("免暴"))
			{
				skillAttributeBaseData.免暴 += list6[m];
			}
		}
		return skillAttributeBaseData;
	}

	public SkillAttributeBaseData GetSkillZsData(string gs, RoleAttributeData roleAttribute, int attribute)
	{
		SkillAttributeBaseData skillAttributeBaseData = new SkillAttributeBaseData();
		if (gs.Contains(","))
		{
			string[] array = gs.Split(',');
			Dictionary<int, float> skillZsNum = GetSkillZsNum(array[1], roleAttribute, attribute);
			if (skillZsNum.ContainsKey(1))
			{
				if (array[0].Contains("命中"))
				{
					skillAttributeBaseData.命中 = (int)NumTool.ToFixedFloor((float)roleAttribute.hit * skillZsNum[1]);
				}
				else if (array[0].Contains("暴击"))
				{
					skillAttributeBaseData.暴击 = (int)NumTool.ToFixedFloor((float)roleAttribute.baoJ * skillZsNum[1]);
				}
				else if (array[0].Contains("回血"))
				{
					skillAttributeBaseData.气血恢复 = (int)NumTool.ToFixedFloor((float)roleAttribute.bloodRecovery * skillZsNum[1]);
				}
				else if (array[0].Contains("闪避"))
				{
					skillAttributeBaseData.闪避 = (int)NumTool.ToFixedFloor((float)roleAttribute.dodge * skillZsNum[1]);
				}
			}
			else if (skillZsNum.ContainsKey(2))
			{
				int num = (int)NumTool.ToFixedFloor(skillZsNum[2]);
				if (array[0].Contains("命中"))
				{
					skillAttributeBaseData.命中 = num;
				}
				else if (array[0].Contains("暴击"))
				{
					skillAttributeBaseData.暴击 = num;
				}
				else if (array[0].Contains("回血"))
				{
					skillAttributeBaseData.气血恢复 = num;
				}
				else if (array[0].Contains("闪避"))
				{
					skillAttributeBaseData.闪避 = num;
				}
			}
		}
		return skillAttributeBaseData;
	}

	private Dictionary<int, float> GetSkillZsNum(string gs, RoleAttributeData roleAttribute, int attribute)
	{
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		float result = 0f;
		if (gs.Contains("+"))
		{
			gs = gs.Replace("+", ";");
			gs = gs.Replace("-", ";");
			gs = gs.Replace("*", ";");
			gs = gs.Replace("/", ";");
			string[] array = gs.Split(';');
			if (array.Length >= 4)
			{
				float result2 = 0f;
				float.TryParse(array[0], out result2);
				float num = 0f;
				if (array[1].Contains("武力"))
				{
					num = roleAttribute.attributeWl;
				}
				else if (array[1].Contains("筋骨"))
				{
					num = roleAttribute.attributeJg;
				}
				else if (array[1].Contains("身法"))
				{
					num = roleAttribute.attributeSf;
				}
				else if (array[1].Contains("内息"))
				{
					num = roleAttribute.attributeNx;
				}
				else if (array[1].Contains("悟性"))
				{
					num = roleAttribute.attributeNx;
				}
				float result3 = 0f;
				float.TryParse(array[2], out result3);
				float num2 = ((attribute == 0) ? 1 : attribute);
				result = result2 + num * result3 / num2;
			}
			dictionary[2] = result;
		}
		else
		{
			float.TryParse(gs, out result);
			dictionary[1] = result;
		}
		return dictionary;
	}

	public AttributeBaseData GetNpcXwData(NPCData npcData)
	{
		AttributeBaseData attributeBaseData = new AttributeBaseData();
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		Dictionary<int, AcupointData> acupointDataDic = Singleton<GDataManager>.Instance.m_acupointDataDic;
		Dictionary<int, AuxiliaryData> auxiliaryDataDic = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		if (npcData.acupointDataShunList == null)
		{
			npcData.acupointDataShunList = new Dictionary<int, int>();
		}
		if (npcData.acupointDataList == null)
		{
			npcData.acupointDataList = new List<int>();
		}
		if (npcData.m_auxiliaryState == null)
		{
			npcData.m_auxiliaryState = new Dictionary<int, bool>();
		}
		foreach (int key2 in collateralsDataDic.Keys)
		{
			string[] array = collateralsDataDic[key2].acupointId.Split(";");
			bool flag = true;
			for (int i = 0; i < array.Length; i++)
			{
				int key = int.Parse(array[i]);
				if (!npcData.acupointDataShunList.ContainsKey(key))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				SetAttributeBase(attributeBaseData, collateralsDataDic[key2].tip);
			}
		}
		foreach (int acupointData in npcData.acupointDataList)
		{
			if (acupointDataDic.ContainsKey(acupointData))
			{
				SetAttributeBase(attributeBaseData, acupointDataDic[acupointData].tip1);
			}
		}
		foreach (int key3 in npcData.m_auxiliaryState.Keys)
		{
			if (auxiliaryDataDic.ContainsKey(key3))
			{
				SetAttributeBase(attributeBaseData, auxiliaryDataDic[key3].tip);
			}
		}
		return attributeBaseData;
	}

	public AttributeBaseData GetNpcTfData(PlayerData player)
	{
		AttributeBaseData attributeBaseData = new AttributeBaseData();
		Dictionary<int, InbornData> inbornDataDic = Singleton<GDataManager>.Instance.m_inbornDataDic;
		List<int> myTfList = player.m_myTfList;
		List<int> list = new List<int>();
		foreach (int item in myTfList)
		{
			if (list.Contains(item) || !inbornDataDic.ContainsKey(item))
			{
				continue;
			}
			if (inbornDataDic[item].type > 0)
			{
				if (Singleton<PlayerDataManager>.Instance.IsCanUpByConditions(inbornDataDic[item].type, inbornDataDic[item].typeNum))
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (int item2 in list)
		{
			if (inbornDataDic[item2].qxsx != 0f)
			{
				attributeBaseData.qx += (int)(inbornDataDic[item2].qxsx * (float)player.roleAttribute.blood);
			}
			if (inbornDataDic[item2].qxhf != 0f)
			{
				attributeBaseData.bloodRecovery += (int)(inbornDataDic[item2].qxhf * (float)player.roleAttribute.bloodRecovery);
			}
			if (inbornDataDic[item2].wgfy != 0f)
			{
				attributeBaseData.fy += (int)(inbornDataDic[item2].wgfy * (float)player.roleAttribute.defensive);
			}
			if (inbornDataDic[item2].ngfy != 0f)
			{
				attributeBaseData.fyNei += (int)(inbornDataDic[item2].ngfy * (float)player.roleAttribute.defensiveNei);
			}
			if (inbornDataDic[item2].wg != 0f)
			{
				attributeBaseData.gj += (int)(inbornDataDic[item2].wg * (float)player.roleAttribute.attack);
			}
			if (inbornDataDic[item2].ng != 0f)
			{
				attributeBaseData.gjNei += (int)(inbornDataDic[item2].ng * (float)player.roleAttribute.attackNei);
			}
			if (inbornDataDic[item2].bj != 0f)
			{
				attributeBaseData.bj += (int)Mathf.Round(inbornDataDic[item2].bj * 100f);
			}
			if (inbornDataDic[item2].mb != 0f)
			{
				attributeBaseData.mb += (int)Mathf.Round(inbornDataDic[item2].mb * 100f);
			}
			if (inbornDataDic[item2].bjsh != 0f)
			{
				attributeBaseData.mBaoShang += inbornDataDic[item2].bjsh * 100f;
			}
			if (inbornDataDic[item2].bjjm != 0f)
			{
				attributeBaseData.mJianBao += inbornDataDic[item2].bjjm * 100f;
			}
			if (inbornDataDic[item2].tlsx != 0f)
			{
				attributeBaseData.strength += (int)(inbornDataDic[item2].tlsx * (float)player.roleAttribute.strength);
			}
			if (inbornDataDic[item2].xx != 0f)
			{
				attributeBaseData.xiXue += (int)Mathf.Round(inbornDataDic[item2].xx * 100f);
			}
			if (inbornDataDic[item2].fs != 0f)
			{
				attributeBaseData.fanShang += (int)Mathf.Round(inbornDataDic[item2].fs * 100f);
			}
			if (inbornDataDic[item2].nj != 0f)
			{
				attributeBaseData.njgrowth += (int)Mathf.Round(inbornDataDic[item2].nj * 100f);
			}
			if (inbornDataDic[item2].sd != 0f)
			{
				attributeBaseData.yd += (int)inbornDataDic[item2].sd;
			}
			if (inbornDataDic[item2].wl != 0f)
			{
				attributeBaseData.attributeWl += (int)(inbornDataDic[item2].wl * (float)player.roleAttribute.attributeWl);
			}
			if (inbornDataDic[item2].nx != 0f)
			{
				attributeBaseData.attributeNx += (int)(inbornDataDic[item2].nx * (float)player.roleAttribute.attributeNx);
			}
			if (inbornDataDic[item2].sf != 0f)
			{
				attributeBaseData.attributeSf += (int)(inbornDataDic[item2].sf * (float)player.roleAttribute.attributeSf);
			}
			if (inbornDataDic[item2].jg != 0f)
			{
				attributeBaseData.attributeJg += (int)(inbornDataDic[item2].jg * (float)player.roleAttribute.attributeJg);
			}
			if (inbornDataDic[item2].wx != 0f)
			{
				attributeBaseData.attributeWx += (int)(inbornDataDic[item2].wx * (float)player.roleAttribute.attributeWx);
			}
			if (inbornDataDic[item2].wlInt != 0)
			{
				attributeBaseData.attributeWl += inbornDataDic[item2].wlInt;
			}
			if (inbornDataDic[item2].nxInt != 0)
			{
				attributeBaseData.attributeNx += inbornDataDic[item2].nxInt;
			}
			if (inbornDataDic[item2].sfInt != 0)
			{
				attributeBaseData.attributeSf += inbornDataDic[item2].sfInt;
			}
			if (inbornDataDic[item2].jgInt != 0)
			{
				attributeBaseData.attributeJg += inbornDataDic[item2].jgInt;
			}
			if (inbornDataDic[item2].wxInt != 0)
			{
				attributeBaseData.attributeWx += inbornDataDic[item2].wxInt;
			}
			if (inbornDataDic[item2].sdPtc != 0f)
			{
				attributeBaseData.yd += (int)(inbornDataDic[item2].sdPtc * (float)player.roleAttribute.move);
			}
			if (inbornDataDic[item2].xwjc != 0f)
			{
				player.m_xiuWeiOther = inbornDataDic[item2].xwjc;
			}
			if (inbornDataDic[item2].zqsxInt != 0)
			{
				attributeBaseData.zhenQSx += inbornDataDic[item2].zqsxInt;
			}
			if (inbornDataDic[item2].tlhf != 0f)
			{
				attributeBaseData.strengthRecovery += (int)(inbornDataDic[item2].tlhf * (float)player.roleAttribute.strengthRecovery);
			}
		}
		return attributeBaseData;
	}

	public AttributeBaseData GetNpcTzData(NPCData nPCData)
	{
		AttributeBaseData attributeBaseData = new AttributeBaseData();
		Dictionary<int, CharacteristicData> characteristicDataDic = Singleton<GDataManager>.Instance.m_characteristicDataDic;
		List<int> characteristicNew = nPCData.characteristicNew;
		List<int> list = new List<int>();
		foreach (int item in characteristicNew)
		{
			if (list.Contains(item) || !characteristicDataDic.ContainsKey(item))
			{
				continue;
			}
			if (characteristicDataDic[item].type > 0)
			{
				if (Singleton<PlayerDataManager>.Instance.IsCanUpByConditions(characteristicDataDic[item].type, characteristicDataDic[item].typeNum))
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		nPCData.wqzyOther = new Dictionary<int, int>();
		foreach (int item2 in list)
		{
			if (characteristicDataDic[item2].qxsx != 0f)
			{
				attributeBaseData.qx += (int)(characteristicDataDic[item2].qxsx * (float)nPCData.roleAttribute.blood);
			}
			if (characteristicDataDic[item2].qxhf != 0f)
			{
				attributeBaseData.bloodRecovery += (int)(characteristicDataDic[item2].qxhf * (float)nPCData.roleAttribute.bloodRecovery);
			}
			if (characteristicDataDic[item2].wgfy != 0f)
			{
				attributeBaseData.fy += (int)(characteristicDataDic[item2].wgfy * (float)nPCData.roleAttribute.defensive);
			}
			if (characteristicDataDic[item2].ngfy != 0f)
			{
				attributeBaseData.fyNei += (int)(characteristicDataDic[item2].ngfy * (float)nPCData.roleAttribute.defensiveNei);
			}
			if (characteristicDataDic[item2].wg != 0f)
			{
				attributeBaseData.gj += (int)(characteristicDataDic[item2].wg * (float)nPCData.roleAttribute.attack);
			}
			if (characteristicDataDic[item2].ng != 0f)
			{
				attributeBaseData.gjNei += (int)(characteristicDataDic[item2].ng * (float)nPCData.roleAttribute.attackNei);
			}
			if (characteristicDataDic[item2].bj != 0f)
			{
				attributeBaseData.bj += (int)Mathf.Round(characteristicDataDic[item2].bj * 100f);
			}
			if (characteristicDataDic[item2].mb != 0f)
			{
				attributeBaseData.mb += (int)Mathf.Round(characteristicDataDic[item2].mb * 100f);
			}
			if (characteristicDataDic[item2].bjsh != 0f)
			{
				attributeBaseData.mBaoShang += characteristicDataDic[item2].bjsh * 100f;
			}
			if (characteristicDataDic[item2].bjjm != 0f)
			{
				attributeBaseData.mJianBao += characteristicDataDic[item2].bjjm * 100f;
			}
			if (characteristicDataDic[item2].tlsx != 0f)
			{
				attributeBaseData.strength += (int)(characteristicDataDic[item2].tlsx * (float)nPCData.roleAttribute.strength);
			}
			if (characteristicDataDic[item2].xx != 0f)
			{
				attributeBaseData.xiXue += (int)Mathf.Round(characteristicDataDic[item2].xx * 100f);
			}
			if (characteristicDataDic[item2].fs != 0f)
			{
				attributeBaseData.fanShang += (int)Mathf.Round(characteristicDataDic[item2].fs * 100f);
			}
			if (characteristicDataDic[item2].nj != 0f)
			{
				attributeBaseData.njgrowth += (int)Mathf.Round(characteristicDataDic[item2].nj * 100f);
			}
			if (characteristicDataDic[item2].sd != 0f)
			{
				attributeBaseData.yd += (int)characteristicDataDic[item2].sd;
			}
			if (characteristicDataDic[item2].wl != 0f)
			{
				attributeBaseData.attributeWl += (int)(characteristicDataDic[item2].wl * (float)nPCData.roleAttribute.attributeWl);
			}
			if (characteristicDataDic[item2].nx != 0f)
			{
				attributeBaseData.attributeNx += (int)(characteristicDataDic[item2].nx * (float)nPCData.roleAttribute.attributeNx);
			}
			if (characteristicDataDic[item2].sf != 0f)
			{
				attributeBaseData.attributeSf += (int)(characteristicDataDic[item2].sf * (float)nPCData.roleAttribute.attributeSf);
			}
			if (characteristicDataDic[item2].jg != 0f)
			{
				attributeBaseData.attributeJg += (int)(characteristicDataDic[item2].jg * (float)nPCData.roleAttribute.attributeJg);
			}
			if (characteristicDataDic[item2].wx != 0f)
			{
				attributeBaseData.attributeWx += (int)(characteristicDataDic[item2].wx * (float)nPCData.roleAttribute.attributeWx);
			}
			if (characteristicDataDic[item2].wlInt != 0)
			{
				attributeBaseData.attributeWl += characteristicDataDic[item2].wlInt;
			}
			if (characteristicDataDic[item2].nxInt != 0)
			{
				attributeBaseData.attributeNx += characteristicDataDic[item2].nxInt;
			}
			if (characteristicDataDic[item2].sfInt != 0)
			{
				attributeBaseData.attributeSf += characteristicDataDic[item2].sfInt;
			}
			if (characteristicDataDic[item2].jgInt != 0)
			{
				attributeBaseData.attributeJg += characteristicDataDic[item2].jgInt;
			}
			if (characteristicDataDic[item2].wxInt != 0)
			{
				attributeBaseData.attributeWx += characteristicDataDic[item2].wxInt;
			}
			if (characteristicDataDic[item2].sdPtc != 0f)
			{
				attributeBaseData.yd += (int)(characteristicDataDic[item2].sdPtc * (float)nPCData.roleAttribute.move);
			}
			if (characteristicDataDic[item2].tlhf != 0f)
			{
				attributeBaseData.strengthRecovery += (int)(characteristicDataDic[item2].tlhf * (float)nPCData.roleAttribute.strengthRecovery);
			}
			if (characteristicDataDic[item2].zs != 0f)
			{
				attributeBaseData.MianShang += characteristicDataDic[item2].zs;
			}
			if (!StringTool.IsNoNullOrEmptyOrZero(characteristicDataDic[item2].zyjc))
			{
				continue;
			}
			foreach (string item3 in characteristicDataDic[item2].zyjc.ToStringList_1())
			{
				List<string> list2 = item3.ToStringList();
				if (list2.Count >= 2)
				{
					int.TryParse(list2[0], out var result);
					float.TryParse(list2[1], out var result2);
					if (nPCData.wqzy.ContainsKey(result))
					{
						nPCData.wqzyOther[result] = (int)((float)nPCData.wqzy[result] * result2);
					}
				}
			}
		}
		return attributeBaseData;
	}

	public AttributeBaseData GetNpcMiJuanData(Dictionary<int, Dictionary<int, int>> sanCaiList, NPCData nPCData = null)
	{
		AttributeBaseData attributeBaseData = new AttributeBaseData();
		if (sanCaiList == null || sanCaiList.Count == 0)
		{
			return attributeBaseData;
		}
		Dictionary<int, MiJuanDataShuXing> miJuanCaoDataShuXingDic = Singleton<GDataManager>.Instance.m_miJuanCaoDataShuXingDic;
		List<int> list = new List<int>();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		foreach (KeyValuePair<int, Dictionary<int, int>> sanCai in sanCaiList)
		{
			foreach (KeyValuePair<int, int> item in sanCai.Value)
			{
				if (list.Contains(item.Value) || !miJuanCaoDataShuXingDic.ContainsKey(item.Value))
				{
					continue;
				}
				if (miJuanCaoDataShuXingDic[item.Value].type > 0)
				{
					if (Singleton<PlayerDataManager>.Instance.IsCanUpByConditions(miJuanCaoDataShuXingDic[item.Value].type, miJuanCaoDataShuXingDic[item.Value].typeNum, nPCData))
					{
						list.Add(item.Value);
					}
				}
				else
				{
					list.Add(item.Value);
				}
			}
		}
		if (nPCData == null)
		{
			foreach (int item2 in list)
			{
				if (miJuanCaoDataShuXingDic[item2].qxsx != 0f)
				{
					attributeBaseData.qx += (int)(miJuanCaoDataShuXingDic[item2].qxsx * (float)playerData.roleAttribute.blood);
				}
				if (miJuanCaoDataShuXingDic[item2].qxhf != 0f)
				{
					attributeBaseData.bloodRecovery += (int)(miJuanCaoDataShuXingDic[item2].qxhf * (float)playerData.roleAttribute.bloodRecovery);
				}
				if (miJuanCaoDataShuXingDic[item2].wgfy != 0f)
				{
					attributeBaseData.fy += (int)(miJuanCaoDataShuXingDic[item2].wgfy * (float)playerData.roleAttribute.defensive);
				}
				if (miJuanCaoDataShuXingDic[item2].ngfy != 0f)
				{
					attributeBaseData.fyNei += (int)(miJuanCaoDataShuXingDic[item2].ngfy * (float)playerData.roleAttribute.defensiveNei);
				}
				if (miJuanCaoDataShuXingDic[item2].wg != 0f)
				{
					attributeBaseData.gj += (int)(miJuanCaoDataShuXingDic[item2].wg * (float)playerData.roleAttribute.attack);
				}
				if (miJuanCaoDataShuXingDic[item2].ng != 0f)
				{
					attributeBaseData.gjNei += (int)(miJuanCaoDataShuXingDic[item2].ng * (float)playerData.roleAttribute.attackNei);
				}
				if (miJuanCaoDataShuXingDic[item2].bj != 0f)
				{
					attributeBaseData.bj += (int)Mathf.Round(miJuanCaoDataShuXingDic[item2].bj * 100f);
				}
				if (miJuanCaoDataShuXingDic[item2].mb != 0f)
				{
					attributeBaseData.mb += (int)Mathf.Round(miJuanCaoDataShuXingDic[item2].mb * 100f);
				}
				if (miJuanCaoDataShuXingDic[item2].bjsh != 0f)
				{
					attributeBaseData.mBaoShang += miJuanCaoDataShuXingDic[item2].bjsh * 100f;
				}
				if (miJuanCaoDataShuXingDic[item2].bjjm != 0f)
				{
					attributeBaseData.mJianBao += miJuanCaoDataShuXingDic[item2].bjjm * 100f;
				}
				if (miJuanCaoDataShuXingDic[item2].tlsx != 0f)
				{
					attributeBaseData.strength += (int)(miJuanCaoDataShuXingDic[item2].tlsx * (float)playerData.roleAttribute.strength);
				}
				if (miJuanCaoDataShuXingDic[item2].xx != 0f)
				{
					attributeBaseData.xiXue += (int)Mathf.Round(miJuanCaoDataShuXingDic[item2].xx * 100f);
				}
				if (miJuanCaoDataShuXingDic[item2].fs != 0f)
				{
					attributeBaseData.fanShang += (int)Mathf.Round(miJuanCaoDataShuXingDic[item2].fs * 100f);
				}
				if (miJuanCaoDataShuXingDic[item2].nj != 0f)
				{
					attributeBaseData.njgrowth += (int)Mathf.Round(miJuanCaoDataShuXingDic[item2].nj * 100f);
				}
				if (miJuanCaoDataShuXingDic[item2].sd != 0f)
				{
					attributeBaseData.yd += (int)miJuanCaoDataShuXingDic[item2].sd;
				}
				if (miJuanCaoDataShuXingDic[item2].wl != 0f)
				{
					attributeBaseData.attributeWl += (int)(miJuanCaoDataShuXingDic[item2].wl * (float)playerData.roleAttribute.attributeWl);
				}
				if (miJuanCaoDataShuXingDic[item2].nx != 0f)
				{
					attributeBaseData.attributeNx += (int)(miJuanCaoDataShuXingDic[item2].nx * (float)playerData.roleAttribute.attributeNx);
				}
				if (miJuanCaoDataShuXingDic[item2].sf != 0f)
				{
					attributeBaseData.attributeSf += (int)(miJuanCaoDataShuXingDic[item2].sf * (float)playerData.roleAttribute.attributeSf);
				}
				if (miJuanCaoDataShuXingDic[item2].jg != 0f)
				{
					attributeBaseData.attributeJg += (int)(miJuanCaoDataShuXingDic[item2].jg * (float)playerData.roleAttribute.attributeJg);
				}
				if (miJuanCaoDataShuXingDic[item2].wx != 0f)
				{
					attributeBaseData.attributeWx += (int)(miJuanCaoDataShuXingDic[item2].wx * (float)playerData.roleAttribute.attributeWx);
				}
				if (miJuanCaoDataShuXingDic[item2].xwjc != 0f)
				{
					playerData.m_xiuWeiOther = miJuanCaoDataShuXingDic[item2].xwjc;
				}
				if (miJuanCaoDataShuXingDic[item2].tlhf != 0f)
				{
					attributeBaseData.strengthRecovery += (int)(miJuanCaoDataShuXingDic[item2].tlhf * (float)playerData.roleAttribute.strengthRecovery);
				}
			}
		}
		else
		{
			foreach (int item3 in list)
			{
				if (miJuanCaoDataShuXingDic[item3].qxsx != 0f)
				{
					attributeBaseData.qx += (int)(miJuanCaoDataShuXingDic[item3].qxsx * (float)nPCData.roleAttribute.blood);
				}
				if (miJuanCaoDataShuXingDic[item3].qxhf != 0f)
				{
					attributeBaseData.bloodRecovery += (int)(miJuanCaoDataShuXingDic[item3].qxhf * (float)nPCData.roleAttribute.bloodRecovery);
				}
				if (miJuanCaoDataShuXingDic[item3].wgfy != 0f)
				{
					attributeBaseData.fy += (int)(miJuanCaoDataShuXingDic[item3].wgfy * (float)nPCData.roleAttribute.defensive);
				}
				if (miJuanCaoDataShuXingDic[item3].ngfy != 0f)
				{
					attributeBaseData.fyNei += (int)(miJuanCaoDataShuXingDic[item3].ngfy * (float)nPCData.roleAttribute.defensiveNei);
				}
				if (miJuanCaoDataShuXingDic[item3].wg != 0f)
				{
					attributeBaseData.gj += (int)(miJuanCaoDataShuXingDic[item3].wg * (float)nPCData.roleAttribute.attack);
				}
				if (miJuanCaoDataShuXingDic[item3].ng != 0f)
				{
					attributeBaseData.gjNei += (int)(miJuanCaoDataShuXingDic[item3].ng * (float)nPCData.roleAttribute.attackNei);
				}
				if (miJuanCaoDataShuXingDic[item3].bj != 0f)
				{
					attributeBaseData.bj += (int)(miJuanCaoDataShuXingDic[item3].bj * 100f);
				}
				if (miJuanCaoDataShuXingDic[item3].mb != 0f)
				{
					attributeBaseData.mb += (int)(miJuanCaoDataShuXingDic[item3].mb * 100f);
				}
				if (miJuanCaoDataShuXingDic[item3].bjsh != 0f)
				{
					attributeBaseData.mBaoShang += miJuanCaoDataShuXingDic[item3].bjsh * 100f;
				}
				if (miJuanCaoDataShuXingDic[item3].bjjm != 0f)
				{
					attributeBaseData.mJianBao += miJuanCaoDataShuXingDic[item3].bjjm * 100f;
				}
				if (miJuanCaoDataShuXingDic[item3].tlsx != 0f)
				{
					attributeBaseData.strength += (int)(miJuanCaoDataShuXingDic[item3].tlsx * (float)nPCData.roleAttribute.strength);
				}
				if (miJuanCaoDataShuXingDic[item3].xx != 0f)
				{
					attributeBaseData.xiXue += (int)(miJuanCaoDataShuXingDic[item3].xx * 100f);
				}
				if (miJuanCaoDataShuXingDic[item3].fs != 0f)
				{
					attributeBaseData.fanShang += (int)(miJuanCaoDataShuXingDic[item3].fs * 100f);
				}
				if (miJuanCaoDataShuXingDic[item3].nj != 0f)
				{
					attributeBaseData.njgrowth += (int)(miJuanCaoDataShuXingDic[item3].nj * 100f);
				}
				if (miJuanCaoDataShuXingDic[item3].sd != 0f)
				{
					attributeBaseData.yd += (int)miJuanCaoDataShuXingDic[item3].sd;
				}
				if (miJuanCaoDataShuXingDic[item3].wl != 0f)
				{
					attributeBaseData.attributeWl += (int)(miJuanCaoDataShuXingDic[item3].wl * (float)nPCData.roleAttribute.attributeWl);
				}
				if (miJuanCaoDataShuXingDic[item3].nx != 0f)
				{
					attributeBaseData.attributeNx += (int)(miJuanCaoDataShuXingDic[item3].nx * (float)nPCData.roleAttribute.attributeNx);
				}
				if (miJuanCaoDataShuXingDic[item3].sf != 0f)
				{
					attributeBaseData.attributeSf += (int)(miJuanCaoDataShuXingDic[item3].sf * (float)nPCData.roleAttribute.attributeSf);
				}
				if (miJuanCaoDataShuXingDic[item3].jg != 0f)
				{
					attributeBaseData.attributeJg += (int)(miJuanCaoDataShuXingDic[item3].jg * (float)nPCData.roleAttribute.attributeJg);
				}
				if (miJuanCaoDataShuXingDic[item3].wx != 0f)
				{
					attributeBaseData.attributeWx += (int)(miJuanCaoDataShuXingDic[item3].wx * (float)nPCData.roleAttribute.attributeWx);
				}
				if (miJuanCaoDataShuXingDic[item3].tlhf != 0f)
				{
					attributeBaseData.strengthRecovery += (int)(miJuanCaoDataShuXingDic[item3].tlhf * (float)nPCData.roleAttribute.strengthRecovery);
				}
			}
		}
		return attributeBaseData;
	}

	public void SetAttributeBfbBase(AttributeBaseData data, string tip, PlayerData player)
	{
		List<string> list = new List<string>();
		list = list.GetNumList(tip, ';');
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < m_attributeTipName.Length; j++)
			{
				if (!list[i].Contains(m_attributeTipName[j]))
				{
					continue;
				}
				string[] array = list[i].Split(",");
				if (array.Length > 1)
				{
					switch (j)
					{
					case 0:
						data.attributeWl += (int)(array[1].ToFloat() * (float)player.roleAttribute.attributeWl);
						break;
					case 1:
						data.attributeJg += (int)(array[1].ToFloat() * (float)player.roleAttribute.attributeJg);
						break;
					case 2:
						data.attributeSf += (int)(array[1].ToFloat() * (float)player.roleAttribute.attributeSf);
						break;
					case 3:
						data.attributeNx += (int)(array[1].ToFloat() * (float)player.roleAttribute.attributeNx);
						break;
					case 4:
						data.attributeWx += (int)(array[1].ToFloat() * (float)player.roleAttribute.attributeWx);
						break;
					case 5:
						data.gj += (int)(array[1].ToFloat() * (float)player.roleAttribute.attack);
						break;
					case 11:
						data.qx += (int)(array[1].ToFloat() * (float)player.roleAttribute.blood);
						break;
					case 7:
						data.fy += (int)(array[1].ToFloat() * (float)player.roleAttribute.defensive);
						break;
					case 8:
						data.mz += (int)(array[1].ToFloat() * (float)player.roleAttribute.hit);
						break;
					case 9:
						data.sb += (int)(array[1].ToFloat() * (float)player.roleAttribute.dodge);
						break;
					case 10:
						data.move += (int)(array[1].ToFloat() * (float)player.roleAttribute.move);
						break;
					case 6:
						data.bloodRecovery += (int)(array[1].ToFloat() * (float)player.roleAttribute.bloodRecovery);
						break;
					case 12:
						data.njgrowth += (int)(array[1].ToFloat() * 100f);
						break;
					case 15:
						data.bj += (int)(array[1].ToFloat() * 100f);
						break;
					case 14:
						data.mb += (int)(array[1].ToFloat() * 100f);
						break;
					case 13:
						data.mBaoShang += (int)(array[1].ToFloat() * 100f);
						break;
					case 16:
						data.mJianBao += (int)(array[1].ToFloat() * 100f);
						break;
					case 17:
						data.zhenQSx += (int)(array[1].ToFloat() * (float)player.roleAttribute.zhenQSx);
						break;
					case 18:
						data.zhenQ += (int)(array[1].ToFloat() * (float)player.roleAttribute.zhenQ);
						break;
					case 19:
						data.strength += (int)(array[1].ToFloat() * (float)player.roleAttribute.strength);
						break;
					case 20:
						data.xiXue += (int)(array[1].ToFloat() * 100f);
						break;
					case 21:
						data.fanShang += (int)(array[1].ToFloat() * 100f);
						break;
					case 22:
						data.MianShang += array[1].ToFloat();
						break;
					case 23:
						data.PoJia += array[1].ToFloat();
						break;
					case 24:
						data.gj += (int)(array[1].ToFloat() * (float)player.roleAttribute.attack);
						break;
					case 25:
						data.gjNei += (int)(array[1].ToFloat() * (float)player.roleAttribute.attackNei);
						break;
					case 26:
						data.fy += (int)(array[1].ToFloat() * (float)player.roleAttribute.defensive);
						break;
					case 27:
						data.fyNei += (int)(array[1].ToFloat() * (float)player.roleAttribute.defensiveNei);
						break;
					}
				}
				break;
			}
		}
	}

	public void SetRoleAttributeLv(NPCData npcData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		int id = npcData?.attribute ?? playerData.attribute;
		if (npcData == null)
		{
			playerData.attribute++;
			EventSystem.Fire(EventName.OnChengJiu, (ChengJiuType)playerData.attribute);
		}
		else
		{
			npcData.attribute++;
		}
		int attribute = GetJingjieData(id).attribute;
		int id2 = npcData?.attribute ?? playerData.attribute;
		int attribute2 = GetJingjieData(id2).attribute;
		if (npcData == null)
		{
			playerData.surplusAttributeNum += attribute2 - attribute;
		}
		else
		{
			npcData.surplusAttributeNum += attribute2 - attribute;
		}
		int energy = GetJingjieData(id).energy;
		int energy2 = GetJingjieData(id2).energy;
		if (npcData == null)
		{
			playerData.SP += energy2 - energy;
		}
		else
		{
			npcData.SetSP(energy2 - energy);
		}
		if (npcData == null)
		{
			GamePlaySingleton<WorldEvolutionManager>.Instance.GoSetAllJqNpcData();
		}
		EventSystem.Fire(EventName.UpDataJingLi);
		IJiaoQingable arg;
		if (npcData != null)
		{
			IJiaoQingable jiaoQingable = npcData;
			arg = jiaoQingable;
		}
		else
		{
			IJiaoQingable jiaoQingable = playerData;
			arg = jiaoQingable;
		}
		EventSystem.Fire(EventName.OnAttributeLvUp, arg);
	}

	public int GetRoleAttributeLv(int lv)
	{
		int attribute = Singleton<GDataManager>.Instance.playerData.attribute;
		int attribute2 = GetJingjieData(attribute).attribute;
		return GetJingjieData(attribute + lv).attribute - attribute2;
	}

	public TipsData GetTipsDes(TipsStyle style)
	{
		Dictionary<int, TipsData> tipsDataDic = Singleton<GDataManager>.Instance.m_tipsDataDic;
		if (tipsDataDic.ContainsKey((int)style))
		{
			return tipsDataDic[(int)style];
		}
		return null;
	}

	public string GetTipsDesNum(int num)
	{
		Dictionary<int, TipsData> tipsDataDic = Singleton<GDataManager>.Instance.m_tipsDataDic;
		if (tipsDataDic.ContainsKey(num))
		{
			return tipsDataDic[num].name;
		}
		return null;
	}

	public CjTaskData GetCjTaskIsOver(int id)
	{
		CjTaskData cjTaskData = new CjTaskData();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, GetCjTaskData> getCjTaskDataDic = Singleton<GDataManager>.Instance.m_getCjTaskDataDic;
		if (getCjTaskDataDic.ContainsKey(id) && getCjTaskDataDic[id].type == 1)
		{
			cjTaskData.taskTip = getCjTaskDataDic[id].tip;
			cjTaskData.isOver = playerData.level >= (int)getCjTaskDataDic[id].num1;
			return cjTaskData;
		}
		return null;
	}

	public void SetCjTaskFinish(int id)
	{
		new CjTaskData();
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		Dictionary<int, GetCjTaskData> getCjTaskDataDic = Singleton<GDataManager>.Instance.m_getCjTaskDataDic;
		if (getCjTaskDataDic.ContainsKey(id) && getCjTaskDataDic[id].type == 1)
		{
			playerData.level = (int)getCjTaskDataDic[id].num1;
		}
	}

	public bool GetAcupointData(int id, NPCData npcData = null)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		List<int> list = ((npcData == null) ? playerData.acupointDataList : npcData.acupointDataList);
		if (list == null)
		{
			return false;
		}
		if (list.Contains(id))
		{
			return true;
		}
		return false;
	}

	public bool GetAcupointDataNpc(int id, NPCData data)
	{
		if (data != null && data.acupointDataList != null && data.acupointDataList.Contains(id))
		{
			return true;
		}
		return false;
	}

	public bool SetAcupointData(int id)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.acupointDataList == null)
		{
			playerData.acupointDataList = new List<int>();
			return false;
		}
		if (!playerData.acupointDataList.Contains(id))
		{
			playerData.acupointDataList.Add(id);
		}
		return true;
	}

	public bool SetAcupointShunData(int id, int num)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (playerData.acupointDataShunList == null)
		{
			playerData.acupointDataShunList = new Dictionary<int, int>();
			return false;
		}
		if (!playerData.acupointDataShunList.ContainsKey(id))
		{
			playerData.acupointDataShunList[id] = num;
		}
		return true;
	}

	public AttributeBaseData GetXwData(PlayerData playerData)
	{
		AttributeBaseData attributeBaseData = new AttributeBaseData();
		Dictionary<int, CollateralsData> collateralsDataDic = Singleton<GDataManager>.Instance.m_collateralsDataDic;
		Dictionary<int, AcupointData> acupointDataDic = Singleton<GDataManager>.Instance.m_acupointDataDic;
		Dictionary<int, AuxiliaryData> auxiliaryDataDic = Singleton<GDataManager>.Instance.m_auxiliaryDataDic;
		if (playerData.acupointDataShunList == null)
		{
			playerData.acupointDataShunList = new Dictionary<int, int>();
		}
		if (playerData.acupointDataList == null)
		{
			playerData.acupointDataList = new List<int>();
		}
		if (playerData.acupointJlDataList == null)
		{
			playerData.acupointJlDataList = new List<int>();
		}
		if (playerData.m_auxiliaryState == null)
		{
			playerData.m_auxiliaryState = new Dictionary<int, bool>();
		}
		foreach (int key in collateralsDataDic.Keys)
		{
			if (playerData.acupointJlDataList.Contains(key))
			{
				SetAttributeBase(attributeBaseData, collateralsDataDic[key].tip);
			}
		}
		foreach (int acupointData in playerData.acupointDataList)
		{
			if (acupointDataDic.ContainsKey(acupointData))
			{
				SetAttributeBase(attributeBaseData, acupointDataDic[acupointData].tip1);
			}
		}
		foreach (int key2 in playerData.m_auxiliaryState.Keys)
		{
			if (auxiliaryDataDic.ContainsKey(key2))
			{
				SetAttributeBase(attributeBaseData, auxiliaryDataDic[key2].tip);
			}
		}
		return attributeBaseData;
	}

	public void SetAttributeBase(AttributeBaseData data, string tip)
	{
		List<string> list = new List<string>();
		if (tip == null)
		{
			DeBugHelper.LogError("穴位的增加属性为空？");
			return;
		}
		list = list.GetNumList(tip, ';');
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Contains(m_attributeTipName[24]))
			{
				string[] array = list[i].Split("+");
				if (array.Length > 1)
				{
					data.gj += int.Parse(array[1]);
				}
				continue;
			}
			if (list[i].Contains(m_attributeTipName[25]))
			{
				string[] array2 = list[i].Split("+");
				if (array2.Length > 1)
				{
					data.gjNei += int.Parse(array2[1]);
				}
				continue;
			}
			if (list[i].Contains(m_attributeTipName[26]))
			{
				string[] array3 = list[i].Split("+");
				if (array3.Length > 1)
				{
					data.fy += int.Parse(array3[1]);
				}
				continue;
			}
			if (list[i].Contains(m_attributeTipName[27]))
			{
				string[] array4 = list[i].Split("+");
				if (array4.Length > 1)
				{
					data.fyNei += int.Parse(array4[1]);
				}
				continue;
			}
			for (int j = 0; j < m_attributeTipName.Length; j++)
			{
				if (!list[i].Contains(m_attributeTipName[j]))
				{
					continue;
				}
				string[] array5 = list[i].Split("+");
				if (array5.Length > 1)
				{
					switch (j)
					{
					case 0:
						data.attributeWl += int.Parse(array5[1]);
						break;
					case 1:
						data.attributeJg += int.Parse(array5[1]);
						break;
					case 2:
						data.attributeSf += int.Parse(array5[1]);
						break;
					case 3:
						data.attributeNx += int.Parse(array5[1]);
						break;
					case 4:
						data.attributeWx += int.Parse(array5[1]);
						break;
					case 5:
						data.gj += int.Parse(array5[1]);
						break;
					case 11:
						data.qx += int.Parse(array5[1]);
						break;
					case 7:
						data.fy += int.Parse(array5[1]);
						break;
					case 8:
						data.mz += int.Parse(array5[1]);
						break;
					case 9:
						data.sb += int.Parse(array5[1]);
						break;
					case 10:
						data.move += int.Parse(array5[1]);
						break;
					case 6:
						data.bloodRecovery += int.Parse(array5[1]);
						break;
					case 12:
						data.njgrowth += int.Parse(array5[1]);
						break;
					case 15:
						data.bj += int.Parse(array5[1]);
						break;
					case 14:
						data.mb += int.Parse(array5[1]);
						break;
					case 13:
						data.mBaoShang += float.Parse(array5[1]);
						break;
					case 16:
						data.mJianBao += float.Parse(array5[1]);
						break;
					case 17:
						data.zhenQSx += int.Parse(array5[1]);
						break;
					case 18:
						data.zhenQ += int.Parse(array5[1]);
						break;
					case 19:
						data.strength += int.Parse(array5[1]);
						break;
					case 20:
						data.xiXue += (int)float.Parse(array5[1]);
						break;
					case 21:
						data.fanShang += (int)float.Parse(array5[1]);
						break;
					case 22:
						data.MianShang += (int)float.Parse(array5[1]);
						break;
					case 23:
						data.PoJia += (int)float.Parse(array5[1]);
						break;
					case 24:
						data.gj += int.Parse(array5[1]);
						break;
					case 25:
						data.gjNei += int.Parse(array5[1]);
						break;
					case 26:
						data.fy += int.Parse(array5[1]);
						break;
					case 27:
						data.fyNei += int.Parse(array5[1]);
						break;
					}
				}
				break;
			}
		}
	}

	public MyEuipData GetNewEuipDataByItemId(int itemId, int Jingjie = 0, int quality = 0, int attackType = 0)
	{
		MyEuipData myEuipData = new MyEuipData();
		myEuipData.quipId = itemId;
		Jingjie = ((Jingjie == 0) ? Singleton<GDataManager>.Instance.playerData.attribute : Jingjie);
		MyEuipData euipDAttributeBaseData = GetEuipDAttributeBaseData(myEuipData, Jingjie, quality, attackType);
		myEuipData.guid = MyEuipData.GetNewGuid();
		myEuipData.quality = euipDAttributeBaseData.quality;
		myEuipData.addAtributeZhu = euipDAttributeBaseData.addAtributeZhu;
		myEuipData.addAtributeFu = euipDAttributeBaseData.addAtributeFu;
		myEuipData.addAtributeFuShow = euipDAttributeBaseData.addAtributeFuShow;
		myEuipData.zhuShuXingType = euipDAttributeBaseData.zhuShuXingType;
		return myEuipData;
	}

	public int RanomEuipDataQuality(GEquipData data, int minQuality = 1)
	{
		if (data == null || string.IsNullOrEmpty(data.随机品质))
		{
			return 1;
		}
		int result = 1;
		if (data.随机品质.Contains(";"))
		{
			List<int> list = data.随机品质.ToIntList_1();
			if (list.Count > 0)
			{
				result = list[Random.Range(0, list.Count)];
			}
			if (result <= minQuality)
			{
				result = minQuality;
			}
		}
		else
		{
			int.TryParse(data.随机品质, out result);
			if (result == 0)
			{
				result = 1;
			}
		}
		return result;
	}

	public MyEuipData GetEuipDAttributeBaseData(MyEuipData data, int myJingJie, int quality = 0, int attackType = 0)
	{
		MyEuipData myEuipData = new MyEuipData();
		GEquipData gEquipData = Singleton<GDataManager>.Instance.GetGEquipData(data.quipId);
		if (gEquipData == null)
		{
			Debug.LogError("找不到装备:" + myEuipData.quipId);
			return myEuipData;
		}
		myJingJie = gEquipData.等级限制;
		Dictionary<int, LibraryAttributeGl> listLibraryAttributeGl = Singleton<GDataManager>.Instance.listLibraryAttributeGl;
		Dictionary<int, ZbFjShuXingData> dicZbFjShuXingData = Singleton<GDataManager>.Instance.dicZbFjShuXingData;
		ZbFjShuXingData zbFjShuXingData = null;
		if (dicZbFjShuXingData.ContainsKey(myJingJie))
		{
			zbFjShuXingData = dicZbFjShuXingData[myJingJie];
		}
		if (quality == 0)
		{
			if (string.IsNullOrEmpty(gEquipData.随机品质))
			{
				myEuipData.quality = 1;
			}
			else
			{
				List<int> list = gEquipData.随机品质.ToIntList(';');
				if (list.Count == 1)
				{
					myEuipData.quality = list[0];
				}
				else
				{
					int num = list[0];
					int num2 = list[list.Count - 1];
					int num3 = (((Singleton<GDataManager>.Instance.playerData != null) ? Singleton<GDataManager>.Instance.playerData.gameLv : 0) + 1) * 10;
					int num4 = num3 + num;
					int num5 = num3 + num2;
					LibraryAttributeGl libraryAttributeGl = listLibraryAttributeGl[num4];
					int num6 = Random.Range(maxExclusive: listLibraryAttributeGl[num5].sjGlMax, minInclusive: libraryAttributeGl.sjGl);
					for (int i = num4; i <= num5; i++)
					{
						LibraryAttributeGl libraryAttributeGl2 = listLibraryAttributeGl[i];
						if (num6 >= libraryAttributeGl2.sjGl && num6 < libraryAttributeGl2.sjGlMax)
						{
							myEuipData.quality = i - num3;
							break;
						}
					}
				}
			}
		}
		else
		{
			myEuipData.quality = quality;
		}
		if (gEquipData.主属性生成概率 == -1)
		{
			if (gEquipData.主属性.Contains("攻击力") || gEquipData.主属性.Contains("防御"))
			{
				DeBugHelper.LogError($"有攻击力或者防御，为什么不分内外攻呢，物品id={gEquipData.id}");
			}
		}
		else if (!gEquipData.主属性.Contains("攻击力") && !gEquipData.主属性.Contains("防御"))
		{
			DeBugHelper.LogError($"分内外攻，为什么没有有攻击力或者防御属性呢，物品id={gEquipData.id}");
		}
		else if (attackType > 0)
		{
			myEuipData.zhuShuXingType = ((attackType == 1) ? 1 : 2);
		}
		else
		{
			int num7 = Random.Range(0, 100);
			myEuipData.zhuShuXingType = ((num7 <= gEquipData.主属性生成概率) ? 1 : 2);
		}
		List<string> list2 = new List<string>();
		list2 = list2.GetNumList(gEquipData.主属性, ';');
		myEuipData.addAtributeZhu = new Dictionary<QuipAttributeBaseDataType, int>();
		for (int j = 0; j < list2.Count; j++)
		{
			List<string> list3 = new List<string>();
			list3 = list3.GetNumList(list2[j], '+');
			if (list3.Count >= 2)
			{
				int result = 0;
				int.TryParse(list3[1], out result);
				if (list3[0].Contains("武力"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.武力] = result;
				}
				else if (list3[0].Contains("筋骨"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.筋骨] = result;
				}
				else if (list3[0].Contains("身法"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.身法] = result;
				}
				else if (list3[0].Contains("内息"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内息] = result;
				}
				else if (list3[0].Contains("悟性"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.悟性] = result;
				}
				else if (list3[0].Contains("攻击力"))
				{
					int num8 = 0;
					num8 = ((myEuipData.zhuShuXingType != 1) ? ((int)((float)result * (1f - gEquipData.属性占比))) : ((int)((float)result * gEquipData.属性占比)));
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功攻击] = num8;
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功攻击] = result - num8;
				}
				else if (list3[0].Contains("防御"))
				{
					int num9 = 0;
					num9 = ((myEuipData.zhuShuXingType != 1) ? ((int)((float)result * (1f - gEquipData.属性占比))) : ((int)((float)result * gEquipData.属性占比)));
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功防御] = num9;
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功防御] = result - num9;
				}
				else if (list3[0].Contains("气血回复"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.气血恢复] = result;
				}
				else if (list3[0].Contains("气血"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.气血] = result;
				}
				else if (list3[0].Contains("命中"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.命中] = result;
				}
				else if (list3[0].Contains("闪避"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.闪避] = result;
				}
				else if (list3[0].Contains("暴击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.暴击] = result;
				}
				else if (list3[0].Contains("免暴"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.免暴] = result;
				}
				else if (list3[0].Contains("体力回复"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.体力恢复] = result;
				}
				else if (list3[0].Contains("内劲增长"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内劲增长] = result;
				}
				else if (list3[0].Contains("速度"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.移动] = result;
				}
				else if (list3[0].Contains("吸血"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.吸血] = result;
				}
				else if (list3[0].Contains("反伤"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.反伤] = result;
				}
				else if (list3[0].Contains("外功攻击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功攻击] = result;
				}
				else if (list3[0].Contains("外功防御"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.外功防御] = result;
				}
				else if (list3[0].Contains("内功攻击"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功攻击] = result;
				}
				else if (list3[0].Contains("内功防御"))
				{
					myEuipData.addAtributeZhu[QuipAttributeBaseDataType.内功防御] = result;
				}
			}
		}
		if (StringTool.IsNoNullOrEmptyOrZero(gEquipData.GuidSx))
		{
			myEuipData.addAtributeFu = new Dictionary<QuipAttributeBaseDataType, int>();
			myEuipData.addAtributeFuShow = new Dictionary<QuipAttributeBaseDataType, string>();
			{
				foreach (var item2 in gEquipData.GetListAttributeWy())
				{
					int item = item2.Item2;
					QuipAttributeBaseDataType key = QuipAttributeBaseDataType.武力;
					if (item2.Item1.Contains("武力"))
					{
						key = QuipAttributeBaseDataType.武力;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.武力] = item;
					}
					else if (item2.Item1.Contains("筋骨"))
					{
						key = QuipAttributeBaseDataType.筋骨;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.筋骨] = item;
					}
					else if (item2.Item1.Contains("身法"))
					{
						key = QuipAttributeBaseDataType.身法;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.身法] = item;
					}
					else if (item2.Item1.Contains("内息"))
					{
						key = QuipAttributeBaseDataType.内息;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.内息] = item;
					}
					else if (item2.Item1.Contains("悟性"))
					{
						key = QuipAttributeBaseDataType.悟性;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.悟性] = item;
					}
					else if (item2.Item1.Contains("气血回复"))
					{
						key = QuipAttributeBaseDataType.气血恢复;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.气血恢复] = item;
					}
					else if (item2.Item1.Contains("气血上限"))
					{
						key = QuipAttributeBaseDataType.气血;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.气血] = item;
					}
					else if (item2.Item1.Contains("命中"))
					{
						key = QuipAttributeBaseDataType.命中;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.命中] = item;
					}
					else if (item2.Item1.Contains("闪避"))
					{
						key = QuipAttributeBaseDataType.闪避;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.闪避] = item;
					}
					else if (item2.Item1.Contains("暴击"))
					{
						key = QuipAttributeBaseDataType.暴击;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.暴击] = item;
					}
					else if (item2.Item1.Contains("免暴"))
					{
						key = QuipAttributeBaseDataType.免暴;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.免暴] = item;
					}
					else if (item2.Item1.Contains("体力回复"))
					{
						key = QuipAttributeBaseDataType.体力恢复;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.体力恢复] = item;
					}
					else if (item2.Item1.Contains("内劲增长"))
					{
						key = QuipAttributeBaseDataType.内劲增长;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.内劲增长] = item;
					}
					else if (item2.Item1.Contains("速度"))
					{
						key = QuipAttributeBaseDataType.移动;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.移动] = item;
					}
					else if (item2.Item1.Contains("吸血"))
					{
						key = QuipAttributeBaseDataType.吸血;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.吸血] = item;
					}
					else if (item2.Item1.Contains("反伤"))
					{
						key = QuipAttributeBaseDataType.反伤;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.反伤] = item;
					}
					else if (item2.Item1.Contains("外功攻击"))
					{
						key = QuipAttributeBaseDataType.外功攻击;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.外功攻击] = item;
					}
					else if (item2.Item1.Contains("外功防御"))
					{
						key = QuipAttributeBaseDataType.外功防御;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.外功防御] = item;
					}
					else if (item2.Item1.Contains("内功攻击"))
					{
						key = QuipAttributeBaseDataType.内功攻击;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.内功攻击] = item;
					}
					else if (item2.Item1.Contains("内功防御"))
					{
						key = QuipAttributeBaseDataType.内功防御;
						myEuipData.addAtributeFu[QuipAttributeBaseDataType.内功防御] = item;
					}
					item = ((item == 0) ? 1 : item);
					if (myEuipData.addAtributeFu.ContainsKey(key) && myEuipData.addAtributeFuShow.ContainsKey(key))
					{
						myEuipData.addAtributeFu[key] += item;
						myEuipData.addAtributeFuShow[key] += $";{item}";
					}
					else
					{
						myEuipData.addAtributeFu[key] = item;
						myEuipData.addAtributeFuShow[key] = $"{item}";
					}
				}
				return myEuipData;
			}
		}
		if (myEuipData.quality > 1 && zbFjShuXingData != null)
		{
			Dictionary<int, LibraryData> listLibraryData = Singleton<GDataManager>.Instance.listLibraryData;
			myEuipData.addAtributeFu = new Dictionary<QuipAttributeBaseDataType, int>();
			myEuipData.addAtributeFuShow = new Dictionary<QuipAttributeBaseDataType, string>();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			Dictionary<int, bool> dictionary3 = new Dictionary<int, bool>();
			GProject.EquipType equipType = gEquipData.GetEquipType();
			foreach (KeyValuePair<int, LibraryData> item3 in listLibraryData)
			{
				dictionary2[item3.Key] = item3.Value.randomMax;
				switch (equipType)
				{
				case GProject.EquipType.武器:
					dictionary3[item3.Key] = item3.Value.weapon == 1f;
					break;
				case GProject.EquipType.项链:
					dictionary3[item3.Key] = item3.Value.necklace == 1f;
					break;
				case GProject.EquipType.坠饰:
					dictionary3[item3.Key] = item3.Value.pendant == 1f;
					break;
				case GProject.EquipType.戒指:
					dictionary3[item3.Key] = item3.Value.ring == 1f;
					break;
				case GProject.EquipType.护甲:
					dictionary3[item3.Key] = item3.Value.armor == 1f;
					break;
				case GProject.EquipType.护臂:
					dictionary3[item3.Key] = item3.Value.arm == 1f;
					break;
				case GProject.EquipType.护腰:
					dictionary3[item3.Key] = item3.Value.waist == 1f;
					break;
				case GProject.EquipType.护腿:
					dictionary3[item3.Key] = item3.Value.boot == 1f;
					break;
				default:
					dictionary3[item3.Key] = false;
					break;
				}
			}
			foreach (int key2 in listLibraryAttributeGl.Keys)
			{
				if (key2 != myEuipData.quality)
				{
					continue;
				}
				for (int k = 0; k < listLibraryAttributeGl[key2].sjNum; k++)
				{
					int num10 = Random.Range(9, 23);
					while (!dictionary3[num10] || (dictionary.ContainsKey(num10) && dictionary[num10] >= dictionary2[num10]))
					{
						num10 = Random.Range(9, 23);
					}
					dictionary[num10] = ((!dictionary.ContainsKey(num10)) ? 1 : dictionary[num10]++);
					int num11 = 0;
					QuipAttributeBaseDataType quipAttributeBaseDataType = (QuipAttributeBaseDataType)num10;
					switch (quipAttributeBaseDataType)
					{
					case QuipAttributeBaseDataType.武力:
						num11 = Random.Range(zbFjShuXingData.wlmin, zbFjShuXingData.wlmax);
						break;
					case QuipAttributeBaseDataType.筋骨:
						num11 = Random.Range(zbFjShuXingData.jgmin, zbFjShuXingData.jgmax);
						break;
					case QuipAttributeBaseDataType.身法:
						num11 = Random.Range(zbFjShuXingData.sfmin, zbFjShuXingData.sfmax);
						break;
					case QuipAttributeBaseDataType.内息:
						num11 = Random.Range(zbFjShuXingData.nxmin, zbFjShuXingData.nxmax);
						break;
					case QuipAttributeBaseDataType.悟性:
						num11 = Random.Range(zbFjShuXingData.wxmin, zbFjShuXingData.wxmax);
						break;
					case QuipAttributeBaseDataType.攻击:
						num11 = Random.Range(zbFjShuXingData.gjmin, zbFjShuXingData.gjmax);
						break;
					case QuipAttributeBaseDataType.防御:
						num11 = Random.Range(zbFjShuXingData.fymin, zbFjShuXingData.fymax);
						break;
					case QuipAttributeBaseDataType.气血恢复:
						num11 = Random.Range(zbFjShuXingData.qxhfmin, zbFjShuXingData.qxhfmax);
						break;
					case QuipAttributeBaseDataType.气血:
						num11 = Random.Range(zbFjShuXingData.qxmin, zbFjShuXingData.qxmax);
						break;
					case QuipAttributeBaseDataType.命中:
						num11 = Random.Range(zbFjShuXingData.mzmin, zbFjShuXingData.mzmax);
						break;
					case QuipAttributeBaseDataType.闪避:
						num11 = Random.Range(zbFjShuXingData.sbmin, zbFjShuXingData.sbmax);
						break;
					case QuipAttributeBaseDataType.暴击:
						num11 = Random.Range(zbFjShuXingData.bjmin, zbFjShuXingData.bjmax);
						break;
					case QuipAttributeBaseDataType.免暴:
						num11 = Random.Range(zbFjShuXingData.bfmin, zbFjShuXingData.bfmax);
						break;
					case QuipAttributeBaseDataType.内劲增长:
						num11 = Random.Range(zbFjShuXingData.njzzmin, zbFjShuXingData.njzzmax);
						break;
					case QuipAttributeBaseDataType.移动:
						num11 = Random.Range(zbFjShuXingData.ydmin, zbFjShuXingData.ydmax);
						break;
					case QuipAttributeBaseDataType.吸血:
						num11 = Random.Range(zbFjShuXingData.xxmin, zbFjShuXingData.xxmax);
						break;
					case QuipAttributeBaseDataType.反伤:
						num11 = Random.Range(zbFjShuXingData.fsmin, zbFjShuXingData.fsmax);
						break;
					case QuipAttributeBaseDataType.外功攻击:
						num11 = Random.Range(zbFjShuXingData.gjWaimin, zbFjShuXingData.gjWaimax);
						break;
					case QuipAttributeBaseDataType.外功防御:
						num11 = Random.Range(zbFjShuXingData.fyWaimin, zbFjShuXingData.fyWaimax);
						break;
					case QuipAttributeBaseDataType.内功攻击:
						num11 = Random.Range(zbFjShuXingData.gjNeimin, zbFjShuXingData.gjNeimax);
						break;
					case QuipAttributeBaseDataType.内功防御:
						num11 = Random.Range(zbFjShuXingData.fyNeimin, zbFjShuXingData.fyNeimax);
						break;
					}
					num11 = ((num11 == 0) ? 1 : num11);
					if (myEuipData.addAtributeFu.ContainsKey(quipAttributeBaseDataType))
					{
						myEuipData.addAtributeFu[quipAttributeBaseDataType] += num11;
						myEuipData.addAtributeFuShow[quipAttributeBaseDataType] += $";{num11}";
					}
					else
					{
						myEuipData.addAtributeFu[quipAttributeBaseDataType] = num11;
						myEuipData.addAtributeFuShow[quipAttributeBaseDataType] = $"{num11}";
					}
				}
				break;
			}
		}
		return myEuipData;
	}

	public string GetAttributeName(int attribute)
	{
		AttributeData jingjieData = GetJingjieData(attribute);
		if (jingjieData != null)
		{
			if (WordManager.Singleton == null || !WordManager.Singleton.Open)
			{
				return jingjieData.name;
			}
			return jingjieData.name2;
		}
		return "";
	}

	public Color GetItemColor(int quality)
	{
		return quality switch
		{
			1 => new Color(11f / 51f, 11f / 51f, 11f / 51f, 1f), 
			2 => new Color(22f / 51f, 22f / 51f, 22f / 51f, 1f), 
			3 => new Color(0.10980392f, 28f / 85f, 0.10980392f, 1f), 
			4 => new Color(0.11764706f, 0.2509804f, 27f / 85f, 1f), 
			5 => new Color(0.29411766f, 0.11372549f, 0.32156864f, 1f), 
			6 => new Color(117f, 0.09019608f, 1f / 15f, 1f), 
			7 => new Color(0.4392157f, 8f / 51f, 11f / 85f, 1f), 
			_ => new Color(1f, 1f, 1f, 1f), 
		};
	}
}

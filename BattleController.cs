using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ActionFrame.Runtime;
using ECA;
using UnityEngine;

public class BattleController : MonoBehaviour
{
	public static BattleController Singleton;

	public Dictionary<string, int> PartnerHpRemainList = new Dictionary<string, int>();

	private int BangzhanID = 1085;

	public bool CheckSwitch;

	public int BattleID = 1;

	public List<ESkeletonAnimation> EnemyList = new List<ESkeletonAnimation>();

	public List<ESkeletonAnimation> PartnerList = new List<ESkeletonAnimation>();

	public ESkeletonAnimation Player;

	public int Level;

	public int segments = 100;

	public float radiusX = 5f;

	public float radiusY = 3f;

	public Color ellipseColor = Color.green;

	public ESkeletonAnimation CurSelectPartner { get; set; }

	private void Awake()
	{
		if (Singleton == null)
		{
			Singleton = this;
		}
		else if (Singleton != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		CheckSwitch = true;
		Player = BattleARPG.Instance._hero;
		Level = Singleton<GDataManager>.Instance.playerData.gameLv;
		SetMask();
		Invoke("InitBeidong_Player", 2f);
		Invoke("InitMixBeidongAttack", 2f);
		Invoke("Delay_InitBeidong_Player", 5f);
		InvokeRepeating("CheckBeidong", 0.2f, 0.2f);
		Invoke("SetEnergy", 1f);
		Invoke("SetData", 1f);
	}

	private void SetData()
	{
		BattleID = BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id;
		CheckSwitch = false;
	}

	private void Update()
	{
		if (Player == null)
		{
			Player = BattleARPG.Instance._hero;
		}
		if (BattleID != BangzhanID || CheckSwitch || (EnemyList.Count == 0 && PartnerList.Count == 0))
		{
			return;
		}
		Rect curRoomOpenAreaRect = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaRect();
		if (EnemyList.Count > 0)
		{
			float xMax = curRoomOpenAreaRect.xMax;
			float y = curRoomOpenAreaRect.center.y;
			float num = curRoomOpenAreaRect.height * 0.6f;
			for (int i = 0; i < EnemyList.Count; i++)
			{
				float t = (float)i / (float)(EnemyList.Count - 1);
				float f = Mathf.Lerp(-MathF.PI / 2f, MathF.PI / 2f, t);
				float value = y + Mathf.Sin(f) * num;
				value = Mathf.Clamp(value, curRoomOpenAreaRect.yMin + 1f, curRoomOpenAreaRect.yMax - 1f);
				EnemyList[i].transform.parent.position = new Vector3(xMax - 0.5f, value, 0f);
			}
		}
		if (PartnerList.Count > 0)
		{
			float xMin = curRoomOpenAreaRect.xMin;
			float y2 = curRoomOpenAreaRect.center.y;
			float num2 = 3f;
			float num3 = (float)(PartnerList.Count - 1) * num2;
			float num4 = y2 - num3 / 2f;
			for (int j = 0; j < PartnerList.Count; j++)
			{
				float value2 = num4 + (float)j * num2;
				float num5 = Mathf.PingPong(j, 2f) * 0.8f;
				PartnerList[j].transform.parent.position = new Vector3(xMin + 0.5f + num5, Mathf.Clamp(value2, curRoomOpenAreaRect.yMin + 1f, curRoomOpenAreaRect.yMax - 1f), 0f);
			}
		}
		CheckSwitch = true;
	}

	private void SetEnergy()
	{
		if (Player != null && Player.battleDataBehaviour != null)
		{
			Player.battleDataBehaviour.energy.Value = Player.battleDataBehaviour.energyMax;
		}
	}

	public void ParseEffect(string effect, out int addNei, out int addWai)
	{
		addNei = 0;
		addWai = 0;
		if (string.IsNullOrEmpty(effect) || effect == "0")
		{
			return;
		}
		Regex regex = new Regex("(\\w+攻击)\\+(\\d+)");
		string[] array = effect.Split(';');
		foreach (string input in array)
		{
			Match match = regex.Match(input);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				int num = int.Parse(match.Groups[2].Value);
				if (value == "内功攻击")
				{
					addNei += num;
				}
				else if (value == "外功攻击")
				{
					addWai += num;
				}
			}
		}
	}

	public void InitMixBeidongAttack()
	{
		if (Player.battleDataBehaviour.battleData == null || Player.battleDataBehaviour.battleData.AIID != 999999)
		{
			return;
		}
		Dictionary<string, SkillGrowData> dicSkillGrowData = Singleton<GDataManager>.Instance.dicSkillGrowData;
		if (Player.battleDataBehaviour.battleData.WgPassivitySkill == null)
		{
			return;
		}
		int num = 1;
		num = (int)Mathf.Ceil((float)Player.battleDataBehaviour.battleData.WgPassivitySkill.Count / 7f);
		if (num < 1)
		{
			num = 1;
		}
		for (int i = 0; i < Player.battleDataBehaviour.battleData.WgPassivitySkill.Count; i++)
		{
			string key = Player.battleDataBehaviour.battleData.WgPassivitySkill[i];
			if (dicSkillGrowData.ContainsKey(key))
			{
				SkillGrowData skillGrowData = dicSkillGrowData[key];
				int addNei = 0;
				int addWai = 0;
				ParseEffect(skillGrowData.effect, out addNei, out addWai);
				Player.battleDataBehaviour.battleData.内功攻击 += addNei / num;
				Player.battleDataBehaviour.battleData.外功攻击 += addWai / num;
				DeBugHelper.T("增加的内功攻击力为：" + addNei + "|增加的外功攻击力为：" + addWai);
			}
		}
		DeBugHelper.T("最终内功攻击力为：" + Player.battleDataBehaviour.battleData.内功攻击);
		DeBugHelper.T("最终外功攻击力为：" + Player.battleDataBehaviour.battleData.外功攻击);
	}

	public void Delay_InitBeidong_Player()
	{
		if (Player.battleDataBehaviour.battleData.QgPassivitySkill.Contains("3010508"))
		{
			int num = Singleton.EnemyList.Count - Singleton.PartnerList.Count;
			if (num > 0)
			{
				Player.battleDataBehaviour.battleData.外功攻击 += (int)((float)Player.battleDataBehaviour.battleData.外功攻击 * 0.01f * (float)num);
				Player.battleDataBehaviour.battleData.内功攻击 += (int)((float)Player.battleDataBehaviour.battleData.内功攻击 * 0.01f * (float)num);
				GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 30105080).BuffTips = "<color=green>外功攻击+" + (int)((float)Player.battleDataBehaviour.battleData.外功攻击 * 0.01f * (float)num) + "</color>\n<color=green>内功攻击+" + (int)((float)Player.battleDataBehaviour.battleData.内功攻击 * 0.01f * (float)num) + "</color>";
			}
		}
	}

	public void SetPartnerHp()
	{
	}

	public void InitBeidong_Player()
	{
		if (Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010208"))
		{
			Player.MianSiCount = 1;
		}
		if (Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2011508"))
		{
			Player.MianSiCount2 = 1;
		}
		if (Player.battleDataBehaviour.battleData.cw_r == "201019")
		{
			Player.MianSiCount3 = 1;
		}
		Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2011410");
		if (Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010511"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Player, 20105110);
			List<ESkeletonAnimation> partnerList = Singleton.PartnerList;
			if (partnerList != null && partnerList.Any())
			{
				foreach (ESkeletonAnimation item in partnerList)
				{
					if (item?.battleDataBehaviour?.battleData != null)
					{
						GamePlaySingleton<BuffManager>.Instance.AddBuff(item, 20105110);
					}
				}
			}
		}
		if (Player.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1040109"))
		{
			if (Singleton.PartnerList.Count == 0)
			{
				Player.battleDataBehaviour.battleData.外功攻击 += (int)((float)Player.battleDataBehaviour.battleData.外功攻击 * 0.15f);
				Player.battleDataBehaviour.battleData.外功防御 += (int)((float)Player.battleDataBehaviour.battleData.外功防御 * 0.15f);
				Debug.LogError("守孤山提高的外功攻击：" + (int)((float)Player.battleDataBehaviour.battleData.外功攻击 * 0.15f));
				Debug.LogError("守孤山提高的外功防御：" + (int)((float)Player.battleDataBehaviour.battleData.外功防御 * 0.15f));
				GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 10401090).BuffTips = "<color=green>外功攻击+" + (int)((float)Player.battleDataBehaviour.battleData.外功攻击 * 0.15f) + "</color>\n<color=green>外功防御+" + (int)((float)Player.battleDataBehaviour.battleData.外功防御 * 0.15f) + "</color>";
			}
			else
			{
				Debug.LogError("存在同伴，守孤山无法生效!");
			}
		}
		if (Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010703") && Player.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1010304"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 20107030).BuffTips = "<color=green>伤害存储：100%</color>";
		}
		if (Player.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1010304") && !Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010703"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 20107030).BuffTips = "<color=green>伤害存储：50%</color>";
		}
		if (Player.battleDataBehaviour.battleData.NgPassivitySkill.Contains("2010406"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 20104060).BuffTips = "<color=green>免伤+20%</color>";
		}
		if (Player.battleDataBehaviour.battleData.WgPassivitySkill.Contains("1020208"))
		{
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Singleton.Player, 10202080);
		}
		if (Singleton<GDataManager>.Instance.playerData.m_myTfList.Contains(4002))
		{
			Player.battleDataBehaviour.battleData.最大气血 -= (int)((float)Player.battleDataBehaviour.battleData.最大气血 * 0.95f);
		}
	}

	private void OnDestroy()
	{
	}

	private void SetMask()
	{
		WorldTime.GetDayStage();
	}

	public void SetNewWgPassivitySkill(List<string> oldWgPassivitySkill, List<string> AllWgPassivitySkill)
	{
		string cw_ = Player.battleDataBehaviour.battleData.cw_1;
		string cw_2 = Player.battleDataBehaviour.battleData.cw_2;
		string cw_3 = Player.battleDataBehaviour.battleData.cw_3;
		List<string> list = new List<string>();
		string text = cw_.Substring(0, 5);
		string text2 = cw_2.Substring(0, 5);
		string text3 = cw_3.Substring(0, 5);
		string text4 = "";
		foreach (string item in AllWgPassivitySkill)
		{
			string text5 = item.Substring(0, 5);
			if ((text5 == text || text5 == text2 || text5 == text3) && !new List<string> { "01", "03", "05", "_1", "_2", "_3" }.Any(item.EndsWith))
			{
				list.Add(item);
				text4 += item;
			}
		}
		Debug.LogError("新的被动：" + text4);
		Player.battleDataBehaviour.battleData.WgPassivitySkill = list;
	}

	public void CheckBeidong()
	{
		if (Player != null && Player.battleDataBehaviour != null && Player.battleDataBehaviour.battleData != null && Player.battleDataBehaviour.battleData.QgPassivitySkill.Contains("3011408") && !GamePlaySingleton<BuffManager>.Instance.HasBuff(Player, 30114080) && (int)Player.battleDataBehaviour.energy <= 20)
		{
			Player.battleDataBehaviour.energy.Value += 60;
			GamePlaySingleton<BuffManager>.Instance.AddBuff(Player, 30114080);
		}
	}

	public void PlayAllAI(bool open)
	{
		try
		{
			EnemyLogic[] array = UnityEngine.Object.FindObjectsOfType<EnemyLogic>();
			foreach (EnemyLogic enemyLogic in array)
			{
				DeBugHelper.T("暂停AI");
				enemyLogic.Play = open;
				if (!open)
				{
					enemyLogic.InitAttackChaseSpeed = 0f;
					enemyLogic.Buff_MoveSpeedRatio = 0f;
					enemyLogic.InitWandSpeed = 0f;
					if (enemyLogic.Hero != null && (int)enemyLogic.Hero.battleDataBehaviour.hp > 0)
					{
						enemyLogic.FSM.ChangeState(EnemyState.NormalIdle);
					}
				}
			}
		}
		catch (Exception)
		{
			Debug.LogError("暂停AI异常！");
		}
	}

	public bool CalcRate(float Rate)
	{
		return UnityEngine.Random.Range(0f, 1f) < Rate;
	}

	public void ClearAIList()
	{
		EnemyList.Clear();
		PartnerList.Clear();
	}

	public int CurAttackPlayerCount()
	{
		if (EnemyList == null)
		{
			return 0;
		}
		if (EnemyList.Count == 0)
		{
			return 0;
		}
		return EnemyList.Count((ESkeletonAnimation enemy) => enemy.CurAttackTarget != null && enemy.CurAttackTarget.IsPlayer && (enemy.CurrentState.StateName.Contains("A") || enemy.CurrentState.StateName.Contains("Skill")));
	}

	public int CurChooseAttackPlayerCount()
	{
		return EnemyList.Count((ESkeletonAnimation enemy) => enemy.CurAttackTarget != null && enemy.CurAttackTarget.IsPlayer);
	}

	public void AddAnEnemy(ESkeletonAnimation enemy)
	{
		if (EnemyList == null)
		{
			EnemyList = new List<ESkeletonAnimation>();
		}
		if (!EnemyList.Contains(enemy))
		{
			EnemyList.Add(enemy);
		}
	}

	public void AddAnPartner(ESkeletonAnimation enemy)
	{
		if (PartnerList == null)
		{
			PartnerList = new List<ESkeletonAnimation>();
		}
		if (PartnerList.Contains(enemy))
		{
			return;
		}
		PartnerList.Add(enemy);
		if (!PartnerHpRemainList.ContainsKey(enemy.battleDataBehaviour.battleData.nameShow))
		{
			return;
		}
		BattleARPG.Instance.DelayDoSomething(0.03f, delegate
		{
			if (PartnerHpRemainList[enemy.battleDataBehaviour.battleData.nameShow] > 0 && enemy.battleDataBehaviour.battleData.IsPartner)
			{
				enemy.battleDataBehaviour.hp.Value = PartnerHpRemainList[enemy.battleDataBehaviour.battleData.nameShow];
			}
		});
	}

	public void RemoveAnEnemy(ESkeletonAnimation enemy)
	{
		if (EnemyList == null)
		{
			EnemyList = new List<ESkeletonAnimation>();
		}
		if (EnemyList.Contains(enemy))
		{
			EnemyList.Remove(enemy);
		}
	}

	public void RemoveAnPartner(ESkeletonAnimation enemy)
	{
		if (PartnerList == null)
		{
			PartnerList = new List<ESkeletonAnimation>();
		}
		if (PartnerList.Contains(enemy))
		{
			PartnerList.Remove(enemy);
			if (!PartnerHpRemainList.ContainsKey(enemy.battleDataBehaviour.battleData.nameShow))
			{
				PartnerHpRemainList.Add(enemy.battleDataBehaviour.battleData.nameShow, enemy.battleDataBehaviour.hp.Value);
			}
		}
	}

	public void RemoveAllPartner()
	{
		for (int i = 0; i < PartnerList.Count; i++)
		{
			if (!PartnerHpRemainList.ContainsKey(PartnerList[i].battleDataBehaviour.battleData.nameShow))
			{
				PartnerHpRemainList.Add(PartnerList[i].battleDataBehaviour.battleData.nameShow, PartnerList[i].battleDataBehaviour.hp.Value);
				DeBugHelper.T("传送时：" + PartnerList[i].battleDataBehaviour.battleData.nameShow + ":" + PartnerList[i].battleDataBehaviour.hp.Value);
			}
		}
		for (int j = 0; j < PartnerList.Count; j++)
		{
			PartnerList.Remove(PartnerList[j]);
		}
	}

	public ESkeletonAnimation FindTargetForEnemy(ESkeletonAnimation enemy)
	{
		ESkeletonAnimation result = null;
		float num = float.MaxValue;
		foreach (ESkeletonAnimation partner in PartnerList)
		{
			if (partner.battleDataBehaviour.HP > 0)
			{
				float num2 = Mathf.Abs(enemy.transform.position.y - partner.transform.position.y);
				if (num2 < num)
				{
					num = num2;
					result = partner;
				}
			}
		}
		if (Player.battleDataBehaviour.HP > 0 && Mathf.Abs(enemy.transform.position.y - Player.transform.position.y) < num)
		{
			result = Player;
		}
		return result;
	}

	public ESkeletonAnimation FindTargetForEnemy1(ESkeletonAnimation enemy)
	{
		ESkeletonAnimation eSkeletonAnimation = null;
		float num = float.MaxValue;
		foreach (ESkeletonAnimation partner in PartnerList)
		{
			if (partner.battleDataBehaviour.HP > 0)
			{
				float num2 = Mathf.Abs(enemy.transform.position.y - partner.transform.position.y);
				if (num2 < num)
				{
					num = num2;
					eSkeletonAnimation = partner;
				}
			}
		}
		if (eSkeletonAnimation != null)
		{
			return eSkeletonAnimation;
		}
		if (Player.battleDataBehaviour.HP <= 0)
		{
			return null;
		}
		return Player;
	}

	public ESkeletonAnimation HpLowerestWeSide(float radiusX, float radiusZ)
	{
		List<ESkeletonAnimation> list = new List<ESkeletonAnimation>();
		ESkeletonAnimation player = Player;
		ESkeletonAnimation result = null;
		for (int i = 0; i < PartnerList.Count; i++)
		{
			ESkeletonAnimation eSkeletonAnimation = PartnerList[i];
			Vector3 vector = eSkeletonAnimation.transform.position - player.transform.position;
			if (vector.x * vector.x / (radiusX * radiusX) + vector.z * vector.z / (radiusZ * radiusZ) <= 1f)
			{
				list.Add(eSkeletonAnimation);
			}
		}
		list.Add(player);
		float num = float.MaxValue;
		foreach (ESkeletonAnimation item in list)
		{
			float num2 = item.battleDataBehaviour.HP / item.battleDataBehaviour.hpMax;
			if (num2 < num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	public ESkeletonAnimation FindEnemyForPartner(ESkeletonAnimation partner)
	{
		ESkeletonAnimation result = null;
		float num = float.MaxValue;
		foreach (ESkeletonAnimation enemy in EnemyList)
		{
			if (enemy.battleDataBehaviour.HP > 0)
			{
				float num2 = Mathf.Abs(partner.transform.position.y - enemy.transform.position.y);
				if (num2 < num)
				{
					num = num2;
					result = enemy;
				}
			}
		}
		return result;
	}

	public ESkeletonAnimation FindTarget(ESkeletonAnimation character)
	{
		if (character.IsPlayerSide)
		{
			return FindEnemyForPartner(character);
		}
		return FindTargetForEnemy(character);
	}

	private void OnDrawGizmos()
	{
	}

	private void DrawEllipse(Vector3 center, float radiusX, float radiusY, int segments, Color color)
	{
		float num = 360f / (float)segments;
		Vector3 start = center + new Vector3(radiusX, 0f, 0f);
		for (int i = 1; i <= segments; i++)
		{
			float f = (float)i * num * (MathF.PI / 180f);
			Vector3 vector = center + new Vector3(Mathf.Cos(f) * radiusX, Mathf.Sin(f) * radiusY, 0f);
			Debug.DrawLine(start, vector, color);
			start = vector;
		}
	}

	public ESkeletonAnimation FindEnemy_MinHp()
	{
		ESkeletonAnimation result = null;
		float num = float.MaxValue;
		foreach (ESkeletonAnimation enemy in EnemyList)
		{
			if ((int)enemy.battleDataBehaviour.hp > 0 && (float)(int)enemy.battleDataBehaviour.hp < num)
			{
				num = (int)enemy.battleDataBehaviour.hp;
				result = enemy;
			}
		}
		return result;
	}

	public Vector2 GetXminLeftAndXminRight()
	{
		Vector2 result = Vector2.zero;
		List<(Vector2, Vector2)> curRoomOpenAreaEdgeList = BattleARPG.Instance.Dungeon.GetCurRoomOpenAreaEdgeList();
		float num = float.MaxValue;
		(Vector2, Vector2) tuple = (Vector2.zero, Vector2.zero);
		foreach (var item in curRoomOpenAreaEdgeList)
		{
			var (a, b) = item;
			if (Mathf.Abs(a.y - b.y) < 0.5f)
			{
				float num2 = Vector2.Distance(a, b);
				if (num2 < num)
				{
					num = num2;
					tuple = item;
				}
			}
		}
		if (num < float.MaxValue)
		{
			float x = Mathf.Min(tuple.Item1.x, tuple.Item2.x);
			float y = Mathf.Max(tuple.Item1.x, tuple.Item2.x);
			result = new Vector2(x, y);
		}
		DeBugHelper.T("边界最小x值：" + result.x);
		DeBugHelper.T("边界最大x值：" + result.y);
		return result;
	}

	public int GetAI_NGQGID(string NGQGID)
	{
		int result = 0;
		if (NGQGID == "")
		{
			return 0;
		}
		try
		{
			for (int i = 0; i < Data_AI_NGQG.Singleton.list1.Count; i++)
			{
				if (int.Parse(NGQGID) == Data_AI_NGQG.Singleton.list1[i])
				{
					result = i + 1;
					break;
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}
}

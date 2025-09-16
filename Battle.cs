using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;
using GProject;
using GProject.Data;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class Battle : MonoBehaviour
{
	public static Battle Instance;

	[SerializeField]
	private CanvasGroup canvasGroupBattleMap;

	[SerializeField]
	private Image imageBattle;

	[SerializeField]
	private RectTransform transFullScreen;

	[SerializeField]
	private GameObject objBattleResult;

	public int round;

	public int totalRound = 99;

	public Transform[] transSeatLeft;

	public Transform[] transSeatRight;

	public AudioClip audioClip;

	public Transform[] transSeatLeftNew;

	public Transform[] transSeatRightNew;

	public List<Monster> partners;

	public List<Monster> enemys;

	[HideInInspector]
	public List<Monster> partnersAddTeam = new List<Monster>(8);

	public List<Transform> layerSeats;

	[SerializeField]
	public Text textRound;

	[SerializeField]
	public Transform transPanelSkill;

	private static int MaxMonster = 18;

	private List<Monster> listMonstersTurn = new List<Monster>(MaxMonster);

	private Dictionary<int, Monster> dicMonsterSeats = new Dictionary<int, Monster>(MaxMonster);

	private Dictionary<int, Monster> dicMonsterSeatsNew = new Dictionary<int, Monster>(MaxMonster);

	[SerializeField]
	private Transform Monsters;

	[SerializeField]
	private Transform[] transPosSeat;

	[SerializeField]
	private Transform _transSeatLeft;

	[SerializeField]
	private Transform _transSeatRight;

	private MonsterTeamData MonsterTeam;

	private PlayerData playerData;

	private MapConfig mapConfig;

	private GuideBatle guideBatleType;

	private Monster monsterPlayer;

	private bool IsBattleTeamOne;

	private List<int> listTeam;

	public static Dictionary<int, int[]> DicNearPos = new Dictionary<int, int[]>
	{
		{
			1,
			new int[2] { 2, 4 }
		},
		{
			2,
			new int[4] { 1, 4, 3, 5 }
		},
		{
			3,
			new int[2] { 2, 5 }
		},
		{
			4,
			new int[5] { 1, 2, 5, 6, 7 }
		},
		{
			5,
			new int[5] { 2, 3, 4, 7, 8 }
		},
		{
			6,
			new int[2] { 4, 7 }
		},
		{
			7,
			new int[4] { 4, 5, 6, 8 }
		},
		{
			8,
			new int[2] { 5, 7 }
		}
	};

	public static List<int[]> ListRowPos = new List<int[]>
	{
		new int[3] { 1, 2, 3 },
		new int[2] { 4, 5 },
		new int[3] { 6, 7, 8 }
	};

	private float distanceOffset = 0.001f;

	private float attackDistance = 2f;

	private float attackDistanceSkill = 2f;

	private bool hasShanbi;

	private int canUseSkillIndex = -1;

	private bool hasEndBattle;

	private int delayTick;

	private List<(Monster, WuxueItemData)> queueUseSkill;

	private PartnerBattleAttributeType partnerBattleAttributeType;

	private int tempNum;

	private float tempFloat;

	private List<string> listTempStr;

	private WuxueItemData wuxueItemDataTemp;

	private bool hasBreakShanbi;

	private bool hasBreakGeDange;

	private Monster partnerUseSkill;

	private WuxueItemData wuxueItemDataUse;

	private List<string> listSkill;

	private int addRealHurt;

	private int skillId;

	private float rate;

	private List<int[]> listNearest = new List<int[]>
	{
		new int[9] { 3, 6, 9, 2, 5, 8, 1, 4, 7 },
		new int[9] { 1, 4, 7, 2, 5, 8, 3, 6, 9 },
		new int[9] { 2, 5, 8, 1, 3, 4, 6, 7, 9 }
	};

	private float tickTime = 1f / 30f;

	public Action<bool> callbackOnBattleEnd;

	private void Awake()
	{
		Instance = this;
		canvasGroupBattleMap.alpha = 0f;
	}

	private void OnDestroy()
	{
		Instance = null;
		if (guideBatleType != GuideBatle.None)
		{
			OnJumpGuide();
		}
		callbackOnBattleEnd = null;
		partnerUseSkill = null;
		wuxueItemDataUse = null;
		if (partners != null)
		{
			partners.Clear();
			partners = null;
		}
		if (enemys != null)
		{
			enemys.Clear();
			enemys = null;
		}
		listTeam = null;
		monsterPlayer = null;
	}

	private void SetScale()
	{
		float num = transFullScreen.rect.width / 2048f;
		Vector3 localScale = new Vector3(num, num);
		imageBattle.transform.localScale = localScale;
		num = 1080f / transFullScreen.rect.height;
		for (int i = 0; i < transPosSeat.Length; i++)
		{
			if (i == 0)
			{
				localScale.Set(num, num, num);
				_transSeatLeft.localScale = localScale;
				_transSeatLeft.position = transPosSeat[i].position;
			}
			else
			{
				localScale.Set(0f - num, num, num);
				_transSeatRight.localScale = localScale;
				_transSeatRight.position = transPosSeat[i].position;
			}
		}
	}

	private void Start()
	{
		SetScale();
		if (GameManager.Instance != null)
		{
			GotoBattle();
		}
		else if (MyDataHelper.Instance == null)
		{
			base.gameObject.AddComponent<MyDataHelper>();
			this.DelayDoSomething(2f, delegate
			{
				BattleTeamVSBattleTeam(13000019, 13000020);
				StartBattle();
			});
		}
		else
		{
			this.DelayDoSomething(0.3f, delegate
			{
				BattleTeamVSBattleTeam(13000009, 13000008);
				StartBattle();
			});
		}
	}

	public void GotoBattle()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
		MonsterTeam = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(GameManager.Instance.monsterTeam);
		if (MonsterTeam == null)
		{
			return;
		}
		if (MonsterTeam.id == 12000611)
		{
			if (!playerData.GuideSkill)
			{
				guideBatleType |= GuideBatle.guideSkill;
			}
			if (!playerData.GuideAutoSkill)
			{
				guideBatleType |= GuideBatle.guideAutoSkill;
			}
		}
		MonsterTeam.battleMap = MonsterTeam.battleMap.Trim();
		if (!string.IsNullOrEmpty(MonsterTeam.battleMap) && !MonsterTeam.battleMap.Equals("0"))
		{
			bool isDay = true;
			if (playerData.myTime != null && (playerData.myTime.hour >= 9 || playerData.myTime.hour < 2))
			{
				isDay = false;
			}
			if (mapConfig != null && !mapConfig.fog)
			{
				isDay = false;
			}
			Singleton<GDataManager>.Instance.LoadBattleMap(MonsterTeam.battleMap, isDay, delegate(Sprite sprite)
			{
				imageBattle.sprite = sprite;
				canvasGroupBattleMap.alpha = 1f;
				LoadBattle();
			});
		}
		else
		{
			canvasGroupBattleMap.alpha = 0f;
			LoadBattle();
		}
	}

	public void LoadBattle()
	{
		if (MonsterTeam.脚本战斗 == 1)
		{
			IsBattleTeamOne = true;
		}
		MonsterData monsterData = null;
		Monster monster = null;
		playerData.GetListTeamIds();
		int teamId = playerData.teamId;
		listTeam = playerData.GetListTeamByTeamId(teamId);
		int num = 0;
		int id = playerData.GetPartner(1).id;
		for (int i = 0; i < listTeam.Count; i++)
		{
			num = listTeam[i];
			if (num == 0)
			{
				continue;
			}
			MonsterData partner = playerData.GetPartner(num);
			monsterData = playerData.GetBattlePartner(partner.id, null, partner);
			if (num == id)
			{
				monsterData.model = GDataManager.ModeZhuJue;
			}
			monster = GetMonsterByMonsterData(monsterData);
			monster.IsPalyer = num == id;
			if (monster.IsPalyer)
			{
				monsterPlayer = monster;
				GEquipData skinOnBody = playerData.GetSkinOnBody(id, GProject.SkinType.衣服);
				monster.skinName = "yifu1";
				if (skinOnBody != null)
				{
					SkinData skinDataById = Singleton<GDataManager>.Instance.GetSkinDataById(skinOnBody.id);
					if (skinDataById != null)
					{
						monster.skinName = skinDataById.skinName;
					}
				}
			}
			monster.InitMonster(monsterData, _isOurTeam: true);
			monster.transform.localPosition = Vector3.zero;
			monster.SeatExcel = i + 1;
			monster.transform.SetParent(transSeatLeftNew[i], worldPositionStays: false);
			partners.Add(monster);
		}
		InitTeamPartner();
		(int[], int[]) monster2 = MonsterTeam.GetMonster();
		for (int j = 0; j < monster2.Item1.Length; j++)
		{
			monsterData = Singleton<GDataManager>.Instance.GetMonsterDataById(monster2.Item1[j]);
			if (monsterData == null)
			{
				Debug.LogError($"enemys monsterData == null {monster2.Item1[j]}");
				continue;
			}
			monsterData = playerData.GetBattlePartner(monsterData.id, null, monsterData);
			monster = GetMonsterByMonsterData(monsterData);
			monster.InitMonster(monsterData, _isOurTeam: false);
			monster.transform.localPosition = Vector3.zero;
			monster.SeatExcel = monster2.Item2[j] + 100;
			monster.transform.SetParent(transSeatRightNew[monster2.Item2[j] - 1], worldPositionStays: false);
			enemys.Add(monster);
		}
		InitMonsters();
		StartBattle();
	}

	public void InitTeamPartner()
	{
		MonsterData monsterData = null;
		Monster monster = null;
		(int[], int[]) partner = MonsterTeam.GetPartner();
		int num = 0;
		if (partner.Item1 == null || partner.Item2 == null)
		{
			return;
		}
		for (int i = 0; i < partner.Item1.Length; i++)
		{
			monsterData = Singleton<GDataManager>.Instance.GetMonsterDataById(partner.Item1[i]);
			if (monsterData == null)
			{
				Debug.LogError($"enemys monsterData == null {partner.Item1[i]}");
				continue;
			}
			num = partner.Item2[i] - 1;
			if (num < listTeam.Count && listTeam[num] != 0)
			{
				num = -1;
				for (int num2 = listTeam.Count - 1; num2 >= 0; num2--)
				{
					if (listTeam[num2] == 0)
					{
						num = num2;
						break;
					}
				}
			}
			if (num != -1)
			{
				monsterData = playerData.GetBattlePartner(monsterData.id, null, monsterData);
				monster = GetMonsterByMonsterData(monsterData);
				monster.InitMonster(monsterData, _isOurTeam: true);
				monster.transform.localPosition = Vector3.zero;
				monster.transform.SetParent(transSeatLeftNew[num], worldPositionStays: false);
				monster.SeatExcel = num + 1;
				if (IsBattleTeamOne)
				{
					monster._gameObject.SetActive(value: false);
					partnersAddTeam.Add(monster);
				}
				else
				{
					partners.Add(monster);
				}
			}
		}
	}

	public void BattleTeamVSBattleTeam(int battleTeam = 666669, int battleTeam2 = 666666)
	{
		canvasGroupBattleMap.alpha = 0f;
		playerData = Singleton<GDataManager>.Instance.playerData;
		MonsterTeamData monsterTeamDataById = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(battleTeam);
		MonsterTeamData monsterTeamDataById2 = Singleton<GDataManager>.Instance.GetMonsterTeamDataById(battleTeam2);
		if (monsterTeamDataById == null || monsterTeamDataById2 == null)
		{
			return;
		}
		(int[], int[]) monster = monsterTeamDataById.GetMonster();
		(int[], int[]) monster2 = monsterTeamDataById2.GetMonster();
		MonsterData monsterData = null;
		Monster monster3 = null;
		for (int i = 0; i < monster.Item1.Length; i++)
		{
			monsterData = Singleton<GDataManager>.Instance.GetMonsterDataById(monster.Item1[i]);
			if (monsterData == null)
			{
				Debug.LogError($"partners monsterData == null {monster.Item1[i]}");
				continue;
			}
			monsterData = playerData.GetBattlePartner(monsterData.id, null, monsterData);
			monster3 = GetMonsterByMonsterData(monsterData);
			monster3.InitMonster(monsterData, _isOurTeam: true);
			monster3.transform.localPosition = Vector3.zero;
			monster3.SeatExcel = monster.Item2[i];
			monster3.transform.SetParent(transSeatLeftNew[monster.Item2[i] - 1], worldPositionStays: false);
			partners.Add(monster3);
		}
		for (int j = 0; j < monster2.Item1.Length; j++)
		{
			monsterData = Singleton<GDataManager>.Instance.GetMonsterDataById(monster2.Item1[j]);
			if (monsterData == null)
			{
				Debug.LogError($"enemys monsterData == null {monster2.Item1[j]}");
				continue;
			}
			monster3 = GetMonsterByMonsterData(monsterData);
			monsterData = playerData.GetBattlePartner(monsterData.id, null, monsterData);
			monster3.InitMonster(monsterData, _isOurTeam: false);
			monster3.transform.localPosition = Vector3.zero;
			monster3.SeatExcel = monster2.Item2[j] + 100;
			monster3.transform.SetParent(transSeatRightNew[monster2.Item2[j] - 1], worldPositionStays: false);
			enemys.Add(monster3);
		}
		InitMonsters();
	}

	public Monster GetMonsterByMonsterData(MonsterData data)
	{
		data.SetMode();
		string model = data.model;
		Debug.LogErrorFormat("GetMonsterByMonsterData Transform.Instantiate {0}", data.model);
		Transform transform = UnityEngine.Object.Instantiate(Monsters.Find(model));
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<Monster>();
	}

	private void InitMonsters()
	{
		Transform transform = null;
		for (int i = 0; i < partners.Count; i++)
		{
			transform = partners[i]._transform.parent;
			for (int j = 0; j < transSeatLeft.Length; j++)
			{
				if (transform == transSeatLeft[j])
				{
					partners[i].Seat = j + 1;
					dicMonsterSeats[partners[i].Seat] = partners[i];
					dicMonsterSeatsNew[partners[i].SeatExcel] = partners[i];
					partners[i].Layer = (layerSeats.IndexOf(transform) + 1) * 10;
					break;
				}
			}
		}
		for (int k = 0; k < enemys.Count; k++)
		{
			transform = enemys[k]._transform.parent;
			for (int l = 0; l < transSeatRight.Length; l++)
			{
				if (transform == transSeatRight[l])
				{
					enemys[k].Seat = l + 1 + 100;
					dicMonsterSeats[enemys[k].Seat] = enemys[k];
					dicMonsterSeatsNew[enemys[k].SeatExcel] = enemys[k];
					enemys[k].Layer = (layerSeats.IndexOf(transform) + 1) * 10;
					break;
				}
			}
		}
	}

	public List<Monster> GetNearMonsters(Monster monster)
	{
		if (monster == null)
		{
			return null;
		}
		List<Monster> list = new List<Monster>();
		int[] array = DicNearPos[(monster.SeatExcel < 100) ? monster.SeatExcel : (monster.SeatExcel - 100)];
		Monster monster2 = null;
		for (int i = 0; i < array.Length; i++)
		{
			monster2 = GetMonsterBySeat((monster.SeatExcel < 100) ? array[i] : (array[i] + 100));
			if (monster2 != null)
			{
				list.Add(monster2);
			}
		}
		return list;
	}

	public List<Monster> GetRowMonsters(Monster monster)
	{
		if (monster == null)
		{
			return null;
		}
		List<Monster> list = new List<Monster>();
		if (monster.SeatExcel < 4)
		{
			tempNum = 0;
		}
		else if (monster.SeatExcel < 6)
		{
			tempNum = 1;
		}
		else
		{
			tempNum = 2;
		}
		int[] array = ListRowPos[tempNum];
		Monster monster2 = null;
		for (int i = 0; i < array.Length; i++)
		{
			monster2 = GetMonsterBySeat((monster.Seat < 100) ? array[i] : (array[i] + 100));
			if (monster2 != null)
			{
				list.Add(monster2);
			}
		}
		return list;
	}

	public Monster GetMonsterBySeat(int seartExcel)
	{
		Monster value = null;
		dicMonsterSeatsNew.TryGetValue(seartExcel, out value);
		return value;
	}

	public Monster GetMonsterBySeatExcel(int seartExcel, bool isEnemy)
	{
		if (isEnemy)
		{
			return GetMonsterBySeat(seartExcel + 100);
		}
		Monster monsterBySeat = GetMonsterBySeat(seartExcel);
		if (monsterBySeat != null)
		{
			return monsterBySeat;
		}
		if (!isEnemy)
		{
			for (int i = 0; i < partnersAddTeam.Count; i++)
			{
				if (partnersAddTeam[i].SeatExcel == seartExcel)
				{
					return partnersAddTeam[i];
				}
			}
		}
		return null;
	}

	private void StartBattle()
	{
		hasEndBattle = false;
		round = 0;
		transPanelSkill.gameObject.SetActive(value: true);
		UpdateSkillUI();
		if (SoundManager.Instance != null)
		{
			this.DelayDoSomething(0.2f, delegate
			{
				SoundManager.Instance.PlayBgMusicFight();
			});
		}
		Invoke("StartTurn", 1f);
	}

	private Monster GetMonsterInParters(int id)
	{
		if (partners != null && partners.Count > 0)
		{
			int count = partners.Count;
			for (int i = 0; i < count; i++)
			{
				if (partners[i].data.id == id)
				{
					return partners[i];
				}
			}
		}
		return null;
	}

	public void ShowBattleResult(bool isWin)
	{
		if (objBattleResult.activeSelf)
		{
			return;
		}
		if (listTeam != null)
		{
			PartnerAttribute partnerAttribute = null;
			Monster monster = null;
			int num = 0;
			_ = playerData.GetPartner(1).id;
			for (int i = 0; i < listTeam.Count; i++)
			{
				num = listTeam[i];
				if (num != 0)
				{
					partnerAttribute = playerData.GetPartnerAttribute(num);
					monster = GetMonsterInParters(num);
					if (monster != null)
					{
						partnerAttribute.hp -= (int)((float)(partnerAttribute.hp - monster.hp) * 0.2f);
						partnerAttribute.mp -= (int)((float)(partnerAttribute.mp - monster.mp) * 0.1f);
					}
					else
					{
						partnerAttribute.hp = (int)((float)partnerAttribute.hp * 0.8f);
						partnerAttribute.mp = (int)((float)partnerAttribute.mp * 0.9f);
					}
				}
			}
		}
		objBattleResult.SetActive(value: true);
		BattleResult.Instance.ShowResult(isWin);
		if (isWin)
		{
			UIManager.Instance.DelayDoSomething(1f, delegate
			{
				List<(ItemUseType, int, int)> awards = MonsterTeam.GetAwards();
				MyDataHelper.Instance.ShowGetAwards(awards);
			});
		}
	}

	private void StartTurn()
	{
		round++;
		textRound.text = $"{round}/{99}";
		if (partners.Count == 0 && (!IsBattleTeamOne || partnersAddTeam.Count == 0))
		{
			ShowBattleResult(isWin: false);
			return;
		}
		if (enemys.Count == 0)
		{
			ShowBattleResult(isWin: true);
			return;
		}
		if (IsBattleTeamOne)
		{
			if (round == 4)
			{
				DoBattleTeamOneRound4();
				return;
			}
			if (round == 5)
			{
				DoBattleTeamOneRound5();
				return;
			}
		}
		listMonstersTurn.Clear();
		listMonstersTurn.AddRange(enemys);
		listMonstersTurn.AddRange(partners);
		listMonstersTurn.Sort(delegate(Monster a, Monster b)
		{
			if (a.data == null)
			{
				return 0;
			}
			return (b.data == null) ? 1 : (a.data.GetBattleAttributeType(PartnerBattleAttributeType.速度) - b.data.GetBattleAttributeType(PartnerBattleAttributeType.速度));
		});
		RunAMonster();
	}

	private void DoBattleTeamOneRound4()
	{
		List<(int, bool, string)> listRound = new List<(int, bool, string)>
		{
			(5, true, "你以为我就这点能耐？"),
			(5, true, "<skillKillGui>"),
			(4, false, "放开…那孩子……")
		};
		DoTalk(listRound);
	}

	private void DoBattleTeamOneRound5()
	{
		List<(int, bool, string)> listRound = new List<(int, bool, string)>
		{
			(5, false, "<flyShow>"),
			(5, true, "阁下何人？"),
			(5, false, "你不必知道。"),
			(5, true, "阁下可曾听闻西虎北豺？"),
			(5, true, "今日我兄弟俱在，你未必是我们对手！"),
			(5, false, "无需多言。"),
			(5, true, "那，就请阁下上路吧！"),
			(5, true, "<skill>"),
			(5, false, "<skillKillGui>")
		};
		DoTalk(listRound);
	}

	private void DoTalk(List<(int, bool, string)> listRound)
	{
		if (listRound.Count == 0)
		{
			StartTurn();
			return;
		}
		(int, bool, string) tuple = listRound[0];
		listRound.RemoveAt(0);
		Monster monster = GetMonsterBySeatExcel(tuple.Item1, tuple.Item2);
		if (monster != null)
		{
			if (tuple.Item3.Equals("<show>"))
			{
				if (tuple.Item2)
				{
					enemys.Add(monster);
				}
				else
				{
					partners.Add(monster);
					partnersAddTeam.Remove(monster);
				}
				InitMonsters();
				monster._gameObject.SetActive(value: true);
				this.DelayDoSomething(0.2f, delegate
				{
					DoTalk(listRound);
				});
			}
			else if (tuple.Item3.Equals("<flyShow>"))
			{
				if (tuple.Item2)
				{
					enemys.Add(monster);
				}
				else
				{
					partners.Add(monster);
					partnersAddTeam.Remove(monster);
				}
				monster._gameObject.SetActive(value: true);
				InitMonsters();
				Vector3 vector = monster.BattlePos();
				monster._transform.localPosition = new Vector3(-7f, 4.6f, 0f);
				GSpineAnimationData spineAnimationData = monster.spineAnimationData;
				GSpineAnimationItem spineAnimationItem = spineAnimationData.GetSpineAnimationItem(spineAnimationData.tiaoru);
				Vector3 position = monster._transform.position;
				Vector3 vector2 = position + (vector - position) * 0.5f;
				vector2.Set(vector2.x, vector2.y + 1.2f, vector2.z);
				Vector3[] path = new Vector3[3] { position, vector2, vector };
				monster._transform.DOPath(path, (float)spineAnimationItem.total * tickTime, PathType.CatmullRom, PathMode.TopDown2D).OnComplete(delegate
				{
					this.DelayDoSomething(0.3f, delegate
					{
						DoTalk(listRound);
					});
				});
				monster.PlayTiaoRu2(delegate
				{
					monster.PlayIdle();
				});
			}
			else if (tuple.Item3.Equals("<skillKillGui>"))
			{
				PlayAttak(monster, isSkill: true, isKill: true, delegate
				{
					DoTalk(listRound);
				});
			}
			else if (tuple.Item3.Equals("<skill>"))
			{
				PlayAttak(monster, isSkill: true, isKill: false, delegate
				{
					DoTalk(listRound);
				});
			}
			else
			{
				monster.ShowTalk(tuple.Item3, delegate
				{
					DoTalk(listRound);
				});
			}
		}
		else
		{
			DoTalk(listRound);
		}
	}

	private float ComputeValue(string tempStr, MonsterData monsterData, MonsterData targetData)
	{
		if (targetData != null)
		{
			MatchCollection matchCollection = tempStr.RegexMatchs("(?<![a-zA-Z])target[a-zA-Z]+");
			if (matchCollection != null)
			{
				for (int i = 0; i < matchCollection.Count; i++)
				{
					partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection[i].Value.Substring(6));
					if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
					{
						tempNum = targetData.GetBattleAttributeType(partnerBattleAttributeType);
						tempStr = tempStr.ReplaceTrueStr(matchCollection[i].Value, tempNum.ToString());
					}
				}
			}
		}
		MatchCollection matchCollection2 = tempStr.RegexMatchsZiMu();
		if (matchCollection2 != null)
		{
			for (int j = 0; j < matchCollection2.Count; j++)
			{
				partnerBattleAttributeType = Singleton<GDataManager>.Instance.GetPartnerBattleAttributeTypeByText(matchCollection2[j].Value);
				if (partnerBattleAttributeType != PartnerBattleAttributeType.未知)
				{
					tempNum = monsterData.GetBattleAttributeType(partnerBattleAttributeType);
					tempStr = tempStr.ReplaceTrueStr(matchCollection2[j].Value, tempNum.ToString());
				}
			}
		}
		return tempStr.ComputeFloat();
	}

	private bool IsSkillInQueue(Monster monster, WuxueItemData wuxueItemData)
	{
		for (int i = 0; i < queueUseSkill.Count; i++)
		{
			if (queueUseSkill[i].Item1 == monster && queueUseSkill[i].Item2 == wuxueItemData)
			{
				return true;
			}
		}
		return false;
	}

	private void RegisterOnJumpGuide()
	{
		EventSystem.Bind(EventName.OnJumpGuide, OnJumpGuide);
	}

	private void OnJumpGuide()
	{
		guideBatleType = GuideBatle.None;
		EventSystem.UnBind(EventName.OnJumpGuide, OnJumpGuide);
		RunAMonster();
	}

	private bool AddAutoSkill()
	{
		if (queueUseSkill == null)
		{
			queueUseSkill = new List<(Monster, WuxueItemData)>();
		}
		if (guideBatleType != GuideBatle.None)
		{
			if ((guideBatleType & GuideBatle.guideOnGuide) == GuideBatle.guideOnGuide)
			{
				guideBatleType ^= GuideBatle.guideOnGuide;
				return true;
			}
			if (monsterPlayer != null)
			{
				if ((guideBatleType & GuideBatle.guideSkill) == GuideBatle.guideSkill)
				{
					canUseSkillIndex = monsterPlayer.GetCanUseSkillIndex();
					if (canUseSkillIndex > -1)
					{
						RegisterOnJumpGuide();
						GamePlaySingleton<GuideManager>.Instance.StartGuide(1601);
						return false;
					}
				}
				else if ((guideBatleType & GuideBatle.guideAutoSkill) == GuideBatle.guideAutoSkill)
				{
					guideBatleType ^= GuideBatle.guideAutoSkill;
					playerData.GuideAutoSkill = true;
					GamePlaySingleton<GuideManager>.Instance.StartGuide(1651);
				}
			}
		}
		if (listMonstersTurn.Count > 0)
		{
			Monster monster = null;
			for (int i = 0; i < listMonstersTurn.Count; i++)
			{
				monster = listMonstersTurn[i];
				wuxueItemDataTemp = null;
				if (!partners.Contains(monster) || playerData.GetAutoSkillById(monster.data.id))
				{
					canUseSkillIndex = monster.GetCanUseSkillIndex();
					if (canUseSkillIndex > -1)
					{
						wuxueItemDataTemp = monster.listWuxueItem[canUseSkillIndex];
					}
					if (wuxueItemDataTemp != null && !IsSkillInQueue(monster, wuxueItemDataTemp))
					{
						queueUseSkill.Add((monster, wuxueItemDataTemp));
					}
				}
			}
		}
		return true;
	}

	public void RunAMonster()
	{
		if (hasEndBattle)
		{
			return;
		}
		if (partners.Count == 0)
		{
			Debug.LogError("敌人胜利");
			ShowBattleResult(isWin: false);
		}
		else if (enemys.Count == 0)
		{
			Debug.LogError("我方胜利");
			ShowBattleResult(isWin: true);
		}
		else
		{
			if (!AddAutoSkill())
			{
				return;
			}
			hasBreakShanbi = false;
			hasBreakGeDange = false;
			partnerUseSkill = null;
			wuxueItemDataUse = null;
			if (queueUseSkill != null && queueUseSkill.Count > 0)
			{
				(Monster, WuxueItemData) tuple = queueUseSkill[0];
				queueUseSkill.RemoveAt(0);
				(partnerUseSkill, _) = tuple;
				if (partnerUseSkill.IsDead())
				{
					RunAMonster();
					return;
				}
				wuxueItemDataUse = tuple.Item2;
			}
			if (listMonstersTurn.Count > 0 || partnerUseSkill != null)
			{
				Monster partner = partnerUseSkill;
				if (partner == null)
				{
					partner = listMonstersTurn[listMonstersTurn.Count - 1];
					listMonstersTurn.RemoveAt(listMonstersTurn.Count - 1);
				}
				hasShanbi = false;
				Monster target = null;
				if (partners.Contains(partner))
				{
					target = GetMonsterNearest(partner.Seat);
				}
				else
				{
					target = GetMonsterNearest(partner.Seat);
				}
				target.SetLayer(target.Layer);
				if (DOTween.IsTweening(partner._transform))
				{
					DOTween.Kill(partner._transform);
					partner.SetLayer(partner.Layer);
				}
				Vector3 pos = partner.BattlePos();
				Vector3 vector = target.BattlePos();
				int num = ((target.Layer > partner.Layer) ? target.Layer : partner.Layer);
				num = (num / 90 + 1) * 90 + 1;
				partner.SetLayer(num);
				GSpineAnimationData spineData = partner.spineAnimationData;
				GSpineAnimationData spineDataTarget = target.spineAnimationData;
				GSpineAnimationItem spineAnimationItem = spineData.GetSpineAnimationItem(spineData.yidong);
				canUseSkillIndex = -1;
				if (wuxueItemDataUse != null)
				{
					canUseSkillIndex = partner.listWuxueItem.IndexOf(wuxueItemDataUse);
				}
				if (canUseSkillIndex > -1 || wuxueItemDataUse != null)
				{
					if (wuxueItemDataUse == null)
					{
						wuxueItemDataUse = partner.listWuxueItem[canUseSkillIndex];
					}
					attackDistanceSkill = spineData.distance;
					Vector3 endValue = new Vector3((pos.x - vector.x >= distanceOffset) ? (vector.x + attackDistanceSkill) : (vector.x - attackDistanceSkill), vector.y, vector.z);
					partner._transform.DOMove(endValue, (float)spineAnimationItem.total * tickTime).OnComplete(delegate
					{
						partner.PlaySkillTalk(wuxueItemDataUse, delegate
						{
							GSpineAnimationItem gSpineAnimationItem = null;
							gSpineAnimationItem = (string.IsNullOrEmpty(wuxueItemDataUse.jineng) ? spineData.GetSpineAnimationItem(spineData.jineng) : spineData.GetSpineAnimationItem(wuxueItemDataUse.jineng));
							int[] skillAttackTimes = gSpineAnimationItem.skillAttackTimes;
							_ = skillAttackTimes[0];
							partner.DelayDoSomething((float)gSpineAnimationItem.total * tickTime, delegate
							{
								partner.UseSkillIndex(canUseSkillIndex);
								partner._transform.DOMove(pos, (float)spineData.GetSpineAnimationItem(spineData.tiaohui).total * tickTime).OnComplete(delegate
								{
									partner.SetLayer(partner.Layer);
									partner.PlayIdle();
								});
								partner.PlayJumpBack();
								this.DelayDoSomething(0.06f, delegate
								{
									RunAMonster();
								});
							});
							partner.PlaySkill(gSpineAnimationItem.name);
							OnSkill(wuxueItemDataUse, 0, skillAttackTimes, partner, target, gSpineAnimationItem);
						});
						UpdateSkillUI();
					});
					partner.PlayMove();
					return;
				}
				if (string.IsNullOrWhiteSpace(spineData.GongJi1))
				{
					RunAMonster();
					return;
				}
				attackDistance = spineData.distance;
				Vector3 endValue2 = new Vector3((pos.x - vector.x >= distanceOffset) ? (vector.x + attackDistance) : (vector.x - attackDistance), vector.y, vector.z);
				int atkValue = partner.data.GetAttackValue();
				partner._transform.DOMove(endValue2, (float)spineAnimationItem.total * tickTime).OnComplete(delegate
				{
					GSpineAnimationItem spineAnimationItem2 = spineData.GetSpineAnimationItem(spineData.GongJi1);
					PlaySoundByAnimationName(spineAnimationItem2.name, partner._gameObject);
					int attackFrame = spineAnimationItem2.attackFrame;
					partner.DelayDoSomething((float)spineAnimationItem2.total * tickTime, delegate
					{
						partner._transform.DOMove(pos, (float)spineData.GetSpineAnimationItem(spineData.tiaohui).total * tickTime).OnComplete(delegate
						{
							partner.SetLayer(partner.Layer);
							partner.PlayIdle();
						});
						partner.PlayJumpBack();
						OnEndActionRound();
						this.DelayDoSomething(0.06f, delegate
						{
							bool flag = false;
							_ = partner.data.id;
							_ = 1;
							if (!hasShanbi && partner.listOnHurt != null && partner.listOnHurt.Count > 0)
							{
								for (int i = 0; i < partner.listOnHurt.Count; i++)
								{
									listTempStr = partner.listOnHurt[i];
									if (listTempStr[1].Equals("atkAgainRate", StringComparison.CurrentCultureIgnoreCase))
									{
										tempFloat = ComputeValue(listTempStr[2], partner.data, target.data);
										if (UnityEngine.Random.Range(0f, 1f) <= tempFloat)
										{
											flag = true;
											listMonstersTurn.Insert(0, partner);
											partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
											{
												RunAMonster();
											});
											break;
										}
									}
									else if (listTempStr[1].Equals("clearCD", StringComparison.CurrentCultureIgnoreCase))
									{
										tempFloat = ComputeValue(listTempStr[3], partner.data, target.data);
										if (UnityEngine.Random.Range(0f, 1f) <= tempFloat)
										{
											flag = true;
											partner.ClearCD(listTempStr[2].ToInt() - 1);
											partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
											{
												RunAMonster();
											});
											UpdateSkillUI();
											break;
										}
									}
									else if (listTempStr[1].Equals("AddTargetBackCD", StringComparison.CurrentCultureIgnoreCase))
									{
										tempFloat = ComputeValue(listTempStr[3], partner.data, target.data);
										if (UnityEngine.Random.Range(0f, 1f) <= tempFloat)
										{
											flag = true;
											target.AddRound(listTempStr[2].ToInt());
											UpdateSkillUI();
											partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
											{
												RunAMonster();
											});
											break;
										}
									}
									else if (listTempStr[1].Equals("AddMP", StringComparison.CurrentCultureIgnoreCase))
									{
										tempFloat = ComputeValue(listTempStr[2], partner.data, target.data);
										flag = true;
										partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
										{
											partner.AddMP((int)tempFloat);
											UpdateSkillUI();
											RunAMonster();
										});
									}
									else if (listTempStr[1].Equals("rate", StringComparison.CurrentCultureIgnoreCase))
									{
										rate = listTempStr[2].ToFloat();
										tempFloat = UnityEngine.Random.Range(0f, 1f);
										if (rate >= tempFloat)
										{
											if (listTempStr[3].Equals("AddBuff"))
											{
												int num2 = listTempStr[4].ToInt();
												int num3 = listTempStr[listTempStr.Count - 2].ToInt();
												Debug.LogError($"AddBuff:{num3}");
												if (num2 > 0)
												{
													if (num3 < 1)
													{
														num3 = 1;
													}
													target.AddBuff(num2, num3);
												}
											}
											else if (listTempStr[3].Equals("AddMP", StringComparison.CurrentCultureIgnoreCase))
											{
												tempFloat = ComputeValue(listTempStr[2], partner.data, target.data);
												flag = true;
												partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
												{
													partner.AddMP((int)tempFloat);
													UpdateSkillUI();
													RunAMonster();
												});
											}
											else if (listTempStr[3].Equals("attakAgain", StringComparison.CurrentCultureIgnoreCase))
											{
												partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
												{
													if (listTempStr[4].Equals("useSkill", StringComparison.CurrentCultureIgnoreCase))
													{
														int id = listTempStr[5].ToInt();
														if (queueUseSkill != null)
														{
															wuxueItemDataTemp = Singleton<GDataManager>.Instance.GetWuxueItemData(id);
															if (wuxueItemDataTemp != null)
															{
																queueUseSkill.Add((partner, wuxueItemDataTemp));
															}
														}
													}
													else
													{
														listMonstersTurn.Insert(0, partner);
													}
												});
											}
											else if (listTempStr[3].Equals("AddTargetMp", StringComparison.CurrentCultureIgnoreCase))
											{
												tempFloat = ComputeValue(listTempStr[4], partner.data, target.data);
												flag = true;
												partner.ShowTalk(listTempStr[listTempStr.Count - 1], delegate
												{
													target.AddMP((int)tempFloat);
													UpdateSkillUI();
													RunAMonster();
												});
											}
											else if (listTempStr[3].Equals("hurt", StringComparison.CurrentCultureIgnoreCase))
											{
												tempFloat = ComputeValue(listTempStr[4], partner.data, target.data);
												addRealHurt = (int)tempFloat;
											}
											else if (listTempStr[3].Equals("attack", StringComparison.CurrentCultureIgnoreCase))
											{
												tempFloat = ComputeValue(listTempStr[4], partner.data, target.data);
												atkValue += (int)tempFloat;
											}
										}
									}
								}
							}
							if (!flag)
							{
								RunAMonster();
							}
						});
					});
					partner.PlayNormalAttak();
					if (target.data.CanShanBi(partner.data) && !string.IsNullOrWhiteSpace(spineDataTarget.shanbi))
					{
						hasShanbi = true;
						GSpineAnimationItem spineAnimationItem3 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.shanbi);
						delayTick = 0;
						if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中)
						{
							delayTick = 0;
						}
						else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中前)
						{
							delayTick = attackFrame - spineAnimationItem3.frame;
						}
						else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中后)
						{
							delayTick = attackFrame + spineAnimationItem3.frame;
						}
						if (delayTick < 0)
						{
							delayTick = 0;
						}
						hasBreakShanbi = partner.data.CanBreakShanBi();
						target.DelayDoSomething(tickTime * (float)delayTick, delegate
						{
							target.PlayShanbi();
						});
						target.DelayDoSomething(tickTime * (float)attackFrame, delegate
						{
							PlaySound(target._gameObject, "闪避");
							MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.闪避, target.transCanvas, 0);
							if (hasBreakShanbi)
							{
								MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破闪避, partner.transCanvas, 0);
								target.PlayIdle();
							}
						});
						if (!hasBreakShanbi)
						{
							return;
						}
					}
					int gedange = 0;
					bool baoji = partner.data.CanBaoJi(target.data);
					if (target.data.CanGeDang(partner.data) && !string.IsNullOrEmpty(spineDataTarget.GeDang))
					{
						gedange = target.data.GetBattleAttributeType(PartnerBattleAttributeType.格挡);
						hasBreakGeDange = partner.data.CanBreakGeDang();
						_ = hasBreakGeDange;
						GSpineAnimationItem spineAnimationItem4 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.GeDang);
						delayTick = 0;
						if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中)
						{
							delayTick = attackFrame;
						}
						else if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中前)
						{
							delayTick = attackFrame - spineAnimationItem4.frame;
						}
						else if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中后)
						{
							delayTick = attackFrame + spineAnimationItem4.frame;
						}
						if (delayTick < 0)
						{
							delayTick = 0;
						}
						target.DelayDoSomething(tickTime * (float)delayTick, delegate
						{
							target.PlayGeDang();
						});
					}
					else if (!string.IsNullOrWhiteSpace(spineDataTarget.shouji))
					{
						GSpineAnimationItem spineAnimationItem5 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.shouji);
						if (spineAnimationItem5 != null)
						{
							delayTick = 0;
							if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中)
							{
								delayTick = attackFrame;
							}
							else if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中前)
							{
								delayTick = attackFrame - spineAnimationItem5.frame;
							}
							else if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中后)
							{
								delayTick = attackFrame + spineAnimationItem5.frame;
							}
							if (delayTick < 0)
							{
								delayTick = 0;
							}
							target.DelayDoSomething(tickTime * (float)delayTick, delegate
							{
								target.PlayHurt();
							});
						}
					}
					target.DelayDoSomething(tickTime * (float)attackFrame, delegate
					{
						if (hasBreakGeDange)
						{
							MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破格挡, partner.transCanvas, 0);
						}
						if (atkValue <= 0)
						{
							atkValue = 1;
						}
						if (gedange > 0)
						{
							PlaySound(target._gameObject, "格挡");
						}
						else
						{
							PlaySound(target._gameObject, "钝器击中");
						}
						target.OnAttack(atkValue, baoji, gedange, partner.data, isKill: false, null, addRealHurt);
						if (target.IsDead())
						{
							OnTargetDead(target, partner);
						}
					});
				});
				partner.PlayMove();
			}
			else
			{
				EndTurn();
			}
		}
	}

	private void PlayAttak(Monster partner, bool isSkill, bool isKill, Action callback)
	{
		if (partner == null)
		{
			callback?.Invoke();
			return;
		}
		Monster target = null;
		if (partners.Contains(partner))
		{
			target = GetMonsterNearest(partner.Seat);
		}
		else
		{
			target = GetMonsterNearest(partner.Seat);
		}
		bool hasBreakShanbi = false;
		bool hasBreakGeDange = false;
		_ = listMonstersTurn.Count;
		hasShanbi = false;
		Vector3 pos = partner.BattlePos();
		Vector3 vector = target.BattlePos();
		target.SetLayer(target.Layer);
		int num = ((target.Layer > partner.Layer) ? target.Layer : partner.Layer);
		num = (num / 90 + 1) * 90 + 1;
		partner.SetLayer(num);
		GSpineAnimationData spineData = partner.spineAnimationData;
		GSpineAnimationData spineDataTarget = target.spineAnimationData;
		GSpineAnimationItem spineAnimationItem = spineData.GetSpineAnimationItem(spineData.yidong);
		if (isSkill)
		{
			canUseSkillIndex = 0;
			WuxueItemData wuxueItemDataUse = partner.listWuxueItem[canUseSkillIndex];
			attackDistanceSkill = spineData.distance;
			Vector3 endValue = new Vector3((pos.x - vector.x >= distanceOffset) ? (vector.x + attackDistanceSkill) : (vector.x - attackDistanceSkill), vector.y, vector.z);
			partner._transform.DOMove(endValue, (float)spineAnimationItem.total * tickTime).OnComplete(delegate
			{
				partner.PlaySkillTalk(wuxueItemDataUse, delegate
				{
					GSpineAnimationItem spineAnimationItem2 = spineData.GetSpineAnimationItem(spineData.jineng);
					int[] skillAttackTimes = spineAnimationItem2.skillAttackTimes;
					_ = skillAttackTimes[0];
					partner.DelayDoSomething((float)spineAnimationItem2.total * tickTime, delegate
					{
						partner._transform.DOMove(pos, (float)spineData.GetSpineAnimationItem(spineData.tiaohui).total * tickTime).OnComplete(delegate
						{
							partner.SetLayer(partner.Layer);
							partner.PlayIdle();
						});
						partner.PlayJumpBack();
						this.DelayDoSomething(0.06f, delegate
						{
							callback?.Invoke();
						});
					});
					partner.PlaySkill(spineAnimationItem2.name);
					OnSkill(wuxueItemDataUse, 0, skillAttackTimes, partner, target, spineAnimationItem2, isKill);
				});
				UpdateSkillUI();
			});
			partner.PlayMove();
			return;
		}
		if (string.IsNullOrWhiteSpace(spineData.GongJi1))
		{
			RunAMonster();
			return;
		}
		attackDistance = spineData.distance;
		Vector3 endValue2 = new Vector3((pos.x - vector.x >= distanceOffset) ? (vector.x + attackDistance) : (vector.x - attackDistance), vector.y, vector.z);
		partner._transform.DOMove(endValue2, (float)spineAnimationItem.total * tickTime).OnComplete(delegate
		{
			GSpineAnimationItem spineAnimationItem2 = spineData.GetSpineAnimationItem(spineData.GongJi1);
			PlaySoundByAnimationName(spineAnimationItem2.name, partner._gameObject);
			int attackFrame = spineAnimationItem2.attackFrame;
			partner.DelayDoSomething((float)spineAnimationItem2.total * tickTime, delegate
			{
				partner._transform.DOMove(pos, (float)spineData.GetSpineAnimationItem(spineData.tiaohui).total * tickTime).OnComplete(delegate
				{
					partner.SetLayer(partner.Layer);
					partner.PlayIdle();
				});
				partner.PlayJumpBack();
				OnEndActionRound();
				this.DelayDoSomething(0.06f, delegate
				{
					callback?.Invoke();
				});
			});
			partner.PlayNormalAttak();
			if (target.data.CanShanBi(partner.data) && !string.IsNullOrWhiteSpace(spineDataTarget.shanbi))
			{
				hasShanbi = true;
				GSpineAnimationItem spineAnimationItem3 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.shanbi);
				delayTick = 0;
				if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中)
				{
					delayTick = 0;
				}
				else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中前)
				{
					delayTick = attackFrame - spineAnimationItem3.frame;
				}
				else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中后)
				{
					delayTick = attackFrame + spineAnimationItem3.frame;
				}
				if (delayTick < 0)
				{
					delayTick = 0;
				}
				hasBreakShanbi = partner.data.CanBreakShanBi();
				target.DelayDoSomething(tickTime * (float)delayTick, delegate
				{
					target.PlayShanbi();
				});
				target.DelayDoSomething(tickTime * (float)attackFrame, delegate
				{
					PlaySound(target._gameObject, "闪避");
					MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.闪避, target.transCanvas, 0);
					if (hasBreakShanbi)
					{
						MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破闪避, partner.transCanvas, 0);
						target.PlayIdle();
					}
				});
				if (!hasBreakShanbi)
				{
					return;
				}
			}
			int atkValue = partner.data.GetAttackValue();
			int gedange = 0;
			bool baoji = partner.data.CanBaoJi(target.data);
			if (target.data.CanGeDang(partner.data) && !string.IsNullOrEmpty(spineDataTarget.GeDang))
			{
				gedange = target.data.GetBattleAttributeType(PartnerBattleAttributeType.格挡);
				hasBreakGeDange = partner.data.CanBreakGeDang();
				_ = hasBreakGeDange;
				GSpineAnimationItem spineAnimationItem4 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.GeDang);
				delayTick = 0;
				if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中)
				{
					delayTick = attackFrame;
				}
				else if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中前)
				{
					delayTick = attackFrame - spineAnimationItem4.frame;
				}
				else if (spineAnimationItem4.playTime == GSpineAnimationItem.PlayTime.击中后)
				{
					delayTick = attackFrame + spineAnimationItem4.frame;
				}
				if (delayTick < 0)
				{
					delayTick = 0;
				}
				target.DelayDoSomething(tickTime * (float)delayTick, delegate
				{
					target.PlayGeDang();
				});
			}
			else if (!string.IsNullOrWhiteSpace(spineDataTarget.shouji))
			{
				GSpineAnimationItem spineAnimationItem5 = spineDataTarget.GetSpineAnimationItem(spineDataTarget.shouji);
				if (spineAnimationItem5 != null)
				{
					delayTick = 0;
					if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中)
					{
						delayTick = attackFrame;
					}
					else if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中前)
					{
						delayTick = attackFrame - spineAnimationItem5.frame;
					}
					else if (spineAnimationItem5.playTime == GSpineAnimationItem.PlayTime.击中后)
					{
						delayTick = attackFrame + spineAnimationItem5.frame;
					}
					if (delayTick < 0)
					{
						delayTick = 0;
					}
					target.DelayDoSomething(tickTime * (float)delayTick, delegate
					{
						target.PlayHurt();
					});
				}
			}
			target.DelayDoSomething(tickTime * (float)attackFrame, delegate
			{
				if (hasBreakGeDange)
				{
					MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破格挡, partner.transCanvas, 0);
				}
				if (atkValue <= 0)
				{
					atkValue = 1;
				}
				if (gedange > 0)
				{
					PlaySound(target._gameObject, "格挡");
				}
				else
				{
					PlaySound(target._gameObject, "钝器击中");
				}
				target.OnAttack(atkValue, baoji, gedange, partner.data, isKill);
				if (target.IsDead())
				{
					OnTargetDead(target, partner);
				}
			});
		});
		partner.PlayMove();
	}

	private void SkillOnSkill(WuxueItemData wuxueItemDataUse, int skillIndex, int[] skillAttackFrames, Monster partner, Monster target, GSpineAnimationItem jinengAttack)
	{
	}

	private void PlaySoundByAnimationName(string animationName, GameObject _gameObject)
	{
		if (animationName.StartsWith("Q"))
		{
			PlaySound(_gameObject, "拳");
		}
		else if (animationName.StartsWith("Chang"))
		{
			PlaySound(_gameObject, "棍");
		}
		else if (animationName.StartsWith("J"))
		{
			PlaySound(_gameObject, "剑");
		}
		else if (animationName.StartsWith("D"))
		{
			PlaySound(_gameObject, "刀");
		}
		else
		{
			PlaySound(_gameObject, "鞭打");
		}
	}

	private void OnSkill(WuxueItemData wuxueItemDataUse, int skillIndex, int[] skillAttackFrames, Monster partner, Monster target, GSpineAnimationItem jinengAttack, bool isKill = false, bool isOnSkill = true)
	{
		if (skillIndex >= skillAttackFrames.Length)
		{
			return;
		}
		if (skillIndex == 0 && isOnSkill)
		{
			addRealHurt = 0;
			_ = partner.data.id;
			_ = 1;
			if (partner.listOnSkill != null && partner.listOnSkill.Count > 0)
			{
				for (int i = 0; i < partner.listOnSkill.Count; i++)
				{
					listSkill = partner.listOnSkill[i];
					if (listSkill == null || listSkill.Count <= 3)
					{
						continue;
					}
					skillId = listSkill[1].ToInt();
					if (listSkill[2].Equals("AddHurt") && skillId == wuxueItemDataUse.id)
					{
						tempFloat = ComputeValue(listSkill[3], partner.data, target.data);
						addRealHurt = (int)tempFloat;
						partner.ShowTalk(listSkill[listSkill.Count - 1], null);
					}
					else if (listSkill[2].Equals("hurtRow") && skillId == wuxueItemDataUse.id)
					{
						partner.ShowTalk(listSkill[listSkill.Count - 1], null);
						List<Monster> rowMonsters = GetRowMonsters(target);
						if (rowMonsters != null && rowMonsters.Count > 1)
						{
							if (rowMonsters.Count > 1 && rowMonsters[0] != target)
							{
								rowMonsters.Reverse();
							}
							for (int j = 0; j < rowMonsters.Count; j++)
							{
								OnSkill(wuxueItemDataUse, skillIndex, skillAttackFrames, partner, rowMonsters[j], jinengAttack, isKill: false, isOnSkill: false);
							}
							return;
						}
					}
					else if (listSkill[2].Equals("hurtNear") && skillId == wuxueItemDataUse.id)
					{
						partner.ShowTalk(listSkill[listSkill.Count - 1], null);
						List<Monster> monsters = GetNearMonsters(target);
						if (monsters == null || monsters.Count <= 0)
						{
							continue;
						}
						int num = skillAttackFrames[0];
						target.DelayDoSomething(tickTime * (float)num, delegate
						{
							for (int k = 0; k < monsters.Count; k++)
							{
								tempFloat = ComputeValue(listSkill[3], partner.data, monsters[k].data);
								monsters[k].OnlyRealHurt((int)tempFloat);
								OnTargetDead(monsters[k], partner);
							}
						});
					}
					else if (listSkill[2].Equals("AddBuff") && skillId == wuxueItemDataUse.id)
					{
						if (listSkill.Count <= 5)
						{
							continue;
						}
						int num2 = 0;
						num2 = listSkill[3].ToInt();
						int num3 = listSkill[listSkill.Count - 2].ToInt();
						Debug.LogError($"AddBuff:{num3}");
						if (num2 > 0)
						{
							if (num3 < 1)
							{
								num3 = 1;
							}
							target.AddBuff(num2, num3);
						}
						partner.ShowTalk(listSkill[listSkill.Count - 1], null);
					}
					else
					{
						if (!listSkill[2].Equals("rate", StringComparison.CurrentCultureIgnoreCase))
						{
							continue;
						}
						rate = listSkill[3].ToFloat();
						tempFloat = UnityEngine.Random.Range(0f, 1f);
						if (!(rate >= tempFloat) || !listSkill[4].Equals("AddBuff"))
						{
							continue;
						}
						int num4 = listSkill[5].ToInt();
						int num5 = listSkill[listSkill.Count - 2].ToInt();
						Debug.LogError($"AddBuff:{num5}");
						if (num4 > 0)
						{
							if (num5 < 1)
							{
								num5 = 1;
							}
							target.AddBuff(num4, num5);
						}
					}
				}
			}
		}
		bool isEnd = false;
		if (isKill && skillIndex >= skillAttackFrames.Length - 1)
		{
			isEnd = true;
		}
		PlaySoundByAnimationName(jinengAttack.name, partner._gameObject);
		bool hasBreakShanbi = false;
		bool hasBreakGeDange = false;
		int num6 = skillAttackFrames[skillIndex];
		if (skillIndex > 0)
		{
			num6 -= skillAttackFrames[skillIndex - 1];
		}
		GSpineAnimationData spineAnimationData = partner.spineAnimationData;
		GSpineAnimationData spineAnimationData2 = target.spineAnimationData;
		spineAnimationData.GetSpineAnimationItem(spineAnimationData.yidong);
		if (!isEnd && target.data.CanShanBi(partner.data) && !string.IsNullOrWhiteSpace(spineAnimationData2.shanbi))
		{
			hasShanbi = true;
			GSpineAnimationItem spineAnimationItem = spineAnimationData2.GetSpineAnimationItem(spineAnimationData2.shanbi);
			delayTick = 0;
			if (spineAnimationItem.playTime == GSpineAnimationItem.PlayTime.击中)
			{
				delayTick = 0;
			}
			else if (spineAnimationItem.playTime == GSpineAnimationItem.PlayTime.击中前)
			{
				delayTick = num6 - spineAnimationItem.frame;
			}
			else if (spineAnimationItem.playTime == GSpineAnimationItem.PlayTime.击中后)
			{
				delayTick = num6 + spineAnimationItem.frame;
			}
			if (delayTick < 0)
			{
				delayTick = 0;
			}
			hasBreakShanbi = partner.data.CanBreakShanBi();
			target.DelayDoSomething(tickTime * (float)delayTick, delegate
			{
				target.PlayShanbi();
			});
			this.DelayDoSomething(tickTime * (float)num6, delegate
			{
				PlaySound(target._gameObject, "闪避");
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.闪避, target.transCanvas, 0);
				if (hasBreakShanbi)
				{
					MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破闪避, partner.transCanvas, 0);
					target.PlayIdle();
				}
				else
				{
					OnSkill(wuxueItemDataUse, skillIndex + 1, skillAttackFrames, partner, target, jinengAttack, isKill);
				}
			});
			if (!hasBreakShanbi)
			{
				return;
			}
		}
		int atkValue = partner.data.GetAttackValue();
		int gedange = 0;
		bool baoji = partner.data.CanBaoJi(target.data);
		if (target.data.CanGeDang(partner.data) && !string.IsNullOrEmpty(spineAnimationData2.GeDang))
		{
			gedange = target.data.GetBattleAttributeType(PartnerBattleAttributeType.格挡);
			hasBreakGeDange = partner.data.CanBreakGeDang();
			_ = hasBreakGeDange;
			GSpineAnimationItem spineAnimationItem2 = spineAnimationData2.GetSpineAnimationItem(spineAnimationData2.GeDang);
			delayTick = 0;
			if (spineAnimationItem2.playTime == GSpineAnimationItem.PlayTime.击中)
			{
				delayTick = num6;
			}
			else if (spineAnimationItem2.playTime == GSpineAnimationItem.PlayTime.击中前)
			{
				delayTick = num6 - spineAnimationItem2.frame;
			}
			else if (spineAnimationItem2.playTime == GSpineAnimationItem.PlayTime.击中后)
			{
				delayTick = num6 + spineAnimationItem2.frame;
			}
			if (delayTick < 0)
			{
				delayTick = 0;
			}
			target.DelayDoSomething(tickTime * (float)delayTick, delegate
			{
				target.PlayGeDang();
			});
		}
		else
		{
			bool shouJi = true;
			if (wuxueItemDataUse != null && wuxueItemDataUse.Whirlwind)
			{
				shouJi = false;
			}
			GSpineAnimationItem spineAnimationItem3 = spineAnimationData2.GetSpineAnimationItem(shouJi ? spineAnimationData2.shouji : spineAnimationData2.jifei);
			delayTick = 0;
			if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中)
			{
				delayTick = num6;
			}
			else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中前)
			{
				delayTick = num6 - spineAnimationItem3.frame;
			}
			else if (spineAnimationItem3.playTime == GSpineAnimationItem.PlayTime.击中后)
			{
				delayTick = num6 + spineAnimationItem3.frame;
			}
			if (delayTick < 0)
			{
				delayTick = 0;
			}
			target.DelayDoSomething(tickTime * (float)delayTick, delegate
			{
				if (shouJi)
				{
					target.PlayHurt();
				}
				else
				{
					target.PlayJifei();
				}
			});
		}
		this.DelayDoSomething(tickTime * (float)num6, delegate
		{
			if (hasBreakGeDange)
			{
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.破格挡, partner.transCanvas, 0);
			}
			if (atkValue <= 0)
			{
				atkValue = 1;
			}
			if (gedange > 0)
			{
				PlaySound(target._gameObject, "格挡");
			}
			else
			{
				PlaySound(target._gameObject, "钝器击中");
			}
			target.OnAttack(atkValue, baoji, gedange, partner.data, isEnd, wuxueItemDataUse, addRealHurt);
			if (target.IsDead())
			{
				OnTargetDead(target, partner);
			}
			else
			{
				OnSkill(wuxueItemDataUse, skillIndex + 1, skillAttackFrames, partner, target, jinengAttack, isKill);
			}
		});
	}

	private void OnTargetDead(Monster target, Monster partner)
	{
		if (!target.IsDead())
		{
			return;
		}
		if (partners.Remove(target))
		{
			UpdateSkillUI();
			dicMonsterSeatsNew.Remove(target.SeatExcel);
		}
		else
		{
			enemys.Remove(target);
			dicMonsterSeatsNew.Remove(target.SeatExcel + 100);
		}
		dicMonsterSeats.Remove(target.Seat);
		listMonstersTurn.Remove(target);
		if (target.IsPalyer && IsBattleTeamOne)
		{
			partnersAddTeam.Add(target);
			target.PlayGui(delegate
			{
				target.PlayGuiIdle();
			});
			return;
		}
		PlaySound(target._gameObject, "男死亡");
		target.PlayDead(delegate
		{
			target.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(target.gameObject, 1f);
		});
	}

	private void PlaySound(GameObject obj, string sound)
	{
		if (!(SoundManager.Instance == null) && !(obj == null) && !string.IsNullOrEmpty(sound))
		{
			SoundManager.Instance.PlaySoundOnOjbect(obj, sound);
		}
	}

	private void OnEndActionRound()
	{
		for (int i = 0; i < partners.Count; i++)
		{
			partners[i].OnEndActionRound();
		}
		for (int j = 0; j < enemys.Count; j++)
		{
			enemys[j].OnEndActionRound();
		}
		UpdateSkillUI();
	}

	private void EndTurn()
	{
		for (int i = 0; i < partners.Count; i++)
		{
			partners[i].OnEndRound();
		}
		for (int j = 0; j < enemys.Count; j++)
		{
			enemys[j].OnEndRound();
		}
		Invoke("StartTurn", 1f);
	}

	public void UpdateSkillUI()
	{
		transPanelSkill.SimplePool(partners.Count, delegate(Transform trans, int index)
		{
			Monster partner = partners[index];
			trans.Find("bgBar/barMP").GetComponent<Image>().fillAmount = (float)partner.mp * 1f / (float)partner.totalMP;
			bool autoSkill = playerData.GetAutoSkillById(partner.data.id);
			trans.Find("Image/TextName").GetComponent<Text>().text = partner.data.name;
			trans.Find("ToggleAuto/TextAuto").GetComponent<Text>().text = (autoSkill ? "委托中" : "委托");
			Toggle toggleAuto = trans.Find("ToggleAuto").GetComponent<Toggle>();
			toggleAuto.isOn = autoSkill;
			toggleAuto.onValueChanged.RemoveAllListeners();
			toggleAuto.onValueChanged.AddListener(delegate
			{
				toggleAuto.onValueChanged.RemoveAllListeners();
				autoSkill = !autoSkill;
				playerData.SetAutoSkill(partner.data.id, autoSkill);
				UpdateSkillUI();
			});
			trans.Find("Skills").SimplePool(3, delegate(Transform transform, int index2)
			{
				WuxueItemData wuxueItemData = partner.listWuxueItem[index2];
				Image component = transform.GetComponent<Image>();
				GameObject gameObject = transform.Find("ImageNum").gameObject;
				transform.Find("ObjWeapon").gameObject.SetActive(!partner.canUseSkill[index2]);
				if (wuxueItemData == null)
				{
					component.enabled = false;
					gameObject.SetActive(value: false);
				}
				else
				{
					bool showCountDown = partner.roundWuxueItem[index2] > 0;
					gameObject.SetActive(showCountDown);
					if (showCountDown)
					{
						gameObject.transform.Find("TextNum").gameObject.SetActive(value: true);
						gameObject.transform.Find("TextNum").GetComponent<Text>().text = partner.roundWuxueItem[index2].ToString();
					}
					else if (!showCountDown && wuxueItemData.GetCost() > partner.mp)
					{
						gameObject.SetActive(value: true);
						gameObject.transform.Find("TextNum").gameObject.SetActive(value: false);
					}
					Singleton<GDataManager>.Instance.LoadIcon(component, partner.listWuxueItem[index2].icon);
					component.enabled = true;
					Button button = component.GetComponent<Button>();
					button.onClick.RemoveAllListeners();
					button.onClick.AddListener(delegate
					{
						button.enabled = false;
						if (autoSkill)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "招式委托中,请先关闭委托", 0L);
							button.enabled = true;
						}
						else if (!partner.canUseSkill[index2])
						{
							UIManager.Instance.ShowGetItemAddToList(null, "武器不符", 0L);
							button.enabled = true;
						}
						else if (showCountDown)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"招式准备中，还需要{partner.roundWuxueItem[index2]}回合", 0L);
							button.enabled = true;
						}
						else if (wuxueItemData.GetCost() > partner.mp)
						{
							UIManager.Instance.ShowGetItemAddToList(null, "内力不足", 0L);
							button.enabled = true;
						}
						else
						{
							if (queueUseSkill == null)
							{
								queueUseSkill = new List<(Monster, WuxueItemData)>();
							}
							else
							{
								if (partnerUseSkill == partner && wuxueItemDataUse == wuxueItemData)
								{
									button.enabled = true;
									return;
								}
								if (IsSkillInQueue(partner, wuxueItemData))
								{
									button.enabled = true;
									return;
								}
							}
							(Monster, WuxueItemData) item = (partner, wuxueItemData);
							if (partner.IsPalyer && (guideBatleType & GuideBatle.guideSkill) == GuideBatle.guideSkill)
							{
								guideBatleType ^= GuideBatle.guideSkill;
								guideBatleType |= GuideBatle.guideOnGuide;
								playerData.GuideSkill = true;
								queueUseSkill.Insert(0, item);
								RunAMonster();
							}
							else
							{
								queueUseSkill.Add(item);
							}
							button.enabled = true;
						}
					});
				}
			});
		});
	}

	public Button GetButtonUseSkill()
	{
		return transPanelSkill.GetChild(0).Find("Skills").GetChild(0)
			.GetComponent<Button>();
	}

	public RectTransform GetButtonAutoSkill()
	{
		return transPanelSkill.GetChild(0).Find("ToggleAuto").GetComponent<RectTransform>();
	}

	private Monster GetMonsterNearest(int seat)
	{
		int num = 0;
		if (seat > 100)
		{
			seat -= 100;
		}
		else
		{
			num = 100;
		}
		int index = seat % 3;
		int[] array = listNearest[index];
		Monster value = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (dicMonsterSeats.TryGetValue(array[i] + num, out value))
			{
				return value;
			}
		}
		return value;
	}

	private IEnumerator _DelayTick(int tick, Action callback)
	{
		yield return new WaitForSeconds((float)tick * tickTime);
		callback?.Invoke();
	}

	public void DelayTick(int tick, Action callback)
	{
		StartCoroutine(_DelayTick(tick, callback));
	}

	public void SetCallBack(Action<bool> _callback)
	{
		callbackOnBattleEnd = _callback;
	}

	public void EndBattle(bool isWin)
	{
		hasEndBattle = true;
		ShowBattleResult(isWin);
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
		{
			EndBattle(isWin: true);
		}
		else if (Input.GetKeyDown(KeyCode.F))
		{
			EndBattle(isWin: false);
		}
	}
}

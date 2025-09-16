using System;
using System.Collections.Generic;
using System.Threading;
using ActionFrame.Runtime;
using Cysharp.Threading.Tasks;
using Gamepad;
using Gamepad.GamepadEventSystem;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

public class BattleGuide
{
	private struct GuideData
	{
		public string guideTaskContent;

		public List<GuideContentData> contentDataList;

		public string dialog;

		public List<string> taskTrackerList;

		public Func<UniTask> checkFunc;
	}

	public struct GuideContentData
	{
		public string title;

		public string desc;

		public Sprite content;

		public string warn;

		public Action showKeyCallback;

		public GuideContentData(string title, string desc, Sprite content, string warn, Action showKeyCallback = null)
		{
			this.title = title;
			this.desc = desc;
			this.content = content;
			this.warn = warn;
			this.showKeyCallback = showKeyCallback;
		}
	}

	private List<string> contentTitleList = new List<string>();

	private List<string> contentDescList = new List<string>();

	private List<string> contentWarnList = new List<string>();

	private UIBattleGuide uiGuide;

	private ESkeletonAnimation player;

	private ESkeletonAnimation enemy;

	private Vector3 playerOriginalPos;

	private Vector3 enemyOriginalPos;

	private CancellationToken token;

	private bool isForcePause;

	private Dictionary<string, string> gamePadKeyTextDict = new Dictionary<string, string>();

	public void BattlePause()
	{
		isForcePause = true;
		BattleARPG.Instance.Pause();
		CheckForcePause();
		async void CheckForcePause()
		{
			while (BattleARPG.Instance != null && isForcePause)
			{
				if (Time.timeScale != 0f)
				{
					BattleARPG.Instance.Pause();
				}
				await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, token);
			}
		}
	}

	public void BattleResume()
	{
		isForcePause = false;
		BattleARPG.Instance.Resume();
	}

	public void Init(BattleDungeon dungeon)
	{
		uiGuide = UIManager.Instance.OpenUI("UIBattleGuide").GetComponent<UIBattleGuide>();
		uiGuide.Init(this);
		GameObject gameObject = GameObject.Find("BattleObj/CanvasBattleNew/ScrollViewPartner");
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
		player = dungeon.DungeonRuntimeData.player;
		enemy = dungeon.DungeonRuntimeData.actors[1];
		playerOriginalPos = player.transform.parent.position;
		enemyOriginalPos = enemy.transform.parent.position;
		token = BattleARPG.Instance.GetCancellationTokenOnDestroy();
		InitContentText();
		InitEnemy();
		InitGamepadKeyTextDict();
		CheckQuit();
	}

	private async void CheckQuit()
	{
		while (BattleARPG.Instance != null)
		{
			await UniTask.Yield();
		}
		if (UIManager.Instance != null)
		{
			UIManager.Instance.CloseUI("UIBattleGuide");
		}
	}

	private void InitEnemy()
	{
		enemy.AddBuff(BattleBuffType.无敌.ToString());
		enemy.transform.parent.GetComponent<EnemyLogic>().Play = false;
	}

	private void InitContentText()
	{
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("PlayerInfoPanel") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("Move") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("Jump") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("NormalAttack") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("JumpAttack") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("Block") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("Rebound") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("JumpBack") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("ItemSlots") + "】");
		contentTitleList.Add("【" + Singleton<LanguageManager>.Instance.GetTextByKey("SkillSlots") + "】");
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("PlayerInfoPanelDesc1").Replace('|', '\n'));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("PlayerInfoPanelDesc2").Replace('|', '\n'));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("MoveDesc"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("JumpDesc").Replace('|', '\n'));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("NormalAttackDesc").Replace('|', '\n'));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("JumpAttackDesc"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("BlockDesc"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("ReboundDesc"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("JumpBackDesc1"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("JumpBackDesc2"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("ItemSlotsDesc"));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("SkillSlotsDesc1").Replace('|', '\n'));
		contentDescList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("SkillSlotsDesc2").Replace('|', '\n'));
		contentWarnList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("BlockWarn"));
		contentWarnList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("ReboundWarn"));
		contentWarnList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("ItemSlotsWarn"));
		contentWarnList.Add(Singleton<LanguageManager>.Instance.GetTextByKey("SkillSlotsWarn"));
	}

	private void InitGamepadKeyTextDict()
	{
		InfoSettingData infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		gamePadKeyTextDict.TryAdd(infoSettingData.left, battleEvents[5]);
		gamePadKeyTextDict.TryAdd(infoSettingData.down, battleEvents[20]);
		gamePadKeyTextDict.TryAdd(infoSettingData.right, battleEvents[6]);
		gamePadKeyTextDict.TryAdd(infoSettingData.up, battleEvents[19]);
		gamePadKeyTextDict.TryAdd(infoSettingData.leap, battleEvents[12]);
		gamePadKeyTextDict.TryAdd(infoSettingData.block, battleEvents[0]);
		gamePadKeyTextDict.TryAdd(infoSettingData.jump, battleEvents[13]);
		gamePadKeyTextDict.TryAdd(infoSettingData.icon1, battleEvents[7]);
		gamePadKeyTextDict.TryAdd(infoSettingData.icon2, battleEvents[8]);
		gamePadKeyTextDict.TryAdd(infoSettingData.skill1, battleEvents[11]);
		gamePadKeyTextDict.TryAdd(infoSettingData.skill2, battleEvents[15]);
		gamePadKeyTextDict.TryAdd(infoSettingData.skill3, battleEvents[17]);
		gamePadKeyTextDict.TryAdd(infoSettingData.skill4, battleEvents[16]);
		gamePadKeyTextDict.TryAdd(infoSettingData.skill5, battleEvents[18]);
		gamePadKeyTextDict.TryAdd(infoSettingData.breakOut, battleEvents[14]);
		gamePadKeyTextDict.TryAdd(infoSettingData.magic, battleEvents[10]);
		gamePadKeyTextDict.TryAdd(infoSettingData.qingKung, battleEvents[9]);
	}

	public string GetKeyText(string content)
	{
		Controller controller = MonoSingleton<GameInputManager>.Instance.Controller;
		if (controller != null && controller.type == ControllerType.Joystick && gamePadKeyTextDict.TryGetValue(content, out var value))
		{
			return MonoSingleton<GamepadMapper>.Instance.GetElementActionName(value);
		}
		return content;
	}

	private List<GuideContentData> GetContentDataList(int index)
	{
		List<GuideContentData> list = new List<GuideContentData>();
		switch (index)
		{
		case 0:
			list.Add(new GuideContentData(contentTitleList[0], contentDescList[0], uiGuide.GetContentSprite(0), null));
			list.Add(new GuideContentData(contentTitleList[0], contentDescList[1], uiGuide.GetContentSprite(1), null));
			break;
		case 1:
			list.Add(new GuideContentData(contentTitleList[1], contentDescList[2], uiGuide.GetContentSprite(2), null, delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(0);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.left);
				SetChildText(contentTextParent, 1, Singleton<GDataManager>.Instance.infoSettingData.down);
				SetChildText(contentTextParent, 2, Singleton<GDataManager>.Instance.infoSettingData.right);
				SetChildText(contentTextParent, 3, Singleton<GDataManager>.Instance.infoSettingData.up);
			}));
			break;
		case 2:
			list.Add(new GuideContentData(contentTitleList[2], contentDescList[3], uiGuide.GetContentSprite(3), null, delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(1);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.leap);
			}));
			break;
		case 3:
			list.Add(new GuideContentData(contentTitleList[3], contentDescList[4], uiGuide.GetContentSprite(4), null));
			break;
		case 4:
			list.Add(new GuideContentData(contentTitleList[4], contentDescList[5], uiGuide.GetContentSprite(5), null, delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(2);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.leap);
			}));
			break;
		case 5:
			list.Add(new GuideContentData(contentTitleList[5], contentDescList[6], uiGuide.GetContentSprite(6), contentWarnList[0], delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(3);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.block);
			}));
			break;
		case 6:
			list.Add(new GuideContentData(contentTitleList[6], contentDescList[7], uiGuide.GetContentSprite(6), contentWarnList[1], delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(3);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.block);
			}));
			break;
		case 7:
			list.AddRange(GetContentDataList(5));
			list.AddRange(GetContentDataList(6));
			list.AddRange(GetContentDataList(8));
			break;
		case 8:
			list.Add(new GuideContentData(contentTitleList[7], contentDescList[8], uiGuide.GetContentSprite(7), null, delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(4);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.left);
				SetChildText(contentTextParent, 1, Singleton<GDataManager>.Instance.infoSettingData.right);
				SetChildText(contentTextParent, 2, Singleton<GDataManager>.Instance.infoSettingData.jump);
			}));
			list.Add(new GuideContentData(contentTitleList[7], contentDescList[9], uiGuide.GetContentSprite(8), null, delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(5);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.jump);
			}));
			break;
		case 9:
			list.Add(new GuideContentData(contentTitleList[8], contentDescList[10], uiGuide.GetContentSprite(9), contentWarnList[2], delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(6);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.icon1);
				SetChildText(contentTextParent, 1, Singleton<GDataManager>.Instance.infoSettingData.icon2);
			}));
			list.Add(new GuideContentData(contentTitleList[9], contentDescList[11], uiGuide.GetContentSprite(10), contentWarnList[3], delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(7);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.skill1);
				SetChildText(contentTextParent, 1, Singleton<GDataManager>.Instance.infoSettingData.skill2);
				SetChildText(contentTextParent, 2, Singleton<GDataManager>.Instance.infoSettingData.skill3);
				SetChildText(contentTextParent, 3, Singleton<GDataManager>.Instance.infoSettingData.skill4);
				SetChildText(contentTextParent, 4, Singleton<GDataManager>.Instance.infoSettingData.skill5);
			}));
			list.Add(new GuideContentData(contentTitleList[9], contentDescList[12], uiGuide.GetContentSprite(11), contentWarnList[3], delegate
			{
				Transform contentTextParent = uiGuide.GetContentTextParent(8);
				contentTextParent.gameObject.SetActive(value: true);
				SetChildText(contentTextParent, 0, Singleton<GDataManager>.Instance.infoSettingData.breakOut);
				SetChildText(contentTextParent, 1, Singleton<GDataManager>.Instance.infoSettingData.magic);
				SetChildText(contentTextParent, 2, Singleton<GDataManager>.Instance.infoSettingData.qingKung);
			}));
			break;
		default:
			Debug.LogError("战斗引导index不在范围内");
			break;
		}
		return list;
		void SetChildText(Transform parent, int childIndex, string content)
		{
			Text component = parent.GetChild(childIndex).GetComponent<Text>();
			component.resizeTextForBestFit = true;
			component.resizeTextMinSize = 20;
			component.text = GetKeyText(content);
		}
	}

	public async void StartGuide()
	{
		LogTool.TLog("BattleGuide: StartGuide 0");
		GuideData data = default(GuideData);
		List<GuideContentData> finalGuideContentList = new List<GuideContentData>();
		data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_PlayerInfoPanel");
		data.contentDataList = GetContentDataList(0);
		data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_PlayerInfoPanel");
		bool flag = await CommonGuide(data, null, isFirst: true);
		LogTool.TLog($"BattleGuide: StartGuide 1 :{flag}");
		if (flag)
		{
			finalGuideContentList.AddRange(data.contentDataList);
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_Move");
			data.contentDataList = GetContentDataList(1);
			data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_Move");
			data.taskTrackerList = new List<string>
			{
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_MoveUp"), 0),
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_MoveDown"), 0),
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_MoveLeft"), 0),
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_MoveRight"), 0)
			};
			data.checkFunc = CheckPlayerMoveInput;
			await CommonGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
			LogTool.TLog("BattleGuide: StartGuide 2");
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("Jump");
			data.contentDataList = GetContentDataList(2);
			data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_Jump");
			data.taskTrackerList = new List<string> { string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Jump"), 0) };
			data.checkFunc = () => CheckPlayerStateChange(player.GetAniamtionName(AnimationStatusCN.跳), 2, 0, Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Jump"));
			await CommonGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
			LogTool.TLog("BattleGuide: StartGuide 3");
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("NormalAttack");
			data.contentDataList = GetContentDataList(3);
			data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_NormalAttack");
			data.taskTrackerList = new List<string>
			{
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_NormalAttack1"), 0),
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_NormalAttack2"), 0)
			};
			data.checkFunc = () => UniTask.WhenAll(CheckAttackA(), CheckAttackB());
			await CommonGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
			LogTool.TLog("BattleGuide: StartGuide 4");
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("JumpAttack");
			data.contentDataList = GetContentDataList(4);
			data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_JumpAttack");
			data.taskTrackerList = new List<string> { string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpAttack"), 0) };
			data.checkFunc = () => CheckPlayerStateChange(AnimationStatusCN.跳击.ToString(), 2, 0, Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpAttack"), isContains: true);
			await CommonGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
			LogTool.TLog("BattleGuide: StartGuide 5");
			if (player.battleDataBehaviour.battleData.isYuanCheng())
			{
				await BackJumpGuide(7);
			}
			else
			{
				data = default(GuideData);
				data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("Block");
				data.contentDataList = GetContentDataList(5);
				data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_Block");
				data.taskTrackerList = new List<string> { string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Block"), 0) };
				data.checkFunc = CheckQTE_Block;
				await QTEGuide(data);
				finalGuideContentList.AddRange(data.contentDataList);
				LogTool.TLog("BattleGuide: StartGuide 6");
				data = default(GuideData);
				data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("Rebound");
				data.contentDataList = GetContentDataList(6);
				data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_Rebound");
				data.taskTrackerList = new List<string> { string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Rebound"), 0) };
				data.checkFunc = () => CheckQTE(Singleton<GDataManager>.Instance.infoSettingData.block, InputEventType.Gedang, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Rebound"), 1));
				await QTEGuide(data);
				finalGuideContentList.AddRange(data.contentDataList);
				LogTool.TLog("BattleGuide: StartGuide 7");
				await BackJumpGuide(8);
			}
			LogTool.TLog("BattleGuide: StartGuide 8");
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_ItemSlotsAndSkillSlots");
			data.contentDataList = GetContentDataList(9);
			await CommonGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
		}
		else
		{
			for (int num = 1; num <= 4; num++)
			{
				finalGuideContentList.AddRange(GetContentDataList(num));
			}
			if (!player.battleDataBehaviour.battleData.isYuanCheng())
			{
				finalGuideContentList.AddRange(GetContentDataList(5));
				finalGuideContentList.AddRange(GetContentDataList(6));
				finalGuideContentList.AddRange(GetContentDataList(8));
			}
			else
			{
				finalGuideContentList.AddRange(GetContentDataList(7));
			}
			finalGuideContentList.AddRange(GetContentDataList(9));
		}
		LogTool.TLog("BattleGuide: StartGuide 9");
		data = default(GuideData);
		data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_BeatEnemy");
		data.contentDataList = null;
		data.dialog = null;
		data.taskTrackerList = new List<string> { Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_BeatEnemy") };
		data.checkFunc = CheckBattleEnd;
		await CommonGuide(data, delegate
		{
			uiGuide.ShowGuideTaskTracker(isShow: true, data.taskTrackerList, delegate
			{
				if (finalGuideContentList.Count != 0)
				{
					uiGuide.ShowGuideContent(finalGuideContentList);
				}
			});
		});
		LogTool.TLog("BattleGuide: StartGuide 10");
		UIManager.Instance.CloseUI("UIBattleGuide");
		async UniTask BackJumpGuide(int contentDataIndex)
		{
			data = default(GuideData);
			data.guideTaskContent = Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask_MissDamage");
			data.contentDataList = GetContentDataList(contentDataIndex);
			data.dialog = Singleton<LanguageManager>.Instance.GetTextByKey("GuideDialog_JumpBack");
			data.taskTrackerList = new List<string>
			{
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpBack1"), 0),
				string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpBack2"), 0)
			};
			data.checkFunc = async delegate
			{
				await CheckQTE_JumpBackFront(isLeft: true, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpBack1"), 1));
				await QTEFade();
				await CheckQTE_JumpBackFront(isLeft: false, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpBack1"), 2));
				await QTEFade();
				await CheckQTE(Singleton<GDataManager>.Instance.infoSettingData.jump, InputEventType.ShanBi, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_JumpBack2"), 1), 1);
			};
			await QTEGuide(data);
			finalGuideContentList.AddRange(data.contentDataList);
		}
		UniTask CheckAttackA()
		{
			return CheckPlayerStateChange(player.GetAniamtionName(AnimationStatusCN.A1), 2, 0, Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_NormalAttack1"));
		}
		UniTask CheckAttackB()
		{
			return CheckPlayerStateChange(player.m_DefaultState.GetAnimationNamePrefix() + "B6", 2, 1, Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_NormalAttack2"));
		}
	}

	private async UniTask<bool> CommonGuide(GuideData data, Action preCheckCallback = null, bool isFirst = false)
	{
		LogTool.TLog("BattleGuide: CommonGuide Start:  " + data.guideTaskContent);
		player.PlayIdle();
		player.SetPause(_IsPause: true);
		if (!(await uiGuide.ShowGuideTask("【" + Singleton<LanguageManager>.Instance.GetTextByKey("GuideTask") + "】", data.guideTaskContent, needPause: true, isFirst)))
		{
			return false;
		}
		LogTool.TLog("BattleGuide: CommonGuide - await ShowGuideContent");
		if (data.contentDataList != null)
		{
			await uiGuide.ShowGuideContent(data.contentDataList);
		}
		player.SetPause(_IsPause: false);
		if (data.taskTrackerList != null)
		{
			uiGuide.ShowGuideTaskTracker(isShow: true, data.taskTrackerList, delegate
			{
				uiGuide.ShowGuideContent(data.contentDataList);
			});
		}
		preCheckCallback?.Invoke();
		if (data.checkFunc != null)
		{
			await data.checkFunc();
		}
		await uiGuide.ShowGuideTask("【" + Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskFinish") + "】", data.guideTaskContent, needPause: false);
		uiGuide.ShowGuideTaskTracker(isShow: false);
		LogTool.TLog("BattleGuide: CommonGuide End:  " + data.guideTaskContent);
		return true;
	}

	private async UniTask QTEFade()
	{
		LogTool.TLog("BattleGuide: QTEFade Start");
		player.PlayIdle();
		player.SetPause(_IsPause: true);
		ScreenFadeHelper.FadeTo(1f);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		LogTool.TLog("BattleGuide: QTEFade Delay Finish");
		player.ChangeScaleX();
		player.transform.parent.position = playerOriginalPos;
		enemy.transform.parent.position = enemyOriginalPos;
		player.OnChangeEnergy(1000);
		ScreenFadeHelper.FadeTo(0f);
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		LogTool.TLog("BattleGuide: QTEFade End");
	}

	private async UniTask QTEGuide(GuideData data)
	{
		LogTool.TLog("BattleGuide: QTEGuide");
		await QTEFade();
		await CommonGuide(data);
	}

	private async UniTask CheckQTE_Block()
	{
		player.SetPause(_IsPause: true);
		Vector3 position = player.transform.position;
		position.x += 1f;
		await MoveTo(enemy, position);
		uiGuide.ShowQTE(isShow: true, isPressed: true, Singleton<GDataManager>.Instance.infoSettingData.block);
		BattlePause();
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		Player gamepadPlayer = MonoSingleton<GameInputManager>.Instance.Player;
		(KeyCode, KeyCode) keyCodePair = Singleton<GDataManager>.Instance.infoSettingData.GetKeyCode(Singleton<GDataManager>.Instance.infoSettingData.block);
		while (!Input.GetKey(keyCodePair.Item1) && !Input.GetKey(keyCodePair.Item2) && !gamepadPlayer.GetButton(battleEvents[0]))
		{
			await UniTask.Yield(token);
		}
		bool blocking = true;
		uiGuide.ShowQTE(isShow: false, isPressed: true);
		BattleResume();
		player.SetPause(_IsPause: false);
		Blocking();
		await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		enemy.ChangeStateNoCtr("jian/A1", isLoop: false, enemy.FrameTime, enemy.FrameTime);
		await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		blocking = false;
		uiGuide.RefreshGuideTaskTracker(0, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Block"), 1));
		async void Blocking()
		{
			while (blocking)
			{
				player.inputEventType = InputEventType.Gedang;
				await UniTask.Yield(token);
			}
		}
	}

	private async UniTask CheckQTE_JumpBackFront(bool isLeft, string guideTaskFinishContent, int taskTrackerIndex = 0)
	{
		player.SetPause(_IsPause: true);
		Vector3 position = player.transform.position;
		position.x += 1.5f;
		await MoveTo(enemy, position);
		enemy.ChangeStateNoCtr("jian/A1", isLoop: false, enemy.FrameTime, enemy.FrameTime);
		enemy.curFrame = 0;
		while (!enemy.CurrentState.StateName.Contains("A1") || enemy.curFrame <= 5)
		{
			await UniTask.Yield(token);
		}
		uiGuide.ShowQTE_JumpBackFront(isShow: true, isLeft);
		BattlePause();
		(KeyCode, KeyCode) keyCodePairJumpBack = Singleton<GDataManager>.Instance.infoSettingData.GetKeyCode(Singleton<GDataManager>.Instance.infoSettingData.jump);
		(KeyCode, KeyCode) keyCodePairMove = Singleton<GDataManager>.Instance.infoSettingData.GetKeyCode(Singleton<GDataManager>.Instance.infoSettingData.left);
		if (!isLeft)
		{
			keyCodePairMove = Singleton<GDataManager>.Instance.infoSettingData.GetKeyCode(Singleton<GDataManager>.Instance.infoSettingData.right);
		}
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		Player gamepadPlayer = MonoSingleton<GameInputManager>.Instance.Player;
		while ((!Input.GetKey(keyCodePairJumpBack.Item1) && !Input.GetKey(keyCodePairJumpBack.Item2)) || (!Input.GetKey(keyCodePairMove.Item1) && !Input.GetKey(keyCodePairMove.Item2)))
		{
			float axis = gamepadPlayer.GetAxis(battleEvents[21]);
			if (((isLeft && axis < 0f) || (!isLeft && axis > 0f)) && gamepadPlayer.GetButtonDown(battleEvents[13]))
			{
				break;
			}
			await UniTask.Yield(token);
		}
		uiGuide.ShowQTE_JumpBackFront(isShow: false);
		BattleResume();
		player.SetPause(_IsPause: false);
		if (isLeft)
		{
			player.skeleton.ScaleX = -1f;
		}
		player.ChangeStateNoCtr(player.m_DefaultState.GetAnimationNamePrefix() + "前闪避", isLoop: false, player.FrameTime, player.FrameTime);
		await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		uiGuide.RefreshGuideTaskTracker(taskTrackerIndex, guideTaskFinishContent);
	}

	private async UniTask CheckQTE(string keyCode, InputEventType input, string guideTaskFinishContent, int taskTrackerIndex = 0)
	{
		player.SetPause(_IsPause: true);
		Vector3 position = player.transform.position;
		position.x += 1.5f;
		await MoveTo(enemy, position);
		enemy.ChangeStateNoCtr("jian/A1", isLoop: false, enemy.FrameTime, enemy.FrameTime);
		enemy.curFrame = 0;
		while (!enemy.CurrentState.StateName.Contains("A1") || enemy.curFrame <= 5)
		{
			await UniTask.Yield(token);
		}
		string key = ((input != InputEventType.Gedang) ? Singleton<GDataManager>.Instance.infoSettingData.jump : Singleton<GDataManager>.Instance.infoSettingData.block);
		uiGuide.ShowQTE(isShow: true, isPressed: false, key);
		BattlePause();
		(KeyCode, KeyCode) keyCodePair = Singleton<GDataManager>.Instance.infoSettingData.GetKeyCode(keyCode);
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		Player gamepadPlayer = MonoSingleton<GameInputManager>.Instance.Player;
		while (!Input.GetKey(keyCodePair.Item1) && !Input.GetKey(keyCodePair.Item2))
		{
			if (input == InputEventType.Gedang)
			{
				if (gamepadPlayer.GetButton(battleEvents[0]))
				{
					break;
				}
			}
			else if (gamepadPlayer.GetButtonDown(battleEvents[13]))
			{
				break;
			}
			await UniTask.Yield(token);
		}
		uiGuide.ShowQTE(isShow: false);
		BattleResume();
		player.SetPause(_IsPause: false);
		player.inputEventType = input;
		await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		uiGuide.RefreshGuideTaskTracker(taskTrackerIndex, guideTaskFinishContent);
	}

	private async UniTask CheckPlayerMoveInput()
	{
		bool[] inputFlag = new bool[4];
		string[] dir = new string[4] { "Up", "Down", "Left", "Right" };
		List<string> battleEvents = GameEventManager.Instance.BattleEvents;
		Player gamepadPlayer = MonoSingleton<GameInputManager>.Instance.Player;
		while (true)
		{
			for (int i = 0; i < 4; i++)
			{
				KeyCode key = BattleData.listKeyCodeDirection[i];
				KeyCode key2 = BattleData.listKeyCodeDirection2[i];
				if ((Input.GetKey(key) || Input.GetKey(key2)) && player.CurrentState.StateName.Contains("Run"))
				{
					SetMoveInputResult(i);
				}
			}
			float axis = gamepadPlayer.GetAxis(battleEvents[21]);
			float axis2 = gamepadPlayer.GetAxis(battleEvents[22]);
			if (axis2 > 0.5f)
			{
				SetMoveInputResult(0);
			}
			if (axis2 < -0.5f)
			{
				SetMoveInputResult(1);
			}
			if (axis > 0.5f)
			{
				SetMoveInputResult(2);
			}
			if (axis < -0.5f)
			{
				SetMoveInputResult(3);
			}
			bool flag = false;
			bool[] array = inputFlag;
			for (int j = 0; j < array.Length; j++)
			{
				if (!array[j])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			await UniTask.Yield(token);
		}
		void SetMoveInputResult(int index)
		{
			inputFlag[index] = true;
			uiGuide.RefreshGuideTaskTracker(index, string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("GuideTaskTracker_Move" + dir[index]), 1));
		}
	}

	private async UniTask<(string oldState, string newState)> WaitStateChange(ESkeletonAnimation actor)
	{
		string oldState = actor.CurrentState.StateName;
		while (!(oldState != actor.CurrentState.StateName))
		{
			await UniTask.Yield(token);
		}
		return (oldState, actor.CurrentState.StateName);
	}

	private async UniTask CheckPlayerStateChange(string stateName, int checkCount, int taskTrackerIndex, string formatTaskTracker, bool isContains = false)
	{
		int count = 0;
		while (count < checkCount)
		{
			(string, string) tuple = await WaitStateChange(player);
			bool flag = tuple.Item2 == stateName;
			if (isContains)
			{
				flag = tuple.Item2.Contains(stateName);
			}
			if (flag)
			{
				count++;
				uiGuide.RefreshGuideTaskTracker(taskTrackerIndex, string.Format(formatTaskTracker, count));
			}
		}
	}

	private async UniTask CheckBattleEnd()
	{
		enemy.RemoveBuff(BattleBuffType.无敌.ToString());
		enemy.transform.parent.GetComponent<EnemyLogic>().Play = true;
		while (enemy != null && !enemy.IsDead())
		{
			await UniTask.Yield(token);
		}
	}

	private UniTask MoveTo(ESkeletonAnimation actor, Vector3 pos)
	{
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		string aniamtionName = actor.GetAniamtionName(AnimationStatusCN.Run);
		actor.ChangeStateNoCtr(aniamtionName, isLoop: true);
		enemy.MoveAgent(pos, delegate
		{
			enemy.PlayIdle();
			tcs.TrySetResult();
		});
		return tcs.Task;
	}
}

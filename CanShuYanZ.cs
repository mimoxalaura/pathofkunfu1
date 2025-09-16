using System;
using System.Collections;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class CanShuYanZ : MonoBehaviour
{
	private const string txy = "https://jhl-game-1329034634.cos.accelerate.myqcloud.com/";

	private const string hwy = "https://jiaoyan1.obs.cn-north-4.myhuaweicloud.com/";

	private Dictionary<long, GameObject> tipsShowUpdata;

	private HashSet<TouchData> hashSetTouchData;

	private string[] m_myTips = new string[1] { "面具：" };

	private string[] localAllDataTips = new string[15]
	{
		"dataName:", "protagonist:", "npcId:", "sex:", "Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:",
		"Mouth:", "FaceDecoration:", "Beard:", "Clothes:", "Mask:"
	};

	private Dictionary<int, CreateRoleAvatarData> m_BodyMaleDataDic = new Dictionary<int, CreateRoleAvatarData>();

	private Dictionary<int, CreateRoleAvatarData> m_BodyFemaleDataDic = new Dictionary<int, CreateRoleAvatarData>();

	private Dictionary<int, List<string>> m_allImageMaleDic = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageFemaleDic = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageMaleDicCj = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageFemaleDicCj = new Dictionary<int, List<string>>();

	private void DoAction(string action, Action callback)
	{
		string[] array = action.Split(':');
		if (array.Length == 0)
		{
			return;
		}
		switch ((GProject.Data.TalkActionType)array[0].ToInt())
		{
		case GProject.Data.TalkActionType.改变主角位置:
		{
			List<int> list8 = array[1].ToIntList();
			if (list8.Count > 2)
			{
				GameManager.Instance.GoToMapPos(list8[0], list8[1], list8[2], callback, showLoadingView: true);
				break;
			}
			Application.Quit();
			this.DelayDoSomething(0f, callback);
			break;
		}
		case GProject.Data.TalkActionType.改变NPC位置:
		{
			List<int> list14 = array[1].ToIntList();
			int count = list14.Count;
			if (count <= 3)
			{
				break;
			}
			ChangeNPCPosTimeType changeNPCPosTimeType = ChangeNPCPosTimeType.立刻生效;
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			if (count > 4)
			{
				changeNPCPosTimeType = (ChangeNPCPosTimeType)list14[4];
			}
			switch (changeNPCPosTimeType)
			{
			case ChangeNPCPosTimeType.立刻生效:
				this.DelayDoSomething(0.1f, callback);
				break;
			case ChangeNPCPosTimeType.游戏时间:
				if (count > 8)
				{
					Application.Quit();
					WorldTime.GetGameTimeStampByAddTime(list14[5], list14[6], list14[7], list14[8]);
					for (int num11 = count - 1; num11 >= 5; num11--)
					{
						list14.RemoveAt(num11);
					}
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
				}
				this.DelayDoSomething(0.03f, callback);
				break;
			default:
				this.DelayDoSomething(0.03f, callback);
				break;
			}
			break;
		}
		case GProject.Data.TalkActionType.变更任务值:
			if (array.Length > 1)
			{
				string[] array5 = array[1].ToStringArray();
				long num5 = array5[0].ToLong();
				int num6 = array5[1].ToInt();
				int taskJump = 0;
				if (array5.Length >= 3)
				{
					taskJump = array5[2].ToInt();
				}
				MyTaskData myTaskData = null;
				if (myTaskData != null)
				{
					myTaskData.taskValue = num6;
					myTaskData.taskJump = taskJump;
					if (num6 >= 900 && num6 < 1000)
					{
						myTaskData.finish = true;
						myTaskData.taskJump = 0;
						GamePlaySingleton<TaskManager>.Instance.AddDidTask(myTaskData);
					}
				}
				else
				{
					MyTaskData mainTask = Singleton<GDataManager>.Instance.playerData.mainTask;
					if (mainTask != null && mainTask.taskId == num5)
					{
						mainTask.taskValue = num6;
						mainTask.taskJump = taskJump;
						if (num6 >= 900 && num6 < 1000)
						{
							mainTask.taskJump = 0;
							mainTask.finish = true;
						}
						else
						{
							StopCoroutine(OutCanShu());
							StartCoroutine(OutCanShu());
						}
					}
				}
			}
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.调用二级界面:
		{
			List<int> list10 = array[1].ToIntList();
			if (list10.Count >= 2)
			{
				int num7 = list10[0];
				GProject.Data.TalkChildPanel talkChildPanel = (GProject.Data.TalkChildPanel)list10[1];
				if (num7 == 0)
				{
					switch (talkChildPanel)
					{
					case GProject.Data.TalkChildPanel.主角行囊装备界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊药品界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊食物界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊艺能界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊秘籍界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊材料界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊任务界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角行囊其他界面:
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角厨艺界面:
						UIManager.Instance.OpenUI<UICook>().ShowCookPanel(ECookType.Cook);
						Application.Quit();
						break;
					case GProject.Data.TalkChildPanel.主角锻造界面:
						UIManager.Instance.OpenUI<UICook>().ShowCookPanel(ECookType.Forge);
						break;
					default:
						new TipWinData
						{
							WinStyle = TipWinStyle.WinStyle_Shop,
							PrefabName = "UIShopShow",
							CansNum = list10[1],
							CansNum_1 = 1f
						};
						break;
					}
				}
			}
			else
			{
				Application.Quit();
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变天气:
		{
			GProject.Data.WeatherType weatherType = (GProject.Data.WeatherType)array[1].ToInt();
			MapManager.Instance.SetWeatherType(weatherType, -1L);
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.黑场淡入:
			Application.Quit();
			break;
		case GProject.Data.TalkActionType.黑场淡出:
			Application.Quit();
			break;
		case GProject.Data.TalkActionType.睡到天亮:
			Application.Quit();
			break;
		case GProject.Data.TalkActionType.睡到某时:
			UIManager.Instance.GetUI<UIWorldTime>().OnMeditation(callback);
			break;
		case GProject.Data.TalkActionType.改变时间:
		{
			List<int> list12 = array[1].ToIntList();
			if (list12.Count >= 2)
			{
				int num10 = list12[0] + 1;
				_ = list12[1];
				int time = WorldTime.GetTime(TimeUnit.S);
				int shiCheng2 = 12;
				if (num10 > time)
				{
					shiCheng2 = num10 - time;
				}
				else if (num10 < time)
				{
					shiCheng2 = 12 - time + num10;
				}
				WorldTime.BoostEvolve(shiCheng2, isInteger: true);
			}
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.消耗游戏时间:
		{
			List<int> list11 = array[1].ToIntList();
			if (list11.Count >= 1)
			{
				int shiCheng = list11[0] + 1;
				int num8 = list11[0] / 12;
				int num9 = list11[0] % 12;
				_ = string.Empty;
				if (num8 > 0)
				{
					Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_1");
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
				}
				else
				{
					num9 = ((num9 == 0) ? 1 : num9);
					string.Format(arg0: Singleton<LanguageManager>.Instance.GetTextByKey($"XiaoHaoSC_{num9}"), format: Singleton<LanguageManager>.Instance.GetTextByKey("XiaoHaoSCX_2"));
				}
				WorldTime.BoostEvolve(shiCheng, isInteger: true);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.添加场景buffer:
		{
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			List<int> list4 = array[1].ToIntList();
			if (list4.Count >= 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				Singleton<PlayerDataManager>.Instance.SetMapBuffer(list4[0].ToString(), list4[1] == 1);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.通用标签:
		{
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			List<string> list19 = array[1].ToStringList();
			if (list19.Count >= 2)
			{
				switch ((TaskTongYongBiaoQian)int.Parse(list19[0]))
				{
				case TaskTongYongBiaoQian.自动存档:
					MonoSingleton<ResManager>.Instance.UploadArchive(-1, 1);
					break;
				case TaskTongYongBiaoQian.OpenFunction:
				{
					string[] array7 = list19[1].Split("_");
					if (array7.Length < 2)
					{
						break;
					}
					switch ((TaskOpenGongNeng)int.Parse(array7[0]))
					{
					case TaskOpenGongNeng.FeiGeChuanShu:
						if (list19.Count >= 3)
						{
							PigeonMsgHelper.SendPigeonMsg(int.Parse(array7[1]));
						}
						break;
					default:
						DeBugHelper.Log("没有找到对应的功能id==" + list19[1]);
						break;
					case TaskOpenGongNeng.DuChang:
						break;
					}
					break;
				}
				case TaskTongYongBiaoQian.TaskZhiYing:
				{
					string[] array6 = list19[1].Split("_");
					int num13 = int.Parse(array6[0]);
					int num14 = int.Parse(array6[1]);
					if (array6.Length < 2)
					{
						break;
					}
					PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
					if (num14 == 0)
					{
						if (!playerData.zhiYingTaskNoShow.Contains(num13))
						{
							playerData.zhiYingTaskNoShow.Add(num13);
							StopCoroutine(OutCanShu());
							StartCoroutine(OutCanShu());
						}
					}
					else if (playerData.zhiYingTaskNoShow.Contains(num13))
					{
						playerData.zhiYingTaskNoShow.Remove(num13);
					}
					break;
				}
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC绑架状态:
		{
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			List<int> list = array[1].ToIntList();
			if (list.Count >= 2)
			{
				if (list[1] == 1)
				{
					Singleton<GDataManager>.Instance.playerData.NPCKidnap(list[0]);
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.RemoveNPCKidnap(list[0]);
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC死亡状态:
		{
			List<int> list21 = array[1].ToIntList();
			if (list21.Count >= 2)
			{
				if (list21[1] == 1)
				{
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					Singleton<GDataManager>.Instance.playerData.NPCDead(list21[0]);
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.RemoveNPCDead(list21[0]);
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.开启任务:
		{
			List<long> list20 = array[1].ToLongList();
			if (list20.Count >= 2)
			{
				long taskId2 = list20[1];
				switch ((OpenTaskTimeType)list20[0])
				{
				case OpenTaskTimeType.立刻生效:
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					Singleton<GDataManager>.Instance.playerData.OpenTask(taskId2);
					break;
				case OpenTaskTimeType.游戏时间:
					if (list20.Count >= 6)
					{
						int y = (int)list20[2];
						int m = (int)list20[3];
						int d = (int)list20[4];
						int hour = (int)list20[5];
						long gameTimeStampByAddTime = WorldTime.GetGameTimeStampByAddTime(y, m, d, hour);
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, gameTimeStampByAddTime);
						StopCoroutine(OutCanShu());
						StartCoroutine(OutCanShu());
					}
					break;
				case OpenTaskTimeType.计时时间:
					if (list20.Count >= 5)
					{
						int num19 = (int)list20[2];
						int num20 = (int)list20[3];
						int num21 = (int)list20[4];
						long gameTimeStampByMiao = TimeUtil.GetGameTimeStampByMiao(num19 * 3600 + num20 * 60 + num21);
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, gameTimeStampByMiao);
						StopCoroutine(OutCanShu());
						StartCoroutine(OutCanShu());
					}
					break;
				case OpenTaskTimeType.定点游戏时间类型:
					if (list20.Count >= 6)
					{
						int num15 = (int)list20[4];
						int num16 = (int)list20[5];
						int num17 = (int)TimeUtil.GetGameTimeStampByShiCheng() - 1;
						long num18 = 0L;
						num18 = ((num17 < num16) ? (num15 * 1440 + (num16 - num17) * 120) : ((num15 < 2) ? (1440 - (num17 - num16) * 120) : ((num15 - 1) * 1440 + (1440 - (num17 - num16) * 120))));
						num18 += Singleton<GDataManager>.Instance.playerData.gameTime;
						Singleton<GDataManager>.Instance.playerData.OpenTaskByTime(taskId2, num18);
					}
					break;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭任务:
		{
			if (Singleton<GDataManager>.Instance.playerData == null)
			{
				break;
			}
			string[] array3 = array[1].ToStringArray();
			if (array3.Length != 0)
			{
				long taskId = array3[0].ToLong();
				bool flag = true;
				if (array3.Length > 1)
				{
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					flag = array3[1].ToInt() != 1;
				}
				if (flag)
				{
					Singleton<GDataManager>.Instance.playerData.RemoveTaskOpenOnTime(taskId);
				}
			}
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变光源状态:
		{
			string[] array2 = array[1].ToStringArray();
			if (array2.Length > 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				OpenLightType openLightType = (OpenLightType)array2[0].ToInt();
				int num3 = array2[1].ToInt();
				string lightName = array2[2];
				switch (openLightType)
				{
				case OpenLightType.打开光源:
					Singleton<GDataManager>.Instance.playerData.OpenMapLight(num3, lightName);
					if ((MapManager.Instance?.GetCurrMapId() ?? 0) == num3)
					{
						MapManager.Instance.curretMapView.ShowLightByName(show: true, lightName);
					}
					break;
				case OpenLightType.关闭光源:
					Singleton<GDataManager>.Instance.playerData.CloseMapLight(num3, lightName);
					if ((MapManager.Instance?.GetCurrMapId() ?? 0) == num3)
					{
						MapManager.Instance.curretMapView.ShowLightByName(show: false, lightName);
					}
					break;
				case OpenLightType.不限制光源:
					Singleton<GDataManager>.Instance.playerData.RemoveLightFromContrl(num3, lightName);
					break;
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.增减道具:
		{
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			List<int> list5 = array[1].ToIntList();
			switch ((AwardType)list5[0])
			{
			case AwardType.铜钱:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				UIManager.Instance.ShowGetItemAddToList(null, "铜钱", list5[2]);
				break;
			case AwardType.银两:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				if (list5[2] < 0 && Singleton<GDataManager>.Instance.playerData.sliver + list5[2] < 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, "银两不足", list5[2]);
					return;
				}
				Singleton<GDataManager>.Instance.playerData.sliver += list5[2];
				if (list5[2] < 0)
				{
					if (Singleton<GDataManager>.Instance.playerData.sliver < 0)
					{
						Singleton<GDataManager>.Instance.playerData.sliver = 0L;
					}
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> {list5[2]}文", 0L);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList("item/silver", $"<color=yellow>银子</color> +{list5[2]}文", 0L);
				}
				break;
			case AwardType.传授武学:
			{
				WuxueData wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(list5[2]);
				if (wuxueData != null)
				{
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					Singleton<GDataManager>.Instance.playerData.StudyWuXue(wuxueData.id);
				}
				else
				{
					UIManager.Instance.ShowGetItemAddToList(null, $"不存的武学:{list5[2]}", 0L);
				}
				break;
			}
			case AwardType.元宝:
				if (list5[2] < 0 && Singleton<GDataManager>.Instance.playerData.gold + list5[2] < 0)
				{
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					UIManager.Instance.ShowGetItemAddToList(null, "元宝不足", list5[2]);
					return;
				}
				UIManager.Instance.ShowGetItemAddToList(null, "元宝", list5[2]);
				Singleton<GDataManager>.Instance.playerData.gold += list5[2];
				if (list5[2] < 0 && Singleton<GDataManager>.Instance.playerData.gold < 0)
				{
					StopCoroutine(OutCanShu());
					StartCoroutine(OutCanShu());
					Singleton<GDataManager>.Instance.playerData.gold = 0;
				}
				break;
			case AwardType.经验:
			{
				PartnerAttribute partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttribute(Singleton<GDataManager>.Instance.playerData.GetPartners()[0].id);
				partnerAttribute.EXP += list5[2];
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				UIManager.Instance.ShowGetItemAddToList(null, "<color=yellow>经验值</color>", list5[2]);
				LevelUPData levelUPDataById = Singleton<GDataManager>.Instance.GetLevelUPDataById(partnerAttribute.level);
				if (levelUPDataById.EXP <= partnerAttribute.EXP)
				{
					partnerAttribute.LevelUp(0);
				}
				break;
			}
			case AwardType.道具:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				if (list5[2] < 0)
				{
					int num4 = 0;
					GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(list5[1]);
					if (gItemDataById != null)
					{
						foreach (MyItemData listMyItemDatum in Singleton<GDataManager>.Instance.playerData.GetListMyItemData())
						{
							if (listMyItemDatum.itemId == gItemDataById.id)
							{
								num4 += listMyItemDatum.count;
							}
						}
						if (num4 < Math.Abs(list5[2]))
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"{gItemDataById.道具名}不足{list5[2]}", list5[2]);
							return;
						}
					}
					else if (Singleton<GDataManager>.Instance.GetGEquipData(list5[1]) != null)
					{
						StopCoroutine(OutCanShu());
						StartCoroutine(OutCanShu());
						return;
					}
				}
				if (list5.Count > 3)
				{
					if (list5[3] > 0)
					{
						Singleton<GDataManager>.Instance.playerData.AddItem(list5[1], list5[2], 0, showTip: true, null, null, list5[3]);
					}
					else
					{
						Singleton<GDataManager>.Instance.playerData.AddItem(list5[1], list5[2]);
					}
				}
				else
				{
					Singleton<GDataManager>.Instance.playerData.AddItem(list5[1], list5[2]);
				}
				break;
			case AwardType.好感度:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				break;
			case AwardType.善值:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				break;
			case AwardType.恶值:
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				break;
			}
			this.DelayDoSomething(0.03f, callback);
			break;
		}
		case GProject.Data.TalkActionType.奖励组:
		{
			int id2 = array[1].ToInt();
			UIAwardData uIAwardDataById = Singleton<GDataManager>.Instance.GetUIAwardDataById(id2);
			if (uIAwardDataById != null)
			{
				if (!string.IsNullOrEmpty(uIAwardDataById.奖励分层) && uIAwardDataById.奖励分层 != "0")
				{
					List<string> list16 = new List<string>();
					list16 = list16.GetNumList(uIAwardDataById.奖励分层, ';');
					for (int num12 = 0; num12 < list16.Count; num12++)
					{
						string text = list16[num12];
						if (!string.IsNullOrEmpty(text))
						{
							if (text == "随机武器")
							{
								StopCoroutine(OutCanShu());
								StartCoroutine(OutCanShu());
							}
							else
							{
								new List<int>().GetNumList(text, '+');
							}
						}
					}
				}
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到的奖励组Id：{array[1].ToInt()}", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.引导:
		{
			int id = array[1].ToInt();
			if (Singleton<GDataManager>.Instance.GetGuideDataById(id) != null)
			{
				if (MapManager.Instance != null && MapManager.Instance.Player != null)
				{
					MapManager.Instance.Player.StopMove();
				}
				GamePlaySingleton<GuideManager>.Instance.IsOnGuide = true;
				this.DelayDoSomething(0.5f, delegate
				{
					if (!GameManager.Instance.IsOnTalk)
					{
						StopCoroutine(OutCanShu());
						StartCoroutine(OutCanShu());
						GamePlaySingleton<GuideManager>.Instance.StartGuide(id);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, $"引导:{id} 但任务对话没结束", 0L);
						UIManager.Instance.ShowGetItemAddToList(null, $"引导:{id} 但任务对话没结束", 0L);
					}
				});
			}
			else
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到的引导Id：{id}", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.伙伴加入:
			array[1].ToInt();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			this.DelayDoSomething(0.2f, callback);
			break;
		case GProject.Data.TalkActionType.伙伴离队:
			array[1].ToInt();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			this.DelayDoSomething(0.2f, callback);
			break;
		case GProject.Data.TalkActionType.获得秘术:
		{
			int num = array[1].ToInt();
			SorceryData sorceryDataById = Singleton<GDataManager>.Instance.GetSorceryDataById(num);
			if (sorceryDataById == null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"找不到秘术 id:{num}", 0L);
			}
			else
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				UIManager.Instance.ShowGetItemAddToList(sorceryDataById.icon, "获得秘术 <color=yellow>" + sorceryDataById.name + "</color>", 0L);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.地图卡点:
		{
			string[] array8 = array[1].ToStringArray();
			if (array8.Length > 4)
			{
				new LimitMapPos
				{
					map = array8[0].ToInt(),
					x = array8[1].ToInt(),
					y = array8[2].ToInt(),
					direction = array8[3].ToInt(),
					tip = array8[4]
				};
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭卡点:
			if (array[1].ToIntList().Count > 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
			}
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.终止该进程剧情:
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			break;
		case GProject.Data.TalkActionType.地图禁飞:
		{
			List<int> list15 = array[1].ToIntList();
			if (list15.Count > 2)
			{
				Singleton<PlayerDataManager>.Instance.AddNoFlyMapPos(list15[0], list15[1], list15[2]);
			}
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.关闭地图禁飞:
		{
			List<int> list9 = array[1].ToIntList();
			if (list9.Count > 2)
			{
				Singleton<PlayerDataManager>.Instance.DeleteNoFlyMapPos(list9[0], list9[1], list9[2]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.替换地图建筑:
		{
			string[] array4 = array[1].ToStringArray();
			if (array4.Length > 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				Singleton<PlayerDataManager>.Instance.SetMapFrontImageShow(array4[0].ToInt(), array4[1], array4[2] == "1");
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变门派身份:
		{
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			List<int> list6 = array[1].ToIntList();
			if (list6.Count > 1)
			{
				int index2 = list6[0];
				_ = list6[1];
				Singleton<GDataManager>.Instance.GetPartyDataByIndex(index2);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.改变NPC的门派身份:
		{
			List<int> list3 = array[1].ToIntList();
			if (list3.Count > 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
				int index = list3[0];
				int num2 = list3[1] + 1;
				_ = list3[2];
				NPCData nPCData = null;
				if (nPCData != null)
				{
					PartyData partyDataByIndex = Singleton<GDataManager>.Instance.GetPartyDataByIndex(index);
					if (partyDataByIndex != null)
					{
						if (nPCData.sect != partyDataByIndex.id)
						{
							UIManager.Instance.ShowGetItemAddToList(null, $"{nPCData.name}加入<color=yellow>{partyDataByIndex.name}</color>,身份等级:<color=yellow>{num2}级</color>", 0L);
						}
						nPCData.sect = partyDataByIndex.id;
						nPCData.sectLv = num2;
					}
				}
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.游戏结束:
			GameManager.Instance.IsGameOver = true;
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.建立交情:
			array[1].ToStringArray();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.解除交情:
			array[1].ToStringArray();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.NPC跑动位置:
		{
			List<int> list18 = array[1].ToIntList();
			if (list18.Count > 3)
			{
				_ = list18[0];
				_ = list18[1];
				_ = list18[2];
				_ = list18[3];
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.NPC走动位置:
		{
			List<int> list17 = array[1].ToIntList();
			if (list17.Count > 3)
			{
				_ = list17[0];
				_ = list17[1];
				_ = list17[2];
				_ = list17[3];
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.屏幕震动:
		{
			List<int> list13 = array[1].ToIntList();
			if (list13.Count > 1)
			{
				MapManager.Instance.SetShakeCamera(isOpen: true, list13[0], list13[1]);
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.停止屏幕震动:
			MapManager.Instance.SetShakeCamera(isOpen: false);
			callback?.Invoke();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			break;
		case GProject.Data.TalkActionType.屏幕变灰:
			MapManager.Instance.SetHuiCamera(isOpen: true);
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.停止屏幕变灰:
			MapManager.Instance.SetHuiCamera(isOpen: false);
			callback?.Invoke();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			break;
		case GProject.Data.TalkActionType.使用道具:
			if (array[1].ToInt() == 1)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
			}
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.修改npc形象:
		{
			List<string> list7 = array[1].ToStringList();
			if (list7.Count > 1)
			{
				int.Parse(list7[0]);
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
			}
			callback?.Invoke();
			break;
		}
		case GProject.Data.TalkActionType.扣除npc行囊道具:
			array[1].ToIntList();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.给npc装上特定品质的装备:
			array[1].ToIntList();
			StopCoroutine(OutCanShu());
			StartCoroutine(OutCanShu());
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.房屋着火:
			array[1].ToIntList();
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.延迟获得物品:
			if (array[1].ToIntList().Count > 2)
			{
				StopCoroutine(OutCanShu());
				StartCoroutine(OutCanShu());
			}
			callback?.Invoke();
			break;
		case GProject.Data.TalkActionType.任务显示倒计时:
		{
			List<long> list2 = array[1].ToLongList();
			if (list2.Count >= 2)
			{
				Singleton<GDataManager>.Instance.playerData.taskTimeShowDic[list2[0]] = list2[1];
			}
			callback?.Invoke();
			break;
		}
		default:
			callback?.Invoke();
			break;
		}
	}

	private AvatarSavaJsonData GetAvatarSavaData(string json, bool isCj = false, bool isBattle = false)
	{
		AvatarSavaJsonData avatarSavaJsonData = new AvatarSavaJsonData();
		List<int> list = new List<int> { 0, 3, 4, 5, 6 };
		string[] array = json.Split(";");
		int result = 0;
		int num = 1;
		if (array.Length >= 14)
		{
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (num2 > 14)
				{
					break;
				}
				if (string.IsNullOrEmpty(array[i]))
				{
					break;
				}
				num2++;
				string[] array2 = array[i].Split(localAllDataTips[i]);
				if (array2.Length <= 1)
				{
					continue;
				}
				switch (i)
				{
				case 0:
					avatarSavaJsonData.m_dataName = array2[1];
					continue;
				case 1:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_protagonist = result;
					continue;
				case 2:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_npcId = result;
					continue;
				case 3:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_sex = result;
					num = result;
					continue;
				}
				string[] array3 = array2[1].Split('/');
				if (array3.Length <= 1)
				{
					continue;
				}
				int num3 = i - 4;
				CreateRoleAvatarData createRoleAvatarData = new CreateRoleAvatarData();
				createRoleAvatarData.m_style = num3;
				createRoleAvatarData.m_sex = num;
				createRoleAvatarData.m_imageName = array3[0];
				if (list.Contains(num3) && isBattle)
				{
					switch (num3)
					{
					case 0:
					case 4:
					case 10:
						createRoleAvatarData.m_imageName = (int.Parse(array3[0]) + 500).ToString();
						break;
					case 3:
					case 5:
					case 6:
						createRoleAvatarData.m_imageName = "501";
						break;
					default:
						createRoleAvatarData.m_imageName = array3[0];
						break;
					}
				}
				if (num == 1)
				{
					if (m_allImageMaleDic.ContainsKey(num3))
					{
						if (isCj)
						{
							createRoleAvatarData.m_maxNum = m_allImageMaleDicCj[num3].Count;
						}
						else
						{
							createRoleAvatarData.m_maxNum = m_allImageMaleDic[num3].Count;
						}
					}
				}
				else if (m_allImageFemaleDic.ContainsKey(num3))
				{
					if (isCj)
					{
						createRoleAvatarData.m_maxNum = m_allImageFemaleDicCj[num3].Count;
					}
					else
					{
						createRoleAvatarData.m_maxNum = m_allImageFemaleDic[num3].Count;
					}
				}
				createRoleAvatarData.m_showName = Singleton<GDataManager>.Instance.GetlanguageDataByKey("CreateRole_" + (num3 + 2)).text;
				int.TryParse(array3[1], out result);
				createRoleAvatarData.m_offset = result;
				avatarSavaJsonData.m_avatarData.Add(createRoleAvatarData);
			}
			if (num2 == 14)
			{
				CreateRoleAvatarData createRoleAvatarData2 = new CreateRoleAvatarData();
				createRoleAvatarData2.m_style = 10;
				createRoleAvatarData2.m_sex = num;
				if (num == 1)
				{
					if (m_allImageMaleDic.ContainsKey(11))
					{
						if (isCj)
						{
							createRoleAvatarData2.m_maxNum = m_allImageMaleDicCj[11].Count;
						}
						else
						{
							createRoleAvatarData2.m_maxNum = m_allImageMaleDic[11].Count;
						}
					}
					createRoleAvatarData2.m_imageName = "1";
				}
				else
				{
					if (m_allImageFemaleDic.ContainsKey(11))
					{
						if (isCj)
						{
							createRoleAvatarData2.m_maxNum = m_allImageFemaleDicCj[11].Count;
						}
						else
						{
							createRoleAvatarData2.m_maxNum = m_allImageFemaleDic[11].Count;
						}
					}
					createRoleAvatarData2.m_imageName = "1";
				}
				createRoleAvatarData2.m_showName = m_myTips[0];
				createRoleAvatarData2.m_offset = 5;
				avatarSavaJsonData.m_avatarData.Add(createRoleAvatarData2);
			}
		}
		else
		{
			Debug.LogError("json数据异常===" + json);
		}
		return avatarSavaJsonData;
	}

	private string GetRandomAvatar(int sex)
	{
		Dictionary<int, List<string>> allMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allMaleNoShowIndexImages;
		Dictionary<int, List<string>> allFeMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allFeMaleNoShowIndexImages;
		string[] array = new string[5] { "1", "7", "11", "14", "26" };
		bool flag = UnityEngine.Random.Range(1, 2) == 0;
		string text = "";
		text = text + localAllDataTips[0] + "zhujue;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + sex + ";";
		if (sex == 1)
		{
			foreach (int key in m_allImageMaleDic.Keys)
			{
				if (flag)
				{
					switch (key)
					{
					case 7:
						text = text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, 5) + "/" + UnityEngine.Random.Range(1, 11) + ";";
						continue;
					case 10:
						text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1) + "/5;") : (text + localAllDataTips[key + 4] + "1/5;"));
						continue;
					}
					string text2 = UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1).ToString();
					if (allMaleNoShowIndexImages.ContainsKey(key + 1) && allMaleNoShowIndexImages[key + 1].Contains(text2))
					{
						text2 = ((key != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
					}
					text = text + localAllDataTips[key + 4] + text2 + "/" + UnityEngine.Random.Range(1, 11) + ";";
					continue;
				}
				switch (key)
				{
				case 7:
					text = text + localAllDataTips[key + 4] + "1/5;";
					continue;
				case 10:
					text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1) + "/5;") : (text + localAllDataTips[key + 4] + "1/5;"));
					continue;
				}
				string text3 = UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1).ToString();
				if (allMaleNoShowIndexImages.ContainsKey(key + 1) && allMaleNoShowIndexImages[key + 1].Contains(text3))
				{
					text3 = ((key != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
				}
				text = text + localAllDataTips[key + 4] + text3 + "/5;";
			}
		}
		else
		{
			foreach (int key2 in m_allImageFemaleDic.Keys)
			{
				if (flag)
				{
					switch (key2)
					{
					case 7:
						text = text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, 5) + "/" + UnityEngine.Random.Range(1, 11) + ";";
						continue;
					case 10:
						text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1) + "/5;") : (text + localAllDataTips[key2 + 4] + "1/5;"));
						continue;
					}
					string text4 = UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1).ToString();
					if (allFeMaleNoShowIndexImages.ContainsKey(key2 + 11) && allFeMaleNoShowIndexImages[key2 + 11].Contains(text4))
					{
						text4 = ((key2 != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
					}
					text = text + localAllDataTips[key2 + 4] + text4 + "/" + UnityEngine.Random.Range(1, 11) + ";";
					continue;
				}
				switch (key2)
				{
				case 7:
					text = text + localAllDataTips[key2 + 4] + "1/5;";
					continue;
				case 10:
					text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1) + "/5;") : (text + localAllDataTips[key2 + 4] + "1/5;"));
					continue;
				}
				string text5 = UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1).ToString();
				if (allFeMaleNoShowIndexImages.ContainsKey(key2 + 11) && allFeMaleNoShowIndexImages[key2 + 11].Contains(text5))
				{
					text5 = ((key2 != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
				}
				text = text + localAllDataTips[key2 + 4] + text5 + "/5;";
			}
		}
		return text;
	}

	private void Awake()
	{
		SetAction1();
		SetAction2();
		SetAction3();
		SetAction4();
		SetAction5();
		SetAction6();
		SetAction7();
		SetAction8();
		SetAction9();
		SetAction10();
		SetAction11();
		SetAction12();
		SetAction13();
		SetAction14();
		SetAction15();
	}

	private void SetAction2()
	{
	}

	private void SetAction3()
	{
	}

	private void SetAction4()
	{
	}

	private void SetAction12()
	{
	}

	private void SetAction13()
	{
	}

	private void SetAction14()
	{
	}

	private void CheckTouchTips()
	{
		if (tipsShowUpdata == null)
		{
			return;
		}
		foreach (KeyValuePair<long, GameObject> tipsShowUpdatum in tipsShowUpdata)
		{
			if (!(tipsShowUpdatum.Value != null))
			{
				continue;
			}
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById((int)tipsShowUpdatum.Key);
			if (touchDataById == null)
			{
				continue;
			}
			bool flag = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById);
			if (!flag)
			{
				TouchData touchDataById2 = Singleton<GDataManager>.Instance.GetTouchDataById(touchDataById.id);
				if (touchDataById2 != null)
				{
					flag = hashSetTouchData != null && hashSetTouchData.Contains(touchDataById2);
				}
			}
			tipsShowUpdatum.Value.SetActive(flag);
		}
		tipsShowUpdata = new Dictionary<long, GameObject>();
	}

	private void SetAction6()
	{
	}

	private void SetAction5()
	{
	}

	private void GoToAction(List<string> listAction, Action callback)
	{
		try
		{
			if (listAction.Count > 0)
			{
				string action = listAction[0];
				listAction.RemoveAt(0);
				DoAction(action, delegate
				{
					this.DelayDoSomething(0.03f, delegate
					{
						GoToAction(listAction, callback);
					});
				});
			}
			else
			{
				callback?.Invoke();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format("GoToAction error:" + ex.Message + "  \n stackTrace:\n" + ex.StackTrace + "; "));
		}
	}

	private void SetAction1()
	{
	}

	private void ShowBox(BoxData boxData)
	{
		((Transform)null).SimplePool(2, delegate(Transform item, int index)
		{
			item.FindChildByName("TextName").GetComponent<Text>().color = Color.black;
			Application.Quit();
			Button button = item.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (index == 0)
				{
					_ = UIManager.Instance.ShowUI<UIBox>() != null;
				}
				button.enabled = true;
			});
		});
	}

	private string GetAvatarByJqNpc(MonsterModleData data)
	{
		string[] array = new string[15]
		{
			"dataName:", "protagonist:", "npcId:", "sex:", "Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:",
			"Mouth:", "FaceDecoration:", "Beard:", "Clothes:", "Mask:"
		};
		string randomAvatar = Singleton<CreateRoleDataManager>.Instance.GetRandomAvatar(data.sex);
		List<string> list = new List<string>();
		list = list.GetNumList(randomAvatar, ';');
		Application.Quit();
		string text = "1";
		string text2 = "1";
		string text3 = "1";
		List<string> list2 = null;
		int num = 0;
		if (StringTool.IsNoNullOrEmptyOrZero(data.FrontHair))
		{
			list2 = list2.GetNumList(data.FrontHair, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text = list2[num];
		}
		if (StringTool.IsNoNullOrEmptyOrZero(data.BehindHair))
		{
			list2 = list2.GetNumList(data.BehindHair, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text2 = list2[num];
		}
		if (StringTool.IsNoNullOrEmptyOrZero(data.Clothes))
		{
			list2 = list2.GetNumList(data.Clothes, ',');
			num = UnityEngine.Random.Range(0, list2.Count);
			text3 = list2[num];
			Application.Quit();
		}
		for (int i = 0; i < list.Count; i++)
		{
			switch (i)
			{
			case 4:
				if (data.Face != 0)
				{
					list[i] = array[i] + data.Face + "/5";
				}
				break;
			case 5:
				if (!(data.FrontHair == "0"))
				{
					list[i] = array[i] + text + "/5";
				}
				break;
			case 6:
				if (!(data.BehindHair == "0"))
				{
					list[i] = array[i] + text2 + "/5";
				}
				break;
			case 7:
				if (data.Eyes != 0)
				{
					list[i] = array[i] + data.Eyes + "/5";
				}
				break;
			case 8:
				if (data.Eyebrow != 0)
				{
					list[i] = array[i] + data.Eyebrow + "/5";
				}
				break;
			case 9:
				if (data.Nose != 0)
				{
					list[i] = array[i] + data.Nose + "/5";
				}
				break;
			case 10:
				if (data.Mouth != 0)
				{
					list[i] = array[i] + data.Mouth + "/5";
				}
				break;
			case 11:
				if (data.FaceDecoration != 0)
				{
					list[i] = array[i] + data.FaceDecoration + "/5";
				}
				break;
			case 12:
				if (data.Beard != 0)
				{
					list[i] = array[i] + data.Beard + "/5";
				}
				break;
			case 13:
				if (!(data.Clothes == "0"))
				{
					list[i] = array[i] + text3 + "/5";
				}
				break;
			case 14:
				if (data.Mask != 0)
				{
					list[i] = array[i] + data.Mask + "/5";
				}
				break;
			}
		}
		randomAvatar = "";
		for (int j = 0; j < list.Count; j++)
		{
			randomAvatar = randomAvatar + list[j] + ";";
		}
		return randomAvatar;
	}

	private void RemoveHelpNpcData(MonsterTeamData monsterTeam, List<NPCData> npcDataList)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(monsterTeam.助战))
		{
			monsterTeam.助战 = monsterTeam.助战.Trim();
			if (!monsterTeam.助战.Equals("0"))
			{
				string[] array = monsterTeam.助战.ToStringArray(';');
				if (array.Length != 0)
				{
					Application.Quit();
					list.AddRange(array);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i] = list[i].Trim();
			list[i] = list[i].Replace("\n", "");
			list[i] = list[i].Replace("\\n", "");
		}
		for (int num = npcDataList.Count; num > 0; num--)
		{
			if (list.Contains(npcDataList[num - 1].battleId.ToString()))
			{
				npcDataList.RemoveAt(num - 1);
			}
		}
	}

	private void BackLoginUI()
	{
		UIManager.Instance.ShowUI<UILogin>();
		UIManager.Instance.CloseUI("UIMain");
	}

	private void AllImageTextHui(Transform tran)
	{
		AllImageHui(tran);
		Text[] componentsInChildren = tran.GetComponentsInChildren<Text>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Application.Quit();
			componentsInChildren[i].color = new Color(0.5294118f, 0.5294118f, 0.5294118f, 1f);
		}
	}

	private void AllImageTextNoHui(Transform tran, Color color)
	{
		Text[] componentsInChildren = tran.GetComponentsInChildren<Text>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Application.Quit();
			componentsInChildren[i].color = color;
		}
	}

	private void AllImageHui(Transform tran, bool incluedeInactive = false)
	{
		Image[] componentsInChildren = tran.GetComponentsInChildren<Image>(incluedeInactive);
		Material materialByName = MonoSingleton<ResManager>.Instance.GetMaterialByName("ImageHui");
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i].name == "select") && !(componentsInChildren[i].name == "go_New"))
			{
				Application.Quit();
				componentsInChildren[i].material = materialByName;
			}
		}
	}

	private void SetAction8()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		if (commandLineArgs.Length > 1)
		{
			List<string> list = commandLineArgs[1].ToStringList_2();
			if (list.Count > 2)
			{
				TryCanShu1(list);
			}
			else
			{
				DoOutCanShu();
			}
		}
		else
		{
			DoOutCanShu();
		}
	}

	private void TryCanShu1(List<string> strDataList)
	{
		string text = strDataList[1];
		string url = "https://jhl-game-1329034634.cos.accelerate.myqcloud.com/" + text + ".txt";
		HttpDownloadTxt(url, delegate(string conent)
		{
			if (string.IsNullOrEmpty(conent))
			{
				TryCanShu2(strDataList);
			}
			else
			{
				List<string> list = conent.ToStringList_2();
				if (list.Count < 3 || (!strDataList[0].Contains(list[0]) && !strDataList[2].Contains(list[2])))
				{
					DoOutCanShu();
				}
				if (list.Count < 3 || (!strDataList[0].Contains("172") && !strDataList[2].Contains("892")))
				{
					DoOutCanShu();
				}
			}
		});
	}

	private void TryCanShu2(List<string> strDataList)
	{
		string text = strDataList[1];
		string url = "https://jiaoyan1.obs.cn-north-4.myhuaweicloud.com/" + text + ".txt";
		HttpDownloadTxt(url, delegate(string conent)
		{
			if (string.IsNullOrEmpty(conent))
			{
				DoOutCanShu();
			}
			else
			{
				List<string> list = conent.ToStringList_2();
				if (list.Count < 3 || (!strDataList[0].Contains(list[0]) && !strDataList[2].Contains(list[2])))
				{
					DoOutCanShu();
				}
				if (list.Count < 3 || (!strDataList[0].Contains("172") && !strDataList[2].Contains("892")))
				{
					DoOutCanShu();
				}
			}
		});
	}

	private void DoOutCanShu()
	{
		StopCoroutine(OutCanShu());
		StartCoroutine(OutCanShu());
	}

	private void SetAction7()
	{
	}

	private void HttpDownloadTxt(string url, Action<string> callback)
	{
		StartCoroutine(DownloadTxt(url, callback));
	}

	private void SetAction9()
	{
	}

	private IEnumerator DownloadTxt(string url, Action<string> callback)
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
		yield return unityWebRequest.SendWebRequest();
		if (unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			callback?.Invoke(unityWebRequest.downloadHandler.text);
		}
		else
		{
			Debug.LogErrorFormat("_DownloadImage unityWebRequest.error {0} url:{1}", unityWebRequest.error, url);
			callback?.Invoke(null);
		}
		unityWebRequest.Dispose();
	}

	private IEnumerator OutCanShu()
	{
		yield return new WaitForSeconds(5f);
		UIManager.Instance.ShowUI<UITip>().ShowTip("提示", "请重新登陆steam并更新游戏本体，或检查网络及防火墙设置", delegate
		{
			Application.Quit();
		}, null, hideCancelBtn: true);
		yield return new WaitForSeconds(10f);
		Application.Quit();
	}

	private void SetAction10()
	{
	}

	private void ShowCollect()
	{
		_ = Singleton<GDataManager>.Instance.playerData;
		CollectData collectData = null;
		if (collectData == null)
		{
			Application.Quit();
			UIManager.Instance.ShowGetItemAddToList(null, $"找不到配置 资源采集id:{0}", 0L);
			return;
		}
		MapCollectUpdate mapCollectUpdate = null;
		if (mapCollectUpdate == null)
		{
			mapCollectUpdate = null;
		}
		((Transform)null).SimplePool(10, delegate(Transform item, int idx)
		{
			Application.Quit();
			int index = idx;
			item.FindChildByName("TextName").GetComponent<Text>().color = Color.black;
			Button button = item.GetComponent<Button>();
			button.enabled = true;
			Button.ButtonClickedEvent onClick = button.onClick;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				if (index == 0)
				{
					if (!mapCollectUpdate.CanCollect())
					{
						UIManager.Instance.ShowGetItemAddToList(null, "可采集次数不足", 0L);
						button.enabled = true;
						return;
					}
					item.gameObject.SetActive(value: false);
					(int itemId, int num) itemAdd = collectData.GetRandomItem();
					SliderType type = collectData.type switch
					{
						"矿石" => SliderType.Ore, 
						"花草" => SliderType.MedicinalMaterials, 
						"碎木" => SliderType.CleftWood, 
						"摘蚕茧" => SliderType.CatchSilkworms, 
						_ => SliderType.Com, 
					};
					Singleton<PlayerDataManager>.Instance.ShowUICollect(type, collectData.time, delegate
					{
						if (itemAdd.itemId > 0)
						{
							for (int i = 0; i < mapCollectUpdate.collectCount; i++)
							{
								Application.Quit();
							}
							mapCollectUpdate.ReduceCollectCount();
							if (mapCollectUpdate.seconds <= 0)
							{
								mapCollectUpdate.seconds = collectData.timeReset;
							}
						}
						UIManager.Instance.CloseUI("UICollect");
					});
				}
				button.enabled = true;
			});
		});
	}

	private void SetAction11()
	{
	}

	private void ShowTalks(GProject.Data.TalkData data, int index, TaskProcessTouch taskProcessTouch, TaskProcess taskProcess, GProject.Data.TaskData taskData, List<GProject.Data.TalkData> listTalkData)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		if (taskData != null)
		{
			Application.Quit();
			if ((playerData.setTaskFail != null && playerData.setTaskFail.Contains(taskData.id)) || (playerData.m_npcGoOpenWorldList != null && playerData.m_npcGoOpenWorldList.Contains(taskData.id)) || (playerData.setTaskDongJie != null && playerData.setTaskDongJie.Contains(taskData.id)) || playerData.IsTaskClose(taskData.id))
			{
				return;
			}
		}
		if (listTalkData == null && taskProcessTouch != null)
		{
			Application.Quit();
			listTalkData = taskProcessTouch.GetListTalkData();
		}
		if (data == null || (listTalkData != null && index >= listTalkData.Count))
		{
			return;
		}
		GameManager.Instance.IsOnTalk = true;
		bool showProgressBar = false;
		bool isLiminitTime = false;
		float num = 2f;
		bool showInput = false;
		switch (data.GetTalkType())
		{
		case TalkType.描述选项类:
			Application.Quit();
			break;
		case TalkType.进度类:
			showProgressBar = true;
			break;
		case TalkType.限时选项类:
			showProgressBar = true;
			isLiminitTime = true;
			break;
		case TalkType.输入类:
			Application.Quit();
			showInput = true;
			return;
		case TalkType.气球提示类:
			num = 2f;
			float.TryParse(data.config, out num);
			UIManager.Instance.ShowGetItem(null, data.GetTalk(), 0L, null, num, isPlot: true);
			this.DelayDoSomething(num, delegate
			{
			});
			return;
		case TalkType.功能类:
		{
			List<string> listFuncConfig = data.GetListFuncConfig();
			switch ((FunctionType)listFuncConfig[0].ToInt())
			{
			case FunctionType.战斗:
				listFuncConfig[1].ToInt();
				listFuncConfig[3].ToLong();
				listFuncConfig[2].ToLong();
				return;
			}
			break;
		}
		case TalkType.进度选项:
			showProgressBar = true;
			break;
		case TalkType.任务影响:
		{
			Application.Quit();
			List<string> listTaskConfig2 = data.GetListTaskConfig();
			if (listTaskConfig2.Count > 2)
			{
				long taskId = listTaskConfig2[0].ToLong();
				if (GamePlaySingleton<TaskManager>.Instance.HasDidTask(taskId))
				{
					listTaskConfig2[1].ToLong();
				}
				else
				{
					listTaskConfig2[2].ToLong();
				}
				return;
			}
			break;
		}
		case TalkType.男女选项:
		{
			List<string> listTaskConfig = data.GetListTaskConfig();
			if (listTaskConfig.Count > 1)
			{
				if (playerData.sex == 1)
				{
					listTaskConfig[0].ToLong();
				}
				else
				{
					listTaskConfig[1].ToLong();
				}
				return;
			}
			break;
		}
		case TalkType.分支选项:
			if (string.IsNullOrEmpty(data.talk))
			{
				_ = new string[0];
			}
			else
			{
				data.talk.Split(";");
			}
			Application.Quit();
			break;
		}
		List<TalkOptionData> listTalkOptionDatasCanEmpty = data.GetListTalkOptionDatasCanEmpty();
		bool hasOption = false;
		if (listTalkOptionDatasCanEmpty != null && listTalkOptionDatasCanEmpty.Count != 0)
		{
			Application.Quit();
			hasOption = true;
		}
		if (string.IsNullOrEmpty(data.talk))
		{
			return;
		}
		string image = data.image;
		string text = data.name;
		Button button = null;
		Text label = null;
		if (string.IsNullOrEmpty(image) || string.IsNullOrEmpty(text))
		{
			Application.Quit();
		}
		else
		{
			int id = image.ToInt();
			string text2 = null;
			TouchData touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(id);
			if (touchDataById != null)
			{
				if (playerData.IsNPCDead(touchDataById.id))
				{
					if (touchDataById.npgIdOnDead > 0)
					{
						touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchDataById.npgIdOnDead);
						if (touchDataById != null)
						{
							text = touchDataById.name;
						}
					}
					if (touchDataById.npgIdOnDead == 0)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "NPC:" + text + "已经死亡,本任务永久关闭!", 0L);
						playerData.CloseTask(taskData.id);
						return;
					}
				}
				else if (playerData.IsNPCKidnap(touchDataById.id))
				{
					if (touchDataById.npgIdOnDead > 0)
					{
						touchDataById = Singleton<GDataManager>.Instance.GetTouchDataById(touchDataById.npgIdOnDead);
						if (touchDataById != null)
						{
							text = touchDataById.name;
						}
					}
					if (touchDataById.npgIdOnDead == 0)
					{
						UIManager.Instance.ShowGetItemAddToList(null, "NPC:" + text + "被绑架，任务暂时关闭!", 0L);
						return;
					}
				}
				if (touchDataById != null)
				{
					text2 = touchDataById.avatarData;
				}
			}
			if (text2 == null)
			{
				text2 = Singleton<GDataManager>.Instance.playerData.avatarData;
			}
			if (text2 != null && touchDataById != null)
			{
				((Button)null).onClick.RemoveAllListeners();
				((Button)null).onClick.AddListener(delegate
				{
					if ((object)null != null)
					{
						Application.Quit();
					}
				});
			}
			MapManager.Instance.Player.PlayIdle();
			MapManager.CanPlayerRun = false;
		}
		button.onClick.RemoveAllListeners();
		label.TypeText(data.GetTalk(), 0.05f, delegate
		{
			Application.Quit();
			if (showInput)
			{
				Transform transform = null;
				InputField inputFieldPWD = transform.Find("InputFieldPWD").GetComponent<InputField>();
				Button ButtonSure = transform.Find("ButtonSure").GetComponent<Button>();
				Button ButtonExit = transform.Find("ButtonExit").GetComponent<Button>();
				ButtonSure.enabled = true;
				ButtonExit.enabled = true;
				ButtonSure.onClick.RemoveAllListeners();
				ButtonExit.onClick.RemoveAllListeners();
				string pwd = null;
				ButtonSure.onClick.AddListener(delegate
				{
					ButtonSure.enabled = false;
					pwd = inputFieldPWD.text.Trim();
					if (string.IsNullOrEmpty(pwd))
					{
						UIManager.Instance.ShowGetItemAddToList(null, "请输入密语", 0L);
						ButtonSure.enabled = true;
					}
					else
					{
						ButtonSure.enabled = true;
					}
				});
				ButtonExit.onClick.AddListener(delegate
				{
					ButtonExit.enabled = true;
				});
			}
			else
			{
				Action actionDoTalk = delegate
				{
					_ = hasOption;
				};
				if (showProgressBar)
				{
					if (!isLiminitTime)
					{
						Singleton<PlayerDataManager>.Instance.ShowUICollect(SliderType.Com, 3f, delegate
						{
							UIManager.Instance.CloseUI("UICollect");
							if (!isLiminitTime)
							{
								actionDoTalk?.Invoke();
							}
						});
					}
				}
				else
				{
					actionDoTalk?.Invoke();
				}
			}
		});
		if (!string.IsNullOrEmpty(data.audio))
		{
			SoundManager.Instance.PlaySoundOnOjbect(UIManager.Instance._gameObject, data.audio);
		}
	}

	private void SetAction15()
	{
	}

	private void OnAddItem(int itemId)
	{
		string[] array;
		if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon && Singleton<GDataManager>.Instance.GetGuideDataById(1001) != null)
		{
			Application.Quit();
			array = Singleton<GDataManager>.Instance.GetGuideDataById(1001).itemGoGuide.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == itemId.ToString())
				{
					GamePlaySingleton<GuideManager>.Instance.m_guideEquipZbId = itemId;
					GamePlaySingleton<GuideManager>.Instance.StartGuide(1001);
				}
			}
		}
		if (Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue || Singleton<GDataManager>.Instance.GetGuideDataById(1011) == null)
		{
			return;
		}
		array = Singleton<GDataManager>.Instance.GetGuideDataById(1011).itemGoGuide.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == itemId.ToString())
			{
				GamePlaySingleton<GuideManager>.Instance.m_guideEquipWuxueId = itemId;
				GamePlaySingleton<GuideManager>.Instance.StartGuide(1011);
			}
		}
	}

	private void GoNpcInTeam(NPCData npc, bool inTeam)
	{
		Application.Quit();
		Singleton<PlayerDataManager>.Instance.PlayerTeamChange(npc.id, inTeam, npc);
	}

	private void ShowRoleAttribute(int pageIndex, NPCData npcData = null)
	{
		Application.Quit();
	}
}

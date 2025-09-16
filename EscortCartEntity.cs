using System;
using System.Drawing;
using Cysharp.Threading.Tasks;
using IEvent;
using Spine;
using Spine.Unity;
using UnityEngine;

public class EscortCartEntity : MonoBehaviour
{
	private const string walkAnim = "walk_zheng1";

	private const string walkBackAnim = "walk_bei1";

	private const string walkLeftAnim = "walk_zheng1_zuo";

	private const string walkBackLeftAnim = "walk_bei1_zuo";

	private SkeletonAnimation anim;

	private Renderer renderer;

	private string lastPlayAnimName;

	private SetRoleAvatar avatar;

	private EscortCart cart;

	private int defaultLayerOrder;

	private Point[] pointPaths;

	private int curPointPathIndex;

	private bool isStop;

	public NpcEntity robNpcEntity;

	private TimeTrigger carStopRmainTrigger;

	public float SingleFrameCrossMapSpeed { get; private set; }

	public Point CurPoint => pointPaths[curPointPathIndex];

	public bool IsStop
	{
		get
		{
			return isStop;
		}
		set
		{
			isStop = value;
			anim.AnimationState.TimeScale = ((!isStop) ? 1 : 0);
		}
	}

	public Point GetRealPoint()
	{
		return MapManager.Instance?.curretMapView?.WorldToMap(base.transform.position) ?? CurPoint;
	}

	public EscortCart GetCart()
	{
		return cart;
	}

	private void Awake()
	{
		anim = GetComponentInChildren<SkeletonAnimation>();
		renderer = anim.GetComponent<Renderer>();
		defaultLayerOrder = renderer.sortingOrder;
		avatar = GetComponentInChildren<SetRoleAvatar>();
		EventSystem.Bind<GameObject>(EventName.ClickHandlerObj, OnClickHandlerObj);
		EventSystem.Bind<GameObject>(EventName.ClickHandlerObjYc, OnClickHandlerObjYc);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<GameObject>(EventName.ClickHandlerObj, OnClickHandlerObj);
		EventSystem.UnBind<GameObject>(EventName.ClickHandlerObjYc, OnClickHandlerObjYc);
	}

	public void ShowTalk()
	{
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart)
		{
			escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.PlayerRob, cart, cart.agencyId)
		};
		uI.m_npcTalk.SetUiData(cart.escortNpcData, null, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
	}

	private void OnClickHandlerObj(GameObject go)
	{
		if (!(go != base.gameObject) && !GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty && !cart.isDoingEscortTask)
		{
			ShowTalk();
		}
	}

	private void OnClickHandlerObjYc(GameObject go)
	{
		if (go != base.gameObject || IsStop || GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty || cart.isDoingEscortTask)
		{
			return;
		}
		if (MapManager.Instance.IsShowFlyChoose)
		{
			MapManager.Instance.RunToClickPoint();
			return;
		}
		Point point = MapManager.Instance.Player.GetPoint();
		Point curPoint = CurPoint;
		if (point.Equals(curPoint))
		{
			OnClickHandlerObj(go);
			return;
		}
		if (FunTool.GetDirectDis(curPoint, point) < 3)
		{
			IsStop = true;
			if (carStopRmainTrigger != null)
			{
				WorldTime.RemoveTimeTrigger(carStopRmainTrigger);
			}
			carStopRmainTrigger = WorldTime.OnTimeLaterTrigger(5, delegate
			{
				if (!UIManager.Instance.GetUI<UIMain>().GetIsTalkIng())
				{
					IsStop = false;
				}
			});
		}
		MapManager.Instance.Player.MoveToPoint(curPoint, NpcMoveType.Run);
	}

	private void LateUpdate()
	{
		AutoSetLayerOrder();
	}

	public void OnCreate(EscortCart cart)
	{
		this.cart = cart;
		if (CalPathPoints())
		{
			CreateAvatar();
			MyDirection dirction = CurPoint.GetDirction2(pointPaths[curPointPathIndex + 1]);
			PlayWalkAnim(dirction);
			if (cart.isDoingEscortTask)
			{
				MapManager.Instance.SetPauseRun();
			}
		}
	}

	private void CreateAvatar()
	{
		if (cart.escortNpcData == null)
		{
			cart.escortNpcData = GamePlaySingleton<EscortAgencyManager>.Instance.GenEscortNpcData(cart);
			Debug.LogWarning("镖车的镖师npc为空,尝试重新生成");
			if (cart.escortNpcData == null)
			{
				Debug.LogError("镖车的镖师npc生成失败");
				return;
			}
		}
		if (avatar == null)
		{
			Debug.LogWarning("镖车的avatar为空,尝试重新获取");
			avatar = GetComponentInChildren<SetRoleAvatar>();
			if (avatar == null)
			{
				Debug.LogWarning("镖车的avatar重新获取失败");
				return;
			}
		}
		avatar.SetData(cart.escortNpcData.avatarName, RoleAvatarShowStrle.HeadFrame_5);
	}

	private bool CalPathPoints()
	{
		Point point;
		if (cart.inMapPathIndex == 0)
		{
			point = FunTool.GetPoint(cart.AgencyData.cartGenPosStr);
		}
		else
		{
			int key = cart.mapPathList[cart.inMapPathIndex - 1];
			point = GamePlaySingleton<EscortAgencyManager>.Instance.PortalInfoDict[key][cart.InMapId].targetPos;
		}
		Point point2;
		if (cart.inMapPathIndex == cart.mapPathList.Count - 1)
		{
			point2 = cart.endPoint;
		}
		else
		{
			int key2 = cart.mapPathList[cart.inMapPathIndex + 1];
			point2 = GamePlaySingleton<EscortAgencyManager>.Instance.PortalInfoDict[cart.InMapId][key2].pos;
		}
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(point);
		SetPos(tileView.Postion);
		pointPaths = MapManager.Instance.RunToTileViewNpcEntity(point, point2);
		DeBugHelper.Log("镖车实体路点计算完毕:" + pointPaths.ToJsonString(), "red");
		if (pointPaths.Length == 0)
		{
			Debug.LogError($"镖车实体路线计算出错,路点列表长度为0,起点:{point},终点:{point2},地图id:{MapManager.Instance.GetCurrMapId()}");
			GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCart(cart.id);
			GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCartEntity(cart.id);
			if (cart.isDoingEscortTask)
			{
				MapManager.Instance.ResumeRun();
				UIManager.Instance.ShowGetItemAddToList(null, Singleton<LanguageManager>.Instance.GetTextByKey("EscortCalPathFailed"), 0L);
			}
			return false;
		}
		int playerWalkFrame = MapManager.Instance.Player.GetPlayerWalkFrame(NpcMoveType.Walk);
		CalSpeed(playerWalkFrame);
		SetPosWithProgress();
		return true;
	}

	private void CalSpeed(int singlePointFrame)
	{
		SingleFrameCrossMapSpeed = 1f / (float)(singlePointFrame * pointPaths.Length);
	}

	private void AutoSetLayerOrder()
	{
		if (MapManager.Instance == null || MapManager.Instance.curretMapView == null)
		{
			return;
		}
		Point pos = MapManager.Instance.curretMapView.WorldToMap(base.transform.position);
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(pos);
		if (!(tileView == null))
		{
			int num = ((tileView.tile.PLayer > 0) ? tileView.tile.PLayer : defaultLayerOrder);
			int num2 = 5;
			int num3 = num + num2;
			if (num3 != renderer.sortingOrder)
			{
				SetLayerOrder(num3);
			}
		}
	}

	private void SetLayerOrder(int layerOrder)
	{
		renderer.sortingOrder = layerOrder;
	}

	public int GetLayerOrder()
	{
		return renderer.sortingOrder;
	}

	private void SetPos(Vector3 pos)
	{
		base.transform.position = pos;
	}

	public void SetPosWithProgress()
	{
		if (!(MapManager.Instance.curretMapView == null) && pointPaths != null && pointPaths.Length != 0)
		{
			float value = (float)(pointPaths.Length - 1) * cart.inMapProgress;
			value = Math.Clamp(value, 0f, pointPaths.Length - 1);
			int num = (int)value;
			int value2 = num + 1;
			value2 = ((pointPaths.Length > 1) ? Math.Clamp(value2, 1, pointPaths.Length - 1) : 0);
			Point point = pointPaths[num];
			Point pos = pointPaths[value2];
			TileView tileView = MapManager.Instance.curretMapView.GetTileView(point);
			TileView tileView2 = MapManager.Instance.curretMapView.GetTileView(pos);
			float t = value - (float)num;
			Vector3 pos2 = Vector3.Lerp(tileView.Postion, tileView2.Postion, t);
			SetPos(pos2);
			if (CurPoint != point)
			{
				curPointPathIndex = num;
				OnPointChange();
				EventSystem.Fire(EventName.OnUpDataTouch);
			}
			if (robNpcEntity != null && robNpcEntity.GetPoint().Equals(CurPoint))
			{
				robNpcEntity.StopMove();
				UIMain uI = UIManager.Instance.GetUI<UIMain>();
				uI.m_npcTalk.CloseUI();
				uI.m_npcCorseTalk.CloseUI();
				ScriptTalkData scriptTalkData = new ScriptTalkData(ScriptTalkData.Type.EscortCart)
				{
					escortCartTalkData = new EscortCartTalkData(EscortCartTalkData.Type.NpcRob, cart, cart.agencyId)
				};
				uI.m_npcTalk.SetUiData(cart.robNpcData, robNpcEntity, isYeWaiBoss: false, captors: false, 0, scriptTalkData);
			}
		}
	}

	private void OnPointChange()
	{
		int value = curPointPathIndex + 1;
		value = Mathf.Clamp(value, 0, pointPaths.Length - 1);
		Point point = pointPaths[value];
		if (!CurPoint.Equals(point))
		{
			MyDirection dirction = CurPoint.GetDirction2(point);
			PlayWalkAnim(dirction);
		}
		if (cart.isDoingEscortTask)
		{
			HandleDoingEscortTask();
		}
		if (curPointPathIndex == pointPaths.Length - 1)
		{
			GamePlaySingleton<EscortAgencyManager>.Instance.RemoveCartEntity(cart.id);
		}
	}

	private async void ResetBoxCollider()
	{
		BoxCollider box = GetComponentInChildren<BoxCollider>();
		box.enabled = false;
		await UniTask.Yield();
		if (!(box == null))
		{
			box.enabled = true;
		}
	}

	private void PlayWalkAnim(MyDirection dir)
	{
		if (anim.AnimationState != null)
		{
			string text = GetWalkAnim(dir);
			Vector3 localScale = base.transform.localScale;
			switch (dir)
			{
			case MyDirection.Up:
			case MyDirection.Right:
				localScale.x = MathF.Abs(localScale.x);
				break;
			case MyDirection.Down:
			case MyDirection.Left:
				localScale.x = 0f - MathF.Abs(localScale.x);
				break;
			}
			base.transform.localScale = localScale;
			if (!(lastPlayAnimName == text))
			{
				lastPlayAnimName = text;
				anim.AnimationState.ClearTracks();
				anim.skeleton.SetToSetupPose();
				TrackEntry trackEntry = anim.AnimationState.SetAnimation(0, text, loop: true);
				anim.Update(0f);
				trackEntry.AttachmentThreshold = 1f;
				trackEntry.MixDuration = 0f;
			}
		}
	}

	private string GetWalkAnim(MyDirection dir)
	{
		return dir switch
		{
			MyDirection.Up => "walk_bei1", 
			MyDirection.Left => "walk_bei1_zuo", 
			MyDirection.Right => "walk_zheng1", 
			MyDirection.Down => "walk_zheng1_zuo", 
			_ => "walk_zheng1", 
		};
	}

	private void HandleDoingEscortTask()
	{
		if (cart.IsArrived)
		{
			MapManager.Instance.ResumeRun();
			UITip uITip = UIManager.Instance.ShowUI<UITip>();
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Tips");
			string textByKey2 = Singleton<LanguageManager>.Instance.GetTextByKey("EscortTaskSuccess");
			uITip.ShowTip(textByKey, textByKey2, delegate
			{
				int escortTaskDays = cart.escortTaskDays;
				foreach (var awardItem in cart.TaskLvData.awardItemList)
				{
					int item = awardItem.itemId;
					int item2 = awardItem.num;
					int num2 = item2;
					if (item == 1002)
					{
						num2 = item2 * escortTaskDays + cart.TaskLvData.baseGoldAward;
					}
					Singleton<GDataManager>.Instance.playerData.AddItem(item, num2);
				}
				GamePlaySingleton<EscortAgencyManager>.Instance.ChangePrestige(cart.agencyId, cart.TaskLvData.awardPrestige);
			}, null, hideCancelBtn: true);
		}
		else
		{
			PlayerFollow2();
			if (cart.robNpcData == null && robNpcEntity == null && curPointPathIndex >= 5 && curPointPathIndex < pointPaths.Length - 5)
			{
				RandomGenRobNpc();
			}
			if (curPointPathIndex == pointPaths.Length - 1)
			{
				int currMapId = MapManager.Instance.GetCurrMapId();
				int num = cart.mapPathList[cart.inMapPathIndex + 1];
				EscortAgencyManager.PortalInfo portalInfo = GamePlaySingleton<EscortAgencyManager>.Instance.PortalInfoDict[currMapId][num];
				GameManager.Instance.GoToMapPos(num, portalInfo.targetPos.X, portalInfo.targetPos.Y, null, showLoadingView: true);
			}
		}
	}

	private void PlayerFollow()
	{
		if ((cart.inMapPathIndex == 0 || curPointPathIndex >= 3) && curPointPathIndex < pointPaths.Length - 1)
		{
			MapManager.Instance.SetPauseRun();
			Role player = MapManager.Instance.Player;
			Point point = player.GetPoint();
			NpcMoveType zouPaoStyle = NpcMoveType.Walk;
			if (Math.Abs(CurPoint.X - point.X) >= 3 || Math.Abs(CurPoint.Y - point.Y) >= 3)
			{
				zouPaoStyle = NpcMoveType.Run;
			}
			Point point2 = pointPaths[curPointPathIndex - 1];
			player.MoveToPoint(point2, zouPaoStyle);
		}
	}

	private void PlayerFollow2()
	{
		if (curPointPathIndex >= 1)
		{
			Role player = MapManager.Instance.Player;
			Point point = player.GetPoint();
			int playerWalkFrame = MapManager.Instance.Player.GetPlayerWalkFrame(NpcMoveType.Walk);
			int num = Math.Abs(CurPoint.X - point.X);
			int num2 = Math.Abs(CurPoint.Y - point.Y);
			if (num <= 1 && num2 <= 1)
			{
				playerWalkFrame -= 5;
			}
			else
			{
				playerWalkFrame += Math.Max(num, num2) * 5;
				playerWalkFrame = Math.Min(100, playerWalkFrame);
			}
			CalSpeed(playerWalkFrame);
			if (!player.IsRunning)
			{
				MapManager.Instance.SetPauseRun();
				Point point2 = pointPaths[pointPaths.Length - 1];
				player.MoveToPoint(point2);
			}
		}
	}

	public void PlayerRunToStart()
	{
		Point point = FunTool.GetPoint(cart.AgencyData.cartGenPosStr);
		MapManager.Instance.Player.MoveToPoint(point, NpcMoveType.Run);
	}

	public void SetPlayerPosToRear()
	{
		Role player = MapManager.Instance.Player;
		Point point = pointPaths[curPointPathIndex - 1];
		player.SetPoint(point);
	}

	private void RandomGenRobNpc()
	{
		if (cart.npcRobTriggeredCount < 3 && UnityEngine.Random.Range(0, 100) < cart.TaskLvData.genRobNpcPercent)
		{
			Point robNpcPoint = GetRobNpcPoint();
			NPCData npcData = GamePlaySingleton<EscortAgencyManager>.Instance.GenRobNpcData(cart.id, robNpcPoint);
			GenRobNpcEntity(npcData);
			cart.npcRobTriggeredCount++;
		}
	}

	public void GenRobNpcEntity(NPCData npcData)
	{
		robNpcEntity = GamePlaySingleton<EscortAgencyManager>.Instance.GenRobNpcEntity(npcData);
		this.DelayDoSomething(1f, delegate
		{
			CalRobNpcPath(npcData.point);
		});
	}

	private Point GetRobNpcPoint()
	{
		int num = curPointPathIndex + 10;
		if (num >= pointPaths.Length)
		{
			num = pointPaths.Length - 1;
		}
		return pointPaths[num];
	}

	private void CalRobNpcPath(Point robNpcPoint)
	{
		if (robNpcPoint.Equals(CurPoint))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < pointPaths.Length; i++)
		{
			if (robNpcPoint.Equals(pointPaths[i]))
			{
				num = i;
				break;
			}
		}
		if (num == 0 || num < curPointPathIndex)
		{
			num = pointPaths.Length - 1;
		}
		Point[] array = new Point[num - curPointPathIndex + 1];
		Array.Copy(pointPaths, curPointPathIndex, array, 0, array.Length);
		Array.Reverse(array);
		robNpcEntity.MovePath(array, NpcMoveType.Run);
	}
}

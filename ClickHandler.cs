using System.Collections;
using System.Drawing;
using Gamepad;
using GProject.Data;
using IEvent;
using UnityEngine;

public class ClickHandler : MonoBehaviour
{
	public string Name;

	public TouchData touchData;

	private Renderer m_renderer;

	[SerializeField]
	private bool isNpc;

	private SpineOutLine[] spineOutLine;

	private bool triggerByUI;

	private void Awake()
	{
		EventSystem.Bind<GameObject>(EventName.ClickHandlerObj, OnClickHandlerObj);
		EventSystem.Bind<GameObject>(EventName.ClickHandlerObjYc, OnClickHandlerObjYc);
		isNpc = GetComponent<NpcEntity>() != null || GetComponent<EscortCartEntity>() != null;
		if (!isNpc)
		{
			m_renderer = GetComponent<Renderer>();
		}
		else
		{
			spineOutLine = GetComponentsInChildren<SpineOutLine>();
		}
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<GameObject>(EventName.ClickHandlerObj, OnClickHandlerObj);
		EventSystem.UnBind<GameObject>(EventName.ClickHandlerObjYc, OnClickHandlerObjYc);
	}

	private void OnClickHandlerObj(GameObject obj)
	{
		if (obj == base.gameObject && CheckRoleInZhuMap())
		{
			UIMain uI = UIManager.Instance.GetUI<UIMain>();
			if (uI != null)
			{
				uI.OnCheckMapTouchOrNpc(touchData);
			}
		}
	}

	private void OnClickHandlerObjYc(GameObject obj)
	{
		if (obj == base.gameObject)
		{
			StopCoroutine("OutTalk");
			StartCoroutine("OutTalk");
		}
	}

	private IEnumerator OutTalk()
	{
		if (MapManager.Instance.PauseRun)
		{
			yield break;
		}
		UIMain MainUI = UIManager.Instance.GetUI<UIMain>();
		PlayerData player = Singleton<GDataManager>.Instance.playerData;
		NpcEntity npcEntity = base.transform.GetComponent<NpcEntity>();
		Point posInt = ((!npcEntity) ? MapManager.Instance.curretMapView.WorldToMap(base.transform.position) : npcEntity.m_currentPoint);
		int tryCapOutPoint = 0;
		Point posLast = posInt;
		string npcGuid = (player.followNpcGuid = (npcEntity ? npcEntity.guid : null));
		while (GameManager.Instance.canOutTalk && player != null && touchData != null && !(player.followNpcGuid != npcGuid) && !(MainUI == null))
		{
			if ((((bool)npcEntity && (npcEntity.IsMoving() || npcEntity.npcData.IsSuiJi())) ? MapManager.Instance.Player.GetRealPoint() : MapManager.Instance.Player.currentPoint) == posInt)
			{
				MainUI.OnCheckMapTouchOrNpc(touchData);
				GameManager.Instance.canOutTalk = false;
				player.followNpcGuid = null;
			}
			else if ((bool)npcEntity && !MapManager.Instance.IsFlying && !MapManager.Instance.IsShowFlyChoose && (posLast != posInt || !npcEntity.IsMoving() || npcEntity.IsMotionPaused || !MapManager.Instance.Player.IsRunning))
			{
				if (MapManager.Instance.Player.MoveToPoint(posInt, NpcMoveType.Run))
				{
					posLast = posInt;
				}
				else
				{
					CaptureData capture = GamePlaySingleton<CaptureManager>.Instance.GetCapture(npcEntity.npcData);
					bool flag = npcEntity.npcData != null && npcEntity.npcData.IsCaptureOnGang();
					if (capture != null)
					{
						posInt = ((tryCapOutPoint > 100) ? MapManager.Instance.Player.GetRealPoint() : CaptureConfig.GetTouchPointOnCaptivity(capture.captivityId));
						tryCapOutPoint++;
						continue;
					}
					if (flag)
					{
						RuntimeGangData gangByMap = GamePlaySingleton<GangManager>.Instance.GetGangByMap(npcEntity.npcData.birthplace);
						posInt = ((tryCapOutPoint > 100) ? MapManager.Instance.Player.GetRealPoint() : gangByMap.StationData.GetCaptureTouchPoint(npcEntity.npcData.gangCaptureIndex));
						tryCapOutPoint++;
						continue;
					}
					GameManager.Instance.canOutTalk = false;
					player.followNpcGuid = null;
				}
			}
			yield return null;
			if ((bool)npcEntity)
			{
				posInt = ((!npcEntity.IsMoving()) ? npcEntity.m_currentPoint : npcEntity.GetRealPoint());
			}
		}
	}

	public void OnUIEnter()
	{
		triggerByUI = true;
		OnMouseEnter();
	}

	public void OnUIExit()
	{
		OnMouseExit();
		triggerByUI = false;
	}

	private void OnMouseEnter()
	{
		if (!isNpc)
		{
			if (!m_renderer)
			{
				return;
			}
			m_renderer.material = MapManager.Instance.outline;
		}
		else
		{
			if (this.spineOutLine == null || this.spineOutLine.Length == 0)
			{
				this.spineOutLine = GetComponentsInChildren<SpineOutLine>();
			}
			SpineOutLine[] array = this.spineOutLine;
			foreach (SpineOutLine spineOutLine in array)
			{
				NpcEntity component = base.gameObject.GetComponent<NpcEntity>();
				if (component != null)
				{
					spineOutLine.SetCustomMaterialOverrides(component.GetMySpineLayer());
					continue;
				}
				EscortCartEntity component2 = base.gameObject.GetComponent<EscortCartEntity>();
				spineOutLine.SetCustomMaterialOverrides(component2.GetLayerOrder());
			}
		}
		if ((triggerByUI || !GameManager.Instance.IsPointOnUI) && CheckRoleInZhuMap())
		{
			GameManager.Instance.SetCursor(2);
		}
	}

	private void OnMouseExit()
	{
		if (!isNpc)
		{
			if (!m_renderer)
			{
				return;
			}
			m_renderer.material = MapManager.Instance.material;
		}
		else
		{
			if (spineOutLine == null || spineOutLine.Length == 0)
			{
				spineOutLine = GetComponentsInChildren<SpineOutLine>();
			}
			SpineOutLine[] array = spineOutLine;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RemoveCustomMaterialOverrides();
			}
		}
		MonoSingleton<GameInputManager>.Instance.SetCursor(1);
	}

	private bool CheckRoleInZhuMap()
	{
		return !UIManager.Instance.HaveOpenOtherUI();
	}
}

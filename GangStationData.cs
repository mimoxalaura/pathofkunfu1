using System.Collections.Generic;
using System.Drawing;
using GProject.Data;
using IEvent;

public class GangStationData
{
	public int stationMapId { get; set; }

	public int parentMapId { get; set; }

	public int stationType { get; set; }

	public int depotMapId { get; set; }

	public int backRoomMapId { get; set; }

	public string capturePos { get; set; }

	public string captureDoorPos { get; set; }

	public int isEmpty { get; set; }

	public int reqAttribute { get; set; }

	public int reqGold { get; set; }

	public int initGangCoin { get; set; }

	public string name { get; set; }

	public string freezPos { get; set; }

	public string freezPosTip { get; set; }

	public string touchIcon { get; set; }

	public string touchSceneImage { get; set; }

	public string touchIcon_empty { get; set; }

	public string touchSceneImage_empty { get; set; }

	public string touchPos { get; set; }

	public string touchOffset { get; set; }

	public int touchSort { get; set; }

	public string propertyIds { get; set; }

	public static string GetGangCreateReqAttribute(GangStationData data)
	{
		int id = data.reqAttribute;
		return Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(id).name;
	}

	public List<int> GetInitPropertyIds()
	{
		return propertyIds.ToIntList('_');
	}

	public void SetFreezPos(bool state)
	{
		if (string.IsNullOrEmpty(freezPos))
		{
			return;
		}
		Point[] points = FunTool.GetPoints(freezPos);
		for (int i = 0; i < points.Length; i++)
		{
			Point point = points[i];
			LimitMapPos limitMapPos = new LimitMapPos();
			limitMapPos.map = parentMapId;
			limitMapPos.tip = freezPosTip;
			limitMapPos.x = point.X;
			limitMapPos.y = point.Y;
			limitMapPos.direction = 15;
			if (state)
			{
				Singleton<GDataManager>.Instance.playerData.AddLimitMapPos(limitMapPos);
				Singleton<PlayerDataManager>.Instance.AddNoFlyMapPos(parentMapId, point.X, point.Y);
			}
			else
			{
				Singleton<GDataManager>.Instance.playerData.DeleteLimitMapPos(parentMapId, limitMapPos.x, limitMapPos.y);
			}
		}
	}

	public void InitStationTouch()
	{
		if (string.IsNullOrEmpty(touchPos))
		{
			return;
		}
		int realMapId = MapManager.GetRealMapId(parentMapId);
		Point point = FunTool.GetPoint(touchPos);
		string specialCs = stationMapId.ToString();
		string touchIconName = ((isEmpty == 0) ? touchIcon : touchIcon_empty);
		string touchSceneIconName = ((isEmpty == 0) ? touchSceneImage : touchSceneImage_empty);
		if (Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(realMapId, AddTouchDataType.AddTouchData_GangStation, point, specialCs) == null)
		{
			List<string> list = touchOffset.ToStringList();
			if (list.Count == 2)
			{
				TsTouchData tsdata = new TsTouchData
				{
					touchScenePosX = list[0].ToFloat(),
					touchScenePosY = list[1].ToFloat(),
					sortingOrder = touchSort
				};
				Singleton<PlayerDataManager>.Instance.AddTouchData(name, touchIconName, AddTouchDataType.AddTouchData_GangStation, specialCs, realMapId, point.X, point.Y, touchSceneIconName, tsdata);
			}
		}
	}

	public void UpdateStationTouch(bool hasGang, bool fireEvent = true)
	{
		if (!string.IsNullOrEmpty(touchPos))
		{
			int realMapId = MapManager.GetRealMapId(parentMapId);
			Point point = FunTool.GetPoint(touchPos);
			string specialCs = stationMapId.ToString();
			string imageTile = (hasGang ? touchIcon : touchIcon_empty);
			string imageScene = (hasGang ? touchSceneImage : touchSceneImage_empty);
			TouchData specialTouchData = Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(realMapId, AddTouchDataType.AddTouchData_GangStation, point, specialCs);
			if (specialTouchData != null)
			{
				specialTouchData.imageTile = imageTile;
				specialTouchData.imageScene = imageScene;
			}
			else
			{
				InitStationTouch();
			}
			if (fireEvent)
			{
				EventSystem.Fire(EventName.OnUpDataTouch);
				EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: true);
			}
		}
	}

	public Point GetCaptureTouchPoint(int index)
	{
		Point[] points = FunTool.GetPoints(captureDoorPos);
		if (index < 0 || index >= points.Length)
		{
			return default(Point);
		}
		return points[index];
	}
}

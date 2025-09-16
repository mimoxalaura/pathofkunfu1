using System.Drawing;
using GProject.Data;
using IEvent;

public class GangPropertyData
{
	public int id { get; set; }

	public int type { get; set; }

	public string name { get; set; }

	public int map { get; set; }

	public int touchId { get; set; }

	public string baseIncome { get; set; }

	public int lvFactor { get; set; }

	public int taxRate { get; set; }

	public int robFactor { get; set; }

	public int maxRobDays { get; set; }

	public int workFactor { get; set; }

	public int partnerWorkFactor { get; set; }

	public string minePos { get; set; }

	public int mineSort { get; set; }

	public string mineSceneImage { get; set; }

	public string mineTouchImage { get; set; }

	public static GangPropertyData Get(int id)
	{
		Singleton<GDataManager>.Instance.gangPropertyDict.TryGetValue(id, out var value);
		return value;
	}

	public static TouchData GetPropertyTouch(int id)
	{
		TouchData mineTouch = GetMineTouch(id);
		if (mineTouch != null)
		{
			return mineTouch;
		}
		int num = Get(id).touchId;
		return Singleton<GDataManager>.Instance.GetTouchDataById(num);
	}

	public static void InitMineTouch(GangPropertyInfo info)
	{
		if (GetMineTouch(info.id) == null)
		{
			GangPropertyData gangPropertyData = Get(info.id);
			int mapId = gangPropertyData.map;
			Point point = FunTool.GetPoint(gangPropertyData.minePos);
			string specialCs = info.id.ToString();
			string touchIconName = gangPropertyData.mineTouchImage;
			string touchSceneIconName = gangPropertyData.mineSceneImage;
			TsTouchData tsdata = new TsTouchData
			{
				touchScenePosX = 0f,
				touchScenePosY = 0f,
				sortingOrder = gangPropertyData.mineSort
			};
			Singleton<PlayerDataManager>.Instance.AddTouchData(gangPropertyData.name, touchIconName, AddTouchDataType.AddTouchData_GangMine, specialCs, mapId, point.X, point.Y, touchSceneIconName, tsdata);
			UpdateMineTouch(info);
		}
	}

	public static TouchData GetMineTouch(int id)
	{
		GangPropertyData gangPropertyData = Get(id);
		if (gangPropertyData == null || gangPropertyData.type != 1)
		{
			return null;
		}
		int mapId = gangPropertyData.map;
		Point point = FunTool.GetPoint(gangPropertyData.minePos);
		string specialCs = id.ToString();
		return Singleton<PlayerDataManager>.Instance.GetSpecialTouchData(mapId, AddTouchDataType.AddTouchData_GangMine, point, specialCs);
	}

	public static void UpdateMineTouch(GangPropertyInfo info)
	{
		TouchData mineTouch = GetMineTouch(info.id);
		if (mineTouch == null)
		{
			InitMineTouch(info);
		}
		GangPropertyData gangPropertyData = Get(info.id);
		GangGroup gangGroup = GangGroup.Get(GamePlaySingleton<GangManager>.Instance.GetGangById(info.gangId));
		if (gangGroup == null || gangGroup.IsDisuse)
		{
			mineTouch.showNameOnScene = gangPropertyData.name;
		}
		else
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("GangPropertyOwnerDesc", gangGroup.Name);
			mineTouch.showNameOnScene = textByKey + "\n" + gangPropertyData.name;
		}
		EventSystem.Fire(EventName.OnUpDataTouch);
		EventSystem.Fire(EventName.UpDateTsSceneImage, arg1: true);
	}
}

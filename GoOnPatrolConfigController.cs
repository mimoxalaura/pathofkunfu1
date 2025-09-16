using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public static class GoOnPatrolConfigController
{
	private static Dictionary<int, GoOnPatrolConfig> allConfig = Singleton<GDataManager>.Instance.dicGoOnPatrolConfig;

	public static Dictionary<int, GoOnPatrolConfig> allGoOnPatrolConfig => allConfig;

	public static GoOnPatrolConfig GetGoOnPatrolConfig(int lineID)
	{
		if (!allConfig.ContainsKey(lineID))
		{
			Debug.LogError($"配置表错误，未找到id{lineID}数据");
			return null;
		}
		return allConfig[lineID];
	}

	public static List<GoOnPatrolConfig> GetMapGoOnPatrolConfig(int mapID)
	{
		List<GoOnPatrolConfig> list = allConfig.Values.Where((GoOnPatrolConfig path) => path.MapID == mapID).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		return list;
	}

	public static string GetCaptorsName(this string name)
	{
		return name + "\n" + Singleton<LanguageManager>.Instance.GetTextByKey("CaptorsName");
	}

	public static Point GetCaptorsBirthPoint(int lineID)
	{
		GoOnPatrolConfig goOnPatrolConfig = GetGoOnPatrolConfig(lineID);
		if (goOnPatrolConfig == null)
		{
			return new Point(0, 0);
		}
		Point[] points = FunTool.GetPoints(goOnPatrolConfig.Points, '_');
		if (MapManager.Instance == null)
		{
			return points[0];
		}
		if (MapPathFinder.Instance == null)
		{
			return points[0];
		}
		return GamePlaySingleton<CaptorsManager>.Instance.GetFindBirthPointPath(points.ToList());
	}

	public static Dictionary<int, Point> GetCaptorsGoOnPatrolPoint(int lineID)
	{
		GoOnPatrolConfig goOnPatrolConfig = GetGoOnPatrolConfig(lineID);
		if (goOnPatrolConfig == null)
		{
			return null;
		}
		List<string> list = goOnPatrolConfig.Points.ToStringList('_');
		if (list.Count > 0)
		{
			Dictionary<int, Point> dictionary = new Dictionary<int, Point>();
			for (int i = 0; i < list.Count; i++)
			{
				dictionary.TryAdd(i, FunTool.GetPoint(list[i]));
			}
			return dictionary;
		}
		return null;
	}

	public static int GetCaptorsAgainstPoint(this GoOnPatrolConfig config)
	{
		if (config == null)
		{
			return 0;
		}
		List<int> list = config.AgainstPoints.ToIntList();
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count - 1);
			return list[index];
		}
		return 0;
	}

	public static int GetCaptorsFollowUpPoint(this GoOnPatrolConfig config)
	{
		if (config == null)
		{
			return 0;
		}
		List<int> list = config.FollowUpPoints.ToIntList();
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count - 1);
			return list[index];
		}
		return 0;
	}
}

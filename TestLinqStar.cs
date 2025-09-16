using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Heuristic.Linq;
using UnityEngine;

public class TestLinqStar : MonoBehaviour
{
	private const int MapWidth = 25;

	private const int MapHeight = 25;

	private const int Unit = 1;

	private const char ObstacleSymbol = 'X';

	private const char StartSymbol = 'S';

	private const char GoalSymbol = 'G';

	private const char SpaceSymbol = ' ';

	private const char PathSymbol = '*';

	private void Start()
	{
		Debug.LogError("Application.dataPath: " + Application.dataPath);
		Rectangle boundary = new Rectangle(0, 0, 25, 25);
		int num = 0;
		(Point Start, Point Goal, ISet<Point> Obstacles) mapData = LoadMapData();
		foreach (Point item in from step in HeuristicSearch.AStar(mapData.Start, mapData.Goal, (Point target, int index) => target.GetFourDirections(1)).Except(mapData.Obstacles)
			where boundary.Contains(step)
			orderby step.GetSometricDistance(mapData.Goal)
			select step)
		{
			if (item != mapData.Start && item != mapData.Goal)
			{
				Debug.LogErrorFormat("MapSize: {0} {1}", item.X, item.Y);
			}
			num++;
		}
		Debug.LogErrorFormat("Total steps: {0}", num);
	}

	public static IEnumerable<Point> GetNextSteps(Point current, int level)
	{
		return current.GetFourDirections(1);
	}

	public static (Point Start, Point Goal, ISet<Point> Obstacles) LoadMapData()
	{
		Point item = default(Point);
		Point item2 = default(Point);
		HashSet<Point> hashSet = new HashSet<Point>();
		string[] array = File.ReadAllLines(Path.Combine(Application.dataPath, "ThirdPlugins/MapData.txt"));
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array[i].Length; j++)
			{
				switch (array[i][j])
				{
				case 'S':
					item = new Point(j, i);
					Debug.LogErrorFormat("StartSymbol: {0} {1}", item.X, item.Y);
					break;
				case 'G':
					item2 = new Point(j, i);
					Debug.LogErrorFormat("GoalSymbol: {0} {1}", item2.X, item2.Y);
					break;
				case 'X':
					hashSet.Add(new Point(j, i));
					break;
				}
			}
		}
		return (Start: item, Goal: item2, Obstacles: hashSet);
	}
}

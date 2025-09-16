using System.Collections.Generic;
using Loxodon.Framework.Bundles;
using UnityEngine;

public class BattleRoomPreloadAssets
{
	public Dictionary<string, IBundle> bundleDict = new Dictionary<string, IBundle>();

	public GameObject battleScenePrefab;

	public GameObject battleSceneInstace;

	public void Unload()
	{
		if (battleSceneInstace == null)
		{
			return;
		}
		Object.Destroy(battleSceneInstace);
		battleSceneInstace = null;
		battleScenePrefab = null;
		foreach (KeyValuePair<string, IBundle> item in bundleDict)
		{
			item.Value.Dispose();
		}
		bundleDict.Clear();
	}
}

using System.Collections;
using BattleScene;
using UnityEngine;

public class BattleMapPort : MonoBehaviour
{
	private static WaitForSeconds wait = new WaitForSeconds(0.5f);

	private GameObject activeGo;

	private GameObject inactiveGo;

	[SerializeField]
	private MapPortData mapPortData;

	private BattleDungeon dungeon;

	[SerializeField]
	private bool isActive;

	public void SetMapPort(MapPortData data, GameObject touchGo, BattleDungeon dungeon)
	{
		mapPortData = data;
		this.dungeon = dungeon;
		for (int i = 1; i <= 4; i++)
		{
			GameObject gameObject = touchGo.transform.GetChild(i - 1).gameObject;
			if (i == (int)data.dir)
			{
				gameObject.SetActive(value: true);
				inactiveGo = gameObject.transform.Find("active").gameObject;
				activeGo = gameObject.transform.Find("inactive").gameObject;
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}
		ActiveMapPort(active: false);
	}

	public void ActiveMapPort(bool active)
	{
		isActive = active;
		activeGo.SetActive(active);
		inactiveGo.SetActive(!active);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (isActive && collision.GetComponent<PlayerGroundLogic>() != null)
		{
			BattleController.Singleton.RemoveAllPartner();
			StopAllCoroutines();
			StartCoroutine(SendToNextBattleRoom());
		}
	}

	private IEnumerator SendToNextBattleRoom()
	{
		BattleARPG.Instance.PauseAvatar();
		ScreenFadeHelper.FadeTo(1f);
		yield return wait;
		dungeon.LoadBattleRoomByMapPort(mapPortData);
	}
}

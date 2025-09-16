using UnityEngine;
using UnityEngine.UI;

public class UI_Battle_Group : MonoBehaviour
{
	public GameObject Show;

	private Text PartnerText;

	private Text EnemyText;

	public void Start()
	{
		PartnerText = Show.transform.Find("1").gameObject.GetComponent<Text>();
		EnemyText = Show.transform.Find("2").gameObject.GetComponent<Text>();
		Show.SetActive(value: false);
	}

	public void Update()
	{
		if (BattleARPG.Instance.Dungeon != null && BattleARPG.Instance.Dungeon.DungeonRuntimeData != null && BattleARPG.Instance.Dungeon.DungeonRuntimeData.battleScene.id == 1085)
		{
			Show.SetActive(value: true);
			if (BattleController.Singleton.PartnerList != null)
			{
				PartnerText.text = "我方剩余人数：" + BattleController.Singleton.PartnerList.Count;
			}
			if (BattleController.Singleton.EnemyList != null)
			{
				EnemyText.text = "敌方剩余人数：" + BattleController.Singleton.EnemyList.Count;
			}
		}
	}
}

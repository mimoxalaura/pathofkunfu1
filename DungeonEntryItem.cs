using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DungeonEntryItem : MonoBehaviour
{
	private static List<string> levelDesKeyList = new List<string> { "chuzhen", "qiancheng", "dinian" };

	[SerializeField]
	private GameObject go_Selected;

	[SerializeField]
	private Button btn_level;

	[SerializeField]
	private Image img_Level;

	[SerializeField]
	private List<Sprite> imgLevelList = new List<Sprite>();

	[SerializeField]
	private Image img_LevelDesc;

	[SerializeField]
	private GameObject go_Lock;

	[SerializeField]
	private Text txt_RecommendAttribute;

	private UIMapDungeonEntry parent;

	private int index;

	private BattleDungeonData data;

	public bool IsLock { get; private set; }

	private void Start()
	{
		btn_level.onClick.AddListener(OnBtnLevelClick);
	}

	private void OnBtnLevelClick()
	{
		if (IsLock)
		{
			if (Singleton<GDataManager>.Instance.m_attributeDataDic.TryGetValue(data.unlockAttribute + 1, out var value))
			{
				string itemName = string.Format(Singleton<LanguageManager>.Instance.GetTextByKey("DungeonLockTips"), value.name);
				UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
			}
		}
		else
		{
			parent.SelectItem(index);
		}
	}

	public void RefreshView(int index, int battleDungeonId, UIMapDungeonEntry parent)
	{
		this.index = index;
		data = Singleton<GDataManager>.Instance.dictBattleDungeonData[battleDungeonId];
		this.parent = parent;
		go_Selected.SetActive(value: false);
		RefreshLevel();
		RefreshRecommendAttribute();
		RefreshUnlock();
	}

	private void RefreshLevel()
	{
		img_Level.sprite = imgLevelList[index];
		string spriteName = levelDesKeyList[index];
		Sprite languageSpriteByName = Singleton<LanguageManager>.Instance.GetLanguageSpriteByName(spriteName);
		img_LevelDesc.sprite = languageSpriteByName;
	}

	private void RefreshRecommendAttribute()
	{
		string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("RecommendAttribute");
		string empty = string.Empty;
		if (Singleton<GDataManager>.Instance.m_attributeDataDic.TryGetValue(data.recommendAttribute + 1, out var value))
		{
			empty = value.name;
		}
		txt_RecommendAttribute.text = textByKey + ":" + empty;
	}

	private void RefreshUnlock()
	{
		IsLock = data.unlockAttribute > Singleton<GDataManager>.Instance.playerData.attribute;
		go_Lock.SetActive(IsLock);
	}

	public void OnSelected(bool isSelected)
	{
		go_Selected.SetActive(isSelected);
	}

	public BattleDungeonData GetItemData()
	{
		return data;
	}

	public long GetRemainCd()
	{
		long lastBeatDungeonTimeStamp = GamePlaySingleton<BattleDungeonManager>.Instance.GetLastBeatDungeonTimeStamp(data.id);
		long localTimeStamp = TimeUtil.GetLocalTimeStamp();
		return lastBeatDungeonTimeStamp + data.cd - localTimeStamp;
	}
}

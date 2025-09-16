using GProject;
using IEvent;
using UI.UIRoleAttribute;
using UI.UIRoleAttribute.Data;
using UnityEngine;
using UnityEngine.UI;

public class UIZzResetView : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("bgImage/BackBtn")]
	private Button m_backBtn;

	[SerializeField]
	[BindField("bgImage/nextBtn")]
	private Button m_nextBtn;

	[SerializeField]
	[BindField("bgImage/Zz")]
	private UIZzReset ZzReset;

	public static int zzResetFoodId = 901512;

	private IWuXue_Zz target;

	private RoleAttributeViewData _viewData;

	public static void OpenView(IWuXue_Zz target = null)
	{
		UIManager.Instance.OpenUI<UIZzResetView>().SetTarget(target);
	}

	public void SetTarget(IWuXue_Zz target)
	{
		this.target = target;
	}

	private void CloseView()
	{
		UIManager.Instance.CloseUI<UIZzResetView>(destroy: true);
		if (_viewData == null)
		{
			_viewData = new RoleAttributeViewData();
		}
		_viewData.NpcData = null;
		_viewData.OpenType = 1;
		_viewData.PageIndex = 1;
		UIManager.Instance.OpenUI<UIRoleAttribute>(_viewData);
	}

	private void Start()
	{
		ZzReset.SetDefaultZZ(target ?? Singleton<GDataManager>.Instance.playerData);
		m_backBtn.onClick.AddListener(CloseView);
		m_nextBtn.onClick.AddListener(delegate
		{
			if (ZzReset.Confirm(target ?? Singleton<GDataManager>.Instance.playerData))
			{
				MyItemData myItemData = Singleton<GDataManager>.Instance.playerData.GetMyItemData(zzResetFoodId, lackFirst: true);
				if (myItemData != null)
				{
					Singleton<GDataManager>.Instance.playerData.RemoveItemNew(myItemData);
					EventSystem.Fire(EventName.UpdateBagItem);
				}
				string text = ((target == null) ? "你" : ((NPCData)target).GetName());
				string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("FoodEatTip_ZzReset", text);
				UIManager.Instance.ShowGetItemAddToList(null, textByKey, 0L);
				CloseView();
			}
		});
	}
}

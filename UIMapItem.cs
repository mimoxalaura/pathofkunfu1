using System;
using UnityEngine;
using UnityEngine.UI;

public class UIMapItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("panel_Btn")]
	private GameObject panel_Btn;

	[SerializeField]
	[BindField("panel_Btn/btn_Move")]
	private Button btn_Move;

	[SerializeField]
	[BindField("panel_Btn/btn_Back")]
	private Button btn_Back;

	private int mapId;

	private Action actMove;

	private Action actBack;

	public Material material_outline;

	private Image image_bg;

	private bool isActiveState;

	private void Awake()
	{
		btn_Move.onClick.AddListener(delegate
		{
			if (!MapManager.CanTravelToMap(MapManager.Instance.GetCurrBigMapId()) || !MapManager.CanTravelToMap(MapManager.Instance.GetCurrMapId()))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("MapTip_3");
				SetActive(active: false);
			}
			else if (!MapManager.CanTravelToMap(mapId))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips((mapId == 19000) ? "MapTip_5" : "MapTip_1");
				SetActive(active: false);
			}
			else if (!Singleton<GDataManager>.Instance.playerData.m_allMapId.Contains(mapId))
			{
				Singleton<LanguageManager>.Instance.ShowLanguageTips("MapTip_2");
				SetActive(active: false);
			}
			else
			{
				SetActive(active: false);
				actMove?.Invoke();
			}
		});
		btn_Back.onClick.AddListener(delegate
		{
			SetActive(active: false);
			actBack?.Invoke();
		});
		ButtonExtension.Get(base.transform.Find("map/panel_Btn/Image")).AddClick(delegate
		{
			SetActive(active: false);
		});
		image_bg = base.transform.Find("map/bg").GetComponent<Image>();
		ButtonExtension.Get(base.transform).AddEnter(delegate
		{
			SetFoucs(foucs: true);
		});
		ButtonExtension.Get(base.transform).AddExit(delegate
		{
			SetFoucs(foucs: false);
		});
		ButtonExtension.Get(base.transform).AddClick(delegate
		{
			SetActive(active: true);
		});
	}

	public void OnMoveMap()
	{
		if (!MapManager.CanTravelToMap(MapManager.Instance.GetCurrBigMapId()) || !MapManager.CanTravelToMap(MapManager.Instance.GetCurrMapId()))
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips("MapTip_3");
		}
		else if (!MapManager.CanTravelToMap(mapId))
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips((mapId == 19000) ? "MapTip_5" : "MapTip_1");
		}
		else if (mapId.Equals(MapManager.Instance.GetCurrMapId()))
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips("MapTip_6");
		}
		else if (!Singleton<GDataManager>.Instance.playerData.m_allMapId.Contains(mapId))
		{
			Singleton<LanguageManager>.Instance.ShowLanguageTips("MapTip_2");
		}
		else
		{
			actMove?.Invoke();
		}
	}

	public void SetActive(bool active)
	{
		isActiveState = active;
		panel_Btn.SetActive(active);
		if (active)
		{
			btn_Move.gameObject.SetActive(mapId != MapManager.Instance.GetCurrMapId());
			SetFoucs(foucs: true);
		}
		else
		{
			SetFoucs(foucs: false);
		}
	}

	public void SetFoucs(bool foucs)
	{
		if (foucs)
		{
			image_bg.material = material_outline;
		}
		else if (!isActiveState)
		{
			image_bg.material = null;
		}
	}

	private void OnEnable()
	{
		SetActive(active: false);
	}

	public void SetData(int mapId, Action actionMove, Action actionBack)
	{
		this.mapId = mapId;
		actMove = actionMove;
		actBack = actionBack;
	}
}

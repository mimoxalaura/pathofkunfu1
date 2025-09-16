using System;
using System.Collections.Generic;
using DG.Tweening;
using IEvent;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UICollect : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Slider")]
	private Image sliderCenter;

	[SerializeField]
	[BindField("Type_1")]
	private GameObject typeCaiKuang;

	[SerializeField]
	[BindField("Type_2")]
	private GameObject typeCaiYao;

	[SerializeField]
	[BindField("Type_3")]
	private GameObject typeMJ;

	[SerializeField]
	[BindField("Type_4")]
	private GameObject typeChongHole;

	[SerializeField]
	[BindField("Type_5")]
	private GameObject typeGuanTong;

	[SerializeField]
	[BindField("Type_6")]
	private GameObject typeNGTuPo;

	[SerializeField]
	[BindField("Type_7")]
	private GameObject typeCom;

	[SerializeField]
	[BindField("Type_8")]
	private GameObject typeRelation;

	[SerializeField]
	[BindField("Type_9")]
	private GameObject typeCleftWood;

	[SerializeField]
	[BindField("Type_10")]
	private GameObject typeCatchSilkworms;

	[SerializeField]
	[BindField("SliderMask")]
	private GameObject sliderMask;

	[SerializeField]
	[BindField("anyClickBg")]
	private GameObject anyClickBg;

	[SerializeField]
	[BindField("txtTitleBg/txtDes")]
	private Text txtTitle;

	[SerializeField]
	[BindField("txtTitleBg_big/txtDes")]
	private Text txtTitle_big;

	[SerializeField]
	private List<Relation> relationList;

	private void OnEnable()
	{
		sliderCenter.fillAmount = 0f;
	}

	private void OnDisable()
	{
		typeCaiKuang.SetActive(value: false);
		typeCaiYao.SetActive(value: false);
		typeMJ.SetActive(value: false);
		typeChongHole.SetActive(value: false);
		typeGuanTong.SetActive(value: false);
		typeNGTuPo.SetActive(value: false);
		sliderMask.SetActive(value: false);
		typeCom.SetActive(value: false);
		typeRelation.SetActive(value: false);
		typeCleftWood.SetActive(value: false);
		typeCatchSilkworms.SetActive(value: false);
		sliderCenter.fillAmount = 0f;
	}

	public void ShowCollectInfo(SliderType type, float consumeTime = 3f, Action callBack = null)
	{
		txtTitle.transform.parent.gameObject.SetActive(value: true);
		txtTitle_big.transform.parent.gameObject.SetActive(value: false);
		((Action)(type switch
		{
			SliderType.Com => (Action)delegate
			{
				typeCom.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("ComCollectTipsTxt");
			}, 
			SliderType.Ore => (Action)delegate
			{
				typeCaiKuang.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("CaiJi");
				EventSystem.Fire(EventName.PlaySound, "12054");
			}, 
			SliderType.MedicinalMaterials => (Action)delegate
			{
				typeCaiYao.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("CaiJi");
				EventSystem.Fire(EventName.PlaySound, "12053");
			}, 
			SliderType.Esoterica => (Action)delegate
			{
				typeMJ.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("EsotericaTipsTxt");
			}, 
			SliderType.ChongHole => (Action)delegate
			{
				sliderMask.SetActive(value: true);
				typeChongHole.SetActive(value: true);
				typeChongHole.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "3", loop: false);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("ChongHoleTipsTxt");
			}, 
			SliderType.CutThrough => (Action)delegate
			{
				typeGuanTong.SetActive(value: true);
				typeGuanTong.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "2", loop: false);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("CutThroughTipsTxt");
			}, 
			SliderType.BrokenLens => (Action)delegate
			{
				sliderMask.SetActive(value: true);
				typeNGTuPo.SetActive(value: true);
				typeNGTuPo.GetComponent<SkeletonGraphic>().AnimationState.SetAnimation(0, "1", loop: false);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("BrokenLensTipsTxt");
			}, 
			SliderType.CleftWood => (Action)delegate
			{
				typeCleftWood.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("CaiJi");
			}, 
			SliderType.CatchSilkworms => (Action)delegate
			{
				typeCatchSilkworms.SetActive(value: true);
				txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey("CaiJi");
			}, 
			_ => (Action)delegate
			{
				sliderMask.SetActive(value: true);
				typeRelation.SetActive(value: true);
				Image component = typeRelation.transform.Find("image").GetComponent<Image>();
				if (component != null)
				{
					Relation relation = relationList.Find((Relation data) => data.sliderType == type);
					component.sprite = relation?.showSprite;
					txtTitle.text = Singleton<LanguageManager>.Instance.GetTextByKey(relation?.showTxt);
				}
			}, 
		}))?.Invoke();
		sliderCenter.DOFillAmount(1f, consumeTime).OnComplete(delegate
		{
			callBack?.Invoke();
		});
	}

	public void ShowCollectInfo(Sprite sprite, string showTxt, float consumeTime = 3f, Action callBack = null, bool needClick = true)
	{
		sliderMask.SetActive(value: true);
		typeRelation.SetActive(value: true);
		txtTitle.transform.parent.gameObject.SetActive(value: false);
		txtTitle_big.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(showTxt));
		Image component = typeRelation.transform.Find("image").GetComponent<Image>();
		if (component != null)
		{
			component.sprite = sprite;
			txtTitle_big.text = showTxt;
		}
		sliderCenter.DOFillAmount(1f, consumeTime).OnComplete(delegate
		{
			if (needClick)
			{
				anyClickBg.SetActive(value: true);
				ButtonExtension.Get(anyClickBg).RemoveAllClick().AddClick(onClickAny);
			}
			else
			{
				callBack?.Invoke();
			}
		});
		void onClickAny()
		{
			anyClickBg.SetActive(value: false);
			ButtonExtension.Get(anyClickBg).RemoveAllClick();
			callBack?.Invoke();
		}
	}
}

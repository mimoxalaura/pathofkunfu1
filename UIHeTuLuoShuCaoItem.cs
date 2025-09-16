using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHeTuLuoShuCaoItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Tip")]
	private Text m_tip;

	[SerializeField]
	[BindField("ShuXing")]
	private Text m_shuXing;

	[SerializeField]
	[BindField("NOImage/OKImage")]
	private Image m_okImage;

	[SerializeField]
	[BindField("NOImage/Icon")]
	private Image m_icon;

	[SerializeField]
	[BindField("NOImage/Icon/hetu")]
	private GameObject m_iconHetu;

	[SerializeField]
	[BindField("NOImage/Lock")]
	private GameObject m_lock;

	private MiJuanNewData miJuanNewData;

	public void UpUiData(MiJuanNewData data, bool isLock, int isZhangZId)
	{
		miJuanNewData = data;
		m_tip.text = miJuanNewData.name;
		m_shuXing.text = miJuanNewData.rewardTip;
		m_iconHetu.SetActive(value: false);
		if (!isLock)
		{
			m_lock.SetActive(value: true);
			m_icon.gameObject.SetActive(value: false);
			Singleton<NpcManager>.Instance.AllImageTextHui(base.transform);
		}
		else if (isZhangZId != 0)
		{
			Dictionary<int, MiJuanData> miJuanDataDic = Singleton<GDataManager>.Instance.m_miJuanDataDic;
			if (miJuanDataDic.ContainsKey(isZhangZId))
			{
				Singleton<GDataManager>.Instance.LoadIcon(m_icon, "Sorcery/hetuluoshu/" + miJuanDataDic[isZhangZId].icon, delegate
				{
				});
				m_icon.gameObject.SetActive(value: true);
				TipsShowContect tipsShowContect = new TipsShowContect();
				tipsShowContect.m_title = miJuanDataDic[isZhangZId].name;
				tipsShowContect.m_content = miJuanDataDic[isZhangZId].textEffect;
				m_icon.GetComponent<CommonTips>().SetUiData(tipsShowContect);
				m_iconHetu.SetActive(value: true);
			}
		}
	}

	public void SetOkImage(bool isShow, MiJuanData data = null)
	{
		m_icon.gameObject.SetActive(isShow);
		if (isShow)
		{
			Singleton<GDataManager>.Instance.LoadIcon(m_icon, "Sorcery/hetuluoshu/" + data.icon, delegate
			{
			});
			TipsShowContect tipSkill = GetTipSkill(ESkillTipType.河图, data.id.ToString());
			m_icon.GetComponent<CommonTips>().SetUiData(tipSkill);
			m_iconHetu.SetActive(value: true);
		}
	}

	private TipsShowContect GetTipSkill(ESkillTipType estType, string skillId)
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.tipsSkillData = new TipsSkillData();
		tipsShowContect.tipsSkillData.skillId = skillId;
		tipsShowContect.tipsSkillData.estType = estType;
		return tipsShowContect;
	}

	public MiJuanNewData GetMiJuanNewData()
	{
		return miJuanNewData;
	}

	public void CloseLock()
	{
		m_lock.SetActive(value: false);
		Singleton<NpcManager>.Instance.AllImageTextNoHui(base.transform, new Color(41f / 85f, 0.4117647f, 0.32156864f, 1f));
	}
}

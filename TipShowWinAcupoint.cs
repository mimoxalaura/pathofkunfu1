using UnityEngine;
using UnityEngine.UI;

public class TipShowWinAcupoint : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Content")]
	private GameObject tipsContentTrans;

	[SerializeField]
	[BindField("Content/ViewContent")]
	private RectTransform rectViewContent;

	[SerializeField]
	[BindField("Content/imgTitle/txtName")]
	private Text txtTitle;

	[SerializeField]
	[BindField("Content/ViewContent/txtTipState")]
	private Text txtTipState;

	[SerializeField]
	[BindField("Content/ViewContent/txtRewardDes_1")]
	private Text txtRewardDes_1;

	[SerializeField]
	[BindField("Content/ViewContent/txtTip_2")]
	private GameObject txtTip_2;

	[SerializeField]
	[BindField("Content/ViewContent/txtContent/txtDes_1")]
	private Text m_txtDes_1;

	[SerializeField]
	[BindField("Content/ViewContent/txtContent/txtDes_2")]
	private Text m_txtDes_2;

	private TipsShowContect m_tipsData;

	private Vector3 m_mouseWorldPos_1;

	private Vector3 m_mouseWorldPos_2;

	private float moveX;

	private float cacheX;

	private float cacheY;

	private bool CanShow;

	public void SetTipsData(TipsShowContect tipsData)
	{
		if (tipsData == null)
		{
			Debug.LogError("请不要传空数据过来");
			return;
		}
		if (tipsData.m_triger == null)
		{
			Debug.LogError("显示的目标没过传过来");
			return;
		}
		tipsContentTrans.SetActive(value: false);
		m_tipsData = tipsData;
		txtTitle.text = tipsData.m_title;
		txtTipState.text = tipsData.m_content;
		txtTipState.color = tipsData.m_content1Color;
		txtRewardDes_1.text = tipsData.m_content1;
		txtTip_2.SetActive(value: true);
		if (string.IsNullOrEmpty(tipsData.m_content2) && string.IsNullOrEmpty(tipsData.m_content3))
		{
			txtTip_2.SetActive(value: false);
		}
		m_txtDes_1.gameObject.SetActive(!string.IsNullOrEmpty(tipsData.m_content2));
		m_txtDes_2.gameObject.SetActive(!string.IsNullOrEmpty(tipsData.m_content3));
		m_txtDes_1.text = replaceStr(tipsData.m_content2);
		m_txtDes_2.text = replaceStr(tipsData.m_content3);
		m_mouseWorldPos_2 = Input.mousePosition;
		cacheX = (cacheY = 0f);
		if ((float)Screen.width - Input.mousePosition.x < 500f)
		{
			cacheX = -600f;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectViewContent);
		float num = rectViewContent.sizeDelta.y * 0.6f + 200f;
		float num2 = rectViewContent.sizeDelta.y * 0.4f + 200f;
		if (Input.mousePosition.y + num2 > (float)Screen.height)
		{
			cacheY = (float)Screen.height - Input.mousePosition.y - num2;
		}
		else if (Input.mousePosition.y < num)
		{
			cacheY = num - Input.mousePosition.y;
		}
		CanShow = true;
	}

	public string replaceStr(string str)
	{
		string text = str;
		if (WordManager.Singleton.Open)
		{
			text = text.Replace("内功攻击", "ATTACK").Replace("外功攻击", "ATTACK").Replace("外功防御", "Defend")
				.Replace("内功防御", "Defend")
				.Replace("气血上限", "Max HP")
				.Replace("内劲增长", "Inner Power Growth")
				.Replace("体力上限", "Max Stamina")
				.Replace("体力回复", "En Rec")
				.Replace("气血恢复", "HP Rec")
				.Replace("暴击伤害", "Brit Damage")
				.Replace("暴击减免", "Brit Defend")
				.Replace("暴击", "Brit")
				.Replace("免暴", "NoBrit")
				.Replace("反伤", "Damage Reflection");
		}
		return text;
	}

	private void Update()
	{
		m_mouseWorldPos_1 = Input.mousePosition;
		moveX = m_mouseWorldPos_1.x - m_mouseWorldPos_1.x;
		Vector3 localPosition = base.transform.localPosition;
		localPosition = new Vector3(localPosition.x + moveX + cacheX, localPosition.y + cacheY, localPosition.z);
		base.transform.localPosition = localPosition;
		m_mouseWorldPos_2 = m_mouseWorldPos_1;
		cacheX = (cacheY = 0f);
		if (CanShow)
		{
			tipsContentTrans.SetActive(value: true);
		}
	}

	private void OnDestroy()
	{
		ClearData();
	}

	private void ClearData()
	{
		m_mouseWorldPos_1 = Vector3.zero;
		m_mouseWorldPos_2 = Vector3.zero;
		moveX = 0f;
		cacheX = 0f;
		cacheY = 0f;
		CanShow = false;
		m_tipsData = null;
	}
}

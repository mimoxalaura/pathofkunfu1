using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class UIGameInbornItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Text")]
	private Text m_text1;

	[SerializeField]
	[BindField("State_1")]
	private GameObject state_1;

	[SerializeField]
	[BindField("State_2")]
	private GameObject state_2;

	private InbornData m_inbornData;

	private bool isClick;

	public CharacteristicData characteristicData;

	public void SetUiData(string txtName, int style, InbornData data, bool isBtnLive = true)
	{
		m_text1.text = txtName;
		if (data.isOpen == 0)
		{
			m_text1.color = Color.white;
		}
		else if (data.isOpen == 1)
		{
			m_text1.color = Color.black;
		}
		state_1.SetActive(data.isOpen == 0);
		state_2.SetActive(value: false);
		if (isBtnLive)
		{
			GetComponent<Button>().onClick.AddListener(delegate
			{
				if (data.isOpen != 1)
				{
					UIManager.Instance.ShowGetItem(null, "该天赋暂未开启", 0L);
				}
				else
				{
					if (isClick)
					{
						isClick = false;
						state_2.SetActive(value: false);
						Singleton<CreateRoleDataManager>.Instance.MyTfNum += data.cons;
						EventSystem.Fire(EventName.OnComeGetData_1, data, arg2: false);
					}
					else if (Singleton<CreateRoleDataManager>.Instance.MyTfNum >= data.cons)
					{
						isClick = true;
						state_2.SetActive(value: true);
						Singleton<CreateRoleDataManager>.Instance.MyTfNum -= data.cons;
						EventSystem.Fire(EventName.OnComeGetData_1, data, arg2: true);
					}
					else if (WordManager.Singleton.Open)
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.GetWord(625), 0L);
					}
					else
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "剩余天赋点不足", 0L);
					}
					m_text1.color = (isClick ? Color.white : Color.black);
				}
			});
		}
		m_inbornData = data;
	}

	public void OnPointerEnter()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		if (m_inbornData == null)
		{
			return;
		}
		if (WordManager.Singleton.Open)
		{
			tipsShowContect.m_title = WordManager.Singleton.GetTalentByID(int.Parse(base.gameObject.name));
		}
		else
		{
			tipsShowContect.m_title = m_inbornData.name;
		}
		if (Singleton<CreateRoleDataManager>.Instance.MyTfNum >= m_inbornData.cons)
		{
			if (WordManager.Singleton.Open)
			{
				tipsShowContect.m_content = WordManager.Singleton.GetTanlentDes(int.Parse(base.gameObject.name)) + "\n" + WordManager.Singleton.GetWord(853) + ":" + m_inbornData.cons;
			}
			else
			{
				tipsShowContect.m_content = m_inbornData.tip + "\n" + $"消耗天赋点:<color=#7b6952>{m_inbornData.cons}</color>";
			}
		}
		else if (WordManager.Singleton.Open)
		{
			tipsShowContect.m_content = WordManager.Singleton.GetTanlentDes(int.Parse(base.gameObject.name)) + "\n" + WordManager.Singleton.GetWord(853) + ":" + m_inbornData.cons;
		}
		else
		{
			tipsShowContect.m_content = m_inbornData.tip + "\n" + $"消耗天赋点:<color=red>{m_inbornData.cons}</color>";
		}
		tipsShowContect.m_triger = base.transform;
		tipsShowContect.isShow = true;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void OnCharacteristicEnter()
	{
		if (characteristicData != null)
		{
			TipsShowContect tipsShowContect = new TipsShowContect();
			tipsShowContect.m_title = characteristicData.name;
			tipsShowContect.m_content = characteristicData.txt;
			tipsShowContect.m_triger = base.transform;
			tipsShowContect.isShow = true;
			EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
		}
	}

	public void OnCharacteristicExit()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void OnPointerExit()
	{
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isShow = false;
		EventSystem.Fire(EventName.OnCommonTipsShow, tipsShowContect);
	}

	public void SetBtnState(bool isActive)
	{
		isClick = false;
		state_2.SetActive(isActive);
		m_text1.color = Color.black;
	}

	public InbornData GetInbornDataData()
	{
		return m_inbornData;
	}
}

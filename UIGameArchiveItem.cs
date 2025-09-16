using System;
using IEvent;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIGameArchiveItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("DelBtn")]
	private Button m_delBtn;

	[SerializeField]
	[BindField("GoBtn")]
	private Button m_goBtn;

	[SerializeField]
	[BindField("name")]
	private Text m_name;

	[SerializeField]
	[BindField("Jingjie")]
	private Text m_jingjie;

	[SerializeField]
	[BindField("Sect")]
	private Text m_sect;

	[SerializeField]
	[BindField("Lichang")]
	private Text m_lichang;

	[SerializeField]
	[BindField("time")]
	private Text m_time;

	[SerializeField]
	[BindField("time1")]
	private Text m_time1;

	[SerializeField]
	[BindField("id")]
	private Text m_id;

	[SerializeField]
	[BindField("avatar")]
	private Transform m_avatar;

	[SerializeField]
	[BindField("CommonRoleAvatar")]
	private SetRoleAvatar m_commonRoleAvatar;

	[SerializeField]
	[BindField("ver")]
	private Text m_ver;

	[SerializeField]
	[BindField("lv")]
	private Text m_lv;

	[SerializeField]
	[BindField("InputField")]
	private InputField inputField;

	[SerializeField]
	[BindField("mod")]
	private Button btn_mod;

	private ArchiveData m_myArchiveData;

	private ArchiveOpType curArchiveOpType;

	private string[] m_myTips;

	public void InitData(ArchiveData data, ArchiveOpType opType)
	{
		if (WordManager.Singleton.Open)
		{
			m_myTips = new string[4]
			{
				WordManager.Singleton.GetWord(87),
				WordManager.Singleton.GetWord(155),
				WordManager.Singleton.GetWord(156),
				"立场:"
			};
		}
		else
		{
			m_myTips = new string[4] { "存档:", "境界:", "门派:", "立场:" };
		}
		m_myArchiveData = data;
		curArchiveOpType = opType;
		base.transform.Find("bg").GetComponent<Image>().color = ((data.sandbox == 1) ? new Color(1f, 0.95f, 0.82f, 1f) : Color.white);
		string[] array = data.name.Split("+");
		if (array.Length > 2)
		{
			m_name.text = array[0];
			string text = null;
			if (!WordManager.Singleton.Open)
			{
				if (array[1].Contains("-1"))
				{
					text = "普通";
				}
				else if (array[1].Contains("0"))
				{
					text = "困难";
				}
				else if (array[1].Contains("1"))
				{
					text = "极难";
				}
				else if (array[1].Contains("2"))
				{
					text = "江湖路";
				}
			}
			else if (array[1].Contains("-1"))
			{
				text = WordManager.Singleton.GetWord(79);
			}
			else if (array[1].Contains("0"))
			{
				text = WordManager.Singleton.GetWord(80);
			}
			else if (array[1].Contains("1"))
			{
				text = WordManager.Singleton.GetWord(81);
			}
			else if (array[1].Contains("2"))
			{
				text = WordManager.Singleton.GetWord(82);
			}
			m_lv.text = ((data.sandbox == 1) ? ("（沙盒" + text + "）") : ("（" + text + "）"));
			m_ver.text = "V" + array[2];
		}
		m_jingjie.text = data.jingJie;
		m_sect.text = data.sect;
		if (m_sect.text == "无" && WordManager.Singleton.Open)
		{
			m_sect.text = "None";
		}
		m_lichang.text = data.lichang;
		m_time.text = data.time;
		if (WordManager.Singleton.Open)
		{
			string text2 = data.time.Replace("年", " ").Replace("月", " ").Replace("日", "");
			m_time.text = text2;
		}
		string text3 = data.time1.Replace("-", ":");
		m_time1.text = text3;
		if (data.id < MonoSingleton<ResManager>.Instance.autoArchiveNum)
		{
			if (WordManager.Singleton.Open)
			{
				m_id.text = WordManager.Singleton.GetWord(85);
			}
			else
			{
				m_id.text = "节点存档";
			}
		}
		else if (data.id > 10000)
		{
			if (WordManager.Singleton.Open)
			{
				m_id.text = WordManager.Singleton.GetWord(86);
			}
			else
			{
				m_id.text = "自动存档";
			}
		}
		else
		{
			int num = data.id + 1 - MonoSingleton<ResManager>.Instance.autoArchiveNum;
			m_id.text = m_myTips[0] + num;
		}
		string text4 = data.avatarName.Replace("+", ";");
		text4 = text4.Replace("-", ":");
		m_commonRoleAvatar.SetData(text4, RoleAvatarShowStrle.HeadFrame_4, -1, isMin: true);
		m_delBtn.gameObject.SetActive(data.id >= MonoSingleton<ResManager>.Instance.autoArchiveNum && data.id <= 10000 && (opType == ArchiveOpType.Save || opType == ArchiveOpType.Login));
		m_delBtn.onClick.RemoveAllListeners();
		m_delBtn.onClick.AddListener(DelSavaData);
		m_goBtn.onClick.RemoveAllListeners();
		m_goBtn.onClick.AddListener(delegate
		{
			switch (curArchiveOpType)
			{
			case ArchiveOpType.Read:
			case ArchiveOpType.Login:
				ReadArchive();
				break;
			case ArchiveOpType.Save:
				if (data.id >= MonoSingleton<ResManager>.Instance.autoArchiveNum && data.id <= 10000)
				{
					if (MonoSingleton<ResManager>.Instance.archiveDoing > 0)
					{
						UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "wait" : "请等待存档完成", 0L);
					}
					else
					{
						UITip uITip = UIManager.Instance.ShowUI<UITip>();
						GameObject gameObject = base.gameObject;
						uITip.ShowTip("提示", WordManager.Singleton.Open ? "use it?" : "是否覆盖该存档？", delegate
						{
							MonoSingleton<ResManager>.Instance.UploadArchive(m_myArchiveData.id);
						}, null, hideCancelBtn: false, isUp: false, gameObject, gameObject);
					}
				}
				break;
			}
		});
		if (string.IsNullOrEmpty(data.comment))
		{
			inputField.text = string.Empty;
		}
		else
		{
			inputField.text = data.comment;
		}
		inputField.characterLimit = 50;
		inputField.onEndEdit.AddListener(OnEndEditInputField_Comment);
		btn_mod.gameObject.SetActive(data.activeModList.Count > 0);
		btn_mod.onClick.AddListener(ShowActiveModList);
	}

	private void ShowActiveModList()
	{
		UIActiveModOnPlayer.OpenView(m_myArchiveData.activeModList);
	}

	private void TriggerInputField(PointerEventData eventData)
	{
		inputField.OnSelect(eventData);
	}

	private void OnEndEditInputField_Comment(string str)
	{
		if (!string.IsNullOrEmpty(str) && !str.Equals(m_myArchiveData.comment, StringComparison.Ordinal))
		{
			m_myArchiveData.comment = str;
			MonoSingleton<ResManager>.Instance.SaveLocalArchivaShortData();
		}
	}

	public void DelSavaData()
	{
		if (!m_delBtn.gameObject.activeInHierarchy)
		{
			return;
		}
		if (MonoSingleton<ResManager>.Instance.archiveDoing > 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "档案存储中，请稍后", 0L);
			return;
		}
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		if (!(uITip != null))
		{
			return;
		}
		uITip.ShowTip("提示", "<color=#FF0000>是否删除存档？</color>", delegate
		{
			if (MonoSingleton<ResManager>.Instance.DelArchiveData(m_myArchiveData.id))
			{
				IEvent.EventSystem.Fire(EventName.OnComeGetData_2, 0);
			}
		}, null, hideCancelBtn: false, isUp: false, null, base.gameObject);
	}

	private void ReadArchiveOnBattle(UITip UI)
	{
		if (BattleARPG.Instance != null)
		{
			Transform uI = UIManager.Instance.GetUI("UIGameArchive");
			if (uI != null)
			{
				uI.GetComponent<Canvas>().sortingOrder = 20000;
			}
		}
	}

	private void ReadArchive()
	{
		if (Singleton<GDataManager>.Instance.canReadDangAn == 0)
		{
			UIManager.Instance.ShowGetItemAddToList(null, "正在读档中……", 0L);
			return;
		}
		IEvent.EventSystem.Fire(EventName.UIArchiveNoCheck, 1);
		UITip uITip = UIManager.Instance.ShowUI<UITip>();
		ReadArchiveOnBattle(uITip);
		string matchDesc = string.Empty;
		bool flag = m_myArchiveData == null || MonoSingleton<ModActiveManager>.Instance.CheckPlayerAvtiveModMatch(m_myArchiveData.activeModList, out matchDesc);
		string content = ((!WordManager.Singleton.Open) ? (flag ? "是否读取该存档？" : ("是否读取该存档？\n" + matchDesc)) : (flag ? WordManager.Singleton.GetWord(859) : string.Format(WordManager.Singleton.GetWord(862), matchDesc)));
		uITip.ShowTip("提示", content, async delegate
		{
			Singleton<GDataManager>.Instance.canReadDangAn = 0;
			Time.timeScale = 1f;
			if (!(await GameManager.Instance.EnterGame(delegate
			{
				Singleton<GDataManager>.Instance.m_archiveIndex = m_myArchiveData.playerId;
				return Singleton<GDataManager>.Instance.GetPlayerData();
			})))
			{
				UIManager.Instance.ShowGetItemAddToList(null, $"档案key验证存在异常!=== {m_myArchiveData.playerId}", 0L);
				Singleton<GDataManager>.Instance.canReadDangAn = 1;
				IEvent.EventSystem.Fire(EventName.OnCloseLoading);
			}
			else
			{
				UIManager.Instance.CloseUI<UIGameArchive>();
			}
		}, null, hideCancelBtn: false, isUp: false, base.gameObject, base.gameObject);
	}

	public void SetArchiveOpType(ArchiveOpType opType)
	{
		if (curArchiveOpType != opType)
		{
			curArchiveOpType = opType;
			if (m_myArchiveData != null)
			{
				m_delBtn.gameObject.SetActive(m_myArchiveData.id >= MonoSingleton<ResManager>.Instance.autoArchiveNum && m_myArchiveData.id <= 10000 && (curArchiveOpType == ArchiveOpType.Save || curArchiveOpType == ArchiveOpType.Login));
			}
		}
	}
}

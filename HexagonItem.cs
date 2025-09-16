using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HexagonItem : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("StyleList")]
	private Transform m_styleList;

	[SerializeField]
	[BindField("StyleContent")]
	private Transform m_styleContent;

	[SerializeField]
	[BindField("imgSelect")]
	private GameObject m_imgSelect;

	[SerializeField]
	[BindField("txtName")]
	private Text m_txtName;

	[SerializeField]
	[BindField("BtnClick")]
	private Button m_btnClick;

	private Dictionary<GameObject, List<int>> m_selectStyleObj;

	private GameObject m_curObj;

	private int m_hexagonStyle;

	private int m_lineStyle;

	private int m_eulerAngleNum;

	private float m_eulerAngle;

	private List<Vector2> m_roundPos;

	public UnityAction<HexagonItem> m_OpenHexagon;

	public int HexagonID { get; set; }

	public int HexagonStyle
	{
		get
		{
			return m_hexagonStyle;
		}
		set
		{
			for (int i = 0; i < m_styleList.childCount; i++)
			{
				m_styleList.GetChild(i).gameObject.SetActive(value == i);
				if (value == i)
				{
					m_hexagonStyle = value;
				}
			}
		}
	}

	public int LineStyle
	{
		get
		{
			return m_lineStyle;
		}
		set
		{
			for (int i = 0; i < m_styleContent.childCount; i++)
			{
				m_styleContent.GetChild(i).gameObject.SetActive(value == i);
				if (value == i)
				{
					m_lineStyle = value;
					m_curObj = m_styleContent.GetChild(i).gameObject;
				}
			}
		}
	}

	public bool LineStyleActive
	{
		get
		{
			return m_styleContent.gameObject.activeSelf;
		}
		set
		{
			m_styleContent.gameObject.SetActive(value);
		}
	}

	public List<Vector2> HexagonRound => m_roundPos;

	public bool HexagonChongHoleState => m_curObj.transform.GetChild(1).gameObject.activeSelf;

	public void InitUIData()
	{
		if (m_selectStyleObj == null)
		{
			m_selectStyleObj = new Dictionary<GameObject, List<int>>();
		}
		m_imgSelect.SetActive(value: false);
		m_selectStyleObj.Clear();
		m_eulerAngleNum = 0;
		m_eulerAngle = 0f;
		m_curObj.transform.localEulerAngles = Vector3.zero;
		m_txtName.text = base.transform.name;
		for (int i = 0; i < m_styleContent.childCount; i++)
		{
			Transform child = m_styleContent.GetChild(i);
			child.GetChild(0).gameObject.SetActive(value: true);
			child.GetChild(1).gameObject.SetActive(value: false);
			string[] array = SaveLineDirection(i).Split(",");
			List<int> list = new List<int>();
			for (int j = 0; j < array.Length; j++)
			{
				list.Add(int.Parse(array[j]));
			}
			m_selectStyleObj.TryAdd(child.gameObject, list);
		}
		FindRoundHexagon();
		m_btnClick.onClick.RemoveAllListeners();
		m_btnClick.onClick.AddListener(OpenHexagonEvent);
	}

	public void SetSelectActive(bool isShow)
	{
		m_imgSelect.SetActive(isShow);
	}

	public void ChangeHexagonEulerAngle(bool isRest = false, bool isClockwise = false)
	{
		if (!m_selectStyleObj.TryGetValue(m_curObj, out var value))
		{
			return;
		}
		if (isRest)
		{
			m_eulerAngleNum = 0;
			m_eulerAngle = 0f;
			RestLineDirection(value);
			m_curObj.transform.localEulerAngles = Vector3.zero;
			return;
		}
		if (isClockwise && m_eulerAngleNum <= 0)
		{
			m_eulerAngleNum = 6;
		}
		else if (!isClockwise && m_eulerAngleNum >= 6)
		{
			m_eulerAngleNum = 0;
		}
		m_eulerAngleNum = (isClockwise ? (m_eulerAngleNum - 1) : (m_eulerAngleNum + 1));
		m_eulerAngle = (float)m_eulerAngleNum * 60f;
		m_eulerAngle = ((m_eulerAngle >= 360f) ? 0f : m_eulerAngle);
		m_curObj.transform.localEulerAngles = new Vector3(0f, 0f, m_eulerAngle);
		for (int i = 0; i < value.Count; i++)
		{
			if (isClockwise)
			{
				value[i]++;
				if (value[i] > 6)
				{
					value[i] = 1;
				}
			}
			else
			{
				value[i]--;
				if (value[i] < 1)
				{
					value[i] = 6;
				}
			}
		}
	}

	public bool CheckHexagonChongHole()
	{
		bool flag = false;
		LineStyleState(isShow: false);
		if (!m_selectStyleObj.TryGetValue(m_curObj, out var value))
		{
			return false;
		}
		for (int i = 0; i < m_roundPos.Count; i++)
		{
			HexagonItem selfRoundHexagon = Singleton<UIAcupointManager>.Instance.GetSelfRoundHexagon(m_roundPos[i]);
			if (selfRoundHexagon != null && selfRoundHexagon.LineStyleActive && TargetHexagonContainsStyle(selfRoundHexagon, i, value))
			{
				flag = true;
			}
		}
		if (flag)
		{
			LineStyleState(isShow: true);
		}
		return flag;
	}

	public bool CheckSelectHexagonChongHole(Vector2 v2, HexagonItem targetHexagon)
	{
		if (!m_selectStyleObj.TryGetValue(m_curObj, out var value))
		{
			return false;
		}
		if (!m_roundPos.Contains(v2))
		{
			return false;
		}
		int roundIndex = m_roundPos.FindIndex((Vector2 pos) => pos == v2);
		if (targetHexagon != null)
		{
			return TargetHexagonContainsStyle(targetHexagon, roundIndex, value);
		}
		return false;
	}

	public Vector2 FindHexagonChongHole()
	{
		return Vector2.zero;
	}

	private List<int> GetHexagonEulerAngleLineStyle()
	{
		if (!m_selectStyleObj.TryGetValue(m_curObj, out var value))
		{
			return null;
		}
		return value;
	}

	private void LineStyleState(bool isShow)
	{
		m_curObj.transform.GetChild(0).gameObject.SetActive(!isShow);
		m_curObj.transform.GetChild(1).gameObject.SetActive(isShow);
	}

	private void FindRoundHexagon()
	{
		if (m_roundPos == null)
		{
			m_roundPos = new List<Vector2>();
		}
		m_roundPos.Clear();
		string[] array = base.transform.name.Split(",");
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		for (int i = 0; i < 6; i++)
		{
			string[] array2 = SaveRoundPos(i, num % 2 != 0).Split(",");
			if (array2.Length != 0)
			{
				int num3 = num + int.Parse(array2[0]);
				int num4 = num2 + int.Parse(array2[1]);
				m_roundPos.Add(new Vector2(num3, num4));
			}
		}
	}

	private void OpenHexagonEvent()
	{
		m_OpenHexagon?.Invoke(this);
	}

	private bool TargetHexagonContainsStyle(HexagonItem targetHexagon, int roundIndex, List<int> curStyle)
	{
		List<int> hexagonEulerAngleLineStyle = targetHexagon.GetHexagonEulerAngleLineStyle();
		return roundIndex switch
		{
			0 => curStyle.Contains(1) && hexagonEulerAngleLineStyle.Contains(4), 
			1 => curStyle.Contains(2) && hexagonEulerAngleLineStyle.Contains(5), 
			2 => curStyle.Contains(3) && hexagonEulerAngleLineStyle.Contains(6), 
			3 => curStyle.Contains(4) && hexagonEulerAngleLineStyle.Contains(1), 
			4 => curStyle.Contains(5) && hexagonEulerAngleLineStyle.Contains(2), 
			5 => curStyle.Contains(6) && hexagonEulerAngleLineStyle.Contains(3), 
			_ => false, 
		};
	}

	private void RestLineDirection(List<int> lineStyle)
	{
		string s = m_curObj.name.ToStringList('_')[1];
		List<int> list = SaveLineDirection(int.Parse(s) - 1).ToIntList();
		for (int i = 0; i < lineStyle.Count; i++)
		{
			if (i < list.Count)
			{
				lineStyle[i] = list[i];
			}
		}
	}

	private string SaveLineDirection(int index)
	{
		return index switch
		{
			0 => "1,2", 
			1 => "1,3", 
			2 => "1,4", 
			3 => "1,3,5", 
			4 => "1,2,6", 
			5 => "1,4,5", 
			6 => "1,4,6", 
			7 => "1,2,3,4", 
			8 => "1,3,4,5", 
			9 => "1,2,4,5", 
			10 => "1,2,3,4,6", 
			11 => "1,2,3,4,5,6", 
			_ => "1,2,3,4,5,6", 
		};
	}

	private string SaveRoundPos(int index, bool oddNum = true)
	{
		return index switch
		{
			0 => "0,-1", 
			1 => oddNum ? "1,-1" : "1,0", 
			2 => oddNum ? "1,0" : "1,1", 
			3 => "0,1", 
			4 => oddNum ? "-1,0" : "-1,1", 
			5 => oddNum ? "-1,-1" : "-1,0", 
			_ => "0,0", 
		};
	}
}

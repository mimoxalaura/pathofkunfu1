using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Obsolete("见UICreateRole")]
public class UICreateRole2 : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public InputField[] inputFields;

	private Transform _transform;

	private GameObject _gameObject;

	private int selectIndex;

	private CreateRoleData createRoleData;

	private string strItemText = string.Empty;

	private List<string> strItems = new List<string>(6);

	private MonsterData monsterData;

	private Dictionary<PartnerAttributeType, int> dicPartnerAttributeType;

	private Queue<Dictionary<PartnerAttributeType, int>> queueDicAttrAdd;

	private Stack<Dictionary<PartnerAttributeType, int>> stackListDic;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		InitButtons();
	}

	private void OnDestroy()
	{
		_transform = null;
	}

	private void OnEnable()
	{
		transforms[1].gameObject.SetActive(value: false);
		texts[0].text = string.Empty;
		Singleton<GDataManager>.Instance.LoadListCreateRoleData();
		if (monsterData == null)
		{
			monsterData = Singleton<GDataManager>.Instance.playerData.GetPartners()[0];
			monsterData.ResetValue();
			dicPartnerAttributeType = GetDicAttrAdd();
		}
		if (Singleton<GDataManager>.Instance.listCreateRoleData != null && Singleton<GDataManager>.Instance.listCreateRoleData.Count > 0)
		{
			ShowRoleData();
		}
	}

	public void ShowRoleData()
	{
		buttons[0].gameObject.SetActive(selectIndex > 0);
		transforms[0].SimplePool(0, null);
		if (selectIndex <= Singleton<GDataManager>.Instance.listCreateRoleData.Count)
		{
			createRoleData = Singleton<GDataManager>.Instance.listCreateRoleData[selectIndex];
			texts[1].TypeText(createRoleData.content, 0.05f, ShowItems);
		}
		transforms[1].SimplePool(4, delegate(Transform trans, int index)
		{
			PartnerAttributeType attribute = (PartnerAttributeType)index;
			trans.GetComponent<Text>().text = $"{attribute.ToString()}: {monsterData.GetAttribute(attribute).ToString()}";
		});
	}

	private void InitButtons()
	{
		Button.ButtonClickedEvent onClick = buttons[0].onClick;
		onClick.RemoveAllListeners();
		onClick.AddListener(delegate
		{
			buttons[0].enabled = false;
			if (stackListDic.Count == 0)
			{
				buttons[0].enabled = true;
			}
			else
			{
				dicPartnerAttributeType = stackListDic.Pop();
				monsterData.MinusAttribute(dicPartnerAttributeType);
				BackQueue(dicPartnerAttributeType);
				texts[0].text = texts[0].text.Replace(strItems[strItems.Count - 1], string.Empty);
				strItems.RemoveAt(strItems.Count - 1);
				selectIndex--;
				ShowRoleData();
				buttons[0].enabled = true;
			}
		});
		if (queueDicAttrAdd == null)
		{
			queueDicAttrAdd = new Queue<Dictionary<PartnerAttributeType, int>>();
			stackListDic = new Stack<Dictionary<PartnerAttributeType, int>>();
		}
	}

	public void ClickTextContent()
	{
		if (texts[1].IsSkippable())
		{
			texts[1].SkipTypeText();
		}
	}

	public Dictionary<PartnerAttributeType, int> GetDicAttrAdd()
	{
		if (queueDicAttrAdd.Count > 0)
		{
			return queueDicAttrAdd.Dequeue();
		}
		return new Dictionary<PartnerAttributeType, int>();
	}

	private void BackQueue(Dictionary<PartnerAttributeType, int> dicAttr)
	{
		queueDicAttrAdd.Enqueue(dicAttr);
	}

	private void ShowItems()
	{
		transforms[1].gameObject.SetActive(value: true);
		if (createRoleData == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(createRoleData.items))
		{
			createRoleData.addAttribute = createRoleData.addAttribute.ReplaceChineseStr();
			createRoleData.addAttribute = createRoleData.addAttribute.Replace(';', ',');
			string[] array = createRoleData.addAttribute.ToStringArray();
			string[] array2 = null;
			for (int i = 0; i < array.Length; i++)
			{
				array2 = array[i].ToStringArray(':');
				if (array2.Length <= 1)
				{
					continue;
				}
				array2[0] = array2[0].Trim();
				if (array2[0].Equals("体力"))
				{
					Singleton<GDataManager>.Instance.playerData.SP = array2[1].ToInt();
					continue;
				}
				if (array2[0].Equals("银两"))
				{
					Singleton<GDataManager>.Instance.playerData.sliver = array2[1].ToLong();
					continue;
				}
				if (array2[0].Equals("气血"))
				{
					monsterData.气血初始值 = array2[1].ToInt();
					monsterData.气血最大值 = array2[1].ToInt();
					continue;
				}
				if (array2[0].Equals("元宝"))
				{
					Singleton<GDataManager>.Instance.playerData.gold = array2[1].ToInt();
					continue;
				}
				if (array2[0].Equals("内力"))
				{
					monsterData.内力初始值 = array2[1].ToInt();
					monsterData.内力最大值 = array2[1].ToInt();
					continue;
				}
				object obj = Enum.Parse(typeof(PartnerAttributeType), array2[0]);
				if (obj != null)
				{
					switch ((PartnerAttributeType)obj)
					{
					case PartnerAttributeType.武力:
						monsterData.武力 += array2[1].ToInt();
						break;
					case PartnerAttributeType.筋骨:
						monsterData.筋骨 += array2[1].ToInt();
						break;
					case PartnerAttributeType.身法:
						monsterData.身法 += array2[1].ToInt();
						break;
					case PartnerAttributeType.内息:
						monsterData.内息 += array2[1].ToInt();
						break;
					}
				}
			}
			monsterData.id = 1;
			monsterData.icon = "1";
			Singleton<GDataManager>.Instance.playerData.GetPartners()[0] = monsterData;
			Singleton<GDataManager>.Instance.playerData.des = texts[0].text;
			return;
		}
		string[] strArray = createRoleData.items.ReplaceChineseStr().ToStringArray('&');
		string[] addAttribute = createRoleData.addAttribute.ReplaceChineseStr().ToStringArray(';');
		transforms[0].SimplePool(strArray.Length, delegate(Transform trans, int index)
		{
			trans.Find("Text").GetComponent<Text>().text = strArray[index].Trim();
			string[] awards = addAttribute[index].Trim().ToStringArray();
			string text = string.Empty;
			string[] array3 = null;
			for (int j = 0; j < awards.Length; j++)
			{
				array3 = awards[j].ToStringArray(':');
				text = $"{text} {array3[0]}:{array3[1]}";
			}
			trans.Find("ImageAtt/Text2").GetComponent<Text>().text = text;
			Button button = trans.GetComponent<Button>();
			Button.ButtonClickedEvent onClick = button.onClick;
			button.enabled = true;
			onClick.RemoveAllListeners();
			onClick.AddListener(delegate
			{
				button.enabled = false;
				dicPartnerAttributeType = GetDicAttrAdd();
				string[] array4 = null;
				int num = 0;
				for (int k = 0; k < awards.Length; k++)
				{
					array4 = awards[k].ToStringArray(':');
					if (array4.Length > 1)
					{
						object obj2 = Enum.Parse(typeof(PartnerAttributeType), array4[0]);
						if (obj2 != null)
						{
							PartnerAttributeType partnerAttributeType = (PartnerAttributeType)obj2;
							num = array4[1].ToInt();
							dicPartnerAttributeType[partnerAttributeType] = num;
							monsterData.AddAttribute(partnerAttributeType, num);
						}
					}
				}
				stackListDic.Push(dicPartnerAttributeType);
				if (selectIndex < 3)
				{
					strItemText = $"{createRoleData.content}{strArray[index]}";
					strItems.Add(strItemText);
					texts[0].text = $"{texts[0].text}{strItemText}";
				}
				selectIndex++;
				ShowRoleData();
			});
		});
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UICreateRole2");
	}
}

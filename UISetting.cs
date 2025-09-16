using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISetting : ViewMonoBehaviour
{
	public Transform[] content;

	public Button[] btn_Bg;

	public Outline[] outlines;

	public Button[] btn_KeyReset;

	public Image[] btn_Image;

	[SerializeField]
	[BindField("BgImage/item")]
	private Transform item;

	[SerializeField]
	[BindField("BgImage/Image/btn_Return")]
	private Button btn_Return;

	[SerializeField]
	[BindField("BgImage/0")]
	private Button btn_Save;

	[SerializeField]
	[BindField("BgImage/1")]
	private Button btn_Get;

	[SerializeField]
	[BindField("BgImage/2")]
	private Button btn_Setting;

	[SerializeField]
	[BindField("BgImage/show_Node/dropDown")]
	private Dropdown dropDown;

	[SerializeField]
	[BindField("BgImage/show_Node/btn_Full")]
	private Button btn_Full;

	[SerializeField]
	[BindField("BgImage/show_Node/btn_Full/img_Full")]
	private Image img_Full;

	[SerializeField]
	[BindField("BgImage/show_Node/btn_Window")]
	private Button btn_Window;

	[SerializeField]
	[BindField("BgImage/show_Node/btn_Window/img_Window")]
	private Image img_Window;

	[SerializeField]
	[BindField("BgImage/show_Node/toggle_Open")]
	private Toggle toggle_Open;

	[SerializeField]
	[BindField("BgImage/show_Node/btn_Reset")]
	private Button btn_Reset;

	[SerializeField]
	[BindField("BgImage/sound_Node/btn_ResetSound")]
	private Button btn_ResetSound;

	[SerializeField]
	[BindField("BgImage/sound_Node/txt_Value1")]
	private Text txt_Value1;

	[SerializeField]
	[BindField("BgImage/sound_Node/txt_Value2")]
	private Text txt_Value2;

	[SerializeField]
	[BindField("BgImage/sound_Node/scroll_Bar1")]
	private Scrollbar scroll_Bar1;

	[SerializeField]
	[BindField("BgImage/sound_Node/scroll_Bar2")]
	private Scrollbar scroll_Bar2;

	private List<WindowData> windowDatas = new List<WindowData>();

	private Dictionary<int, SettingData> SettingData = new Dictionary<int, SettingData>();

	private List<SettingOtherData> sttingOtherData = new List<SettingOtherData>();

	private string[] str = new string[0];

	private List<string> strJson = new List<string>();

	private List<string> value1List = new List<string>();

	private List<string> value2List = new List<string>();

	private List<string> value3List = new List<string>();

	private InfoSettingData infoSettingData;

	private int btn_Index = 2;

	private void Start()
	{
		infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		windowDatas.Clear();
		windowDatas = Singleton<GDataManager>.Instance.WindowData;
		SettingData.Clear();
		SettingData = Singleton<GDataManager>.Instance.SettingData;
		sttingOtherData.Clear();
		sttingOtherData = Singleton<GDataManager>.Instance.SettingOtherData;
		str = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
		if (str == null)
		{
			List<string> list = new List<string>();
			list.Clear();
			list.Add(windowDatas[0].weight + "," + windowDatas[0].hight);
			list.Add(sttingOtherData[0].isFull + "," + sttingOtherData[0].isOpen + "," + sttingOtherData[0].music + "," + sttingOtherData[0].effect + "," + sttingOtherData[0].index);
			foreach (KeyValuePair<int, SettingData> settingDatum in SettingData)
			{
				list.Add(settingDatum.Value.key1);
			}
			foreach (KeyValuePair<int, SettingData> settingDatum2 in SettingData)
			{
				list.Add(settingDatum2.Value.key2);
			}
			foreach (KeyValuePair<int, SettingData> settingDatum3 in SettingData)
			{
				list.Add(settingDatum3.Value.key3);
			}
			list.Add(sttingOtherData[0].idx.ToString());
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(list, "SettingJson");
			infoSettingData.idx = sttingOtherData[0].idx;
			StopCoroutine(LoadFinishExl());
			StartCoroutine(LoadFinishExl());
		}
		else
		{
			StopCoroutine(LoadConFinish());
			StartCoroutine(LoadConFinish());
		}
		img_Full.transform.gameObject.SetActive(infoSettingData.isFull);
		img_Window.transform.gameObject.SetActive(!infoSettingData.isFull);
	}

	private IEnumerator LoadFinishExl()
	{
		while (!Singleton<GDataManager>.Instance.LoadMustResData())
		{
			yield return null;
		}
		Debug.Log("无Json");
		InitUI();
		OnclickButton();
	}

	private IEnumerator LoadConFinish()
	{
		while (!Singleton<GDataManager>.Instance.LoadMustResData())
		{
			yield return null;
		}
		str = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
		string[] array = str[0].Split(',');
		dropDown.options.Clear();
		for (int i = 0; i < windowDatas.Count; i++)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			optionData.text = windowDatas[i].weight + "X" + windowDatas[i].hight;
			dropDown.options.Add(optionData);
		}
		Screen.SetResolution(infoSettingData.weight, infoSettingData.height, bool.Parse(array[2]));
		IntSound();
		if (content[0].childCount <= 0)
		{
			InstanceObj();
		}
		infoSettingData.idx = int.Parse(array[^1]);
		SetOutlineEnab();
		OnclickButton();
		dropDown.captionText.text = dropDown.options[infoSettingData.idx].text;
		dropDown.SetValueWithoutNotify(infoSettingData.idx);
	}

	private void InitUI()
	{
		SetOutlineEnab();
		dropDown.options.Clear();
		for (int i = 0; i < windowDatas.Count; i++)
		{
			Dropdown.OptionData optionData = new Dropdown.OptionData();
			optionData.text = windowDatas[i].weight + "X" + windowDatas[i].hight;
			dropDown.options.Add(optionData);
		}
		dropDown.captionText.text = dropDown.options[0].text;
		Screen.SetResolution(infoSettingData.weight, infoSettingData.height, fullscreen: false);
		InstanceObj();
		IntSound();
	}

	private void OnclickButton()
	{
		btn_Save.onClick.AddListener(delegate
		{
			btn_Index = 0;
			SetSelect();
		});
		btn_Get.onClick.AddListener(delegate
		{
			btn_Index = 1;
			SetSelect();
		});
		btn_Setting.onClick.AddListener(delegate
		{
			btn_Index = 2;
			SetSelect();
		});
		dropDown.onValueChanged.RemoveAllListeners();
		dropDown.onValueChanged.AddListener(delegate(int index)
		{
			infoSettingData.idx = index;
			Screen.SetResolution(windowDatas[index].weight, windowDatas[index].hight, fullscreen: false);
			infoSettingData.weight = windowDatas[index].weight;
			infoSettingData.height = windowDatas[index].hight;
		});
		btn_Full.onClick.RemoveAllListeners();
		btn_Full.onClick.AddListener(delegate
		{
			Screen.SetResolution(windowDatas[0].weight, windowDatas[0].hight, fullscreen: true);
			infoSettingData.isFull = true;
			img_Full.transform.gameObject.SetActive(value: true);
			img_Window.transform.gameObject.SetActive(value: false);
		});
		btn_Window.onClick.RemoveAllListeners();
		btn_Window.onClick.AddListener(delegate
		{
			Screen.SetResolution(windowDatas[0].weight, windowDatas[0].hight, fullscreen: false);
			infoSettingData.isFull = false;
			img_Full.transform.gameObject.SetActive(value: false);
			img_Window.transform.gameObject.SetActive(value: true);
		});
		toggle_Open.onValueChanged.RemoveAllListeners();
		toggle_Open.onValueChanged.AddListener(delegate(bool ison)
		{
			infoSettingData.isOpenViolence = ison;
		});
		btn_Reset.onClick.RemoveAllListeners();
		btn_Reset.onClick.AddListener(delegate
		{
			dropDown.captionText.text = windowDatas[0].weight + "X" + windowDatas[0].hight;
			Screen.SetResolution(windowDatas[0].weight, windowDatas[0].hight, fullscreen: false);
			infoSettingData.height = windowDatas[0].hight;
			infoSettingData.weight = windowDatas[0].weight;
			infoSettingData.isOpenViolence = sttingOtherData[0].isOpen;
			infoSettingData.isFull = sttingOtherData[0].isFull;
			img_Full.transform.gameObject.SetActive(infoSettingData.isFull);
			img_Window.transform.gameObject.SetActive(!infoSettingData.isFull);
			infoSettingData.idx = 0;
		});
		scroll_Bar1.onValueChanged.AddListener(delegate(float value)
		{
			txt_Value1.text = Math.Round(value, 2) * 100.0 + "%";
			infoSettingData.soundVolume = value;
		});
		scroll_Bar2.onValueChanged.AddListener(delegate(float value)
		{
			txt_Value2.text = Math.Round(value, 2) * 100.0 + "%";
			infoSettingData.soundEffect = value;
		});
		btn_ResetSound.onClick.RemoveAllListeners();
		btn_ResetSound.onClick.AddListener(delegate
		{
			txt_Value1.text = Math.Round(sttingOtherData[0].music, 2) * 100.0 + "%";
			scroll_Bar1.value = sttingOtherData[0].music;
			txt_Value2.text = Math.Round(sttingOtherData[0].effect, 2) * 100.0 + "%";
			scroll_Bar2.value = sttingOtherData[0].effect;
			infoSettingData.soundEffect = sttingOtherData[0].effect;
			infoSettingData.soundVolume = sttingOtherData[0].music;
		});
		btn_KeyReset[0].onClick.RemoveAllListeners();
		btn_KeyReset[0].onClick.AddListener(delegate
		{
			value1List.Clear();
			for (int i = 0; i < content[0].childCount; i++)
			{
				content[0].GetChild(i).transform.Find("key_Input").GetComponent<InputField>().text = SettingData[i].key1;
				value1List.Add(SettingData[i].key1);
			}
		});
		btn_KeyReset[1].onClick.RemoveAllListeners();
		btn_KeyReset[1].onClick.AddListener(delegate
		{
			value2List.Clear();
			for (int i = 0; i < content[1].childCount; i++)
			{
				content[1].GetChild(i).transform.Find("key_Input").GetComponent<InputField>().text = SettingData[i].key2;
				value2List.Add(SettingData[i].key2);
			}
		});
		btn_KeyReset[2].onClick.RemoveAllListeners();
		btn_KeyReset[2].onClick.AddListener(delegate
		{
			value2List.Clear();
			for (int i = 0; i < content[2].childCount; i++)
			{
				content[2].GetChild(i).transform.Find("key_Input").GetComponent<InputField>().text = SettingData[i].key3;
			}
		});
		btn_Bg[0].onClick.RemoveAllListeners();
		btn_Bg[0].onClick.AddListener(delegate
		{
			infoSettingData.index = 0;
			SetOutlineEnab();
		});
		btn_Bg[1].onClick.RemoveAllListeners();
		btn_Bg[1].onClick.AddListener(delegate
		{
			infoSettingData.index = 1;
			SetOutlineEnab();
		});
		btn_Bg[2].onClick.RemoveAllListeners();
		btn_Bg[2].onClick.AddListener(delegate
		{
			infoSettingData.index = 2;
			SetOutlineEnab();
		});
		btn_Return.onClick.RemoveAllListeners();
		btn_Return.onClick.AddListener(delegate
		{
			List<string> list = new List<string>();
			list.Clear();
			for (int i = 0; i < content[infoSettingData.index].childCount; i++)
			{
				list.Add(content[infoSettingData.index].GetChild(i).transform.Find("key_Input").GetComponent<InputField>().text);
			}
			infoSettingData.skill1 = list[0];
			infoSettingData.skill2 = list[1];
			infoSettingData.skill3 = list[2];
			infoSettingData.skill4 = list[3];
			infoSettingData.skill5 = list[4];
			infoSettingData.magic = list[5];
			infoSettingData.qingKung = list[6];
			infoSettingData.icon1 = list[7];
			infoSettingData.icon2 = list[8];
			infoSettingData.block = list[9];
			infoSettingData.jump = list[10];
			infoSettingData.leap = list[11];
			infoSettingData.putten = list[12];
			infoSettingData.thump = list[13];
			infoSettingData.up = list[14];
			infoSettingData.down = list[15];
			infoSettingData.left = list[16];
			infoSettingData.right = list[17];
			SaveSet();
			for (int j = 0; j < list.Count; j++)
			{
				strJson.Add(list[j]);
			}
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(strJson, "SettingInfoJson");
			SaveSet();
			for (int k = 0; k < content[0].childCount; k++)
			{
				strJson.Add(content[0].GetChild(k).transform.Find("key_Input").GetComponent<InputField>().text);
			}
			for (int l = 0; l < content[1].childCount; l++)
			{
				strJson.Add(content[1].GetChild(l).transform.Find("key_Input").GetComponent<InputField>().text);
			}
			for (int m = 0; m < content[2].childCount; m++)
			{
				strJson.Add(content[2].GetChild(m).transform.Find("key_Input").GetComponent<InputField>().text);
			}
			strJson.Add(infoSettingData.idx.ToString());
			Singleton<GameLocalDataManager>.Instance.SaveJsonByName(strJson, "SettingJson");
			UIManager.Instance.CloseUI("UISetting");
		});
	}

	private void SaveSet()
	{
		strJson.Clear();
		strJson.Add(infoSettingData.weight.ToString());
		strJson.Add(infoSettingData.height.ToString());
		strJson.Add(infoSettingData.isFull.ToString());
		strJson.Add(infoSettingData.isOpenViolence.ToString());
		strJson.Add(infoSettingData.soundEffect.ToString());
		strJson.Add(infoSettingData.soundVolume.ToString());
		strJson.Add(infoSettingData.index.ToString());
	}

	private void SetOutlineEnab()
	{
		outlines[0].enabled = infoSettingData.index == 0;
		outlines[1].enabled = infoSettingData.index == 1;
		outlines[2].enabled = infoSettingData.index == 2;
	}

	private void IntSound()
	{
		txt_Value1.text = Math.Round(infoSettingData.soundVolume, 2) * 100.0 + "%";
		scroll_Bar1.value = infoSettingData.soundVolume;
		txt_Value2.text = Math.Round(infoSettingData.soundEffect, 2) * 100.0 + "%";
		scroll_Bar2.value = infoSettingData.soundEffect;
	}

	private void InstanceObj()
	{
		value1List.Clear();
		for (int i = 0; i < SettingData.Count; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(item.gameObject);
			gameObject.SetActive(value: true);
			gameObject.name = i.ToString();
			gameObject.transform.SetParent(content[0], worldPositionStays: false);
			gameObject.transform.Find("txt_Name").GetComponent<Text>().text = SettingData[i].name1;
			InputField inputField1 = gameObject.transform.Find("key_Input").GetComponent<InputField>();
			str = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
			if (str == null)
			{
				inputField1.text = SettingData[i].key1;
			}
			else
			{
				string[] array = str[0].Split(',');
				inputField1.text = array[i + 7];
			}
			value1List.Add(inputField1.text);
			inputField1.onValueChanged.RemoveAllListeners();
			inputField1.onValueChanged.AddListener(delegate(string value1)
			{
				CheckSame(0, inputField1, value1List, value1);
			});
		}
		value2List.Clear();
		for (int num = 0; num < SettingData.Count; num++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(item.gameObject);
			gameObject2.SetActive(value: true);
			gameObject2.name = num.ToString();
			gameObject2.transform.SetParent(content[1], worldPositionStays: false);
			gameObject2.transform.Find("txt_Name").GetComponent<Text>().text = SettingData[num].name1;
			InputField inputField2 = gameObject2.transform.Find("key_Input").GetComponent<InputField>();
			str = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
			if (str == null)
			{
				inputField2.text = SettingData[num].key2;
			}
			else
			{
				string[] array2 = str[0].Split(',');
				inputField2.text = array2[num + 25];
			}
			value2List.Add(inputField2.text);
			inputField2.onValueChanged.RemoveAllListeners();
			inputField2.onValueChanged.AddListener(delegate(string value2)
			{
				CheckSame(1, inputField2, value2List, value2);
			});
		}
		value3List.Clear();
		for (int num2 = 0; num2 < SettingData.Count; num2++)
		{
			GameObject gameObject3 = UnityEngine.Object.Instantiate(item.gameObject);
			gameObject3.SetActive(value: true);
			gameObject3.name = num2.ToString();
			gameObject3.transform.SetParent(content[2], worldPositionStays: false);
			gameObject3.transform.Find("txt_Name").GetComponent<Text>().text = SettingData[num2].name1;
			InputField inputField3 = gameObject3.transform.Find("key_Input").GetComponent<InputField>();
			str = Singleton<GameLocalDataManager>.Instance.GetJsonByNameNew("SettingJson");
			if (str == null)
			{
				inputField3.text = SettingData[num2].key3;
			}
			else
			{
				string[] array3 = str[0].Split(',');
				inputField3.text = array3[num2 + 43];
			}
			value3List.Add(inputField3.text);
			inputField3.onValueChanged.RemoveAllListeners();
			inputField3.onValueChanged.AddListener(delegate(string value3)
			{
				CheckSame(2, inputField3, value3List, value3);
			});
		}
	}

	private void CheckSame(int idx, InputField inputField, List<string> valueList, string value)
	{
		if (valueList.Contains(value))
		{
			int index = valueList.IndexOf(value);
			string currentValue = value;
			UIManager.Instance.ShowUI<UITip>().ShowTip("提示", "键值重复是否继续？", delegate
			{
				content[idx].GetChild(index).transform.Find("key_Input").GetComponent<InputField>().text = "";
				valueList[index] = "";
				inputField.text = currentValue;
				valueList[int.Parse(inputField.transform.parent.name)] = currentValue;
			}, delegate
			{
				inputField.text = valueList[int.Parse(inputField.transform.parent.name)];
			});
		}
		else
		{
			valueList[int.Parse(inputField.transform.parent.name)] = value;
		}
	}

	private void SetSelect()
	{
		btn_Image[0].enabled = btn_Index == 0;
		btn_Image[1].enabled = btn_Index == 1;
		btn_Image[2].enabled = btn_Index == 2;
	}
}

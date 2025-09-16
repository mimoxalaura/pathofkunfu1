using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class CreateRoleDataManager : Singleton<CreateRoleDataManager>
{
	private Dictionary<int, CreateRoleAvatarData> m_BodyMaleDataDic = new Dictionary<int, CreateRoleAvatarData>();

	private Dictionary<int, CreateRoleAvatarData> m_BodyFemaleDataDic = new Dictionary<int, CreateRoleAvatarData>();

	private Dictionary<int, List<string>> m_allImageMaleDic = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageFemaleDic = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageMaleDicCj = new Dictionary<int, List<string>>();

	private Dictionary<int, List<string>> m_allImageFemaleDicCj = new Dictionary<int, List<string>>();

	private Dictionary<int, Dictionary<int, string[]>> m_allMaleNpcAgeDicMap = new Dictionary<int, Dictionary<int, string[]>>();

	private Dictionary<int, Dictionary<int, string[]>> m_allFemaleNpcAgeDicMap = new Dictionary<int, Dictionary<int, string[]>>();

	private float m_addVectorNum = 2f;

	private int m_setTfNum = 10;

	private int m_setLichangNum = 1;

	private PlayerData m_createRoleData;

	private string[] localAllDataTips = new string[16]
	{
		"dataName:", "protagonist:", "npcId:", "sex:", "Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:",
		"Mouth:", "FaceDecoration:", "Beard:", "Clothes:", "Mask:", "FullLength:"
	};

	private string[] m_myTips = new string[1] { "面具：" };

	public string[] LocalAllDataTips => localAllDataTips;

	public int MyTfNum
	{
		get
		{
			return m_setTfNum;
		}
		set
		{
			m_setTfNum = value;
		}
	}

	public PlayerData CreateRolePlayer
	{
		get
		{
			return m_createRoleData;
		}
		set
		{
			m_createRoleData = value;
		}
	}

	public int MyLichangNum
	{
		get
		{
			return m_setLichangNum;
		}
		set
		{
			m_setLichangNum = value;
		}
	}

	public float GetAddVectorNum
	{
		get
		{
			return m_addVectorNum;
		}
		set
		{
			m_addVectorNum = value;
		}
	}

	public void InitMyData(bool isClear = false)
	{
		m_BodyMaleDataDic.Clear();
		m_BodyFemaleDataDic.Clear();
		m_allImageMaleDic.Clear();
		m_allImageFemaleDic.Clear();
		m_allImageMaleDicCj.Clear();
		m_allImageFemaleDicCj.Clear();
		m_allMaleNpcAgeDicMap.Clear();
		m_allFemaleNpcAgeDicMap.Clear();
		int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		for (int i = 0; i < num; i++)
		{
			AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(i, 1);
			AvatarData avatarDataDataByKey2 = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(i, 2);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (avatarDataDataByKey == null || avatarDataDataByKey2 == null)
			{
				if (avatarDataDataByKey == null)
				{
					Debug.LogError("Malekkkkkkkkkkkkkkkk==" + i);
				}
				if (avatarDataDataByKey2 == null)
				{
					Debug.LogError("Femalekkkkkkkkkkkkkkkk==" + i);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(avatarDataDataByKey.imageAll))
				{
					list.Clear();
					int.TryParse(avatarDataDataByKey.imageAll, out var result);
					for (int j = 1; j <= result; j++)
					{
						string item = (avatarDataDataByKey.nameStart + j).ToString();
						list.Add(item);
					}
					if (m_allImageMaleDic.ContainsKey(i))
					{
						m_allImageMaleDic.Remove(i);
					}
					List<string> list3 = new List<string>(list);
					if (!string.IsNullOrEmpty(avatarDataDataByKey.noShowImageIndex))
					{
						foreach (string num2 in ((List<string>)null).GetNumList(avatarDataDataByKey.noShowImageIndex, ';'))
						{
							string item2 = (avatarDataDataByKey.nameStart + num2.ToInt()).ToString();
							if (list3.Contains(item2))
							{
								list3.Remove(item2);
							}
						}
					}
					m_allImageMaleDic.Add(i, list);
					m_allImageMaleDicCj.Add(i, list3);
				}
				if (!string.IsNullOrEmpty(avatarDataDataByKey2.imageAll))
				{
					list2.Clear();
					int.TryParse(avatarDataDataByKey2.imageAll, out var result2);
					for (int k = 1; k <= result2; k++)
					{
						string item3 = (avatarDataDataByKey2.nameStart + k).ToString();
						list2.Add(item3);
					}
					if (m_allImageFemaleDic.ContainsKey(i))
					{
						m_allImageFemaleDic.Remove(i);
					}
					List<string> list4 = new List<string>(list2);
					if (!string.IsNullOrEmpty(avatarDataDataByKey2.noShowImageIndex))
					{
						foreach (string num3 in ((List<string>)null).GetNumList(avatarDataDataByKey2.noShowImageIndex, ';'))
						{
							string item4 = (avatarDataDataByKey2.nameStart + num3.ToInt()).ToString();
							if (list4.Contains(item4))
							{
								list4.Remove(item4);
							}
						}
					}
					m_allImageFemaleDic.Add(i, list2);
					m_allImageFemaleDicCj.Add(i, list4);
				}
			}
			CreateRoleAvatarData createRoleAvatarData = new CreateRoleAvatarData();
			createRoleAvatarData.m_style = i;
			createRoleAvatarData.m_imageName = list[0];
			if (createRoleAvatarData.m_imageName.Contains('@'))
			{
				createRoleAvatarData.m_isHaveImageOther = true;
			}
			createRoleAvatarData.m_sex = 1;
			createRoleAvatarData.m_maxNum = ((!m_allImageMaleDicCj.ContainsKey(i)) ? 1 : m_allImageMaleDicCj[i].Count);
			createRoleAvatarData.m_showName = Singleton<LanguageManager>.Instance.GetTextByKey("AvatarPartName_" + i);
			m_BodyMaleDataDic.Add(i, createRoleAvatarData);
			CreateRoleAvatarData createRoleAvatarData2 = new CreateRoleAvatarData();
			createRoleAvatarData2.m_style = i;
			createRoleAvatarData2.m_imageName = ((list2.Count > 0) ? list2[0] : string.Empty);
			if (createRoleAvatarData2.m_imageName.Contains('@'))
			{
				createRoleAvatarData2.m_isHaveImageOther = true;
			}
			createRoleAvatarData2.m_sex = 2;
			createRoleAvatarData2.m_maxNum = ((!m_allImageFemaleDicCj.ContainsKey(i)) ? 1 : m_allImageFemaleDicCj[i].Count);
			createRoleAvatarData2.m_showName = Singleton<LanguageManager>.Instance.GetTextByKey("AvatarPartName_" + i);
			m_BodyFemaleDataDic.Add(i, createRoleAvatarData2);
		}
	}

	private List<string> GetImageList(string str)
	{
		string[] array = str.Split(';');
		int i = 0;
		List<string> list = new List<string>();
		for (; i < array.Length; i++)
		{
			list.Add(array[i].ToString());
		}
		return list;
	}

	public CreateRoleAvatarData GetBodyMaleDataByKey(int key)
	{
		CreateRoleAvatarData value = null;
		m_BodyMaleDataDic.TryGetValue(key, out value);
		return value;
	}

	public List<string> GetImageMaleDataByKey(int key)
	{
		List<string> value = null;
		m_allImageMaleDic.TryGetValue(key, out value);
		return value;
	}

	public string GetImageOnceMaleDataByKey(int key, int index, bool isShowKc = false, bool isBattle = false)
	{
		if (!isBattle && key == 11)
		{
			return (Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, 1).nameStart + index).ToString();
		}
		string text = "";
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(key, 1);
		if (isBattle && index >= 500)
		{
			return (avatarDataDataByKey.nameStart + index).ToString();
		}
		if (isBattle && key == 10 && index < 500)
		{
			return (avatarDataDataByKey.nameStart + index + 500).ToString();
		}
		List<string> value = new List<string>();
		if (isShowKc)
		{
			m_allImageMaleDicCj.TryGetValue(key, out value);
		}
		else
		{
			m_allImageMaleDic.TryGetValue(key, out value);
		}
		if (index > 0 && value != null && value.Count >= index)
		{
			text = value[index - 1];
		}
		if (text == "")
		{
			text = (avatarDataDataByKey.nameStart + 1).ToString();
		}
		return text;
	}

	public int GetCjImageByIndex(int key, int index, int sex)
	{
		if (key == 11)
		{
			return index;
		}
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(key, 1);
		AvatarData avatarDataDataByKey2 = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(key, 2);
		if (sex == 1)
		{
			foreach (KeyValuePair<int, List<string>> item in m_allImageMaleDicCj)
			{
				if (item.Key != key)
				{
					continue;
				}
				for (int i = 1; i <= m_allImageMaleDicCj[key].Count; i++)
				{
					if (index == i)
					{
						return m_allImageMaleDicCj[key][i - 1].ToInt() - avatarDataDataByKey.nameStart;
					}
				}
				break;
			}
		}
		else
		{
			foreach (KeyValuePair<int, List<string>> item2 in m_allImageFemaleDicCj)
			{
				if (item2.Key != key)
				{
					continue;
				}
				for (int j = 1; j <= m_allImageFemaleDicCj[key].Count; j++)
				{
					if (index == j)
					{
						return m_allImageFemaleDicCj[key][j - 1].ToInt() - avatarDataDataByKey2.nameStart;
					}
				}
				break;
			}
		}
		return 1;
	}

	public CreateRoleAvatarData GetBodyFemaleDataByKey(int key)
	{
		CreateRoleAvatarData value = null;
		m_BodyFemaleDataDic.TryGetValue(key, out value);
		return value;
	}

	public List<string> GetImageFemaleDataByKey(int key)
	{
		List<string> value = null;
		m_allImageFemaleDic.TryGetValue(key, out value);
		return value;
	}

	public string GetImageOnceFemaleDataByKey(int key, int index, bool isShowKc = false, bool isBattle = false)
	{
		if (!isBattle && key == 11)
		{
			return (Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(11, 2).nameStart + index).ToString();
		}
		AvatarData avatarDataDataByKey = Singleton<GDataManager>.Instance.GetAvatarDataDataByKey(key, 2);
		string text = "";
		if (isBattle && index >= 500)
		{
			return (avatarDataDataByKey.nameStart + index).ToString();
		}
		List<string> value = null;
		if (isShowKc)
		{
			m_allImageFemaleDicCj.TryGetValue(key, out value);
			if (index == 0)
			{
				index = 1;
			}
			if (value != null && value.Count >= index)
			{
				text = value[index - 1];
			}
		}
		else
		{
			text = (avatarDataDataByKey.nameStart + index).ToString();
		}
		if (text == "")
		{
			text = (avatarDataDataByKey.nameStart + 1).ToString();
		}
		return text;
	}

	public int GetCreratRoleMaleIndexByKey(int key, string avatarName)
	{
		for (int i = 1; i < 1000; i++)
		{
			if (avatarName.Equals(GetImageOnceFemaleDataByKey(key, i, isShowKc: true)))
			{
				return i;
			}
		}
		return 1;
	}

	public int GetCreratRoleFeMaleIndexByKey(int key, string avatarName)
	{
		for (int i = 1; i < 1000; i++)
		{
			if (avatarName.Equals(GetImageOnceFemaleDataByKey(key, i, isShowKc: true)))
			{
				return i;
			}
		}
		return 1;
	}

	public AvatarSavaJsonData GetAvatarSavaData(string json, bool isCj = false, bool isBattle = false)
	{
		AvatarSavaJsonData avatarSavaJsonData = new AvatarSavaJsonData();
		List<int> list = new List<int> { 0, 3, 4, 5, 6 };
		string[] array = json.Split(";");
		int result = 0;
		int num = 1;
		if (array.Length >= 14)
		{
			int num2 = 0;
			for (int i = 0; i < array.Length && !string.IsNullOrEmpty(array[i]); i++)
			{
				num2++;
				string[] array2 = array[i].Split(localAllDataTips[i]);
				if (array2.Length <= 1)
				{
					continue;
				}
				switch (i)
				{
				case 0:
					avatarSavaJsonData.m_dataName = array2[1];
					continue;
				case 1:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_protagonist = result;
					continue;
				case 2:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_npcId = result;
					continue;
				case 3:
					int.TryParse(array2[1], out result);
					avatarSavaJsonData.m_sex = result;
					num = result;
					continue;
				}
				string[] array3 = array2[1].Split('/');
				if (array3.Length <= 1)
				{
					continue;
				}
				int num3 = i - 4;
				CreateRoleAvatarData createRoleAvatarData = new CreateRoleAvatarData();
				createRoleAvatarData.m_style = num3;
				createRoleAvatarData.m_sex = num;
				createRoleAvatarData.m_imageName = array3[0];
				if (list.Contains(num3) && isBattle)
				{
					switch (num3)
					{
					case 0:
					case 4:
					case 10:
						createRoleAvatarData.m_imageName = (int.Parse(array3[0]) + 500).ToString();
						break;
					case 3:
					case 5:
					case 6:
						createRoleAvatarData.m_imageName = "501";
						break;
					default:
						createRoleAvatarData.m_imageName = array3[0];
						break;
					}
				}
				if (num == 1)
				{
					if (m_allImageMaleDic.ContainsKey(num3))
					{
						if (isCj)
						{
							createRoleAvatarData.m_maxNum = m_allImageMaleDicCj[num3].Count;
						}
						else
						{
							createRoleAvatarData.m_maxNum = m_allImageMaleDic[num3].Count;
						}
					}
				}
				else if (m_allImageFemaleDic.ContainsKey(num3))
				{
					if (isCj)
					{
						createRoleAvatarData.m_maxNum = m_allImageFemaleDicCj[num3].Count;
					}
					else
					{
						createRoleAvatarData.m_maxNum = m_allImageFemaleDic[num3].Count;
					}
				}
				createRoleAvatarData.m_showName = Singleton<LanguageManager>.Instance.GetTextByKey("AvatarPartName_" + num3);
				int.TryParse(array3[1], out result);
				createRoleAvatarData.m_offset = result;
				avatarSavaJsonData.m_avatarData.Add(createRoleAvatarData);
			}
			if (num2 == 14)
			{
				CreateRoleAvatarData createRoleAvatarData2 = new CreateRoleAvatarData();
				createRoleAvatarData2.m_style = 10;
				createRoleAvatarData2.m_sex = num;
				if (num == 1)
				{
					if (m_allImageMaleDic.ContainsKey(11))
					{
						if (isCj)
						{
							createRoleAvatarData2.m_maxNum = m_allImageMaleDicCj[11].Count;
						}
						else
						{
							createRoleAvatarData2.m_maxNum = m_allImageMaleDic[11].Count;
						}
					}
					createRoleAvatarData2.m_imageName = "1";
				}
				else
				{
					if (m_allImageFemaleDic.ContainsKey(11))
					{
						if (isCj)
						{
							createRoleAvatarData2.m_maxNum = m_allImageFemaleDicCj[11].Count;
						}
						else
						{
							createRoleAvatarData2.m_maxNum = m_allImageFemaleDic[11].Count;
						}
					}
					createRoleAvatarData2.m_imageName = "1";
				}
				createRoleAvatarData2.m_showName = m_myTips[0];
				createRoleAvatarData2.m_offset = 5;
				avatarSavaJsonData.m_avatarData.Add(createRoleAvatarData2);
			}
		}
		else
		{
			Debug.LogError("json数据异常===" + json);
		}
		return avatarSavaJsonData;
	}

	public string GetRandomAvatar(int sex)
	{
		Dictionary<int, List<string>> allMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allMaleNoShowIndexImages;
		Dictionary<int, List<string>> allFeMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allFeMaleNoShowIndexImages;
		string[] array = new string[5] { "1", "7", "11", "14", "26" };
		bool flag = UnityEngine.Random.Range(1, 2) == 0;
		string text = "";
		text = text + localAllDataTips[0] + "zhujue;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + sex + ";";
		if (sex == 1)
		{
			foreach (int key in m_allImageMaleDic.Keys)
			{
				if (flag)
				{
					switch (key)
					{
					case 7:
						text = text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, 5) + "/" + UnityEngine.Random.Range(1, 11) + ";";
						continue;
					case 11:
						text = text + localAllDataTips[key + 4] + "0/5;";
						continue;
					case 10:
						text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1) + "/5;") : (text + localAllDataTips[key + 4] + "1/5;"));
						continue;
					}
					string text2 = UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1).ToString();
					if (allMaleNoShowIndexImages.ContainsKey(key + 1) && allMaleNoShowIndexImages[key + 1].Contains(text2))
					{
						text2 = ((key != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
					}
					text = text + localAllDataTips[key + 4] + text2 + "/" + UnityEngine.Random.Range(1, 11) + ";";
					continue;
				}
				switch (key)
				{
				case 7:
					text = text + localAllDataTips[key + 4] + "1/5;";
					continue;
				case 11:
					text = text + localAllDataTips[key + 4] + "0/5;";
					continue;
				case 10:
					text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1) + "/5;") : (text + localAllDataTips[key + 4] + "1/5;"));
					continue;
				}
				string text3 = UnityEngine.Random.Range(1, m_allImageMaleDic[key].Count + 1).ToString();
				if (allMaleNoShowIndexImages.ContainsKey(key + 1) && allMaleNoShowIndexImages[key + 1].Contains(text3))
				{
					text3 = ((key != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
				}
				text = text + localAllDataTips[key + 4] + text3 + "/5;";
			}
		}
		else
		{
			foreach (int key2 in m_allImageFemaleDic.Keys)
			{
				if (flag)
				{
					switch (key2)
					{
					case 7:
						text = text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, 5) + "/" + UnityEngine.Random.Range(1, 11) + ";";
						continue;
					case 11:
						text = text + localAllDataTips[key2 + 4] + "0/5;";
						continue;
					case 10:
						text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1) + "/5;") : (text + localAllDataTips[key2 + 4] + "1/5;"));
						continue;
					}
					string text4 = UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1).ToString();
					if (allFeMaleNoShowIndexImages.ContainsKey(key2 + 11) && allFeMaleNoShowIndexImages[key2 + 11].Contains(text4))
					{
						text4 = ((key2 != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
					}
					text = text + localAllDataTips[key2 + 4] + text4 + "/" + UnityEngine.Random.Range(1, 11) + ";";
					continue;
				}
				switch (key2)
				{
				case 7:
					text = text + localAllDataTips[key2 + 4] + "1/5;";
					continue;
				case 11:
					text = text + localAllDataTips[key2 + 4] + "0/5;";
					continue;
				case 10:
					text = ((UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1) + "/5;") : (text + localAllDataTips[key2 + 4] + "1/5;"));
					continue;
				}
				string text5 = UnityEngine.Random.Range(1, m_allImageFemaleDic[key2].Count + 1).ToString();
				if (allFeMaleNoShowIndexImages.ContainsKey(key2 + 11) && allFeMaleNoShowIndexImages[key2 + 11].Contains(text5))
				{
					text5 = ((key2 != 9) ? "1" : array[UnityEngine.Random.Range(0, array.Length)]);
				}
				text = text + localAllDataTips[key2 + 4] + text5 + "/5;";
			}
		}
		return SetHairUpData(sex, text);
	}

	public string GetRandomAvatarZhujue(int sex)
	{
		string text = "";
		text = text + localAllDataTips[0] + "zhujue;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + sex + ";";
		if (sex == 1)
		{
			foreach (int key in m_allImageMaleDicCj.Keys)
			{
				text = key switch
				{
					7 => text + localAllDataTips[key + 4] + "1/5;", 
					10 => (UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDicCj[key].Count + 1) + "/5;") : (text + localAllDataTips[key + 4] + "1/5;"), 
					_ => text + localAllDataTips[key + 4] + UnityEngine.Random.Range(1, m_allImageMaleDicCj[key].Count + 1) + "/5;", 
				};
			}
		}
		else
		{
			foreach (int key2 in m_allImageFemaleDic.Keys)
			{
				text = key2 switch
				{
					7 => text + localAllDataTips[key2 + 4] + "1/5;", 
					10 => (UnityEngine.Random.Range(1, 10) == 1) ? (text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDicCj[key2].Count + 1) + "/5;") : (text + localAllDataTips[key2 + 4] + "1/5;"), 
					_ => text + localAllDataTips[key2 + 4] + UnityEngine.Random.Range(1, m_allImageFemaleDicCj[key2].Count + 1) + "/5;", 
				};
			}
		}
		return SetHairUpDataZhuJue(sex, text);
	}

	public string GetRandomAvatarForChildren(int sex)
	{
		string text = "dataName:亲爱的小孩;protagonist:1;npcId:0;sex:1;";
		List<List<int>> list = ((sex == 2) ? NpcSpawnConfig.globalConfDic.GirlAvatar : NpcSpawnConfig.globalConfDic.BoyAvatar).ToIntList2();
		if (list.Count != localAllDataTips.Length - 4)
		{
			Debug.LogError($"小孩形象配置异常：{sex}");
			for (int i = list.Count; i < localAllDataTips.Length - 4; i++)
			{
				list.Add(new List<int> { 0 });
			}
		}
		int num = 0;
		for (int j = 4; j < localAllDataTips.Length; j++)
		{
			num = FunTool.GetRandomItemInCollection(list[j - 4]);
			text += $"{localAllDataTips[j]}{num}/5;";
		}
		return text;
	}

	public string SetHairUpData(int sex, string avatarData)
	{
		List<string> list = null;
		list = list.GetNumList(avatarData, ';');
		int num = 1;
		int result = 1;
		Dictionary<int, ChangeHairData> dictionary = null;
		dictionary = ((sex != 1) ? Singleton<GDataManager>.Instance.dicChangeHairFeMaleData : Singleton<GDataManager>.Instance.dicChangeHairMaleData);
		int key = UnityEngine.Random.Range(1, dictionary.Count + 1);
		if (dictionary.ContainsKey(key))
		{
			num = dictionary[key].qian;
			string[] array = dictionary[key].hou.Split(';');
			int num2 = UnityEngine.Random.Range(0, array.Length);
			int.TryParse(array[num2], out result);
			result = ((result == 0) ? 1 : result);
		}
		if (sex == 1 && num == 38)
		{
			num = 1;
		}
		avatarData = "";
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Contains("FrontHair:"))
			{
				list[i] = $"FrontHair:{num}/5";
			}
			else if (list[i].Contains("BehindHair:"))
			{
				list[i] = $"BehindHair:{result}/5";
			}
			else if (list[i].Contains("Face:"))
			{
				if (sex != 1 && (list[i].Contains(":2/") || list[i].Contains(":7/") || list[i].Contains(":17/") || list[i].Contains(":20/")))
				{
					list[i] = "Face:1/5";
				}
			}
			else if (list[i].Contains("Mask:"))
			{
				list[i] = "Mask:1/5";
			}
			else if (list[i].Contains("Beard:") && (list[i].Contains(":9/") || list[i].Contains(":10/") || list[i].Contains(":11/") || list[i].Contains(":12/") || list[i].Contains(":14/")))
			{
				list[i] = "Beard:1/5";
			}
			avatarData = avatarData + list[i] + ";";
		}
		return avatarData;
	}

	public string SetHairUpDataZhuJue(int sex, string avatarData)
	{
		List<string> list = null;
		list = list.GetNumList(avatarData, ';');
		int num = 1;
		int num2 = 1;
		if (sex == 1)
		{
			int count = Singleton<GDataManager>.Instance.m_changeHairMale.Count;
			int num3 = UnityEngine.Random.Range(1, count + 1);
			int num4 = 0;
			foreach (int key in Singleton<GDataManager>.Instance.m_changeHairMale.Keys)
			{
				num4++;
				if (num4 == num3)
				{
					num = key;
					int count2 = Singleton<GDataManager>.Instance.m_changeHairMale[key].Count;
					int index = UnityEngine.Random.Range(0, count2);
					if (count2 == 0)
					{
						DeBugHelper.LogError("houHairMalehouHairMalehouHairMale11111111==" + key);
					}
					num2 = Singleton<GDataManager>.Instance.m_changeHairMale[key][index];
					break;
				}
			}
		}
		else
		{
			int count3 = Singleton<GDataManager>.Instance.m_changeHairFeMale.Count;
			int num5 = UnityEngine.Random.Range(1, count3 + 1);
			int num6 = 0;
			foreach (int key2 in Singleton<GDataManager>.Instance.m_changeHairFeMale.Keys)
			{
				num6++;
				if (num6 == num5)
				{
					num = key2;
					int count4 = Singleton<GDataManager>.Instance.m_changeHairFeMale[key2].Count;
					int index2 = UnityEngine.Random.Range(0, count4);
					if (count4 == 0)
					{
						DeBugHelper.LogError("houHairFeMalehouHairFeMalehouHairFeMale11111111==" + key2);
					}
					num2 = Singleton<GDataManager>.Instance.m_changeHairFeMale[key2][index2];
					break;
				}
			}
		}
		avatarData = "";
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Contains("FrontHair"))
			{
				list[i] = $"FrontHair:{num}/5";
			}
			else if (list[i].Contains("BehindHair"))
			{
				list[i] = $"BehindHair:{num2}/5";
			}
			else if (list[i].Contains("Beard") && (list[i].Contains("9") || list[i].Contains("10") || list[i].Contains("11") || list[i].Contains("12") || list[i].Contains("14")))
			{
				list[i] = "Beard:1/5";
			}
			avatarData = avatarData + list[i] + ";";
		}
		return avatarData;
	}

	public string GetAvatarByNpcData(NPCData data)
	{
		if (data == null)
		{
			return "";
		}
		Dictionary<int, List<string>> allMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allMaleNoShowIndexImages;
		Dictionary<int, List<string>> allFeMaleNoShowIndexImages = Singleton<GDataManager>.Instance.allFeMaleNoShowIndexImages;
		int num = ((data.age <= 13) ? 1 : data.sex);
		string text = "";
		text = text + localAllDataTips[0] + "zhujue;" + localAllDataTips[1] + "1;" + localAllDataTips[2] + "0;" + localAllDataTips[3] + num + ";";
		Dictionary<int, string[]> avatarPartDicByAgeSex = GetAvatarPartDicByAgeSex(data);
		Dictionary<int, List<string>> dictionary = ((num == 1) ? m_allImageMaleDic : m_allImageFemaleDic);
		foreach (int key in dictionary.Keys)
		{
			string text2 = localAllDataTips[key + 4];
			if (avatarPartDicByAgeSex.ContainsKey(key))
			{
				string[] array = avatarPartDicByAgeSex[key];
				int num2 = UnityEngine.Random.Range(0, array.Length);
				text = text + text2 + array[num2] + ";";
				continue;
			}
			switch (key)
			{
			case 7:
				text = text + text2 + "1/5;";
				continue;
			case 10:
			{
				if (UnityEngine.Random.Range(1, 10) != 1)
				{
					text = text + text2 + "1/5;";
					continue;
				}
				int num3 = UnityEngine.Random.Range(1, dictionary[key].Count + 1);
				text += $"{text2}{num3}/5;";
				continue;
			}
			}
			string text3 = UnityEngine.Random.Range(1, dictionary[key].Count + 1).ToString();
			if (num == 1)
			{
				if (allMaleNoShowIndexImages.ContainsKey(key + 1) && allMaleNoShowIndexImages[key + 1].Contains(text3))
				{
					text3 = "1";
				}
			}
			else if (allFeMaleNoShowIndexImages.ContainsKey(key + 11) && allFeMaleNoShowIndexImages[key + 11].Contains(text3))
			{
				text3 = "1";
			}
			text = text + text2 + text3 + "/5;";
		}
		return SetHairUpData(num, text);
	}

	private void ParseNpcAgeBody()
	{
		Dictionary<int, NpcAgeAvatarData> dicNpcAgeAvatarData = Singleton<GDataManager>.Instance.dicNpcAgeAvatarData;
		List<int> list = dicNpcAgeAvatarData.Keys.ToList();
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			int key = list[i];
			NpcAgeAvatarData npcAgeAvatarData = dicNpcAgeAvatarData[key];
			Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
			int age = npcAgeAvatarData.age;
			for (int j = 0; j < 11; j++)
			{
				CreateRoleBodyDataStyle createRoleBodyDataStyle = (CreateRoleBodyDataStyle)j;
				string text = "";
				text = createRoleBodyDataStyle switch
				{
					CreateRoleBodyDataStyle.Face => npcAgeAvatarData.Face, 
					CreateRoleBodyDataStyle.FrontHair => npcAgeAvatarData.FrontHair, 
					CreateRoleBodyDataStyle.BehindHair => npcAgeAvatarData.BehindHair, 
					CreateRoleBodyDataStyle.Eyes => npcAgeAvatarData.Eyes, 
					CreateRoleBodyDataStyle.Eyebrow => npcAgeAvatarData.Eyebrow, 
					CreateRoleBodyDataStyle.Nose => npcAgeAvatarData.Nose, 
					CreateRoleBodyDataStyle.Mouth => npcAgeAvatarData.Mouth, 
					CreateRoleBodyDataStyle.FaceDecoration => npcAgeAvatarData.FaceDecoration, 
					CreateRoleBodyDataStyle.Beard => npcAgeAvatarData.Beard, 
					CreateRoleBodyDataStyle.Clothes => npcAgeAvatarData.Clothes, 
					CreateRoleBodyDataStyle.Mask => npcAgeAvatarData.Mask, 
					_ => throw new ArgumentOutOfRangeException(), 
				};
				if (!string.IsNullOrEmpty(text))
				{
					string[] collection = text.Split(";");
					List<string> list2 = new List<string>(collection);
					list2.Remove(string.Empty);
					collection = list2.ToArray();
					dictionary.Add(j, collection);
				}
			}
			Dictionary<int, Dictionary<int, string[]>> dictionary2 = ((npcAgeAvatarData.sex == 1) ? m_allMaleNpcAgeDicMap : m_allFemaleNpcAgeDicMap);
			if (!dictionary2.ContainsKey(age))
			{
				dictionary2.Add(age, dictionary);
				continue;
			}
			Dictionary<int, string[]> dictionary3 = dictionary2[age];
			foreach (KeyValuePair<int, string[]> item in dictionary)
			{
				int key2 = item.Key;
				string[] value = item.Value;
				if (!dictionary3.ContainsKey(key2))
				{
					dictionary3.Add(key2, value);
				}
				else
				{
					dictionary3[key2].AddRange(value);
				}
			}
		}
	}

	private Dictionary<int, string[]> GetAvatarPartDicByAgeSex(NPCData data)
	{
		int age = data.age;
		Dictionary<int, Dictionary<int, string[]>> dictionary = ((data.sex == 1) ? m_allMaleNpcAgeDicMap : m_allFemaleNpcAgeDicMap);
		List<int> list = dictionary.Keys.ToList();
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			int num = list[i];
			if (age <= num)
			{
				return dictionary[num];
			}
		}
		return dictionary[list[list.Count - 1]];
	}

	public int GetAvatarValue(string avatarName, CreateRoleBodyDataStyle style)
	{
		int result = 1;
		if (string.IsNullOrEmpty(avatarName))
		{
			return result;
		}
		List<string> list = null;
		list = list.GetNumList(avatarName, ';');
		string value = (new string[11]
		{
			"Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:", "Mouth:", "FaceDecoration:", "Beard:", "Clothes:",
			"Mask:"
		})[(int)style];
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].Contains(value))
			{
				continue;
			}
			string[] array = list[i].Split(":");
			if (array.Length >= 2)
			{
				string[] array2 = array[1].Split("/");
				if (array2.Length >= 2)
				{
					int.TryParse(array2[0], out result);
				}
			}
			break;
		}
		return result;
	}

	public string ReplaceAvatar(string avatarName, string styleList, char split = ';')
	{
		if (string.IsNullOrEmpty(avatarName))
		{
			return avatarName;
		}
		List<string> list = null;
		list = list.GetNumList(avatarName, ';');
		string empty = string.Empty;
		string[] array = new string[11]
		{
			"Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:", "Mouth:", "FaceDecoration:", "Beard:", "Clothes:",
			"Mask:"
		};
		List<string> list2 = styleList.ToStringList(split);
		for (int i = 0; i < list2.Count; i++)
		{
			if (string.IsNullOrEmpty(list2[i]))
			{
				continue;
			}
			List<int> list3 = list2[i].ToIntList();
			string key = array[list3[0]];
			int num = list3[1];
			int index = list.FindIndex((string v) => v.Contains(key));
			int result = 5;
			string[] array2 = list[index].Split(":");
			if (array2.Length >= 2)
			{
				string[] array3 = array2[1].Split("/");
				if (array3.Length >= 2)
				{
					int.TryParse(array3[0], out result);
				}
			}
			result = ((result >= 0 && result <= 10) ? result : 5);
			list[index] = $"{key}{num}/{result}";
		}
		return list.Aggregate(empty, (string current, string t) => current + t + ";");
	}

	public string ReplaceAvatar(string avatarName, CreateRoleBodyDataStyle style, int value)
	{
		if (string.IsNullOrEmpty(avatarName))
		{
			return avatarName;
		}
		List<string> list = null;
		list = list.GetNumList(avatarName, ';');
		string text = string.Empty;
		string text2 = (new string[11]
		{
			"Face:", "FrontHair:", "BehindHair:", "Eyes:", "Eyebrow:", "Nose:", "Mouth:", "FaceDecoration:", "Beard:", "Clothes:",
			"Mask:"
		})[(int)style];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Contains(text2))
			{
				int result = 5;
				string[] array = list[i].Split(":");
				if (array.Length >= 2)
				{
					string[] array2 = array[1].Split("/");
					if (array2.Length >= 2)
					{
						int.TryParse(array2[0], out result);
					}
				}
				result = ((result >= 0 && result <= 10) ? result : 5);
				list[i] = $"{text2}{value}/{result}";
			}
			text = text + list[i] + ";";
		}
		return text;
	}
}

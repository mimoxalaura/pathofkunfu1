using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using GProject.Data;
using IEvent;
using Newtonsoft.Json;
using ThreadPooling;
using UnityEngine;
using UnityEngine.U2D;

public class ResManager : MonoSingleton<ResManager>
{
	[SerializeField]
	private SpriteAtlas[] m_allAvataAtlas;

	public Dictionary<int, List<float>> m_eyesAvatarMale = new Dictionary<int, List<float>>();

	public Dictionary<int, List<float>> m_eyesAvatarFeMale = new Dictionary<int, List<float>>();

	private Dictionary<int, Dictionary<string, Sprite>> m_avatarSprites = new Dictionary<int, Dictionary<string, Sprite>>();

	private List<ArchiveData> m_archiveDataList = new List<ArchiveData>();

	private string[] m_archiveDataTips = new string[12]
	{
		"id:", "avatarName:", "name:", "jingJie:", "sect:", "lichang:", "time:", "playerId:", "time1:", "comment:",
		"mod:", "sandbox:"
	};

	private string[] m_localAllDataTips = new string[12]
	{
		"Face", "FrontHair", "BehindHair", "Eyes", "Eyebrow", "Nose", "Mouth", "FaceDecoration", "Beard", "Clothes",
		"Mask", "FullLength"
	};

	public List<string> m_localArchiveData = new List<string>();

	public static bool IsSavingPlayerData = false;

	public static readonly object lockObject_savePlayerData = new object();

	public List<ArchiveData> GetArchiveList
	{
		get
		{
			return m_archiveDataList;
		}
		set
		{
			m_archiveDataList = value;
		}
	}

	public bool CanGreaterRole { get; set; }

	public int archiveDoing { get; set; }

	public int autoArchiveNum => 1;

	public int autoSavaStartID => 10001;

	public int autoSavaEndID => 10005;

	public void OnReSetGame()
	{
		HttpUtil.Instance.ClearSpriteCache();
		AssetBundleManager.DeleteAllAssetBundle();
	}

	private void Start()
	{
		Singleton<GameLocalDataManager>.Instance.CreaterLocalData("CreateRoleAvatarData").Forget();
		CanGreaterRole = false;
		LocalData().Forget();
	}

	private async UniTask LocalData()
	{
		int num = Enum.GetNames(typeof(CreateRoleBodyDataStyle)).Length;
		for (int i = 0; i < num; i++)
		{
			Sprite[] source = Resources.LoadAll<Sprite>("Texture/Avatar/" + m_localAllDataTips[i] + "/");
			m_avatarSprites[i] = source.ToDictionary((Sprite x) => x.name, (Sprite x) => x);
		}
		await this.DelayTime(0.1f);
		await LocalJsonData();
		string[] jsonByAssets = Singleton<GameLocalDataManager>.Instance.GetJsonByAssets("eyesAvatarDataMale");
		if (jsonByAssets.Length != 0)
		{
			string[] data_ = jsonByAssets[0].Split(',');
			if (jsonByAssets != null)
			{
				SetEyesAvatar(data_, 1);
			}
		}
		string[] jsonByAssets2 = Singleton<GameLocalDataManager>.Instance.GetJsonByAssets("eyesAvatarDataFeMale");
		if (jsonByAssets2.Length != 0)
		{
			string[] data_2 = jsonByAssets2[0].Split(',');
			if (jsonByAssets2 != null)
			{
				SetEyesAvatar(data_2, 2);
			}
		}
		CanGreaterRole = true;
	}

	private void SetEyesAvatar(string[] data_1, int sex)
	{
		for (int i = 0; i < data_1.Length; i++)
		{
			List<float> list = new List<float>();
			int key = 0;
			string[] array = data_1[i].Split(';');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(':');
				if (j == 0)
				{
					if (array2.Length >= 2)
					{
						key = int.Parse(array2[1]);
					}
				}
				else if (array2.Length >= 2)
				{
					list.Add(float.Parse(array2[1]));
				}
			}
			if (sex == 1)
			{
				m_eyesAvatarMale[key] = list;
			}
			else
			{
				m_eyesAvatarFeMale[key] = list;
			}
		}
	}

	public bool CanAutoSave()
	{
		if (!Singleton<GDataManager>.Instance.playerData.GuideEquipWeapon || !Singleton<GDataManager>.Instance.playerData.GuideEquipWuxue)
		{
			return false;
		}
		UIMain uI = UIManager.Instance.GetUI<UIMain>();
		if (uI == null || uI.IsInPlot())
		{
			return false;
		}
		if (BattleARPG.Instance != null)
		{
			return false;
		}
		if (GamePlaySingleton<PrisonManager>.Instance.IsExecutingPlayerDeathPenalty)
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UILoading"))
		{
			return false;
		}
		if (UIManager.Instance.HaveOpenUI("UIBattleReady"))
		{
			return false;
		}
		return true;
	}

	public bool UploadArchive(int thId = -1, int saveType = 0)
	{
		if (saveType == 0 && archiveDoing > 0)
		{
			return false;
		}
		long currentServerTime = GameManager.Instance.GetCurrentServerTime();
		GoUploadArchive(currentServerTime, thId, saveType).Forget();
		return true;
	}

	private async UniTaskVoid GoUploadArchive(long serverTime, int thId = -1, int saveType = 0)
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		lock (lockObject_savePlayerData)
		{
			IsSavingPlayerData = true;
		}
		await UniTask.SwitchToThreadPool();
		await GoUploadArchiveTask(playerData, serverTime, thId, saveType);
		lock (lockObject_savePlayerData)
		{
			IsSavingPlayerData = false;
		}
	}

	private async UniTask GoUploadArchiveTask(PlayerData playerData, long serverTime, int thId = -1, int saveType = 0)
	{
		archiveDoing++;
		try
		{
			switch (MonoSingleton<ResManager>.Instance.SavaArchiveData(playerData, serverTime, saveType, thId))
			{
			case 1:
				await UniTask.SwitchToMainThread();
				if (saveType == 0)
				{
					UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Success" : "存档成功!", 0L);
				}
				EventSystem.Fire(EventName.OnComeGetData_2, 0);
				break;
			case 2:
				await UniTask.SwitchToMainThread();
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "Can not do it" : "存档数量已达上限!", 0L);
				EventSystem.Fire(EventName.OnComeGetData_2, 1);
				break;
			case 3:
				await UniTask.SwitchToMainThread();
				UIManager.Instance.ShowGetItemAddToList(null, WordManager.Singleton.Open ? "false" : "存档失败！", 0L);
				break;
			default:
				await UniTask.SwitchToMainThread();
				Debug.LogError("存档操作码异常");
				break;
			}
		}
		finally
		{
			archiveDoing--;
		}
	}

	public int SavaArchiveData(PlayerData playerData, long serverTime, int saveType = 0, int savaID = -1)
	{
		if (saveType == 0 && savaID != -1)
		{
			return ReplaceArchive(playerData, serverTime, savaID);
		}
		ArchiveData archiveData = new ArchiveData();
		SetArchiveData(playerData, ref archiveData);
		switch (saveType)
		{
		case 0:
		{
			List<int> idList = new List<int>();
			m_archiveDataList.ForEach(delegate(ArchiveData data)
			{
				int id = data.id;
				if (id > 0 && id < 10001)
				{
					idList.Add(data.id);
				}
			});
			int num3 = ((idList.Count > 0) ? (idList.Max() + 1) : autoArchiveNum);
			if (idList.Count >= 99)
			{
				return 2;
			}
			archiveData.id = num3;
			archiveData.playerId = num3;
			break;
		}
		case 1:
		{
			for (int num2 = m_archiveDataList.Count - 1; num2 >= 0; num2--)
			{
				if (m_archiveDataList[num2].id == autoArchiveNum - 1)
				{
					m_archiveDataList.RemoveAt(num2);
				}
			}
			archiveData.id = autoArchiveNum - 1;
			archiveData.playerId = autoArchiveNum - 1;
			break;
		}
		default:
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			for (int i = autoSavaStartID; i <= autoSavaEndID; i++)
			{
				dictionary.Add(i, value: false);
			}
			for (int num = m_archiveDataList.Count - 1; num >= 0; num--)
			{
				if (m_archiveDataList[num].id == autoSavaEndID)
				{
					m_archiveDataList.RemoveAt(num);
				}
				else if (m_archiveDataList[num].id >= autoSavaStartID && m_archiveDataList[num].id < autoSavaEndID)
				{
					m_archiveDataList[num].id++;
					dictionary[m_archiveDataList[num].playerId] = true;
				}
			}
			archiveData.id = autoSavaStartID;
			foreach (int key in dictionary.Keys)
			{
				if (!dictionary[key])
				{
					archiveData.playerId = key;
					break;
				}
			}
			break;
		}
		}
		Singleton<GDataManager>.Instance.m_archiveIndex = archiveData.playerId;
		if (Singleton<GDataManager>.Instance.SavePlayerData(playerData, serverTime))
		{
			m_archiveDataList.Add(archiveData);
			SaveLocalArchivaShortData();
			return 1;
		}
		return 3;
	}

	private void SetArchiveData(PlayerData playerData, ref ArchiveData archiveData)
	{
		archiveData.avatarName = playerData.avatarArchiveData;
		archiveData.name = $"{playerData.firstName + playerData.lastName} + {playerData.gameLv}+ {Singleton<GDataManager>.Instance.m_version}";
		Dictionary<int, AttributeData> attributeDataDic = Singleton<GDataManager>.Instance.m_attributeDataDic;
		foreach (int key in attributeDataDic.Keys)
		{
			if (attributeDataDic[key].id != playerData.attribute)
			{
				continue;
			}
			try
			{
				if (WordManager.Singleton.Open)
				{
					archiveData.jingJie = attributeDataDic[key].name2;
				}
				else
				{
					archiveData.jingJie = attributeDataDic[key].name;
				}
			}
			catch
			{
			}
			break;
		}
		PartyData partyDataById = Singleton<GDataManager>.Instance.GetPartyDataById(playerData.sect);
		if (partyDataById != null)
		{
			archiveData.sect = partyDataById.name;
		}
		else if (WordManager.Singleton.Open)
		{
			archiveData.sect = "无";
		}
		else
		{
			archiveData.sect = "none";
		}
		archiveData.lichang = Singleton<PlayerDataManager>.Instance.GetLiChangTitle();
		archiveData.time = TimeTool.GetLocalTime();
		archiveData.time1 = TimeTool.GetLocalTime_1();
		archiveData.comment = string.Empty;
		archiveData.activeModList = playerData.activeModList;
		archiveData.sandbox = (playerData.isSandBoxMode ? 1 : 0);
	}

	public void SaveLocalArchivaShortData()
	{
		SetLocalArchiveData();
		Singleton<GameLocalDataManager>.Instance.SaveJsonByName(m_localArchiveData, "ArchiveDataFenDang");
	}

	private void SetLocalArchiveData()
	{
		m_localArchiveData.Clear();
		for (int i = 0; i < m_archiveDataList.Count; i++)
		{
			if (m_archiveDataList[i] == null)
			{
				Debug.LogError("SetLocalArchiveData error, null expection");
				continue;
			}
			string text = m_archiveDataTips[0] + m_archiveDataList[i].id + ";" + m_archiveDataTips[1] + m_archiveDataList[i].avatarName + ";" + m_archiveDataTips[2] + m_archiveDataList[i].name + ";" + m_archiveDataTips[3] + m_archiveDataList[i].jingJie + ";" + m_archiveDataTips[4] + m_archiveDataList[i].sect + ";" + m_archiveDataTips[5] + m_archiveDataList[i].lichang + ";";
			text = text + m_archiveDataTips[6] + m_archiveDataList[i].time + ";";
			text = text + m_archiveDataTips[8] + m_archiveDataList[i].time1 + ";";
			text = text + m_archiveDataTips[7] + m_archiveDataList[i].playerId + ";";
			text = text + m_archiveDataTips[9] + EnCodeLocalJson(m_archiveDataList[i].comment) + ";";
			text = text + m_archiveDataTips[10] + EnCodeLocalJson(JsonConvert.SerializeObject(m_archiveDataList[i].activeModList)) + ";";
			text = ((i != m_archiveDataList.Count - 1) ? (text + m_archiveDataTips[11] + m_archiveDataList[i].sandbox + ",") : (text + m_archiveDataTips[11] + m_archiveDataList[i].sandbox));
			m_localArchiveData.Add(text);
		}
	}

	private int ReplaceArchive(PlayerData playerData, long serverTime, int id)
	{
		if (m_archiveDataList == null)
		{
			return 2;
		}
		ArchiveData archiveData = null;
		for (int i = 0; i < m_archiveDataList.Count; i++)
		{
			if (m_archiveDataList[i].id == id)
			{
				archiveData = m_archiveDataList[i];
				break;
			}
		}
		if (archiveData == null)
		{
			return 2;
		}
		Singleton<GDataManager>.Instance.m_archiveIndex = archiveData.playerId;
		if (Singleton<GDataManager>.Instance.SavePlayerData(playerData, serverTime))
		{
			SetArchiveData(playerData, ref archiveData);
			SaveLocalArchivaShortData();
			return 1;
		}
		return 2;
	}

	public bool DelArchiveData(int id)
	{
		if (archiveDoing > 0)
		{
			return false;
		}
		int num = m_archiveDataList.FindIndex((ArchiveData data) => data.id == id);
		if (num == -1)
		{
			return false;
		}
		Singleton<GDataManager>.Instance.m_archiveIndex = m_archiveDataList[num].playerId;
		m_archiveDataList.RemoveAt(num);
		SaveLocalArchivaShortData();
		Singleton<GDataManager>.Instance.DeletePlayerData();
		return true;
	}

	private string[] GetPlayerDataSaveFileNameList()
	{
		return Directory.GetFiles(Util.PersistentDataPath, "*PlayerData_*.save", SearchOption.TopDirectoryOnly);
	}

	private List<int> GetPlayerDataSaveIndexList()
	{
		string[] playerDataSaveFileNameList = GetPlayerDataSaveFileNameList();
		List<int> list = new List<int>();
		if (playerDataSaveFileNameList == null || playerDataSaveFileNameList.Length == 0)
		{
			return list;
		}
		string[] array = playerDataSaveFileNameList;
		for (int i = 0; i < array.Length; i++)
		{
			List<string> list2 = Path.GetFileNameWithoutExtension(array[i]).ToStringList('_');
			if (list2.Count >= 2 && int.TryParse(list2[1], out var result))
			{
				list.Add(result);
			}
		}
		list.Sort();
		return list;
	}

	private async UniTask LocalJsonData()
	{
		await Singleton<GameLocalDataManager>.Instance.CreaterLocalData("ArchiveDataFenDang");
		string[] jsonByName = Singleton<GameLocalDataManager>.Instance.GetJsonByName("ArchiveDataFenDang");
		if (jsonByName == null || jsonByName.Length == 0)
		{
			List<int> playerDataSaveIndexList = GetPlayerDataSaveIndexList();
			if (playerDataSaveIndexList.Count != 0)
			{
				await GoHuiFuCunData(playerDataSaveIndexList);
			}
			return;
		}
		m_localArchiveData.Clear();
		m_archiveDataList.Clear();
		if (jsonByName != null && jsonByName.Length != 0)
		{
			string[] collection = jsonByName[0].Split(',');
			m_localArchiveData = new List<string>(collection);
		}
		List<string> list = new List<string>();
		for (int i = 0; i < m_localArchiveData.Count; i++)
		{
			ArchiveData archiveData = new ArchiveData();
			string[] array = m_localArchiveData[i].Split(';');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(":");
				if (array2.Length > 1)
				{
					switch (j)
					{
					case 0:
						archiveData.id = int.Parse(array2[1]);
						break;
					case 1:
						archiveData.avatarName = array2[1];
						break;
					case 2:
						archiveData.name = array2[1];
						break;
					case 3:
						archiveData.jingJie = array2[1];
						break;
					case 4:
						archiveData.sect = array2[1];
						break;
					case 5:
						archiveData.lichang = array2[1];
						break;
					case 6:
						archiveData.time = array2[1];
						break;
					case 7:
						archiveData.time1 = array2[1];
						break;
					case 8:
						archiveData.playerId = int.Parse(array2[1]);
						break;
					case 9:
						archiveData.comment = DeCodeLocalJson(array2[1]);
						break;
					case 10:
						archiveData.activeModList = JsonConvert.DeserializeObject<List<PlayerActiveModInfo>>(DeCodeLocalJson(array2[1]));
						break;
					case 11:
						archiveData.sandbox = int.Parse(array2[1]);
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(archiveData.name))
			{
				list.Add(m_localArchiveData[i]);
				m_archiveDataList.Add(archiveData);
			}
		}
		m_localArchiveData.Clear();
		m_localArchiveData = list;
		Singleton<GameLocalDataManager>.Instance.SaveJsonByName(m_localArchiveData, "ArchiveDataFenDang");
		await this.DelayTime(0.05f);
	}

	private string EnCodeLocalJson(string orig)
	{
		if (string.IsNullOrEmpty(orig))
		{
			return string.Empty;
		}
		return orig.Replace(";", "[+fenhao+]").Replace(":", "[+maohao+]").Replace(",", "[+douhao+]");
	}

	private string DeCodeLocalJson(string saveStr)
	{
		if (string.IsNullOrEmpty(saveStr))
		{
			return string.Empty;
		}
		return saveStr.Replace("[+fenhao+]", ";").Replace("[+maohao+]", ":").Replace("[+douhao+]", ",");
	}

	private async UniTask GoHuiFuCunData(List<int> indexList)
	{
		while (UIManager.Instance == null)
		{
			await UniTask.Yield();
		}
		UIManager.Instance.ShowCunDangWin(isShow: true);
		while (!Singleton<GDataManager>.Instance.LoadMustResData())
		{
			await UniTask.Yield();
		}
		await UniTask.Yield();
		PlayerData playerData = null;
		m_localArchiveData.Clear();
		ConcurrentBag<ArchiveData> m_archiveDataList_safe = new ConcurrentBag<ArchiveData>();
		int waitCount = indexList.Count;
		int numberOfThreads = Mathf.Max(Environment.ProcessorCount - 2, 4);
		ThreadPool threadPool = new ThreadPool(numberOfThreads, "ReadPlayerData");
		foreach (int index in indexList)
		{
			threadPool.EnqueueWorkItem(delegate
			{
				Singleton<GDataManager>.Instance.m_archiveIndex = index;
				playerData = Singleton<GDataManager>.Instance.GetPlayerData();
				if (playerData != null)
				{
					ArchiveData archiveData = new ArchiveData();
					SetArchiveData(playerData, ref archiveData);
					archiveData.id = index;
					archiveData.playerId = index;
					m_archiveDataList_safe.Add(archiveData);
					Debug.Log($"EnqueueWorkItem:{archiveData == null} {index} --- {archiveData}");
				}
				int num = waitCount;
				waitCount = num - 1;
			});
		}
		while (waitCount != 0)
		{
			await UniTask.Yield();
		}
		m_archiveDataList = (from d in m_archiveDataList_safe.ToArray()
			where d != null
			select d).ToList();
		m_archiveDataList.Sort(delegate(ArchiveData a, ArchiveData b)
		{
			if (a == b)
			{
				return 0;
			}
			return (a.id > b.id) ? 1 : (-1);
		});
		SaveLocalArchivaShortData();
		if (UIManager.Instance != null)
		{
			UIManager.Instance.ShowCunDangWin(isShow: false);
		}
		threadPool.ShutDown();
	}

	private async UniTask LoadByPathWai(string path, int index)
	{
		string ur = Util.DataPath + path;
		await LoadByPath(ur, index);
	}

	private async UniTask LoadByPath(string ur, int index)
	{
		if (!Directory.Exists(ur))
		{
			return;
		}
		FileInfo[] files = new DirectoryInfo(ur).GetFiles("*", SearchOption.AllDirectories);
		int temp = 0;
		for (int i = 0; i < files.Length; i++)
		{
			if (!files[i].Name.EndsWith(".meta"))
			{
				temp++;
			}
		}
		string[] fileNames = new string[temp];
		int num = 0;
		for (int j = 0; j < files.Length; j++)
		{
			if (!files[j].Name.EndsWith(".meta"))
			{
				fileNames[num] = files[j].Name;
				num++;
			}
		}
		Dictionary<string, Sprite> mySprites = new Dictionary<string, Sprite>();
		for (int k = 0; k < temp; k++)
		{
			WWW www = new WWW(ur + "/" + fileNames[k]);
			fileNames[k].Replace(".png", "");
			fileNames[k].Replace(".psd", "");
			string[] array = fileNames[k].Split('.');
			string myName_1 = "";
			if (array.Length != 0)
			{
				myName_1 = array[0];
			}
			await www;
			if (www != null && string.IsNullOrEmpty(www.error))
			{
				Texture2D texture = www.texture;
				texture.filterMode = FilterMode.Trilinear;
				texture.wrapMode = TextureWrapMode.Clamp;
				Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
				sprite.name = myName_1;
				mySprites[myName_1] = sprite;
			}
		}
		m_avatarSprites[index] = mySprites;
	}

	public GameObject GetObjByName(string prefabName)
	{
		return Resources.Load<GameObject>("Prefab/" + prefabName);
	}

	public GameObject InstantiateObjByName(Transform tran, string prefabName)
	{
		GameObject objByName = GetObjByName(prefabName);
		GameObject gameObject = null;
		if (objByName != null)
		{
			gameObject = UnityEngine.Object.Instantiate(objByName);
			gameObject.name = prefabName;
			gameObject.transform.SetParent(tran, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(value: true);
		}
		return gameObject;
	}

	public GameObject GetMonsterObjByName(string prefabName)
	{
		return Resources.Load<GameObject>("Monster/" + prefabName);
	}

	public GameObject InstantiateObjByNameAll(Transform tran, string prefabName)
	{
		GameObject allObjByName = GetAllObjByName(prefabName);
		GameObject gameObject = null;
		if (allObjByName != null)
		{
			gameObject = UnityEngine.Object.Instantiate(allObjByName);
			gameObject.name = prefabName;
			gameObject.transform.SetParent(tran, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(value: true);
		}
		return gameObject;
	}

	public GameObject GetAllObjByName(string prefabName)
	{
		return Resources.Load<GameObject>(prefabName);
	}

	public Material GetMaterialByName(string materialName)
	{
		return Resources.Load<Material>("Material/" + materialName);
	}

	public Material GetMapLightMaterial()
	{
		return Resources.Load<Material>("KKShader/AvatarScenes");
	}

	public GameObject GetAvatarTou(Transform trans, string avatarData)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(GetObjByName("MapAvatarShow"));
		gameObject.transform.SetParent(trans, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		if ((bool)gameObject.transform.FindChildByName("Canvas/CommonRoleAvatar"))
		{
			gameObject.transform.FindChildByName("Canvas/CommonRoleAvatar").GetComponent<SetRoleAvatar>().SetData(avatarData, RoleAvatarShowStrle.HeadFrame_5);
		}
		return gameObject;
	}

	public Sprite GetSpriteByName(int style, string name, bool isMin = false)
	{
		Sprite value = MonoSingleton<ModResManager>.Instance.GetAvatarUnitSprite(style, name, isMin);
		if (value != null)
		{
			if (value != null && value.texture != null)
			{
				value.texture.wrapMode = TextureWrapMode.Clamp;
			}
			return value;
		}
		if (m_avatarSprites.Count <= style)
		{
			return null;
		}
		if (isMin)
		{
			value = GetSpriteByAtlasName("Wu", name);
			if (value == null)
			{
				value = GetSpriteByAtlasName("Hair", name);
				if (value == null)
				{
					value = (name.Contains("102") ? GetSpriteByAtlasName("Hair", "102001") : (name.Contains("103") ? GetSpriteByAtlasName("Hair", "103001") : (name.Contains("202") ? GetSpriteByAtlasName("Hair", "202001") : ((!name.Contains("203")) ? GetSpriteByAtlasName("Wu", name[3..] + "001") : GetSpriteByAtlasName("Hair", "203001")))));
				}
			}
			if (value != null && value.texture != null)
			{
				value.texture.wrapMode = TextureWrapMode.Clamp;
			}
			return value;
		}
		if (m_avatarSprites[style].TryGetValue(name, out value))
		{
			if (value != null && value.texture != null)
			{
				value.texture.wrapMode = TextureWrapMode.Clamp;
			}
			return value;
		}
		value = m_avatarSprites[style].FirstOrDefault().Value;
		if (value != null && value.texture != null)
		{
			value.texture.wrapMode = TextureWrapMode.Clamp;
		}
		return value;
	}

	public Sprite GetSpriteByAtlasIndex(int style, string name)
	{
		if (m_allAvataAtlas == null || m_allAvataAtlas.Length <= style)
		{
			return null;
		}
		return m_allAvataAtlas[style].GetSprite(name);
	}

	public SpriteAtlas GetSpriteAtlasByName(string atlasName)
	{
		if (m_allAvataAtlas == null)
		{
			return null;
		}
		SpriteAtlas result = new SpriteAtlas();
		string text = atlasName + "_Atlas";
		for (int i = 0; i < m_allAvataAtlas.Length; i++)
		{
			if (m_allAvataAtlas[i].name == text)
			{
				result = m_allAvataAtlas[i];
				break;
			}
		}
		return result;
	}

	public Sprite GetSpriteByAtlasName(string atlasName, string spriteName)
	{
		SpriteAtlas spriteAtlasByName = GetSpriteAtlasByName(atlasName);
		if (spriteAtlasByName == null)
		{
			return null;
		}
		Sprite sprite = spriteAtlasByName.GetSprite(spriteName);
		if (sprite == null)
		{
			sprite = spriteAtlasByName.GetSprite("1000000");
		}
		return sprite;
	}
}

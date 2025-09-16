using System;
using System.Collections.Generic;
using GProject.Data;
using IEvent;
using Sirenix.OdinInspector;
using UnityEngine;

public class SoundManager : SerializedMonoBehaviour
{
	public enum ESGType
	{
		BGM,
		Weather,
		UI,
		Fight,
		Ambient,
		Max
	}

	public static SoundManager Instance;

	[HideInInspector]
	public GameObject _gameObject;

	private InfoSettingData infoSettingData;

	[SerializeField]
	private AudioSource bgmAudioSource;

	private string lastBGMName;

	private bool isStopBgMusic;

	private MapConfig mapConfig;

	private PlayerData playerData;

	private int[] audioCount = new int[4] { 2, 3, 8, 1 };

	private Dictionary<ESGType, SoundGroup> dicSoundGroup;

	private Dictionary<string, AudioClip> loadedAudioClip;

	private void Awake()
	{
		Instance = this;
		_gameObject = base.gameObject;
		InitSoundGroup();
		EventSystem.Bind<string>(EventName.PlaySound, PlaySoundDel);
		EventSystem.Bind<GProject.Data.WeatherType>(EventName.UpdateWeather, OnUpdateWeather);
		EventSystem.Bind(EventName.OnReSetGame, OnReSetGame);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<string>(EventName.PlaySound, PlaySoundDel);
		EventSystem.UnBind<GProject.Data.WeatherType>(EventName.UpdateWeather, OnUpdateWeather);
		EventSystem.UnBind(EventName.OnReSetGame, OnReSetGame);
		_gameObject = null;
		Instance = null;
		dicSoundGroup = null;
		loadedAudioClip = null;
	}

	private void OnReSetGame()
	{
		StopAllSound();
	}

	public void PlayBgMusicHome()
	{
		_ = Singleton<GDataManager>.Instance.dicAudioData;
		string musicName = "BGM_Title";
		PlayMusicByName(musicName, bForcePlay: true);
	}

	public void PlayBgMusicFight()
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
		if (mapConfig != null)
		{
			PlayMusicByName(mapConfig.bgmFight);
		}
		else
		{
			PlayMusicByName("BGM_Fight", bForcePlay: true);
		}
	}

	public void PlayBgMusicFightNew()
	{
		PlayMusicByName("BGM_Fight2", bForcePlay: true);
	}

	public void PlayBgMusicCommon(int mapId = 0)
	{
		if (mapId != 0)
		{
			mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(mapId);
		}
		else
		{
			playerData = Singleton<GDataManager>.Instance.playerData;
			mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
		}
		this.DelayDoSomething(0.2f, delegate
		{
			if (mapConfig != null)
			{
				PlayMusicByName(mapConfig.bgm);
			}
			else
			{
				Instance.PlayBgMusicHome();
			}
		});
	}

	public void PlayMusicByMapId(int mapId, bool isFight = false)
	{
		playerData = Singleton<GDataManager>.Instance.playerData;
		mapConfig = Singleton<GDataManager>.Instance.GetMapConfigById(playerData.mapId);
		if (mapConfig != null)
		{
			PlayMusicByName(isFight ? mapConfig.bgmFight : mapConfig.bgm);
		}
	}

	public void PlayMusicByName(string musicName, bool bForcePlay = false)
	{
		if (string.IsNullOrEmpty(musicName))
		{
			return;
		}
		if (!bForcePlay)
		{
			Dictionary<string, AudioData> dicAudioData = Singleton<GDataManager>.Instance.dicAudioData;
			if (dicAudioData == null || !dicAudioData.ContainsKey(musicName))
			{
				return;
			}
			musicName = dicAudioData[musicName].GetPath();
		}
		infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		AudioClip audioClip = Resources.Load<AudioClip>("Sound/bgMusic/" + musicName);
		if (!(audioClip == null))
		{
			bgmAudioSource.clip = audioClip;
			bgmAudioSource.loop = true;
			if (isStopBgMusic)
			{
				bgmAudioSource.volume = 0f;
			}
			else
			{
				bgmAudioSource.volume = ((infoSettingData != null) ? infoSettingData.soundVolume : 0.5f);
			}
			bgmAudioSource.Play();
		}
	}

	public void StopMusicByName(bool isStop)
	{
		isStopBgMusic = isStop;
		if ((bool)bgmAudioSource)
		{
			if (isStop)
			{
				bgmAudioSource.volume = 0f;
				bgmAudioSource.Stop();
			}
			else
			{
				infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
				bgmAudioSource.volume = ((infoSettingData != null) ? infoSettingData.soundVolume : 0.5f);
			}
		}
	}

	public void GetAudioClipAsync(AudioData data, Action<AudioClip> callback)
	{
		if (data == null)
		{
			callback?.Invoke(null);
			return;
		}
		string path = data.GetPath();
		switch ((ESGType)data.audioType)
		{
		case ESGType.Weather:
			path = "Weather/" + path;
			break;
		case ESGType.UI:
			path = "UI/" + path;
			break;
		case ESGType.Fight:
			path = "Fight/" + path;
			break;
		case ESGType.Ambient:
			path = "Ambient/" + path;
			break;
		}
		if (loadedAudioClip.TryGetValue(path, out var clip))
		{
			callback?.Invoke(clip);
			return;
		}
		ResourceRequest request = Resources.LoadAsync<AudioClip>("Sound/" + path);
		request.completed += delegate
		{
			if (request.asset != null)
			{
				clip = (AudioClip)request.asset;
				loadedAudioClip[path] = clip;
				callback?.Invoke(clip);
			}
		};
	}

	private void InitSoundGroup()
	{
		if (dicSoundGroup == null)
		{
			dicSoundGroup = new Dictionary<ESGType, SoundGroup>();
		}
		dicSoundGroup.Clear();
		loadedAudioClip = new Dictionary<string, AudioClip>();
		Transform transform = (GameObject.Find("SoundGroups") ?? new GameObject("SoundGroups")).transform;
		transform.SetParent(base.transform);
		for (int i = 0; i < 4; i++)
		{
			GameObject obj = new GameObject();
			obj.name = ((ESGType)(i + 1)/*cast due to .constrained prefix*/).ToString();
			obj.transform.SetParent(transform);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localScale = Vector3.one;
			SoundGroup soundGroup = obj.AddComponent<SoundGroup>();
			soundGroup.Init(audioCount[i], (ESGType)(i + 1));
			dicSoundGroup[(ESGType)(i + 1)] = soundGroup;
		}
	}

	[Obsolete("使用 PlaySound")]
	public void PlaySoundOnOjbect(GameObject obj, string sound)
	{
		PlaySound(sound);
	}

	private void PlaySoundDel(string sound)
	{
		PlaySound(sound);
	}

	public void PlaySound(string sound, float volume = 0.5f, bool loop = false)
	{
		if (string.IsNullOrEmpty(sound))
		{
			return;
		}
		Dictionary<string, AudioData> dicAudioData = Singleton<GDataManager>.Instance.dicAudioData;
		if (dicAudioData != null && dicAudioData.ContainsKey(sound))
		{
			infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
			AudioData audioData = dicAudioData[sound];
			ESGType audioType = (ESGType)audioData.audioType;
			if (audioType != ESGType.BGM && dicSoundGroup.ContainsKey(audioType))
			{
				dicSoundGroup[audioType].PlaySound(audioData, (infoSettingData != null) ? (infoSettingData.soundEffect * volume) : volume, loop);
			}
		}
	}

	public void SetMusicVolume()
	{
		infoSettingData = Singleton<GDataManager>.Instance.infoSettingData;
		if (bgmAudioSource != null)
		{
			bgmAudioSource.volume = infoSettingData.soundVolume;
		}
		foreach (SoundGroup value in dicSoundGroup.Values)
		{
			value.SetVolume(infoSettingData.soundEffect);
		}
	}

	public void StopAllSound()
	{
		foreach (SoundGroup value in dicSoundGroup.Values)
		{
			if (value != null)
			{
				value.Stop();
			}
		}
	}

	public void StopSoundByType(ESGType sgtype)
	{
		if (dicSoundGroup.ContainsKey(sgtype))
		{
			dicSoundGroup[sgtype].Stop();
		}
	}

	private void OnUpdateWeather(GProject.Data.WeatherType wType)
	{
		this.DelayDoSomething(1f, delegate
		{
			if (wType == MapManager.Instance.GetWeatherType())
			{
				if (dicSoundGroup.ContainsKey(ESGType.Weather))
				{
					dicSoundGroup[ESGType.Weather].Stop();
				}
				switch (wType)
				{
				case GProject.Data.WeatherType.雨天:
					PlaySound("11001", 0.5f, loop: true);
					break;
				case GProject.Data.WeatherType.雪天:
					PlaySound("11002", 0.5f, loop: true);
					break;
				case GProject.Data.WeatherType.雷雨天:
					PlaySound("11001", 0.5f, loop: true);
					this.DelayDoSomething(0.6f, delegate
					{
						if (wType == MapManager.Instance.GetWeatherType())
						{
							PlaySound("11003");
						}
					});
					break;
				}
			}
		});
	}
}

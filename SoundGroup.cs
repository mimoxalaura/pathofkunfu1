using System.Collections.Generic;
using GProject.Data;
using UnityEngine;

public class SoundGroup : MonoBehaviour
{
	private List<AudioInfo> listAudioInfo;

	private bool bInited;

	private float nowVolume;

	private SoundManager.ESGType nowEsgType;

	public bool AvoidBeingReplacedBySamePriority;

	public void Init(int audioCount, SoundManager.ESGType esgType)
	{
		if (bInited)
		{
			return;
		}
		bInited = true;
		nowEsgType = esgType;
		listAudioInfo = new List<AudioInfo>();
		if (audioCount > 0)
		{
			for (int i = 0; i < audioCount; i++)
			{
				GameObject obj = new GameObject();
				obj.name = "audioInfo_" + i;
				obj.transform.SetParent(base.transform);
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localScale = Vector3.one;
				AudioInfo item = obj.AddComponent<AudioInfo>();
				listAudioInfo.Add(item);
			}
		}
	}

	public void PlaySound(AudioData data, float volume, bool loop = false)
	{
		if (data == null)
		{
			return;
		}
		nowVolume = volume;
		AudioInfo audioInfo = null;
		bool loop2 = loop;
		foreach (AudioInfo item in listAudioInfo)
		{
			if (!item.IsPlaying)
			{
				audioInfo = item;
				break;
			}
			if (nowEsgType == SoundManager.ESGType.Ambient)
			{
				if (item.data != null)
				{
					if (!(item.data.id == data.id))
					{
						audioInfo = item;
						loop2 = data.IsLoop();
					}
					break;
				}
			}
			else if (item.Priority < data.priority)
			{
				if (audioInfo == null || item.Priority < data.priority)
				{
					audioInfo = item;
				}
			}
			else if (!AvoidBeingReplacedBySamePriority && item.Priority == data.priority && audioInfo == null)
			{
				audioInfo = item;
			}
		}
		if (!(audioInfo == null))
		{
			audioInfo.data = data;
			audioInfo.Volume = volume;
			audioInfo.Play(loop2);
		}
	}

	public void SetVolume(float volume)
	{
		nowVolume = volume;
		foreach (AudioInfo item in listAudioInfo)
		{
			item.Volume = volume;
		}
	}

	public void Stop()
	{
		foreach (AudioInfo item in listAudioInfo)
		{
			item.Stop();
		}
	}
}

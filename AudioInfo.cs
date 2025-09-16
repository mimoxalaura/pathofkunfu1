using GProject.Data;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioInfo : MonoBehaviour
{
	private float _volume;

	private AudioSource ac;

	public bool IsPlaying => ac.isPlaying;

	public int Priority
	{
		get
		{
			if (data == null)
			{
				return 0;
			}
			return data.priority;
		}
	}

	public AudioData data { get; set; }

	public float Volume
	{
		get
		{
			return _volume;
		}
		set
		{
			_volume = value;
			if (ac != null)
			{
				ac.volume = _volume;
			}
		}
	}

	private void Awake()
	{
		if (ac == null)
		{
			ac = base.gameObject.GetComponent<AudioSource>();
			ac.playOnAwake = false;
		}
	}

	public void Play(bool _loop = false)
	{
		SoundManager.Instance.GetAudioClipAsync(data, delegate(AudioClip clip)
		{
			if (!(clip == null))
			{
				ac.clip = clip;
				ac.loop = _loop;
				ac.volume = Volume;
				ac.Play();
			}
		});
	}

	public void Stop()
	{
		if (ac.isPlaying)
		{
			ac.Stop();
			ac.clip = null;
		}
	}
}

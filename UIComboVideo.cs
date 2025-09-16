using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class UIComboVideo : ViewMonoBehaviour
{
	public const long comboVideoTalkDataId = 110000010040001L;

	public static HashSet<long> comboVideoIdSet = new HashSet<long>();

	public int rtWidth = 644;

	public int rtHeight = 362;

	[SerializeField]
	[BindField("Img_ComboVideo")]
	private RawImage img_ComboVideo;

	[SerializeField]
	[BindField("Go_PlayBtn")]
	private GameObject go_PlayBtn;

	[SerializeField]
	[BindField("Txt_Playing")]
	private Text txt_Playing;

	private VideoPlayer video;

	private Button btn;

	private RenderTexture rt;

	private long videoId;

	private Dictionary<long, VideoClip> videoCacheDict = new Dictionary<long, VideoClip>();

	private ResourceRequest request;

	private void Awake()
	{
		video = img_ComboVideo.GetComponent<VideoPlayer>();
		btn = img_ComboVideo.GetComponent<Button>();
	}

	private void Start()
	{
		rt = RenderTexture.GetTemporary(rtWidth, rtHeight);
		img_ComboVideo.texture = rt;
		video.targetTexture = rt;
		btn.onClick.AddListener(delegate
		{
			if (video.isPaused)
			{
				Resume();
			}
			else if (video.isPlaying)
			{
				Pause();
			}
			else
			{
				Play(videoId);
			}
		});
	}

	private void OnDisable()
	{
		Stop();
	}

	private void Update()
	{
		if (video.isPlaying && video.time / video.length >= 0.99)
		{
			Stop();
		}
	}

	public void Clear()
	{
		if (rt != null)
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
		img_ComboVideo.texture = null;
		video.targetTexture = null;
		video.clip = null;
		foreach (KeyValuePair<long, VideoClip> item in videoCacheDict)
		{
			Resources.UnloadAsset(item.Value);
		}
		videoCacheDict.Clear();
	}

	public void Play(long id)
	{
		if (request != null)
		{
			return;
		}
		videoId = id;
		if (!videoCacheDict.TryGetValue(videoId, out var clip))
		{
			request = Resources.LoadAsync<VideoClip>($"Video/{id}");
			request.completed += delegate
			{
				clip = (VideoClip)request.asset;
				videoCacheDict.Add(videoId, clip);
				request = null;
				Play(videoId);
			};
		}
		else
		{
			txt_Playing.gameObject.SetActive(value: true);
			go_PlayBtn.SetActive(value: false);
			video.Stop();
			video.clip = clip;
			video.Play();
		}
	}

	private void Pause()
	{
		if (video.isPlaying)
		{
			txt_Playing.gameObject.SetActive(value: false);
			go_PlayBtn.SetActive(value: true);
			video.Pause();
		}
	}

	private void Resume()
	{
		if (video.isPaused)
		{
			txt_Playing.gameObject.SetActive(value: true);
			go_PlayBtn.SetActive(value: false);
			video.Play();
		}
	}

	private void Stop()
	{
		if (video.isPlaying)
		{
			txt_Playing.gameObject.SetActive(value: false);
			go_PlayBtn.SetActive(value: true);
			video.Stop();
		}
	}
}

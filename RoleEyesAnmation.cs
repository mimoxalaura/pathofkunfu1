using System.Collections;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class RoleEyesAnmation : MonoBehaviour
{
	[Header("播放方式(循环、单次)")]
	public bool m_loop = true;

	[Header("间隔多少秒播放动画")]
	public float m_frame_time = 2f;

	[Header("动画播放的帧数")]
	public float m_palyer_time = 0.3f;

	[Header("sprite数组")]
	private Sprite[] m_sprite_arr = new Sprite[4];

	[Header("眼睛显示组件")]
	public Image m_showImage;

	[Header("嘴巴显示组件")]
	public Image m_mouthImage;

	private float m_waittim;

	private float m_frameim;

	private int m_mySex = 1;

	private bool m_palyAnmation = true;

	private string xiaoHaiDEyesSpriteName = "xiaohaiDieEye";

	private string xiaoHaiDMouthSpriteName = "xiaohaiDieMouth";

	private void OnValidate()
	{
		m_waittim = m_palyer_time;
		m_frameim = m_frame_time;
	}

	private void Awake()
	{
		m_waittim = m_palyer_time;
		m_frameim = m_frame_time;
		EventSystem.Bind<Sprite[], int, CommonAvatar>(EventName.OnCreateRoleEyesData, OnAvatarDataChange);
	}

	public void CloseEyesAnmation(int dieStyle = -1)
	{
		m_loop = false;
		m_palyAnmation = false;
		StopCoroutine("DoAnmationLoop");
		if (dieStyle == 2)
		{
			Singleton<GDataManager>.Instance.LoadAvatarSiwangPath(null, xiaoHaiDEyesSpriteName, delegate(Sprite sprite)
			{
				if (!(sprite == null) && !(m_showImage == null))
				{
					m_showImage.sprite = sprite;
				}
			});
			Singleton<GDataManager>.Instance.LoadAvatarSiwangPath(null, xiaoHaiDMouthSpriteName, delegate(Sprite sprite)
			{
				if (!(sprite == null) && !(m_mouthImage == null))
				{
					m_mouthImage.sprite = sprite;
				}
			});
		}
		else
		{
			m_showImage.sprite = m_sprite_arr[3];
		}
		m_showImage.SetNativeSize();
	}

	private void OnEnable()
	{
		if (m_loop)
		{
			StopCoroutine("DoAnmationLoop");
			StartCoroutine("DoAnmationLoop");
		}
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<Sprite[], int, CommonAvatar>(EventName.OnCreateRoleEyesData, OnAvatarDataChange);
	}

	public void SetAvataSex(int sex)
	{
		m_mySex = sex;
	}

	public void InitData(Sprite[] sprites)
	{
		AvatarChange(sprites);
	}

	private void OnAvatarDataChange(Sprite[] sprites, int sex, CommonAvatar commonAvatar)
	{
		if (!(commonAvatar != base.transform.GetComponent<CommonAvatar>()) && m_mySex == sex)
		{
			AvatarChange(sprites);
		}
	}

	private void AvatarChange(Sprite[] sprites)
	{
		StopCoroutine("DoAnmationLoop");
		m_showImage.sprite = m_sprite_arr[0];
		m_sprite_arr = sprites;
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine("DoAnmationLoop");
		}
	}

	private IEnumerator DoAnmationLoop()
	{
		while (m_palyAnmation)
		{
			for (int k = 0; k < m_sprite_arr.Length; k++)
			{
				m_showImage.sprite = m_sprite_arr[k];
				m_showImage.SetNativeSize();
				yield return new WaitForSeconds(m_waittim);
			}
			m_showImage.sprite = m_sprite_arr[0];
			m_showImage.SetNativeSize();
			yield return new WaitForSeconds(m_frameim);
		}
	}
}

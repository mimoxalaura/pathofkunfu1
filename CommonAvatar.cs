using System.Collections.Generic;
using IEvent;
using UnityEngine;
using UnityEngine.UI;

public class CommonAvatar : ViewMonoBehaviour
{
	[SerializeField]
	private Image m_behindHair_1_Image;

	[SerializeField]
	private Image m_behindHair_2_Image;

	[SerializeField]
	private Image m_face_Image;

	[SerializeField]
	private Image m_eyebrow_Image;

	[SerializeField]
	private Image m_eye_Image;

	[SerializeField]
	private Image m_nose_Image;

	[SerializeField]
	private Image m_mouth_Image;

	[SerializeField]
	private Image m_frontHair_Image;

	[SerializeField]
	private Image m_beard_Image;

	[SerializeField]
	private Image m_faceDecoration_Image;

	[SerializeField]
	private Image m_mask_Image;

	[SerializeField]
	private Image m_body_Image;

	[SerializeField]
	private Image m_body_Image_1;

	[SerializeField]
	private AvatarAnamtion m_avatarAnamtion;

	[SerializeField]
	private Transform m_eyesTran;

	[SerializeField]
	private GameObject go_jointRoot;

	[SerializeField]
	private GameObject go_fullLengthRoot;

	[SerializeField]
	private Image img_fullLength;

	[SerializeField]
	private Image img_fullLengthIcon;

	private int m_fineTuningConstNum = 5;

	private string m_nowEyesName = "";

	private Vector3[] posList = new Vector3[12];

	private bool m_canChangeAvatar;

	private int m_mySex = 1;

	private bool isIcon;

	private bool fullLengthState;

	private bool canFullLength;

	public static int GetTouchSexByAvatarData(int touchId)
	{
		if (!Singleton<GDataManager>.Instance.dicTouchData_orignal.TryGetValue(touchId, out var value))
		{
			return 0;
		}
		if (string.IsNullOrEmpty(value.avatarData))
		{
			return 0;
		}
		List<string> list = value.avatarData.ToStringList(';');
		if (list.Count < 4)
		{
			return 0;
		}
		return list[3].ToIntList(':')[1];
	}

	private void Awake()
	{
		EventSystem.Bind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataChange);
	}

	private void OnDestroy()
	{
		EventSystem.UnBind<CommonAvatarData>(EventName.OnAvatarDataChange, OnAvatarDataChange);
	}

	private void OnEnable()
	{
		bool isFull = Singleton<GDataManager>.Instance.playerData == null || Singleton<GDataManager>.Instance.playerData.fullLengthShowState;
		OnAvatarModeSwitch(isFull);
		EventSystem.Bind<bool>(EventName.OnAvatarModeSwitch, OnAvatarModeSwitch);
	}

	private void OnDisable()
	{
		EventSystem.UnBind<bool>(EventName.OnAvatarModeSwitch, OnAvatarModeSwitch);
	}

	private void OnAvatarModeSwitch(bool isFull)
	{
		SetFullLengthState(canFullLength && isFull);
	}

	public void SetFullLengthState(bool state)
	{
		fullLengthState = state;
		go_jointRoot.SetActive(!state);
		go_fullLengthRoot.SetActive(state);
		img_fullLength.gameObject.SetActive(!isIcon);
		img_fullLengthIcon.gameObject.SetActive(isIcon);
	}

	public bool GetFullLengthState()
	{
		return fullLengthState;
	}

	public void SetAvatarData(AvatarSavaJsonData data, bool isMin = false, bool isIcon = false)
	{
		this.isIcon = isIcon;
		UpDataPos();
		m_mySex = data.m_sex;
		int result = 0;
		canFullLength = false;
		for (int i = 0; i < data.m_avatarData.Count; i++)
		{
			CommonAvatarData commonAvatarData = new CommonAvatarData();
			commonAvatarData.m_sex = data.m_sex;
			commonAvatarData.m_bodyIndex = data.m_avatarData[i].m_style;
			commonAvatarData.m_fineTuningNum = data.m_avatarData[i].m_offset;
			int.TryParse(data.m_avatarData[i].m_imageName, out result);
			if (m_mySex == 1)
			{
				commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(data.m_avatarData[i].m_style, result);
			}
			else
			{
				commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(data.m_avatarData[i].m_style, result);
			}
			if (i == 11)
			{
				canFullLength = result > 0 && MonoSingleton<ModResManager>.Instance.IsFulllengthAvatarExist(m_mySex, result);
				if (!canFullLength)
				{
					continue;
				}
			}
			ChangeAvatarData(commonAvatarData, isMin);
		}
		bool flag = Singleton<GDataManager>.Instance.playerData == null || Singleton<GDataManager>.Instance.playerData.fullLengthShowState;
		SetFullLengthState(canFullLength && flag);
	}

	public void SetAvatarAnmation(bool active = true)
	{
		m_body_Image.gameObject.SetActive(!active);
		m_body_Image_1.gameObject.SetActive(active);
		m_avatarAnamtion.enabled = active;
	}

	public void YinCBody(bool can)
	{
		m_body_Image.gameObject.SetActive(can);
		m_body_Image_1.gameObject.SetActive(can);
	}

	public void CanChangeAvatar(bool can)
	{
		m_canChangeAvatar = can;
	}

	public void SetAvataSex(int sex)
	{
		m_mySex = sex;
		UpDataPos();
	}

	private void OnAvatarDataChange(CommonAvatarData data)
	{
		if (m_canChangeAvatar && m_mySex == data.m_sex)
		{
			bool flag = data.m_bodyIndex == 11;
			canFullLength = flag && data.m_imageIndex > 0;
			SetFullLengthState(canFullLength);
			if (!flag || data.m_imageIndex > 0)
			{
				ChangeAvatarData(data);
			}
		}
	}

	private void UpDataPos()
	{
		if (m_mySex == 1)
		{
			for (int i = 0; i < 12; i++)
			{
				posList[i] = new Vector3(0f, 0f, 0f);
			}
			posList[1] = new Vector3(-4.9f, 0.1f, 0f);
			posList[2] = new Vector3(0f, -0.2f, 0f);
			posList[4] = new Vector3(0f, -132f, 0f);
			posList[10] = new Vector3(200f, 50f, 0f);
			posList[11] = new Vector3(200f, 50f, 0f);
		}
		else
		{
			for (int j = 0; j < 12; j++)
			{
				posList[j] = new Vector3(0f, 0f, 0f);
			}
			posList[10] = new Vector3(-105f, 0f, 0f);
			posList[11] = new Vector3(-105f, 0f, 0f);
		}
	}

	public void ChangeAvatarData(CommonAvatarData data, bool isMin = false)
	{
		float num = (isMin ? 10f : 1f);
		int bodyIndex = data.m_bodyIndex;
		float num2 = 0f;
		switch (bodyIndex)
		{
		case 0:
			m_face_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_face_Image.SetNativeSize();
			SetSpritePos(m_face_Image, data.m_imageName);
			m_face_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 4:
			m_eyebrow_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_eyebrow_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_eyebrow_Image.SetNativeSize();
			SetSpritePos(m_eyebrow_Image, data.m_imageName);
			m_eyebrow_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 5:
			m_nose_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_nose_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_nose_Image.SetNativeSize();
			SetSpritePos(m_nose_Image, data.m_imageName);
			m_nose_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 6:
			m_mouth_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_mouth_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_mouth_Image.SetNativeSize();
			SetSpritePos(m_mouth_Image, data.m_imageName);
			m_mouth_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 1:
			m_frontHair_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName);
			m_frontHair_Image.SetNativeSize();
			SetSpritePos(m_frontHair_Image, data.m_imageName);
			break;
		case 8:
			m_beard_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_beard_Image.SetNativeSize();
			SetSpritePos(m_beard_Image, data.m_imageName);
			m_beard_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 3:
			if (m_nowEyesName != data.m_imageName)
			{
				Sprite[] array = new Sprite[4]
				{
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_1", isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_2", isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_3", isMin)
				};
				EventSystem.Fire(EventName.OnCreateRoleEyesData, array, m_mySex, this);
				m_nowEyesName = data.m_imageName;
				if (m_eye_Image.sprite == null)
				{
					m_eye_Image.sprite = array[0];
				}
				num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
				m_eye_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			}
			else
			{
				num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
				m_eye_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			}
			m_eye_Image.SetNativeSize();
			SetSpritePos(m_eye_Image, data.m_imageName);
			m_eye_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 2:
		{
			Sprite spriteByName = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName);
			m_behindHair_1_Image.sprite = spriteByName;
			m_behindHair_1_Image.SetNativeSize();
			m_behindHair_2_Image.gameObject.SetActive(value: false);
			SetSpritePos(m_behindHair_1_Image, data.m_imageName);
			break;
		}
		case 7:
			m_faceDecoration_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_faceDecoration_Image.SetNativeSize();
			SetSpritePos(m_faceDecoration_Image, data.m_imageName);
			m_faceDecoration_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 10:
			m_mask_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_mask_Image.SetNativeSize();
			SetSpritePos(m_mask_Image, data.m_imageName);
			m_mask_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 9:
			m_body_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName);
			m_body_Image.SetNativeSize();
			m_body_Image_1.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName);
			m_body_Image_1.SetNativeSize();
			SetSpritePos(m_body_Image_1, data.m_imageName);
			SetSpritePos(m_body_Image, data.m_imageName);
			break;
		case 11:
			img_fullLength.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName);
			img_fullLengthIcon.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.GetFullLengthIconName());
			img_fullLength.SetNativeSize();
			break;
		}
	}

	private void ChangeEyesData(int sex, int index)
	{
	}

	private void SetSpritePos(Image image, string imageName)
	{
		if (!(image == null) && !(image.sprite == null))
		{
			AvatarPosData avatarPosDataByKey = Singleton<GDataManager>.Instance.GetAvatarPosDataByKey(imageName);
			if (avatarPosDataByKey != null && (imageName.Contains("110") || imageName.Contains("210")))
			{
				image.transform.localPosition = new Vector3(avatarPosDataByKey.x, avatarPosDataByKey.y, 0f);
			}
			else
			{
				image.transform.localPosition = ((avatarPosDataByKey != null) ? new Vector3(avatarPosDataByKey.x, avatarPosDataByKey.y, 0f) : Vector3.zero);
			}
		}
	}

	private void SetbehindHairMove(CommonAvatarData data)
	{
	}

	private void SetFrontHairMove(CommonAvatarData data)
	{
	}
}

using UnityEngine;
using UnityEngine.UI;

public class BattleAvatarManager : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("FightMale/BehindHair_1_Image")]
	private Image m_behindHair_1_Image;

	[SerializeField]
	[BindField("FightMale/Face_Image")]
	private Image m_face_Image;

	[SerializeField]
	[BindField("FightMale/Eyebrow_Image")]
	private Image m_eyebrow_Image;

	[SerializeField]
	[BindField("FightMale/Eyes_Image")]
	private Image m_eye_Image;

	[SerializeField]
	[BindField("FightMale/Nose_Image")]
	private Image m_nose_Image;

	[SerializeField]
	[BindField("FightMale/Mouth_Image")]
	private Image m_mouth_Image;

	[SerializeField]
	[BindField("FightMale/FrontHair_Image")]
	private Image m_frontHair_Image;

	private Image m_mask_Image;

	[SerializeField]
	private Image m_beard_Image;

	[SerializeField]
	private Image m_faceDecoration_Image;

	private int m_fineTuningConstNum = 5;

	private string m_nowEyesName = "";

	private int m_mySex = 1;

	public void SetAvatar(string avatarData = "")
	{
		AvatarSavaJsonData data = new AvatarSavaJsonData();
		if (string.IsNullOrEmpty(avatarData))
		{
			data = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(Singleton<GDataManager>.Instance.playerData.avatarData);
		}
		SetAvatarData(data);
	}

	public void SetAvatarData(AvatarSavaJsonData data, float maskPosX = 0f, float maskPosY = 0f, bool isMin = false)
	{
		if (m_mask_Image == null)
		{
			GameObject gameObject = Object.Instantiate(MonoSingleton<ResManager>.Instance.GetObjByName("Mask"));
			gameObject.transform.SetParent(m_faceDecoration_Image.transform.parent.transform.parent, worldPositionStays: false);
			gameObject.transform.localPosition = new Vector3(maskPosX, maskPosY, 0f);
			gameObject.transform.localScale = Vector3.one;
			if ((bool)gameObject.transform.FindChildByName("GameObject/Mask_Image"))
			{
				m_mask_Image = gameObject.transform.FindChildByName("GameObject/Mask_Image").GetComponent<Image>();
			}
		}
		m_mySex = data.m_sex;
		int result = 0;
		for (int i = 0; i < data.m_avatarData.Count; i++)
		{
			CommonAvatarData commonAvatarData = new CommonAvatarData();
			commonAvatarData.m_sex = data.m_sex;
			commonAvatarData.m_bodyIndex = data.m_avatarData[i].m_style;
			commonAvatarData.m_fineTuningNum = data.m_avatarData[i].m_offset;
			int.TryParse(data.m_avatarData[i].m_imageName, out result);
			if (m_mySex == 1)
			{
				commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(data.m_avatarData[i].m_style, result, isShowKc: false, isBattle: true);
			}
			else
			{
				commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(data.m_avatarData[i].m_style, result, isShowKc: false, isBattle: true);
			}
			ChangeAvatarData(commonAvatarData, isMin);
		}
	}

	private void ChangeAvatarData(CommonAvatarData data, bool isMin = false)
	{
		float num = (isMin ? 10f : 1f);
		int bodyIndex = data.m_bodyIndex;
		float num2 = 0f;
		switch (bodyIndex)
		{
		case 0:
			m_face_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_face_Image.SetNativeSize();
			m_face_Image.transform.localScale = new Vector3(num, num, num);
			SetSpritePos(m_face_Image, data.m_imageName);
			break;
		case 4:
			m_eyebrow_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_eyebrow_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_eyebrow_Image.SetNativeSize();
			m_eyebrow_Image.transform.localScale = new Vector3(num, num, num);
			SetSpritePos(m_eyebrow_Image, data.m_imageName);
			break;
		case 5:
			m_nose_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_nose_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_nose_Image.SetNativeSize();
			m_nose_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 6:
			m_mouth_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			num2 = (float)(data.m_fineTuningNum - m_fineTuningConstNum) * Singleton<CreateRoleDataManager>.Instance.GetAddVectorNum;
			m_mouth_Image.transform.localPosition = new Vector3(0f, num2, 0f);
			m_mouth_Image.SetNativeSize();
			m_mouth_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 8:
			m_beard_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_beard_Image.SetNativeSize();
			m_beard_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 3:
			m_eye_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_eye_Image.SetNativeSize();
			m_eye_Image.transform.localScale = new Vector3(num, num, num);
			if (base.transform.GetComponent<BattleEyesAnmation>() != null)
			{
				Sprite[] sprites = new Sprite[4]
				{
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_1", isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_2", isMin),
					MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName + "_3", isMin)
				};
				base.transform.GetComponent<BattleEyesAnmation>().InitData(sprites);
				base.transform.GetComponent<BattleEyesAnmation>().ShowAnmation(show: true);
			}
			break;
		case 7:
			m_faceDecoration_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_faceDecoration_Image.SetNativeSize();
			m_faceDecoration_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 10:
			m_mask_Image.sprite = MonoSingleton<ResManager>.Instance.GetSpriteByName(bodyIndex, data.m_imageName, isMin);
			m_mask_Image.SetNativeSize();
			m_mask_Image.transform.localScale = new Vector3(num, num, num);
			break;
		case 1:
		case 2:
		case 9:
			break;
		}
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
}

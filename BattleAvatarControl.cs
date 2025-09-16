using System.Collections.Generic;
using ActionFrame.Runtime;
using Spine;
using Spine.Unity;
using UnityEngine;

public class BattleAvatarControl : ViewMonoBehaviour
{
	[SerializeField]
	private GameObject m_fightMale;

	public SkeletonAnimation m_spine;

	public SkeletonAnimation m_spine_qianHairZhen;

	public SkeletonAnimation m_spine_qianHairZhuan;

	public SkeletonAnimation m_spine_qianHairHou;

	private string m_anmationName = "";

	public BattleAvatarManager m_avatarManager;

	[Header("动画播放的帧数")]
	public string m_anmation_name = "110100101";

	private Skeleton m_skeleton;

	private SkeletonData m_skeletonData;

	private string m_myClothsName = "yifu/lanbaiyifu";

	private List<string> m_myHairName = new List<string>();

	[SerializeField]
	private string newClothsName;

	[SerializeField]
	private string newWeaponName;

	private string m_qianHairName = "";

	private string m_houHairName = "";

	private string m_nowHair = "";

	private string m_avatarData = "";

	private int m_sex = 1;

	private string m_clothsName = "yifu/110006";

	private bool[] m_hairChangeOver = new bool[2];

	private bool m_isGuanTou;

	private string m_mianjuSpineName = string.Empty;

	private string m_huxuName = string.Empty;

	private void OnValidate()
	{
		m_anmationName = m_anmation_name;
	}

	private void Awake()
	{
		m_anmationName = m_anmation_name;
	}

	public void SetAvatarData(string avatar)
	{
		m_avatarData = avatar;
	}

	public void SetSkinName(string skinName)
	{
		newClothsName = skinName;
	}

	public void SetWeaponName(string weaponName)
	{
		newWeaponName = weaponName;
	}

	private void Start()
	{
		AvatarSavaJsonData avatarSavaJsonData = null;
		if (string.IsNullOrEmpty(m_avatarData))
		{
			if (Singleton<GDataManager>.Instance.playerData != null)
			{
				avatarSavaJsonData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(Singleton<GDataManager>.Instance.playerData.avatarData, isCj: false, isBattle: true);
			}
		}
		else
		{
			avatarSavaJsonData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(m_avatarData, isCj: false, isBattle: true);
		}
		if (avatarSavaJsonData == null)
		{
			Debug.LogError("avatar数据错误!=");
			return;
		}
		m_sex = avatarSavaJsonData.m_sex;
		if (m_sex == 1)
		{
			m_clothsName = "yifu/110006";
			m_avatarManager.SetAvatarData(avatarSavaJsonData, 0f, 0f, isMin: true);
			Dictionary<int, BattleHuXuData> dicBattleHuXuData = Singleton<GDataManager>.Instance.dicBattleHuXuData;
			foreach (CreateRoleAvatarData avatarDatum in avatarSavaJsonData.m_avatarData)
			{
				if (avatarDatum.m_style == 0)
				{
					foreach (KeyValuePair<int, BattleHuXuData> item in dicBattleHuXuData)
					{
						if (!string.IsNullOrEmpty(item.Value.name) && ((List<int>)null).GetNumList(item.Value.name, ';', hasZero: false).Contains(int.Parse(avatarDatum.m_imageName) - 500))
						{
							m_huxuName = item.Value.spieName;
							break;
						}
					}
				}
				if (avatarDatum.m_style == 10)
				{
					int num = int.Parse(avatarDatum.m_imageName);
					if (num > 1)
					{
						m_mianjuSpineName = $"mianju/{111000 + num}";
					}
				}
			}
		}
		else
		{
			m_clothsName = "yifu/210001";
			m_avatarManager.SetAvatarData(avatarSavaJsonData, -40f, -60f, isMin: true);
		}
		int result = 0;
		for (int i = 0; i < avatarSavaJsonData.m_avatarData.Count; i++)
		{
			if (avatarSavaJsonData.m_avatarData[i].m_style == 1)
			{
				int.TryParse(avatarSavaJsonData.m_avatarData[i].m_imageName, out result);
				if (m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaJsonData.m_avatarData[i].m_style, result);
				}
				else
				{
					m_qianHairName = "toufa/qianfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaJsonData.m_avatarData[i].m_style, result);
				}
			}
			else if (avatarSavaJsonData.m_avatarData[i].m_style == 2)
			{
				int.TryParse(avatarSavaJsonData.m_avatarData[i].m_imageName, out result);
				if (m_sex == 1)
				{
					m_houHairName = "toufa/houfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaJsonData.m_avatarData[i].m_style, result);
				}
				else
				{
					m_houHairName = "toufa/houfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaJsonData.m_avatarData[i].m_style, result);
				}
			}
		}
		if (m_houHairName == "toufa/houfa/103011" && m_qianHairName == "toufa/qianfa/102033")
		{
			m_isGuanTou = true;
		}
		m_skeleton = m_spine.skeleton;
		m_skeletonData = m_skeleton.Data;
		if (!m_isGuanTou)
		{
			Skeleton skeleton = m_spine_qianHairZhen.skeleton;
			SkeletonData data = skeleton.Data;
			Skin skin = new Skin(m_qianHairName);
			if (data.FindSkin(m_qianHairName) != null)
			{
				skin.AddSkin(data.FindSkin(m_qianHairName));
			}
			else
			{
				if (avatarSavaJsonData.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "toufa/qianfa/202002";
				}
				skin.AddSkin(data.FindSkin(m_qianHairName));
			}
			skeleton.SetSkin(skin);
			Skeleton skeleton2 = m_spine_qianHairZhuan.skeleton;
			SkeletonData data2 = skeleton2.Data;
			Skin skin2 = new Skin(m_qianHairName);
			if (data2.FindSkin(m_qianHairName) != null)
			{
				skin2.AddSkin(data2.FindSkin(m_qianHairName));
			}
			else
			{
				if (avatarSavaJsonData.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "toufa/qianfa/202002";
				}
				skin2.AddSkin(data2.FindSkin(m_qianHairName));
			}
			skeleton2.SetSkin(skin2);
			Skeleton skeleton3 = m_spine_qianHairHou.skeleton;
			SkeletonData data3 = skeleton3.Data;
			Skin skin3 = new Skin(m_qianHairName);
			if (data3.FindSkin(m_qianHairName) != null)
			{
				skin3.AddSkin(data3.FindSkin(m_qianHairName));
			}
			else
			{
				if (avatarSavaJsonData.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "202002";
				}
				skin3.AddSkin(data3.FindSkin(m_qianHairName));
			}
			skeleton3.SetSkin(skin3);
			if (m_skeletonData.FindSkin(m_houHairName) == null)
			{
				if (avatarSavaJsonData.m_sex == 1)
				{
					m_houHairName = "toufa/houfa/103001";
				}
				else
				{
					m_houHairName = "toufa/houfa/203001";
				}
			}
			m_skeletonData.FindSkin(m_houHairName + "_B");
		}
		newClothsName = "";
		for (int j = 0; j < avatarSavaJsonData.m_avatarData.Count; j++)
		{
			CommonAvatarData commonAvatarData = new CommonAvatarData();
			commonAvatarData.m_bodyIndex = avatarSavaJsonData.m_avatarData[j].m_style;
			_ = commonAvatarData.m_bodyIndex;
			commonAvatarData.m_sex = avatarSavaJsonData.m_sex;
			int.TryParse(avatarSavaJsonData.m_avatarData[j].m_imageName, out result);
			if (avatarSavaJsonData.m_avatarData[j].m_style == 9)
			{
				if (avatarSavaJsonData.m_sex == 1)
				{
					commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaJsonData.m_avatarData[j].m_style, result);
				}
				else
				{
					commonAvatarData.m_imageName = Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaJsonData.m_avatarData[j].m_style, result);
				}
				newClothsName = "yifu/" + commonAvatarData.m_imageName;
				break;
			}
		}
		if (string.IsNullOrEmpty(newClothsName))
		{
			newClothsName = m_skeleton.Skin.Name;
		}
		m_myClothsName = newClothsName;
		_ = m_spine.GetComponent<ESkeletonAnimation>().IsPlayer;
		RemoveQianSkin();
		m_spine.state.Event += AnimationEvents;
		if (m_sex == 1)
		{
			m_spine_qianHairZhen.transform.localPosition = new Vector3(800f, -128f, 0f);
			m_spine_qianHairZhuan.transform.localPosition = new Vector3(800f, 128f, 0f);
			m_spine_qianHairHou.transform.localPosition = new Vector3(800f, 128f, 0f);
			m_spine_qianHairHou.transform.localRotation = Quaternion.Euler(180f, -180f, 90f);
			m_spine_qianHairHou.transform.localRotation = Quaternion.Euler(180f, -180f, 90f);
		}
		else
		{
			m_spine_qianHairZhen.transform.localPosition = new Vector3(850f, -100f, 0f);
			m_spine_qianHairZhuan.transform.localPosition = new Vector3(850f, -100f, 0f);
			m_spine_qianHairHou.transform.localPosition = new Vector3(850f, 0f, 0f);
			m_spine_qianHairHou.transform.localRotation = Quaternion.Euler(180f, -180f, 90f);
			m_spine_qianHairHou.transform.localRotation = Quaternion.Euler(180f, -180f, 90f);
		}
	}

	private void SetQianSkin()
	{
		if (m_hairChangeOver[0])
		{
			return;
		}
		m_hairChangeOver[0] = true;
		m_hairChangeOver[1] = false;
		m_myHairName.Clear();
		Skin skin = new Skin("yifu/lanbaiyifu");
		if (!m_isGuanTou)
		{
			m_myHairName.Add(m_houHairName);
		}
		for (int i = 0; i < m_myHairName.Count; i++)
		{
			if (m_skeletonData.FindSkin(m_myHairName[i]) != null)
			{
				skin.AddSkin(m_skeletonData.FindSkin(m_myHairName[i]));
			}
		}
		if (m_skeletonData.FindSkin(m_myClothsName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_myClothsName));
		}
		else
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_clothsName));
		}
		if (!string.IsNullOrEmpty(m_mianjuSpineName) && m_skeletonData.FindSkin(m_mianjuSpineName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_mianjuSpineName));
		}
		if (!string.IsNullOrEmpty(m_huxuName))
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_huxuName));
		}
		if (!string.IsNullOrEmpty(newWeaponName))
		{
			Skin skin2 = m_skeletonData.FindSkin(newWeaponName);
			if (skin2 != null)
			{
				skin.AddSkin(skin2);
			}
		}
		m_skeleton.SetSkin(skin);
		m_skeleton.SetSlotsToSetupPose();
	}

	private void RemoveQianSkin()
	{
		if (m_hairChangeOver[1])
		{
			return;
		}
		m_hairChangeOver[0] = false;
		m_hairChangeOver[1] = true;
		m_myHairName.Clear();
		Skin skin = new Skin("yifu/lanbaiyifu");
		if (!m_isGuanTou)
		{
			m_myHairName.Add(m_houHairName);
		}
		for (int i = 0; i < m_myHairName.Count; i++)
		{
			if (m_skeletonData.FindSkin(m_myHairName[i]) != null)
			{
				skin.AddSkin(m_skeletonData.FindSkin(m_myHairName[i]));
			}
		}
		if (m_skeletonData.FindSkin(m_myClothsName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_myClothsName));
		}
		else
		{
			Skin skin2 = m_skeletonData.FindSkin(m_clothsName);
			if (skin2 != null)
			{
				skin.AddSkin(skin2);
			}
		}
		if (!string.IsNullOrEmpty(m_mianjuSpineName) && m_skeletonData.FindSkin(m_mianjuSpineName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_mianjuSpineName));
		}
		if (!string.IsNullOrEmpty(m_huxuName))
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_huxuName));
		}
		if (!string.IsNullOrEmpty(newWeaponName))
		{
			Skin skin3 = m_skeletonData.FindSkin(newWeaponName);
			if (skin3 != null)
			{
				skin.AddSkin(skin3);
			}
		}
		m_spine.state.ClearListenerNotifications();
		m_skeleton.SetSkin(skin);
		m_skeleton.SetSlotsToSetupPose();
	}

	public void ChangeCloth(string ClothName)
	{
	}

	private void AnimationEvents(TrackEntry trackEntry, Spine.Event Myevent)
	{
		if (Myevent.Data.Name.Contains("zhengmian"))
		{
			m_fightMale.SetActive(value: true);
			RemoveQianSkin();
			if (m_isGuanTou)
			{
				m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
				return;
			}
			if (Myevent.Data.Name.Contains("zhengmian_zuo"))
			{
				m_spine_qianHairZhen.transform.localScale = new Vector3(-2000f, 2000f, 2000f);
				m_fightMale.transform.localScale = new Vector3(-2f, 2f, 2f);
				if (m_sex == 1)
				{
					m_spine_qianHairZhen.transform.localPosition = new Vector3(800f, 128f, 0f);
					m_fightMale.transform.localPosition = new Vector3(-685f, 88f, 0f);
				}
				else
				{
					m_spine_qianHairZhen.transform.localPosition = new Vector3(850f, 100f, 0f);
					m_fightMale.transform.localPosition = new Vector3(-719f, 61f, 0f);
				}
			}
			else
			{
				m_spine_qianHairZhen.transform.localScale = new Vector3(2000f, 2000f, 2000f);
				m_fightMale.transform.localScale = new Vector3(2f, 2f, 2f);
				if (m_sex == 1)
				{
					m_spine_qianHairZhen.transform.localPosition = new Vector3(800f, -128f, 0f);
					m_fightMale.transform.localPosition = new Vector3(-685f, -88f, 0f);
				}
				else
				{
					m_spine_qianHairZhen.transform.localPosition = new Vector3(850f, -100f, 0f);
					m_fightMale.transform.localPosition = new Vector3(-719f, -61f, 0f);
				}
			}
			m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
			m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
			if (m_sex == 1)
			{
				m_spine_qianHairZhen.state.SetAnimation(0, "Z_daiji", loop: true);
			}
			else
			{
				m_spine_qianHairZhen.state.SetAnimation(0, "Z_daiji", loop: true);
			}
			m_nowHair = "zhengmian";
		}
		else if (Myevent.Data.Name.Contains("beimian"))
		{
			m_fightMale.SetActive(value: false);
			SetQianSkin();
			if (m_isGuanTou)
			{
				m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
				return;
			}
			m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
			m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
			if (Myevent.Data.Name.Contains("beimian_zuo"))
			{
				m_spine_qianHairHou.transform.localScale = new Vector3(-2000f, 2000f, 2000f);
				if (m_sex == 1)
				{
					m_spine_qianHairHou.transform.localPosition = new Vector3(800f, -128f, 0f);
				}
				else
				{
					m_spine_qianHairHou.transform.localPosition = new Vector3(850f, 0f, 0f);
				}
			}
			else
			{
				m_spine_qianHairHou.transform.localScale = new Vector3(2000f, 2000f, 2000f);
				if (m_sex == 1)
				{
					m_spine_qianHairHou.transform.localPosition = new Vector3(800f, 128f, 0f);
				}
				else
				{
					m_spine_qianHairHou.transform.localPosition = new Vector3(850f, 0f, 0f);
				}
			}
			if (m_sex == 1)
			{
				m_spine_qianHairHou.state.SetAnimation(0, "B", loop: true);
			}
			else
			{
				m_spine_qianHairHou.state.SetAnimation(0, "B_daiji", loop: true);
			}
			m_nowHair = "beimian";
		}
		else if (Myevent.Data.Name.Contains("cemian"))
		{
			m_fightMale.SetActive(value: false);
			RemoveQianSkin();
			if (m_isGuanTou)
			{
				m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
				return;
			}
			m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
			m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
			if (Myevent.Data.Name.Contains("cemian_zuo"))
			{
				m_spine_qianHairZhuan.transform.localScale = new Vector3(-2000f, 2000f, 2000f);
				if (m_sex == 1)
				{
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(700f, -28f, 0f);
				}
				else
				{
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(850f, 100f, 0f);
				}
			}
			else
			{
				m_spine_qianHairZhuan.transform.localScale = new Vector3(2000f, 2000f, 2000f);
				if (m_sex == 1)
				{
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(700f, 28f, 0f);
				}
				else
				{
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(850f, -100f, 0f);
				}
			}
			if (m_sex == 1)
			{
				m_spine_qianHairZhuan.state.SetAnimation(0, "C", loop: true);
			}
			m_nowHair = "cemian";
		}
		else if (Myevent.Data.Name.Contains("chuxian"))
		{
			m_avatarManager.gameObject.SetActive(value: true);
		}
		else if (Myevent.Data.Name.Contains("xiaoshi"))
		{
			m_avatarManager.gameObject.SetActive(value: false);
		}
		else if (m_spine != null && m_spine is ESkeletonAnimation)
		{
			((ESkeletonAnimation)m_spine).AnimationEvents(trackEntry, Myevent);
		}
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private void ChangeSlot(string skinName, string slotName, string targetAttaName)
	{
		SkeletonData skeletonData = m_spine.skeletonDataAsset.GetSkeletonData(quiet: true);
		Skin skin = skeletonData.FindSkin(skinName);
		int index = skeletonData.FindSlot(slotName).Index;
		Attachment attachment = skin.GetAttachment(index, targetAttaName);
		m_spine.skeleton.FindSlot(slotName).Attachment = attachment;
	}

	public GameObject GetFightMale()
	{
		return m_fightMale;
	}
}

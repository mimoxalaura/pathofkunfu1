using System.Collections;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class NpcAvatarControl : MonoBehaviour
{
	[SerializeField]
	private GameObject m_fightMale;

	private Renderer[] renderers;

	private Canvas[] canvas;

	public SkeletonAnimation m_spine;

	public SkeletonAnimation m_spine_qianHairZhen;

	public SkeletonAnimation m_spine_qianHairZhuan;

	public SkeletonAnimation m_spine_qianHairHou;

	public SkeletonAnimation m_spine_F;

	public SkeletonAnimation m_qian_F;

	public BattleAvatarManager m_avatarManager;

	public Text m_showName;

	private Skeleton m_skeleton;

	private SkeletonData m_skeletonData;

	private Skeleton m_skeleton_F;

	private SkeletonData m_skeletonData_F;

	private List<string> m_myHairName = new List<string>();

	private bool m_isGuanTou;

	private bool m_initAvatarData;

	private string m_qianHairName = "";

	private string m_houHairName = "";

	private string avatarName = "";

	private string m_myClothsName = "";

	private int m_sex = 1;

	private int m_order;

	private bool[] m_hairChangeOver = new bool[2];

	private bool m_isSiwang;

	public bool? isRendererEnable;

	public void SetAvatar(string name)
	{
		avatarName = name;
	}

	public void SetCloths(string name)
	{
		m_myClothsName = name;
	}

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
		canvas = GetComponentsInChildren<Canvas>(includeInactive: true);
	}

	private void Start()
	{
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarName, isCj: false, isBattle: true);
		if (avatarSavaData == null)
		{
			Debug.LogError("avatar数据错误!=");
			return;
		}
		m_sex = avatarSavaData.m_sex;
		if (m_sex == 1)
		{
			m_avatarManager.SetAvatarData(avatarSavaData, 0f, 0f, isMin: true);
		}
		else
		{
			m_avatarManager.SetAvatarData(avatarSavaData, -40f, -60f, isMin: true);
		}
		int result = 0;
		for (int i = 0; i < avatarSavaData.m_avatarData.Count; i++)
		{
			if (avatarSavaData.m_avatarData[i].m_style == 1)
			{
				int.TryParse(avatarSavaData.m_avatarData[i].m_imageName, out result);
				if (m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaData.m_avatarData[i].m_style, result);
				}
				else
				{
					m_qianHairName = "toufa/qianfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaData.m_avatarData[i].m_style, result);
				}
			}
			else if (avatarSavaData.m_avatarData[i].m_style == 2)
			{
				int.TryParse(avatarSavaData.m_avatarData[i].m_imageName, out result);
				if (m_sex == 1)
				{
					m_houHairName = "toufa/houfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceMaleDataByKey(avatarSavaData.m_avatarData[i].m_style, result);
				}
				else
				{
					m_houHairName = "toufa/houfa/" + Singleton<CreateRoleDataManager>.Instance.GetImageOnceFemaleDataByKey(avatarSavaData.m_avatarData[i].m_style, result);
				}
			}
		}
		if (m_spine_qianHairZhen.skeleton == null)
		{
			m_initAvatarData = true;
			m_skeleton = m_spine.skeleton;
			m_skeletonData = m_skeleton.Data;
			RemoveQianSkin(firstGoGame: true);
			StopCoroutine("WatirAvaterStatic");
			StartCoroutine("WatirAvaterStatic");
		}
		else
		{
			InItAvatarData(avatarSavaData);
		}
	}

	private void OnEnable()
	{
		if (m_initAvatarData)
		{
			StopCoroutine("WatirAvaterStatic");
			StartCoroutine("WatirAvaterStatic");
		}
	}

	private IEnumerator WatirAvaterStatic()
	{
		while (m_spine_qianHairZhen.skeleton == null)
		{
			yield return new WaitForSeconds(0.1f);
		}
		AvatarSavaJsonData avatarSavaData = Singleton<CreateRoleDataManager>.Instance.GetAvatarSavaData(avatarName);
		InItAvatarData(avatarSavaData);
	}

	private void InItAvatarData(AvatarSavaJsonData data)
	{
		m_skeleton = m_spine.skeleton;
		m_skeletonData = m_skeleton.Data;
		if ((m_houHairName == "toufa/houfa/103011" || m_houHairName == "toufa/houfa/103012" || m_houHairName == "toufa/houfa/103013" || m_houHairName == "toufa/houfa/103014") && m_qianHairName == "toufa/qianfa/102033")
		{
			m_isGuanTou = true;
		}
		if (!m_isGuanTou)
		{
			Skeleton skeleton = m_spine_qianHairZhen.skeleton;
			if (skeleton == null)
			{
				RemoveQianSkin(firstGoGame: true);
				return;
			}
			SkeletonData data2 = skeleton.Data;
			Skin skin = new Skin(m_qianHairName);
			if (data2.FindSkin(m_qianHairName) != null)
			{
				skin.AddSkin(data2.FindSkin(m_qianHairName));
			}
			else
			{
				if (data.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "toufa/qianfa/202001";
				}
				skin.AddSkin(data2.FindSkin(m_qianHairName));
			}
			skeleton.SetSkin(skin);
			skeleton.SetSlotsToSetupPose();
			if (m_qian_F != null)
			{
				m_qian_F.skeleton.SetSkin(skin);
				m_qian_F.state.SetAnimation(0, "Z_daiji", loop: true);
			}
			Skeleton skeleton2 = m_spine_qianHairZhuan.skeleton;
			SkeletonData data3 = skeleton2.Data;
			Skin skin2 = new Skin(m_qianHairName);
			if (data3.FindSkin(m_qianHairName) != null)
			{
				skin2.AddSkin(data3.FindSkin(m_qianHairName));
			}
			else
			{
				if (data.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "toufa/qianfa/202001";
				}
				skin2.AddSkin(data3.FindSkin(m_qianHairName));
			}
			skeleton2.SetSkin(skin2);
			skeleton2.SetSlotsToSetupPose();
			Skeleton skeleton3 = m_spine_qianHairHou.skeleton;
			SkeletonData data4 = skeleton3.Data;
			Skin skin3 = new Skin(m_qianHairName);
			if (data4.FindSkin(m_qianHairName) != null)
			{
				skin3.AddSkin(data4.FindSkin(m_qianHairName));
			}
			else
			{
				if (data.m_sex == 1)
				{
					m_qianHairName = "toufa/qianfa/102001";
				}
				else
				{
					m_qianHairName = "toufa/qianfa/202001";
				}
				skin3.AddSkin(data4.FindSkin(m_qianHairName));
			}
			skeleton3.SetSkin(skin3);
			skeleton3.SetSlotsToSetupPose();
			if ((bool)m_spine_F)
			{
				m_skeleton_F = m_spine_F.skeleton;
				if (m_skeleton_F != null)
				{
					m_skeletonData_F = m_skeleton_F.Data;
					if (m_skeletonData_F.FindSkin(m_houHairName) != null && m_skeletonData_F.FindSkin(m_qianHairName) != null)
					{
						Skin skin4 = new Skin("yifu/lanbaiyifu");
						skin4.AddSkin(m_skeletonData_F.FindSkin(m_qianHairName));
						skin4.AddSkin(m_skeletonData_F.FindSkin(m_houHairName));
						m_skeleton_F.SetSkin(skin4);
						m_skeleton_F.SetSlotsToSetupPose();
						m_spine_F.state.SetAnimation(0, "B", loop: true);
						_ = base.transform.parent.transform.name;
					}
				}
			}
			if (m_skeletonData.FindSkin(m_houHairName) == null)
			{
				if (data.m_sex == 1)
				{
					m_houHairName = "toufa/houfa/103001";
				}
				else
				{
					m_houHairName = "toufa/houfa/203001";
				}
			}
		}
		RemoveQianSkin(firstGoGame: true);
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
		m_initAvatarData = false;
		SetZhengMianHair(string.Empty);
		m_spine.state.Event += AnimationEvents;
		if (m_isSiwang)
		{
			SwDataShow();
		}
	}

	private void SetZhengMianHair(string EventsName)
	{
		m_fightMale.SetActive(value: true);
		RemoveQianSkin();
		if (m_isGuanTou)
		{
			m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
			m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
			m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
			if ((bool)m_spine_F)
			{
				m_spine_F.transform.localScale = new Vector3(0f, 0f, 0f);
			}
			if ((bool)m_qian_F)
			{
				m_qian_F.transform.localScale = new Vector3(0f, 0f, 0f);
			}
			if (EventsName.Contains("zhengmian_zuo"))
			{
				m_fightMale.transform.localScale = new Vector3(-2f, 2f, 2f);
				if (m_sex == 1)
				{
					m_fightMale.transform.localPosition = new Vector3(-685f, 88f, 0f);
				}
				else
				{
					m_fightMale.transform.localPosition = new Vector3(-719f, 61f, 0f);
				}
			}
			else
			{
				m_fightMale.transform.localScale = new Vector3(2f, 2f, 2f);
				if (m_sex == 1)
				{
					m_fightMale.transform.localPosition = new Vector3(-685f, -88f, 0f);
				}
				else
				{
					m_fightMale.transform.localPosition = new Vector3(-719f, -61f, 0f);
				}
			}
			return;
		}
		if ((bool)m_spine_F)
		{
			m_spine_F.transform.localScale = new Vector3(0f, 0f, 0f);
		}
		if (EventsName.Contains("zhengmian_zuo"))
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
	}

	private void AnimationEvents(TrackEntry trackEntry, Spine.Event Myevent)
	{
		if (Myevent.Data.Name.Contains("zhengmian"))
		{
			SetZhengMianHair(Myevent.Data.Name);
		}
		else if (Myevent.Data.Name.Contains("beimian"))
		{
			if (m_isGuanTou)
			{
				m_fightMale.SetActive(value: false);
				m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
				m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
				if ((bool)m_spine_F)
				{
					m_spine_F.transform.localScale = new Vector3(0f, 0f, 0f);
				}
				if ((bool)m_qian_F)
				{
					m_qian_F.transform.localScale = new Vector3(0f, 0f, 0f);
				}
			}
			else
			{
				beimianShow(Myevent.Data.Name);
			}
			SetQianSkin();
		}
		else
		{
			if (!Myevent.Data.Name.Contains("cemian"))
			{
				return;
			}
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
			if ((bool)m_spine_F)
			{
				m_spine_F.transform.localScale = new Vector3(0f, 0f, 0f);
			}
			if (Myevent.Data.Name.Contains("cemian_zuo"))
			{
				m_spine_qianHairZhuan.transform.localScale = new Vector3(-2000f, 2000f, 2000f);
				if (m_sex == 1)
				{
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(600f, -128f, 0f);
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
					m_spine_qianHairZhuan.transform.localPosition = new Vector3(600f, 128f, 0f);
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
			else
			{
				m_spine_qianHairZhuan.state.SetAnimation(0, "C", loop: true);
			}
		}
	}

	public void beimianShow(string name)
	{
		m_fightMale.SetActive(value: false);
		m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
		m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
		m_spine_qianHairHou.transform.localScale = new Vector3(0f, 0f, 0f);
		if ((bool)m_spine_F)
		{
			m_spine_F.transform.localScale = new Vector3(2000f, 2000f, 2000f);
		}
	}

	public void SetRoleLayer(int order)
	{
		m_order = order;
		if (base.transform.GetChild(0).gameObject.activeSelf)
		{
			SetChuRoleLayer();
		}
	}

	public void SetRendererEnable(bool isShow)
	{
		if (isRendererEnable == isShow)
		{
			return;
		}
		isRendererEnable = isShow;
		if (renderers != null)
		{
			Renderer[] array = renderers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = isShow;
			}
		}
		if (canvas != null)
		{
			Canvas[] array2 = canvas;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].enabled = isShow;
			}
		}
	}

	public void SetChuRoleLayer()
	{
		if (m_order != 0)
		{
			base.transform.GetComponentInChildren<Canvas>(includeInactive: true).sortingOrder = m_order - 1;
			m_spine_qianHairZhen.GetComponent<Renderer>().sortingOrder = m_order;
			m_spine_qianHairZhuan.GetComponent<Renderer>().sortingOrder = m_order;
			m_spine_qianHairHou.GetComponent<Renderer>().sortingOrder = m_order;
			if ((bool)m_spine_F)
			{
				m_spine_F.GetComponent<Renderer>().sortingOrder = m_order;
			}
		}
	}

	public void SwDataShow()
	{
		m_fightMale.SetActive(value: false);
		m_isSiwang = true;
		m_spine_qianHairZhen.transform.localScale = new Vector3(0f, 0f, 0f);
		m_spine_qianHairZhuan.transform.localScale = new Vector3(0f, 0f, 0f);
		m_spine_qianHairHou.transform.localScale = new Vector3(2000f, 2000f, 2000f);
		m_showName.transform.localPosition = new Vector3(100f, 150f, 0f);
		if ((bool)m_spine_F)
		{
			m_spine_F.transform.localScale = new Vector3(0f, 0f, 0f);
		}
		if ((bool)m_qian_F)
		{
			m_qian_F.transform.localScale = new Vector3(0f, 0f, 0f);
		}
		if (base.name.Contains("beimian_zuo"))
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
	}

	public void UpdateOutfit()
	{
		if (m_hairChangeOver[1])
		{
			RemoveQianSkil_();
		}
		else
		{
			SetQianSkin_();
		}
	}

	private void RemoveQianSkin(bool firstGoGame = false)
	{
		if (!m_hairChangeOver[1])
		{
			m_hairChangeOver[0] = false;
			m_hairChangeOver[1] = true;
			RemoveQianSkil_(firstGoGame);
		}
	}

	private void RemoveQianSkil_(bool firstGoGame = false)
	{
		m_myHairName.Clear();
		Skin skin = new Skin("yifu/lanbaiyifu");
		if (!m_isGuanTou)
		{
			m_myHairName.Add(m_houHairName);
		}
		if (m_qian_F != null && firstGoGame)
		{
			this.DelayDoSomething(3f, delegate
			{
				m_qian_F.transform.localScale = new Vector3(0f, 0f, 0f);
			});
		}
		for (int num = 0; num < m_myHairName.Count; num++)
		{
			if (m_skeletonData.FindSkin(m_myHairName[num]) != null)
			{
				skin.AddSkin(m_skeletonData.FindSkin(m_myHairName[num]));
			}
			else
			{
				DeBugHelper.LogError("后发资源名称找不到===" + m_myHairName[num]);
			}
		}
		if (m_skeletonData.FindSkin(m_myClothsName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_myClothsName));
		}
		else if (m_sex == 1)
		{
			skin.AddSkin(m_skeletonData.FindSkin("yifu/110006"));
		}
		else
		{
			skin.AddSkin(m_skeletonData.FindSkin("yifu/210001"));
		}
		m_skeleton.SetSkin(skin);
		m_skeleton.SetSlotsToSetupPose();
	}

	public void CloseHouStartHair()
	{
		if (m_qian_F != null && m_qian_F.transform.localScale.x != 0f)
		{
			m_qian_F.transform.localScale = new Vector3(0f, 0f, 0f);
		}
	}

	private void SetQianSkin(bool firstGoGame = false)
	{
		if (!m_hairChangeOver[0])
		{
			m_hairChangeOver[0] = true;
			m_hairChangeOver[1] = false;
			SetQianSkin_(firstGoGame);
		}
	}

	private void SetQianSkin_(bool firstGoGame = false)
	{
		m_myHairName.Clear();
		Skin skin = new Skin("yifu/lanbaiyifu");
		for (int i = 0; i < m_myHairName.Count; i++)
		{
			if (m_skeletonData.FindSkin(m_myHairName[i]) != null)
			{
				skin.AddSkin(m_skeletonData.FindSkin(m_myHairName[i]));
			}
			else
			{
				DeBugHelper.LogError("后发资源名称找不到===" + m_myHairName[i]);
			}
		}
		if (m_skeletonData.FindSkin(m_myClothsName) != null)
		{
			skin.AddSkin(m_skeletonData.FindSkin(m_myClothsName));
		}
		else if (m_sex == 1)
		{
			skin.AddSkin(m_skeletonData.FindSkin("yifu/110006"));
		}
		else
		{
			skin.AddSkin(m_skeletonData.FindSkin("yifu/210001"));
		}
		m_skeleton.SetSkin(skin);
		m_skeleton.SetSlotsToSetupPose();
	}
}

using System.Collections;
using System.Collections.Generic;
using GProject;
using GProject.Data;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UIFinshing : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("Connect/Btn/CloseBtn")]
	private Button m_closeBtn;

	[SerializeField]
	[BindField("Connect/BtnHelper")]
	private Button btn_helpBtn1;

	[SerializeField]
	[BindField("Connect/Btn/YaoBtn")]
	private Button btn_yao;

	[SerializeField]
	[BindField("Connect/Btn/YaoBtnNo")]
	private GameObject btn_YaoBtnNo;

	[SerializeField]
	[BindField("Connect/Btn/GoIng")]
	private GameObject obj_GoIng;

	[SerializeField]
	[BindField("Connect/Finshing")]
	private GameObject obj_Finshing;

	[SerializeField]
	[BindField("Connect/Finshing/Lv1")]
	private Transform tran_Lv1;

	[SerializeField]
	[BindField("Connect/Finshing/Lv2")]
	private Transform tran_Lv2;

	[SerializeField]
	[BindField("Connect/Finshing/Lv3")]
	private Transform tran_Lv3;

	[SerializeField]
	[BindField("Connect/Finshing/yuGou")]
	private Transform tran_yuGou;

	[SerializeField]
	[BindField("Connect/Finshing/Lv1/yuGou/gou")]
	private Image image_yuGouLv1;

	[SerializeField]
	[BindField("Connect/Finshing/Lv2/yuGou/gou")]
	private Image image_yuGouLv2;

	[SerializeField]
	[BindField("Connect/Finshing/Lv3/yuGou/gou")]
	private Image image_yuGouLv3;

	[SerializeField]
	[BindField("Connect/Finshing/yuGou/gou")]
	private Image image_gou;

	[SerializeField]
	[BindField("Connect/tip1")]
	private Text text_tip;

	[SerializeField]
	[BindField("Connect/role")]
	private SkeletonGraphic skAnim;

	public int yuGogouSpeed = 1;

	private int allChangMin = -800;

	private int allChangMax = 800;

	private float Lv1ChangMin = -570f;

	private float Lv1ChangMax = 570f;

	private float Lv2ChangMin = -620f;

	private float Lv2ChangMax = 620f;

	private float Lv3ChangMin = -670f;

	private float Lv3ChangMax = 670f;

	private float Lv1ChangDu = 230f;

	private float Lv2ChangDu = 180f;

	private float Lv3ChangDu = 130f;

	private float nowShuiYu;

	private float nowYuGou = -800f;

	private int nowLv = 1;

	private bool CanUpData;

	private float nowJinDu;

	private int nowHaveYuMiao = 2;

	private float nowShuiYiMin = -670f;

	private float nowShuiYiMax = 670f;

	private float suijiTime;

	private float nowChangDu = 130f;

	private Transform nowLvTran;

	private FinshingData myFinshingData;

	private int SuijiMin = 100;

	private int SuijiMax = 500;

	private Vector3 ydongPos = Vector3.zero;

	private int curCookType = 4;

	public override void HandleEsc()
	{
		UIManager.Instance.CloseUI<UIFinshing>(destroy: true);
	}

	private void OnEnable()
	{
		m_closeBtn.gameObject.SetActive(value: true);
		StopCoroutine(TimeGo());
		StartCoroutine(TimeGo());
	}

	private void OnDisable()
	{
		StopCoroutine(TimeGo());
	}

	private IEnumerator TimeGo()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(0.1f);
			if (CanUpData)
			{
				suijiTime += 0.1f;
			}
		}
	}

	private void Start()
	{
		skAnim.AnimationState.SetEmptyAnimation(0, 0f);
		skAnim.AnimationState.SetAnimation(0, "chuidiao_idle", loop: true);
		ShowJingLi();
		ResetAllData();
		btn_yao.onClick.AddListener(delegate
		{
			Singleton<GDataManager>.Instance.playerData.LessenSP(-myFinshingData.JingLi);
			btn_yao.gameObject.SetActive(value: false);
			btn_YaoBtnNo.SetActive(value: false);
			obj_GoIng.SetActive(value: true);
			CheckData();
			skAnim.AnimationState.SetEmptyAnimation(0, 0f);
			skAnim.AnimationState.SetAnimation(0, "shuaigan", loop: false);
			this.DelayDoSomething(0.8f, delegate
			{
				skAnim.AnimationState.SetAnimation(1, "chuidiao_idle", loop: true);
			});
		});
		m_closeBtn.onClick.AddListener(OnBtnClose);
		TipsShowContect tipsShowContect = new TipsShowContect();
		tipsShowContect.isYanChiShow = false;
		tipsShowContect.m_content = Singleton<LanguageManager>.Instance.GetTextByKey("UIFinshingTip_1");
		btn_helpBtn1.GetComponent<CommonTips>().SetUiData(tipsShowContect);
		text_tip.text = (WordManager.Singleton.Open ? myFinshingData.fishingName2 : myFinshingData.fishingName);
		List<int> list = myFinshingData.shuiyMove.ToIntList();
		if (list.Count >= 2)
		{
			SuijiMin = list[0];
			SuijiMax = list[1];
		}
	}

	public void SetUIData(int touchId)
	{
		Singleton<GDataManager>.Instance.FinshingDataDic.TryGetValue(touchId, out myFinshingData);
		if (myFinshingData == null)
		{
			DeBugHelper.LogError($"传过来的数据不对!=={touchId}");
			OnBtnClose();
		}
	}

	private void CheckData()
	{
		ResetAllData();
		nowLv = Random.Range(1, 4);
		if (nowLv == 1)
		{
			nowShuiYu = Random.Range(Lv1ChangMin, Lv1ChangMax);
			nowLvTran = tran_Lv1;
			nowShuiYiMin = Lv1ChangMin;
			nowShuiYiMax = Lv1ChangMax;
			nowChangDu = Lv1ChangDu;
			tran_Lv1.gameObject.SetActive(value: true);
			tran_Lv2.gameObject.SetActive(value: false);
			tran_Lv3.gameObject.SetActive(value: false);
		}
		else if (nowLv == 2)
		{
			nowShuiYu = Random.Range(Lv2ChangMin, Lv2ChangMax);
			nowLvTran = tran_Lv2;
			nowShuiYiMin = Lv2ChangMin;
			nowShuiYiMax = Lv2ChangMax;
			nowChangDu = Lv2ChangDu;
			tran_Lv1.gameObject.SetActive(value: false);
			tran_Lv2.gameObject.SetActive(value: true);
			tran_Lv3.gameObject.SetActive(value: false);
		}
		else if (nowLv == 3)
		{
			nowShuiYu = Random.Range(Lv3ChangMin, Lv3ChangMax);
			nowLvTran = tran_Lv3;
			nowShuiYiMin = Lv3ChangMin;
			nowShuiYiMax = Lv3ChangMax;
			nowChangDu = Lv3ChangDu;
			tran_Lv1.gameObject.SetActive(value: false);
			tran_Lv2.gameObject.SetActive(value: false);
			tran_Lv3.gameObject.SetActive(value: true);
		}
		nowLvTran.transform.localPosition = new Vector3(nowShuiYu, 0f, 0f);
		List<int> list = myFinshingData.YouYu.ToIntList();
		if (list.Count >= 2)
		{
			nowHaveYuMiao = Random.Range(list[0], list[1]);
		}
		StopCoroutine(GoFinshing());
		StartCoroutine(GoFinshing());
	}

	private IEnumerator GoFinshing()
	{
		yield return new WaitForSeconds(nowHaveYuMiao);
		yield return new WaitForSeconds(myFinshingData.cxTimer);
		obj_Finshing.SetActive(value: true);
		CanUpData = true;
		skAnim.AnimationState.ClearTracks();
		skAnim.AnimationState.SetAnimation(0, "lagan_idle", loop: true);
	}

	private void Update()
	{
		if (!CanUpData)
		{
			return;
		}
		if (suijiTime >= myFinshingData.shuiYMiao)
		{
			suijiTime = 0f;
			int num = Random.Range(SuijiMin, SuijiMax);
			if (Random.Range(0, 2) == 0)
			{
				if (nowShuiYu <= nowShuiYiMin)
				{
					nowShuiYu = nowShuiYiMin + (float)num;
				}
				else
				{
					nowShuiYu -= num;
					if (nowShuiYu <= nowShuiYiMin)
					{
						nowShuiYu = nowShuiYiMin;
					}
				}
			}
			else if (nowShuiYu >= nowShuiYiMax)
			{
				nowShuiYu = nowShuiYiMax - (float)num;
			}
			else
			{
				nowShuiYu += num;
				if (nowShuiYu >= nowShuiYiMax)
				{
					nowShuiYu = nowShuiYiMax;
				}
			}
		}
		if (nowLvTran.transform.localPosition.x != nowShuiYu)
		{
			ydongPos.x = nowShuiYu;
			float maxDistanceDelta = (float)myFinshingData.moveSpeed * Time.deltaTime;
			nowLvTran.transform.localPosition = Vector3.MoveTowards(nowLvTran.transform.localPosition, ydongPos, maxDistanceDelta);
		}
		if (tran_yuGou.transform.localPosition.x >= nowLvTran.transform.localPosition.x - nowChangDu && tran_yuGou.transform.localPosition.x <= nowLvTran.transform.localPosition.x + nowChangDu)
		{
			nowJinDu += myFinshingData.chZhi;
			nowJinDu = Mathf.Min(nowJinDu, 100f);
		}
		else
		{
			nowJinDu -= myFinshingData.jianS;
			nowJinDu = Mathf.Max(nowJinDu, 0f);
		}
		image_gou.fillAmount = nowJinDu / 100f;
		image_yuGouLv1.fillAmount = nowJinDu / 100f;
		image_yuGouLv2.fillAmount = nowJinDu / 100f;
		image_yuGouLv3.fillAmount = nowJinDu / 100f;
		if (nowJinDu >= 100f)
		{
			CanUpData = false;
			ShowYin();
			skAnim.AnimationState.SetEmptyAnimation(0, 0f);
			skAnim.AnimationState.SetAnimation(0, "zhanli_idle", loop: true);
			skAnim.Update(0f);
		}
		else if (nowJinDu <= 0f)
		{
			CanUpData = false;
			ShowShu();
			skAnim.AnimationState.SetEmptyAnimation(0, 0f);
			skAnim.AnimationState.SetAnimation(0, "zhanli_idle", loop: true);
			skAnim.Update(0f);
		}
		if (Input.GetKey(KeyCode.Mouse0))
		{
			if (nowYuGou > (float)allChangMin)
			{
				nowYuGou -= yuGogouSpeed;
			}
			else
			{
				nowYuGou = allChangMin;
			}
		}
		if (Input.GetKey(KeyCode.Mouse1))
		{
			if (nowYuGou < (float)allChangMax)
			{
				nowYuGou += yuGogouSpeed;
			}
			else
			{
				nowYuGou = allChangMax;
			}
		}
		tran_yuGou.transform.localPosition = new Vector3(nowYuGou, 0f, 0f);
	}

	private void ShowYin()
	{
		ShowJingLi();
		obj_GoIng.SetActive(value: false);
		obj_Finshing.SetActive(value: false);
		Dictionary<int, CookLvData> dicCookLvDataAll = Singleton<GDataManager>.Instance.dicCookLvDataAll;
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		CookLvData cookLvData = null;
		foreach (CookLvData value in dicCookLvDataAll.Values)
		{
			if (value.type == curCookType && value.nowLv == playerData.cookLv[curCookType])
			{
				cookLvData = value;
				break;
			}
		}
		int num = 0;
		if (cookLvData == null)
		{
			return;
		}
		num += cookLvData.addExp;
		num += cookLvData.otherExp;
		bool flag = playerData.cookLv[curCookType] >= cookLvData.maxLv;
		if (!flag)
		{
			string itemName = string.Format(cookLvData.tip2, num);
			UIManager.Instance.ShowGetItemAddToList(null, itemName, 0L);
		}
		int num2 = 0;
		bool flag2 = false;
		if (cookLvData.otherNumGl != 0 && Random.Range(1, 101) <= cookLvData.otherNumGl)
		{
			List<int> list = cookLvData.otherNumFw.ToIntList_2();
			if (list.Count >= 2)
			{
				num2 = Random.Range(list[0], list[1] + 1);
				flag2 = true;
			}
			else if (list.Count >= 1)
			{
				num2 = list[0];
				if (num2 > 0)
				{
					flag2 = true;
				}
				else
				{
					DeBugHelper.LogError($"这里的品质范围配置有错误==={cookLvData.id}");
				}
			}
			else
			{
				DeBugHelper.LogError($"这里的品质范围配置有错误==={cookLvData.id}");
			}
		}
		List<int> list2 = myFinshingData.fishingItem.ToIntList_2();
		int num3 = 0;
		string str = string.Empty;
		switch (nowLv)
		{
		case 1:
			str = myFinshingData.Lv1;
			break;
		case 2:
			str = myFinshingData.Lv2;
			break;
		case 3:
			str = myFinshingData.Lv3;
			break;
		}
		List<string> list3 = str.ToStringList_1();
		int num4 = Random.Range(1, 101);
		foreach (string item in list3)
		{
			List<int> list4 = item.ToIntList_2();
			if (list4.Count >= 2 && num4 > list4[1] && num4 <= list4[0])
			{
				break;
			}
			num3++;
		}
		if (list2.Count > num3)
		{
			Singleton<GDataManager>.Instance.playerData.AddItem(list2[num3], num2 + 1);
			if (flag2)
			{
				string itemName2 = string.Format(cookLvData.tip3, num2);
				UIManager.Instance.ShowGetItemAddToList(null, itemName2, 0L);
			}
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(list2[num3]);
			if (gItemDataById == null && gItemDataById.quality >= cookLvData.pzFwei)
			{
				num += cookLvData.pzExp;
			}
		}
		else
		{
			DeBugHelper.LogError($"获得不到物品===={num3}");
		}
		playerData.cookExp[curCookType] += num;
		if (!flag && playerData.cookExp[curCookType] >= cookLvData.nowExp)
		{
			int num5 = playerData.cookLv[curCookType];
			LiftSkillLvData liftSkillLvData = new LiftSkillLvData();
			liftSkillLvData.type = ECookType.DiaoYu;
			liftSkillLvData.nowLv = num5;
			liftSkillLvData.next = num5 + 1;
			playerData.cookLv[curCookType]++;
			playerData.cookExp[curCookType] -= cookLvData.nowExp;
			UIManager.Instance.OpenPopWin(new TipsShowContect
			{
				isShow = true,
				m_pathName = "Prefab/PopWin/",
				m_prefabName = "UILiftSkillLv",
				m_myData = liftSkillLvData
			});
		}
	}

	private void ShowShu()
	{
		ShowJingLi();
		obj_GoIng.SetActive(value: false);
		obj_Finshing.SetActive(value: false);
		Singleton<LanguageManager>.Instance.ShowLanguageTips("UIFinshingTip_2");
	}

	private void ShowJingLi()
	{
		PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
		btn_yao.gameObject.SetActive(playerData.SP >= myFinshingData.JingLi);
		btn_YaoBtnNo.SetActive(playerData.SP < myFinshingData.JingLi);
	}

	private void ResetAllData()
	{
		allChangMin = -800;
		allChangMax = 800;
		Lv1ChangMin = -570f;
		Lv1ChangMax = 570f;
		Lv2ChangMin = -620f;
		Lv2ChangMax = 620f;
		Lv3ChangMin = -670f;
		Lv3ChangMax = 670f;
		Lv1ChangDu = 230f;
		Lv2ChangDu = 180f;
		Lv3ChangDu = 130f;
		nowShuiYiMin = -670f;
		nowShuiYiMax = 670f;
		nowShuiYu = 0f;
		nowYuGou = -800f;
		suijiTime = 0f;
		tran_yuGou.transform.localPosition = new Vector3(nowYuGou, -0f, 0f);
		obj_Finshing.SetActive(value: false);
		CanUpData = false;
		nowJinDu = myFinshingData.wanc;
		image_gou.fillAmount = nowJinDu / 100f;
	}

	private void OnBtnClose()
	{
		UIManager.Instance.CloseUI<UIFinshing>(destroy: true);
	}
}

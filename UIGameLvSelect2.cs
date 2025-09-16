using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UIGameLvSelect2 : ViewMonoBehaviour
{
	[SerializeField]
	private List<Sprite> gameLvSpriteList;

	[SerializeField]
	[BindField("Btn_Back")]
	private Button btn_Back;

	[SerializeField]
	[BindField("Trans_GameLvSelectItemParent")]
	private Transform trans_GameLvSelectItemParent;

	[SerializeField]
	[BindField("Btn_EnterGame")]
	private Button btn_EnterGame;

	private List<Transform> itemList = new List<Transform>();

	private void Start()
	{
		btn_Back.onClick.AddListener(delegate
		{
			UIManager.Instance.CloseUI<UIGameLvSelect2>();
			UIManager.Instance.OpenUI<UIGameLvSelect>();
		});
		btn_EnterGame.onClick.AddListener(NewRoleEnterGame);
		RefreshItemList();
		SelectGameLvItem(0);
	}

	private void NewRoleEnterGame()
	{
		UIManager.Instance.CloseUI<UIGameLvSelect2>();
		GameManager.Instance.EnterGame(delegate
		{
			PlayerData createRolePlayer = Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer;
			InitOldData(createRolePlayer);
			return createRolePlayer;
		}, isFirstMakeRole: true).Forget();
		LogTool.TLog($"创建新角色~ 难度选择：{Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer.gameLv}");
	}

	private void InitOldData(PlayerData playerData)
	{
		if (Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(1) != null)
		{
			playerData.SP = Singleton<UIRoleAttributeDataManager>.Instance.GetJingjieData(1).energy;
		}
		else
		{
			playerData.SP = 110;
		}
		playerData.baoShi = 100;
		playerData.sliver = (long)Singleton<GDataManager>.Instance.m_worldParameterDataDic[37].c1;
		playerData.gold = 0;
		playerData.prestige = 0;
		playerData.ager = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[39].c1;
		playerData.span = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[40].c1;
		playerData.friends = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[41].c1;
		playerData.surplusAttributeNum = 0;
		playerData.m_gjOutList = new Dictionary<int, int>();
		playerData.m_fyOutList = new Dictionary<int, int>();
		playerData.m_qxsxList = new Dictionary<int, int>();
		playerData.m_mzList = new Dictionary<int, int>();
		playerData.m_sdList = new Dictionary<int, int>();
		playerData.m_sbList = new Dictionary<int, int>();
		playerData.m_tizzList = new Dictionary<int, int>();
		playerData.m_tihfList = new Dictionary<int, int>();
		playerData.m_njzzList = new Dictionary<int, int>();
		playerData.m_cszqList = new Dictionary<int, int>();
		playerData.m_baojiList = new Dictionary<int, int>();
		playerData.m_mbaoList = new Dictionary<int, int>();
		playerData.m_mqxhfList = new Dictionary<int, int>();
		playerData.m_zqsxfList = new Dictionary<int, int>();
		playerData.m_bjshfList = new Dictionary<int, int>();
		playerData.m_bjjmfList = new Dictionary<int, int>();
		playerData.m_xixuefList = new Dictionary<int, int>();
		playerData.m_fanshangfList = new Dictionary<int, int>();
		playerData.m_gjOutNeiList = new Dictionary<int, int>();
		playerData.m_fyOutNeiList = new Dictionary<int, int>();
		for (int i = 1; i < 14; i++)
		{
			playerData.m_gjOutList[i] = 0;
			playerData.m_fyOutList[i] = 0;
			playerData.m_qxsxList[i] = 0;
			playerData.m_mzList[i] = 0;
			playerData.m_sdList[i] = 0;
			playerData.m_sbList[i] = 0;
			playerData.m_tizzList[i] = 0;
			playerData.m_tihfList[i] = 0;
			playerData.m_njzzList[i] = 0;
			playerData.m_cszqList[i] = 0;
			playerData.m_baojiList[i] = 0;
			playerData.m_mbaoList[i] = 0;
			playerData.m_mqxhfList[i] = 0;
			playerData.m_zqsxfList[i] = 0;
			playerData.m_bjshfList[i] = 0;
			playerData.m_bjjmfList[i] = 0;
			playerData.m_xixuefList[i] = 0;
			playerData.m_fanshangfList[i] = 0;
			playerData.m_gjOutNeiList[i] = 0;
			playerData.m_fyOutNeiList[i] = 0;
		}
		playerData.myEuipList = new Dictionary<int, MyEuipData>();
		for (int j = 0; j < 8; j++)
		{
			playerData.myEuipList[j] = null;
		}
		playerData.m_allSkillList = new Dictionary<int, List<string>>();
		playerData.m_myWxSkillList = new Dictionary<int, Dictionary<int, string>>();
		playerData.m_myNxSkillList = new Dictionary<int, string>();
		playerData.m_myQgSkillList = new Dictionary<int, string>();
		playerData.m_tongyongWuXue = new Dictionary<int, List<string>>();
		playerData.m_allXinJue = new List<int>();
		playerData.m_tongYongZhaoShi = new List<string>();
		playerData.des = "";
		RoleAttributeData startData = GetStartData(playerData);
		playerData.m_gjOutList[10] = (int)((float)startData.attack * 0.5f);
		playerData.m_fyOutList[10] = (int)((float)startData.defensive * 0.5f);
		playerData.m_qxsxList[10] = startData.blood;
		playerData.m_mzList[10] = startData.hit;
		playerData.m_sdList[10] = startData.move;
		playerData.m_sbList[10] = startData.dodge;
		playerData.m_tizzList[10] = startData.strength;
		playerData.m_tihfList[10] = startData.strengthRecovery;
		playerData.m_njzzList[10] = startData.njgrowth;
		playerData.m_cszqList[10] = startData.zhenQ;
		playerData.m_zqsxfList[10] = startData.zhenQSx;
		playerData.m_bjshfList[10] = (int)startData.mBaoShang;
		playerData.m_bjjmfList[10] = (int)startData.mJianBao;
		playerData.m_gjOutNeiList[10] = (int)((float)startData.attack * 0.5f);
		playerData.m_fyOutNeiList[10] = (int)((float)startData.defensive * 0.5f);
		playerData.roleAttribute = startData;
		playerData.BigWorldStrength = startData.strength;
		playerData.m_version = Singleton<GDataManager>.Instance.m_version;
		playerData.m_createrVersion = Singleton<GDataManager>.Instance.m_version;
		playerData.m_isFirstGoGame = 1;
		playerData.attribute = 1;
		RoleAttributeData startData2 = GetStartData(playerData);
		playerData.startRoleAttribute = startData2;
		Singleton<UIRoleAttributeDataManager>.Instance.SetRoleAttributeData(playerData);
	}

	private RoleAttributeData GetStartData(PlayerData playerData)
	{
		return new RoleAttributeData
		{
			attributeWl = playerData.attributeWl_Start,
			attributeJg = playerData.attributeJg_Start,
			attributeSf = playerData.attributeSf_Start,
			attributeNx = playerData.attributeNx_Start,
			attributeWx = playerData.attributeWx_Start,
			attack = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[26].c1,
			move = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[27].c1,
			hit = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[28].c1,
			dodge = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[29].c1,
			defensive = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[30].c1,
			blood = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[31].c1,
			bloodRecovery = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[32].c1,
			strength = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[36].c1,
			strengthRecovery = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[33].c1,
			njgrowth = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[34].c1,
			zhenQSx = (int)Singleton<GDataManager>.Instance.m_worldParameterDataDic[47].c1,
			zhenQ = 0,
			mBaoShang = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[45].c1 * 10f),
			mJianBao = (int)(Singleton<GDataManager>.Instance.m_worldParameterDataDic[46].c1 * 10f)
		};
	}

	private void RefreshItemList()
	{
		itemList.Clear();
		StringBuilder sb = new StringBuilder();
		trans_GameLvSelectItemParent.SimplePool(4, delegate(Transform transItem, int index)
		{
			itemList.Add(transItem);
			Image component = transItem.GetComponent<Image>();
			Button component2 = transItem.GetComponent<Button>();
			Text component3 = transItem.Find("Image/Txt_GameLv").GetComponent<Text>();
			Text component4 = transItem.Find("Txt_Desc1").GetComponent<Text>();
			Text component5 = transItem.Find("Txt_Desc2").GetComponent<Text>();
			component.sprite = gameLvSpriteList[index];
			component2.onClick.AddListener(delegate
			{
				SelectGameLvItem(index);
			});
			int num = index - 1;
			if (WordManager.Singleton.Open)
			{
				component3.text = WordManager.Singleton.GetWord(79 + index);
				component4.text = WordManager.Singleton.GetWord(663 + index);
				component5.text = WordManager.Singleton.GetWord(667 + index);
			}
			else
			{
				component3.text = Singleton<LanguageManager>.Instance.GetTextByKey($"GameLv{num}");
				component4.text = Singleton<LanguageManager>.Instance.GetTextByKey($"GameLv{num}_Desc1");
				foreach (string item in Singleton<LanguageManager>.Instance.GetTextByKey($"GameLv{num}_Desc2").ToStringList())
				{
					sb.Append(item);
					sb.AppendLine();
				}
				component5.text = sb.ToString();
				sb.Clear();
			}
		});
	}

	private void SelectGameLvItem(int index)
	{
		for (int i = 0; i < 4; i++)
		{
			itemList[i].Find("Trans_Selected").gameObject.SetActive(index == i);
		}
		Singleton<CreateRoleDataManager>.Instance.CreateRolePlayer.gameLv = index - 1;
	}
}

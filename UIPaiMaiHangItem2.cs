using GProject;
using UnityEngine;
using UnityEngine.UI;

public class UIPaiMaiHangItem2 : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("have/UIXingliangItem")]
	private UIXingLiangItem xingliangItem;

	[SerializeField]
	[BindField("have/YaoBtn")]
	private Button btn_JiChunBtn;

	[SerializeField]
	[BindField("have/timer")]
	private Text text_timer;

	[SerializeField]
	[BindField("have/allPice")]
	private Text text_allPice;

	[SerializeField]
	[BindField("have/danPice")]
	private Text text_danPice;

	[SerializeField]
	[BindField("have/allNum")]
	private Text text_num;

	[SerializeField]
	[BindField("have")]
	private GameObject have;

	[SerializeField]
	[BindField("no")]
	private GameObject no;

	[SerializeField]
	[BindField("no/tip")]
	private Text noHave;

	private UIPaiMaiHang myUIPaiMaiHang;

	private int myIndex = 1;

	private PaiMaiHang myPaiMaiHang;

	private void Start()
	{
		noHave.text = Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangTip_4");
		btn_JiChunBtn.onClick.AddListener(delegate
		{
			UIManager.Instance.OpenTwoTipWin(null, Singleton<LanguageManager>.Instance.GetTextByKey("UIPaiMaiHangTip_3"), delegate
			{
				PlayerData playerData = Singleton<GDataManager>.Instance.playerData;
				playerData.jiShowItemList[myIndex] = null;
				if (myPaiMaiHang.myEuip != null)
				{
					playerData.listMyEuipData.Add(myPaiMaiHang.myEuip);
				}
				else if (myPaiMaiHang.myItem != null)
				{
					playerData.listMyItemData.Add(myPaiMaiHang.myItem);
				}
				have.SetActive(value: false);
				no.SetActive(value: true);
				Singleton<LanguageManager>.Instance.ShowLanguageTips("UIPaiMaiHangTip_6");
			}, null);
		});
	}

	public void SetUIData(UIPaiMaiHang uIPaiMaiHang, int index, PaiMaiHang paiMaiHang)
	{
		if (paiMaiHang == null)
		{
			have.SetActive(value: false);
			no.SetActive(value: true);
			myUIPaiMaiHang = null;
			return;
		}
		have.SetActive(value: true);
		no.SetActive(value: false);
		myUIPaiMaiHang = uIPaiMaiHang;
		myIndex = index;
		myPaiMaiHang = paiMaiHang;
		if (myPaiMaiHang.myEuip != null)
		{
			xingliangItem.SetUiData(myPaiMaiHang.myEuip, 1);
			long.TryParse(myPaiMaiHang.myEuip.paiPlayerNum, out var result);
			if (Singleton<PlayerDataManager>.Instance.GetPaiMaiJiShouTime(myPaiMaiHang.myEuip.paiTime) >= 0)
			{
				have.SetActive(value: false);
				no.SetActive(value: true);
			}
			else
			{
				text_timer.text = Singleton<PlayerDataManager>.Instance.GetPaiMaiJiShouShow(myPaiMaiHang.myEuip.paiTime);
			}
			text_allPice.text = NumTool.GetGoldShow2(result * myPaiMaiHang.myEuip.paiNum);
			text_danPice.text = NumTool.GetGoldShow2(result);
			text_num.text = myPaiMaiHang.myEuip.paiNum.ToString();
		}
		else if (myPaiMaiHang.myItem != null)
		{
			GItemData gItemDataById = Singleton<GDataManager>.Instance.GetGItemDataById(myPaiMaiHang.myItem.itemId);
			xingliangItem.SetUiData(myPaiMaiHang.myItem, (int)gItemDataById.GetItemStyle(), _isXingLiang: true);
			long.TryParse(myPaiMaiHang.myItem.paiPlayerNum, out var result2);
			if (Singleton<PlayerDataManager>.Instance.GetPaiMaiJiShouTime(myPaiMaiHang.myItem.paiTime) >= 0)
			{
				have.SetActive(value: false);
				no.SetActive(value: true);
			}
			else
			{
				text_timer.text = Singleton<PlayerDataManager>.Instance.GetPaiMaiJiShouShow(myPaiMaiHang.myItem.paiTime);
			}
			text_allPice.text = NumTool.GetGoldShow2(result2 * myPaiMaiHang.myItem.paiNum);
			text_danPice.text = NumTool.GetGoldShow2(result2);
			text_num.text = myPaiMaiHang.myItem.paiNum.ToString();
		}
	}

	private void Update()
	{
	}
}

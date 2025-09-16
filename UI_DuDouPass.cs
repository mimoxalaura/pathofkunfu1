using UnityEngine;
using UnityEngine.UI;

public class UI_DuDouPass : MonoBehaviour
{
	private float TimeCnt;

	private float TimeMax = 2f;

	private bool TimeCtrl;

	public Image timeimage;

	public UI_DuDou dudou;

	public void OnEnable()
	{
		TimeCnt = 0f;
		TimeCtrl = false;
	}

	public void Update()
	{
		if (TimeCnt < TimeMax)
		{
			TimeCnt += Time.deltaTime;
			timeimage.fillAmount = TimeCnt / TimeMax;
		}
		else if (!TimeCtrl)
		{
			base.gameObject.SetActive(value: false);
			dudou.EnterBattle();
			TimeCtrl = true;
		}
	}
}

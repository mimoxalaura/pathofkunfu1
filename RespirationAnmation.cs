using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RespirationAnmation : MonoBehaviour
{
	private float beginTime;

	private bool breathe_IN = true;

	private bool method_IN = true;

	private bool breathe_OUT;

	private bool method_OUT;

	[Header("胡须放大倍数")]
	public float m_scale_times = 1.2f;

	public float m_anmationTimes = 2.1f;

	private float m_scaletim;

	private float m_anmationTim;

	public Material m_Material;

	public Material m_Material_2;

	public Image m_body;

	public float m_moveY = 10f;

	[Header("水波的振幅")]
	public float m_WaveStrength = 0.01f;

	[Header("水波往外的速度")]
	public float m_WaveSpeed = 15f;

	[Header("水波的波长（越大波长越短）")]
	public float m_WaveLength = 70f;

	[Header("水波从里到外波长减弱的因子")]
	public float m_WaveStrengthFallFactor = 1f;

	[Header("截取水波的半径增大的速度")]
	public float m_WaveDistanceFactor = 1f;

	[Header("截取水波的宽度")]
	public float m_WaveWidth = 0.1f;

	[Header("胸部位置")]
	public Transform m_xiongTran;

	private float CanEffect;

	private float MoveY;

	private void OnValidate()
	{
		m_scaletim = m_scale_times;
		m_anmationTim = m_anmationTimes;
		MoveY = m_moveY;
	}

	private void Awake()
	{
		m_scaletim = m_scale_times;
		m_anmationTim = m_anmationTimes;
		MoveY = m_moveY;
	}

	private void Update()
	{
		if (breathe_IN)
		{
			beginTime += Time.deltaTime;
		}
		if (method_IN)
		{
			BreatheIn();
			method_IN = false;
		}
		if (beginTime >= 2.1f)
		{
			breathe_IN = false;
			breathe_OUT = true;
			method_OUT = true;
		}
		if (breathe_OUT)
		{
			beginTime -= Time.deltaTime;
		}
		if (method_OUT)
		{
			BreatheOut();
			method_OUT = false;
		}
		if (beginTime <= 0f)
		{
			breathe_IN = true;
			breathe_OUT = false;
			method_IN = true;
		}
	}

	private void BreatheIn()
	{
		base.transform.DOLocalMoveY(MoveY, m_anmationTim).SetEase(Ease.InOutQuad);
	}

	private void BreatheOut()
	{
		base.transform.DOLocalMoveY(0f, m_anmationTim).SetEase(Ease.InOutQuad);
	}
}

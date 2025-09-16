using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AvatarAnamtion : MonoBehaviour
{
	private float beginTime;

	private bool breathe_IN = true;

	private bool method_IN = true;

	private bool breathe_OUT;

	private bool method_OUT;

	public Image m_body;

	public float m_moveY = 12f;

	private float MoveY;

	public float m_anmationTimes = 1.5f;

	private float m_anmationTim;

	private void OnValidate()
	{
		m_anmationTim = m_anmationTimes;
		MoveY = m_moveY;
	}

	private void Awake()
	{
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

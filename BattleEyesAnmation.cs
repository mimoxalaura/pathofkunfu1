using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BattleEyesAnmation : MonoBehaviour
{
	public Image m_showImage;

	private float m_frame_time = 2f;

	private float m_palyer_time = 0.08f;

	private Sprite[] m_sprite_arr = new Sprite[4];

	private bool isCanShow;

	private void OnEnable()
	{
		if (isCanShow)
		{
			StopCoroutine("DoAnmationLoop");
			StartCoroutine("DoAnmationLoop");
		}
	}

	public void InitData(Sprite[] sprites)
	{
		m_sprite_arr = sprites;
	}

	public void ShowAnmation(bool show)
	{
		isCanShow = false;
		StopCoroutine("DoAnmationLoop");
		if (show && m_sprite_arr != null)
		{
			isCanShow = true;
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine("DoAnmationLoop");
			}
		}
	}

	private IEnumerator DoAnmationLoop()
	{
		while (true)
		{
			for (int k = 0; k < m_sprite_arr.Length; k++)
			{
				m_showImage.sprite = m_sprite_arr[k];
				m_showImage.SetNativeSize();
				yield return new WaitForSeconds(m_palyer_time);
			}
			m_showImage.sprite = m_sprite_arr[0];
			m_showImage.SetNativeSize();
			yield return new WaitForSeconds(m_frame_time);
		}
	}
}

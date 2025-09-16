using System;
using ActionFrame.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class GrayBtn : MonoBehaviour
{
	public NeedGreyEvent Type;

	private Image img;

	private void Start()
	{
		img = GetComponent<Image>();
		switch (Type)
		{
		case NeedGreyEvent.GongjianGedang:
		{
			foreach (ESkeletonAnimation item in CheckBoxCollider.m_CurSceneSkeleton)
			{
				if (item.IsPlayer && (item.battleDataBehaviour.battleData.WeaponType == 12 || item.battleDataBehaviour.battleData.WeaponType == 6))
				{
					Singleton<NpcManager>.Instance.AllImageTextHui(base.transform);
				}
			}
			break;
		}
		case NeedGreyEvent.Huoqiang:
			try
			{
				BattleARPG.Instance.DelayDoSomething(0.5f, delegate
				{
				});
				break;
			}
			catch (Exception)
			{
				break;
			}
		case NeedGreyEvent.None:
			break;
		}
	}
}

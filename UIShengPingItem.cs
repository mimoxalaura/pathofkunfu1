using System.Collections.Generic;
using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class UIShengPingItem : ViewMonoBehaviour, ICell
{
	[SerializeField]
	[BindField("touLeftDan")]
	private Transform m_touLeftDanTran;

	[SerializeField]
	[BindField("touLeftDan/CommonRoleAvatarF")]
	private SetRoleAvatar m_touLeftDanTranItem;

	[SerializeField]
	[BindField("touLeftDou")]
	private Transform m_touLeftDouTran;

	[SerializeField]
	[BindField("touLeftDou/CommonRoleAvatarF")]
	private SetRoleAvatar m_touLeftDouTranItem;

	[SerializeField]
	[BindField("touRightDan")]
	private Transform m_touRightDanTran;

	[SerializeField]
	[BindField("touRightDan/CommonRoleAvatarF")]
	private SetRoleAvatar m_touRightDanTranItem;

	[SerializeField]
	[BindField("touRightDou")]
	private Transform m_touRightDouTran;

	[SerializeField]
	[BindField("touRightDou/CommonRoleAvatarF")]
	private SetRoleAvatar m_touRightDouTranItem;

	[SerializeField]
	[BindField("Timer")]
	private Text m_timer;

	[SerializeField]
	[BindField("Tip")]
	private Text m_tip;

	private List<string> avatarDataName = new List<string>();

	private List<GameObject> m_allObjList = new List<GameObject>();

	public void SetUIData(string[] data, int index)
	{
		if (data == null || data.Length < 3)
		{
			Debug.LogError("生平数据错误!===");
			return;
		}
		if (data.Length > 3)
		{
			avatarDataName.Clear();
			for (int i = 0; i < data.Length; i++)
			{
				if (i > 1)
				{
					avatarDataName.Add(data[i]);
				}
			}
			if (index % 2 == 0)
			{
				m_allObjList.ClearObjList();
				for (int j = 0; j < avatarDataName.Count; j++)
				{
					GameObject gameObject = Object.Instantiate(m_touRightDouTranItem.gameObject);
					gameObject.GetComponent<SetRoleAvatar>().SetData(avatarDataName[j], RoleAvatarShowStrle.HeadFrame_6);
					gameObject.transform.SetParent(m_touRightDouTran, worldPositionStays: false);
					gameObject.SetActive(value: true);
					m_allObjList.Add(gameObject);
				}
			}
			else
			{
				m_allObjList.ClearObjList();
				for (int k = 0; k < avatarDataName.Count; k++)
				{
					GameObject gameObject2 = Object.Instantiate(m_touLeftDouTranItem.gameObject);
					gameObject2.GetComponent<SetRoleAvatar>().SetData(avatarDataName[k], RoleAvatarShowStrle.HeadFrame_6);
					gameObject2.transform.SetParent(m_touLeftDouTran, worldPositionStays: false);
					gameObject2.SetActive(value: true);
					m_allObjList.Add(gameObject2);
				}
			}
		}
		else if (index % 2 == 0)
		{
			m_touRightDanTranItem.SetData(data[2], RoleAvatarShowStrle.HeadFrame_6);
			m_touRightDanTranItem.gameObject.SetActive(value: true);
		}
		else
		{
			m_touLeftDanTranItem.SetData(data[2], RoleAvatarShowStrle.HeadFrame_6);
			m_touLeftDanTranItem.gameObject.SetActive(value: true);
		}
		m_timer.text = data[0];
		m_tip.text = data[1];
	}
}

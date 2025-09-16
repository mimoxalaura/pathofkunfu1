using IEvent;
using UnityEngine;

public static class GetAwardPigeonMsgContentHandler
{
	private static UIGetAwardPigeonMsgContent content;

	public static void Bind()
	{
		EventSystem.Bind<PigeonMsg, UIPigeonMsg, Transform>(EventName.RefreshPigeonMsgContent, OnRefreshPigeonMsgContent);
	}

	public static void UnBind()
	{
		EventSystem.UnBind<PigeonMsg, UIPigeonMsg, Transform>(EventName.RefreshPigeonMsgContent, OnRefreshPigeonMsgContent);
		if (content != null)
		{
			Object.Destroy(content.gameObject);
			content = null;
		}
	}

	private static void OnRefreshPigeonMsgContent(PigeonMsg msg, UIPigeonMsg uiPigeonMsg, Transform contentParent)
	{
		if (msg.type != PigeonMsg.Type.GetAward)
		{
			if (content != null)
			{
				content.gameObject.SetActive(value: false);
			}
			return;
		}
		if (content == null)
		{
			content = Object.Instantiate(MonoSingleton<ResManager>.Instance.GetObjByName("UIGetAwardPigeonMsgContent"), contentParent).GetComponent<UIGetAwardPigeonMsgContent>();
		}
		else
		{
			content.gameObject.SetActive(value: true);
		}
		content.RefreshView(msg, uiPigeonMsg);
	}
}

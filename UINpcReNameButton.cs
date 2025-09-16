using UnityEngine;

public class UINpcReNameButton : MonoBehaviour
{
	private NPCData npc;

	public void SetNpcData(NPCData npc)
	{
		this.npc = npc;
		UpdateReNameButton();
	}

	private void Awake()
	{
		ButtonExtension.Get(base.gameObject).RemoveAllClick();
		ButtonExtension.Get(base.gameObject).AddClick(OnClick);
		GameObject go = base.transform.parent.gameObject;
		ButtonExtension.Get(go).RemoveAllClick();
		ButtonExtension.Get(go).AddClick(OnClick);
	}

	private void OnClick()
	{
		if (NeedShow())
		{
			string textByKey = Singleton<LanguageManager>.Instance.GetTextByKey("Spawn_NpcReNamedTitle");
			string empty = string.Empty;
			UINpcNamed.OpenView(npc, OnReName, textByKey, empty, showCanelTip: false);
		}
	}

	private void OnReName(string nameX, string nameM)
	{
		if (npc != null)
		{
			npc.ReName(nameX, nameM);
		}
	}

	private void UpdateReNameButton()
	{
		base.gameObject.SetActive(NeedShow());
	}

	private bool NeedShow()
	{
		if (npc != null)
		{
			return npc.CanReName();
		}
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}

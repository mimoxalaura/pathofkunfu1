using UnityEngine;
using UnityEngine.UI;

public class MapSkillTask : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("tip1")]
	private Text text_tip1;

	[SerializeField]
	[BindField("tip2")]
	private Text text_tip2;

	[SerializeField]
	[BindField("tip3")]
	private Text text_tip3;

	public void SetUIData(string tip1, string tip2, string tip3)
	{
		text_tip1.text = tip1;
		text_tip2.text = tip2;
		text_tip3.text = tip3;
	}
}

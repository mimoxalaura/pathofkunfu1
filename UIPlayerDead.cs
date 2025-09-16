using UnityEngine;
using UnityEngine.UI;

public class UIPlayerDead : ViewMonoBehaviour
{
	[SerializeField]
	[BindField("ButtonSave")]
	private Button buttonSave;

	private void Start()
	{
		buttonSave.onClick.AddListener(delegate
		{
			Singleton<GDataManager>.Instance.ExitGame();
		});
	}
}

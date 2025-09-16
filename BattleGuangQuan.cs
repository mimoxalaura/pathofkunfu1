using ActionFrame.Runtime;
using UnityEngine;

public class BattleGuangQuan : MonoBehaviour
{
	public GameObject red;

	public GameObject green;

	public GameObject blue;

	private ESkeletonAnimation heroEsk;

	private SpriteRenderer render;

	public void SetGuangQuanShow(int style, ESkeletonAnimation hero)
	{
		switch (style)
		{
		case 1:
			blue.SetActive(value: true);
			render = blue.GetComponent<SpriteRenderer>();
			break;
		case 2:
			green.SetActive(value: true);
			render = green.GetComponent<SpriteRenderer>();
			break;
		case 3:
			red.SetActive(value: true);
			render = red.GetComponent<SpriteRenderer>();
			break;
		default:
			blue.SetActive(value: true);
			render = blue.GetComponent<SpriteRenderer>();
			break;
		}
		heroEsk = hero;
	}

	public void Update()
	{
		if (!(render == null) && !(heroEsk == null) && (blue.activeInHierarchy || green.activeInHierarchy || red.activeInHierarchy))
		{
			render.sortingOrder = heroEsk.GetComponent<Renderer>().sortingOrder - 1;
		}
	}
}

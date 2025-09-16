using UnityEngine;
using UnityEngine.UI;

public class UIMode : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	public Dropdown[] dropdowns;

	public InputField[] inputFields;

	private Transform _transform;

	private GameObject _gameObject;

	protected void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
	}

	protected void OnDestroy()
	{
		_transform = null;
		_gameObject = null;
	}
}

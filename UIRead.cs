using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIRead : MonoBehaviour
{
	public Transform[] transforms;

	public GameObject[] objs;

	public Text[] texts;

	public Button[] buttons;

	public Image[] images;

	[SerializeField]
	private BookPro bookPro;

	private Transform _transform;

	private GameObject _gameObject;

	private CanvasGroup canvasGroup;

	private bool isOnClose;

	private int pageIndex;

	private int pageSize;

	private int tempCount = 1;

	private int tempArrayLength = 1;

	private string nameLeftPage;

	private string nameRightPage;

	private Transform transBook;

	private Text textContent;

	private Transform transTemp;

	private Paper paper;

	private string strTemp;

	private RectTransform rectTransformTemp;

	private AutoFlip autoFlip;

	private float flipPageTime = 1.03f;

	private void Awake()
	{
		_transform = base.transform;
		_gameObject = base.gameObject;
		canvasGroup = GetComponent<CanvasGroup>();
		bookPro.action_OnStartDragBook = OnStartDragBook;
		bookPro.action_OnUpdateBookPage = OnUpdateBookPage;
	}

	private void OnDestroy()
	{
		rectTransformTemp = null;
		strTemp = null;
		paper = null;
		nameLeftPage = null;
		nameRightPage = null;
		textContent = null;
		transTemp = null;
		transBook = null;
		_transform = null;
		_gameObject = null;
	}

	public void OnClose()
	{
		UIManager.Instance.CloseUI("UIRead");
		UIManager.Instance.CloseAllPopWinItems();
	}

	private void OnEnable()
	{
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
			DOTween.To(() => canvasGroup.alpha, delegate(float value)
			{
				canvasGroup.alpha = value;
			}, 1f, 1f);
		}
	}

	private void OnDisable()
	{
		isOnClose = false;
	}

	private void OnStartDragBook()
	{
		HidePageBtn();
	}

	private void OnUpdateBookPage()
	{
		ShowPageBtn();
	}

	private void InitData()
	{
		if (nameLeftPage == null)
		{
			nameLeftPage = bookPro.LeftPageTransform.name;
			nameRightPage = bookPro.RightPageTransform.name;
			transTemp = Object.Instantiate(bookPro.LeftPageTransform);
			ObjectPool.Instance.PutObjToPool(transTemp, nameLeftPage);
			transTemp = Object.Instantiate(bookPro.RightPageTransform);
			ObjectPool.Instance.PutObjToPool(transTemp, nameRightPage);
			transBook = bookPro.transform;
			PoolManager.Instance.GetPool<Paper>().SetResetAction(delegate(Paper data)
			{
				data.Back = null;
				data.Front = null;
			});
		}
	}

	public void ShowText(string content, Text textTemp = null)
	{
		content = content.Replace("/n", "\n");
		HidePageBtn();
		InitData();
		if (texts.Length == 0)
		{
			return;
		}
		string[] array = null;
		array = ((!(textTemp != null)) ? texts[0].GetPageStrArray(content, _transform) : textTemp.GetPageStrArray(content, _transform));
		tempCount = bookPro.papers.Count;
		tempArrayLength = array.Length;
		pageSize = Mathf.CeilToInt((float)(array.Length + 2) * 0.5f);
		if (tempCount > pageSize)
		{
			Debug.LogErrorFormat("回收tempCount:{0} pageSize:{1}", tempCount, pageSize);
			int num = 0;
			for (int num2 = tempCount - pageSize - 1; num2 >= 0; num2--)
			{
				num = num2 + pageSize;
				paper = bookPro.papers[num];
				bookPro.papers.RemoveAt(num);
				if (paper.Front != null)
				{
					ObjectPool.Instance.PutObjToPool(paper.Front.transform, nameRightPage);
				}
				if (paper.Back != null)
				{
					ObjectPool.Instance.PutObjToPool(paper.Back.transform, nameLeftPage);
				}
			}
		}
		pageIndex = -1;
		tempCount = bookPro.papers.Count;
		for (int i = 0; i < pageSize; i++)
		{
			if (i < tempCount)
			{
				paper = bookPro.papers[i];
			}
			else
			{
				paper = PoolManager.Instance.GetPool<Paper>().Pop();
				bookPro.papers.Add(paper);
			}
			if (paper.Front == null)
			{
				transTemp = ObjectPool.Instance.GetObjByName(nameRightPage);
				transTemp.localPosition = bookPro.RightPageTransform.localPosition;
				transTemp.SetParent(transBook, worldPositionStays: false);
				transTemp.gameObject.SetActive(value: true);
				paper.Front = transTemp.gameObject;
			}
			if (paper.Back == null)
			{
				transTemp = ObjectPool.Instance.GetObjByName(nameLeftPage);
				transTemp.localPosition = bookPro.LeftPageTransform.localPosition;
				transTemp.SetParent(transBook, worldPositionStays: false);
				transTemp.gameObject.SetActive(value: true);
				paper.Back = transTemp.gameObject;
			}
			rectTransformTemp = paper.Front.GetComponent<RectTransform>();
			textContent = rectTransformTemp.Find("TextContent").GetComponent<Text>();
			if (pageIndex == -1 || pageIndex >= tempArrayLength)
			{
				strTemp = string.Empty;
			}
			else
			{
				strTemp = array[pageIndex];
			}
			textContent.text = strTemp;
			pageIndex++;
			rectTransformTemp = paper.Back.GetComponent<RectTransform>();
			textContent = rectTransformTemp.Find("TextContent").GetComponent<Text>();
			if (pageIndex == -1 || pageIndex >= tempArrayLength)
			{
				strTemp = string.Empty;
			}
			else
			{
				strTemp = array[pageIndex];
			}
			textContent.text = strTemp;
			pageIndex++;
		}
		bookPro.CurrentPaper = 1;
		bookPro.StartFlippingPaper = 1;
		bookPro.EndFlippingPaper = pageSize - 1;
		ShowPageBtn();
	}

	private void Start()
	{
		if (autoFlip == null)
		{
			autoFlip = bookPro.GetComponent<AutoFlip>();
			autoFlip.PageFlipTime = 0.4f;
		}
	}

	public void ShowActivePageBtn()
	{
		HidePageBtn();
	}

	private void ShowPageBtn()
	{
		buttons[0].enabled = true;
		buttons[1].enabled = true;
		if (!(bookPro == null))
		{
			objs[0].SetActive(bookPro.currentPaper > 1);
			objs[1].SetActive(bookPro.currentPaper + 1 < pageSize);
		}
	}

	private void HidePageBtn()
	{
		objs[0].SetActive(value: false);
		objs[1].SetActive(value: false);
	}
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class WordShowEffect : BaseMeshEffect
{
	public enum WordEffect
	{
		NULL,
		WHOLE_WORD,
		LEFT_TO_RIGHT
	}

	[Tooltip("每个字的动画执行时间")]
	public float EachEffectTime = 0.5f;

	[Tooltip("每隔多久刷新一次mesh")]
	public float UpdateMeshTime = 0.1f;

	[Tooltip("选择动画模式")]
	public WordEffect WordEffectMode;

	private int _currentWordIndex = 1;

	private float _updateWordTime;

	private Text _text;

	private int _updateNum;

	private string _oldText;

	private int _wordUpdateTimes;

	private float _alphaOffset;

	private WordAlphaEffectBase _wordAlphaEffect;

	private Action _onComplete;

	public bool IsRunning { get; private set; }

	protected override void Awake()
	{
		InitData();
		_text = GetComponent<Text>();
	}

	private void Update()
	{
		if (!IsRunning || !(Time.time - _updateWordTime > UpdateMeshTime))
		{
			return;
		}
		_updateWordTime = Time.time;
		if (_updateNum == _wordUpdateTimes)
		{
			if (_currentWordIndex < _text.text.Length)
			{
				_currentWordIndex++;
				_updateNum = 0;
			}
			else
			{
				IsRunning = false;
				if (_onComplete != null)
				{
					_onComplete();
				}
				Debug.Log("end");
				base.enabled = false;
			}
		}
		_updateNum++;
		base.graphic.SetVerticesDirty();
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (IsActive())
		{
			if (_oldText != _text.text)
			{
				_oldText = _text.text;
				Run();
			}
			if (_wordAlphaEffect != null)
			{
				_wordAlphaEffect.ModifyMesh(vh, _currentWordIndex, _updateNum);
			}
		}
	}

	private void InitData()
	{
		_updateWordTime = Time.time;
		_currentWordIndex = 1;
		_updateNum = 0;
		_wordUpdateTimes = Mathf.CeilToInt(EachEffectTime / UpdateMeshTime);
		_alphaOffset = 1f / (float)_wordUpdateTimes;
		InitEffectMode();
		if (_wordAlphaEffect != null)
		{
			_wordAlphaEffect.Init(_alphaOffset, _wordUpdateTimes);
		}
	}

	private void InitEffectMode()
	{
		switch (WordEffectMode)
		{
		case WordEffect.NULL:
			_wordAlphaEffect = new NullEffect();
			break;
		case WordEffect.WHOLE_WORD:
			_wordAlphaEffect = new ChangeWholeWordAlpha();
			break;
		case WordEffect.LEFT_TO_RIGHT:
			_wordAlphaEffect = new LeftToRightAlpha();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void AddCompleteListener(Action complete)
	{
		_onComplete = complete;
	}

	public void ChangeEffectMode(WordEffect mode)
	{
		WordEffectMode = mode;
		InitData();
	}

	public void ChangeContent(string content, float delayTime = 1f)
	{
		Stop();
		StopAllCoroutines();
		StartCoroutine(Wait(content, delayTime));
	}

	private IEnumerator Wait(string content, float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		_text.text = content;
	}

	public void Run()
	{
		InitData();
		IsRunning = WordEffectMode != WordEffect.NULL;
	}

	public void Stop()
	{
		_currentWordIndex = _text.text.Length;
		_updateNum = _wordUpdateTimes;
	}
}

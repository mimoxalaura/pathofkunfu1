using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardUtil : MonoBehaviour
{
	public Canvas canvas;

	public List<InputField> inputFieldsInSection;

	private bool isInputFieldFocused;

	private Vector2 screenPosUnscaled = Vector2.zero;

	private int targetDifference;

	private RectTransform _transform;

	private void Start()
	{
		_transform = GetComponent<RectTransform>();
	}

	private void LateUpdate()
	{
		foreach (InputField item in inputFieldsInSection)
		{
			if (item.isFocused)
			{
				if (!isInputFieldFocused)
				{
					screenPosUnscaled = RectTransformUtility.WorldToScreenPoint(null, item.GetComponent<RectTransform>().position);
					isInputFieldFocused = true;
				}
				targetDifference = (int)(((float)GetKeyboardHeight() + item.GetComponent<RectTransform>().sizeDelta.y / 2f + (float)Screen.height * 0.1f - screenPosUnscaled.y) / canvas.scaleFactor);
			}
		}
		if (targetDifference >= 0)
		{
			_transform.offsetMax = new Vector2(_transform.offsetMax.x, Mathf.Lerp(_transform.offsetMax.y, targetDifference, 0.15f));
			_transform.offsetMin = new Vector2(_transform.offsetMin.x, Mathf.Lerp(_transform.offsetMin.y, targetDifference, 0.15f));
		}
	}

	public void ResetInputFieldPosition()
	{
		_transform.offsetMax = new Vector2(_transform.offsetMax.x, Mathf.Lerp(_transform.offsetMax.y, 0f, 0.15f));
		_transform.offsetMin = new Vector2(_transform.offsetMin.x, Mathf.Lerp(_transform.offsetMin.y, 0f, 0.15f));
		isInputFieldFocused = false;
		targetDifference = 0;
	}

	public static int GetKeyboardHeight()
	{
		return 0;
	}
}

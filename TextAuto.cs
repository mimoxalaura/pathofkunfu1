using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TextAuto : MonoBehaviour
{
	[Header("目标绑定")]
	[Tooltip("拖拽包含目标方法的游戏物体")]
	public GameObject targetObject;

	[Tooltip("目标组件的完整类型名称\n(示例: MyNamespace.UIComponents+CounterPanel)")]
	public string componentTypeName;

	[Header("方法配置")]
	[Tooltip("返回字符串的无参方法名")]
	public string methodName = "GetText";

	[Header("调试")]
	[SerializeField]
	private string currentValue;

	[SerializeField]
	private string lastError;

	private Text targetText;

	private Func<string> cachedMethod;

	private MonoBehaviour targetComponent;

	private void Reset()
	{
		targetText = GetComponent<Text>();
		if (targetText != null && string.IsNullOrEmpty(methodName))
		{
			methodName = "GetText";
		}
	}

	private void Start()
	{
		InitializeBinder();
	}

	private void Update()
	{
		if (cachedMethod != null)
		{
			try
			{
				currentValue = cachedMethod();
				targetText.text = currentValue;
				lastError = null;
			}
			catch (Exception ex)
			{
				lastError = "调用失败: " + ex.GetType().Name + " - " + ex.Message;
				Debug.LogError(lastError, this);
				base.enabled = false;
			}
		}
	}

	private void InitializeBinder()
	{
		try
		{
			if (ValidateComponents())
			{
				CacheTargetMethod();
			}
		}
		catch (Exception ex)
		{
			lastError = "初始化失败: " + ex.GetType().Name + " - " + ex.Message;
			Debug.LogError(lastError, this);
			base.enabled = false;
		}
	}

	private bool ValidateComponents()
	{
		if (targetObject == null)
		{
			lastError = "目标物体未分配!";
			return false;
		}
		targetText = GetComponent<Text>();
		if (targetText == null)
		{
			lastError = "缺少Text组件!";
			return false;
		}
		if (string.IsNullOrEmpty(componentTypeName))
		{
			lastError = "组件类型未指定!";
			return false;
		}
		Type type = Type.GetType(componentTypeName);
		if (type == null)
		{
			lastError = "无效组件类型: " + componentTypeName;
			return false;
		}
		List<MonoBehaviour> list = targetObject.GetComponents(type).Cast<MonoBehaviour>().ToList();
		if (list.Count == 0)
		{
			lastError = "找不到 " + componentTypeName + " 组件!";
			return false;
		}
		if (list.Count > 1)
		{
			lastError = "存在多个 " + componentTypeName + " 组件，请明确指定!";
			return false;
		}
		targetComponent = list[0];
		return true;
	}

	private void CacheTargetMethod()
	{
		MethodInfo method = targetComponent.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
		if (method == null)
		{
			throw new MissingMethodException("找不到方法 " + methodName + "()");
		}
		if (method.ReturnType != typeof(string))
		{
			throw new ArgumentException("方法返回类型必须为 string (当前为 " + method.ReturnType.Name + ")");
		}
		cachedMethod = (Func<string>)Delegate.CreateDelegate(typeof(Func<string>), targetComponent, method);
	}
}

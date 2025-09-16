using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class InspectorShow : PropertyAttribute
{
	public string label;

	public InspectorShow(string label)
	{
		this.label = label;
	}
}

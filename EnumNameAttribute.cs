using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class EnumNameAttribute : PropertyAttribute
{
	public string name;

	public new int[] order = new int[0];

	public EnumNameAttribute(string name)
	{
		this.name = name;
	}

	public EnumNameAttribute(string label, params int[] order)
	{
		name = label;
		this.order = order;
	}
}

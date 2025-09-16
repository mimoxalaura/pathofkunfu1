using UnityEngine;

public class BindFieldAttribute : PropertyAttribute
{
	public string Path;

	public BindFieldAttribute(string path)
	{
		Path = path;
	}
}

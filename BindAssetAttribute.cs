using UnityEngine;

public class BindAssetAttribute : PropertyAttribute
{
	public string Path;

	public BindAssetAttribute(string path)
	{
		Path = path;
	}
}

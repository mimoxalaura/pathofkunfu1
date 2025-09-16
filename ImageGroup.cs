using UnityEngine;
using UnityEngine.UI;

public class ImageGroup : MonoBehaviour
{
	public UnitySerializedDictionary<string, Sprite> dic;

	public void Set(string name)
	{
		if (dic.ContainsKey(name))
		{
			GetComponent<Image>().sprite = dic[name];
			GetComponent<Image>().SetNativeSize();
		}
	}

	public void Set(int name)
	{
		if (dic.ContainsKey(name.ToString()))
		{
			Set(name.ToString());
		}
	}
}

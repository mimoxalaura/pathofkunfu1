using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TestSpriteLoad : MonoBehaviour
{
	public string path = "10002.jpg";

	public bool ab;

	public SpriteRenderer sr;

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
		if (ab)
		{
			StartCoroutine(LoadAb(path, delegate(Sprite sprite)
			{
				sr.sprite = sprite;
			}));
		}
		else
		{
			StartCoroutine(LoadImage(path, delegate(Sprite sprite)
			{
				sr.sprite = sprite;
			}));
		}
	}

	private IEnumerator LoadImage(string url, Action<Sprite> callback)
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
		yield return unityWebRequest.SendWebRequest();
		if (unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			Texture2D texture2D = new Texture2D(16, 16, TextureFormat.ASTC_10x10, mipChain: false);
			texture2D.LoadImage(unityWebRequest.downloadHandler.data, markNonReadable: true);
			Sprite obj = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, Vector4.zero, generateFallbackPhysicsShape: false);
			callback?.Invoke(obj);
		}
		else
		{
			Debug.LogErrorFormat("_DownloadImage unityWebRequest.error {0} url:{1}", unityWebRequest.error, url);
			callback?.Invoke(null);
		}
		unityWebRequest.Dispose();
	}

	private IEnumerator LoadAb(string url, Action<Sprite> callback)
	{
		url = url.ToLower();
		string text = "";
		if (url.Contains("resdata"))
		{
			text = "resdata";
		}
		else if (url.Contains("res"))
		{
			text = "res";
		}
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = url.Split(text);
			string[] array2 = (Application.streamingAssetsPath + "/resdata" + array[1]).Split('.');
			Sprite sprite = AssetBundleManager.LoadAbAsset<Sprite>(array2[0]);
			if (sprite == null)
			{
				StartCoroutine(LoadAsyncCoroutine(array2[0], callback, url.Contains("gmapdata")));
			}
			else
			{
				callback?.Invoke(sprite);
			}
		}
		yield return null;
	}

	private IEnumerator LoadAsyncCoroutine<T>(string path, Action<T> callback, bool isMap = false) where T : UnityEngine.Object
	{
		string url = path.ToLower() + ".unity3d";
		if (AssetBundleManager.AbIsDownIng(url))
		{
			do
			{
				yield return null;
			}
			while (AssetBundleManager.AbIsDownIng(url));
			T obj = AssetBundleManager.LoadAbAsset<T>(path);
			callback?.Invoke(obj);
			yield break;
		}
		AssetBundleCreateRequest abcr = AssetBundle.LoadFromFileAsync(url, 0u, 6uL);
		AssetBundleManager.AddAbIsDownIng(url);
		yield return abcr;
		if ((bool)abcr.assetBundle)
		{
			string fileName = AssetBundleManager.GetFileName(path);
			T obj = abcr.assetBundle.LoadAsset(fileName, typeof(T)) as T;
			callback?.Invoke(obj);
			AssetBundleManager.RemoveAbIsDownIng(url);
			AssetBundleManager.AddAssetBundle(url, abcr.assetBundle, isMap);
		}
		else
		{
			Debug.LogError("加载错误==" + url);
			callback?.Invoke(null);
		}
	}
}

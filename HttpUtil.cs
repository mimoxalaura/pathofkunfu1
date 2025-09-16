using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using GMap;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class HttpUtil : MonoBehaviour
{
	public static HttpUtil Instance;

	public static bool prelayerImageNoAB = true;

	private Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public void DownloadPrefabsAb(string url, Action<GameObject> callback)
	{
		string[] array = url.Split('.');
		string text = array[0];
		if (array.Length > 2)
		{
			text = array[0] + "." + array[1];
		}
		GameObject gameObject = AssetBundleManager.LoadAbPrefabs(text);
		if (gameObject == null)
		{
			StartCoroutine(LoadAsyncPrefabsCoroutine(text, callback));
		}
		else
		{
			callback?.Invoke(gameObject);
		}
	}

	private IEnumerator LoadAsyncPrefabsCoroutine(string path, Action<GameObject> callback)
	{
		string url = path.ToLower() + ".unity3d";
		if (AssetBundleManager.AbIsDownIng(url))
		{
			do
			{
				yield return null;
			}
			while (AssetBundleManager.AbIsDownIng(url));
			GameObject obj = AssetBundleManager.LoadAbPrefabs(path);
			callback?.Invoke(obj);
			yield break;
		}
		AssetBundleCreateRequest abcr = AssetBundle.LoadFromFileAsync(url);
		AssetBundleManager.AddAbIsDownIng(url);
		yield return abcr;
		if ((bool)abcr.assetBundle)
		{
			string fileName = AssetBundleManager.GetFileName(path);
			GameObject obj = abcr.assetBundle.LoadAsset(fileName, typeof(GameObject)) as GameObject;
			callback?.Invoke(obj);
			AssetBundleManager.RemoveAbIsDownIng(url);
			AssetBundleManager.AddAssetBundle(url, abcr.assetBundle);
		}
		else
		{
			callback?.Invoke(null);
		}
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
		AssetBundleCreateRequest abcr = AssetBundle.LoadFromFileAsync(url);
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

	private Sprite GetCacheSprite(string key)
	{
		spriteCache.TryGetValue(key, out var value);
		if (value?.texture == null)
		{
			return null;
		}
		return value;
	}

	public void ClearSpriteCache()
	{
		spriteCache.Clear();
	}

	public void LoadSprite(string url, Action<Sprite> callback, bool isMap = false, int tryTimes = 3)
	{
		Sprite cacheSprite = GetCacheSprite(url);
		if (cacheSprite != null)
		{
			callback?.Invoke(cacheSprite);
			return;
		}
		DownloadImage(url, delegate(Sprite sprite)
		{
			if (sprite != null)
			{
				if (isMap && sprite.texture.width <= 64 && sprite.texture.height <= 64)
				{
					Debug.LogError("Map load fail, try again " + url);
					if (tryTimes > 0)
					{
						LoadSprite(url, callback, isMap: true, tryTimes--);
						return;
					}
				}
				spriteCache[url] = sprite;
				callback?.Invoke(sprite);
			}
			else
			{
				Debug.LogError("LoadSprite error " + url);
			}
		});
	}

	public void LoadSpriteSheet(string path, SpriteSheet spriteSheet, Action callback)
	{
		string url = Path.Combine(path, $"{spriteSheet.Name}.png");
		bool flag = true;
		foreach (GMap.SpriteData spriteDatum in spriteSheet.SpriteData)
		{
			string key = Path.Combine(path, spriteDatum.Name);
			if (!spriteCache.ContainsKey(key))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			callback?.Invoke();
			return;
		}
		DownloadTexture2D(url, delegate(Texture2D tex)
		{
			if (tex != null)
			{
				foreach (GMap.SpriteData spriteDatum2 in spriteSheet.SpriteData)
				{
					string key2 = Path.Combine(path, spriteDatum2.Name);
					if (!spriteCache.ContainsKey(key2))
					{
						spriteCache[key2] = Sprite.Create(tex, new Rect(spriteDatum2.X, spriteDatum2.Y, spriteDatum2.Width, spriteDatum2.Height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, Vector4.zero, generateFallbackPhysicsShape: false);
						spriteCache[key2].name = tex.name;
					}
				}
			}
			callback?.Invoke();
		});
	}

	public void DownloadTexture2D(string url, Action<Texture2D> callback)
	{
		if (prelayerImageNoAB && url.Contains("resdata") && url.Contains("_images"))
		{
			StartCoroutine(_DownloadTexture2D(url, callback));
			return;
		}
		Debug.LogError("DownloadTexture2D加载路径修改前：" + url);
		string[] array = url.Split('.');
		Debug.LogError("DownloadTexture2D加载路径修改前：" + array[0]);
		string text = array[0].Replace("file://", "");
		Texture2D texture2D = AssetBundleManager.LoadAbAsset<Texture2D>(text);
		if (texture2D == null)
		{
			StartCoroutine(LoadAsyncCoroutine(text, callback, url.Contains("gmapdata")));
		}
		else
		{
			callback?.Invoke(texture2D);
		}
	}

	public void DownloadImage_unAB(string url, Action<Sprite> callback)
	{
		StartCoroutine(_DownloadImage(url, callback));
	}

	public void DownloadTexture_unAB(string url, Action<Texture2D> callback)
	{
		StartCoroutine(_DownloadTexture2D(url, callback));
	}

	public void DownloadImage(string url, Action<Sprite> callback)
	{
		if (MapEditorUI.Instance != null)
		{
			DownloadImage_unAB(url, callback);
			return;
		}
		if (prelayerImageNoAB && url.Contains("resdata") && url.Contains("_images"))
		{
			DownloadImage_unAB(url, callback);
			return;
		}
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
			string[] array = url.Split(text)[1].Split('.');
			string text2 = Application.streamingAssetsPath + "/resdata" + array[0];
			Sprite sprite = AssetBundleManager.LoadAbAsset<Sprite>(text2);
			if (sprite == null)
			{
				StartCoroutine(LoadAsyncCoroutine(text2, callback, url.Contains("gmapdata")));
			}
			else
			{
				callback?.Invoke(sprite);
			}
		}
	}

	private Texture2D TextureToTexture2D(Texture texture)
	{
		if (texture == null)
		{
			return null;
		}
		Texture2D texture2D = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, mipChain: false);
		RenderTexture active = RenderTexture.active;
		RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 32);
		UnityEngine.Graphics.Blit(texture, temporary);
		RenderTexture.active = temporary;
		texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}

	private IEnumerator _DownloadImage(string url, Action<Sprite> callback)
	{
		yield return _DownloadTexture2D(url, delegate(Texture2D texture)
		{
			if (texture != null)
			{
				Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, Vector4.zero, generateFallbackPhysicsShape: false);
				sprite.name = texture.name;
				callback?.Invoke(sprite);
			}
			else
			{
				callback?.Invoke(null);
			}
		});
	}

	private IEnumerator _DownloadTexture2D(string url, Action<Texture2D> callback)
	{
		if (string.IsNullOrEmpty(url))
		{
			callback?.Invoke(null);
			yield return null;
		}
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
		unityWebRequest.certificateHandler = new WebReqSkipCert();
		yield return unityWebRequest.SendWebRequest();
		if (unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			try
			{
				using MemoryStream stream = new MemoryStream(unityWebRequest.downloadHandler.data);
				using Image image = Image.FromStream(stream);
				Texture2D texture2D = ((image.Width % 4 != 0 || image.Height % 4 != 0) ? new Texture2D(16, 16, TextureFormat.RGBA32, mipChain: false) : new Texture2D(16, 16, TextureFormat.DXT1, mipChain: false));
				if (!texture2D.LoadImage(unityWebRequest.downloadHandler.data, markNonReadable: true))
				{
					Debug.LogErrorFormat("Texture2D create error url:{0}", url);
				}
				callback?.Invoke(texture2D);
			}
			catch
			{
				callback?.Invoke(null);
			}
		}
		else
		{
			Debug.LogErrorFormat("_DownloadTexture2D unityWebRequest.error {0} url:{1}", unityWebRequest.error, url);
			callback?.Invoke(null);
		}
		unityWebRequest.Dispose();
	}

	public void DownloadFile(string url, string savePath, Action<bool> callback)
	{
		StartCoroutine(_DownloadFile(url, savePath, callback));
	}

	private IEnumerator _DownloadFile(string url, string savePath, Action<bool> callback)
	{
		UnityWebRequest unityWebRequest = new UnityWebRequest(url, "GET");
		unityWebRequest.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded;charset=utf-8");
		unityWebRequest.downloadHandler = new DownloadHandlerFile(savePath);
		yield return unityWebRequest.SendWebRequest();
		if (unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			callback?.Invoke(obj: true);
		}
		else
		{
			Debug.LogErrorFormat("_DownloadFile unityWebRequest.error {0}", unityWebRequest.error);
			callback?.Invoke(obj: false);
		}
		unityWebRequest.Dispose();
	}

	public void GetData(string url, Dictionary<string, string> dicParams, Action<JObject> callback)
	{
		StartCoroutine(_GetData(url, dicParams, callback));
	}

	public void PostData(string url, Dictionary<string, string> dicRequstHeader, JObject json, Action<JObject> callback)
	{
		StartCoroutine(_PostData(url, dicRequstHeader, json, callback));
	}

	public void PostJsonData(string url, JObject json, Action<JObject> callback)
	{
		StartCoroutine(_PostJsonData(url, json, callback));
	}

	private IEnumerator _GetData(string url, Dictionary<string, string> requestHeader, Action<JObject> callback)
	{
		UnityWebRequest request = UnityWebRequest.Get(url);
		if (requestHeader != null)
		{
			request.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded;charset=utf-8");
			foreach (KeyValuePair<string, string> item in requestHeader)
			{
				request.SetRequestHeader(item.Key, item.Value);
			}
		}
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			JObject obj = JObject.Parse(request.downloadHandler.text);
			callback(obj);
		}
		else
		{
			callback(null);
		}
		request.Dispose();
	}

	private IEnumerator _PostJsonData(string url, JObject json, Action<JObject> callback)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(json.ToString());
		UnityWebRequest request = new UnityWebRequest(url, "POST");
		request.uploadHandler = new UploadHandlerRaw(bytes);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			JObject obj = JObject.Parse(request.downloadHandler.text);
			callback(obj);
		}
		else
		{
			callback(null);
		}
		request.Dispose();
	}

	private IEnumerator _PostData(string url, Dictionary<string, string> dicRequstHeader, JObject json, Action<JObject> callback)
	{
		UnityWebRequest request = new UnityWebRequest(url, "POST");
		if (dicRequstHeader != null)
		{
			request.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded;charset=utf-8");
			foreach (KeyValuePair<string, string> item in dicRequstHeader)
			{
				request.SetRequestHeader(item.Key, item.Value);
			}
		}
		if (json != null)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(json.ToString());
			request.uploadHandler = new UploadHandlerRaw(bytes);
			request.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
		}
		request.downloadHandler = new DownloadHandlerBuffer();
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			JObject obj = JObject.Parse(request.downloadHandler.text);
			callback?.Invoke(obj);
		}
		else
		{
			callback(null);
		}
		request.Dispose();
	}

	public void HttpDownloadTxt(string url, Action<string> callback)
	{
		StartCoroutine(DownloadTxt(url, callback));
	}

	private IEnumerator DownloadTxt(string url, Action<string> callback)
	{
		UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
		yield return unityWebRequest.SendWebRequest();
		if (unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			callback?.Invoke(unityWebRequest.downloadHandler.text);
		}
		else
		{
			Debug.LogErrorFormat("_DownloadImage unityWebRequest.error {0} url:{1}", unityWebRequest.error, url);
			callback?.Invoke(null);
		}
		unityWebRequest.Dispose();
	}
}

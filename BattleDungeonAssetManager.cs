using System;
using System.Collections;
using System.Text;
using Loxodon.Framework.Asynchronous;
using Loxodon.Framework.Bundles;
using Loxodon.Framework.Examples.Bundle;
using Loxodon.Framework.Security.Cryptography;
using UnityEngine;

public class BattleDungeonAssetManager
{
	private IPathInfoParser pathInfoParser;

	private IResources resources;

	private string iv = "7LrW1fICekvqDh20";

	private string key = "a69V4Vj1n91EB2wJ";

	public void Init()
	{
		if (resources == null)
		{
			resources = CreateResources();
		}
	}

	public void OnDestroy()
	{
		if (resources is BundleResources bundleResources)
		{
			bundleResources.Dispose();
		}
	}

	private IResources CreateResources()
	{
		BundleManifest bundleManifest = ((IBundleManifestLoader)new BundleManifestLoader()).Load(BundleUtil.GetReadOnlyDirectory() + BundleSetting.ManifestFilename);
		bundleManifest.ActiveVariants = new string[2] { "", "hd" };
		IStreamDecryptor decryptor = CryptographUtil.GetDecryptor(Algorithm.AES128_CTR_NONE, Encoding.ASCII.GetBytes(key), Encoding.ASCII.GetBytes(iv));
		ILoaderBuilder builder = new CustomBundleLoaderBuilder(new Uri(BundleUtil.GetReadOnlyDirectory()), useCache: false, decryptor);
		pathInfoParser = new AutoMappingPathInfoParser(bundleManifest);
		IBundleManager manager = new BundleManager(bundleManifest, builder);
		return new BundleResources(pathInfoParser, manager);
	}

	public IEnumerator LoadAssetAsync<T>(string assetName, object userdata, Action<IBundle, T, object> callback) where T : UnityEngine.Object
	{
		string bundleName = pathInfoParser.Parse(assetName).BundleName;
		IProgressResult<float, IBundle> bundleProgress = resources.LoadBundle(bundleName);
		while (!bundleProgress.IsDone)
		{
			yield return null;
		}
		if (bundleProgress.Exception != null)
		{
			throw bundleProgress.Exception;
		}
		IBundle bundle = bundleProgress.Result;
		IProgressResult<float, T> assetProgress = bundle.LoadAssetAsync<T>(assetName);
		while (!assetProgress.IsDone)
		{
			yield return null;
		}
		if (assetProgress.Exception != null)
		{
			throw assetProgress.Exception;
		}
		T result = assetProgress.Result;
		callback?.Invoke(bundle, result, userdata);
	}
}

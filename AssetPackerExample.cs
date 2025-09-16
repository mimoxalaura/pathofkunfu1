using System.Collections;
using System.IO;
using DaVikingCode.AssetPacker;
using UnityEngine;
using UnityEngine.UI;

public class AssetPackerExample : MonoBehaviour
{
	public Image anim;

	private AssetPacker assetPacker;

	private void Start()
	{
		CopyPasteFoldersAndPNG(Application.dataPath + "/ThirdPlugins/RuntimeSpriteSheetsGenerator/Demos/Sprites", Application.persistentDataPath);
		string[] files = Directory.GetFiles(Application.persistentDataPath + "/Textures", "*.png");
		assetPacker = GetComponent<AssetPacker>();
		assetPacker.OnProcessCompleted.AddListener(LaunchAnimations);
		assetPacker.AddTexturesToPack(files, 10);
		assetPacker.Process();
	}

	private void LaunchAnimations()
	{
		if (anim != null)
		{
			StartCoroutine(LoadAnimation());
		}
		string path = Application.persistentDataPath + "/Textures";
		DelPNGDir(path);
	}

	private IEnumerator LoadAnimation()
	{
		Sprite[] sprites = assetPacker.GetSprites("walking");
		int i = 0;
		while (i < sprites.Length)
		{
			anim.sprite = sprites[i++];
			yield return new WaitForSeconds(0.1f);
			if (i == sprites.Length)
			{
				i = 0;
			}
		}
	}

	private void CopyPasteFoldersAndPNG(string SourcePath, string DestinationPath)
	{
		string[] directories = Directory.GetDirectories(SourcePath, "*", SearchOption.AllDirectories);
		for (int i = 0; i < directories.Length; i++)
		{
			Directory.CreateDirectory(directories[i].Replace(SourcePath, DestinationPath));
		}
		directories = Directory.GetFiles(SourcePath, "*.png", SearchOption.AllDirectories);
		foreach (string obj in directories)
		{
			File.Copy(obj, obj.Replace(SourcePath, DestinationPath), overwrite: true);
		}
	}

	private void DelPNGDir(string path)
	{
		FileUtil.DeleteDirectory(path);
	}
}

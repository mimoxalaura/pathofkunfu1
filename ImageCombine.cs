using System.Collections.Generic;
using UnityEngine;

public class ImageCombine : MonoBehaviour
{
	[SerializeField]
	private Texture2D[] texture2Ds;

	[SerializeField]
	private Texture2D texture2D;

	private Rect[] rects;

	private string savePath;

	private void Start()
	{
	}

	private void OnGUI()
	{
		GUILayout.BeginVertical();
		if (GUI.Button(new Rect(new Vector2(100f, 100f), Vector2.one * 100f), "button"))
		{
			if (texture2D == null)
			{
				texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
			}
			if (savePath == null)
			{
				savePath = Application.dataPath + "/saveImage.png";
			}
			if (texture2Ds != null && texture2Ds.Length != 0)
			{
				List<Picture> list = ImageUtil.PackSprites(new List<Texture2D>(texture2Ds), 2048, 2);
				if (list != null)
				{
					Picture picture = null;
					for (int i = 0; i < list.Count; i++)
					{
						picture = list[i];
						picture.name = $"saveImage_{i:D4}";
						FileUtil.SaveFile($"{Application.dataPath}/{picture.name}.png", picture.texture.EncodeToPNG());
					}
				}
			}
		}
		GUILayout.EndVertical();
		GUILayout.BeginVertical();
		if (GUI.Button(new Rect(new Vector2(Screen.width / 2, Screen.height / 2), Vector2.one * 100f), "button2") && texture2Ds != null && texture2Ds.Length != 0)
		{
			List<SpriteData> spriteDatas = null;
			texture2Ds[0].SplitToTexture(2048, out spriteDatas);
		}
		GUILayout.EndVertical();
	}

	private void Update()
	{
	}
}

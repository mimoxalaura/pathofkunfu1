using UnityEngine;
using UnityEngine.UI;

public class TmpTest_huiyi_240615_1 : MonoBehaviour
{
	public Material waveTransitionMaterial;

	public Image targetImage;

	public float duration = 2f;

	private float timeElapsed;

	private Material imageMaterialInstance;

	private void OnEnable()
	{
		if (waveTransitionMaterial == null || targetImage == null)
		{
			Debug.LogError("Please assign a WaveTransitionMaterial and Target Image.");
			base.enabled = false;
		}
		else
		{
			imageMaterialInstance = Object.Instantiate(waveTransitionMaterial);
			targetImage.material = imageMaterialInstance;
		}
	}

	private void Update()
	{
		if (timeElapsed < duration)
		{
			timeElapsed += Time.deltaTime;
			float value = Mathf.Clamp01(timeElapsed / duration);
			imageMaterialInstance.SetFloat("_Progress", value);
		}
	}
}

using UnityEngine;
using UnityEngine.UI;

public class FlashEffect : MonoBehaviour
{
	public Image flashImage;

	public Color flashColor = new Color(1f, 0f, 0f, 0.5f);

	public float flashSpeed = 1f;

	private bool isFlashing;

	private float flashTimer;

	private void Update()
	{
		if (isFlashing)
		{
			flashTimer += Time.deltaTime * flashSpeed;
			float t = Mathf.PingPong(flashTimer, 1f);
			Color color = Color.Lerp(flashColor, Color.clear, t);
			flashImage.color = color;
			if (flashTimer > 1f)
			{
				flashTimer = 0f;
				isFlashing = false;
			}
		}
	}

	public void StartFlash()
	{
		isFlashing = true;
	}
}

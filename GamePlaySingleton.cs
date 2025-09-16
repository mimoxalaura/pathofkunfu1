using UnityEngine;

public abstract class GamePlaySingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				instance = (T)Object.FindObjectOfType(typeof(T));
				if (instance == null)
				{
					GameObject gameObject = GameObject.Find("GamePlay");
					if (gameObject == null)
					{
						gameObject = new GameObject("GamePlay");
					}
					instance = gameObject.AddComponent<T>();
				}
				if (instance == null)
				{
					Debug.LogError("An instance of " + typeof(T)?.ToString() + " is needed in the scene, but there is none.");
				}
			}
			return instance;
		}
	}

	protected virtual void Awake()
	{
	}

	protected virtual void OnDestroy()
	{
	}
}

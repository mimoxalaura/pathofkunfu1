using System;
using System.Collections.Generic;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UIMapPath : MonoBehaviour
{
	public Transform role;

	public UIMapDragandDrop uiMapDragand;

	public GameObject pointPrefab;

	public GameObject transition;

	public SetRoleAvatar roleAvatar;

	public List<UIMapPoint> mapPoint;

	public Sprite[] pointSprites;

	private SkeletonGraphic roleSpine;

	private List<GameObject> pointObj = new List<GameObject>();

	private List<Vector3> pathPos = new List<Vector3>();

	private int posIndex;

	private void Awake()
	{
		roleSpine = role.Find("spine").GetComponent<SkeletonGraphic>();
	}

	private void OnEnable()
	{
		if (!(MapManager.Instance == null))
		{
			roleAvatar.SetData(Singleton<GDataManager>.Instance.playerData.avatarData, RoleAvatarShowStrle.HeadFrame_3);
			this.DelayDoSomething(0f, SetRolePos);
			roleSpine.timeScale = 0.1f;
		}
	}

	private void SetRolePos()
	{
		role.localPosition = GetPathSpawnPos(MapManager.Instance.GetCurrMapId());
	}

	private Vector3 GetPathSpawnPos(int mapId)
	{
		return UIManager.Instance.GetUI<UIMap>().GetCityPos(mapId);
	}

	public void StartDrawPath(int curId, int tarId, List<int> paths, int costDay, Action callback)
	{
		uiMapDragand.LockOperate(delegate
		{
			posIndex = 0;
			pathPos.Clear();
			pointObj.Clear();
			for (int i = 0; i < paths.Count; i++)
			{
				int num = paths[i];
				Transform[] point = GetPoint(Mathf.Abs(num));
				if (num > 0)
				{
					for (int j = 0; j < point.Length; j++)
					{
						pathPos.Add(point[j].localPosition);
						pointObj.Add(CreatePointObject(point[j], j));
					}
				}
				else
				{
					for (int num2 = point.Length - 1; num2 >= 0; num2--)
					{
						pathPos.Add(point[num2].localPosition);
						pointObj.Add(CreatePointObject(point[num2], num2));
					}
				}
			}
			DoMovePath(costDay, callback);
		});
	}

	private void DoMovePath(int costDay, Action completeCallback)
	{
		roleSpine.timeScale = 1f;
		float num = UIMap.daycostRealTime * (float)costDay;
		float stepTime = num / (float)(pathPos.Count - 1);
		Vector3[] wps = new Vector3[pathPos.Count];
		for (int i = 0; i < pathPos.Count; i++)
		{
			wps[i] = pathPos[i];
		}
		int lastIndex = 0;
		role.localPosition = wps[0];
		role.DOLocalPath(wps, num, PathType.Linear, PathMode.Sidescroller2D).OnWaypointChange(delegate(int num2)
		{
			if (num2 < wps.Length - 1)
			{
				Vector3 vector = wps[num2 + 1] - wps[num2];
				if (vector != Vector3.zero)
				{
					DOTween.To(() => role.forward, delegate(Vector3 x)
					{
						role.forward = x;
					}, vector, stepTime).SetEase(Ease.InSine);
				}
				role.Find("Fixation").localEulerAngles = new Vector3(0f - role.localEulerAngles.x, 0f, 0f);
			}
			for (int num3 = lastIndex; num3 <= num2; num3++)
			{
				if (pointObj.Count > num3 && pointObj[num3] != null)
				{
					pointObj[num3].SetActive(value: false);
				}
			}
			lastIndex = num2;
		}).OnComplete(delegate
		{
			transition.SetActive(value: true);
			transition.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
			transition.GetComponent<Image>().DOFade(1f, 0.5f).OnComplete(delegate
			{
				transition.SetActive(value: false);
				completeCallback?.Invoke();
			});
		})
			.SetEase(Ease.Linear);
	}

	private void MoveCallback()
	{
		if (pathPos.Count != posIndex)
		{
			Vector2 vector = pathPos[posIndex];
			pointObj[posIndex].SetActive(value: false);
			role.DOLocalMove(vector, 0.5f).OnComplete(delegate
			{
				MoveCallback();
			});
			_ = vector - role.GetComponent<RectTransform>().anchoredPosition;
			posIndex++;
		}
	}

	private GameObject CreatePointObject(Transform parent, int index)
	{
		if (index % 2 != 0)
		{
			return null;
		}
		if (parent.childCount > 0)
		{
			GameObject obj = parent.GetChild(0).gameObject;
			obj.SetActive(value: true);
			return obj;
		}
		GameObject obj2 = UnityEngine.Object.Instantiate(pointPrefab, parent);
		obj2.SetActive(value: true);
		obj2.transform.localPosition = Vector3.zero;
		obj2.GetComponent<Image>().sprite = pointSprites[(index % 6 != 0) ? 1 : 0];
		obj2.GetComponent<Image>().SetNativeSize();
		return obj2;
	}

	private Transform[] GetPoint(int pathId)
	{
		foreach (UIMapPoint item in mapPoint)
		{
			if (item.pathId == pathId)
			{
				return item.pos;
			}
		}
		Debug.LogError($"路线ID:{pathId} 未查到");
		return new Transform[0];
	}

	private int[] GetPath(int curId, int tarId)
	{
		foreach (KeyValuePair<int, MapPathData> dicMapPath in Singleton<GDataManager>.Instance.dicMapPaths)
		{
			if (dicMapPath.Value.StartId == curId && dicMapPath.Value.EndId == tarId)
			{
				string[] paths = dicMapPath.Value.Paths.Split(",");
				return ConvertType(paths, isInversion: false);
			}
			if (dicMapPath.Value.StartId == tarId && dicMapPath.Value.EndId == curId)
			{
				string[] paths2 = dicMapPath.Value.Paths.Split(",");
				return ConvertType(paths2, isInversion: true);
			}
		}
		Debug.LogError($"起点:{curId} 终点:{tarId} 路径未配置");
		return null;
	}

	private int[] ConvertType(string[] paths, bool isInversion)
	{
		int[] array = new int[paths.Length];
		for (int i = 0; i < paths.Length; i++)
		{
			int num = (isInversion ? (-int.Parse(paths[i])) : int.Parse(paths[i]));
			array[isInversion ? (paths.Length - 1 - i) : i] = num;
		}
		return array;
	}
}

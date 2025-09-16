using System;
using System.Collections.Generic;
using UnityEngine;

public class RedPointItem : MonoBehaviour
{
	private List<RedPointItem> _listChild;

	public bool currentShow;

	public bool canRemove;

	private RedData myData;

	public string param1;

	public bool param2;

	public Func<ERedPointID, string, bool, bool> checkFunc;

	private float lastUpdateTime;

	private const float updateInterval = 0.05f;

	private List<RedPointItem> listChild
	{
		get
		{
			if (_listChild == null)
			{
				_listChild = new List<RedPointItem>();
			}
			return _listChild;
		}
		set
		{
			_listChild = value;
		}
	}

	public ERedPointID RedPointId { get; set; }

	public ERedPointID ParentId { get; set; }

	private void OnDestroy()
	{
		if (listChild != null)
		{
			listChild.Clear();
			listChild = null;
		}
	}

	public void AddChildItem(RedPointItem child)
	{
		listChild.Add(child);
	}

	public void RemoveChildItem(RedPointItem child)
	{
		listChild.Remove(child);
	}

	public void RemoveAllChild()
	{
		for (int num = listChild.Count - 1; num >= 0; num--)
		{
			if (listChild[num] != null)
			{
				GamePlaySingleton<RedPointManager>.Instance.RemoveRedPoint(listChild[num].transform);
			}
		}
		listChild.Clear();
	}

	public void RemoveFromParent()
	{
		canRemove = true;
		if (base.gameObject != null && base.gameObject.activeInHierarchy)
		{
			this.DelayDoSomething(0.1f, delegate
			{
				if (base.gameObject != null && canRemove)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
			});
			if (base.gameObject != null && canRemove)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
		if (ParentId != ERedPointID.None)
		{
			RedPointItem redPointItem = GamePlaySingleton<RedPointManager>.Instance.GetRedPointItem(ParentId);
			if (redPointItem != null)
			{
				redPointItem.RemoveChildItem(this);
			}
			ParentId = ERedPointID.None;
		}
	}

	public bool UpdateShowRed(bool childCall = false, bool parentCall = false, bool forceCheck = false)
	{
		if (!forceCheck && (Time.realtimeSinceStartup - lastUpdateTime < 0.05f || parentCall))
		{
			return currentShow;
		}
		lastUpdateTime = Time.realtimeSinceStartup;
		if (listChild != null && listChild.Count > 0)
		{
			for (int num = listChild.Count - 1; num >= 0; num--)
			{
				if (listChild[num] == null)
				{
					listChild.RemoveAt(num);
				}
			}
		}
		bool flag = false;
		if (checkFunc != null)
		{
			flag = checkFunc(RedPointId, param1, param2);
		}
		else if (listChild == null || listChild.Count == 0 || !childCall)
		{
			flag = ((RedPointId == ERedPointID.None) ? base.gameObject.activeSelf : GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(RedPointId));
		}
		else if (RedPointId == ERedPointID.MainWuxue)
		{
			flag = GamePlaySingleton<RedPointManager>.Instance.CheckShowRed(RedPointId);
		}
		else
		{
			foreach (RedPointItem item in listChild)
			{
				if (item != null && item.UpdateShowRed(childCall: false, parentCall: true))
				{
					flag = true;
					break;
				}
			}
		}
		ShowRedPoint(flag);
		if (flag != currentShow && ParentId != ERedPointID.None)
		{
			currentShow = flag;
			if (base.gameObject.activeInHierarchy)
			{
				this.DelayDoSomething(0.2f, delegate
				{
					GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ParentId, childcall: true);
				});
			}
			else
			{
				GamePlaySingleton<RedPointManager>.Instance.UpdateShowRed(ParentId, childcall: true);
			}
		}
		return flag;
	}

	public void ShowRedPoint(bool bShow)
	{
		if (!(base.gameObject == null))
		{
			base.gameObject.SetActive(bShow);
		}
	}

	public void SetUIData(RedData data)
	{
		myData = data;
		base.gameObject.SetActive(value: true);
	}

	public RedData GetMyData()
	{
		return myData;
	}

	public void RemoveRed()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}

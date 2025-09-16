using System.Collections.Generic;
using ActionFrame.Runtime;
using UnityEngine;

public static class CheckBoxCollider
{
	public static List<ESkeletonAnimation> m_CurSceneSkeleton = new List<ESkeletonAnimation>();

	private static List<BattleTouchLifeObj> m_CurSceneTouchLifeObj = new List<BattleTouchLifeObj>();

	public static void AddESkeleton(ESkeletonAnimation anim)
	{
		if (!m_CurSceneSkeleton.Contains(anim))
		{
			m_CurSceneSkeleton.Add(anim);
		}
	}

	public static void RemoveESkeleton(ESkeletonAnimation anim)
	{
		if (m_CurSceneSkeleton.Contains(anim))
		{
			m_CurSceneSkeleton.Remove(anim);
		}
	}

	public static void AddTouchLifeObj(BattleTouchLifeObj obj)
	{
		if (!m_CurSceneTouchLifeObj.Contains(obj))
		{
			m_CurSceneTouchLifeObj.Add(obj);
		}
	}

	public static void RemoveTouchLifeObj(BattleTouchLifeObj obj)
	{
		if (m_CurSceneTouchLifeObj.Contains(obj))
		{
			m_CurSceneTouchLifeObj.Remove(obj);
		}
	}

	public static List<ESkeletonAnimation> RectColliderOverlap_FlyItem(this FlyItemLogic self)
	{
		List<ESkeletonAnimation> list = new List<ESkeletonAnimation>();
		foreach (ESkeletonAnimation item in GetESkeletonSelect_FlyItem(self))
		{
			if (CheckSkeletonCollider_FlyItem(self, item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<ESkeletonAnimation> GetESkeletonSelect_FlyItem(FlyItemLogic self)
	{
		List<ESkeletonAnimation> list = new List<ESkeletonAnimation>();
		for (int i = 0; i < m_CurSceneSkeleton.Count; i++)
		{
			list.Add(m_CurSceneSkeleton[i]);
		}
		return list;
	}

	private static bool CheckSkeletonCollider_FlyItem(FlyItemLogic self, ESkeletonAnimation anim)
	{
		if (anim.CurrentState == null)
		{
			return false;
		}
		Dictionary<int, FrameData> frameDic = anim.CurrentState.FrameDic;
		List<BoxItem> list = null;
		if (anim.CurrentState.UseCurSBeHitBox)
		{
			if (frameDic.ContainsKey(0) && frameDic[0].ApplyBeHitBoxToAllFrame)
			{
				list = frameDic[0].BeHitRangeList;
			}
			else if (frameDic.ContainsKey(anim.CurrentFrameCount))
			{
				list = frameDic[anim.CurrentFrameCount].BeHitRangeList;
			}
		}
		else
		{
			Dictionary<int, FrameData> frameDic2 = anim.DefaultState.FrameDic;
			if (frameDic2.ContainsKey(0))
			{
				list = frameDic2[0].BeHitRangeList;
			}
		}
		if (list == null)
		{
			return false;
		}
		BoxItem boxItem = new BoxItem();
		boxItem.Offset = new Vector2(self.data.Collider_Offset_X, self.data.Collider_Offset_Y);
		boxItem.Size = new Vector2(self.data.Collider_Size_X, self.data.Collider_Size_Y);
		return CheckBoxOverlap_FlyItem(self, anim, boxItem, list);
	}

	private static bool CheckBoxOverlap_FlyItem(FlyItemLogic self, ESkeletonAnimation anim, BoxItem attackBox, List<BoxItem> beHitRangeList)
	{
		float height = 0f;
		Queue<Rect> animBeHitBoxInternal_FlyItem = GetAnimBeHitBoxInternal_FlyItem(anim, beHitRangeList, out height);
		Vector3 vector = self.transform.position + new Vector3(attackBox.Offset.x * self.data.InitScale, attackBox.Offset.y);
		vector -= (Vector3)attackBox.Size / 2f;
		Rect other = new Rect(vector, attackBox.Size);
		while (animBeHitBoxInternal_FlyItem.Count > 0)
		{
			if (animBeHitBoxInternal_FlyItem.Dequeue().Overlaps(other))
			{
				return true;
			}
		}
		return false;
	}

	private static Queue<Rect> GetAnimBeHitBoxInternal_FlyItem(ESkeletonAnimation anim, List<BoxItem> beHitRangeList, out float height)
	{
		Queue<Rect> queue = new Queue<Rect>();
		Vector2 vector = default(Vector2);
		foreach (BoxItem beHitRange in beHitRangeList)
		{
			Vector3 vector2 = anim.transform.position + new Vector3(beHitRange.Offset.x * anim.skeleton.ScaleX, beHitRange.Offset.y);
			vector2 -= (Vector3)beHitRange.Size / 2f;
			Rect item = new Rect(vector2, beHitRange.Size);
			queue.Enqueue(item);
			float num = beHitRange.Offset.y - beHitRange.Size.y / 2f;
			vector.x = ((vector.x > num) ? num : vector.x);
			float num2 = beHitRange.Offset.y + beHitRange.Size.y / 2f;
			vector.y = ((vector.y < num2) ? num2 : vector.y);
		}
		height = Mathf.Abs(vector.y - vector.x);
		return queue;
	}

	public static List<ESkeletonAnimation> RectColliderOverlap(this ESkeletonAnimation self, int frameIndex)
	{
		List<ESkeletonAnimation> list = new List<ESkeletonAnimation>();
		foreach (ESkeletonAnimation item in GetESkeletonSelect(self))
		{
			if (CheckSkeletonCollider(self, item, frameIndex))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static bool CheckSkeletonCollider(ESkeletonAnimation self, ESkeletonAnimation anim, int frameIndex)
	{
		if (self.CurrentState.FrameDic.Count <= 0 || anim.CurrentState == null)
		{
			return false;
		}
		Dictionary<int, FrameData> frameDic = self.CurrentState.FrameDic;
		Dictionary<int, FrameData> frameDic2 = anim.CurrentState.FrameDic;
		List<BoxItem> list = null;
		if (anim.CurrentState.UseCurSBeHitBox)
		{
			if (frameDic2.ContainsKey(0) && frameDic2[0].ApplyBeHitBoxToAllFrame)
			{
				list = frameDic2[0].BeHitRangeList;
			}
			else if (frameDic2.ContainsKey(anim.CurrentFrameCount))
			{
				list = frameDic2[anim.CurrentFrameCount].BeHitRangeList;
			}
		}
		else
		{
			Dictionary<int, FrameData> frameDic3 = anim.DefaultState.FrameDic;
			if (frameDic3.ContainsKey(0))
			{
				list = frameDic3[0].BeHitRangeList;
			}
		}
		if (list == null)
		{
			return false;
		}
		if (!frameDic.ContainsKey(frameIndex))
		{
			return false;
		}
		List<BoxItem> attackedRangeList = frameDic[frameIndex].AttackedRangeList;
		if (attackedRangeList.Count == 0)
		{
			return false;
		}
		return CheckBoxOverlap(self, anim, attackedRangeList, list);
	}

	private static bool CheckBoxOverlap(ESkeletonAnimation self, ESkeletonAnimation anim, List<BoxItem> attackBoxList, List<BoxItem> beHitRangeList)
	{
		float height = 0f;
		Queue<Rect> animBeHitBoxInternal = GetAnimBeHitBoxInternal(anim, beHitRangeList, out height);
		float num = 0.3f;
		if (self.m_CurrentState.ZRate > float.Epsilon)
		{
			num = self.m_CurrentState.ZRate;
		}
		if (Mathf.Abs(self.transform.parent.position.y - anim.transform.parent.position.y) > height * num)
		{
			return false;
		}
		foreach (BoxItem attackBox in attackBoxList)
		{
			Vector3 vector = self.transform.position + new Vector3(attackBox.Offset.x * self.skeleton.ScaleX, attackBox.Offset.y);
			vector -= (Vector3)attackBox.Size / 2f;
			Rect other = new Rect(vector, attackBox.Size);
			while (animBeHitBoxInternal.Count > 0)
			{
				if (animBeHitBoxInternal.Dequeue().Overlaps(other))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static List<ESkeletonAnimation> GetESkeletonSelect(ESkeletonAnimation anim)
	{
		List<ESkeletonAnimation> list = new List<ESkeletonAnimation>();
		for (int i = 0; i < m_CurSceneSkeleton.Count; i++)
		{
			if (!(m_CurSceneSkeleton[i] == anim))
			{
				list.Add(m_CurSceneSkeleton[i]);
			}
		}
		return list;
	}

	private static Queue<Rect> GetAnimBeHitBoxInternal(ESkeletonAnimation anim, List<BoxItem> beHitRangeList, out float height)
	{
		Queue<Rect> queue = new Queue<Rect>();
		Vector2 vector = default(Vector2);
		foreach (BoxItem beHitRange in beHitRangeList)
		{
			Vector3 vector2 = anim.transform.position + new Vector3(beHitRange.Offset.x * anim.skeleton.ScaleX, beHitRange.Offset.y);
			vector2 -= (Vector3)beHitRange.Size / 2f;
			Rect item = new Rect(vector2, beHitRange.Size);
			queue.Enqueue(item);
			float num = beHitRange.Offset.y - beHitRange.Size.y / 2f;
			vector.x = ((vector.x > num) ? num : vector.x);
			float num2 = beHitRange.Offset.y + beHitRange.Size.y / 2f;
			vector.y = ((vector.y < num2) ? num2 : vector.y);
		}
		height = Mathf.Abs(vector.y - vector.x);
		return queue;
	}
}

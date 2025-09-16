using System;
using System.Collections.Generic;
using ActionFrame.Runtime;
using DG.Tweening;
using Grygus.Utilities.Pool;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BattleEffectManager : SerializedMonoBehaviour
{
	public static BattleEffectManager Instance;

	[SerializeField]
	private Transform prefabTexiao;

	[SerializeField]
	private Transform prefabBattleEffect;

	[SerializeField]
	private float prefabTexiaoX;

	[SerializeField]
	private float prefabTexiaoY;

	private Dictionary<BattleEffectPrefabName, Transform> prefabBattleEffectOther = new Dictionary<BattleEffectPrefabName, Transform>();

	[SerializeField]
	public Transform prefabTexiaoZhanLiPin;

	[SerializeField]
	private Transform prefabTipTalk;

	[SerializeField]
	private Transform prefabSkillTalk;

	[SerializeField]
	private Dictionary<string, Transform> dicModelAnimate;

	[SerializeField]
	private Transform prefabRun;

	private string nameEffectRun;

	private string nameSkillTalk;

	private string nameTipTalk;

	private string nameTexiao;

	private string nameTexiaoZhanLiPin;

	private string nameBattleEffect;

	private Dictionary<BattleEffectPrefabName, string> nameBattleEffectOther = new Dictionary<BattleEffectPrefabName, string>();

	private string[] m_texiaoEffectName = new string[13]
	{
		"skill_texiao_ssqr", "skill_texiao_jian", "skill_texiao_qiang", "skill_texiao_san", "skill_texiao_shenbiao", "skill_texiao_taijiquan", "skill_texiao_zhongren", "skill_texiao_qiangSkill", "skill_texiao_fuyangkaibeiquan", "skill_texiao_quan",
		"skill_texiao_qiang_jzzh", "skill_texiao_taijiquan_2", "skill_texiao_zhongren_2"
	};

	private Spine.AnimationState.TrackEntryDelegate preOnComplete;

	private void Awake()
	{
		Instance = this;
		CreatePoolTexiao();
		CreatePoolBattleEffect();
		CreatePoolBattleEffectOther();
	}

	private void OnDestroy()
	{
		Instance = null;
		ClearObjItems();
	}

	private void CreatePoolTexiao()
	{
		if (prefabTexiao == null)
		{
			return;
		}
		nameTexiao = prefabTexiao.name;
		if (ObjectPool.Instance == null)
		{
			new GameObject("ObjectPool").AddComponent<ObjectPool>();
			if (ObjectPool.Instance != null && prefabTexiao != null)
			{
				ObjectPool.Instance.PutObjToPool(prefabTexiao, nameTexiao);
				prefabTexiao = null;
			}
		}
	}

	private void CreatePoolBattleEffect()
	{
		if (!(prefabBattleEffect == null))
		{
			nameBattleEffect = prefabBattleEffect.name;
			if (ObjectPool.Instance != null && prefabBattleEffect != null)
			{
				ObjectPool.Instance.PutObjToPool(prefabBattleEffect, nameBattleEffect);
				prefabBattleEffect = null;
			}
		}
	}

	private void CreatePoolBattleEffectOther()
	{
		for (int k = 0; k < m_texiaoEffectName.Length; k++)
		{
			string effectName = m_texiaoEffectName[k];
			Singleton<GDataManager>.Instance.LoadPrefabsByAb(m_texiaoEffectName[k], delegate(GameObject obj)
			{
				SetEffectOtherData(obj, effectName, k + 2);
			});
		}
		if (!(ObjectPool.Instance != null))
		{
			return;
		}
		foreach (KeyValuePair<BattleEffectPrefabName, Transform> item in prefabBattleEffectOther)
		{
			ObjectPool.Instance.PutObjToPool(item.Value, nameBattleEffectOther[item.Key]);
		}
	}

	private void SetEffectOtherData(GameObject effectObj, string effectName, int key)
	{
		if ((bool)effectObj)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(effectObj);
			if (gameObject != null)
			{
				gameObject.name = effectName;
				prefabBattleEffectOther[(BattleEffectPrefabName)key] = gameObject.transform;
				nameBattleEffectOther[(BattleEffectPrefabName)key] = gameObject.name;
			}
		}
	}

	public Vector3 GetTeXiaoPos()
	{
		return new Vector3(prefabTexiaoX, prefabTexiaoY, 0f);
	}

	public Transform GetTransformTexiao()
	{
		if (ObjectPool.Instance != null)
		{
			Transform objByName = ObjectPool.Instance.GetObjByName(nameTexiao);
			if (objByName == null && prefabTexiao != null)
			{
				ObjectPool.Instance.PutObjToPool(prefabTexiao, nameTexiao);
				objByName = ObjectPool.Instance.GetObjByName(nameTexiao);
			}
			return objByName;
		}
		return null;
	}

	public Transform GetTransformBattleEffect()
	{
		if (ObjectPool.Instance != null)
		{
			Transform objByName = ObjectPool.Instance.GetObjByName(nameBattleEffect);
			if (objByName == null && prefabBattleEffect != null)
			{
				ObjectPool.Instance.PutObjToPool(prefabBattleEffect, nameBattleEffect);
				objByName = ObjectPool.Instance.GetObjByName(nameBattleEffect);
			}
			return objByName;
		}
		return null;
	}

	public Transform GetTransformBattleEffectOther(int key)
	{
		string text = m_texiaoEffectName[key];
		if (ObjectPool.Instance != null)
		{
			Transform objByName = ObjectPool.Instance.GetObjByName(text);
			if (objByName == null)
			{
				foreach (KeyValuePair<BattleEffectPrefabName, string> item in nameBattleEffectOther)
				{
					if (item.Value == text)
					{
						if ((bool)prefabBattleEffectOther[item.Key])
						{
							ObjectPool.Instance.PutObjToPool(prefabBattleEffectOther[item.Key], text);
							objByName = ObjectPool.Instance.GetObjByName(text);
						}
						break;
					}
				}
			}
			return objByName;
		}
		return null;
	}

	public void PushBackObjToPool(Transform tansObj)
	{
		if (!(tansObj == null) && ObjectPool.Instance != null)
		{
			ObjectPool.Instance.PutObjToPool(tansObj);
		}
	}

	public Transform GetTransformTexiaoZhanLiPin()
	{
		if (ObjectPool.Instance != null)
		{
			if (string.IsNullOrEmpty(nameTexiaoZhanLiPin) && prefabTexiaoZhanLiPin != null)
			{
				nameTexiaoZhanLiPin = prefabTexiaoZhanLiPin.name;
				ObjectPool.Instance.PutObjToPool(prefabTexiaoZhanLiPin, nameTexiaoZhanLiPin);
				prefabTexiaoZhanLiPin = null;
			}
			return ObjectPool.Instance.GetObjByName(nameTexiaoZhanLiPin);
		}
		return null;
	}

	public Color GetColorByQuality(int quality)
	{
		quality--;
		switch (quality)
		{
		case 0:
			return Color.gray;
		case 1:
			return new Color(1f, 1f, 1f, 1f);
		case 2:
			return new Color(0f, 1f, 0f, 1f);
		case 3:
			return new Color(0f, 0f, 1f, 1f);
		case 4:
			return new Color(1f, 0f, 1f, 1f);
		case 5:
			return new Color(0.95686275f, 0.6431373f, 32f / 85f, 1f);
		case 6:
		case 7:
			return new Color(0.8901961f, 0.09019608f, 0.050980393f, 1f);
		default:
			return Color.gray;
		}
	}

	private IPool<GameObject> GetPoolTransform(string name, Transform prefab, int generateSize = 2)
	{
		if (Cache<GameObject>.Caches.ContainsKey(name))
		{
			return Cache<GameObject>.Caches[name];
		}
		IPool<GameObject> pool = (pool = Cache<GameObject>.Caches[name]);
		pool.SetFactory(delegate
		{
			GameObject result = null;
			if (prefab != null)
			{
				result = UnityEngine.Object.Instantiate(prefab.gameObject);
			}
			return result;
		});
		pool.SetResetAction(delegate(GameObject gameObj)
		{
			if (gameObj != null)
			{
				gameObj.SetActive(value: false);
			}
		});
		pool.AllowExpand();
		if (generateSize > 0)
		{
			pool.Generate(generateSize);
		}
		return pool;
	}

	public IPool<T> GetPool<T>(string name = "Default") where T : class, new()
	{
		IPool<T> pool = Cache<T>.Caches[name];
		pool.AllowExpand();
		return pool;
	}

	public Transform PlayAnimationTexiao(string animationName, bool loop, float time, Action callback = null, BattleEffectPrefabName effectPrefab = BattleEffectPrefabName.texiaoBattle)
	{
		Transform transTexiao = null;
		switch (effectPrefab)
		{
		case BattleEffectPrefabName.texiaoBattle:
			transTexiao = GetTransformTexiao();
			break;
		case BattleEffectPrefabName.BattleEffectNew:
			transTexiao = GetTransformBattleEffect();
			break;
		case BattleEffectPrefabName.SkillEffect_Ssqr:
		case BattleEffectPrefabName.SkillEffect_Jian:
		case BattleEffectPrefabName.SkillEffect_Qiang:
		case BattleEffectPrefabName.SkillEffect_San:
		case BattleEffectPrefabName.SkillEffect_Shenbiao:
		case BattleEffectPrefabName.SkillEffect_Taijiquan:
		case BattleEffectPrefabName.SkillEffect_Zhongren:
		case BattleEffectPrefabName.SkillEffect_QiangSkill:
		case BattleEffectPrefabName.SkillEffect_Fuyangkaibeiquan:
		case BattleEffectPrefabName.SkillEffect_quan:
		case BattleEffectPrefabName.skill_texiao_qiang_jzzh:
		case BattleEffectPrefabName.skill_texiao_taijiquan_2:
		case BattleEffectPrefabName.skill_texiao_zhongren_2:
			transTexiao = GetTransformBattleEffectOther((int)(effectPrefab - 2));
			break;
		}
		if (transTexiao == null)
		{
			return null;
		}
		transTexiao.gameObject.SetActive(value: true);
		SkeletonAnimation component = transTexiao.GetComponent<SkeletonAnimation>();
		if (component != null)
		{
			PlayAnimation(component, animationName, loop, loop ? null : ((Action)delegate
			{
				callback?.Invoke();
				if (transTexiao != null)
				{
					PushBackObjToPool(transTexiao);
					transTexiao = null;
				}
			}));
		}
		return transTexiao;
	}

	private void PlayAnimation(SkeletonAnimation skeletonAnimation, string anim, bool loop = false, Action onComplete = null)
	{
		if (skeletonAnimation == null)
		{
			return;
		}
		if (skeletonAnimation.state != null)
		{
			skeletonAnimation.state.ClearTracks();
		}
		skeletonAnimation.skeleton.SetToSetupPose();
		TrackEntry trackEntry = skeletonAnimation.state.SetAnimation(0, anim, loop);
		if (trackEntry == null)
		{
			Debug.LogError("特效资源有问题==" + anim);
			return;
		}
		trackEntry.AnimationStart = 0f;
		if (preOnComplete != null)
		{
			skeletonAnimation.state.Complete -= preOnComplete;
			preOnComplete = null;
		}
		preOnComplete = delegate
		{
			skeletonAnimation.state.Complete -= preOnComplete;
			preOnComplete = null;
			onComplete?.Invoke();
		};
		skeletonAnimation.state.Complete += preOnComplete;
		skeletonAnimation.Update(trackEntry.AnimationStart);
	}

	public Transform GetTransformTipTalk()
	{
		Transform transform = null;
		if (ObjectPool.Instance != null)
		{
			if (nameTipTalk == null && prefabTipTalk != null)
			{
				nameTipTalk = prefabTipTalk.name;
			}
			if (nameTipTalk != null)
			{
				transform = ObjectPool.Instance.GetObjByName(nameTipTalk);
				if (transform == null && nameTipTalk != null)
				{
					ObjectPool.Instance.PutObjToPool(prefabTipTalk, nameTipTalk);
					transform = ObjectPool.Instance.GetObjByName(nameTipTalk);
				}
			}
			return transform;
		}
		return null;
	}

	public void PushBackTipTalk(Transform transTipTalk)
	{
		if (!(transTipTalk == null) && ObjectPool.Instance != null)
		{
			ObjectPool.Instance.PutObjToPool(transTipTalk);
		}
	}

	public void ShowTalk(string talk, Transform trans, float showTime = 1f, Action callBack = null)
	{
		if (string.IsNullOrEmpty(talk) || trans == null)
		{
			return;
		}
		Transform item = GetTransformTipTalk();
		if (item == null)
		{
			return;
		}
		item.localScale = Vector3.one * 0.0125f;
		item.localPosition = new Vector3(-3.04f, -0.64f);
		item.SetParent(trans, worldPositionStays: false);
		item.gameObject.SetActive(value: true);
		Text textTip = item.FindChildByName("ImageTip2/TextTalk").GetComponent<Text>();
		textTip.text = string.Empty;
		this.DelayDoSomething(0.0333f, delegate
		{
			textTip.TypeText(talk, 0.1f, delegate
			{
				this.DelayDoSomething(showTime, delegate
				{
					item.gameObject.SetActive(value: false);
					PushBackTipTalk(item);
					callBack?.Invoke();
				});
			});
		});
	}

	public Transform GetTransformSkillTalk()
	{
		Transform transform = null;
		if (ObjectPool.Instance != null)
		{
			if (nameSkillTalk == null && prefabSkillTalk != null)
			{
				nameSkillTalk = prefabSkillTalk.name;
			}
			if (nameSkillTalk != null)
			{
				transform = ObjectPool.Instance.GetObjByName(nameSkillTalk);
				if (transform == null && nameSkillTalk != null)
				{
					ObjectPool.Instance.PutObjToPool(prefabSkillTalk, nameSkillTalk);
					transform = ObjectPool.Instance.GetObjByName(nameSkillTalk);
				}
			}
			return transform;
		}
		return null;
	}

	public void PushBackSkillTalk(Transform transItem)
	{
		if (!(transItem == null) && ObjectPool.Instance != null)
		{
			ObjectPool.Instance.PutObjToPool(transItem);
		}
	}

	public Transform GetEffectRun()
	{
		Transform transform = null;
		if (ObjectPool.Instance != null)
		{
			if (nameEffectRun == null && prefabRun != null)
			{
				nameEffectRun = prefabRun.name;
			}
			if (nameEffectRun != null)
			{
				transform = ObjectPool.Instance.GetObjByName(nameEffectRun);
				if (transform == null && nameEffectRun != null)
				{
					ObjectPool.Instance.PutObjToPool(prefabRun, nameEffectRun);
					transform = ObjectPool.Instance.GetObjByName(nameEffectRun);
				}
			}
			return transform;
		}
		return null;
	}

	public void PushBackTransform(Transform transItem)
	{
		if (!(transItem == null) && ObjectPool.Instance != null)
		{
			ObjectPool.Instance.PutObjToPool(transItem);
		}
	}

	public void ShowSkillTalk(string talk, Transform trans, bool showRight, float showTime = 1f, Action callBack = null)
	{
		if (string.IsNullOrEmpty(talk) || trans == null)
		{
			return;
		}
		Transform item = GetTransformSkillTalk();
		if (item == null)
		{
			return;
		}
		item.localScale = Vector3.one * 0.0125f;
		item.localPosition = new Vector3(showRight ? (-1.16f) : (-3.86f), -3.18f);
		item.SetParent(trans, worldPositionStays: false);
		Vector3 position = item.position;
		item.SetParent(null, worldPositionStays: true);
		item.position = position;
		item.gameObject.SetActive(value: true);
		item.FindChildByName("ImageTip2/TextTalk").GetComponent<Text>().text = talk;
		CanvasGroup canvasGroup = item.Find("ImageTip2").GetComponent<CanvasGroup>();
		canvasGroup.alpha = 1f;
		this.DelayDoSomething(showTime, delegate
		{
			DOTween.To(() => canvasGroup.alpha, delegate(float value)
			{
				canvasGroup.alpha = value;
			}, 0f, 0.1f).OnComplete(delegate
			{
				PushBackSkillTalk(item);
			});
			callBack?.Invoke();
		});
	}

	public Transform GetModelTransBySkinName(string skinName)
	{
		if (string.IsNullOrWhiteSpace(skinName))
		{
			return null;
		}
		Transform value = null;
		if (dicModelAnimate != null && !dicModelAnimate.TryGetValue(skinName, out value))
		{
			Debug.LogError("找不到 skinName:{0} 对应的动物模型");
		}
		return value;
	}

	public void ClearObjItems()
	{
		if (ObjectPool.Instance != null)
		{
			ObjectPool.Instance.RemoveObj(nameSkillTalk);
			ObjectPool.Instance.RemoveObj(nameTipTalk);
			ObjectPool.Instance.RemoveObj(nameTexiao);
			ObjectPool.Instance.RemoveObj(nameTexiaoZhanLiPin);
		}
	}
}

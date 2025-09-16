using System;
using System.Collections.Generic;
using GProject.Data;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class Monster : MonoBehaviour
{
	[HideInInspector]
	public MonsterData data;

	[SerializeField]
	public Image hpBar;

	[SerializeField]
	public Image mpBar;

	[SerializeField]
	public Transform transCanvas;

	[SerializeField]
	public Transform transCanvasTipRight;

	[SerializeField]
	public Text textName;

	private SkeletonAnimation skeletonAnimation;

	[HideInInspector]
	public Transform _transform;

	[HideInInspector]
	public GameObject _gameObject;

	private MeshRenderer meshRenderer;

	[HideInInspector]
	public int hp = 300;

	[HideInInspector]
	public int totalHP = 300;

	[HideInInspector]
	public int mp = 300;

	[HideInInspector]
	public int totalMP = 300;

	[HideInInspector]
	public int SeatExcel = 300;

	[HideInInspector]
	public GSpineAnimationData spineAnimationData;

	[HideInInspector]
	public List<WuxueItemData> listWuxueItem = new List<WuxueItemData>(3);

	[HideInInspector]
	public List<int> roundWuxueItem = new List<int>(3) { 0, 0, 0 };

	[HideInInspector]
	public List<List<int>> cooldownWuxueItem = new List<List<int>>(3) { null, null, null };

	[HideInInspector]
	public List<bool> canUseSkill = new List<bool>(3) { true, true, true };

	[HideInInspector]
	private (int forwardCD, int backCD) EffectCD = (forwardCD: 0, backCD: 0);

	public List<List<string>> listOnHurt;

	public List<List<string>> listOnSkill;

	private List<string> listTempStr;

	private Transform transScrollViewBuff;

	private List<WuxueItemData> listOpenWuxueItem;

	[HideInInspector]
	public PartnerAttribute partnerAttribute;

	private int addHp;

	private int addMp;

	private List<BuffComponent> listBuff;

	private Transform transBuff;

	private Transform transBuffContent;

	[HideInInspector]
	public bool IsPalyer;

	private bool isOurTeam;

	private Vector3 posBattle = Vector3.one * -9000000f;

	private int seat;

	private int layer;

	public string skinName;

	public Spine.AnimationState.TrackEntryDelegate preOnComplete;

	public static float frameTime = 1f / 30f;

	private SkeletonData skeletonData;

	private Skeleton skeleton;

	private Spine.AnimationState state;

	private TrackEntry entry;

	private Spine.Animation animation;

	private float tempRate;

	private float tempRate2;

	private static float RateWan = 0.0001f;

	private string animationName;

	public int Seat
	{
		get
		{
			return seat;
		}
		set
		{
			seat = value;
		}
	}

	public int Layer
	{
		get
		{
			return layer;
		}
		set
		{
			layer = value;
			SetLayer(layer);
		}
	}

	private void Awake()
	{
		skeletonAnimation = GetComponent<SkeletonAnimation>();
		meshRenderer = GetComponent<MeshRenderer>();
		_transform = base.transform;
		_gameObject = base.gameObject;
	}

	private void OnDestroy()
	{
		partnerAttribute = null;
		if (listBuff != null && listBuff.Count > 0)
		{
			BuffComponent buffComponent = null;
			for (int num = listBuff.Count - 1; num >= 0; num--)
			{
				buffComponent = listBuff[num];
				listBuff.RemoveAt(num);
				PoolManager.Instance.PushBackBuffComponent(buffComponent);
			}
		}
		if (transScrollViewBuff != null)
		{
			if (ObjectPool.Instance != null)
			{
				ObjectPool.Instance.PutObjToPool(transScrollViewBuff);
			}
			transBuff = null;
			transScrollViewBuff = null;
		}
	}

	private void SetHpAndMp()
	{
		_ = isOurTeam;
	}

	public void InitWuXue()
	{
		if (listOpenWuxueItem == null)
		{
			listOpenWuxueItem = new List<WuxueItemData>();
		}
		else
		{
			listOpenWuxueItem.Clear();
		}
		List<int> listWuXue = partnerAttribute.GetListWuXue();
		listWuxueItem.Clear();
		WuxueItemData wuxueItemData = null;
		WuxueItemData wuxueItemData2 = null;
		EffectCD = (forwardCD: 0, backCD: 0);
		WuxueData wuxueData = null;
		MyWuxueData myWuxueData = null;
		int num = 0;
		for (int i = 0; i < listWuXue.Count; i++)
		{
			wuxueItemData2 = null;
			canUseSkill[i] = true;
			if (listWuXue[i] > 0)
			{
				wuxueData = Singleton<GDataManager>.Instance.GetWuxueData(listWuXue[i]);
				if (wuxueData != null)
				{
					if (wuxueData.GetWuxueType() == WuxueType.武功 && wuxueData.GetWeaponType() != spineAnimationData.GetWeaponType() && wuxueData.GetWeaponTypeSmall() != spineAnimationData.GetWeaponTypeSmall())
					{
						canUseSkill[i] = false;
					}
					myWuxueData = partnerAttribute.GetMyWuxueData(wuxueData.id);
					if (myWuxueData != null)
					{
						string item = myWuxueData.level.ToString();
						List<WuxueItemData> openWuxueItem = myWuxueData.GetOpenWuxueItem();
						if (openWuxueItem.Count > 0)
						{
							listOpenWuxueItem.AddRange(openWuxueItem);
						}
						for (int j = 0; j < openWuxueItem.Count; j++)
						{
							wuxueItemData = openWuxueItem[j];
							if (wuxueItemData == null)
							{
								continue;
							}
							if (wuxueItemData.HasCD())
							{
								(int, int) effectCD = wuxueItemData.GetEffectCD();
								EffectCD = (forwardCD: EffectCD.forwardCD + effectCD.Item1, backCD: EffectCD.backCD + effectCD.Item2);
							}
							listTempStr = wuxueItemData.GetOnHurt();
							if (listTempStr != null)
							{
								if (listOnHurt == null)
								{
									listOnHurt = new List<List<string>>();
								}
								num = listTempStr.Count;
								List<string> list = new List<string>(num + 1);
								list.AddRange(listTempStr);
								if (num > 1)
								{
									list.Insert(num - 1, item);
								}
								listOnHurt.Add(list);
							}
							listTempStr = wuxueItemData.GetOnSkill();
							if (listTempStr != null)
							{
								if (listOnSkill == null)
								{
									listOnSkill = new List<List<string>>();
								}
								num = listTempStr.Count;
								List<string> list2 = new List<string>(num + 1);
								list2.AddRange(listTempStr);
								if (num > 1)
								{
									list2.Insert(num - 1, item);
								}
								listOnSkill.Add(list2);
							}
							if (wuxueItemData.GetWuxueItemActiveType() == WuxueItemActiveType.主动)
							{
								wuxueItemData2 = wuxueItemData;
							}
						}
					}
				}
			}
			listWuxueItem.Add(wuxueItemData2);
			if (wuxueItemData2 != null)
			{
				List<int> timeCooldown = wuxueItemData2.GetTimeCooldown();
				cooldownWuxueItem[i] = timeCooldown;
			}
		}
		for (int k = 0; k < listWuxueItem.Count; k++)
		{
			if (listWuxueItem[k] == null)
			{
				continue;
			}
			List<int> list3 = cooldownWuxueItem[k];
			if (list3 != null && list3.Count > 1)
			{
				roundWuxueItem[k] = list3[0] + EffectCD.forwardCD;
				if (roundWuxueItem[k] < 0)
				{
					roundWuxueItem[k] = 0;
				}
			}
		}
	}

	public void UseSkillIndex(int index)
	{
		int value = cooldownWuxueItem[index][1] + EffectCD.forwardCD + EffectCD.backCD;
		roundWuxueItem[index] = value;
	}

	public void AddRound(int _round)
	{
		roundWuxueItem[0] += _round;
	}

	public void ClearCD(int skillIndex = 0)
	{
		if (skillIndex < 0)
		{
			skillIndex = 0;
		}
		else if (skillIndex >= 3)
		{
			skillIndex = 0;
		}
		roundWuxueItem[skillIndex] = 0;
	}

	public void OnEndActionRound()
	{
		for (int i = 0; i < roundWuxueItem.Count; i++)
		{
			if (roundWuxueItem[i] > 0)
			{
				roundWuxueItem[i]--;
			}
		}
		if (listBuff == null)
		{
			return;
		}
		int count = 0;
		for (int j = 0; j < listBuff.Count; j++)
		{
			count += listBuff[j].GetHurtOnRoundEnd(this);
		}
		if (count > 0)
		{
			hp -= count;
			if (hp < 0)
			{
				hp = 0;
			}
			this.DelayDoSomething(0.5f, delegate
			{
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.掉血, transCanvas, count);
			});
		}
		BuffComponent buffComponent = null;
		for (int num = listBuff.Count - 1; num >= 0; num--)
		{
			buffComponent = listBuff[num];
			if (buffComponent.IsActionRound() && !listBuff[num].OnRoundEnd())
			{
				listBuff.RemoveAt(num);
				PoolManager.Instance.PushBackBuffComponent(buffComponent);
			}
		}
		UpdateBuffUI();
	}

	public void OnEndRound()
	{
		int battleAttributeType = data.GetBattleAttributeType(PartnerBattleAttributeType.气血回复);
		if (battleAttributeType > 0)
		{
			hp += battleAttributeType;
			if (hp > totalHP)
			{
				hp = totalHP;
			}
		}
		addMp = data.GetBattleAttributeType(PartnerBattleAttributeType.内力回复);
		MyDataHelper.Instance.ShowAddHpAndMp(transCanvas, battleAttributeType, addMp);
		SetHpAndMp();
		if (listBuff == null)
		{
			return;
		}
		int count = 0;
		for (int i = 0; i < listBuff.Count; i++)
		{
			count += listBuff[i].GetHurtOnBattleRoundEnd(this);
		}
		if (count > 0)
		{
			hp -= count;
			if (hp < 0)
			{
				hp = 0;
			}
			this.DelayDoSomething(0.5f, delegate
			{
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.掉血, transCanvas, count);
			});
		}
		BuffComponent buffComponent = null;
		for (int num = listBuff.Count - 1; num >= 0; num--)
		{
			if (listBuff[num].IsBattleRound() && !listBuff[num].OnBattleRoundEnd())
			{
				buffComponent = listBuff[num];
				listBuff.RemoveAt(num);
				PoolManager.Instance.PushBackBuffComponent(buffComponent);
			}
		}
		UpdateBuffUI();
	}

	public void UpdateBuffUI()
	{
		if (transBuff == null)
		{
			transBuff = MyDataHelper.Instance.GetTransformScrollViewBuff();
			transBuffContent = transBuff.Find("Viewport/ContentBuff").GetComponent<Transform>();
			transBuff.SetParent(transCanvas, worldPositionStays: false);
			transBuff.gameObject.SetActive(value: true);
		}
		int count = ((listBuff != null) ? listBuff.Count : 0);
		transBuffContent.SimplePool(count, delegate(Transform trans, int index)
		{
			GameObject obj = trans.Find("BgImage").gameObject;
			BuffComponent buffComponent = listBuff[index];
			obj.SetActive(buffComponent.level > 1);
			Singleton<GDataManager>.Instance.LoadIcon(trans.GetComponent<Image>(), buffComponent.buffData.icon);
			if (buffComponent.level > 1)
			{
				Text component = trans.Find("BgImage/TextLevel").GetComponent<Text>();
				if (component != null)
				{
					component.text = buffComponent.level.ToString();
				}
			}
		});
	}

	public void AddBuff(int buffId, int level)
	{
		BuffData buffDataById = Singleton<GDataManager>.Instance.GetBuffDataById(buffId);
		if (buffDataById == null)
		{
			return;
		}
		if (listBuff == null)
		{
			listBuff = new List<BuffComponent>();
		}
		else if (listBuff.Count > 0)
		{
			for (int i = 0; i < listBuff.Count; i++)
			{
				if (listBuff[i].IsBuff(buffDataById, level))
				{
					listBuff[i].AddBuff();
					UpdateBuffUI();
					return;
				}
			}
		}
		BuffComponent buffComponent = new BuffComponent();
		buffComponent.InitData(buffDataById, level);
		listBuff.Add(buffComponent);
		UpdateBuffUI();
	}

	public void RemoveBuff(int buffId, int level)
	{
		BuffData buffDataById = Singleton<GDataManager>.Instance.GetBuffDataById(buffId);
		if (listBuff == null || buffDataById == null)
		{
			return;
		}
		for (int i = 0; i < listBuff.Count; i++)
		{
			if (listBuff[i].IsBuff(buffDataById, level))
			{
				listBuff.RemoveAt(i);
				UpdateBuffUI();
				break;
			}
		}
	}

	public void AddMP(int addNum)
	{
		if (addNum > 0)
		{
			mp += addNum;
			if (mp > totalMP)
			{
				mp = totalMP;
			}
			MyDataHelper.Instance.ShowAddHpAndMp(transCanvas, 0, addNum);
			SetHpAndMp();
		}
	}

	public int GetCanUseSkillIndex()
	{
		int result = -1;
		for (int i = 0; i < listWuxueItem.Count; i++)
		{
			if (canUseSkill[i] && listWuxueItem[i] != null && roundWuxueItem[i] == 0 && listWuxueItem[i].GetCost() <= mp)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void InitMonster(MonsterData _data, bool _isOurTeam)
	{
		isOurTeam = _isOurTeam;
		data = _data;
		PartnerDataNew partnerDataNewById = Singleton<GDataManager>.Instance.GetPartnerDataNewById(data.id);
		if (isOurTeam && partnerDataNewById != null)
		{
			partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttribute(data.id);
		}
		else
		{
			partnerAttribute = Singleton<GDataManager>.Instance.playerData.GetPartnerAttributeEnemy(data.id);
		}
		string spineName = data.GetSpineName();
		spineAnimationData = Singleton<GDataManager>.Instance.GetGSpineAnimationDataByString(spineName);
		if (isOurTeam && partnerDataNewById != null)
		{
			totalHP = data.GetTotalHP();
			totalMP = data.GetTotalMP();
			hp = partnerAttribute.GetHP();
			mp = partnerAttribute.GetMP();
		}
		else
		{
			totalHP = data.GetBattleAttributeType(PartnerBattleAttributeType.气血最大值);
			hp = data.GetBattleAttributeType(PartnerBattleAttributeType.气血);
			totalMP = data.GetBattleAttributeType(PartnerBattleAttributeType.内力最大值);
			mp = data.GetBattleAttributeType(PartnerBattleAttributeType.内力);
		}
		if (totalHP < hp)
		{
			totalHP = hp;
		}
		if (totalMP < mp)
		{
			totalMP = mp;
		}
		textName.text = data.name;
		SetHPColor(isOurTeam);
		SetHpBar();
		SetMPBar();
		if (!isOurTeam)
		{
			Vector3 localScale = transCanvas.localScale;
			transCanvas.localScale = new Vector3(0f - localScale.x, localScale.y, localScale.z);
			localScale = transCanvasTipRight.localScale;
			transCanvasTipRight.localScale = new Vector3(0f - localScale.x, localScale.y, localScale.z);
		}
		InitWuXue();
		InitPlayIdle();
	}

	public Vector3 Pos()
	{
		return _transform.position;
	}

	public Vector3 BattlePos()
	{
		if (posBattle.x < -1000000f)
		{
			posBattle = Pos();
		}
		return posBattle;
	}

	public void SetLayer(int _layer)
	{
		meshRenderer.sortingOrder = _layer;
		transCanvas.GetComponent<Canvas>().sortingOrder = _layer + 1;
		transCanvasTipRight.GetComponent<Canvas>().sortingOrder = _layer + 200;
	}

	public string GetAnimationName(string name)
	{
		return spineAnimationData.GetSpineAnimationItem(name)?.name;
	}

	public void InitPlayIdle()
	{
		if (skeleton == null)
		{
			skeleton = skeletonAnimation.Skeleton;
			state = skeletonAnimation.AnimationState;
		}
		state.ClearTracks();
		skeleton.SetToSetupPose();
		if (IsPalyer)
		{
			SetSkin(skinName);
		}
		state.SetAnimation(0, GetAnimationName(spineAnimationData.daiji), loop: true);
	}

	public void SetSkinIndex(int skinIndex)
	{
		string skinNameByIndex = skeleton.Data.GetSkinNameByIndex(skinIndex);
		SetSkin(skinNameByIndex);
	}

	public void SetSkin(string skinName)
	{
		skeleton.SetSkin(skinName);
		skeleton.SetSlotsToSetupPose();
	}

	public void SetAnimationSpeed(float speed)
	{
		skeletonAnimation.timeScale = speed;
	}

	public void PlayAnimation(int startFrame, int endFrame = -1, bool playBack = false)
	{
		skeletonAnimation.timeScale = 0f;
		float animationStart = (float)startFrame * frameTime;
		TrackEntry current = state.GetCurrent(0);
		current.AnimationStart = animationStart;
		float animationEnd = current.AnimationEnd;
		if (endFrame > -1)
		{
			animationEnd = (float)endFrame * frameTime;
		}
		current.AnimationEnd = animationEnd;
		skeletonAnimation.timeScale = ((!playBack) ? 1 : (-1));
	}

	public void PlayAnimation(string anim, bool loop = false, Action onComplete = null)
	{
		if (skeleton == null)
		{
			skeleton = skeletonAnimation.Skeleton;
			state = skeletonAnimation.AnimationState;
		}
		if (anim.Equals(state.GetCurrent(0).Animation.Name) && !GetAnimationName(spineAnimationData.shouji).Equals(anim))
		{
			return;
		}
		if (skeletonData == null)
		{
			skeletonData = state.Data.SkeletonData;
		}
		animation = null;
		if (skeletonData != null)
		{
			animation = skeletonData.FindAnimation(anim);
			if (animation == null)
			{
				if (UIManager.Instance != null)
				{
					UIManager.Instance.ShowGetItemAddToList(null, $"{data.name} 找不到动作:{anim} id:{data.id}", 0L);
					UIManager.Instance.ShowGetItemAddToList(null, $"{data.name} 找不到动作:{anim} id:{data.id}", 0L);
				}
				Debug.LogErrorFormat("{0}找不到动作: Animation name:{2}  id:{1} ", data.name, data.id, anim);
				this.DelayDoSomething(2f, delegate
				{
					onComplete?.Invoke();
				});
				return;
			}
		}
		skeletonAnimation.AnimationName = null;
		state.ClearTracks();
		skeleton.SetToSetupPose();
		if (animation != null)
		{
			entry = state.SetAnimation(0, animation, loop);
		}
		else
		{
			entry = state.SetAnimation(0, anim, loop);
		}
		if (preOnComplete != null)
		{
			state.Complete -= preOnComplete;
			preOnComplete = null;
		}
		preOnComplete = delegate
		{
			state.Complete -= preOnComplete;
			preOnComplete = null;
			if (onComplete == null && !loop)
			{
				if (!anim.Equals(GetAnimationName(spineAnimationData.siwang)))
				{
					PlayAnimation(GetAnimationName(spineAnimationData.daiji), loop: true);
				}
			}
			else
			{
				onComplete?.Invoke();
			}
		};
		state.Complete += preOnComplete;
		skeletonAnimation.Update(0f);
	}

	public void OnComplete(TrackEntry trackEntry)
	{
		if (!trackEntry.Animation.Name.Equals(GetAnimationName(spineAnimationData.daiji)))
		{
			PlayAnimation(GetAnimationName(spineAnimationData.daiji), loop: true);
		}
	}

	public void SetHPColor(bool isGreen)
	{
	}

	public void SetHpBar()
	{
		hpBar.fillAmount = (float)hp * 1f / (float)totalHP;
	}

	public void SetMPBar()
	{
		if (!(mpBar == null))
		{
			mpBar.fillAmount = (float)mp * 1f / (float)totalMP;
		}
	}

	public void OnAttack(int atk, bool baoJi, int gedang, MonsterData other, bool isKill = false, WuxueItemData wuxueItemDataUse = null, int addRealHurt = 0)
	{
		if (baoJi)
		{
			tempRate = (float)other.GetBattleAttributeType(PartnerBattleAttributeType.暴伤) * RateWan;
			atk = (int)((float)atk * (1f + tempRate));
		}
		tempRate = (float)data.GetBattleAttributeType(PartnerBattleAttributeType.免伤) * RateWan;
		if (gedang > 0)
		{
			tempRate += (float)data.GetBattleAttributeType(PartnerBattleAttributeType.筋骨) * 1f / (float)(other.GetBattleAttributeType(PartnerBattleAttributeType.武力) + data.GetBattleAttributeType(PartnerBattleAttributeType.筋骨));
		}
		tempRate2 = (float)other.GetBattleAttributeType(PartnerBattleAttributeType.破甲) * RateWan;
		int battleAttributeType = data.GetBattleAttributeType(PartnerBattleAttributeType.防御);
		atk = (int)((float)(atk * atk) * (1f - tempRate) / ((float)atk + (float)battleAttributeType * (1f - tempRate2)));
		Debug.LogErrorFormat("攻击：普通伤害:{0}", atk);
		if (addRealHurt > 0)
		{
			Debug.LogErrorFormat("真实伤害 当释放某些技能时:{0}", addRealHurt);
			atk += addRealHurt;
		}
		if (Singleton<GDataManager>.Instance != null && Singleton<GDataManager>.Instance.playerData != null)
		{
			if (wuxueItemDataUse != null)
			{
				Debug.LogErrorFormat(" 使用招式：{0} id:{1} 计算真实伤害", wuxueItemDataUse.name, wuxueItemDataUse.id);
			}
			addRealHurt = Singleton<GDataManager>.Instance.playerData.GetHurt(other, data, wuxueItemDataUse);
			atk += addRealHurt;
			Debug.LogErrorFormat("技能招式增加的真实伤害 :{0}", addRealHurt);
		}
		if (atk <= 0)
		{
			atk = 1;
		}
		if (isKill && atk < hp)
		{
			atk = hp + 10;
		}
		hp -= atk;
		if (atk > 0)
		{
			float num = 0f;
			if (baoJi)
			{
				num += 0.3f;
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.暴击, transCanvas, atk);
			}
			if (gedang > 0)
			{
				this.DelayDoSomething(num, delegate
				{
					MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.格挡, transCanvas, gedang);
				});
				num += 0.3f;
			}
			this.DelayDoSomething(num, delegate
			{
				MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.掉血, transCanvas, atk);
			});
			Invoke("SetHpBar", 0.5f);
		}
		SetHpAndMp();
	}

	public void OnlyRealHurt(int atk)
	{
		if (atk > 0)
		{
			hp -= atk;
			MyDataHelper.Instance.ShowBattleTip(MyDataHelper.BattleTipType.掉血, transCanvas, atk);
			SetHpAndMp();
		}
	}

	public bool IsDead()
	{
		return hp <= 0;
	}

	public void PlaySkillTalk(WuxueItemData wuxueItemData, Action onComplete = null)
	{
		PlayIdle();
		if (wuxueItemData == null)
		{
			onComplete?.Invoke();
		}
		else if (wuxueItemData != null)
		{
			mp -= wuxueItemData.GetCost();
			if (mp < 0)
			{
				mp = 0;
			}
			Text textTip = transCanvasTipRight.FindChildByName("ImageTip2/TextTalk").GetComponent<Text>();
			textTip.text = string.Empty;
			transCanvasTipRight.gameObject.SetActive(value: true);
			this.DelayDoSomething(0.03f, delegate
			{
				textTip.TypeText(wuxueItemData.name, 0.1f, delegate
				{
					this.DelayDoSomething(1f, delegate
					{
						transCanvasTipRight.gameObject.SetActive(value: false);
					});
					this.DelayDoSomething(0.1f, delegate
					{
						onComplete?.Invoke();
					});
				});
			});
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	public void ShowTalk(string talk, Action onComplete)
	{
		Text textTip = transCanvasTipRight.FindChildByName("ImageTip2/TextTalk").GetComponent<Text>();
		textTip.text = string.Empty;
		transCanvasTipRight.gameObject.SetActive(value: true);
		this.DelayDoSomething(0.2f, delegate
		{
			textTip.TypeText(talk, 0.1f, delegate
			{
				this.DelayDoSomething(1f, delegate
				{
					transCanvasTipRight.gameObject.SetActive(value: false);
					onComplete?.Invoke();
				});
			});
		});
	}

	public void PlayNormalAttak(Action onComplete = null)
	{
		PlayAnimation(GetAnimationName(spineAnimationData.GongJi1), loop: false, onComplete);
	}

	public void PlayIdle()
	{
		PlayAnimation(GetAnimationName(spineAnimationData.daiji), loop: true);
	}

	public void PlayMove(Action onComplete = null)
	{
		PlayAnimation(GetAnimationName(spineAnimationData.yidong), loop: false, onComplete);
	}

	public void PlayJumpBack(Action onComplete = null)
	{
		PlayAnimation(GetAnimationName(spineAnimationData.tiaohui), loop: false, onComplete);
	}

	public void PlayHurt(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.shouji)))
		{
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.shouji), loop: false, onComplete);
		}
	}

	public void PlayJifei(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.jifei)))
		{
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.jifei), loop: false, onComplete);
		}
	}

	public void PlayGeDang(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.GeDang)))
		{
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.GeDang), loop: false, onComplete);
		}
	}

	public void PlayShanbi(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.shanbi)))
		{
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.shanbi), loop: false, onComplete);
		}
	}

	public void PlayShanbiBack(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.shanbi)))
		{
			onComplete?.Invoke();
			return;
		}
		skeletonAnimation.state.TimeScale = -1f;
		PlayAnimation(GetAnimationName(spineAnimationData.shanbi), loop: false, delegate
		{
			skeletonAnimation.state.TimeScale = 1f;
			onComplete?.Invoke();
		});
	}

	public void PlayDead(Action onComplete = null)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.siwang)))
		{
			Debug.LogError("该角色 未找到死亡动画");
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.siwang), loop: false, onComplete);
		}
	}

	public void PlaySkill(string animationSkil, Action onComplete = null)
	{
		if (string.IsNullOrEmpty(animationSkil))
		{
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(animationSkil, loop: false, onComplete);
		}
	}

	public void PlayGui(Action onComplete)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.gui)))
		{
			Debug.LogError("该角色 未找到gui动画");
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.gui), loop: false, onComplete);
		}
	}

	public void PlayGuiIdle()
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.gui_daiji)))
		{
			Debug.LogError("该角色 未找到gui_daiji动画");
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.gui_daiji), loop: true);
		}
	}

	public void PlayTiaoRu(Action onComplete)
	{
		if (string.IsNullOrEmpty(GetAnimationName(spineAnimationData.tiaoru)))
		{
			Debug.LogError("该角色 未找到tiaoru动画");
			onComplete?.Invoke();
		}
		else
		{
			PlayAnimation(GetAnimationName(spineAnimationData.tiaoru), loop: false, onComplete);
		}
	}

	public void PlayTiaoRu2(Action onComplete)
	{
		animationName = GetAnimationName(spineAnimationData.tiaoru);
		if (string.IsNullOrEmpty(animationName))
		{
			Debug.LogError("该角色 未找到tiaoru动画");
			onComplete?.Invoke();
		}
		else
		{
			animationName = $"{animationName}2";
			PlayAnimation(animationName, loop: false, onComplete);
		}
	}

	public void OnHurtEnemy(Monster target)
	{
	}
}

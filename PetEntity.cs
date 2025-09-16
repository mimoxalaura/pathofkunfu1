using System.Collections.Generic;
using System.Drawing;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class PetEntity : MonoBehaviour
{
	public enum PetState
	{
		Idle,
		Move
	}

	public enum PetAnimName
	{
		Idle_stand,
		Idle_stand_b,
		Idle_stand_z,
		Idle_lying,
		Walk,
		Walk_b,
		Walk_z,
		Run,
		Run_b,
		Run_z
	}

	private Dictionary<PetAnimName, string> animDic = new Dictionary<PetAnimName, string>
	{
		[PetAnimName.Idle_stand] = "gou/301400001",
		[PetAnimName.Idle_stand_b] = "gou/301400001_b",
		[PetAnimName.Idle_stand_z] = "gou/301400001_z",
		[PetAnimName.Idle_lying] = "gou/300700002",
		[PetAnimName.Walk] = "gou/301000002",
		[PetAnimName.Walk_b] = "gou/301000002_b",
		[PetAnimName.Walk_z] = "gou/301000002_z",
		[PetAnimName.Run] = "gou/301000001",
		[PetAnimName.Run_b] = "gou/301000001_b",
		[PetAnimName.Run_z] = "gou/301000001_z"
	};

	private GameObject obj_pet;

	private GameObject obj_avatar;

	private SkeletonAnimation anim_pet;

	private SkeletonGraphic anim_emoji;

	private MeshRenderer meshRenderer;

	public Text txt_name;

	public PetState currState;

	public Point point;

	public List<Point> Path;

	public Point m_toPoint;

	public int currMapId;

	public int runFrame;

	public int tileMoveFrames = 50;

	public Vector3 m_targetPos;

	public Vector3 m_lastPos;

	public MyDirection myDirction = MyDirection.Left;

	private Vector3 localScale;

	public int runTypeDis = 2;

	public int walkTypeDis;

	private PetAnimName currAnimName;

	private Role playerEntity => MapManager.Instance.Player;

	private void SetPoint(Point point)
	{
		this.point = point;
		SetLayer();
	}

	private void SetPosition(Vector3 pos)
	{
		base.transform.position = pos;
	}

	private void PlayAnim(PetAnimName animName)
	{
		if (currAnimName != animName)
		{
			animDic.TryGetValue(animName, out var value);
			if (!string.IsNullOrEmpty(value))
			{
				anim_pet.state?.SetAnimation(0, value, loop: true);
			}
		}
	}

	private void Awake()
	{
		Transform transform = base.transform.Find("Pet_dog");
		obj_pet = transform.gameObject;
		obj_avatar = base.transform.Find("Canvas/Avatar").gameObject;
		anim_pet = transform.GetComponent<SkeletonAnimation>();
		meshRenderer = transform.GetComponent<MeshRenderer>();
		txt_name = base.transform.Find("Canvas/Name").GetComponent<Text>();
		anim_emoji = base.transform.Find("Canvas/scale/Dialog").GetComponent<SkeletonGraphic>();
		localScale = transform.localScale;
	}

	private void Start()
	{
		OnEndLoadMap();
		txt_name.text = Singleton<LanguageManager>.Instance.GetTextByKey("LittlePetName");
	}

	private void FixedUpdate()
	{
		if (currState == PetState.Move)
		{
			EvolutMotion();
		}
	}

	public void OnBeginLoadMap()
	{
		SetState_Idle();
	}

	public void OnEndLoadMap()
	{
		currMapId = MapManager.Instance.GetLoadingOrCurrMapId();
		if ((bool)playerEntity)
		{
			SetPosition(playerEntity.transform.position);
			SetPoint(playerEntity.GetPoint());
		}
		SetState_Idle();
	}

	public void OnPlayerSetPos(Point playerPoint)
	{
		if (GameManager.Instance.GetLoadingMapId() == -1 && currState == PetState.Idle)
		{
			CheckFollowRole();
		}
	}

	private void CheckFollowRole()
	{
		int num = FunTool.GetDirectDis(point, playerEntity.GetPoint());
		if (currState == PetState.Idle)
		{
			num--;
		}
		if (num > walkTypeDis)
		{
			SetState_Move();
		}
		else
		{
			SetState_Idle();
		}
	}

	private void SetState_Idle()
	{
		currState = PetState.Idle;
		UpdateAnim();
		runFrame = 0;
	}

	private void SetState_Move()
	{
		PetState petState = currState;
		currState = PetState.Move;
		runFrame = 0;
		m_lastPos = base.transform.position;
		List<Point> list = MapManager.Instance.FindPath(currMapId, point, playerEntity.GetPoint());
		if (list == null)
		{
			return;
		}
		Path = list;
		while (Path.Count > 1 && Path[0] == point)
		{
			Path.RemoveAt(0);
		}
		if (Path.Count > 0)
		{
			m_toPoint = Path[0];
			SetDirection();
			NpcMoveType npcMoveType = ((Path.Count > runTypeDis) ? NpcMoveType.Run : NpcMoveType.Walk);
			if (petState != PetState.Move || (npcMoveType == NpcMoveType.Run && npcMoveType != GetMoveType()))
			{
				SetMoveType(npcMoveType);
			}
			UpdateAnim();
		}
		else
		{
			SetState_Idle();
		}
	}

	private void UpdateAnim()
	{
		PetAnimName animName = PetAnimName.Idle_stand;
		if (currState == PetState.Move)
		{
			animName = ((GetMoveType() != NpcMoveType.Walk) ? ((myDirction == MyDirection.Up || myDirction == MyDirection.Left) ? PetAnimName.Run_b : PetAnimName.Run_z) : ((myDirction == MyDirection.Up || myDirction == MyDirection.Left) ? PetAnimName.Walk_b : PetAnimName.Walk_z));
		}
		else if (currState == PetState.Idle)
		{
			animName = ((myDirction == MyDirection.Up || myDirction == MyDirection.Left) ? PetAnimName.Idle_stand_b : PetAnimName.Idle_stand_z);
		}
		PlayAnim(animName);
	}

	public void EvolutMotion(int step = 1)
	{
		if (currState != PetState.Move || GameManager.Instance.GetLoadingMapId() != -1)
		{
			return;
		}
		runFrame += step;
		float num = (float)runFrame / (float)tileMoveFrames;
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(m_toPoint);
		if (tileView == null)
		{
			Debug.LogError($"npcEntity EvolutMotion tileView error:{MapManager.Instance?.GetCurrMapId()}[{m_toPoint.X},{m_toPoint.Y}]");
			return;
		}
		m_targetPos = tileView.Postion;
		base.transform.position = Vector3.Lerp(m_lastPos, m_targetPos, num);
		if (Mathf.Approximately(num, 1f))
		{
			m_lastPos = m_targetPos;
			OnReachTile();
		}
		if (runFrame >= tileMoveFrames)
		{
			OnReachTile();
		}
	}

	public void SetMoveType(NpcMoveType moveType = NpcMoveType.Run, int? specifiedMoveFrames = null)
	{
		tileMoveFrames = GetWalkFrame(moveType);
	}

	public NpcMoveType GetMoveType()
	{
		if (tileMoveFrames != GetWalkFrame())
		{
			return NpcMoveType.Walk;
		}
		return NpcMoveType.Run;
	}

	public int GetWalkFrame(NpcMoveType moveType = NpcMoveType.Run)
	{
		return Singleton<NpcManager>.Instance.GetNpcWalkFrame(moveType) * 2;
	}

	private void OnReachTile()
	{
		SetPoint(m_toPoint);
		Path.RemoveAt(0);
		if (Path.Count > 0)
		{
			m_toPoint = Path[0];
		}
		CheckFollowRole();
	}

	private void SetLayer()
	{
		TileView tileView = MapManager.Instance.curretMapView.GetTileView(point);
		if (tileView != null)
		{
			int pLayer = tileView.tile.PLayer;
			meshRenderer.sortingOrder = pLayer;
			bool flag = tileView.GetTileType() == TileType.WalkableHide;
			obj_pet.SetActive(!flag);
			obj_avatar.SetActive(flag);
		}
	}

	private void SetDirection()
	{
		MyDirection dirction = point.GetDirction2(m_toPoint, myDirction);
		int num = ((dirction != MyDirection.Left && dirction != MyDirection.Down) ? 1 : (-1));
		obj_pet.transform.localScale = new Vector3(localScale.x * (float)num, localScale.y, localScale.z);
		myDirction = dirction;
	}
}

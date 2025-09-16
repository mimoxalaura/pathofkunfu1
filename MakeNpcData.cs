using System.Drawing;
using GProject;
using UnityEngine;

public class MakeNpcData
{
	public NPCData MyData = new NPCData();

	public WeaponType WeaponType = WeaponType.拳;

	public Transform targetTran;

	public MyDirection myDirection = MyDirection.Left;

	public Point point;

	public float scale = 1f;

	public int mapId;

	public bool jqNpc;

	public string npcId_createType = "";

	public string chengHao = "";

	public int roleType;

	public int touchId;

	public string imageShow = "";
}

using System.Collections.Generic;

public interface IJiaoQingable
{
	int jiaoQingId { get; }

	int id { get; }

	int touchId { get; }

	int sex { get; set; }

	NpcAgeState AgeState { get; }

	int attribute { get; set; }

	int lichang { get; set; }

	int sect { get; set; }

	int houseId { get; set; }

	string firstName { get; set; }

	string avatarName { get; }

	Dictionary<string, List<int>> JiaoQing { get; set; }

	List<int> kithKin { get; set; }

	int gang { get; set; }

	int gangLv { get; set; }

	int chaseGang { get; set; }

	bool IsGoOutGangBattle { get; set; }

	int fatherId { get; set; }

	int motherId { get; set; }

	int born { get; set; }

	List<int> characteristicNew { get; set; }

	int workOnShopId { get; set; }

	bool IsWorkOnShop { get; }

	string GetAttributeName(bool mustShow = false);

	int GetMapId();

	string GetName();

	string GetOriginName();

	GangGroup GetMyGangGroup();

	bool IsCapture();

	bool IsServant();

	bool IsAlive();

	bool IsPartner();

	bool IsOnBattleTeam();

	bool CanJoinBattle();

	bool IsCaptureOnGang();

	bool IsDescendant(IJiaoQingable target);

	bool IsJiaoQing(IJiaoQingable target, JiaoQinType jiaoQinType);

	bool IsKithKin(IJiaoQingable target);

	void AddJiaoQing(string property, int id, bool silence = false);

	void AddJiaoQing(JiaoQinType jiaoQinType, int id);

	void RemoveJiaoQing(string property, int id);

	void RemoveJiaoQing(JiaoQinType jiaoQinType, int id);

	string GetJiaoQing(IJiaoQingable target);

	void AddLife(string life);

	long GetCoin();

	long SetCoin(long vaule);
}

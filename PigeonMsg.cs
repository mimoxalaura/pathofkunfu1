public class PigeonMsg
{
	public enum Type
	{
		Default = 1,
		GetAward,
		KillerOrgTask
	}

	public struct SenderNpcData
	{
		public string name;

		public string avatarName;

		public int jiaoQingId;

		public string jiaoQingName;

		public int love;

		public SenderNpcData(int jiaoQingId, string name, string avatarName, string jiaoQingName, int love)
		{
			this.jiaoQingId = jiaoQingId;
			this.name = name;
			this.avatarName = avatarName;
			this.jiaoQingName = jiaoQingName;
			this.love = love;
		}
	}

	public int id;

	public Type type;

	public long timeStamp;

	public bool isAlreadyRead;

	public bool isShowInAlreadyReadTab;

	public string title;

	public string content;

	public SenderNpcData senderNpcData;

	public int taskId;

	public GetAwardPigeonMsgParams getAwardParam;

	public KillerOrgTaskPigeonMsgParams killerOrgTaskParam;
}

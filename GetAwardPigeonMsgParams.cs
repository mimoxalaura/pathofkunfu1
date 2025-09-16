using System.Collections.Generic;

public class GetAwardPigeonMsgParams
{
	public struct ItemPair
	{
		public int itemId;

		public int num;

		public ItemPair(int id, int num)
		{
			itemId = id;
			this.num = num;
		}
	}

	public List<ItemPair> awardList = new List<ItemPair>();
}

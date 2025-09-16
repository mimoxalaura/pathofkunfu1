public class HouseData
{
	public int id { get; set; }

	public int mapId { get; set; }

	public int activateMode { get; set; }

	public string name { get; set; }

	public string touchId { get; set; }

	public string boxName { get; set; }

	public string boxId { get; set; }

	public string icon { get; set; }

	public string iconOwn { get; set; }

	public int iconSort { get; set; } = 800;

	public float offsetX { get; set; }

	public float offsetY { get; set; }

	public string point { get; set; }

	public string touchPoint { get; set; }

	public int price { get; set; }

	public int keyId { get; set; }

	public int safeRange { get; set; } = 1;
}

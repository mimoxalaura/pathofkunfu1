public class ActionConfBase
{
	public int id { get; set; }

	public string changeParam { get; set; }

	public string changeValue { get; set; }

	public string mapReq { get; set; } = string.Empty;

	public int map { get; set; }

	public int place { get; set; }

	public string time { get; set; }

	public string point { get; set; }

	public string explain { get; set; }

	public string stopAnim { get; set; }

	public string dialog { get; set; }

	public int dialogID { get; set; }

	public int totalTime { get; set; }

	public int cdTime { get; set; }

	public int gcdTime { get; set; }

	public string msgTypeParam { get; set; }

	public string msgTypeParam_kithKin { get; set; }

	public string msgTypeParam_kithKin_B { get; set; }

	public int prob { get; set; } = 100;

	public float weight { get; set; } = -1f;

	public int weightGroup { get; set; }

	public int occupy { get; set; }

	public int addLife { get; set; } = 1;
}

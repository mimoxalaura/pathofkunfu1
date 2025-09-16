using System.Collections.Generic;
using SpringGUI;
using UnityEngine;

public class RadarMapExample : MonoBehaviour
{
	public RadarMap RadarMap1;

	public RadarMap RadarMap2;

	public RadarMap RadarMap3;

	public RadarMap RadarMap4;

	public RadarMap RadarMap5;

	public RadarMap RadarMap6;

	private void Awake()
	{
		IList<RMExampleData> datas = new List<RMExampleData>
		{
			new RMExampleData(0.36f),
			new RMExampleData(0.6f),
			new RMExampleData(0.69f),
			new RMExampleData(0.9f),
			new RMExampleData(0.2f),
			new RMExampleData(0.5f)
		};
		IList<RMExampleData> datas2 = new List<RMExampleData>
		{
			new RMExampleData(0.1f),
			new RMExampleData(0.3f),
			new RMExampleData(0.5f),
			new RMExampleData(0.7f),
			new RMExampleData(0.9f),
			new RMExampleData(0f)
		};
		RadarMap1.Inject(datas);
		RadarMap1.Inject(datas2);
		RadarMap2.Inject(datas);
		RadarMap2.Inject(datas2);
		IList<RMExampleData> datas3 = new List<RMExampleData>
		{
			new RMExampleData(0.36f),
			new RMExampleData(0.6f),
			new RMExampleData(0.69f),
			new RMExampleData(0.9f)
		};
		IList<RMExampleData> datas4 = new List<RMExampleData>
		{
			new RMExampleData(1f),
			new RMExampleData(0.73f),
			new RMExampleData(0.5f),
			new RMExampleData(0.9f)
		};
		RadarMap3.Inject(datas);
		RadarMap3.Inject(datas2);
		RadarMap4.Inject(datas3);
		RadarMap4.Inject(datas4);
		RadarMap5.Inject(datas);
		RadarMap5.Inject(datas2);
		IList<RMExampleData> datas5 = new List<RMExampleData>
		{
			new RMExampleData(0f),
			new RMExampleData(0.1f),
			new RMExampleData(0.2f),
			new RMExampleData(0.3f),
			new RMExampleData(0.4f),
			new RMExampleData(0.5f),
			new RMExampleData(0.6f),
			new RMExampleData(0.7f),
			new RMExampleData(0.8f),
			new RMExampleData(0.9f),
			new RMExampleData(1f)
		};
		RadarMap6.Inject(datas5);
	}
}

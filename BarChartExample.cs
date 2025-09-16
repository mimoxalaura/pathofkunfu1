using System.Collections.Generic;
using SpringGUI;
using UnityEngine;

public class BarChartExample : MonoBehaviour
{
	public BarChart BarChart;

	private void Awake()
	{
		new List<float> { 0.6f, 0.8f, 0.1f, 0.2f, 0.5f };
		IList<float>[] datas = new IList<float>[4]
		{
			new List<float> { 0.1f, 0.7f, 0.2f },
			new List<float> { 0.2f, 0.4f, 0.9f },
			new List<float> { 0.5f, 0.1f, 0.2f },
			new List<float> { 0.8f, 0.2f, 0.8f }
		};
		BarChart.Inject(datas);
		BarChart.UnitEnable();
	}
}

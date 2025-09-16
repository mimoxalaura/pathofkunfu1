using System.Collections.Generic;
using SpringGUI;
using UnityEngine;

public class PieGraphExample : MonoBehaviour
{
	public PieGraph PieGraph;

	private void Start()
	{
		PieGraph.Inject(new Pies(new List<PieData>
		{
			new PieData(26f, Color.white)
		}));
		PieGraph.Inject(new List<PieData>
		{
			new PieData(22f, Color.magenta),
			new PieData(15f, Color.red)
		});
		PieGraph.Inject(new List<float> { 12f, 10f }, new List<Color>
		{
			Color.blue,
			Color.black
		});
		PieGraph.Inject(new List<float> { 8f, 7f });
	}
}

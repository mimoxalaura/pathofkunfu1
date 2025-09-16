using System.Collections.Generic;
using SpringGUI;
using UnityEngine;

public class FunctionalGraphExample : MonoBehaviour
{
	public FunctionalGraph FunctionalGraph;

	private void Start()
	{
		FunctionalGraph.Inject(Mathf.Sin, Color.red);
		FunctionalGraph.Inject(new FunctionFormula(Mathf.Cos, Color.green, 2f));
		FunctionalGraph.Inject(new List<FunctionFormula>
		{
			new FunctionFormula(Mathf.Log10, Color.yellow, 2f),
			new FunctionFormula(Mathf.Abs, Color.cyan, 2f)
		});
	}
}

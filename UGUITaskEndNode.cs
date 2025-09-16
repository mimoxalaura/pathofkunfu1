using UnityEngine.UI;

public class UGUITaskEndNode : UGUIBaseUnitNode
{
	public InputField inputDesc;

	private TaskEndNode taskEndNode;

	public override void Start()
	{
		base.Start();
		taskEndNode = node as TaskEndNode;
		inputDesc.text = taskEndNode.desc;
		inputDesc.onValueChanged.AddListener(OnChangeDesc);
		UpdateGUI();
	}

	private void OnChangeDesc(string value)
	{
		taskEndNode.desc = value;
	}

	public override void UpdateGUI()
	{
		node.GetInputPort("prev");
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WordGroupHandle : MonoBehaviour
{
	[Serializable]
	public class ReplacementRule
	{
		public string source;

		public string target;

		public ReplacementRule(string src, string tgt)
		{
			source = src;
			target = tgt;
		}
	}

	[Header("文本替换规则")]
	public List<ReplacementRule> replacementRules = new List<ReplacementRule>
	{
		new ReplacementRule("移动到此处", "Move"),
		new ReplacementRule("查看小地图", "Look"),
		new ReplacementRule("无名集", "Nameless Collection"),
		new ReplacementRule("青萍村", "Green Duckweed Village"),
		new ReplacementRule("承安镇", "Chengan Town"),
		new ReplacementRule("太和山", "Mount Taihe"),
		new ReplacementRule("天涯海阁", "End of the World Pavilion"),
		new ReplacementRule("杭州城", "Hangzhou City"),
		new ReplacementRule("大理", "Dali"),
		new ReplacementRule("五圣教", "Five Saints Cult"),
		new ReplacementRule("桃花坞", "Peach Blossom Cove"),
		new ReplacementRule("襄阳", "Xiangyang"),
		new ReplacementRule("长安", "Chang'an"),
		new ReplacementRule("隋东关", "Sui East Pass"),
		new ReplacementRule("塞外战场", "Board"),
		new ReplacementRule("洛阳城", "Luoyang City"),
		new ReplacementRule("京城", "Imperial Capital"),
		new ReplacementRule("壁城水寨", "Wall City Water Fort"),
		new ReplacementRule("大雪山", "Great Snow Mountain"),
		new ReplacementRule("东瀛", "Eastern Islands")
	};

	private void InitializeDefaultRules()
	{
		replacementRules = new List<ReplacementRule>
		{
			new ReplacementRule("移动到此处", "Move"),
			new ReplacementRule("查看小地图", "Look"),
			new ReplacementRule("无名集", "Nameless Collection"),
			new ReplacementRule("青萍村", "Green Duckweed Village"),
			new ReplacementRule("承安镇", "Chengan Town"),
			new ReplacementRule("太和山", "Mount Taihe"),
			new ReplacementRule("天涯海阁", "End of the World Pavilion"),
			new ReplacementRule("杭州城", "Hangzhou City"),
			new ReplacementRule("大理", "Dali"),
			new ReplacementRule("五圣教", "Five Saints Cult"),
			new ReplacementRule("桃花坞", "Peach Blossom Cove"),
			new ReplacementRule("襄阳", "Xiangyang"),
			new ReplacementRule("长安", "Chang'an"),
			new ReplacementRule("隋东关", "Sui East Pass"),
			new ReplacementRule("洛阳城", "Luoyang City"),
			new ReplacementRule("京城", "Imperial Capital"),
			new ReplacementRule("壁城水寨", "Wall City Water Fort"),
			new ReplacementRule("大雪山", "Great Snow Mountain"),
			new ReplacementRule("东瀛", "Eastern Islands"),
			new ReplacementRule("洛阳", "Luo yang"),
			new ReplacementRule("皇宫", "Huang gong"),
			new ReplacementRule("塞外战场", "BoardDuegon"),
			new ReplacementRule("连环寨", "Lianhuanzhai"),
			new ReplacementRule("龙门石窟", "LongmenKu")
		};
	}

	private void Start()
	{
		Invoke("CheckWord", 0.2f);
	}

	public void CheckWord()
	{
		if (WordManager.Singleton != null && WordManager.Singleton.Open)
		{
			InitializeDefaultRules();
			Text[] componentsInChildren = GetComponentsInChildren<Text>(includeInactive: true);
			foreach (Text textComponent in componentsInChildren)
			{
				ReplaceText(textComponent);
			}
		}
	}

	private void ReplaceText(Text textComponent)
	{
		string text = textComponent.text;
		string text2 = text;
		foreach (ReplacementRule replacementRule in replacementRules)
		{
			text2 = text2.Replace(replacementRule.source, replacementRule.target);
		}
		if (text != text2)
		{
			textComponent.text = text2;
		}
	}
}

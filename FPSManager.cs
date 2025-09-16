using System.Collections.Generic;
using System.Text;
using Unity.Profiling;
using UnityEngine;

public class FPSManager : MonoSingleton<FPSManager>
{
	public float UpdateInterval = 1f;

	[Header("1%low 统计帧数")]
	public int UpdateFrame_low1 = 5000;

	public int debug_TargetFrame = 120;

	public int debug_vSyncCount;

	[Header("进入性能测试状态")]
	public bool performanceDebugState;

	private float timePast;

	private float frames;

	private float fps;

	private string statsText;

	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder verticesRecorder;

	private float f_Fps_low1;

	private List<float> frameTimeList;

	private StringBuilder sb;

	private GUIStyle style = new GUIStyle();

	public void SetTargetFrame(TargetFrameMode mode)
	{
		QualitySettings.vSyncCount = mode switch
		{
			TargetFrameMode.Low => 2, 
			TargetFrameMode.Normal => 1, 
			_ => 0, 
		};
	}

	public void SetTargetFrame()
	{
		SetTargetFrame(TargetFrameMode.Normal);
	}

	private void Start()
	{
		SetTargetFrame();
		frameTimeList = new List<float>();
		sb = new StringBuilder(500);
		style.fontSize = (int)(3f / 128f * (float)Screen.height);
		style.normal.textColor = new Color(0f, 255f, 0f, 255f);
	}

	private void OnEnable()
	{
		fps = 30f;
		f_Fps_low1 = 30f;
		frames = 0f;
		timePast = 0f;
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
	}

	private void OnDisable()
	{
		setPassCallsRecorder.Dispose();
		drawCallsRecorder.Dispose();
		verticesRecorder.Dispose();
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class FPSCounter : MonoBehaviour
{
	// Token: 0x06000164 RID: 356 RVA: 0x0000DCCA File Offset: 0x0000BECA
	public void Awake()
	{
		base.useGUILayout = false;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000DCD3 File Offset: 0x0000BED3
	private static GUIContent TempGuiContent(string s)
	{
		if (FPSCounter.l_hTempGUI == null)
		{
			FPSCounter.l_hTempGUI = new GUIContent();
		}
		FPSCounter.l_hTempGUI.text = s;
		return FPSCounter.l_hTempGUI;
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000DCF8 File Offset: 0x0000BEF8
	public void Update()
	{
		FrameTimingManager.CaptureFrameTimings();
		this.m_nFrameTimingFrames = FrameTimingManager.GetLatestTimings(10U, this.m_hFrameTiming);
		this.m_fAccumulatedTime += Time.unscaledDeltaTime;
		this.m_nAccumulatedFrames++;
		if (this.m_fAccumulatedTime > 1f)
		{
			this.m_fCurrentFPS = (float)this.m_nAccumulatedFrames / this.m_fAccumulatedTime;
			this.m_nAccumulatedFrames = 0;
			this.m_fAccumulatedTime = 0f;
		}
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000DD70 File Offset: 0x0000BF70
	public void OnGUI()
	{
		GUIStyle label = GUI.skin.label;
		float num = (float)Screen.width - 55f;
		float num2 = 175f;
		Rect rect = new Rect(num, 10f, 500f, 20f);
		if ((double)this.m_fCurrentFPS > 0.0)
		{
			int num3 = Mathf.RoundToInt(this.m_fCurrentFPS);
			this.DoNumberGUI(label, num2, ref rect, "FPS:", num3);
		}
		this.DoFloatGUI(label, num2, ref rect, "Time.deltaTime:", Time.deltaTime * 1000f);
		BlurPostEffect blurPostEffect;
		if (base.TryGetComponent<BlurPostEffect>(out blurPostEffect))
		{
			this.DoGUI(label, num2, ref rect, "Blur Quality:", blurPostEffect.GetQualityDisplayString());
		}
		if (this.m_nFrameTimingFrames > 0U)
		{
			double num4;
			double num5;
			FPSCounter.GetFrameTiming(this.m_hFrameTiming, this.m_nFrameTimingFrames, out num4, out num5);
			float num6 = (float)((int)(1.0 / num4));
			float num7 = (float)((int)(1.0 / num5));
			num4 *= 1000.0;
			num5 *= 1000.0;
			this.DoFloatGUI(label, num2, ref rect, "CPU MS:", (float)num4);
			this.DoFloatGUI(label, num2, ref rect, "CPU Frames:", num6);
			this.DoFloatGUI(label, num2, ref rect, "GPU MS:", (float)num5);
			this.DoFloatGUI(label, num2, ref rect, "GPU Frames:", num7);
		}
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
	private static void GetFloatString(List<string> hStringsOut, float fValue)
	{
		int num = Mathf.RoundToInt(Mathf.Abs(fValue) * 1000f);
		SGFW.GameUtils.GetIntegerString(hStringsOut, num);
		if (num < 10)
		{
			hStringsOut.Insert(0, "0");
		}
		if (num < 100)
		{
			hStringsOut.Insert(0, "0");
		}
		if (num < 1000)
		{
			hStringsOut.Insert(0, "0");
		}
		if (hStringsOut.Count > 3)
		{
			hStringsOut.Insert(hStringsOut.Count - 3, ".");
		}
		if (fValue < 0f)
		{
			hStringsOut.Insert(0, "-");
		}
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000DF4C File Offset: 0x0000C14C
	private static void GetFrameTiming(FrameTiming[] hFrameTimings, uint nFrameTimingsCount, out double dCpuFrameTime, out double dGpuFrameTime)
	{
		dCpuFrameTime = 0.0;
		dGpuFrameTime = 0.0;
		int num = 0;
		while ((long)num < (long)((ulong)nFrameTimingsCount))
		{
			dCpuFrameTime += hFrameTimings[num].cpuFrameTime;
			dGpuFrameTime += hFrameTimings[num].gpuFrameTime;
			num++;
		}
		dCpuFrameTime /= nFrameTimingsCount;
		dGpuFrameTime /= nFrameTimingsCount;
		dCpuFrameTime *= 0.001;
		dGpuFrameTime *= 0.001;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000DFCC File Offset: 0x0000C1CC
	private float GetGUIWidth(GUIStyle hLabel, List<string> hContent)
	{
		float num = 0f;
		for (int i = 0; i < hContent.Count; i++)
		{
			num += hLabel.CalcSize(FPSCounter.TempGuiContent(hContent[i])).x;
		}
		return num;
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000E00C File Offset: 0x0000C20C
	private void DoGUILine(ref Rect position, GUIStyle hLabelStyle, List<string> hContent)
	{
		int i = 0;
		int count = hContent.Count;
		while (i < count)
		{
			GUIContent guicontent = FPSCounter.TempGuiContent(hContent[i]);
			GUI.Label(position, guicontent);
			position.x += hLabelStyle.CalcSize(guicontent).x;
			i++;
		}
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000E05E File Offset: 0x0000C25E
	private void DoGUI(GUIStyle hLabelStyle, float fLabelOffset, ref Rect position, string sLabel, string sText)
	{
		this.l_hTempStrings.Clear();
		this.l_hTempStrings.Add(sText);
		this.DoGUI(hLabelStyle, fLabelOffset, ref position, sLabel, this.l_hTempStrings);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000E08C File Offset: 0x0000C28C
	private void DoGUI(GUIStyle hLabelStyle, float fLabelOffset, ref Rect position, string sLabel, List<string> hText)
	{
		float x = position.x;
		position.x -= fLabelOffset;
		GUI.Label(position, FPSCounter.TempGuiContent(sLabel));
		position.x = x;
		position.x -= this.GetGUIWidth(hLabelStyle, hText);
		this.DoGUILine(ref position, hLabelStyle, hText);
		position.x = x;
		position.y += 20f;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000E100 File Offset: 0x0000C300
	private void DoNumberGUI(GUIStyle hLabelStyle, float fLabelOffset, ref Rect position, string sLabel, int nNumber)
	{
		SGFW.GameUtils.GetIntegerString(this.l_hTempStrings, nNumber);
		this.DoGUI(hLabelStyle, fLabelOffset, ref position, sLabel, this.l_hTempStrings);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000E120 File Offset: 0x0000C320
	private void DoFloatGUI(GUIStyle hLabelStyle, float fLabelOffset, ref Rect position, string sLabel, float fValue)
	{
		FPSCounter.GetFloatString(this.l_hTempStrings, fValue);
		this.DoGUI(hLabelStyle, fLabelOffset, ref position, sLabel, this.l_hTempStrings);
	}

	// Token: 0x04000427 RID: 1063
	private List<string> l_hTempStrings = new List<string>(32);

	// Token: 0x04000428 RID: 1064
	private FrameTiming[] m_hFrameTiming = new FrameTiming[60];

	// Token: 0x04000429 RID: 1065
	private uint m_nFrameTimingFrames;

	// Token: 0x0400042A RID: 1066
	private float m_fAccumulatedTime;

	// Token: 0x0400042B RID: 1067
	private int m_nAccumulatedFrames;

	// Token: 0x0400042C RID: 1068
	private float m_fCurrentFPS = -1f;

	// Token: 0x0400042D RID: 1069
	private static GUIContent l_hTempGUI;

	// Token: 0x0400042E RID: 1070
	private const float LineHeight = 20f;
}

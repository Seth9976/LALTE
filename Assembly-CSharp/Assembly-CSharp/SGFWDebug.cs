using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000036 RID: 54
public static class SGFWDebug
{
	// Token: 0x060001E2 RID: 482 RVA: 0x00011836 File Offset: 0x0000FA36
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Init()
	{
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x00011838 File Offset: 0x0000FA38
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(string sString)
	{
		global::UnityEngine.Debug.Log(sString);
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x00011840 File Offset: 0x0000FA40
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(string sString, global::UnityEngine.Object hContext)
	{
		global::UnityEngine.Debug.Log(sString, hContext);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00011849 File Offset: 0x0000FA49
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(bool bCondition, string sString)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.Log(sString);
		}
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00011854 File Offset: 0x0000FA54
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(bool bCondition, string sString, global::UnityEngine.Object hContext)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.Log(sString, hContext);
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00011860 File Offset: 0x0000FA60
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogFormat(string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogFormat(sFormat, args);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00011869 File Offset: 0x0000FA69
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogFormat(global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogFormat(hContext, sFormat, args);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00011873 File Offset: 0x0000FA73
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogFormat(bool bCondition, string sFormat, params object[] args)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogFormat(sFormat, args);
		}
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0001187F File Offset: 0x0000FA7F
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogFormat(bool bCondition, global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogFormat(hContext, sFormat, args);
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0001188C File Offset: 0x0000FA8C
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(string sString)
	{
		global::UnityEngine.Debug.LogWarning(sString);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00011894 File Offset: 0x0000FA94
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(string sString, global::UnityEngine.Object hContext)
	{
		global::UnityEngine.Debug.LogWarning(sString, hContext);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0001189D File Offset: 0x0000FA9D
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(bool bCondition, string sString)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogWarning(sString);
		}
	}

	// Token: 0x060001EE RID: 494 RVA: 0x000118A8 File Offset: 0x0000FAA8
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(bool bCondition, string sString, global::UnityEngine.Object hContext)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogWarning(sString, hContext);
		}
	}

	// Token: 0x060001EF RID: 495 RVA: 0x000118B4 File Offset: 0x0000FAB4
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarningFormat(string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogWarningFormat(sFormat, args);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x000118BD File Offset: 0x0000FABD
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarningFormat(global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogWarningFormat(hContext, sFormat, args);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000118C7 File Offset: 0x0000FAC7
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarningFormat(bool bCondition, string sFormat, params object[] args)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogWarningFormat(sFormat, args);
		}
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x000118D3 File Offset: 0x0000FAD3
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarningFormat(bool bCondition, global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogWarningFormat(hContext, sFormat, args);
		}
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x000118E0 File Offset: 0x0000FAE0
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(string sString)
	{
		global::UnityEngine.Debug.LogError(sString);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x000118E8 File Offset: 0x0000FAE8
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(string sString, global::UnityEngine.Object hContext)
	{
		global::UnityEngine.Debug.LogError(sString, hContext);
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x000118F1 File Offset: 0x0000FAF1
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(bool bCondition, string sString)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogError(sString);
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000118FC File Offset: 0x0000FAFC
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(bool bCondition, string sString, global::UnityEngine.Object hContext)
	{
		if (bCondition)
		{
			global::UnityEngine.Debug.LogError(sString, hContext);
		}
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00011908 File Offset: 0x0000FB08
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogErrorFormat(string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogErrorFormat(sFormat, args);
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00011911 File Offset: 0x0000FB11
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogErrorFormat(global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		global::UnityEngine.Debug.LogErrorFormat(hContext, sFormat, args);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0001191B File Offset: 0x0000FB1B
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogErrorFormat(bool bConditon, string sFormat, params object[] args)
	{
		if (bConditon)
		{
			global::UnityEngine.Debug.LogErrorFormat(sFormat, args);
		}
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00011927 File Offset: 0x0000FB27
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogErrorFormat(bool bConditon, global::UnityEngine.Object hContext, string sFormat, params object[] args)
	{
		if (bConditon)
		{
			global::UnityEngine.Debug.LogErrorFormat(hContext, sFormat, args);
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00011934 File Offset: 0x0000FB34
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void SlotName(int nSlot, string sName)
	{
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00011936 File Offset: 0x0000FB36
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Slot(int nSlot, string sText)
	{
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00011938 File Offset: 0x0000FB38
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Slot(int nSlot, int nNumber)
	{
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0001193A File Offset: 0x0000FB3A
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void Slot(int nSlot, float fNumber, int nDecimals = 2)
	{
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0001193C File Offset: 0x0000FB3C
	[Conditional("SGFWDEBUG")]
	[Conditional("UNITY_EDITOR")]
	public static void SlotFormat(int nSlot, string sLogString, params object[] args)
	{
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0001193E File Offset: 0x0000FB3E
	[Conditional("UNITY_EDITOR")]
	public static void DrawCross(Vector3 vPosition, float fSize, Color color, Transform hTransform = null)
	{
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00011940 File Offset: 0x0000FB40
	[Conditional("UNITY_EDITOR")]
	public static void DrawCross(Vector3 vPosition, Vector3 vAxises, float fSize, Color color, Transform hTransform = null)
	{
		Vector3 vector = Vector3.up * vAxises.y * fSize * 0.5f;
		Vector3 vector2 = Vector3.right * vAxises.x * fSize * 0.5f;
		Vector3 vector3 = Vector3.forward * vAxises.z * fSize * 0.5f;
		if (hTransform != null)
		{
			vPosition = hTransform.TransformPoint(vPosition);
			vector = hTransform.TransformVector(vector);
			vector2 = hTransform.TransformVector(vector2);
			vector3 = hTransform.TransformVector(vector3);
		}
		if (vector.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector, vPosition + vector, color);
		}
		if (vector2.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector2, vPosition + vector2, color);
		}
		if (vector3.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector3, vPosition + vector3, color);
		}
	}

	// Token: 0x06000202 RID: 514 RVA: 0x00011A45 File Offset: 0x0000FC45
	[Conditional("UNITY_EDITOR")]
	public static void DrawCross(Vector3 vPosition, float fSize, Color color, float fDuration, Transform hTransform = null)
	{
	}

	// Token: 0x06000203 RID: 515 RVA: 0x00011A48 File Offset: 0x0000FC48
	[Conditional("UNITY_EDITOR")]
	public static void DrawCross(Vector3 vPosition, Vector3 vAxises, float fSize, Color color, float fDuration, Transform hTransform = null)
	{
		Vector3 vector = Vector3.up * vAxises.y * fSize * 0.5f;
		Vector3 vector2 = Vector3.right * vAxises.x * fSize * 0.5f;
		Vector3 vector3 = Vector3.forward * vAxises.z * fSize * 0.5f;
		if (hTransform != null)
		{
			vPosition = hTransform.TransformPoint(vPosition);
			vector = hTransform.TransformVector(vector);
			vector2 = hTransform.TransformVector(vector2);
			vector3 = hTransform.TransformVector(vector3);
		}
		if (vector.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector, vPosition + vector, color, fDuration);
		}
		if (vector2.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector2, vPosition + vector2, color, fDuration);
		}
		if (vector3.magnitude > 0f)
		{
			global::UnityEngine.Debug.DrawLine(vPosition - vector3, vPosition + vector3, color, fDuration);
		}
	}

	// Token: 0x0200020D RID: 525
	public static class GameView
	{
		// Token: 0x06001A78 RID: 6776 RVA: 0x000DF47E File Offset: 0x000DD67E
		[Conditional("UNITY_EDITOR")]
		public static void DrawScreenCross(Color cColor)
		{
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x000DF480 File Offset: 0x000DD680
		[Conditional("UNITY_EDITOR")]
		public static void DrawRuleOfThirds(Color cColor, Rect screenRect)
		{
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x000DF482 File Offset: 0x000DD682
		[Conditional("UNITY_EDITOR")]
		public static void DrawGoldenRatioSpiral(SGFWDebug.GameView.GoldenRatioDrawMode nMode, Color cColor, Rect screenRect, bool bFlipH = false, bool bFlipV = false)
		{
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x000DF484 File Offset: 0x000DD684
		[Conditional("UNITY_EDITOR")]
		public static void DrawGoldenTriangle(Color cColor, Rect screenRect, bool bFlip = false)
		{
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x000DF486 File Offset: 0x000DD686
		[Conditional("UNITY_EDITOR")]
		public static void DrawGoldenRatioGrid(Color cColor, Rect screenRect)
		{
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x000DF488 File Offset: 0x000DD688
		[Conditional("UNITY_EDITOR")]
		public static void DrawSafeFrame(float fTitleSafe, float fActionSafe)
		{
		}

		// Token: 0x020004E0 RID: 1248
		public enum GoldenRatioDrawMode
		{
			// Token: 0x04002E75 RID: 11893
			None,
			// Token: 0x04002E76 RID: 11894
			Rects,
			// Token: 0x04002E77 RID: 11895
			SpiralApproximation,
			// Token: 0x04002E78 RID: 11896
			RectsAndSpiralApproximation
		}
	}
}

using System;
using System.Diagnostics;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02000200 RID: 512
	public static class FDebug
	{
		// Token: 0x06000F26 RID: 3878 RVA: 0x00027A0D File Offset: 0x00025C0D
		public static void Log(string log)
		{
			global::UnityEngine.Debug.Log("LOG: " + log);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00027A20 File Offset: 0x00025C20
		public static void Log(string log, string category)
		{
			global::UnityEngine.Debug.Log(string.Concat(new string[]
			{
				FDebug.MarkerColor("#1A6600"),
				"[",
				category,
				"]",
				FDebug.EndColorMarker(),
				" ",
				log
			}));
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00027A72 File Offset: 0x00025C72
		public static void LogRed(string log)
		{
			global::UnityEngine.Debug.Log(FDebug.MarkerColor("red") + log + FDebug.EndColorMarker());
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00027A8E File Offset: 0x00025C8E
		public static void LogOrange(string log)
		{
			global::UnityEngine.Debug.Log(FDebug.MarkerColor("#D1681D") + log + FDebug.EndColorMarker());
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00027AAA File Offset: 0x00025CAA
		public static void LogYellow(string log)
		{
			global::UnityEngine.Debug.Log(FDebug.MarkerColor("#E0D300") + log + FDebug.EndColorMarker());
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00027AC6 File Offset: 0x00025CC6
		public static void StartMeasure()
		{
			FDebug._debugWatch.Reset();
			FDebug._debugWatch.Start();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00027ADC File Offset: 0x00025CDC
		public static void PauseMeasure()
		{
			FDebug._debugWatch.Stop();
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00027AE8 File Offset: 0x00025CE8
		public static void ResumeMeasure()
		{
			FDebug._debugWatch.Start();
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00027AF4 File Offset: 0x00025CF4
		public static void EndMeasureAndLog(string v)
		{
			FDebug._debugWatch.Stop();
			global::UnityEngine.Debug.Log(string.Concat(new string[]
			{
				"Measure ",
				v,
				": ",
				FDebug._debugWatch.ElapsedTicks.ToString(),
				" ticks   ",
				FDebug._debugWatch.ElapsedMilliseconds.ToString(),
				"ms"
			}));
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00027B69 File Offset: 0x00025D69
		public static string MarkerColor(string color)
		{
			return "<color='" + color + "'>";
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00027B7B File Offset: 0x00025D7B
		public static string EndColorMarker()
		{
			return "</color>";
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00027B84 File Offset: 0x00025D84
		public static void DrawBounds2D(this Bounds b, Color c, float y = 0f, float scale = 1f, float duration = 1.1f)
		{
			Vector3 vector = new Vector3(b.max.x, y, b.max.z) * scale;
			Vector3 vector2 = new Vector3(b.max.x, y, b.min.z) * scale;
			Vector3 vector3 = new Vector3(b.min.x, y, b.min.z) * scale;
			Vector3 vector4 = new Vector3(b.min.x, y, b.max.z) * scale;
			global::UnityEngine.Debug.DrawLine(vector, vector2, c, duration);
			global::UnityEngine.Debug.DrawLine(vector2, vector3, c, duration);
			global::UnityEngine.Debug.DrawLine(vector2, vector3, c, duration);
			global::UnityEngine.Debug.DrawLine(vector3, vector4, c, duration);
			global::UnityEngine.Debug.DrawLine(vector4, vector, c, duration);
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00027C58 File Offset: 0x00025E58
		public static void DrawBounds3D(this Bounds b, Color c, float scale = 1f)
		{
			Vector3 vector = new Vector3(b.max.x, b.min.y, b.max.z) * scale;
			Vector3 vector2 = new Vector3(b.max.x, b.min.y, b.min.z) * scale;
			Vector3 vector3 = new Vector3(b.min.x, b.min.y, b.min.z) * scale;
			Vector3 vector4 = new Vector3(b.min.x, b.min.y, b.max.z) * scale;
			global::UnityEngine.Debug.DrawLine(vector, vector2, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector2, vector3, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector2, vector3, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector3, vector4, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector4, vector, c, 1.1f);
			Vector3 vector5 = new Vector3(b.max.x, b.max.y, b.max.z) * scale;
			Vector3 vector6 = new Vector3(b.max.x, b.max.y, b.min.z) * scale;
			Vector3 vector7 = new Vector3(b.min.x, b.max.y, b.min.z) * scale;
			Vector3 vector8 = new Vector3(b.min.x, b.max.y, b.max.z) * scale;
			global::UnityEngine.Debug.DrawLine(vector5, vector6, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector6, vector7, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector6, vector7, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector7, vector8, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector8, vector5, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector, vector, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector6, vector2, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector3, vector7, c, 1.1f);
			global::UnityEngine.Debug.DrawLine(vector4, vector8, c, 1.1f);
		}

		// Token: 0x04000AB9 RID: 2745
		private static readonly Stopwatch _debugWatch = new Stopwatch();
	}
}

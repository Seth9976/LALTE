using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x020001A2 RID: 418
	public static class Warning
	{
		// Token: 0x06000B45 RID: 2885 RVA: 0x0000D95F File Offset: 0x0000BB5F
		public static void Log(string message, Warning.Logger logger, bool logInEditMode = false)
		{
			if (!logInEditMode && !Application.isPlaying)
			{
				return;
			}
			if (Warning.logged)
			{
				return;
			}
			if (logger != null)
			{
				logger(message);
			}
			Warning.logged = true;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0000D984 File Offset: 0x0000BB84
		public static void Log(string message, Transform context, bool logInEditMode = false)
		{
			if (!logInEditMode && !Application.isPlaying)
			{
				return;
			}
			if (Warning.logged)
			{
				return;
			}
			Debug.LogWarning(message, context);
			Warning.logged = true;
		}

		// Token: 0x040007BE RID: 1982
		public static bool logged;

		// Token: 0x02000264 RID: 612
		// (Invoke) Token: 0x06001189 RID: 4489
		public delegate void Logger(string message);
	}
}

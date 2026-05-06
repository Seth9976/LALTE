using System;
using System.Diagnostics;
using Rewired;

// Token: 0x02000238 RID: 568
internal static class zSuCaQiQGluwCrhpCKqacoEgyLMUB
{
	// Token: 0x0600196B RID: 6507 RVA: 0x000231B3 File Offset: 0x000213B3
	[Conditional("XBOXONE_DEBUG")]
	public static void mRUzXRWwKznNlaoSqcWoKSnvEIbN(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.Log("[XBOXONE_DEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000231DA File Offset: 0x000213DA
	[Conditional("XBOXONE_DEBUG")]
	public static void IcBfdTJRDQEjPsDvEgnjbUevSWwBb(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.LogWarning("[XBOXONE_DEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x00023201 File Offset: 0x00021401
	[Conditional("XBOXONE_DEBUG")]
	public static void rYUCWYCZfrtRSuVJYobqoCamxpavA(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.LogError("[XBOXONE_DEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}
}

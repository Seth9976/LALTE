using System;
using System.Diagnostics;
using Rewired;

// Token: 0x0200028B RID: 651
internal static class yUlqOcLjiGainhKrJFpDdcVFpgbyb
{
	// Token: 0x06001391 RID: 5009 RVA: 0x0000C786 File Offset: 0x0000A986
	[Conditional("STEAM_DEBUG")]
	public static void DUQjStrYKoFbHymFVnVAcGNNhFtDA(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.Log("[STEAMDEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0000C7AD File Offset: 0x0000A9AD
	[Conditional("STEAM_DEBUG")]
	public static void fMHalhkkDJPYziuuvyFTuYQRVKgj(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.LogWarning("[STEAMDEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
	[Conditional("STEAM_DEBUG")]
	public static void GBKsTaeRlmynmHdIpEkUGqAEIoqCb(object A_0)
	{
		if (A_0 == null)
		{
			A_0 = string.Empty;
		}
		Logger.LogError("[STEAMDEBUG] " + ((A_0 != null) ? A_0.ToString() : null));
	}
}

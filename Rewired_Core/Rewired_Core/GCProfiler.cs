using System;
using System.Diagnostics;

namespace Rewired
{
	// Token: 0x020000B6 RID: 182
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class GCProfiler
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x00011D31 File Offset: 0x0000FF31
		[Conditional("ENABLE_GCPROFILER")]
		public static void Begin(string name)
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00011D31 File Offset: 0x0000FF31
		[Conditional("ENABLE_GCPROFILER")]
		public static void End()
		{
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00011D31 File Offset: 0x0000FF31
		[Conditional("ENABLE_GCPROFILER")]
		public static void LogReport()
		{
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00011D31 File Offset: 0x0000FF31
		[Conditional("ENABLE_GCPROFILER")]
		public static void Clear()
		{
		}
	}
}

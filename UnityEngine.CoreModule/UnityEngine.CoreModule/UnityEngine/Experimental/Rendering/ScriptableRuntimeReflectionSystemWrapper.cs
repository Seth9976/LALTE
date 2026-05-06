using System;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000473 RID: 1139
	[RequiredByNativeCode]
	internal class ScriptableRuntimeReflectionSystemWrapper
	{
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x0600283A RID: 10298 RVA: 0x0004305F File Offset: 0x0004125F
		// (set) Token: 0x0600283B RID: 10299 RVA: 0x00043067 File Offset: 0x00041267
		internal IScriptableRuntimeReflectionSystem implementation { get; set; }

		// Token: 0x0600283C RID: 10300 RVA: 0x00043070 File Offset: 0x00041270
		[RequiredByNativeCode]
		private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(out bool result)
		{
			result = this.implementation != null && this.implementation.TickRealtimeProbes();
		}
	}
}

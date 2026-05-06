using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007F RID: 127
	public class CCheckFileSignature_t_CallResult
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x000083A8 File Offset: 0x000065A8
		~CCheckFileSignature_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CCheckFileSignature_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000083E4 File Offset: 0x000065E4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_CheckFileSignature_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CCheckFileSignature_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CCheckFileSignature_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007C RID: 124
		private ulong m_Handle;
	}
}

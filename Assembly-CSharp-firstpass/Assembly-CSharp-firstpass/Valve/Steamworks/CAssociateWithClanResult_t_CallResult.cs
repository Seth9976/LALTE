using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x0200007D RID: 125
	public class CAssociateWithClanResult_t_CallResult
	{
		// Token: 0x060006B8 RID: 1720 RVA: 0x000082D8 File Offset: 0x000064D8
		~CAssociateWithClanResult_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAssociateWithClanResult_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00008314 File Offset: 0x00006514
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_AssociateWithClanResult_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CAssociateWithClanResult_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CAssociateWithClanResult_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x0400007A RID: 122
		private ulong m_Handle;
	}
}

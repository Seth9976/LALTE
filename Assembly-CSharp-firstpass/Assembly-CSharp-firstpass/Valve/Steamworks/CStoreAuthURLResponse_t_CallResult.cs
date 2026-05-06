using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000055 RID: 85
	public class CStoreAuthURLResponse_t_CallResult
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x00007298 File Offset: 0x00005498
		~CStoreAuthURLResponse_t_CallResult()
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStoreAuthURLResponse_t_RemoveCallResult(this.m_Handle);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000072D4 File Offset: 0x000054D4
		public void Set(ulong hAPICall, NativeEntrypoints.SteamAPI_StoreAuthURLResponse_t_CallResult func)
		{
			if (this.m_Handle != 0UL)
			{
				NativeEntrypoints.CStoreAuthURLResponse_t_RemoveCallResult(this.m_Handle);
			}
			this.m_Handle = NativeEntrypoints.CStoreAuthURLResponse_t_SetCallResult(hAPICall, func);
		}

		// Token: 0x04000052 RID: 82
		private ulong m_Handle;
	}
}

using System;

namespace Valve.Steamworks
{
	// Token: 0x0200002B RID: 43
	public abstract class ISteamVideo
	{
		// Token: 0x060002CD RID: 717
		public abstract IntPtr GetIntPtr();

		// Token: 0x060002CE RID: 718
		public abstract void GetVideoURL(uint unVideoAppID);

		// Token: 0x060002CF RID: 719
		public abstract bool IsBroadcasting(ref int pnNumViewers);

		// Token: 0x060002D0 RID: 720
		public abstract void GetOPFSettings(uint unVideoAppID);

		// Token: 0x060002D1 RID: 721
		public abstract bool GetOPFStringForApp(uint unVideoAppID, string pchBuffer, ref int pnBufferSize);
	}
}

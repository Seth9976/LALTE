using System;
using System.Runtime.InteropServices;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048E RID: 1166
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal struct PinnedGCHandle : IDisposable
	{
		// Token: 0x06002EFA RID: 12026 RVA: 0x000322DC File Offset: 0x000304DC
		public PinnedGCHandle(object A_1)
		{
			this.dAPccMbgihVkOpImlgBKZyUuRgghA = GCHandle.Alloc(A_1, 3);
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000B3FF4 File Offset: 0x000B21F4
		public void Dispose()
		{
			if (this.dAPccMbgihVkOpImlgBKZyUuRgghA.IsAllocated)
			{
				this.dAPccMbgihVkOpImlgBKZyUuRgghA.Free();
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06002EFC RID: 12028 RVA: 0x000B4020 File Offset: 0x000B2220
		public IntPtr Pointer
		{
			get
			{
				if (!this.dAPccMbgihVkOpImlgBKZyUuRgghA.IsAllocated)
				{
					return IntPtr.Zero;
				}
				return this.dAPccMbgihVkOpImlgBKZyUuRgghA.AddrOfPinnedObject();
			}
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000322EB File Offset: 0x000304EB
		public static implicit operator IntPtr(PinnedGCHandle handle)
		{
			return handle.Pointer;
		}

		// Token: 0x04001BB6 RID: 7094
		private readonly GCHandle dAPccMbgihVkOpImlgBKZyUuRgghA;
	}
}

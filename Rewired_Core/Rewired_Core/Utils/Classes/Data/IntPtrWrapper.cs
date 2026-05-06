using System;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004CD RID: 1229
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class IntPtrWrapper
	{
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000350F9 File Offset: 0x000332F9
		public bool IsValid
		{
			get
			{
				return this.tmqZGeDQHmCtQBiebgYxKqGLdGaFb != IntPtr.Zero;
			}
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x0003510B File Offset: 0x0003330B
		public IntPtrWrapper(IntPtr A_1)
		{
			this.tmqZGeDQHmCtQBiebgYxKqGLdGaFb = A_1;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x0003511A File Offset: 0x0003331A
		public void Clear()
		{
			this.tmqZGeDQHmCtQBiebgYxKqGLdGaFb = IntPtr.Zero;
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x00035127 File Offset: 0x00033327
		public static implicit operator IntPtr(IntPtrWrapper obj)
		{
			if (obj == null)
			{
				return IntPtr.Zero;
			}
			return obj.tmqZGeDQHmCtQBiebgYxKqGLdGaFb;
		}

		// Token: 0x04001CD4 RID: 7380
		private IntPtr tmqZGeDQHmCtQBiebgYxKqGLdGaFb;
	}
}

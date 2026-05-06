using System;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004BB RID: 1211
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal struct ReadOnlyArrayStruct<T>
	{
		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x0600319D RID: 12701 RVA: 0x00034482 File Offset: 0x00032682
		public int Length
		{
			get
			{
				if (this.guziNXFswduYALdMLlVlImffYoDk == null)
				{
					return 0;
				}
				return this.guziNXFswduYALdMLlVlImffYoDk.Length;
			}
		}

		// Token: 0x17000ADF RID: 2783
		public T this[int index]
		{
			get
			{
				return this.guziNXFswduYALdMLlVlImffYoDk[index];
			}
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x000344A4 File Offset: 0x000326A4
		public ReadOnlyArrayStruct(T[] A_1)
		{
			this.guziNXFswduYALdMLlVlImffYoDk = A_1;
		}

		// Token: 0x04001C8A RID: 7306
		private T[] guziNXFswduYALdMLlVlImffYoDk;
	}
}

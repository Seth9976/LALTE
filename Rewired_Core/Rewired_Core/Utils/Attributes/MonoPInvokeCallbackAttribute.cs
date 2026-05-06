using System;

namespace Rewired.Utils.Attributes
{
	// Token: 0x020004F5 RID: 1269
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class MonoPInvokeCallbackAttribute : Attribute
	{
		// Token: 0x060033DF RID: 13279 RVA: 0x00036A3C File Offset: 0x00034C3C
		public MonoPInvokeCallbackAttribute(Type A_1)
		{
			this.type = A_1;
		}

		// Token: 0x04001D36 RID: 7478
		private Type type;
	}
}

using System;

namespace Rewired.Utils
{
	// Token: 0x02000449 RID: 1097
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class SafeDelegate : ICloneable
	{
		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002B5A RID: 11098
		internal abstract int Count { get; }

		// Token: 0x06002B5B RID: 11099
		internal abstract void RemoveDelegateOrAllDelegatesFromAnObject(object obj);

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002B5C RID: 11100
		// (set) Token: 0x06002B5D RID: 11101
		internal abstract Action<Exception> ExceptionHandler { get; set; }

		// Token: 0x06002B5E RID: 11102
		internal abstract void Clear();

		// Token: 0x06002B5F RID: 11103
		public abstract object Clone();

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002B60 RID: 11104 RVA: 0x0002F985 File Offset: 0x0002DB85
		// (set) Token: 0x06002B61 RID: 11105 RVA: 0x0002F98C File Offset: 0x0002DB8C
		internal static Action<Exception> S_ExceptionHandler
		{
			get
			{
				return SafeDelegate.ezrhfrwpazEhMYUODVZtLcrSokSr;
			}
			set
			{
				SafeDelegate.ezrhfrwpazEhMYUODVZtLcrSokSr = value;
			}
		}

		// Token: 0x04001A72 RID: 6770
		private static Action<Exception> ezrhfrwpazEhMYUODVZtLcrSokSr;
	}
}

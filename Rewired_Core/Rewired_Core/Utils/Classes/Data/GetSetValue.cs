using System;
using Rewired.Utils.Interfaces;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004DC RID: 1244
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal sealed class GetSetValue<T> : IGetSetValue<T>, IGetValue<T>, ISetValue<T>
	{
		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x00036685 File Offset: 0x00034885
		// (set) Token: 0x0600336A RID: 13162 RVA: 0x0003668D File Offset: 0x0003488D
		public Func<T> getValueDelegate
		{
			get
			{
				return this.IFBEMYaRhIDIQQYVvFALRTkhqgcS;
			}
			set
			{
				this.IFBEMYaRhIDIQQYVvFALRTkhqgcS = value;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x00036696 File Offset: 0x00034896
		// (set) Token: 0x0600336C RID: 13164 RVA: 0x0003669E File Offset: 0x0003489E
		public Action<T> setValueDelegate
		{
			get
			{
				return this.veoJkMpgMwrtiJMVhzqIxnUkmHZt;
			}
			set
			{
				this.veoJkMpgMwrtiJMVhzqIxnUkmHZt = value;
			}
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x000366A7 File Offset: 0x000348A7
		public GetSetValue(Func<T> A_1, Action<T> A_2)
		{
			this.IFBEMYaRhIDIQQYVvFALRTkhqgcS = A_1;
			this.veoJkMpgMwrtiJMVhzqIxnUkmHZt = A_2;
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x000366BD File Offset: 0x000348BD
		public T GetValue()
		{
			if (this.IFBEMYaRhIDIQQYVvFALRTkhqgcS == null)
			{
				throw new ArgumentNullException("getValueDelegate");
			}
			return this.IFBEMYaRhIDIQQYVvFALRTkhqgcS.Invoke();
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x000366DD File Offset: 0x000348DD
		public void SetValue(T value)
		{
			if (this.veoJkMpgMwrtiJMVhzqIxnUkmHZt == null)
			{
				throw new ArgumentNullException("setValueDelegate");
			}
			this.veoJkMpgMwrtiJMVhzqIxnUkmHZt.Invoke(value);
		}

		// Token: 0x04001D1D RID: 7453
		private Func<T> IFBEMYaRhIDIQQYVvFALRTkhqgcS;

		// Token: 0x04001D1E RID: 7454
		private Action<T> veoJkMpgMwrtiJMVhzqIxnUkmHZt;
	}
}

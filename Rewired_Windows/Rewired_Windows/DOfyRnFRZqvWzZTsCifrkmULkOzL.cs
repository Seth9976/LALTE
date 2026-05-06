using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020000EE RID: 238
internal class DOfyRnFRZqvWzZTsCifrkmULkOzL
{
	// Token: 0x06000887 RID: 2183 RVA: 0x000073CA File Offset: 0x000055CA
	public DOfyRnFRZqvWzZTsCifrkmULkOzL(int A_1)
	{
		this.quozwJaiwyHGencQDnInUnlvPgcg = Marshal.AllocHGlobal(IntPtr.Size * A_1);
		this.PqBpKkiKebQjpObiasVkfPKHTfzS = new List<Delegate>();
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000888 RID: 2184 RVA: 0x000073EF File Offset: 0x000055EF
	public IntPtr XgFPRsCpmytdcrGPbYuLYNronJrt
	{
		get
		{
			return this.quozwJaiwyHGencQDnInUnlvPgcg;
		}
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0002A010 File Offset: 0x00028210
	public unsafe void jQRtHzGUiUohLYlxQzUYmRPYGcey(Delegate A_1)
	{
		int count = this.PqBpKkiKebQjpObiasVkfPKHTfzS.Count;
		this.PqBpKkiKebQjpObiasVkfPKHTfzS.Add(A_1);
		*(IntPtr*)((byte*)(void*)this.quozwJaiwyHGencQDnInUnlvPgcg + (IntPtr)count * (IntPtr)sizeof(IntPtr)) = Marshal.GetFunctionPointerForDelegate(A_1);
	}

	// Token: 0x04000838 RID: 2104
	private readonly List<Delegate> PqBpKkiKebQjpObiasVkfPKHTfzS;

	// Token: 0x04000839 RID: 2105
	private readonly IntPtr quozwJaiwyHGencQDnInUnlvPgcg;
}

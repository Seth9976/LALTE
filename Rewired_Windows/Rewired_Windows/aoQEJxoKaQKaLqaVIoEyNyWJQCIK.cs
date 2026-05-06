using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x020000ED RID: 237
internal abstract class aoQEJxoKaQKaLqaVIoEyNyWJQCIK : BNSkwOyqAtQhmtCDNJaXzJNbbjkm
{
	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000880 RID: 2176 RVA: 0x000073B9 File Offset: 0x000055B9
	// (set) Token: 0x06000881 RID: 2177 RVA: 0x000073C1 File Offset: 0x000055C1
	public IGMHYdTVWgBBIiWHhbAclxIyitwD OBiUXZZoLvlCOyUtXcNlXcyNzDcj { get; private set; }

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000882 RID: 2178
	protected abstract DOfyRnFRZqvWzZTsCifrkmULkOzL QdbBILkEOUWkSrUiBguwYwUkomMHA { get; }

	// Token: 0x06000883 RID: 2179 RVA: 0x00029F20 File Offset: 0x00028120
	public unsafe virtual void FawREQQHeBgfMkLmZBzCTsBvUlss(IGMHYdTVWgBBIiWHhbAclxIyitwD A_1)
	{
		this.OBiUXZZoLvlCOyUtXcNlXcyNzDcj = A_1;
		base.lAZLwWFlntmBotgaWznQtlHJlPXv = Marshal.AllocHGlobal(IntPtr.Size * 2);
		GCHandle gchandle = GCHandle.Alloc(this);
		Marshal.WriteIntPtr(base.lAZLwWFlntmBotgaWznQtlHJlPXv, this.QdbBILkEOUWkSrUiBguwYwUkomMHA.XgFPRsCpmytdcrGPbYuLYNronJrt);
		*(IntPtr*)((byte*)(void*)base.lAZLwWFlntmBotgaWznQtlHJlPXv + sizeof(IntPtr)) = GCHandle.ToIntPtr(gchandle);
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00029F7C File Offset: 0x0002817C
	protected unsafe override void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (base.lAZLwWFlntmBotgaWznQtlHJlPXv != IntPtr.Zero)
		{
			GCHandle.FromIntPtr(*(IntPtr*)((byte*)(void*)base.lAZLwWFlntmBotgaWznQtlHJlPXv + sizeof(IntPtr))).Free();
			Marshal.FreeHGlobal(base.lAZLwWFlntmBotgaWznQtlHJlPXv);
			base.lAZLwWFlntmBotgaWznQtlHJlPXv = IntPtr.Zero;
		}
		this.OBiUXZZoLvlCOyUtXcNlXcyNzDcj = null;
		base.GrwGosUQDXkAAFogxIRNahwqTVnCA(A_1);
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00029FE0 File Offset: 0x000281E0
	internal unsafe static \u0001 pNOhoHNOLPrbCHXHegyuceBmtFgt<\u0001>(IntPtr A_0) where \u0001 : aoQEJxoKaQKaLqaVIoEyNyWJQCIK
	{
		return (\u0001)((object)GCHandle.FromIntPtr(*(IntPtr*)((byte*)(void*)A_0 + sizeof(IntPtr))).Target);
	}

	// Token: 0x04000837 RID: 2103
	[CompilerGenerated]
	private IGMHYdTVWgBBIiWHhbAclxIyitwD AWqhqGmyMAUEiQIBGHzaVeXmvHqU;
}

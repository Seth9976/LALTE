using System;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000F1 RID: 241
[StructLayout(0)]
internal class XbjZtKDBfGJKUECNesygvIaZRVDV
{
	// Token: 0x06000895 RID: 2197 RVA: 0x00007411 File Offset: 0x00005611
	public XbjZtKDBfGJKUECNesygvIaZRVDV(IntPtr A_1)
	{
		this.XgFPRsCpmytdcrGPbYuLYNronJrt = A_1;
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x00007420 File Offset: 0x00005620
	public unsafe XbjZtKDBfGJKUECNesygvIaZRVDV(void* A_1)
	{
		this.XgFPRsCpmytdcrGPbYuLYNronJrt = new IntPtr(A_1);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x00007434 File Offset: 0x00005634
	public static IntPtr xrwoEjppaivTnqxFdfIxzJHtMAlx(XbjZtKDBfGJKUECNesygvIaZRVDV A_0)
	{
		return A_0.XgFPRsCpmytdcrGPbYuLYNronJrt;
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0000743C File Offset: 0x0000563C
	public static XbjZtKDBfGJKUECNesygvIaZRVDV WfGEyvRiPjxUePHmWkSVlGagAHSW(IntPtr A_0)
	{
		return new XbjZtKDBfGJKUECNesygvIaZRVDV(A_0);
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x00007444 File Offset: 0x00005644
	public unsafe static void* WfGEyvRiPjxUePHmWkSVlGagAHSW(XbjZtKDBfGJKUECNesygvIaZRVDV A_0)
	{
		return (void*)A_0.XgFPRsCpmytdcrGPbYuLYNronJrt;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x00007451 File Offset: 0x00005651
	public unsafe static XbjZtKDBfGJKUECNesygvIaZRVDV xrwoEjppaivTnqxFdfIxzJHtMAlx(void* A_0)
	{
		return new XbjZtKDBfGJKUECNesygvIaZRVDV(A_0);
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x00007459 File Offset: 0x00005659
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}", new object[] { this.XgFPRsCpmytdcrGPbYuLYNronJrt });
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0000747E File Offset: 0x0000567E
	public string riWBxDLsiZRTjjTBXlCbqizaZtXb(string A_1)
	{
		if (A_1 == null)
		{
			return this.ToString();
		}
		return string.Format(CultureInfo.CurrentCulture, "{0}", new object[] { this.XgFPRsCpmytdcrGPbYuLYNronJrt.ToString(A_1) });
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x000074AE File Offset: 0x000056AE
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return this.XgFPRsCpmytdcrGPbYuLYNronJrt.ToInt32();
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x000074BB File Offset: 0x000056BB
	public bool yWYtDZhABSkYOjJVZboiuvlmCIkG(XbjZtKDBfGJKUECNesygvIaZRVDV A_1)
	{
		return this.XgFPRsCpmytdcrGPbYuLYNronJrt == A_1.XgFPRsCpmytdcrGPbYuLYNronJrt;
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x000074CE File Offset: 0x000056CE
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		return A_1 != null && A_1.GetType() == typeof(XbjZtKDBfGJKUECNesygvIaZRVDV) && this.yWYtDZhABSkYOjJVZboiuvlmCIkG((XbjZtKDBfGJKUECNesygvIaZRVDV)A_1);
	}

	// Token: 0x0400083F RID: 2111
	public IntPtr XgFPRsCpmytdcrGPbYuLYNronJrt;
}

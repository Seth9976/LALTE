using System;
using System.Runtime.InteropServices;

// Token: 0x02000159 RID: 345
internal class kPWXmNwzwNimuNKNnmqztbckSToP : IDisposable
{
	// Token: 0x06000B4D RID: 2893 RVA: 0x0002DD34 File Offset: 0x0002BF34
	public void bobMUnEqXQDgPeLYGDsklarNwcyiA(Action<IntPtr, IntPtr, uint, uint> A_1, kPWXmNwzwNimuNKNnmqztbckSToP.UPdIoGWCIckCZmItPqDPbUelIHsD A_2)
	{
		this.uWuDrIWaZTmNSCqDTGikEyHipjFcA = A_1;
		this.KCksqytJfrDeHbzTRrgHNeuFDJqO = new kPWXmNwzwNimuNKNnmqztbckSToP.JXTDPUBepOOdQRXmUbwgwJDupPdqA(this.iuTgphEjLhHUrymNgKUCtZRsqxLH);
		uint num = 0U;
		if (A_2 == kPWXmNwzwNimuNKNnmqztbckSToP.UPdIoGWCIckCZmItPqDPbUelIHsD.Current)
		{
			num = (uint)AppDomain.GetCurrentThreadId();
		}
		this.TncgTSMSFwWxGUPDIKSUYQAlZWcH = kPWXmNwzwNimuNKNnmqztbckSToP.AOezGaEefuenREtmspifMyMlgEXn(4, this.KCksqytJfrDeHbzTRrgHNeuFDJqO, IntPtr.Zero, num);
		this.TncgTSMSFwWxGUPDIKSUYQAlZWcH == IntPtr.Zero;
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x00009249 File Offset: 0x00007449
	public void azySxHMwMAjNbWKCuUbcOvhLoWfI()
	{
		if (this.TncgTSMSFwWxGUPDIKSUYQAlZWcH == IntPtr.Zero)
		{
			return;
		}
		if (!kPWXmNwzwNimuNKNnmqztbckSToP.ZrPICDmaMTTLqJkNxudkGSFCoXSo(this.TncgTSMSFwWxGUPDIKSUYQAlZWcH))
		{
			return;
		}
		this.TncgTSMSFwWxGUPDIKSUYQAlZWcH = IntPtr.Zero;
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x0002DD90 File Offset: 0x0002BF90
	private IntPtr iuTgphEjLhHUrymNgKUCtZRsqxLH(int A_1, IntPtr A_2, IntPtr A_3)
	{
		if (A_1 >= 0)
		{
			int num = 0;
			IntPtr intPtr = Marshal.ReadIntPtr(A_3, num);
			num += IntPtr.Size;
			IntPtr intPtr2 = Marshal.ReadIntPtr(A_3, num);
			num += IntPtr.Size;
			uint num2 = (uint)Marshal.ReadInt32(A_3, num);
			num += 4;
			if (IntPtr.Size == 8)
			{
				num += 4;
			}
			uint num3 = (uint)Marshal.ReadInt32(A_3, num);
			this.uWuDrIWaZTmNSCqDTGikEyHipjFcA.Invoke(intPtr, intPtr2, num2, num3);
		}
		return kPWXmNwzwNimuNKNnmqztbckSToP.gVmOGrsekIheMAKVkCZMWmrjjBluA(this.TncgTSMSFwWxGUPDIKSUYQAlZWcH, A_1, A_2, A_3);
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x00009277 File Offset: 0x00007477
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x0002DE04 File Offset: 0x0002C004
	protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
	{
		try
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x00009286 File Offset: 0x00007486
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.azySxHMwMAjNbWKCuUbcOvhLoWfI();
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000B53 RID: 2899
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "SetWindowsHookEx")]
	private static extern IntPtr AOezGaEefuenREtmspifMyMlgEXn(int, kPWXmNwzwNimuNKNnmqztbckSToP.JXTDPUBepOOdQRXmUbwgwJDupPdqA, IntPtr, uint);

	// Token: 0x06000B54 RID: 2900
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "UnhookWindowsHookEx")]
	private static extern bool ZrPICDmaMTTLqJkNxudkGSFCoXSo(IntPtr);

	// Token: 0x06000B55 RID: 2901
	[DllImport("user32.dll", CallingConvention = 3, EntryPoint = "CallNextHookEx")]
	private static extern IntPtr gVmOGrsekIheMAKVkCZMWmrjjBluA(IntPtr, int, IntPtr, IntPtr);

	// Token: 0x04001553 RID: 5459
	private const int LQBRWFcCWPhdGDbRXtfUDnFPQLAt = 4;

	// Token: 0x04001554 RID: 5460
	private IntPtr TncgTSMSFwWxGUPDIKSUYQAlZWcH = IntPtr.Zero;

	// Token: 0x04001555 RID: 5461
	private kPWXmNwzwNimuNKNnmqztbckSToP.JXTDPUBepOOdQRXmUbwgwJDupPdqA KCksqytJfrDeHbzTRrgHNeuFDJqO;

	// Token: 0x04001556 RID: 5462
	private Action<IntPtr, IntPtr, uint, uint> uWuDrIWaZTmNSCqDTGikEyHipjFcA;

	// Token: 0x04001557 RID: 5463
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x0200015A RID: 346
	internal enum UPdIoGWCIckCZmItPqDPbUelIHsD
	{
		// Token: 0x04001559 RID: 5465
		Current,
		// Token: 0x0400155A RID: 5466
		All
	}

	// Token: 0x0200015B RID: 347
	// (Invoke) Token: 0x06000B57 RID: 2903
	private delegate IntPtr JXTDPUBepOOdQRXmUbwgwJDupPdqA(int nCode, IntPtr wParam, IntPtr lParam);
}

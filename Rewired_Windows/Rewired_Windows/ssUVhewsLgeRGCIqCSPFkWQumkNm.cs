using System;
using System.Runtime.InteropServices;
using Rewired;
using Rewired.Utils.Attributes;

// Token: 0x0200004D RID: 77
internal class ssUVhewsLgeRGCIqCSPFkWQumkNm : IDisposable
{
	// Token: 0x060002D2 RID: 722 RVA: 0x0001A19C File Offset: 0x0001839C
	public ssUVhewsLgeRGCIqCSPFkWQumkNm()
	{
		if (ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD != null)
		{
			throw new Exception("Singleton instance already exists!");
		}
		ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD = this;
		this.McldJEKbjTghhIxtqFHsXTqEFAZfb = IntPtr.Size == 8;
		this.xzeelPfrKMSlrFpmxgmrRprWFuPMA = new byte[IntPtr.Size * 3 + 4];
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x0001A1F4 File Offset: 0x000183F4
	public void bobMUnEqXQDgPeLYGDsklarNwcyiA(Action<ceqJMwbYICiRNZyoaQeHdgrBfkfeA, nrupltSYssJgFMapTkUwNsLRhXQV, uint, IntPtr> A_1, bool A_2)
	{
		this.uWuDrIWaZTmNSCqDTGikEyHipjFcA = A_1;
		this.KCksqytJfrDeHbzTRrgHNeuFDJqO = new ssUVhewsLgeRGCIqCSPFkWQumkNm.EJOkOSXiwqjuMMCzLPnprmsCLOWE(ssUVhewsLgeRGCIqCSPFkWQumkNm.iuTgphEjLhHUrymNgKUCtZRsqxLH);
		uint num = 0U;
		if (A_2)
		{
			num = (uint)AppDomain.GetCurrentThreadId();
		}
		this.TncgTSMSFwWxGUPDIKSUYQAlZWcH = ssUVhewsLgeRGCIqCSPFkWQumkNm.AOezGaEefuenREtmspifMyMlgEXn(4, this.KCksqytJfrDeHbzTRrgHNeuFDJqO, IntPtr.Zero, num);
		if (this.TncgTSMSFwWxGUPDIKSUYQAlZWcH == IntPtr.Zero)
		{
			Logger.LogError("SetWindowsHookEx Failed");
			return;
		}
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00003E14 File Offset: 0x00002014
	public void azySxHMwMAjNbWKCuUbcOvhLoWfI()
	{
		if (this.TncgTSMSFwWxGUPDIKSUYQAlZWcH == IntPtr.Zero)
		{
			return;
		}
		if (!ssUVhewsLgeRGCIqCSPFkWQumkNm.ZrPICDmaMTTLqJkNxudkGSFCoXSo(this.TncgTSMSFwWxGUPDIKSUYQAlZWcH))
		{
			Logger.LogError("UnhookWindowsHookEx Failed");
			return;
		}
		this.TncgTSMSFwWxGUPDIKSUYQAlZWcH = IntPtr.Zero;
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x0001A25C File Offset: 0x0001845C
	[MonoPInvokeCallback(typeof(ssUVhewsLgeRGCIqCSPFkWQumkNm.EJOkOSXiwqjuMMCzLPnprmsCLOWE))]
	private static IntPtr iuTgphEjLhHUrymNgKUCtZRsqxLH(int A_0, IntPtr A_1, IntPtr A_2)
	{
		Marshal.Copy(A_2, ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, 0, ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA.Length);
		int num = 0;
		ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.VAXSSEmXgsHyklrJtmRrdvhrrPrm = ceqJMwbYICiRNZyoaQeHdgrBfkfeA.WfGEyvRiPjxUePHmWkSVlGagAHSW(ceqJMwbYICiRNZyoaQeHdgrBfkfeA.WDWsetRZMcFRxQFCVfffbjVukjXtA(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, num));
		num += ceqJMwbYICiRNZyoaQeHdgrBfkfeA.obMmHiIkNKZgcBKYqCrkfyVvPSwbA;
		ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.CSWIlDAqXhftPTCsxQaGjIuLcysL = nrupltSYssJgFMapTkUwNsLRhXQV.WfGEyvRiPjxUePHmWkSVlGagAHSW(nrupltSYssJgFMapTkUwNsLRhXQV.WDWsetRZMcFRxQFCVfffbjVukjXtA(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, num));
		num += nrupltSYssJgFMapTkUwNsLRhXQV.obMmHiIkNKZgcBKYqCrkfyVvPSwbA;
		ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.MkECEOdrjoDarqEFxPLPrjsrBqrdA = BitConverter.ToUInt32(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, num);
		num += 4;
		if (ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.uEkkxtUoTDfIdbaUojOABHxnArcC = new IntPtr(BitConverter.ToInt32(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, num + 4));
		}
		else
		{
			ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.uEkkxtUoTDfIdbaUojOABHxnArcC = new IntPtr(BitConverter.ToInt32(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.xzeelPfrKMSlrFpmxgmrRprWFuPMA, num));
		}
		if (A_0 >= 0)
		{
			ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.uWuDrIWaZTmNSCqDTGikEyHipjFcA.Invoke(ceqJMwbYICiRNZyoaQeHdgrBfkfeA.WfGEyvRiPjxUePHmWkSVlGagAHSW(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.VAXSSEmXgsHyklrJtmRrdvhrrPrm), nrupltSYssJgFMapTkUwNsLRhXQV.WfGEyvRiPjxUePHmWkSVlGagAHSW(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.CSWIlDAqXhftPTCsxQaGjIuLcysL), ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.MkECEOdrjoDarqEFxPLPrjsrBqrdA, ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.pgwRnaifRBhtOUaTPLKSqjMZVtli.uEkkxtUoTDfIdbaUojOABHxnArcC);
		}
		return ssUVhewsLgeRGCIqCSPFkWQumkNm.gVmOGrsekIheMAKVkCZMWmrjjBluA(ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD.TncgTSMSFwWxGUPDIKSUYQAlZWcH, A_0, A_1, A_2);
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00003E4C File Offset: 0x0000204C
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x0001A3C8 File Offset: 0x000185C8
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

	// Token: 0x060002D8 RID: 728 RVA: 0x00003E5B File Offset: 0x0000205B
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.azySxHMwMAjNbWKCuUbcOvhLoWfI();
		if (ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD == this)
		{
			ssUVhewsLgeRGCIqCSPFkWQumkNm.dDbhYeeHmwUrLVwhRivLHFciSBD = null;
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x060002D9 RID: 729
	[DllImport("user32.dll", CallingConvention = 3, CharSet = 3, EntryPoint = "SetWindowsHookEx")]
	private static extern IntPtr AOezGaEefuenREtmspifMyMlgEXn(int, ssUVhewsLgeRGCIqCSPFkWQumkNm.EJOkOSXiwqjuMMCzLPnprmsCLOWE, IntPtr, uint);

	// Token: 0x060002DA RID: 730
	[DllImport("user32.dll", CallingConvention = 3, CharSet = 3, EntryPoint = "UnhookWindowsHookEx")]
	private static extern bool ZrPICDmaMTTLqJkNxudkGSFCoXSo(IntPtr);

	// Token: 0x060002DB RID: 731
	[DllImport("user32.dll", CallingConvention = 3, CharSet = 3, EntryPoint = "CallNextHookEx")]
	private static extern IntPtr gVmOGrsekIheMAKVkCZMWmrjjBluA(IntPtr, int, IntPtr, IntPtr);

	// Token: 0x0400048C RID: 1164
	private const int LQBRWFcCWPhdGDbRXtfUDnFPQLAt = 4;

	// Token: 0x0400048D RID: 1165
	private static ssUVhewsLgeRGCIqCSPFkWQumkNm dDbhYeeHmwUrLVwhRivLHFciSBD;

	// Token: 0x0400048E RID: 1166
	private IntPtr TncgTSMSFwWxGUPDIKSUYQAlZWcH = IntPtr.Zero;

	// Token: 0x0400048F RID: 1167
	private ssUVhewsLgeRGCIqCSPFkWQumkNm.EJOkOSXiwqjuMMCzLPnprmsCLOWE KCksqytJfrDeHbzTRrgHNeuFDJqO;

	// Token: 0x04000490 RID: 1168
	private Action<ceqJMwbYICiRNZyoaQeHdgrBfkfeA, nrupltSYssJgFMapTkUwNsLRhXQV, uint, IntPtr> uWuDrIWaZTmNSCqDTGikEyHipjFcA;

	// Token: 0x04000491 RID: 1169
	private byte[] xzeelPfrKMSlrFpmxgmrRprWFuPMA;

	// Token: 0x04000492 RID: 1170
	private readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb;

	// Token: 0x04000493 RID: 1171
	private ssUVhewsLgeRGCIqCSPFkWQumkNm.dGvyYKUBKteXqlMaaucBStJtWMLj pgwRnaifRBhtOUaTPLKSqjMZVtli;

	// Token: 0x04000494 RID: 1172
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x0200004E RID: 78
	// (Invoke) Token: 0x060002DD RID: 733
	[UnmanagedFunctionPointer(3)]
	private delegate IntPtr EJOkOSXiwqjuMMCzLPnprmsCLOWE(int nCode, IntPtr wParam, IntPtr lParam);

	// Token: 0x0200004F RID: 79
	private struct dGvyYKUBKteXqlMaaucBStJtWMLj
	{
		// Token: 0x04000495 RID: 1173
		public IntPtr VAXSSEmXgsHyklrJtmRrdvhrrPrm;

		// Token: 0x04000496 RID: 1174
		public IntPtr CSWIlDAqXhftPTCsxQaGjIuLcysL;

		// Token: 0x04000497 RID: 1175
		public uint MkECEOdrjoDarqEFxPLPrjsrBqrdA;

		// Token: 0x04000498 RID: 1176
		public IntPtr uEkkxtUoTDfIdbaUojOABHxnArcC;
	}
}

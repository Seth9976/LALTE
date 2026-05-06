using System;
using System.Runtime.InteropServices;
using System.Security;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;

// Token: 0x0200003A RID: 58
internal class ZMKdFKHBBDFVdqwGNIEshZzXTVKHA : IDisposable
{
	// Token: 0x06000244 RID: 580
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "RegisterClassW", SetLastError = true)]
	private static extern ushort FwgdVboqkLkAZlafmBRruivUMxzP([In] ref ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.LTWNrUyMxdEFeTEYCIQttacSXnLA);

	// Token: 0x06000245 RID: 581
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "UnregisterClassW", SetLastError = true)]
	private static extern bool TGBIIiepENbWJGoKTVJSxGfNeGNIA([MarshalAs(21)] string, IntPtr);

	// Token: 0x06000246 RID: 582
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "CreateWindowExW", SetLastError = true)]
	private static extern IntPtr cAFlYMBQMtejgOIYCycinmnNMpJh(uint, [MarshalAs(21)] string, [MarshalAs(21)] string, uint, int, int, int, int, IntPtr, IntPtr, IntPtr, IntPtr);

	// Token: 0x06000247 RID: 583
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "DefWindowProcW", SetLastError = true)]
	private static extern IntPtr uDDBLrFyDKVWzngxOcgHmDZyYptW(IntPtr, uint, IntPtr, IntPtr);

	// Token: 0x06000248 RID: 584
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "DestroyWindow", SetLastError = true)]
	private static extern bool CTgkDbtjQlqTAHimanRSlrffnzrQ(IntPtr);

	// Token: 0x06000249 RID: 585
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", EntryPoint = "IsWindow", SetLastError = true)]
	private static extern bool pPvHgjSpKgCpMiJExtWDSBIBcsrl(IntPtr);

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x0600024A RID: 586 RVA: 0x00003B01 File Offset: 0x00001D01
	public IntPtr HLiXAwJEIBYOGPMBpGibhSBXbvLuA
	{
		get
		{
			return this.ykfbEewZhWNnTXVBaCRCBVWVQxgB;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x0600024B RID: 587 RVA: 0x00003B09 File Offset: 0x00001D09
	public uint mqvgRManewZqjzsSWMKcOtVaRXpg
	{
		get
		{
			return this.FRCpHbArLjGMOEobbQQhkjXejRgl;
		}
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x0600024C RID: 588 RVA: 0x00003B11 File Offset: 0x00001D11
	public bool ysQvqktCbZFEhgQigEusLYYhpLniA
	{
		get
		{
			return this.ykfbEewZhWNnTXVBaCRCBVWVQxgB != IntPtr.Zero && ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.pPvHgjSpKgCpMiJExtWDSBIBcsrl(this.ykfbEewZhWNnTXVBaCRCBVWVQxgB);
		}
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00003B32 File Offset: 0x00001D32
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00019684 File Offset: 0x00017884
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

	// Token: 0x0600024F RID: 591 RVA: 0x000196B4 File Offset: 0x000178B4
	private void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (!this.YqVoJrnoMOxcsFHyJVhkbUpJldjP)
		{
			if (A_1)
			{
				ObjectInstanceTracker.Default.Unregister(this.FRCpHbArLjGMOEobbQQhkjXejRgl);
			}
			if (this.ykfbEewZhWNnTXVBaCRCBVWVQxgB != IntPtr.Zero)
			{
				ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.CTgkDbtjQlqTAHimanRSlrffnzrQ(this.ykfbEewZhWNnTXVBaCRCBVWVQxgB);
				this.ykfbEewZhWNnTXVBaCRCBVWVQxgB = IntPtr.Zero;
			}
			if (this.HGERKxnFhtmctUfVFoIcDPDfpgNy != 0 && !string.IsNullOrEmpty(this.yrpUVfZYDasVRPqlfPCNIScriTvo))
			{
				ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.TGBIIiepENbWJGoKTVJSxGfNeGNIA(this.yrpUVfZYDasVRPqlfPCNIScriTvo, IntPtr.Zero);
			}
			this.YqVoJrnoMOxcsFHyJVhkbUpJldjP = true;
		}
	}

	// Token: 0x06000250 RID: 592 RVA: 0x00019734 File Offset: 0x00017934
	public ZMKdFKHBBDFVdqwGNIEshZzXTVKHA(string A_1, bool A_2, ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA A_3)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			throw new ArgumentNullException("className");
		}
		if (A_3 == null)
		{
			throw new ArgumentNullException("staticCustomWndProcDelegate");
		}
		this.FRCpHbArLjGMOEobbQQhkjXejRgl = ObjectInstanceTracker.Default.Register(this);
		this.yrpUVfZYDasVRPqlfPCNIScriTvo = A_1;
		this.JGzTNTdyyQqpkJwHmqEajckSdMst = new ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.wIUEauwkmrfpHWBcVEJFpEuwJSwP);
		this.SwevVAqEdvmhItoGumalpSFKfOVo = A_3;
		this.JKZSUJSoLBTxcppqxzgeMmwkwwfB = 0;
		ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.LTWNrUyMxdEFeTEYCIQttacSXnLA ltwnrUyMxdEFeTEYCIQttacSXnLA = default(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.LTWNrUyMxdEFeTEYCIQttacSXnLA);
		ltwnrUyMxdEFeTEYCIQttacSXnLA.SepsALjFnevVEDKUVFeqDzdWCFCRA = Marshal.GetFunctionPointerForDelegate(this.JGzTNTdyyQqpkJwHmqEajckSdMst);
		while (this.HGERKxnFhtmctUfVFoIcDPDfpgNy == 0 && this.JKZSUJSoLBTxcppqxzgeMmwkwwfB < 20)
		{
			ltwnrUyMxdEFeTEYCIQttacSXnLA.wOylSaWbsIpRFSZdLVHWvDVetVdl = A_1;
			this.HGERKxnFhtmctUfVFoIcDPDfpgNy = ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.FwgdVboqkLkAZlafmBRruivUMxzP(ref ltwnrUyMxdEFeTEYCIQttacSXnLA);
			if (this.HGERKxnFhtmctUfVFoIcDPDfpgNy != 0)
			{
				break;
			}
			this.JKZSUJSoLBTxcppqxzgeMmwkwwfB++;
			A_1 = this.yrpUVfZYDasVRPqlfPCNIScriTvo + this.JKZSUJSoLBTxcppqxzgeMmwkwwfB.ToString();
		}
		if (this.HGERKxnFhtmctUfVFoIcDPDfpgNy == 0)
		{
			throw new Exception("Could not register window class!");
		}
		if (this.yrpUVfZYDasVRPqlfPCNIScriTvo != A_1)
		{
			this.yrpUVfZYDasVRPqlfPCNIScriTvo = A_1;
		}
		if (A_2)
		{
			this.ykfbEewZhWNnTXVBaCRCBVWVQxgB = this.iGDPIUDZtfpHnEBCDZIEtdtViHlR(A_1, new IntPtr((int)this.FRCpHbArLjGMOEobbQQhkjXejRgl));
			return;
		}
		this.ykfbEewZhWNnTXVBaCRCBVWVQxgB = this.wartRAdKORVSisefWokqaHTROpGn(A_1, new IntPtr((int)this.FRCpHbArLjGMOEobbQQhkjXejRgl));
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00019870 File Offset: 0x00017A70
	private IntPtr wartRAdKORVSisefWokqaHTROpGn(string A_1, IntPtr A_2)
	{
		return ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.cAFlYMBQMtejgOIYCycinmnNMpJh(0U, A_1, string.Empty, 0U, 0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, A_2);
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000198A0 File Offset: 0x00017AA0
	private IntPtr iGDPIUDZtfpHnEBCDZIEtdtViHlR(string A_1, IntPtr A_2)
	{
		return ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.cAFlYMBQMtejgOIYCycinmnNMpJh(0U, A_1, string.Empty, 0U, 0, 0, 0, 0, MlneTZGjmuEZLRifKMuVPzCOUbYU.BusVKMddYPnozItMbtRJdbrHtKoS, IntPtr.Zero, IntPtr.Zero, A_2);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000198D0 File Offset: 0x00017AD0
	[MonoPInvokeCallback(typeof(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA))]
	private unsafe static IntPtr wIUEauwkmrfpHWBcVEJFpEuwJSwP(IntPtr A_0, uint A_1, IntPtr A_2, IntPtr A_3)
	{
		if (A_0 == IntPtr.Zero)
		{
			return ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.uDDBLrFyDKVWzngxOcgHmDZyYptW(A_0, A_1, A_2, A_3);
		}
		bool flag = false;
		uint num = 0U;
		if (A_1 == 1U)
		{
			ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.wDPYdnjKxcWdrkmmTcjrvDJLdjnV* ptr = (ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.wDPYdnjKxcWdrkmmTcjrvDJLdjnV*)(void*)A_3;
			if (ptr->yxNVbdvlaAeFUJekQsDXpaWUKegeb != IntPtr.Zero)
			{
				aPTFhcKXsMugbpYfeQRRuaRnxIuN.XlWbeXHCOMNgOYiUVVTkKzKfiySh(A_0, -21, ptr->yxNVbdvlaAeFUJekQsDXpaWUKegeb);
			}
		}
		else
		{
			num = (uint)aPTFhcKXsMugbpYfeQRRuaRnxIuN.oHmvgZoKxniTLVSOXOKVOJWjCaIm(A_0, -21).ToInt32();
			flag = true;
		}
		ZMKdFKHBBDFVdqwGNIEshZzXTVKHA zmkdFKHBBDFVdqwGNIEshZzXTVKHA;
		if (flag && ObjectInstanceTracker.Default.TryGetInstance<ZMKdFKHBBDFVdqwGNIEshZzXTVKHA>(num, out zmkdFKHBBDFVdqwGNIEshZzXTVKHA))
		{
			zmkdFKHBBDFVdqwGNIEshZzXTVKHA.SwevVAqEdvmhItoGumalpSFKfOVo(A_0, A_1, A_2, A_3);
		}
		return ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.uDDBLrFyDKVWzngxOcgHmDZyYptW(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00003B41 File Offset: 0x00001D41
	public void GnifTOcqaKbpYuKLpDLGEUTEaGmbc(ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA A_1)
	{
		this.SwevVAqEdvmhItoGumalpSFKfOVo = A_1;
	}

	// Token: 0x040001E0 RID: 480
	private const int eCvDOdCAygAQJDCcLqNkcbEfgCVi = 20;

	// Token: 0x040001E1 RID: 481
	private const int PkFsmybnzSTpbpFpLXEXbiRNDkry = 1410;

	// Token: 0x040001E2 RID: 482
	private readonly ushort HGERKxnFhtmctUfVFoIcDPDfpgNy;

	// Token: 0x040001E3 RID: 483
	private readonly string yrpUVfZYDasVRPqlfPCNIScriTvo;

	// Token: 0x040001E4 RID: 484
	private bool YqVoJrnoMOxcsFHyJVhkbUpJldjP;

	// Token: 0x040001E5 RID: 485
	private IntPtr ykfbEewZhWNnTXVBaCRCBVWVQxgB;

	// Token: 0x040001E6 RID: 486
	private int JKZSUJSoLBTxcppqxzgeMmwkwwfB;

	// Token: 0x040001E7 RID: 487
	private uint FRCpHbArLjGMOEobbQQhkjXejRgl;

	// Token: 0x040001E8 RID: 488
	private ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA JGzTNTdyyQqpkJwHmqEajckSdMst;

	// Token: 0x040001E9 RID: 489
	private ZMKdFKHBBDFVdqwGNIEshZzXTVKHA.usvbMVSHhagAAFovZGtnJBlWMQSPA SwevVAqEdvmhItoGumalpSFKfOVo;

	// Token: 0x0200003B RID: 59
	// (Invoke) Token: 0x06000256 RID: 598
	[UnmanagedFunctionPointer(3)]
	public delegate IntPtr usvbMVSHhagAAFovZGtnJBlWMQSPA(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

	// Token: 0x0200003C RID: 60
	[StructLayout(0, CharSet = 3)]
	private struct LTWNrUyMxdEFeTEYCIQttacSXnLA
	{
		// Token: 0x040001EA RID: 490
		public uint drjfERDIsqcDremncAqxUWSpovZf;

		// Token: 0x040001EB RID: 491
		public IntPtr SepsALjFnevVEDKUVFeqDzdWCFCRA;

		// Token: 0x040001EC RID: 492
		public int wMUkXaGIFokxUzRnBWTSqDHiNlWP;

		// Token: 0x040001ED RID: 493
		public int ptfBBQfrRQGqVUGBkeDDNVcoUmbK;

		// Token: 0x040001EE RID: 494
		public IntPtr LnmLpCvrrWiMyQpQGUjUjdmUYRki;

		// Token: 0x040001EF RID: 495
		public IntPtr LZbHDqURQJChnyftpgjyDBaglDYSA;

		// Token: 0x040001F0 RID: 496
		public IntPtr GbqNWWXZAFNtxYkkxzUIQVnOAKVI;

		// Token: 0x040001F1 RID: 497
		public IntPtr VlCcXiGFziYVualslbhkbXxdFXwwb;

		// Token: 0x040001F2 RID: 498
		[MarshalAs(21)]
		public string lpEVXGGEkXZVShqTbtSeBfTqEQqt;

		// Token: 0x040001F3 RID: 499
		[MarshalAs(21)]
		public string wOylSaWbsIpRFSZdLVHWvDVetVdl;
	}

	// Token: 0x0200003D RID: 61
	[StructLayout(0, CharSet = 3)]
	private struct wDPYdnjKxcWdrkmmTcjrvDJLdjnV
	{
		// Token: 0x040001F4 RID: 500
		public IntPtr yxNVbdvlaAeFUJekQsDXpaWUKegeb;

		// Token: 0x040001F5 RID: 501
		public IntPtr LnmLpCvrrWiMyQpQGUjUjdmUYRki;

		// Token: 0x040001F6 RID: 502
		public IntPtr KstdnraKdvWvuNgiBPdOjxUEysLG;

		// Token: 0x040001F7 RID: 503
		public IntPtr wKfMqTybubfjnGoLbxxQAUGGWdJg;

		// Token: 0x040001F8 RID: 504
		public int fQDDVkEDNfYDCqygWnBmWCrpFTfH;

		// Token: 0x040001F9 RID: 505
		public int MmgBhKjVUXbpRJiMUeLpBLEGKiou;

		// Token: 0x040001FA RID: 506
		public int EiiDZMXxxBnfQFESGeobcMwSHSWo;

		// Token: 0x040001FB RID: 507
		public int ozxaWfjedwepkuKlROLUuvqKtSeb;

		// Token: 0x040001FC RID: 508
		public int drjfERDIsqcDremncAqxUWSpovZf;

		// Token: 0x040001FD RID: 509
		public IntPtr riygfRTovoXzcCkpGnQbuNjSaHRBA;

		// Token: 0x040001FE RID: 510
		public IntPtr VkuPipKuapwUpnIhvnPINWFQCLUP;

		// Token: 0x040001FF RID: 511
		public uint kzxymZHWTqmyWkhFzrmXnhBYhMhw;
	}
}

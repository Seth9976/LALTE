using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000120 RID: 288
internal static class qpPqyCNBYohwcHuVMsCxlswJmfhP
{
	// Token: 0x06000A75 RID: 2677 RVA: 0x0002C140 File Offset: 0x0002A340
	public unsafe static int RwmbXRLSGzvkiIAhmkxvYcaXcawt(int A_0, int A_1, out xrbTFEwtmbOcUnVdNwBueebofCQC A_2)
	{
		if (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA >= ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_4)
		{
			A_2 = default(xrbTFEwtmbOcUnVdNwBueebofCQC);
			return 0;
		}
		A_2 = default(xrbTFEwtmbOcUnVdNwBueebofCQC);
		int num;
		fixed (xrbTFEwtmbOcUnVdNwBueebofCQC* ptr = &A_2)
		{
			void* ptr2 = (void*)ptr;
			num = qpPqyCNBYohwcHuVMsCxlswJmfhP.SDwCuVZOZSQQepLuqffSInEAOvIh(A_0, A_1, ptr2);
		}
		return num;
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x0002C178 File Offset: 0x0002A378
	private unsafe static int SDwCuVZOZSQQepLuqffSInEAOvIh(int A_0, int A_1, void* A_2)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.ViSaYeoueWAqAVnIZBTqBzVKWARO(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.sjTJtUegIzaSaDLJNhYHDLmwQfAv(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.NRIvEhgNEKcMEyihPISaqFfqIPdk(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.lZetPqXXUwhDRvxbLjIbooQGoDt(A_0, A_1, A_2);
		default:
			return 0;
		}
	}

	// Token: 0x06000A77 RID: 2679
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputGetKeystroke")]
	private unsafe static extern int ViSaYeoueWAqAVnIZBTqBzVKWARO(int, int, void*);

	// Token: 0x06000A78 RID: 2680
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputGetKeystroke")]
	private unsafe static extern int sjTJtUegIzaSaDLJNhYHDLmwQfAv(int, int, void*);

	// Token: 0x06000A79 RID: 2681
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputGetKeystroke")]
	private unsafe static extern int NRIvEhgNEKcMEyihPISaqFfqIPdk(int, int, void*);

	// Token: 0x06000A7A RID: 2682
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputGetKeystroke")]
	private unsafe static extern int lZetPqXXUwhDRvxbLjIbooQGoDt(int, int, void*);

	// Token: 0x06000A7B RID: 2683 RVA: 0x00008C6B File Offset: 0x00006E6B
	public unsafe static int mlreTpCgXnOhMlXLIcSoGCSNcHjp(int A_0, GPikqRHurNFSpmbObcSFpjTxnpYA A_1)
	{
		return qpPqyCNBYohwcHuVMsCxlswJmfhP.eYNLiAebnoAstKOGAroeudpvjUOtA(A_0, (void*)(&A_1));
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x0002C1CC File Offset: 0x0002A3CC
	private unsafe static int eYNLiAebnoAstKOGAroeudpvjUOtA(int A_0, void* A_1)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.xhljoHSQGiMMKYlesKmiLOhaAxWk(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.srAUMAMbHiqcwWsnAJsZlfhVsZKu(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.iJbFzFfwLLyfsqFJQqCRwVXNmDsxA(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.dnvnmoqEEnpCEXzixFbLIbhcdfKh(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_4:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.UTrbAIJsWBlwadRfGAOxtGlIMqoBB(A_0, A_1);
		default:
			return 0;
		}
	}

	// Token: 0x06000A7D RID: 2685
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputSetState")]
	private unsafe static extern int xhljoHSQGiMMKYlesKmiLOhaAxWk(int, void*);

	// Token: 0x06000A7E RID: 2686
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputSetState")]
	private unsafe static extern int srAUMAMbHiqcwWsnAJsZlfhVsZKu(int, void*);

	// Token: 0x06000A7F RID: 2687
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputSetState")]
	private unsafe static extern int iJbFzFfwLLyfsqFJQqCRwVXNmDsxA(int, void*);

	// Token: 0x06000A80 RID: 2688
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputSetState")]
	private unsafe static extern int dnvnmoqEEnpCEXzixFbLIbhcdfKh(int, void*);

	// Token: 0x06000A81 RID: 2689
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_4.dll", CallingConvention = 3, EntryPoint = "XInputSetState")]
	private unsafe static extern int UTrbAIJsWBlwadRfGAOxtGlIMqoBB(int, void*);

	// Token: 0x06000A82 RID: 2690 RVA: 0x0002C228 File Offset: 0x0002A428
	public unsafe static int INaONAZPOLDJWAPxHRoTmyWUaQMhA(int A_0, out Guid A_1, out Guid A_2)
	{
		A_1 = default(Guid);
		A_2 = default(Guid);
		int num;
		fixed (Guid* ptr = &A_1)
		{
			void* ptr2 = (void*)ptr;
			fixed (Guid* ptr3 = &A_2)
			{
				void* ptr4 = (void*)ptr3;
				num = qpPqyCNBYohwcHuVMsCxlswJmfhP.XRycytsGxQgBJRfUogJVDcCueXOBA(A_0, ptr2, ptr4);
			}
		}
		return num;
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x0002C25C File Offset: 0x0002A45C
	private unsafe static int XRycytsGxQgBJRfUogJVDcCueXOBA(int A_0, void* A_1, void* A_2)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.dptsdANheYbDsFPyYSJSktANZKalA(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.YMuaNocnxlXrdbQikngVNEZMDVZu(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.JYvaypIiezpkwjdTIjXFKLiiiHeB(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.ysJZPczcvicHHqQEjkHXQcKrAuNc(A_0, A_1, A_2);
		default:
			return 0;
		}
	}

	// Token: 0x06000A84 RID: 2692
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputGetDSoundAudioDeviceGuids")]
	private unsafe static extern int dptsdANheYbDsFPyYSJSktANZKalA(int, void*, void*);

	// Token: 0x06000A85 RID: 2693
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputGetDSoundAudioDeviceGuids")]
	private unsafe static extern int YMuaNocnxlXrdbQikngVNEZMDVZu(int, void*, void*);

	// Token: 0x06000A86 RID: 2694
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputGetDSoundAudioDeviceGuids")]
	private unsafe static extern int JYvaypIiezpkwjdTIjXFKLiiiHeB(int, void*, void*);

	// Token: 0x06000A87 RID: 2695
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputGetDSoundAudioDeviceGuids")]
	private unsafe static extern int ysJZPczcvicHHqQEjkHXQcKrAuNc(int, void*, void*);

	// Token: 0x06000A88 RID: 2696 RVA: 0x0002C2B0 File Offset: 0x0002A4B0
	[SuppressUnmanagedCodeSecurity]
	public unsafe static int nkPCRQYsduvtvQDguNNAUnkqVAnj(int A_0, out PvzUAgACjYpIVgZJWTHwKfoJeuxq A_1)
	{
		A_1 = default(PvzUAgACjYpIVgZJWTHwKfoJeuxq);
		int num;
		fixed (PvzUAgACjYpIVgZJWTHwKfoJeuxq* ptr = &A_1)
		{
			void* ptr2 = (void*)ptr;
			num = qpPqyCNBYohwcHuVMsCxlswJmfhP.kBEKRDEHhhDeBWSZbclorSgvKIEM(A_0, ptr2);
		}
		return num;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x0002C2D4 File Offset: 0x0002A4D4
	private unsafe static int kBEKRDEHhhDeBWSZbclorSgvKIEM(int A_0, void* A_1)
	{
		if (ChuVkViqZtAxKaNtXVsGobYARodPA.oebHsfSsRYCKYBEURIibCkHlIZuq && ChuVkViqZtAxKaNtXVsGobYARodPA.bCTMZFhbXZcUPAWAhZYSFoGgPqOvA != null)
		{
			return ChuVkViqZtAxKaNtXVsGobYARodPA.bCTMZFhbXZcUPAWAhZYSFoGgPqOvA(A_0, A_1);
		}
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.yAyYvtkNrsDJcjfbCXErGBhDCzBx(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.eaMoweIeshfznSVFMhnqAUcsXGsBA(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.fBqFGbgbqKRcNwxrEHDjmQTvUjFY(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.emSyzmTJQFtDVDZHcDfZImEnEUZk(A_0, A_1);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_4:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.NrnIJDTxPQDHozlXbfpkeTzqMhZe(A_0, A_1);
		default:
			return 0;
		}
	}

	// Token: 0x06000A8A RID: 2698
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputGetState")]
	private unsafe static extern int yAyYvtkNrsDJcjfbCXErGBhDCzBx(int, void*);

	// Token: 0x06000A8B RID: 2699
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputGetState")]
	private unsafe static extern int eaMoweIeshfznSVFMhnqAUcsXGsBA(int, void*);

	// Token: 0x06000A8C RID: 2700
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputGetState")]
	private unsafe static extern int fBqFGbgbqKRcNwxrEHDjmQTvUjFY(int, void*);

	// Token: 0x06000A8D RID: 2701
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputGetState")]
	private unsafe static extern int emSyzmTJQFtDVDZHcDfZImEnEUZk(int, void*);

	// Token: 0x06000A8E RID: 2702
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_4.dll", CallingConvention = 3, EntryPoint = "XInputGetState")]
	private unsafe static extern int NrnIJDTxPQDHozlXbfpkeTzqMhZe(int, void*);

	// Token: 0x06000A8F RID: 2703 RVA: 0x0002C34C File Offset: 0x0002A54C
	public unsafe static int hsaxroXBJzxVWlseHkIpdwRaQSUn(int A_0, djpqxhhCVoOebLAMdJjqZnEUInV A_1, out SdUcCeSdifcKFFlteZBykDnejovw A_2)
	{
		A_2 = default(SdUcCeSdifcKFFlteZBykDnejovw);
		int num;
		fixed (SdUcCeSdifcKFFlteZBykDnejovw* ptr = &A_2)
		{
			void* ptr2 = (void*)ptr;
			num = qpPqyCNBYohwcHuVMsCxlswJmfhP.sHbfKUKBkNChNigPHtXyCFUvjyPU(A_0, (int)A_1, ptr2);
		}
		return num;
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x0002C370 File Offset: 0x0002A570
	private unsafe static int sHbfKUKBkNChNigPHtXyCFUvjyPU(int A_0, int A_1, void* A_2)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.wuomFolaISDiDrWihiuyllFoJOFW(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.ChFOWMRVtKlFSlbFdFYzrOipClQE(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.uVLcSrZqQEiEDhdECyUgFRohPuEw(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.AsxrJqUlQASiojVdhOeKvVmsMTXe(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_4:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.zaegXzkUOXaRwAAnFfbQClnhjVrnb(A_0, A_1, A_2);
		default:
			return 0;
		}
	}

	// Token: 0x06000A91 RID: 2705
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputGetCapabilities")]
	private unsafe static extern int wuomFolaISDiDrWihiuyllFoJOFW(int, int, void*);

	// Token: 0x06000A92 RID: 2706
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputGetCapabilities")]
	private unsafe static extern int ChFOWMRVtKlFSlbFdFYzrOipClQE(int, int, void*);

	// Token: 0x06000A93 RID: 2707
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputGetCapabilities")]
	private unsafe static extern int uVLcSrZqQEiEDhdECyUgFRohPuEw(int, int, void*);

	// Token: 0x06000A94 RID: 2708
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputGetCapabilities")]
	private unsafe static extern int AsxrJqUlQASiojVdhOeKvVmsMTXe(int, int, void*);

	// Token: 0x06000A95 RID: 2709
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_4.dll", CallingConvention = 3, EntryPoint = "XInputGetCapabilities")]
	private unsafe static extern int zaegXzkUOXaRwAAnFfbQClnhjVrnb(int, int, void*);

	// Token: 0x06000A96 RID: 2710 RVA: 0x0002C3D0 File Offset: 0x0002A5D0
	public unsafe static int jSspYXYXQGpRbOdGegmuKUWReOoBA(int A_0, IqTBlthNpJQsUZECUEPyknSCKsGSA A_1, out HEFiBDAPZRvrHxSvgjlNvvrIGqWfb A_2)
	{
		A_2 = default(HEFiBDAPZRvrHxSvgjlNvvrIGqWfb);
		int num;
		fixed (HEFiBDAPZRvrHxSvgjlNvvrIGqWfb* ptr = &A_2)
		{
			void* ptr2 = (void*)ptr;
			num = qpPqyCNBYohwcHuVMsCxlswJmfhP.xLpcYjijZPnqEFQLHILQuuDMuSaUA(A_0, (int)A_1, ptr2);
		}
		return num;
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0002C3F4 File Offset: 0x0002A5F4
	private unsafe static int xLpcYjijZPnqEFQLHILQuuDMuSaUA(int A_0, int A_1, void* A_2)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.yDVFKQFEGxKPEFavbgWcEclVcrifA(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.fOeLtbMlUapYKnlokgpUnMpmdaAaA(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.UbccHmxQwEaSgQNAmLNCBfRLgEzQ(A_0, A_1, A_2);
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			return qpPqyCNBYohwcHuVMsCxlswJmfhP.QEYfBpQQGTSNcIRZGKgpFJvmgFdcA(A_0, A_1, A_2);
		default:
			return 0;
		}
	}

	// Token: 0x06000A98 RID: 2712
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputGetBatteryInformation")]
	private unsafe static extern int yDVFKQFEGxKPEFavbgWcEclVcrifA(int, int, void*);

	// Token: 0x06000A99 RID: 2713
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputGetBatteryInformation")]
	private unsafe static extern int fOeLtbMlUapYKnlokgpUnMpmdaAaA(int, int, void*);

	// Token: 0x06000A9A RID: 2714
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputGetBatteryInformation")]
	private unsafe static extern int UbccHmxQwEaSgQNAmLNCBfRLgEzQ(int, int, void*);

	// Token: 0x06000A9B RID: 2715
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputGetBatteryInformation")]
	private unsafe static extern int QEYfBpQQGTSNcIRZGKgpFJvmgFdcA(int, int, void*);

	// Token: 0x06000A9C RID: 2716 RVA: 0x00008C76 File Offset: 0x00006E76
	public static void grPIeHJOYIfvYxvMHGpZXYSTdXoR(iIEIluMazGLsFoJOTPqWxecwUbky A_0)
	{
		qpPqyCNBYohwcHuVMsCxlswJmfhP.EAgvHIgAdqdkNYSjJaxPLOWCeHIdA(A_0);
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0002C448 File Offset: 0x0002A648
	private static void EAgvHIgAdqdkNYSjJaxPLOWCeHIdA(iIEIluMazGLsFoJOTPqWxecwUbky A_0)
	{
		switch (ChuVkViqZtAxKaNtXVsGobYARodPA.mvevRXBCBsCFDEVbKpLWQoUTJewKA)
		{
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_9_1_0:
			qpPqyCNBYohwcHuVMsCxlswJmfhP.OEHYUrVSCrqYSteetjfENarzEEqz(A_0);
			return;
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_1:
			qpPqyCNBYohwcHuVMsCxlswJmfhP.OgjaDWxdjNyRvQgodgayYKVBVMqA(A_0);
			return;
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_2:
			qpPqyCNBYohwcHuVMsCxlswJmfhP.pJULpGihWKBRYAohCHgwlhVedQxy(A_0);
			return;
		case ETmyElFAmVCBmdpdInBbMxCfojki.XINPUT_1_3:
			qpPqyCNBYohwcHuVMsCxlswJmfhP.YGZYGOGqcCctQvfiuvxLDYqoNMvg(A_0);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000A9E RID: 2718
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput9_1_0.dll", CallingConvention = 3, EntryPoint = "XInputEnable")]
	private static extern void OEHYUrVSCrqYSteetjfENarzEEqz(iIEIluMazGLsFoJOTPqWxecwUbky);

	// Token: 0x06000A9F RID: 2719
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_1.dll", CallingConvention = 3, EntryPoint = "XInputEnable")]
	private static extern void OgjaDWxdjNyRvQgodgayYKVBVMqA(iIEIluMazGLsFoJOTPqWxecwUbky);

	// Token: 0x06000AA0 RID: 2720
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_2.dll", CallingConvention = 3, EntryPoint = "XInputEnable")]
	private static extern void pJULpGihWKBRYAohCHgwlhVedQxy(iIEIluMazGLsFoJOTPqWxecwUbky);

	// Token: 0x06000AA1 RID: 2721
	[SuppressUnmanagedCodeSecurity]
	[DllImport("xinput1_3.dll", CallingConvention = 3, EntryPoint = "XInputEnable")]
	private static extern void YGZYGOGqcCctQvfiuvxLDYqoNMvg(iIEIluMazGLsFoJOTPqWxecwUbky);
}

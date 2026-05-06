using System;
using System.Runtime.InteropServices;
using Rewired.Platforms.Windows.WindowsGamingInput;

// Token: 0x0200005C RID: 92
internal static class voQROvGbZRpIvlYRkiCRvIVgwTWi
{
	// Token: 0x06000329 RID: 809
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "IUnknown_Release")]
	private static extern ulong asrcmqabmBERQZQmeFTAltfABWrc(IntPtr);

	// Token: 0x0600032A RID: 810 RVA: 0x00003F81 File Offset: 0x00002181
	public static ulong fLYWqDlkAQBiahsgqEYpqkaDwaZUA(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return 0UL;
		}
		return voQROvGbZRpIvlYRkiCRvIVgwTWi.asrcmqabmBERQZQmeFTAltfABWrc(A_0);
	}

	// Token: 0x0600032B RID: 811
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "IUnknown_AddRef")]
	private static extern ulong qqwHkbWmverpdRoCAlvIUbJLZjKs(IntPtr);

	// Token: 0x0600032C RID: 812 RVA: 0x00003F99 File Offset: 0x00002199
	public static ulong kVPBkbjMvhhAxzuZELPVWyOIpTqq(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return 0UL;
		}
		return voQROvGbZRpIvlYRkiCRvIVgwTWi.qqwHkbWmverpdRoCAlvIUbJLZjKs(A_0);
	}

	// Token: 0x0600032D RID: 813
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Core_IsAPISupported")]
	[return: MarshalAs(3)]
	public static extern bool LSSEcmFTTYIeWCxzjXXOwJBSebDMA();

	// Token: 0x0600032E RID: 814
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Core_GetMinimumRequiredWindowsVersionString")]
	private static extern IntPtr rhnkakItcjrUZaSWgWkxasdhLWHA();

	// Token: 0x0600032F RID: 815 RVA: 0x0001B104 File Offset: 0x00019304
	public static string uWUVniieCRDJZTtgHqeMbXwGWYdb()
	{
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.rhnkakItcjrUZaSWgWkxasdhLWHA();
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.PtrToStringUni(intPtr);
	}

	// Token: 0x06000330 RID: 816
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetGamepads")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF TjzJxdEDLeiVFrkOuTNfPnhlqsFN();

	// Token: 0x06000331 RID: 817
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetGamepadCount")]
	public static extern uint PAYMPQCZfiCNgfMHNCGENxAliU(IntPtr);

	// Token: 0x06000332 RID: 818
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetGamepad")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF plFbzShEfFKYgSmmmnWMDlWUdxlSA(IntPtr, uint);

	// Token: 0x06000333 RID: 819
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetCurrentReading")]
	public static extern bool wmJuDwLkkZfdChNWnGUxckwWoPeKA(IntPtr, ref dnlnIQjvgfrDMLHOyYCtQYJiWjaO);

	// Token: 0x06000334 RID: 820
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetVibration")]
	public static extern bool WGMNSuabDdCwFTORvzcWZIMCPICt(IntPtr, ref CVOkSQrlWinPnGGnfRoOpwdBZJbj);

	// Token: 0x06000335 RID: 821
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_SetVibration")]
	public static extern void imNzIvOHdgudgOmsLJAINXfUROLr(IntPtr, [MarshalAs(27)] [In] CVOkSQrlWinPnGGnfRoOpwdBZJbj);

	// Token: 0x06000336 RID: 822
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetUser")]
	private static extern IntPtr NvdPWVvwryfRqIpwhGWZiPmrOuoI(IntPtr);

	// Token: 0x06000337 RID: 823 RVA: 0x0001B12C File Offset: 0x0001932C
	public static IDgJzmErdWEPVMPPiVOpKkuVByyZ EOYCbyZwKKUCEbrixktYaDgixJFP(IntPtr A_0)
	{
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.NvdPWVvwryfRqIpwhGWZiPmrOuoI(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return new IDgJzmErdWEPVMPPiVOpKkuVByyZ(new VWSvRBVETBFChcyYTqAmsBipQVtr(intPtr));
	}

	// Token: 0x06000338 RID: 824
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_IsGamepad")]
	public static extern bool kpOvYGQAazOhpcsRlhmMzpKDdIyp(IntPtr);

	// Token: 0x06000339 RID: 825
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_FromGameController")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF ZNiDzfYZmWEkCzjrFaBUVWJChbKs(IntPtr);

	// Token: 0x0600033A RID: 826
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_GetButtonLabel")]
	public static extern KacEoMlKxlONJprTiQiUeIHIwIRN yObsnzNhtuBXpPVpizKKpvBhWtZF(IntPtr, GamepadButtons);

	// Token: 0x0600033B RID: 827
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_ListenForEvents")]
	public static extern void bJUGdiZxBiePwGrKxQKeBxKHaHaab();

	// Token: 0x0600033C RID: 828
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_StopListeningForEvents")]
	public static extern void dFVSIFlCGoGxaBbMAODwZhidKVSO();

	// Token: 0x0600033D RID: 829
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_SetEventListener_GamepadAdded")]
	public static extern void iBfutOlnKCZXkghzeclCbMjSLJyu(voQROvGbZRpIvlYRkiCRvIVgwTWi.kDReXkGhLIayEgYDaXxHoAlRvuQJb);

	// Token: 0x0600033E RID: 830
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "Gamepad_SetEventListener_GamepadRemoved")]
	public static extern void JZVMAksDRlAouoHoybaDHmqbinCZ(voQROvGbZRpIvlYRkiCRvIVgwTWi.tnICrvnlUcFQTapDwfTPdwwQvMjQA);

	// Token: 0x0600033F RID: 831
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetRawGameControllerCount")]
	public static extern uint qRSymKXUcSRwdmCNlhQjeZwRcxDQA(IntPtr);

	// Token: 0x06000340 RID: 832
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetRawGameControllers")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF CbaczwEChcKpSMKElfynkGfAdfbb();

	// Token: 0x06000341 RID: 833
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetRawGameController")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF XiQGYoWgXKQOeeuCPhfeEUDLsiXf(IntPtr, uint);

	// Token: 0x06000342 RID: 834
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetCurrentReading")]
	private static extern ulong cvRcTlKapUeRNHAfLwcQmBktVYmq(IntPtr, bool[], uint, EtxqfGbKHcFdWGodKNKGngVWdpyfb[], uint, double[], uint);

	// Token: 0x06000343 RID: 835 RVA: 0x00003FB1 File Offset: 0x000021B1
	public static ulong eDhqtFBiCckjokzinIUtXehTbBhk(IntPtr A_0, bool[] A_1, EtxqfGbKHcFdWGodKNKGngVWdpyfb[] A_2, double[] A_3)
	{
		return voQROvGbZRpIvlYRkiCRvIVgwTWi.cvRcTlKapUeRNHAfLwcQmBktVYmq(A_0, A_1, (uint)A_1.Length, A_2, (uint)A_2.Length, A_3, (uint)A_3.Length);
	}

	// Token: 0x06000344 RID: 836
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetIsWireless")]
	public static extern bool skZzlcHnreEoWUiFcsvKfjZAZkgE(IntPtr);

	// Token: 0x06000345 RID: 837
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetSimpleHapticsControllers")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF gEkAKXdmPhzEASkjZznNUFiUrZTiA(IntPtr);

	// Token: 0x06000346 RID: 838
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetSimpleHapticsControllerCount")]
	public static extern uint zargsLfoXNIdjIJudFUkgKGTvPRo(IntPtr);

	// Token: 0x06000347 RID: 839
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetUser")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF OfBervAcnSsfuBuskPIVdjRRLecTA(IntPtr);

	// Token: 0x06000348 RID: 840
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetButtonCount")]
	public static extern int OBtNTVmasjIARIFroeJwIuGHLikAA(IntPtr);

	// Token: 0x06000349 RID: 841
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetSwitchCount")]
	public static extern int tYvqfgOgiAhYfLgNbnjWubItBKMA(IntPtr);

	// Token: 0x0600034A RID: 842
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetAxisCount")]
	public static extern int VtgvAXquVMawhGjKUQtnegzCviMm(IntPtr);

	// Token: 0x0600034B RID: 843
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetDisplayName")]
	private static extern IntPtr aBQNaqkQjxccdnDKrCcWgTzNBWwGb(IntPtr);

	// Token: 0x0600034C RID: 844 RVA: 0x0001B15C File Offset: 0x0001935C
	public static string sTUPqOlYkTnOmhtYMqSBmlAnhdrBA(IntPtr A_0)
	{
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.aBQNaqkQjxccdnDKrCcWgTzNBWwGb(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.PtrToStringUni(intPtr);
	}

	// Token: 0x0600034D RID: 845
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetForceFeedbackMotors")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF EZvHguAjFtiObjJqENroYRSjutSU(IntPtr);

	// Token: 0x0600034E RID: 846
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetForceFeedbackMotorCount")]
	public static extern uint PteJrPxcFnHeCePxXZDjOHvcQnlGb(IntPtr);

	// Token: 0x0600034F RID: 847
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetButtonLabel")]
	public static extern KacEoMlKxlONJprTiQiUeIHIwIRN CAQMJOatdYwMeyPBTairPQZKCZfHA(IntPtr, int);

	// Token: 0x06000350 RID: 848
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetSwitchKind")]
	public static extern rqqkjFEPztkrsELaaHajzLlgrUsk mjsNlQrVBkjNBsvnLtyltPoovRDK(IntPtr, int);

	// Token: 0x06000351 RID: 849
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetHardwareVendorId")]
	public static extern ushort ajWqxDXyvwpNLSJEhDTFAHdZbzNy(IntPtr);

	// Token: 0x06000352 RID: 850
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetHardwareProductId")]
	public static extern ushort EuqzElsGOmJNDGZvMBFtAAdEcVDhA(IntPtr);

	// Token: 0x06000353 RID: 851
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_TryGetBatteryReport")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF gQARlowuTlUDZqxZMVaLmmvfFrOH(IntPtr);

	// Token: 0x06000354 RID: 852
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetNonRoamableId")]
	public static extern IntPtr jLTZBpRReopVXUrpThAlZUjuaHbW(IntPtr);

	// Token: 0x06000355 RID: 853 RVA: 0x0001B188 File Offset: 0x00019388
	public static string sKbGmrgpiPhWmyinQNDbQYPVuxAhA(IntPtr A_0)
	{
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.jLTZBpRReopVXUrpThAlZUjuaHbW(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.PtrToStringUni(intPtr);
	}

	// Token: 0x06000356 RID: 854
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_GetHeadset")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF YzUMaLlOcTpFglHBXWHZubAmEFJCA(IntPtr);

	// Token: 0x06000357 RID: 855
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_IsRawGameController")]
	public static extern bool wKdcdabeJunYxEGzPnopslkAEZheA(IntPtr);

	// Token: 0x06000358 RID: 856
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_FromGameController")]
	public static extern GaVaGwTMGdBIOTNdATPsOUUJzykF UagqnrsqsMKdvEPeiKwmRTSCLXhb(IntPtr);

	// Token: 0x06000359 RID: 857
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_ListenForEvents")]
	public static extern void JiUWsMDnUsAZAWioOqPKGYiBAYgP();

	// Token: 0x0600035A RID: 858
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_StopListeningForEvents")]
	public static extern void GwXAqvdKGQTROQCUaKWLMUljCICUA();

	// Token: 0x0600035B RID: 859
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_SetEventListener_RawGameControllerAdded")]
	public static extern void fQFAsBbrIZqefubyXKeQFJKEoeDCb(voQROvGbZRpIvlYRkiCRvIVgwTWi.gmWcPBRsWvYaHkrbCSzOGAdvpPkQ);

	// Token: 0x0600035C RID: 860
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "RawGameController_SetEventListener_RawGameControllerRemoved")]
	public static extern void AZPmClyepsQdTISHKjIJReaBGuqo(voQROvGbZRpIvlYRkiCRvIVgwTWi.sZyBYqGqEgdBRQTDftwCdsTzcZQNA);

	// Token: 0x0600035D RID: 861
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "User_GetType")]
	private static extern int AtcycEBNZFNDhsSaKPDPlcZhzFwR(IntPtr);

	// Token: 0x0600035E RID: 862 RVA: 0x00003FC5 File Offset: 0x000021C5
	public static XLOezkysPZIMFhzYygiwBgpUwRdRA YErQhErwIRPnoqcQtVIgbGstCNGD(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return XLOezkysPZIMFhzYygiwBgpUwRdRA.LocalUser;
		}
		return (XLOezkysPZIMFhzYygiwBgpUwRdRA)voQROvGbZRpIvlYRkiCRvIVgwTWi.AtcycEBNZFNDhsSaKPDPlcZhzFwR(A_0);
	}

	// Token: 0x0600035F RID: 863
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "User_GetNonRoamableId")]
	private static extern IntPtr PdtsMKiQaSZDGejYBLpPQemNkbmE(IntPtr);

	// Token: 0x06000360 RID: 864 RVA: 0x0001B1B4 File Offset: 0x000193B4
	public static string fZJddAKGNlUuhIreMjmJihUgWOFib(IntPtr A_0)
	{
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.PdtsMKiQaSZDGejYBLpPQemNkbmE(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.PtrToStringUni(intPtr);
	}

	// Token: 0x06000361 RID: 865
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_GetMainCoreWindow")]
	private static extern GaVaGwTMGdBIOTNdATPsOUUJzykF HmRzgQBJiTcVCDYQqJllebfxPBLR();

	// Token: 0x06000362 RID: 866 RVA: 0x00003FDC File Offset: 0x000021DC
	public static GaVaGwTMGdBIOTNdATPsOUUJzykF qoMxnvjfKhyvPiCgDmzZzkeNLXQd()
	{
		return voQROvGbZRpIvlYRkiCRvIVgwTWi.HmRzgQBJiTcVCDYQqJllebfxPBLR();
	}

	// Token: 0x06000363 RID: 867
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_AddEventListener_KeyUp")]
	private static extern IntPtr tUzYZgzYUTIUkEdfyHgwkmdjeHUz(IntPtr);

	// Token: 0x06000364 RID: 868 RVA: 0x0001B1E0 File Offset: 0x000193E0
	public static FjEkfhPNVIuojPNXveomeWIgwyEsA XZnHpHfiBljvXnaNQrtHhydZLlHp(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return null;
		}
		FjEkfhPNVIuojPNXveomeWIgwyEsA fjEkfhPNVIuojPNXveomeWIgwyEsA;
		try
		{
			IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.tUzYZgzYUTIUkEdfyHgwkmdjeHUz(A_0);
			if (intPtr == IntPtr.Zero)
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
			}
			else
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = new FjEkfhPNVIuojPNXveomeWIgwyEsA(intPtr);
			}
		}
		catch (Exception)
		{
			fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
		}
		return fjEkfhPNVIuojPNXveomeWIgwyEsA;
	}

	// Token: 0x06000365 RID: 869
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_AddEventListener_KeyDown")]
	private static extern IntPtr sokKwJPwOfpGyChOkdcAvjHHgbSs(IntPtr);

	// Token: 0x06000366 RID: 870 RVA: 0x0001B234 File Offset: 0x00019434
	public static FjEkfhPNVIuojPNXveomeWIgwyEsA ZOtQPtDBwmsqlLcaEufHDcbfmiZd(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return null;
		}
		FjEkfhPNVIuojPNXveomeWIgwyEsA fjEkfhPNVIuojPNXveomeWIgwyEsA;
		try
		{
			IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.sokKwJPwOfpGyChOkdcAvjHHgbSs(A_0);
			if (intPtr == IntPtr.Zero)
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
			}
			else
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = new FjEkfhPNVIuojPNXveomeWIgwyEsA(intPtr);
			}
		}
		catch (Exception)
		{
			fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
		}
		return fjEkfhPNVIuojPNXveomeWIgwyEsA;
	}

	// Token: 0x06000367 RID: 871
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_RemoveEventListener_KeyUp")]
	private static extern void uxDsPMWqqttdCISXEjxKnipcPuyF(IntPtr, IntPtr);

	// Token: 0x06000368 RID: 872 RVA: 0x00003FE3 File Offset: 0x000021E3
	public static void pKuPRBOpIvGUHSrDVnIvIWDVzzrG(IntPtr A_0, FjEkfhPNVIuojPNXveomeWIgwyEsA A_1)
	{
		if (A_0 == IntPtr.Zero)
		{
			return;
		}
		if (vvPLCcJjamRTKsmCxBuCNGoDEcPKA.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			return;
		}
		voQROvGbZRpIvlYRkiCRvIVgwTWi.uxDsPMWqqttdCISXEjxKnipcPuyF(A_0, A_1.XgFPRsCpmytdcrGPbYuLYNronJrt);
	}

	// Token: 0x06000369 RID: 873
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_RemoveEventListener_KeyDown")]
	private static extern void IslGyJdCrqXyppIWOakwGJddSovsb(IntPtr, IntPtr);

	// Token: 0x0600036A RID: 874 RVA: 0x00004009 File Offset: 0x00002209
	public static void mqeWHCKUqlRWwEUyXypiJfyWxtVE(IntPtr A_0, FjEkfhPNVIuojPNXveomeWIgwyEsA A_1)
	{
		if (A_0 == IntPtr.Zero)
		{
			return;
		}
		if (vvPLCcJjamRTKsmCxBuCNGoDEcPKA.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			return;
		}
		voQROvGbZRpIvlYRkiCRvIVgwTWi.IslGyJdCrqXyppIWOakwGJddSovsb(A_0, A_1.XgFPRsCpmytdcrGPbYuLYNronJrt);
	}

	// Token: 0x0600036B RID: 875
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_SetUniversalEventListener_KeyUp")]
	private static extern void rylHqlwQQhxRDFSvaDtZAyxFOizlA(voQROvGbZRpIvlYRkiCRvIVgwTWi.MxjJSUiNdzNIqSMOVDVDtqWXmmBM);

	// Token: 0x0600036C RID: 876 RVA: 0x0000402F File Offset: 0x0000222F
	public static void sJhCWsDEjqWmTLDFkhpMHQnfxWzD(voQROvGbZRpIvlYRkiCRvIVgwTWi.MxjJSUiNdzNIqSMOVDVDtqWXmmBM A_0)
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.rylHqlwQQhxRDFSvaDtZAyxFOizlA(A_0);
	}

	// Token: 0x0600036D RID: 877
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_ClearUniversalEventListener_KeyUp")]
	private static extern void YyhDINCzqgLsLnUCosbqBfYJZpXG();

	// Token: 0x0600036E RID: 878 RVA: 0x00004037 File Offset: 0x00002237
	public static void VQOBsncrafoRJpnOdxmYiOZMgKHN()
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.YyhDINCzqgLsLnUCosbqBfYJZpXG();
	}

	// Token: 0x0600036F RID: 879
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_SetUniversalEventListener_KeyDown")]
	private static extern void GYOemKKvUauCIsbVOqGqIfGtTVQT(voQROvGbZRpIvlYRkiCRvIVgwTWi.MxjJSUiNdzNIqSMOVDVDtqWXmmBM);

	// Token: 0x06000370 RID: 880 RVA: 0x0000403E File Offset: 0x0000223E
	public static void QVsWUDWQpLaZvXRrEUKbMBKCaLgKA(voQROvGbZRpIvlYRkiCRvIVgwTWi.MxjJSUiNdzNIqSMOVDVDtqWXmmBM A_0)
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.GYOemKKvUauCIsbVOqGqIfGtTVQT(A_0);
	}

	// Token: 0x06000371 RID: 881
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreWindow_ClearUniversalEventListener_KeyDown")]
	private static extern void ZptWdphbpLXciDjaypuLIvaiuCOC();

	// Token: 0x06000372 RID: 882 RVA: 0x00004046 File Offset: 0x00002246
	public static void NiXkbthgQGCgUJiJryWAkPqCeLUBA()
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.ZptWdphbpLXciDjaypuLIvaiuCOC();
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0001B288 File Offset: 0x00019488
	public static aYnEHNckUqsLxmYOdlSLpvgWEynR GvpFiPVddsaRAMTKFceFBhzfNlZc(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return default(aYnEHNckUqsLxmYOdlSLpvgWEynR);
		}
		return new aYnEHNckUqsLxmYOdlSLpvgWEynR(voQROvGbZRpIvlYRkiCRvIVgwTWi.bBLactKFupJmOKlvpkgiSQYcaDUk(A_0), voQROvGbZRpIvlYRkiCRvIVgwTWi.IisnXGTzotuqOrCAdKPktCYVeoZB(A_0), voQROvGbZRpIvlYRkiCRvIVgwTWi.FQqgDGKbYmVLZcnYkPQkuGVMePXAb(A_0));
	}

	// Token: 0x06000374 RID: 884
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "KeyEventArgs_GetHandled")]
	private static extern bool bBLactKFupJmOKlvpkgiSQYcaDUk(IntPtr);

	// Token: 0x06000375 RID: 885
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "KeyEventArgs_GetVirtualKey")]
	private static extern oQOeLGIhfHfzDSvRmKwnecGYVlQsA FQqgDGKbYmVLZcnYkPQkuGVMePXAb(IntPtr);

	// Token: 0x06000376 RID: 886
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "KeyEventArgs_GetKeyStatus")]
	private static extern IntPtr GcZFfDdIKdEiiecrwvwVoHiZcXnoA(IntPtr);

	// Token: 0x06000377 RID: 887 RVA: 0x0001B2C4 File Offset: 0x000194C4
	private static yedMkQHbWIgAJLwhGntmhBaGWXFo IisnXGTzotuqOrCAdKPktCYVeoZB(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return default(yedMkQHbWIgAJLwhGntmhBaGWXFo);
		}
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.GcZFfDdIKdEiiecrwvwVoHiZcXnoA(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return default(yedMkQHbWIgAJLwhGntmhBaGWXFo);
		}
		yedMkQHbWIgAJLwhGntmhBaGWXFo yedMkQHbWIgAJLwhGntmhBaGWXFo = voQROvGbZRpIvlYRkiCRvIVgwTWi.ufQaQLJcySeyQddSietjLLmMVeGXB(intPtr);
		voQROvGbZRpIvlYRkiCRvIVgwTWi.zeEjqihwoeIAfTDRKYiyEeUyPzIS(intPtr);
		return yedMkQHbWIgAJLwhGntmhBaGWXFo;
	}

	// Token: 0x06000378 RID: 888
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreDispatcher_GetMainCoreDispatcher")]
	private static extern GaVaGwTMGdBIOTNdATPsOUUJzykF NcFkWiEAmOemaFSkdjDZIqgntXndA();

	// Token: 0x06000379 RID: 889 RVA: 0x0000404D File Offset: 0x0000224D
	public static GaVaGwTMGdBIOTNdATPsOUUJzykF ydEWKGJVZLuiUBQkhIGlSuYbCAMV()
	{
		return voQROvGbZRpIvlYRkiCRvIVgwTWi.NcFkWiEAmOemaFSkdjDZIqgntXndA();
	}

	// Token: 0x0600037A RID: 890
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreDispatcher_AddEventListener_AcceleratorKeyActivated")]
	private static extern IntPtr EHICBwgoaMOCJdOgbPAoDUWFDvnqA(IntPtr);

	// Token: 0x0600037B RID: 891 RVA: 0x0001B318 File Offset: 0x00019518
	public static FjEkfhPNVIuojPNXveomeWIgwyEsA YRMeEajiGVRGHNlNhbRBTGobjZIe(IntPtr A_0)
	{
		FjEkfhPNVIuojPNXveomeWIgwyEsA fjEkfhPNVIuojPNXveomeWIgwyEsA;
		try
		{
			IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.EHICBwgoaMOCJdOgbPAoDUWFDvnqA(A_0);
			if (intPtr == IntPtr.Zero)
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
			}
			else
			{
				fjEkfhPNVIuojPNXveomeWIgwyEsA = new FjEkfhPNVIuojPNXveomeWIgwyEsA(intPtr);
			}
		}
		catch (Exception)
		{
			fjEkfhPNVIuojPNXveomeWIgwyEsA = null;
		}
		return fjEkfhPNVIuojPNXveomeWIgwyEsA;
	}

	// Token: 0x0600037C RID: 892
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreDispatcher_RemoveEventListener_AcceleratorKeyActivated")]
	private static extern void fticNuofYbfkuYglogBZbjtfNUsBA(IntPtr, IntPtr);

	// Token: 0x0600037D RID: 893 RVA: 0x00004054 File Offset: 0x00002254
	public static void TqwcUMwVbRfusBASKZnJADESaqgG(IntPtr A_0, FjEkfhPNVIuojPNXveomeWIgwyEsA A_1)
	{
		if (vvPLCcJjamRTKsmCxBuCNGoDEcPKA.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			return;
		}
		voQROvGbZRpIvlYRkiCRvIVgwTWi.fticNuofYbfkuYglogBZbjtfNUsBA(A_0, A_1.XgFPRsCpmytdcrGPbYuLYNronJrt);
	}

	// Token: 0x0600037E RID: 894
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreDispatcher_SetUniversalEventListener_AcceleratorKeyActivated")]
	private static extern void VUTijqlIEWMYdRWltxlDQRjAhcaB(voQROvGbZRpIvlYRkiCRvIVgwTWi.YljDdePtJZLWbxEQKhjUovEklHyu);

	// Token: 0x0600037F RID: 895 RVA: 0x0000406C File Offset: 0x0000226C
	public static void MCoCKNHSRHXitQiQfFJQFVrEMpxu(voQROvGbZRpIvlYRkiCRvIVgwTWi.YljDdePtJZLWbxEQKhjUovEklHyu A_0)
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.VUTijqlIEWMYdRWltxlDQRjAhcaB(A_0);
	}

	// Token: 0x06000380 RID: 896
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "CoreDispatcher_ClearUniversalEventListener_AcceleratorKeyActivated")]
	private static extern void MOaNuVPDCrbssqGGyVuJZFBxaTrz();

	// Token: 0x06000381 RID: 897 RVA: 0x00004074 File Offset: 0x00002274
	public static void ijfBRZjlpfYfbICUiMqWRGiBKKwxA()
	{
		voQROvGbZRpIvlYRkiCRvIVgwTWi.MOaNuVPDCrbssqGGyVuJZFBxaTrz();
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0001B35C File Offset: 0x0001955C
	public static uJvhleiTTmnKdbZXZqLITUTFsWtL XSKHbzsgeBGoYkphDJKaBMXRAXEL(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return default(uJvhleiTTmnKdbZXZqLITUTFsWtL);
		}
		return new uJvhleiTTmnKdbZXZqLITUTFsWtL(voQROvGbZRpIvlYRkiCRvIVgwTWi.oDpKoBphpWfGraXQskUeUEtlIqSe(A_0), voQROvGbZRpIvlYRkiCRvIVgwTWi.wvkOlBwnxMAnejFKNvIobFaYLpedb(A_0), voQROvGbZRpIvlYRkiCRvIVgwTWi.OmAhaxdDqqIjexJeYeCCMNlVFJVbA(A_0), voQROvGbZRpIvlYRkiCRvIVgwTWi.WsQsnoTMOkYucNDpphpQwewuOLlB(A_0));
	}

	// Token: 0x06000383 RID: 899
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "AcceleratorKeyEventArgs_GetEventType")]
	private static extern kcsIDFsJlyjcZXmkPhxaCICCNQrgA oDpKoBphpWfGraXQskUeUEtlIqSe(IntPtr);

	// Token: 0x06000384 RID: 900
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "AcceleratorKeyEventArgs_GetHandled")]
	private static extern bool wvkOlBwnxMAnejFKNvIobFaYLpedb(IntPtr);

	// Token: 0x06000385 RID: 901
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "AcceleratorKeyEventArgs_GetVirtualKey")]
	private static extern oQOeLGIhfHfzDSvRmKwnecGYVlQsA WsQsnoTMOkYucNDpphpQwewuOLlB(IntPtr);

	// Token: 0x06000386 RID: 902
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "AcceleratorKeyEventArgs_GetKeyStatus")]
	private static extern IntPtr HwgHEWLBmzwQcYorVjcoYtAtRDxb(IntPtr);

	// Token: 0x06000387 RID: 903 RVA: 0x0001B3A0 File Offset: 0x000195A0
	private static yedMkQHbWIgAJLwhGntmhBaGWXFo OmAhaxdDqqIjexJeYeCCMNlVFJVbA(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return default(yedMkQHbWIgAJLwhGntmhBaGWXFo);
		}
		IntPtr intPtr = voQROvGbZRpIvlYRkiCRvIVgwTWi.HwgHEWLBmzwQcYorVjcoYtAtRDxb(A_0);
		if (intPtr == IntPtr.Zero)
		{
			return default(yedMkQHbWIgAJLwhGntmhBaGWXFo);
		}
		yedMkQHbWIgAJLwhGntmhBaGWXFo yedMkQHbWIgAJLwhGntmhBaGWXFo = voQROvGbZRpIvlYRkiCRvIVgwTWi.ufQaQLJcySeyQddSietjLLmMVeGXB(intPtr);
		voQROvGbZRpIvlYRkiCRvIVgwTWi.zeEjqihwoeIAfTDRKYiyEeUyPzIS(intPtr);
		return yedMkQHbWIgAJLwhGntmhBaGWXFo;
	}

	// Token: 0x06000388 RID: 904
	[DllImport("Rewired_WindowsGamingInput", CallingConvention = 3, EntryPoint = "SCorePhysicalKeyStatus_Free")]
	private static extern GaVaGwTMGdBIOTNdATPsOUUJzykF zeEjqihwoeIAfTDRKYiyEeUyPzIS(IntPtr);

	// Token: 0x06000389 RID: 905 RVA: 0x0001B3F4 File Offset: 0x000195F4
	private static yedMkQHbWIgAJLwhGntmhBaGWXFo ufQaQLJcySeyQddSietjLLmMVeGXB(IntPtr A_0)
	{
		if (A_0 == IntPtr.Zero)
		{
			return default(yedMkQHbWIgAJLwhGntmhBaGWXFo);
		}
		return new yedMkQHbWIgAJLwhGntmhBaGWXFo
		{
			zJbjUyIDkKYAPgDHtynKUvEaNWjs = (Marshal.ReadByte(A_0, 0) > 0),
			XtHGgBgIyCpiHzzTElzSRcgppVQbA = (Marshal.ReadByte(A_0, 1) > 0),
			DUZczoaxmCPEZaKYOYghKeAxrgkW = (Marshal.ReadByte(A_0, 2) > 0),
			IwgqgvMIBByrCRXzuOipizEoWBGk = (uint)Marshal.ReadInt32(A_0, 4),
			rTVmHNWuzSFWXQvHMTSWPOOLLJKq = (uint)Marshal.ReadInt32(A_0, 8),
			HOuqOVoOOieeKPJyvAbcIiRHoCAqA = (Marshal.ReadByte(A_0, 12) > 0)
		};
	}

	// Token: 0x040004CA RID: 1226
	public const string kAVrfknlWtlJTzZbATTtucZPYzmk = "Rewired_WindowsGamingInput";

	// Token: 0x040004CB RID: 1227
	private const CallingConvention UmXbXrluciwFCdULeUHmRAvUvuWf = 3;

	// Token: 0x040004CC RID: 1228
	private const CallingConvention lTvxFPTmOEqrUUTdURvdatXEUkKj = 3;

	// Token: 0x040004CD RID: 1229
	private const UnmanagedType ReFejnkHzrQPPqOVhePZTHNKmMxCA = 21;

	// Token: 0x0200005D RID: 93
	// (Invoke) Token: 0x0600038B RID: 907
	[UnmanagedFunctionPointer(3)]
	public delegate void kDReXkGhLIayEgYDaXxHoAlRvuQJb(GaVaGwTMGdBIOTNdATPsOUUJzykF pGamepad);

	// Token: 0x0200005E RID: 94
	// (Invoke) Token: 0x0600038F RID: 911
	[UnmanagedFunctionPointer(3)]
	public delegate void tnICrvnlUcFQTapDwfTPdwwQvMjQA(GaVaGwTMGdBIOTNdATPsOUUJzykF pGamepad);

	// Token: 0x0200005F RID: 95
	// (Invoke) Token: 0x06000393 RID: 915
	[UnmanagedFunctionPointer(3)]
	public delegate void gmWcPBRsWvYaHkrbCSzOGAdvpPkQ(GaVaGwTMGdBIOTNdATPsOUUJzykF pRawGameController);

	// Token: 0x02000060 RID: 96
	// (Invoke) Token: 0x06000397 RID: 919
	[UnmanagedFunctionPointer(3)]
	public delegate void sZyBYqGqEgdBRQTDftwCdsTzcZQNA(GaVaGwTMGdBIOTNdATPsOUUJzykF pRawGameController);

	// Token: 0x02000061 RID: 97
	// (Invoke) Token: 0x0600039B RID: 923
	[UnmanagedFunctionPointer(3)]
	public delegate void MxjJSUiNdzNIqSMOVDVDtqWXmmBM(GaVaGwTMGdBIOTNdATPsOUUJzykF coreWindow, GaVaGwTMGdBIOTNdATPsOUUJzykF keyEventArgs);

	// Token: 0x02000062 RID: 98
	// (Invoke) Token: 0x0600039F RID: 927
	[UnmanagedFunctionPointer(3)]
	public delegate void YljDdePtJZLWbxEQKhjUovEklHyu(GaVaGwTMGdBIOTNdATPsOUUJzykF coreDispatcher, GaVaGwTMGdBIOTNdATPsOUUJzykF acceleratorKeyEventArgs);
}

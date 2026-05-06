using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Rewired;
using Rewired.Libraries.SharpDX.RawInput;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Data;

// Token: 0x0200012F RID: 303
internal class GmZAOGisaqHHCIVMzjpEiKjIQGePA
{
	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00008E55 File Offset: 0x00007055
	// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x00008E5C File Offset: 0x0000705C
	public static ForwardRawInputEventsToUnityDelegate yPnOnCBVzLPSudAYqfPKXSWKqEaR
	{
		get
		{
			return GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqPhLHViHDvoWHUSXNEOVfGHgmxI;
		}
		set
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqPhLHViHDvoWHUSXNEOVfGHgmxI = value;
		}
	}

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x06000ACA RID: 2762 RVA: 0x0002C62C File Offset: 0x0002A82C
	// (remove) Token: 0x06000ACB RID: 2763 RVA: 0x0002C660 File Offset: 0x0002A860
	public static event Action<wbzlWaTomwCgyateiddkdaspFWIt, double> EIbJDtDmWiMhlTmDTClsHwTLEEey;

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x06000ACC RID: 2764 RVA: 0x0002C694 File Offset: 0x0002A894
	// (remove) Token: 0x06000ACD RID: 2765 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
	public static event Action<BSLiCifORfpYBZptsBGOvNTxmajK, double> JqZKAONjxtNWZUfjdqgYDajfjFAX;

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06000ACE RID: 2766 RVA: 0x0002C6FC File Offset: 0x0002A8FC
	// (remove) Token: 0x06000ACF RID: 2767 RVA: 0x0002C730 File Offset: 0x0002A930
	public static event Action<vUzspoGhfzaRwDSrwJgxxpDhaljD, double> ftrGWfruesEGZIjuXoJWsmIrCzNeA;

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06000AD0 RID: 2768 RVA: 0x0002C764 File Offset: 0x0002A964
	// (remove) Token: 0x06000AD1 RID: 2769 RVA: 0x0002C798 File Offset: 0x0002A998
	public static event Action<IntPtr> lAYbYcekpOPjgjepPKpthFCkyNSD;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06000AD2 RID: 2770 RVA: 0x0002C7CC File Offset: 0x0002A9CC
	// (remove) Token: 0x06000AD3 RID: 2771 RVA: 0x0002C800 File Offset: 0x0002AA00
	public static event Action qXSRwpUhhUGSogTGcbEHsYqdpOrL;

	// Token: 0x06000AD4 RID: 2772 RVA: 0x0002C834 File Offset: 0x0002AA34
	static GmZAOGisaqHHCIVMzjpEiKjIQGePA()
	{
		if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.rZruYGNLlyVNiWcMZcPpSMpGaHOc)
		{
			try
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw = new NativeBuffer(8192);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.xmyvLwtLRDvosutmeQNZTmCGrovE = new byte[8192];
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.osFoiIZeIPEOKOsvZWAcdOrjCbwk = new uint[100];
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.VxOAxsJLUymkeXozPGGLcIBmJEuu = new uint[100];
			}
			catch
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.rZruYGNLlyVNiWcMZcPpSMpGaHOc = false;
				Logger.LogError("Could not allocate memory for Raw Input buffer.", true);
			}
		}
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.JvRauNxUeNHnbBxZLSMSbAVJgFZo = !SystemInfo.is64Bit && aPTFhcKXsMugbpYfeQRRuaRnxIuN.rjZkmhuXzNUerMNCDhmuJVzdGLkJA();
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x00008E64 File Offset: 0x00007064
	public static void HdQFnisIaQIokAEfoVbGPoXdhUcPA(IntPtr A_0, bool A_1)
	{
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.PlOMYMFUBpCQDVXhUvjflKeOlnRv = A_1;
		if (A_0 == IntPtr.Zero || A_0 == GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg)
		{
			return;
		}
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg = A_0;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.MgIfJckddYQldlJDmzslcGXwOdxG = true;
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x00008E93 File Offset: 0x00007093
	public static void xBHceaCGMHhacHJjBKnBukntooIAb(bool A_0)
	{
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.PlOMYMFUBpCQDVXhUvjflKeOlnRv = A_0;
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x00008E9B File Offset: 0x0000709B
	public static ABkXHCeoYzTHfvCJYCNlaOaYldjcb moZBhwJRmNdVNlqqHylNRnKfWdxbA()
	{
		return GmZAOGisaqHHCIVMzjpEiKjIQGePA.TFSjEjYmwNgqpivCzPdqpBuUYYWO;
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x0002C8E8 File Offset: 0x0002AAE8
	public unsafe static List<yWCnZnneuZkKUzDUjsHQjFsWrlWo> cCyHCEgxzSJStpYXFUOpalwHDACIA(bool A_0)
	{
		int num = 0;
		nHRCTryDxeEECDZHObRlyyeetwXF.GwmWsJyeJhrdDHNrYMNbMKpQWHMs(null, ref num, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<CAwdMwtCthcKjXmEmlLjcJodQBjy>());
		if (num == 0)
		{
			return null;
		}
		CAwdMwtCthcKjXmEmlLjcJodQBjy[] array = new CAwdMwtCthcKjXmEmlLjcJodQBjy[num];
		nHRCTryDxeEECDZHObRlyyeetwXF.GwmWsJyeJhrdDHNrYMNbMKpQWHMs(array, ref num, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<CAwdMwtCthcKjXmEmlLjcJodQBjy>());
		string[] array2 = new string[num];
		int num2 = 0;
		int num3 = 0;
		List<yWCnZnneuZkKUzDUjsHQjFsWrlWo> list = new List<yWCnZnneuZkKUzDUjsHQjFsWrlWo>();
		int i = 0;
		while (i < num)
		{
			bool flag = false;
			IntPtr gxGoTcruYpNTnHAnldDgcedNguivA = array[i].GxGoTcruYpNTnHAnldDgcedNguivA;
			int num4 = 0;
			nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceName, IntPtr.Zero, ref num4);
			if (num4 == 0)
			{
				flag = true;
			}
			char* ptr;
			checked
			{
				ptr = stackalloc char[unchecked((UIntPtr)num4) * 2];
				nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceName, (IntPtr)((void*)ptr), ref num4);
			}
			int num5 = ((num4 > 0) ? (num4 - 1) : 0);
			string text = new string(ptr, 0, num5);
			if (text.Length == 0)
			{
				text = string.Empty;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			int num6 = 0;
			for (int j = 0; j < bytes.Length; j++)
			{
				if (bytes[j] != 0)
				{
					num6++;
				}
			}
			if (num6 != bytes.Length)
			{
				if (num6 == 0)
				{
					text = string.Empty;
				}
				else
				{
					byte[] array3 = new byte[num6];
					int num7 = 0;
					for (int k = 0; k < bytes.Length; k++)
					{
						if (bytes[k] != 0)
						{
							array3[num7] = bytes[k];
							num7++;
						}
					}
					text = Encoding.UTF8.GetString(array3);
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				goto IL_0186;
			}
			bool flag2 = false;
			for (int l = 0; l < num; l++)
			{
				if (!string.IsNullOrEmpty(array2[l]) && string.Equals(array2[l], text, 5))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				goto IL_0186;
			}
			IL_0200:
			i++;
			continue;
			IL_0186:
			array2[i] = text;
			int num8 = 0;
			nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceInfo, IntPtr.Zero, ref num8);
			if (num8 == 0)
			{
				if (flag)
				{
					num3++;
					goto IL_0200;
				}
				goto IL_0200;
			}
			else
			{
				byte* ptr2 = stackalloc byte[(UIntPtr)num8];
				*(int*)ptr2 = num8;
				if (nHRCTryDxeEECDZHObRlyyeetwXF.wCdMyBvgOfffZabbdEkPuJQvapYE(gxGoTcruYpNTnHAnldDgcedNguivA, empOJMBJYuhnKfpixhymctZPvFIp.DeviceInfo, (IntPtr)((void*)ptr2), ref num8) >= 0)
				{
					try
					{
						wYZNdpyFQowFShOlxivBQRDzAdbC wYZNdpyFQowFShOlxivBQRDzAdbC = *(wYZNdpyFQowFShOlxivBQRDzAdbC*)ptr2;
						yWCnZnneuZkKUzDUjsHQjFsWrlWo yWCnZnneuZkKUzDUjsHQjFsWrlWo = yWCnZnneuZkKUzDUjsHQjFsWrlWo.BWQFTNAVzjjMunTfnVkBToEdlNLe(ref wYZNdpyFQowFShOlxivBQRDzAdbC, text, gxGoTcruYpNTnHAnldDgcedNguivA);
						list.Add(yWCnZnneuZkKUzDUjsHQjFsWrlWo);
					}
					catch (Exception)
					{
						throw;
					}
					num2++;
					goto IL_0200;
				}
				goto IL_0200;
			}
		}
		if (A_0 && num2 == 0 && num3 > 0)
		{
			Exception ex = new Exception("Possible sandbox detected.");
			ex.Data.Add(1, "sandbox");
			throw ex;
		}
		return list;
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x0002CB44 File Offset: 0x0002AD44
	public static void HVrFJAFdEkVGCTJMXveqYszXdDrK(qqrWEnelmhgiXkRAptFxbCUxUwjcA A_0, NhAcLnAszqChMDNHZsAKhagabmVgA A_1, cgegTujQgDkFVjapiDppOYluDkGIc A_2, IntPtr A_3)
	{
		EwVIlRzcokHGPxNjVVbSsSRQJALb[] array = new EwVIlRzcokHGPxNjVVbSsSRQJALb[1];
		array[0].ZTAGFhJoZuNNthNBKlmMlKYMYTVtA = (short)A_0;
		array[0].BsIsfLLtygZMbUfpINbgotYPqqrD = (short)A_1;
		array[0].sBylmCYTeXpjPeYiZCknlbGuAZIM = (int)A_2;
		array[0].BFVBPCueQGQmsYFFFVASZXEuUFWr = A_3;
		nHRCTryDxeEECDZHObRlyyeetwXF.pctBynUXMYvavNJUMrxhHbrpBQtM(array, 1, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<EwVIlRzcokHGPxNjVVbSsSRQJALb>());
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0002CB98 File Offset: 0x0002AD98
	public static void arHASKbOQIYPHyidhqdjVUOijtyi(qqrWEnelmhgiXkRAptFxbCUxUwjcA A_0, NhAcLnAszqChMDNHZsAKhagabmVgA A_1)
	{
		EwVIlRzcokHGPxNjVVbSsSRQJALb[] array = new EwVIlRzcokHGPxNjVVbSsSRQJALb[1];
		array[0].ZTAGFhJoZuNNthNBKlmMlKYMYTVtA = (short)A_0;
		array[0].BsIsfLLtygZMbUfpINbgotYPqqrD = (short)A_1;
		array[0].sBylmCYTeXpjPeYiZCknlbGuAZIM = 1;
		array[0].BFVBPCueQGQmsYFFFVASZXEuUFWr = IntPtr.Zero;
		nHRCTryDxeEECDZHObRlyyeetwXF.pctBynUXMYvavNJUMrxhHbrpBQtM(array, 1, ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<EwVIlRzcokHGPxNjVVbSsSRQJALb>());
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x00008EA2 File Offset: 0x000070A2
	internal static void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.EIbJDtDmWiMhlTmDTClsHwTLEEey = null;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqZKAONjxtNWZUfjdqgYDajfjFAX = null;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.ftrGWfruesEGZIjuXoJWsmIrCzNeA = null;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg = IntPtr.Zero;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.PlOMYMFUBpCQDVXhUvjflKeOlnRv = false;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.wgwXRGpZfobGFxWAnNbPqQIPAMjI = IntPtr.Zero;
		GmZAOGisaqHHCIVMzjpEiKjIQGePA.MgIfJckddYQldlJDmzslcGXwOdxG = false;
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0002CBF0 File Offset: 0x0002ADF0
	public unsafe static void fvkURmakLcGcvKWCEClZCTlVcZcfb(IntPtr A_0, double A_1)
	{
		if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.rZruYGNLlyVNiWcMZcPpSMpGaHOc)
		{
			uint num = 0U;
			uint num2 = 0U;
			uint num3 = 8192U;
			int num4 = 0;
			if (nHRCTryDxeEECDZHObRlyyeetwXF.xwsnJokUCzNmeBGYlxrEfIBlaNReA(A_0, jmMEtSbqECMmCEjgPwwJQlQfqEBR.Input, IntPtr.Zero, ref num4, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC) < 0)
			{
				return;
			}
			if (num4 == 0)
			{
				return;
			}
			num4 = (int)num3;
			if (nHRCTryDxeEECDZHObRlyyeetwXF.xwsnJokUCzNmeBGYlxrEfIBlaNReA(A_0, jmMEtSbqECMmCEjgPwwJQlQfqEBR.Input, GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer, ref num4, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC) < 0)
			{
				return;
			}
			yFgBvddnftZHGlAoIfCrwdJMTGiR* ptr = (yFgBvddnftZHGlAoIfCrwdJMTGiR*)(void*)GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer;
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.PhlXCFIsMgiOdCaZVPYUaEifMIeGc(ptr, A_1);
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.oOemkGoRZrQlFcazMaQGASIpSQEu(ptr, GmZAOGisaqHHCIVMzjpEiKjIQGePA.xmyvLwtLRDvosutmeQNZTmCGrovE, GmZAOGisaqHHCIVMzjpEiKjIQGePA.osFoiIZeIPEOKOsvZWAcdOrjCbwk, GmZAOGisaqHHCIVMzjpEiKjIQGePA.VxOAxsJLUymkeXozPGGLcIBmJEuu, ref num2, ref num);
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.JvRauNxUeNHnbBxZLSMSbAVJgFZo)
			{
				int num5;
				while ((num5 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.MmHZNKOasRpYLiAOvjGCoDSbNJNL(GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer, ref num3, (uint)GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC)) > 0)
				{
					byte* ptr2 = (byte*)(void*)GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer;
					for (int i = 0; i < num5; i++)
					{
						int vfolonXzZkMvggjtauVfqdJZNzOT = ((cLUaWSNDEDtSsDHuIzzIpZZudVwU*)ptr2)->VFolonXzZkMvggjtauVfqdJZNzOT;
						byte* ptr3 = stackalloc byte[(UIntPtr)(GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC + vfolonXzZkMvggjtauVfqdJZNzOT)];
						jdPxOBYUTPGnJQyGEPTRJoQwqlTP.AqnOjnpBBBGhEQqSpyQjvVsxQNBE(ptr2, ptr3, 0, 0, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC);
						jdPxOBYUTPGnJQyGEPTRJoQwqlTP.AqnOjnpBBBGhEQqSpyQjvVsxQNBE(ptr2, ptr3, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC + 8, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC, vfolonXzZkMvggjtauVfqdJZNzOT);
						ptr = (yFgBvddnftZHGlAoIfCrwdJMTGiR*)ptr3;
						GmZAOGisaqHHCIVMzjpEiKjIQGePA.PhlXCFIsMgiOdCaZVPYUaEifMIeGc(ptr, A_1);
						GmZAOGisaqHHCIVMzjpEiKjIQGePA.oOemkGoRZrQlFcazMaQGASIpSQEu(ptr, GmZAOGisaqHHCIVMzjpEiKjIQGePA.xmyvLwtLRDvosutmeQNZTmCGrovE, GmZAOGisaqHHCIVMzjpEiKjIQGePA.osFoiIZeIPEOKOsvZWAcdOrjCbwk, GmZAOGisaqHHCIVMzjpEiKjIQGePA.VxOAxsJLUymkeXozPGGLcIBmJEuu, ref num2, ref num);
						ptr2 = (byte*)HENBvNhPzEYWrAkNmZXevTJqzRaW.zPgipdbLtmtxoyioxFTjJvNdFdmB((yFgBvddnftZHGlAoIfCrwdJMTGiR*)ptr2);
					}
				}
			}
			else
			{
				int num5;
				while ((num5 = aPTFhcKXsMugbpYfeQRRuaRnxIuN.MmHZNKOasRpYLiAOvjGCoDSbNJNL(GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer, ref num3, (uint)GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC)) > 0)
				{
					ptr = (yFgBvddnftZHGlAoIfCrwdJMTGiR*)(void*)GmZAOGisaqHHCIVMzjpEiKjIQGePA.HpmWdsIEBBBGneFuXnTJsAaUNfYw.Pointer;
					for (int j = 0; j < num5; j++)
					{
						GmZAOGisaqHHCIVMzjpEiKjIQGePA.PhlXCFIsMgiOdCaZVPYUaEifMIeGc(ptr, A_1);
						GmZAOGisaqHHCIVMzjpEiKjIQGePA.oOemkGoRZrQlFcazMaQGASIpSQEu(ptr, GmZAOGisaqHHCIVMzjpEiKjIQGePA.xmyvLwtLRDvosutmeQNZTmCGrovE, GmZAOGisaqHHCIVMzjpEiKjIQGePA.osFoiIZeIPEOKOsvZWAcdOrjCbwk, GmZAOGisaqHHCIVMzjpEiKjIQGePA.VxOAxsJLUymkeXozPGGLcIBmJEuu, ref num2, ref num);
						ptr = HENBvNhPzEYWrAkNmZXevTJqzRaW.knDnWqjtPWcUCqPQXShLVsKYovYJ(ptr);
					}
				}
			}
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.znNNiIsGciuYOMdSzTamvWzYwrjL(GmZAOGisaqHHCIVMzjpEiKjIQGePA.xmyvLwtLRDvosutmeQNZTmCGrovE, GmZAOGisaqHHCIVMzjpEiKjIQGePA.osFoiIZeIPEOKOsvZWAcdOrjCbwk, GmZAOGisaqHHCIVMzjpEiKjIQGePA.VxOAxsJLUymkeXozPGGLcIBmJEuu, ref num2, ref num);
			return;
		}
		else
		{
			int num6 = 0;
			nHRCTryDxeEECDZHObRlyyeetwXF.xwsnJokUCzNmeBGYlxrEfIBlaNReA(A_0, jmMEtSbqECMmCEjgPwwJQlQfqEBR.Input, IntPtr.Zero, ref num6, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC);
			if (num6 == 0)
			{
				return;
			}
			byte* ptr4 = stackalloc byte[(UIntPtr)num6];
			nHRCTryDxeEECDZHObRlyyeetwXF.xwsnJokUCzNmeBGYlxrEfIBlaNReA(A_0, jmMEtSbqECMmCEjgPwwJQlQfqEBR.Input, (IntPtr)((void*)ptr4), ref num6, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC);
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.PhlXCFIsMgiOdCaZVPYUaEifMIeGc((yFgBvddnftZHGlAoIfCrwdJMTGiR*)ptr4, A_1);
			return;
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x00008ED6 File Offset: 0x000070D6
	private unsafe static void oOemkGoRZrQlFcazMaQGASIpSQEu(yFgBvddnftZHGlAoIfCrwdJMTGiR* A_0, byte[] A_1, uint[] A_2, uint[] A_3, ref uint A_4, ref uint A_5)
	{
		if (!GmZAOGisaqHHCIVMzjpEiKjIQGePA.QfyUybHDWXAHiltoXQoFeJXiRbkU(A_0, A_1, A_2, A_3, ref A_4, ref A_5))
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.znNNiIsGciuYOMdSzTamvWzYwrjL(A_1, A_2, A_3, ref A_4, ref A_5);
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.QfyUybHDWXAHiltoXQoFeJXiRbkU(A_0, A_1, A_2, A_3, ref A_4, ref A_5);
		}
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x0002CE0C File Offset: 0x0002B00C
	private unsafe static bool QfyUybHDWXAHiltoXQoFeJXiRbkU(yFgBvddnftZHGlAoIfCrwdJMTGiR* A_0, byte[] A_1, uint[] A_2, uint[] A_3, ref uint A_4, ref uint A_5)
	{
		cLUaWSNDEDtSsDHuIzzIpZZudVwU* ptr = &A_0->vRHQmedZLGkkgFWaowbbLgpPTfwh;
		uint num = (uint)(GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC + ptr->VFolonXzZkMvggjtauVfqdJZNzOT);
		if ((ulong)(A_4 + num) > (ulong)((long)A_1.Length))
		{
			return false;
		}
		if ((ulong)A_5 == (ulong)((long)A_2.Length))
		{
			return false;
		}
		Marshal.Copy((IntPtr)((void*)A_0), A_1, (int)A_4, GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC + ptr->VFolonXzZkMvggjtauVfqdJZNzOT);
		A_2[(int)A_5] = A_4;
		A_3[(int)A_5] = (uint)((ulong)A_4 + (ulong)((long)GmZAOGisaqHHCIVMzjpEiKjIQGePA.XxpPLPsWSrbaOINgUWTfZvZevCNC));
		A_5 += 1U;
		A_4 += num;
		return true;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0002CE90 File Offset: 0x0002B090
	private unsafe static void znNNiIsGciuYOMdSzTamvWzYwrjL(byte[] A_0, uint[] A_1, uint[] A_2, ref uint A_3, ref uint A_4)
	{
		if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqPhLHViHDvoWHUSXNEOVfGHgmxI == null || A_4 == 0U || A_3 == 0U)
		{
			A_3 = 0U;
			A_4 = 0U;
			return;
		}
		zFDfCEEkrjMfUqWblOVSMQzrEeGd<bool> zFDfCEEkrjMfUqWblOVSMQzrEeGd = GmZAOGisaqHHCIVMzjpEiKjIQGePA.qePFUcyJKoPiCZeCCbetoeohVQJg;
		if (zFDfCEEkrjMfUqWblOVSMQzrEeGd == null || !zFDfCEEkrjMfUqWblOVSMQzrEeGd())
		{
			try
			{
				try
				{
					fixed (byte[] array = A_0)
					{
						byte* ptr;
						if (A_0 == null || array.Length == 0)
						{
							ptr = null;
						}
						else
						{
							ptr = &array[0];
						}
						try
						{
							fixed (uint[] array2 = A_1)
							{
								uint* ptr2;
								if (A_1 == null || array2.Length == 0)
								{
									ptr2 = null;
								}
								else
								{
									ptr2 = &array2[0];
								}
								try
								{
									fixed (uint[] array3 = A_2)
									{
										uint* ptr3;
										if (A_2 == null || array3.Length == 0)
										{
											ptr3 = null;
										}
										else
										{
											ptr3 = &array3[0];
										}
										GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqPhLHViHDvoWHUSXNEOVfGHgmxI((IntPtr)((void*)ptr2), (IntPtr)((void*)ptr3), A_4, (IntPtr)((void*)ptr), A_3);
									}
								}
								finally
								{
									uint[] array3 = null;
								}
							}
						}
						finally
						{
							uint[] array2 = null;
						}
					}
				}
				finally
				{
					byte[] array = null;
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, true);
			}
		}
		A_3 = 0U;
		A_4 = 0U;
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x0002CF94 File Offset: 0x0002B194
	private unsafe static void PhlXCFIsMgiOdCaZVPYUaEifMIeGc(yFgBvddnftZHGlAoIfCrwdJMTGiR* A_0, double A_1)
	{
		switch (A_0->vRHQmedZLGkkgFWaowbbLgpPTfwh.OZZapMhlhfJRtEcokvdNbCQiScWH)
		{
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.Mouse:
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqZKAONjxtNWZUfjdqgYDajfjFAX != null)
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.JqZKAONjxtNWZUfjdqgYDajfjFAX.Invoke(new BSLiCifORfpYBZptsBGOvNTxmajK(ref *A_0), A_1);
			}
			break;
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.Keyboard:
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.EIbJDtDmWiMhlTmDTClsHwTLEEey != null)
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.EIbJDtDmWiMhlTmDTClsHwTLEEey.Invoke(new wbzlWaTomwCgyateiddkdaspFWIt(ref *A_0), A_1);
				return;
			}
			break;
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.HumanInputDevice:
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.ftrGWfruesEGZIjuXoJWsmIrCzNeA != null)
			{
				vUzspoGhfzaRwDSrwJgxxpDhaljD vUzspoGhfzaRwDSrwJgxxpDhaljD = new vUzspoGhfzaRwDSrwJgxxpDhaljD(ref *A_0, DRMyjnPJlUbUgOjiMNCaFBmiaiwX.hWVeBkewpuixxEhQVxqLYLgwEVFI);
				if (vUzspoGhfzaRwDSrwJgxxpDhaljD.mfzThJBopfpfZsHnazMrDDYERenR)
				{
					GmZAOGisaqHHCIVMzjpEiKjIQGePA.ftrGWfruesEGZIjuXoJWsmIrCzNeA.Invoke(vUzspoGhfzaRwDSrwJgxxpDhaljD, A_1);
					return;
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x0002D01C File Offset: 0x0002B21C
	private static void zTtxJKdaDDSopXcknliHtxzTtKUr(IntPtr A_0, IntPtr A_1)
	{
		int num = A_0.ToInt32();
		if (num != 1)
		{
			if (num != 2)
			{
				return;
			}
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.qXSRwpUhhUGSogTGcbEHsYqdpOrL != null)
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.qXSRwpUhhUGSogTGcbEHsYqdpOrL.Invoke();
			}
		}
		else if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.lAYbYcekpOPjgjepPKpthFCkyNSD != null)
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.lAYbYcekpOPjgjepPKpthFCkyNSD.Invoke(A_1);
			return;
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x0002D060 File Offset: 0x0002B260
	[MonoPInvokeCallback(typeof(ABkXHCeoYzTHfvCJYCNlaOaYldjcb))]
	private static IntPtr ESFcxnwoyMmMvvBvqJTFZUhMoaxu(IntPtr A_0, uint A_1, IntPtr A_2, IntPtr A_3)
	{
		if (A_1 != 254U)
		{
			if (A_1 == 255U)
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.fvkURmakLcGcvKWCEClZCTlVcZcfb(A_3, ReInput.realTime);
				if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.PlOMYMFUBpCQDVXhUvjflKeOlnRv && !GmZAOGisaqHHCIVMzjpEiKjIQGePA.rZruYGNLlyVNiWcMZcPpSMpGaHOc)
				{
					GmZAOGisaqHHCIVMzjpEiKjIQGePA.AKMKTuGwxawoVJkxwlfnBxWenjNf(A_0, A_1, A_2, A_3);
				}
			}
		}
		else
		{
			GmZAOGisaqHHCIVMzjpEiKjIQGePA.zTtxJKdaDDSopXcknliHtxzTtKUr(A_2, A_3);
		}
		return IntPtr.Zero;
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x0002D0B0 File Offset: 0x0002B2B0
	private static void AKMKTuGwxawoVJkxwlfnBxWenjNf(IntPtr A_0, uint A_1, IntPtr A_2, IntPtr A_3)
	{
		if (ctmiurHSngbJgkDmGDhKJdTYbLDzA.pPvHgjSpKgCpMiJExtWDSBIBcsrl(GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg))
		{
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.MgIfJckddYQldlJDmzslcGXwOdxG)
			{
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.wgwXRGpZfobGFxWAnNbPqQIPAMjI = ctmiurHSngbJgkDmGDhKJdTYbLDzA.oHmvgZoKxniTLVSOXOKVOJWjCaIm(GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg, ctmiurHSngbJgkDmGDhKJdTYbLDzA.RkOXnSwNGmwdPDfYaClbyacfZjdU.WndProc);
				GmZAOGisaqHHCIVMzjpEiKjIQGePA.MgIfJckddYQldlJDmzslcGXwOdxG = false;
			}
			if (GmZAOGisaqHHCIVMzjpEiKjIQGePA.wgwXRGpZfobGFxWAnNbPqQIPAMjI != IntPtr.Zero)
			{
				ctmiurHSngbJgkDmGDhKJdTYbLDzA.tJAgiRHhUDtwkBpZGNvULNCrloEGb(GmZAOGisaqHHCIVMzjpEiKjIQGePA.wgwXRGpZfobGFxWAnNbPqQIPAMjI, GmZAOGisaqHHCIVMzjpEiKjIQGePA.unFEmGpALqfxttPMPxkZIkNIbjvg, (int)A_1, A_2, A_3);
			}
		}
	}

	// Token: 0x04000943 RID: 2371
	private static readonly ABkXHCeoYzTHfvCJYCNlaOaYldjcb TFSjEjYmwNgqpivCzPdqpBuUYYWO = new ABkXHCeoYzTHfvCJYCNlaOaYldjcb(GmZAOGisaqHHCIVMzjpEiKjIQGePA.ESFcxnwoyMmMvvBvqJTFZUhMoaxu);

	// Token: 0x04000944 RID: 2372
	private const uint wcVcHToVWHbHubBmBOHsBZEdJUdgc = 8192U;

	// Token: 0x04000945 RID: 2373
	private const uint WWOMQyjuuVhUiNThemDGsbWXPWOD = 100U;

	// Token: 0x04000946 RID: 2374
	private const uint BJlGyakKvOdapDoRzohEgIAYvALk = 8192U;

	// Token: 0x04000947 RID: 2375
	private static IntPtr unFEmGpALqfxttPMPxkZIkNIbjvg;

	// Token: 0x04000948 RID: 2376
	private static bool PlOMYMFUBpCQDVXhUvjflKeOlnRv;

	// Token: 0x04000949 RID: 2377
	private static IntPtr wgwXRGpZfobGFxWAnNbPqQIPAMjI;

	// Token: 0x0400094A RID: 2378
	private static bool MgIfJckddYQldlJDmzslcGXwOdxG;

	// Token: 0x0400094B RID: 2379
	private static readonly int gYdeydHMqKXvbikcCfGCaEKczsjJ = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<yFgBvddnftZHGlAoIfCrwdJMTGiR>();

	// Token: 0x0400094C RID: 2380
	private static readonly int XxpPLPsWSrbaOINgUWTfZvZevCNC = ZiNOaFrniKUMktGdWABLCwLpDOLWA.SNuTqHkoWFBvUCQdGvCxYJjnTLvQ<cLUaWSNDEDtSsDHuIzzIpZZudVwU>();

	// Token: 0x0400094D RID: 2381
	private static readonly NativeBuffer HpmWdsIEBBBGneFuXnTJsAaUNfYw;

	// Token: 0x0400094E RID: 2382
	private static readonly bool rZruYGNLlyVNiWcMZcPpSMpGaHOc = UnityTools.windowsStandalone_supportsRawInputForwarding;

	// Token: 0x0400094F RID: 2383
	private static readonly byte[] xmyvLwtLRDvosutmeQNZTmCGrovE;

	// Token: 0x04000950 RID: 2384
	private static readonly uint[] osFoiIZeIPEOKOsvZWAcdOrjCbwk;

	// Token: 0x04000951 RID: 2385
	private static readonly uint[] VxOAxsJLUymkeXozPGGLcIBmJEuu;

	// Token: 0x04000952 RID: 2386
	private static readonly bool JvRauNxUeNHnbBxZLSMSbAVJgFZo;

	// Token: 0x04000953 RID: 2387
	private static ForwardRawInputEventsToUnityDelegate JqPhLHViHDvoWHUSXNEOVfGHgmxI;

	// Token: 0x04000954 RID: 2388
	public static zFDfCEEkrjMfUqWblOVSMQzrEeGd<bool> qePFUcyJKoPiCZeCCbetoeohVQJg;
}

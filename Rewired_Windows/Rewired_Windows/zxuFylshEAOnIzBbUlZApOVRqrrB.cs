using System;
using Rewired;

// Token: 0x02000051 RID: 81
internal static class zxuFylshEAOnIzBbUlZApOVRqrrB
{
	// Token: 0x060002E2 RID: 738 RVA: 0x0001A440 File Offset: 0x00018640
	public static string DYWeSpkkKGhLfYvTzHzwkuvAiWqFA(EnPlZuNUbWGypVMlrTwSxQkgKoxI A_0, Guid A_1, string A_2, string A_3)
	{
		if (A_0 == null)
		{
			return string.Empty;
		}
		zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX hsxexggdXTNgJMSlOSqhxDCDqStX = zxuFylshEAOnIzBbUlZApOVRqrrB.HQnGfFcpzVGXixggeTFksYnyBIHCb(A_0.RtQTSJAqvKeYKDwerDUPwrFinpCLA, A_1, A_2, A_3);
		if (hsxexggdXTNgJMSlOSqhxDCDqStX == zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX.CombinedTriggers)
		{
			return "[CombinedTriggers]";
		}
		if (hsxexggdXTNgJMSlOSqhxDCDqStX != zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX.SplitTriggers)
		{
			return string.Empty;
		}
		return "[SplitTriggers]";
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0001A480 File Offset: 0x00018680
	public static zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX HQnGfFcpzVGXixggeTFksYnyBIHCb(NLRHmowrBqwrKyogroLJQleAGaaZ[] A_0, Guid A_1, string A_2, string A_3)
	{
		if (!zxuFylshEAOnIzBbUlZApOVRqrrB.OdybFyvOrGTMaZomdoFTMjAedhlm(A_1, A_2, A_3))
		{
			return zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX.None;
		}
		for (int i = 0; i < A_0.Length; i++)
		{
			if (A_0[i].ZTAGFhJoZuNNthNBKlmMlKYMYTVtA == 1 && !A_0[i].DPGWFqDrtFZjKYHDrBenGAYlScMg && A_0[i].zVwHKQTsDacFApmJAvVNTegVqHOf.BsIsfLLtygZMbUfpINbgotYPqqrD == 53)
			{
				return zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX.SplitTriggers;
			}
		}
		return zxuFylshEAOnIzBbUlZApOVRqrrB.hsxexggdXTNgJMSlOSqhxDCDqStX.CombinedTriggers;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00003E92 File Offset: 0x00002092
	public static bool OdybFyvOrGTMaZomdoFTMjAedhlm(Guid A_0, string A_1, string A_2)
	{
		return Array.IndexOf<Guid>(zxuFylshEAOnIzBbUlZApOVRqrrB.APUxmDWLWBkoGRDUeqHHIoOhBVrf, A_0) >= 0 || zxuFylshEAOnIzBbUlZApOVRqrrB.OdybFyvOrGTMaZomdoFTMjAedhlm(A_1) || zxuFylshEAOnIzBbUlZApOVRqrrB.OdybFyvOrGTMaZomdoFTMjAedhlm(A_2);
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001A4D4 File Offset: 0x000186D4
	private static bool OdybFyvOrGTMaZomdoFTMjAedhlm(string A_0)
	{
		if (string.IsNullOrEmpty(A_0))
		{
			return false;
		}
		for (int i = 0; i < zxuFylshEAOnIzBbUlZApOVRqrrB.PHHZASyArPaltKlLjCbfBRxivIiZB.Length; i++)
		{
			if (zxuFylshEAOnIzBbUlZApOVRqrrB.PHHZASyArPaltKlLjCbfBRxivIiZB[i].Equals(A_0, 5))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0001A510 File Offset: 0x00018710
	public static bool TYSDEpSUpnGFAUPWHgrtDJQcJRScA(InputSource A_0, ushort A_1, ushort A_2, zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB A_3)
	{
		if (A_0 == InputSource.DirectInput || A_0 == InputSource.RawInput)
		{
			for (int i = 0; i < zxuFylshEAOnIzBbUlZApOVRqrrB.ktGtWuHBQMfCcogSFmiifOvUdERP.Length; i++)
			{
				if (zxuFylshEAOnIzBbUlZApOVRqrrB.ktGtWuHBQMfCcogSFmiifOvUdERP[i].LrvgZEEhMQoBSdAXkctlUzMpepINb(A_1, A_2, A_3))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04000499 RID: 1177
	private static Guid[] APUxmDWLWBkoGRDUeqHHIoOhBVrf = new Guid[]
	{
		new Guid("02D1045E-0000-0000-0000-504944564944"),
		new Guid("02DD045E-0000-0000-0000-504944564944"),
		new Guid("02E3045E-0000-0000-0000-504944564944"),
		new Guid("DEEF045E-0000-0000-0000-504944564944"),
		new Guid("02e0045e-0000-0000-0000-504944564944"),
		new Guid("02ff045e-0000-0000-0000-504944564944")
	};

	// Token: 0x0400049A RID: 1178
	private static string[] PHHZASyArPaltKlLjCbfBRxivIiZB = new string[] { "Controller (XBOX One For Windows)", "XBOX One For Windows (Controller)", "XBOX One Controller", "Xbox Bluetooth Gamepad" };

	// Token: 0x0400049B RID: 1179
	private const string KoZjmlhaejaNFdoCGPvmLeGajMxMA = ".*xbox[ \\-]one.*";

	// Token: 0x0400049C RID: 1180
	private static readonly zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc[] ktGtWuHBQMfCcogSFmiifOvUdERP = new zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc[]
	{
		new zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc(new PidVid(8201, 1406), zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB.USB, zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb.MatchAnyOption)
	};

	// Token: 0x02000052 RID: 82
	public enum hsxexggdXTNgJMSlOSqhxDCDqStX
	{
		// Token: 0x0400049E RID: 1182
		None,
		// Token: 0x0400049F RID: 1183
		CombinedTriggers,
		// Token: 0x040004A0 RID: 1184
		SplitTriggers
	}

	// Token: 0x02000053 RID: 83
	private struct VxSPvfiBTgyFXVuhhDSonPohjlc
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00003EB9 File Offset: 0x000020B9
		public VxSPvfiBTgyFXVuhhDSonPohjlc(PidVid A_1, zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB A_2, zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb A_3)
		{
			this.EgYaIADtINrLSEdMehMVtUukUZJkA = A_1;
			this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN = A_2;
			this.VEqMOgcdsKZDGLqoMjpeqNEdqqVP = A_3;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001A624 File Offset: 0x00018824
		public bool LrvgZEEhMQoBSdAXkctlUzMpepINb(ushort A_1, ushort A_2, zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB A_3)
		{
			if (this.EgYaIADtINrLSEdMehMVtUukUZJkA.vendorId != A_1)
			{
				return false;
			}
			if (this.EgYaIADtINrLSEdMehMVtUukUZJkA.productId != A_2)
			{
				return false;
			}
			switch (this.VEqMOgcdsKZDGLqoMjpeqNEdqqVP)
			{
			case zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb.MatchAnyOption:
				return (this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN & A_3) > zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB.None;
			case zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb.MatchAllOptions:
				return this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN == A_3;
			case zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb.IgnoreOptions:
				return true;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x040004A1 RID: 1185
		public PidVid EgYaIADtINrLSEdMehMVtUukUZJkA;

		// Token: 0x040004A2 RID: 1186
		public zxuFylshEAOnIzBbUlZApOVRqrrB.JAevGZwHxyiaafsNQMXhnVuylrTB MSfZAMTnnBaSKwhzTEMpkDQhxVgN;

		// Token: 0x040004A3 RID: 1187
		public zxuFylshEAOnIzBbUlZApOVRqrrB.VxSPvfiBTgyFXVuhhDSonPohjlc.zJsDsGeTbIMYcnuRJcyXvSMBjLIjb VEqMOgcdsKZDGLqoMjpeqNEdqqVP;

		// Token: 0x02000054 RID: 84
		public enum zJsDsGeTbIMYcnuRJcyXvSMBjLIjb
		{
			// Token: 0x040004A5 RID: 1189
			MatchAnyOption,
			// Token: 0x040004A6 RID: 1190
			MatchAllOptions,
			// Token: 0x040004A7 RID: 1191
			IgnoreOptions
		}
	}

	// Token: 0x02000055 RID: 85
	public enum JAevGZwHxyiaafsNQMXhnVuylrTB
	{
		// Token: 0x040004A9 RID: 1193
		None,
		// Token: 0x040004AA RID: 1194
		Bluetooth,
		// Token: 0x040004AB RID: 1195
		USB
	}
}

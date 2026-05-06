using System;
using Rewired;
using Rewired.Platforms.Windows.WindowsGamingInput;
using Rewired.Utils;

// Token: 0x0200006F RID: 111
internal abstract class LvxKRxBGoLdOxnlDAlWBTIHiDGDT : IDisposable, LCXDCxFRiVYCKpeRaUWLhfWDglzNA
{
	// Token: 0x0600043E RID: 1086 RVA: 0x0001D780 File Offset: 0x0001B980
	public LvxKRxBGoLdOxnlDAlWBTIHiDGDT(WGIDeviceType A_1, nGcmwuhpSxOcslNTxgAMPajVBWUcA A_2, int A_3, int A_4, int A_5, int A_6)
	{
		this.RELhyKMfJVDmkZwSzcVZbwSEzZWO = A_1;
		this.KaxOKosFtdaJIFsHcDADbawhuyGUA = A_2;
		this.clDQrHDeWkATZdHbWhYPnwVPVmnX = A_3;
		this.amVPXyuROaTEjFaIEQneiYIRREKh = A_4;
		this.IamIarwfqjdFSDscYMuvTUdDhubtA = A_5;
		this.ZiRzIUhNzYfoNDbgZaUTvJHQCjvr = A_6;
		zzWgZRhWRKJVHwqoQkGqjiWoetms zzWgZRhWRKJVHwqoQkGqjiWoetms = zzWgZRhWRKJVHwqoQkGqjiWoetms.rKMfiSbpjaOlBECJdjKJvIeejgKK(A_2);
		if (zzWgZRhWRKJVHwqoQkGqjiWoetms != null)
		{
			try
			{
				this.XeWhKMscYjypzFEdHGxkSBxSPBru = zzWgZRhWRKJVHwqoQkGqjiWoetms.VUYEayJKacUahuApmzWHCDbRAmFe;
			}
			catch
			{
				this.XeWhKMscYjypzFEdHGxkSBxSPBru = "Gamepad";
			}
			try
			{
				this.ZqMWkwaLXFLZYMNvJOQsHjUpxMKs = new PidVid(zzWgZRhWRKJVHwqoQkGqjiWoetms.AZSLJPHoRwhbmbmtxtBIzAAetxGb, zzWgZRhWRKJVHwqoQkGqjiWoetms.NqyWacbCcyvAifGvHYJpCoBtHvG);
			}
			catch
			{
				this.ZqMWkwaLXFLZYMNvJOQsHjUpxMKs = new PidVid(654, 1118);
			}
			try
			{
				this.gSVwRiqoFJlLOAIsGqVTWDNIotNj = zzWgZRhWRKJVHwqoQkGqjiWoetms.tEpqFLWzGQlKOufZjIxOwTRtVmzk;
			}
			catch
			{
				this.gSVwRiqoFJlLOAIsGqVTWDNIotNj = string.Empty;
			}
			if (zzWgZRhWRKJVHwqoQkGqjiWoetms.PEnHZqtRPPjyndPkmkVlggMCyVcyb(out this.WnGtfQaJwqLkaehaDdopMRixPolw))
			{
				this.weWJUxPDGKGOxcbfxcZZlrChOMPZA = true;
				this.XeWhKMscYjypzFEdHGxkSBxSPBru = "Steam Controller";
			}
			zzWgZRhWRKJVHwqoQkGqjiWoetms.mDqitlJAISucWInEhPjQZCbJEMooA;
			zzWgZRhWRKJVHwqoQkGqjiWoetms.bZptguBEbEaHKDPNPpQgpjseflTl;
			zzWgZRhWRKJVHwqoQkGqjiWoetms.NzmiDtNxbJRxvPeYrLxpahJXsxkN;
			zzWgZRhWRKJVHwqoQkGqjiWoetms.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		}
		else
		{
			this.XeWhKMscYjypzFEdHGxkSBxSPBru = "Gamepad";
			this.gSVwRiqoFJlLOAIsGqVTWDNIotNj = string.Empty;
			this.ZqMWkwaLXFLZYMNvJOQsHjUpxMKs = new PidVid(654, 1118);
		}
		this.dHeWNIXRKSucVWHohbWBFhiWPCuWA = MiscTools.CreateGuidHashSHA256(string.IsNullOrEmpty(this.gSVwRiqoFJlLOAIsGqVTWDNIotNj) ? (this.uuauIZaVyjtUOPkuEUasBTziGYSd + "_" + A_2.GetHashCode().ToString()) : this.gSVwRiqoFJlLOAIsGqVTWDNIotNj);
		this.mFhFHPREweedxdoyLCPJmHcpcLjxA = (string.IsNullOrEmpty(this.gSVwRiqoFJlLOAIsGqVTWDNIotNj) ? Guid.Empty : this.dHeWNIXRKSucVWHohbWBFhiWPCuWA);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD = new ButtonLoopSet(ReInput.configVars.updateLoop, A_4);
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA = new LvxKRxBGoLdOxnlDAlWBTIHiDGDT.oofoLJrCURdLpkOVNopaWSkDVchT[A_5];
		for (int i = 0; i < A_5; i++)
		{
			this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[i] = new LvxKRxBGoLdOxnlDAlWBTIHiDGDT.oofoLJrCURdLpkOVNopaWSkDVchT();
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x0600043F RID: 1087 RVA: 0x000043B0 File Offset: 0x000025B0
	public InputSource huxsjaSBfGNmgwDxfAXUgwSOGEkEA
	{
		get
		{
			return InputSource.WindowsGamingInput;
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06000440 RID: 1088 RVA: 0x00004778 File Offset: 0x00002978
	public nGcmwuhpSxOcslNTxgAMPajVBWUcA kCkQatCnrsgaebsvmFTFEikpyZAn
	{
		get
		{
			return this.KaxOKosFtdaJIFsHcDADbawhuyGUA;
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000441 RID: 1089 RVA: 0x00004780 File Offset: 0x00002980
	public int ktZXXPvdLDOAToJFoNWkhPbeIqgu
	{
		get
		{
			return this.clDQrHDeWkATZdHbWhYPnwVPVmnX;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000442 RID: 1090 RVA: 0x00004788 File Offset: 0x00002988
	public string uuauIZaVyjtUOPkuEUasBTziGYSd
	{
		get
		{
			return this.XeWhKMscYjypzFEdHGxkSBxSPBru;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x06000443 RID: 1091 RVA: 0x00004790 File Offset: 0x00002990
	public Guid bqtgEgdBrJZwTjmTbLNqxzFWmJNO
	{
		get
		{
			return this.dHeWNIXRKSucVWHohbWBFhiWPCuWA;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x06000444 RID: 1092 RVA: 0x00004798 File Offset: 0x00002998
	public PidVid wQTMykWFReONJreBHAmIHdGLhbWZA
	{
		get
		{
			if (!this.weWJUxPDGKGOxcbfxcZZlrChOMPZA)
			{
				return this.ZqMWkwaLXFLZYMNvJOQsHjUpxMKs;
			}
			return this.WnGtfQaJwqLkaehaDdopMRixPolw;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x06000445 RID: 1093 RVA: 0x000047AF File Offset: 0x000029AF
	public Guid uDCasyeeWrweTewivrXkOVnmxneM
	{
		get
		{
			return this.mFhFHPREweedxdoyLCPJmHcpcLjxA;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x06000446 RID: 1094 RVA: 0x000047B7 File Offset: 0x000029B7
	public string tEpqFLWzGQlKOufZjIxOwTRtVmzk
	{
		get
		{
			return this.gSVwRiqoFJlLOAIsGqVTWDNIotNj;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x06000447 RID: 1095 RVA: 0x000047BF File Offset: 0x000029BF
	public int mDqitlJAISucWInEhPjQZCbJEMooA
	{
		get
		{
			return this.wFpiqDFGscollAItHNVQnpVhrAiYD.buttonCount;
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x06000448 RID: 1096 RVA: 0x000047CC File Offset: 0x000029CC
	public int bZptguBEbEaHKDPNPpQgpjseflTl
	{
		get
		{
			return this.KVXAFjupTdNNiEpwibHnAiwKSYQnA.Length;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x06000449 RID: 1097 RVA: 0x000047D6 File Offset: 0x000029D6
	public int KnqkGYdZaCqLUoEEpfgLTIZyCvmc
	{
		get
		{
			return this.ZiRzIUhNzYfoNDbgZaUTvJHQCjvr;
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x0600044A RID: 1098 RVA: 0x000028E8 File Offset: 0x00000AE8
	public bool GkOosIHYmjzeudByIvryHWuAIyYi
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x0600044B RID: 1099
	public abstract bool vZsCFMzIQdCYrzpMHTZFDDnFjjqfA { get; }

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x0600044C RID: 1100
	public abstract int LivLFXmWygpJjzwKpGYiUVAeaupP { get; }

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x0600044D RID: 1101 RVA: 0x000047DE File Offset: 0x000029DE
	public WGIDeviceType HOIhUzTSAxzHWIqZfuPFGGKVJvWj
	{
		get
		{
			return this.RELhyKMfJVDmkZwSzcVZbwSEzZWO;
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x0600044E RID: 1102 RVA: 0x000047E6 File Offset: 0x000029E6
	public bool PEnHZqtRPPjyndPkmkVlggMCyVcyb
	{
		get
		{
			return this.weWJUxPDGKGOxcbfxcZZlrChOMPZA;
		}
	}

	// Token: 0x0600044F RID: 1103
	public abstract float GetVibration(int motorIndex);

	// Token: 0x06000450 RID: 1104
	public abstract void SetVibration(int motorIndex, float amount, bool stopOtherMotors);

	// Token: 0x06000451 RID: 1105
	public abstract void StopVibration();

	// Token: 0x06000452 RID: 1106 RVA: 0x000047EE File Offset: 0x000029EE
	public bool lgCFpiFitAfPcatEBYUAIngRrzckA(int A_1)
	{
		return A_1 >= 0 && A_1 < this.amVPXyuROaTEjFaIEQneiYIRREKh && this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.effectiveValue[A_1];
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x00004811 File Offset: 0x00002A11
	public float RkDdVVtLxlrNafQFvKiRYwsfJzfO(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.IamIarwfqjdFSDscYMuvTUdDhubtA)
		{
			return 0f;
		}
		return this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[A_1].YrgAYpAZDOaABbrREYaBPPjtMBtBA;
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00004833 File Offset: 0x00002A33
	public int KjaQFGkAzeCeJjyIEAiuAfxbPFQwA(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.KVXAFjupTdNNiEpwibHnAiwKSYQnA.Length)
		{
			return 0;
		}
		return (int)this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[A_1].YrgAYpAZDOaABbrREYaBPPjtMBtBA;
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x00004854 File Offset: 0x00002A54
	public int GBbDFYFcqIpwtWtpnmhpFCibeenKB(int A_1)
	{
		return -1;
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x00002987 File Offset: 0x00000B87
	public virtual void FawREQQHeBgfMkLmZBzCTsBvUlss()
	{
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001D964 File Offset: 0x0001BB64
	public virtual void bULohHmWjBaCsMFjciwnoctJjkzc(LCXDCxFRiVYCKpeRaUWLhfWDglzNA A_1)
	{
		LvxKRxBGoLdOxnlDAlWBTIHiDGDT lvxKRxBGoLdOxnlDAlWBTIHiDGDT = A_1 as LvxKRxBGoLdOxnlDAlWBTIHiDGDT;
		if (lvxKRxBGoLdOxnlDAlWBTIHiDGDT == null)
		{
			return;
		}
		this.KaxOKosFtdaJIFsHcDADbawhuyGUA = lvxKRxBGoLdOxnlDAlWBTIHiDGDT.KaxOKosFtdaJIFsHcDADbawhuyGUA;
		this.clDQrHDeWkATZdHbWhYPnwVPVmnX = lvxKRxBGoLdOxnlDAlWBTIHiDGDT.clDQrHDeWkATZdHbWhYPnwVPVmnX;
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x00004857 File Offset: 0x00002A57
	public virtual void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetUpdateLoop(A_1);
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00004865 File Offset: 0x00002A65
	public virtual void hEryEwIVTamTfyRLtNPHKsRXUgIH()
	{
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.Current.ClearWasTrueThisFrame();
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x00004877 File Offset: 0x00002A77
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x0001D994 File Offset: 0x0001BB94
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

	// Token: 0x0600045C RID: 1116 RVA: 0x00004887 File Offset: 0x00002A87
	protected virtual bool GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return true;
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		return false;
	}

	// Token: 0x04000530 RID: 1328
	protected readonly WGIDeviceType RELhyKMfJVDmkZwSzcVZbwSEzZWO;

	// Token: 0x04000531 RID: 1329
	private int clDQrHDeWkATZdHbWhYPnwVPVmnX;

	// Token: 0x04000532 RID: 1330
	protected readonly Guid dHeWNIXRKSucVWHohbWBFhiWPCuWA;

	// Token: 0x04000533 RID: 1331
	protected readonly Guid mFhFHPREweedxdoyLCPJmHcpcLjxA;

	// Token: 0x04000534 RID: 1332
	protected readonly PidVid ZqMWkwaLXFLZYMNvJOQsHjUpxMKs;

	// Token: 0x04000535 RID: 1333
	protected readonly string XeWhKMscYjypzFEdHGxkSBxSPBru;

	// Token: 0x04000536 RID: 1334
	protected readonly string gSVwRiqoFJlLOAIsGqVTWDNIotNj;

	// Token: 0x04000537 RID: 1335
	private nGcmwuhpSxOcslNTxgAMPajVBWUcA KaxOKosFtdaJIFsHcDADbawhuyGUA;

	// Token: 0x04000538 RID: 1336
	protected readonly ButtonLoopSet wFpiqDFGscollAItHNVQnpVhrAiYD;

	// Token: 0x04000539 RID: 1337
	protected readonly LvxKRxBGoLdOxnlDAlWBTIHiDGDT.oofoLJrCURdLpkOVNopaWSkDVchT[] KVXAFjupTdNNiEpwibHnAiwKSYQnA;

	// Token: 0x0400053A RID: 1338
	protected readonly int amVPXyuROaTEjFaIEQneiYIRREKh;

	// Token: 0x0400053B RID: 1339
	protected readonly int IamIarwfqjdFSDscYMuvTUdDhubtA;

	// Token: 0x0400053C RID: 1340
	protected readonly int ZiRzIUhNzYfoNDbgZaUTvJHQCjvr;

	// Token: 0x0400053D RID: 1341
	private readonly bool weWJUxPDGKGOxcbfxcZZlrChOMPZA;

	// Token: 0x0400053E RID: 1342
	private readonly PidVid WnGtfQaJwqLkaehaDdopMRixPolw;

	// Token: 0x0400053F RID: 1343
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x02000070 RID: 112
	protected abstract class CaCZEuvVemkhuMnYssKEICQTkWAi<\u0001>
	{
		// Token: 0x0600045D RID: 1117 RVA: 0x00002746 File Offset: 0x00000946
		public CaCZEuvVemkhuMnYssKEICQTkWAi()
		{
		}

		// Token: 0x04000540 RID: 1344
		public \u0001 YrgAYpAZDOaABbrREYaBPPjtMBtBA;
	}

	// Token: 0x02000071 RID: 113
	protected class UlKNtOYYJqVyPrhDJajwdzpybZQN : LvxKRxBGoLdOxnlDAlWBTIHiDGDT.CaCZEuvVemkhuMnYssKEICQTkWAi<bool>
	{
	}

	// Token: 0x02000072 RID: 114
	protected class oofoLJrCURdLpkOVNopaWSkDVchT : LvxKRxBGoLdOxnlDAlWBTIHiDGDT.CaCZEuvVemkhuMnYssKEICQTkWAi<float>
	{
	}
}

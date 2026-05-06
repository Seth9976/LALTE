using System;
using Rewired;

// Token: 0x02000010 RID: 16
internal struct DdVulRsLXdWTTVDnGgyaiuDDHwsh : IEquatable<DdVulRsLXdWTTVDnGgyaiuDDHwsh>
{
	// Token: 0x06000127 RID: 295 RVA: 0x00011E40 File Offset: 0x00010040
	public DdVulRsLXdWTTVDnGgyaiuDDHwsh(KeyboardKeyCode A_1, ModifierKey A_2, ModifierKey A_3, ModifierKey A_4)
	{
		this.KekgCysASOmcbdmQGLTWupBJOJTM = A_1;
		this.bGqjcqheUCHzmPcbCsHcuHVdHHqf = A_2;
		this.YbYThfqfbkrBzaJszTExVlZyeQTX = A_3;
		this.cxweUvBJHITokqtSfYcMCYEIjwcD = A_4;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00011E5F File Offset: 0x0001005F
	public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
	{
		if (this.KekgCysASOmcbdmQGLTWupBJOJTM != KeyboardKeyCode.None)
		{
			this.KekgCysASOmcbdmQGLTWupBJOJTM = KeyboardKeyCode.None;
		}
		if (this.bGqjcqheUCHzmPcbCsHcuHVdHHqf != ModifierKey.None)
		{
			this.bGqjcqheUCHzmPcbCsHcuHVdHHqf = ModifierKey.None;
		}
		if (this.YbYThfqfbkrBzaJszTExVlZyeQTX != ModifierKey.None)
		{
			this.YbYThfqfbkrBzaJszTExVlZyeQTX = ModifierKey.None;
		}
		if (this.cxweUvBJHITokqtSfYcMCYEIjwcD != ModifierKey.None)
		{
			this.cxweUvBJHITokqtSfYcMCYEIjwcD = ModifierKey.None;
		}
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00011E9D File Offset: 0x0001009D
	public bool Equals(DdVulRsLXdWTTVDnGgyaiuDDHwsh other)
	{
		return this.KekgCysASOmcbdmQGLTWupBJOJTM == other.KekgCysASOmcbdmQGLTWupBJOJTM && this.bGqjcqheUCHzmPcbCsHcuHVdHHqf == other.bGqjcqheUCHzmPcbCsHcuHVdHHqf && this.YbYThfqfbkrBzaJszTExVlZyeQTX == other.YbYThfqfbkrBzaJszTExVlZyeQTX && this.cxweUvBJHITokqtSfYcMCYEIjwcD == other.cxweUvBJHITokqtSfYcMCYEIjwcD;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00011ED9 File Offset: 0x000100D9
	public override bool JjWkTdQVETItmrgOeyhYQuTKZMeJ(object A_1)
	{
		return A_1 != null && A_1 is DdVulRsLXdWTTVDnGgyaiuDDHwsh && this.Equals((DdVulRsLXdWTTVDnGgyaiuDDHwsh)A_1);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00038388 File Offset: 0x00036588
	public override int jfZVtrXAOfVdgXFSafcbjXGiaaTwA()
	{
		return (((17 * 29 + this.KekgCysASOmcbdmQGLTWupBJOJTM.GetHashCode()) * 29 + this.bGqjcqheUCHzmPcbCsHcuHVdHHqf.GetHashCode()) * 29 + this.YbYThfqfbkrBzaJszTExVlZyeQTX.GetHashCode()) * 29 + this.cxweUvBJHITokqtSfYcMCYEIjwcD.GetHashCode();
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00011E9D File Offset: 0x0001009D
	public static bool UusLimuPmdegZdtcjmsoCMBujHtib(DdVulRsLXdWTTVDnGgyaiuDDHwsh A_0, DdVulRsLXdWTTVDnGgyaiuDDHwsh A_1)
	{
		return A_0.KekgCysASOmcbdmQGLTWupBJOJTM == A_1.KekgCysASOmcbdmQGLTWupBJOJTM && A_0.bGqjcqheUCHzmPcbCsHcuHVdHHqf == A_1.bGqjcqheUCHzmPcbCsHcuHVdHHqf && A_0.YbYThfqfbkrBzaJszTExVlZyeQTX == A_1.YbYThfqfbkrBzaJszTExVlZyeQTX && A_0.cxweUvBJHITokqtSfYcMCYEIjwcD == A_1.cxweUvBJHITokqtSfYcMCYEIjwcD;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00011EF4 File Offset: 0x000100F4
	public static bool gJYynvhQjjBGhTsHEIgdFOrxGgIJ(DdVulRsLXdWTTVDnGgyaiuDDHwsh A_0, DdVulRsLXdWTTVDnGgyaiuDDHwsh A_1)
	{
		return !DdVulRsLXdWTTVDnGgyaiuDDHwsh.UusLimuPmdegZdtcjmsoCMBujHtib(A_0, A_1);
	}

	// Token: 0x0400005C RID: 92
	public KeyboardKeyCode KekgCysASOmcbdmQGLTWupBJOJTM;

	// Token: 0x0400005D RID: 93
	public ModifierKey bGqjcqheUCHzmPcbCsHcuHVdHHqf;

	// Token: 0x0400005E RID: 94
	public ModifierKey YbYThfqfbkrBzaJszTExVlZyeQTX;

	// Token: 0x0400005F RID: 95
	public ModifierKey cxweUvBJHITokqtSfYcMCYEIjwcD;
}

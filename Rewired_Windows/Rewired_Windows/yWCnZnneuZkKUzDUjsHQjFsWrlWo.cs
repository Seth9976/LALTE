using System;
using System.Globalization;
using System.Runtime.CompilerServices;

// Token: 0x02000130 RID: 304
internal class yWCnZnneuZkKUzDUjsHQjFsWrlWo
{
	// Token: 0x06000AE5 RID: 2789 RVA: 0x00002746 File Offset: 0x00000946
	public yWCnZnneuZkKUzDUjsHQjFsWrlWo()
	{
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x00008F01 File Offset: 0x00007101
	internal yWCnZnneuZkKUzDUjsHQjFsWrlWo(ref wYZNdpyFQowFShOlxivBQRDzAdbC A_1, string A_2, IntPtr A_3)
	{
		this.kJWCGRzaWUSLdZpYdnWkykyqmnRj = A_2;
		this.HLiXAwJEIBYOGPMBpGibhSBXbvLuA = A_3;
		this.teyBQKuyxvhgrLRLyowVylsUQcVx = A_1.OZZapMhlhfJRtEcokvdNbCQiScWH;
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00008F23 File Offset: 0x00007123
	// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00008F2B File Offset: 0x0000712B
	public string kJWCGRzaWUSLdZpYdnWkykyqmnRj { get; set; }

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00008F34 File Offset: 0x00007134
	// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00008F3C File Offset: 0x0000713C
	public EgRWeCVasRpTcTvRwTtBvdQeSdyN teyBQKuyxvhgrLRLyowVylsUQcVx { get; set; }

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00008F45 File Offset: 0x00007145
	// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00008F4D File Offset: 0x0000714D
	public IntPtr HLiXAwJEIBYOGPMBpGibhSBXbvLuA { get; set; }

	// Token: 0x06000AED RID: 2797 RVA: 0x0002D10C File Offset: 0x0002B30C
	internal static yWCnZnneuZkKUzDUjsHQjFsWrlWo BWQFTNAVzjjMunTfnVkBToEdlNLe(ref wYZNdpyFQowFShOlxivBQRDzAdbC A_0, string A_1, IntPtr A_2)
	{
		yWCnZnneuZkKUzDUjsHQjFsWrlWo yWCnZnneuZkKUzDUjsHQjFsWrlWo;
		switch (A_0.OZZapMhlhfJRtEcokvdNbCQiScWH)
		{
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.Mouse:
			yWCnZnneuZkKUzDUjsHQjFsWrlWo = new eTEwlcFcVTBqTnbpadvwYwiUNIHL(ref A_0, A_1, A_2);
			break;
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.Keyboard:
			yWCnZnneuZkKUzDUjsHQjFsWrlWo = new iQZSTSHIPlZnIRjggATQXJZSdDTh(ref A_0, A_1, A_2);
			break;
		case EgRWeCVasRpTcTvRwTtBvdQeSdyN.HumanInputDevice:
			yWCnZnneuZkKUzDUjsHQjFsWrlWo = new iDYBBIsDfbAtJFfdXMvqXKlqBRL(ref A_0, A_1, A_2);
			break;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unsupported Device Type [{0}]", new object[] { (int)A_0.OZZapMhlhfJRtEcokvdNbCQiScWH }));
		}
		return yWCnZnneuZkKUzDUjsHQjFsWrlWo;
	}

	// Token: 0x0400095A RID: 2394
	[CompilerGenerated]
	private string aIzGlDiwbUYTPuJZxmVGGzsMEBlCb;

	// Token: 0x0400095B RID: 2395
	[CompilerGenerated]
	private EgRWeCVasRpTcTvRwTtBvdQeSdyN SvrfRdGvoNoyRKcyeynqizjpgMOEA;

	// Token: 0x0400095C RID: 2396
	[CompilerGenerated]
	private IntPtr SUpiAFTOMlhAGLaewEPnBbEPDdWE;
}

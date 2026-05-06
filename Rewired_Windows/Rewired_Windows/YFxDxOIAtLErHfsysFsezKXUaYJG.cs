using System;
using System.Runtime.CompilerServices;

// Token: 0x0200023F RID: 575
internal class YFxDxOIAtLErHfsysFsezKXUaYJG
{
	// Token: 0x06000EEF RID: 3823 RVA: 0x0000AD0C File Offset: 0x00008F0C
	public YFxDxOIAtLErHfsysFsezKXUaYJG(YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL A_1)
	{
		this.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc = new byte[0];
		this.KkvpeszaXHjVVcoRvagioqfXAWtcA = A_1;
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0000AD27 File Offset: 0x00008F27
	public YFxDxOIAtLErHfsysFsezKXUaYJG(byte[] A_1, YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL A_2)
	{
		this.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc = A_1;
		this.KkvpeszaXHjVVcoRvagioqfXAWtcA = A_2;
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x0000AD3D File Offset: 0x00008F3D
	public YFxDxOIAtLErHfsysFsezKXUaYJG(int A_1)
	{
		this.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc = new byte[A_1];
		this.KkvpeszaXHjVVcoRvagioqfXAWtcA = YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL.NoDataRead;
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x0000AD58 File Offset: 0x00008F58
	// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x0000AD60 File Offset: 0x00008F60
	public byte[] dyfCdAdbYtcGeaFcbLaQEGUlFWbKc { get; private set; }

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0000AD69 File Offset: 0x00008F69
	// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x0000AD71 File Offset: 0x00008F71
	public YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL KkvpeszaXHjVVcoRvagioqfXAWtcA { get; private set; }

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0000AD7A File Offset: 0x00008F7A
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(byte[] A_1, YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL A_2)
	{
		this.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc = A_1;
		this.KkvpeszaXHjVVcoRvagioqfXAWtcA = A_2;
	}

	// Token: 0x04002A16 RID: 10774
	[CompilerGenerated]
	private byte[] gcLsqwwvsJiUBHeUkdNurixNuBph;

	// Token: 0x04002A17 RID: 10775
	[CompilerGenerated]
	private YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL CGhWXJyLMeWjaFTlXKlFHPrZiorv;

	// Token: 0x02000240 RID: 576
	public enum eNCANDPwWPFAMPQCONvytyfgtILL
	{
		// Token: 0x04002A19 RID: 10777
		Success,
		// Token: 0x04002A1A RID: 10778
		WaitTimedOut,
		// Token: 0x04002A1B RID: 10779
		WaitFail,
		// Token: 0x04002A1C RID: 10780
		NoDataRead,
		// Token: 0x04002A1D RID: 10781
		ReadError,
		// Token: 0x04002A1E RID: 10782
		NotConnected,
		// Token: 0x04002A1F RID: 10783
		WaitIOCompletion,
		// Token: 0x04002A20 RID: 10784
		WaitAbandoned
	}
}

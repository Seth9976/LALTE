using System;
using System.Runtime.CompilerServices;

// Token: 0x0200024D RID: 589
internal class bjvgsJjFKKGYwgHQbVmTrWWdncZNA
{
	// Token: 0x06000F46 RID: 3910 RVA: 0x0000AF56 File Offset: 0x00009156
	public bjvgsJjFKKGYwgHQbVmTrWWdncZNA(int A_1)
	{
		Array.Resize<byte>(ref this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, A_1 - 1);
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x0003668C File Offset: 0x0003488C
	public bjvgsJjFKKGYwgHQbVmTrWWdncZNA(int A_1, YFxDxOIAtLErHfsysFsezKXUaYJG A_2)
	{
		this.bbAGCpiWUqkpplauAnyKeaeNMapn = A_2.KkvpeszaXHjVVcoRvagioqfXAWtcA;
		Array.Resize<byte>(ref this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, A_1 - 1);
		if (A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc != null)
		{
			if (A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.Length == 0)
			{
				this.ysQvqktCbZFEhgQigEusLYYhpLniA = false;
				return;
			}
			this.cNgbwauyaTVXdKnMytPAjydMJspA = A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc[0];
			this.ysQvqktCbZFEhgQigEusLYYhpLniA = true;
			if (A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.Length > 1)
			{
				int num = A_1 - 1;
				if (A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.Length < A_1 - 1)
				{
					num = A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc.Length;
				}
				Array.Copy(A_2.dyfCdAdbYtcGeaFcbLaQEGUlFWbKc, 1, this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, 0, num);
				return;
			}
		}
		else
		{
			this.ysQvqktCbZFEhgQigEusLYYhpLniA = false;
		}
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06000F48 RID: 3912 RVA: 0x0000AF78 File Offset: 0x00009178
	// (set) Token: 0x06000F49 RID: 3913 RVA: 0x0000AF80 File Offset: 0x00009180
	public bool ysQvqktCbZFEhgQigEusLYYhpLniA { get; private set; }

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0000AF89 File Offset: 0x00009189
	public YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL MZoaVNFiGFCFoBKXcPUReDIgbifMC
	{
		get
		{
			return this.bbAGCpiWUqkpplauAnyKeaeNMapn;
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0000AF91 File Offset: 0x00009191
	// (set) Token: 0x06000F4C RID: 3916 RVA: 0x0000AF99 File Offset: 0x00009199
	public byte lcwNaCwgdSehbiqdTLXdBIJTRQUuA
	{
		get
		{
			return this.cNgbwauyaTVXdKnMytPAjydMJspA;
		}
		set
		{
			this.cNgbwauyaTVXdKnMytPAjydMJspA = value;
			this.ysQvqktCbZFEhgQigEusLYYhpLniA = true;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0000AFA9 File Offset: 0x000091A9
	// (set) Token: 0x06000F4E RID: 3918 RVA: 0x0000AFB1 File Offset: 0x000091B1
	public byte[] dyfCdAdbYtcGeaFcbLaQEGUlFWbKc
	{
		get
		{
			return this.kKOzBlhpHSbnUKTezkZuSfVatBIFA;
		}
		set
		{
			this.kKOzBlhpHSbnUKTezkZuSfVatBIFA = value;
			this.ysQvqktCbZFEhgQigEusLYYhpLniA = true;
		}
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00036734 File Offset: 0x00034934
	public byte[] LsvgBIshqEbbLBHEQEuJhRyXpzDV()
	{
		byte[] array = null;
		Array.Resize<byte>(ref array, this.kKOzBlhpHSbnUKTezkZuSfVatBIFA.Length + 1);
		array[0] = this.cNgbwauyaTVXdKnMytPAjydMJspA;
		Array.Copy(this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, 0, array, 1, this.kKOzBlhpHSbnUKTezkZuSfVatBIFA.Length);
		return array;
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x00036774 File Offset: 0x00034974
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(byte[] A_1, YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL A_2)
	{
		if (A_1 != null && A_1.Length != 0)
		{
			if (this.kKOzBlhpHSbnUKTezkZuSfVatBIFA.Length != A_1.Length - 1)
			{
				Array.Resize<byte>(ref this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, A_1.Length - 1);
			}
			Array.Copy(A_1, 1, this.kKOzBlhpHSbnUKTezkZuSfVatBIFA, 0, A_1.Length - 1);
		}
		else
		{
			this.cNgbwauyaTVXdKnMytPAjydMJspA = 0;
			if (this.kKOzBlhpHSbnUKTezkZuSfVatBIFA == null || this.kKOzBlhpHSbnUKTezkZuSfVatBIFA.Length != 0)
			{
				this.kKOzBlhpHSbnUKTezkZuSfVatBIFA = new byte[0];
			}
		}
		this.bbAGCpiWUqkpplauAnyKeaeNMapn = A_2;
		this.ysQvqktCbZFEhgQigEusLYYhpLniA = true;
	}

	// Token: 0x04002A48 RID: 10824
	private byte cNgbwauyaTVXdKnMytPAjydMJspA;

	// Token: 0x04002A49 RID: 10825
	private byte[] kKOzBlhpHSbnUKTezkZuSfVatBIFA = new byte[0];

	// Token: 0x04002A4A RID: 10826
	private YFxDxOIAtLErHfsysFsezKXUaYJG.eNCANDPwWPFAMPQCONvytyfgtILL bbAGCpiWUqkpplauAnyKeaeNMapn;

	// Token: 0x04002A4B RID: 10827
	[CompilerGenerated]
	private bool MbWewlWhAesqFeiXFVZLbxaOfLFv;
}

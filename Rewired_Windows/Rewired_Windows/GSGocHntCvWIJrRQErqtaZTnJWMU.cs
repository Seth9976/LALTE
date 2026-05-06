using System;
using Rewired.Utils.Classes.Data;

// Token: 0x0200028D RID: 653
internal class GSGocHntCvWIJrRQErqtaZTnJWMU : naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x06001397 RID: 5015 RVA: 0x00037FA4 File Offset: 0x000361A4
	public GSGocHntCvWIJrRQErqtaZTnJWMU(byte A_1, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_2, bool A_3, int A_4)
		: base(A_1, A_2)
	{
		this.osedrMUgTanBXqpvWvEpihoGGjRbA = ((A_2.bitSize > 0) ? ((A_2.bitSize + 8 - 1) / 8) : 0);
		this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA = A_2.dataIndex;
		this.KFfTrIgpYCdNVjgcpOSDWSiYkxDL = A_3;
		this.OvnHSaVTpDlsNcMOESyCeyjjciuG = A_2.logicalMin;
		this.zrpZUeFVhPnALNqLEPHyjeGFziVT = A_2.logicalMax;
		this.mdOxvxnkIpigrVLLwkOcnojJyVPe = A_4;
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x0003800C File Offset: 0x0003620C
	public override void CwNzGKiwukgOrPrCcBDTwrHkfBDu(NativeBuffer A_1, double A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_1[0] != this.nXynQIDCaHMmMEWiqJMjoCjZMPug)
		{
			return;
		}
		this.fxiNCQSNLTvMXAnhHpTPzBbybAUu = A_2;
		int num = 0;
		if (this.osedrMUgTanBXqpvWvEpihoGGjRbA > 1)
		{
			for (int i = 0; i < this.osedrMUgTanBXqpvWvEpihoGGjRbA; i++)
			{
				num |= (int)A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA + i] << 8 * i;
			}
		}
		else
		{
			num = (int)A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA];
		}
		this.fMhqucJRJNsUdAJvmXXypyMclolM = num;
	}

	// Token: 0x04002C5C RID: 11356
	public int fMhqucJRJNsUdAJvmXXypyMclolM;

	// Token: 0x04002C5D RID: 11357
	public double fxiNCQSNLTvMXAnhHpTPzBbybAUu;

	// Token: 0x04002C5E RID: 11358
	public readonly int osedrMUgTanBXqpvWvEpihoGGjRbA;

	// Token: 0x04002C5F RID: 11359
	public readonly int gAKLmsWgkGjvdaPIOHxyQFBtqjUfA;

	// Token: 0x04002C60 RID: 11360
	public readonly bool KFfTrIgpYCdNVjgcpOSDWSiYkxDL;

	// Token: 0x04002C61 RID: 11361
	public readonly int OvnHSaVTpDlsNcMOESyCeyjjciuG;

	// Token: 0x04002C62 RID: 11362
	public readonly int zrpZUeFVhPnALNqLEPHyjeGFziVT;

	// Token: 0x04002C63 RID: 11363
	public readonly int mdOxvxnkIpigrVLLwkOcnojJyVPe;
}

using System;
using Rewired.Utils.Classes.Data;

// Token: 0x0200029E RID: 670
internal class uYXDnmNSNLBSiGNDzXYWOdrfiRUlA : naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x060013CB RID: 5067 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
	public uYXDnmNSNLBSiGNDzXYWOdrfiRUlA(byte A_1, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_2, uYXDnmNSNLBSiGNDzXYWOdrfiRUlA.mHqrpFphirgYZZSafmLNiaxjHXPK A_3)
		: base(A_1, A_2)
	{
		this.OWyubdwLoLEDCalBKCBRiCHrKMjHb = A_3;
		this.osedrMUgTanBXqpvWvEpihoGGjRbA = ((A_2.bitSize > 0) ? ((A_2.bitSize + 8 - 1) / 8) : 0);
		this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA = A_2.dataIndex;
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x0000CAFF File Offset: 0x0000ACFF
	public uYXDnmNSNLBSiGNDzXYWOdrfiRUlA(byte A_1, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_2, Func<int, int> A_3)
		: this(A_1, A_2, uYXDnmNSNLBSiGNDzXYWOdrfiRUlA.mHqrpFphirgYZZSafmLNiaxjHXPK.Custom)
	{
		this.OUBnwJWIPAHjUKGidDzUhofFmHkA = A_3;
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x00038698 File Offset: 0x00036898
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
		if (this.osedrMUgTanBXqpvWvEpihoGGjRbA == 1)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = (int)A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA];
		}
		else
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = 0;
			for (int i = 0; i < this.osedrMUgTanBXqpvWvEpihoGGjRbA; i++)
			{
				this.fMhqucJRJNsUdAJvmXXypyMclolM |= (int)A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA + i] << 8 * i;
			}
		}
		if (this.OWyubdwLoLEDCalBKCBRiCHrKMjHb == uYXDnmNSNLBSiGNDzXYWOdrfiRUlA.mHqrpFphirgYZZSafmLNiaxjHXPK.Custom && this.OUBnwJWIPAHjUKGidDzUhofFmHkA != null)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM = this.OUBnwJWIPAHjUKGidDzUhofFmHkA.Invoke(this.fMhqucJRJNsUdAJvmXXypyMclolM);
		}
	}

	// Token: 0x04002CA0 RID: 11424
	public int fMhqucJRJNsUdAJvmXXypyMclolM;

	// Token: 0x04002CA1 RID: 11425
	public double fxiNCQSNLTvMXAnhHpTPzBbybAUu;

	// Token: 0x04002CA2 RID: 11426
	public readonly int osedrMUgTanBXqpvWvEpihoGGjRbA;

	// Token: 0x04002CA3 RID: 11427
	public readonly int gAKLmsWgkGjvdaPIOHxyQFBtqjUfA;

	// Token: 0x04002CA4 RID: 11428
	public readonly uYXDnmNSNLBSiGNDzXYWOdrfiRUlA.mHqrpFphirgYZZSafmLNiaxjHXPK OWyubdwLoLEDCalBKCBRiCHrKMjHb;

	// Token: 0x04002CA5 RID: 11429
	private Func<int, int> OUBnwJWIPAHjUKGidDzUhofFmHkA;

	// Token: 0x0200029F RID: 671
	public enum mHqrpFphirgYZZSafmLNiaxjHXPK
	{
		// Token: 0x04002CA7 RID: 11431
		Default,
		// Token: 0x04002CA8 RID: 11432
		Custom
	}
}

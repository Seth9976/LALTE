using System;
using Rewired.Utils.Classes.Data;

// Token: 0x0200028C RID: 652
internal class XcjBQwIlyPTuQIOPZtvlAYXewrobA : naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x06001394 RID: 5012 RVA: 0x00037E98 File Offset: 0x00036098
	public XcjBQwIlyPTuQIOPZtvlAYXewrobA(byte A_1, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_2, int A_3, Action<byte[], float[]> A_4)
		: base(A_1, A_2)
	{
		this.bRrzkwUKhXhamKOpqvXgwFHbhymT = A_3;
		this.OUBnwJWIPAHjUKGidDzUhofFmHkA = A_4;
		this.osedrMUgTanBXqpvWvEpihoGGjRbA = ((A_2.bitSize > 0) ? ((A_2.bitSize + 8 - 1) / 8) : 0);
		this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA = A_2.dataIndex;
		this.haAfRbDTVOroiiLICqIwfeqrzgbuA = new byte[this.osedrMUgTanBXqpvWvEpihoGGjRbA];
		this.fMhqucJRJNsUdAJvmXXypyMclolM = new float[A_3];
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x00037F04 File Offset: 0x00036104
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
		for (int i = 0; i < this.osedrMUgTanBXqpvWvEpihoGGjRbA; i++)
		{
			this.haAfRbDTVOroiiLICqIwfeqrzgbuA[i] = A_1[this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA + i];
		}
		if (this.OUBnwJWIPAHjUKGidDzUhofFmHkA != null)
		{
			this.OUBnwJWIPAHjUKGidDzUhofFmHkA.Invoke(this.haAfRbDTVOroiiLICqIwfeqrzgbuA, this.fMhqucJRJNsUdAJvmXXypyMclolM);
		}
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x00037F74 File Offset: 0x00036174
	public void nIPQuabhBrDrEpulmatYBxYMSVHjA(float[] A_1, double A_2)
	{
		this.fxiNCQSNLTvMXAnhHpTPzBbybAUu = A_2;
		for (int i = 0; i < this.bRrzkwUKhXhamKOpqvXgwFHbhymT; i++)
		{
			this.fMhqucJRJNsUdAJvmXXypyMclolM[i] = A_1[i];
		}
	}

	// Token: 0x04002C55 RID: 11349
	public readonly float[] fMhqucJRJNsUdAJvmXXypyMclolM;

	// Token: 0x04002C56 RID: 11350
	public double fxiNCQSNLTvMXAnhHpTPzBbybAUu;

	// Token: 0x04002C57 RID: 11351
	public readonly int bRrzkwUKhXhamKOpqvXgwFHbhymT;

	// Token: 0x04002C58 RID: 11352
	private readonly byte[] haAfRbDTVOroiiLICqIwfeqrzgbuA;

	// Token: 0x04002C59 RID: 11353
	private readonly int osedrMUgTanBXqpvWvEpihoGGjRbA;

	// Token: 0x04002C5A RID: 11354
	private readonly int gAKLmsWgkGjvdaPIOHxyQFBtqjUfA;

	// Token: 0x04002C5B RID: 11355
	private readonly Action<byte[], float[]> OUBnwJWIPAHjUKGidDzUhofFmHkA;
}

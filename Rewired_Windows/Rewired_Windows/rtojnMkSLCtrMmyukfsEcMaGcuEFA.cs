using System;
using Rewired.Utils;

// Token: 0x0200009F RID: 159
internal class rtojnMkSLCtrMmyukfsEcMaGcuEFA : LSTFOODVySWEExJlGvhFpUjwDpdA
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001F56C File Offset: 0x0001D76C
	public int YrgAYpAZDOaABbrREYaBPPjtMBtBA
	{
		get
		{
			if ((ulong)this.fMhqucJRJNsUdAJvmXXypyMclolM < (ulong)((long)this.eaxFXRfqkdTNbzWpgixfuzDYUnDr) || (ulong)this.fMhqucJRJNsUdAJvmXXypyMclolM > (ulong)((long)this.VxZbiKkJPElQhAzUErrYHRKeKrgdB))
			{
				return -1;
			}
			int num = (int)(((ulong)this.fMhqucJRJNsUdAJvmXXypyMclolM - (ulong)((long)this.eaxFXRfqkdTNbzWpgixfuzDYUnDr)) / (ulong)((long)this.YdxmneafYzMDxYabWYHpeNKoZuqF) * 4500UL);
			if (num >= 36000)
			{
				num = 0;
			}
			return num;
		}
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x0001F5C8 File Offset: 0x0001D7C8
	public rtojnMkSLCtrMmyukfsEcMaGcuEFA(byte A_1, ushort A_2, ushort A_3, int A_4, int A_5, int A_6, int A_7, int A_8, int A_9, uint A_10, uint A_11, int A_12)
		: base(A_1, A_2, A_3, A_4, A_5)
	{
		this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = A_6;
		this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = A_7;
		this.eTtDXXKXOdSNNHPoBCivJVbdhRYcb = A_10;
		this.CRieFhLximChVOYQgNsoyLZnvaAR = A_11;
		this.TkLNsEzTCTMTJBNgRrQaLgwRGJmu = A_12;
		this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = A_6 - 1;
		if (this.vBJgFvsGjyxcoZSoJBTmRLjmZRir < 0)
		{
			this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = A_7 + 1;
		}
		this.HByWzYOaQdIccRjwcUHTJoQXcSuBA = -1;
		int num = A_7 - A_6 + 1;
		this.YdxmneafYzMDxYabWYHpeNKoZuqF = MathTools.Clamp(num / 8, 1, int.MaxValue);
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x00005345 File Offset: 0x00003545
	public override void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		this.fMhqucJRJNsUdAJvmXXypyMclolM = (uint)this.vBJgFvsGjyxcoZSoJBTmRLjmZRir;
	}

	// Token: 0x040006D5 RID: 1749
	public readonly int eaxFXRfqkdTNbzWpgixfuzDYUnDr;

	// Token: 0x040006D6 RID: 1750
	public readonly int VxZbiKkJPElQhAzUErrYHRKeKrgdB;

	// Token: 0x040006D7 RID: 1751
	public readonly int vBJgFvsGjyxcoZSoJBTmRLjmZRir;

	// Token: 0x040006D8 RID: 1752
	public readonly int DAVsnLWbiyXbHcJrCNdzPWEpuyfu;

	// Token: 0x040006D9 RID: 1753
	public readonly int WgQrnUsPxjtFSgnDMPQOYRtTLQJX;

	// Token: 0x040006DA RID: 1754
	public readonly int HByWzYOaQdIccRjwcUHTJoQXcSuBA;

	// Token: 0x040006DB RID: 1755
	public readonly uint eTtDXXKXOdSNNHPoBCivJVbdhRYcb;

	// Token: 0x040006DC RID: 1756
	public readonly uint CRieFhLximChVOYQgNsoyLZnvaAR;

	// Token: 0x040006DD RID: 1757
	public readonly int TkLNsEzTCTMTJBNgRrQaLgwRGJmu;

	// Token: 0x040006DE RID: 1758
	private readonly int YdxmneafYzMDxYabWYHpeNKoZuqF;

	// Token: 0x040006DF RID: 1759
	public uint fMhqucJRJNsUdAJvmXXypyMclolM;
}

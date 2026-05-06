using System;
using Rewired.Utils;

// Token: 0x0200009D RID: 157
internal class sxbfoaCjBEMXLuETApuzqSftzNNcA : LSTFOODVySWEExJlGvhFpUjwDpdA
{
	// Token: 0x170000DF RID: 223
	// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
	public virtual int YrgAYpAZDOaABbrREYaBPPjtMBtBA
	{
		get
		{
			int num = (int)this.fMhqucJRJNsUdAJvmXXypyMclolM;
			if (this.PFlGofCUpLONEryDzZTPIvfFVdYv && this.ONAbFDhyPcXEphTngJsYylcVQyadb && num > this.rOYgoQatBGkTVkijhZRsFNpzLIJvA)
			{
				num += this.SQPxIjlDFofOBJmFOJhTRzNnnfsw;
			}
			if (num == this.vBJgFvsGjyxcoZSoJBTmRLjmZRir)
			{
				return this.HByWzYOaQdIccRjwcUHTJoQXcSuBA;
			}
			return (int)sxbfoaCjBEMXLuETApuzqSftzNNcA.zJpjOSRFkZpWbatQUHWlcLuzzWuE((float)num, (float)this.eaxFXRfqkdTNbzWpgixfuzDYUnDr, (float)this.VxZbiKkJPElQhAzUErrYHRKeKrgdB, (float)this.DAVsnLWbiyXbHcJrCNdzPWEpuyfu, (float)this.WgQrnUsPxjtFSgnDMPQOYRtTLQJX);
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x0001F30C File Offset: 0x0001D50C
	public sxbfoaCjBEMXLuETApuzqSftzNNcA(byte A_1, ushort A_2, ushort A_3, int A_4, int A_5, int A_6, int A_7, int A_8, int A_9, uint A_10, uint A_11, int A_12, bool A_13)
		: base(A_1, A_2, A_3, A_4, A_5)
	{
		this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = A_6;
		this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = A_7;
		this.eTtDXXKXOdSNNHPoBCivJVbdhRYcb = A_10;
		this.vmPRJbcdImoMGOxivfAzUDQNJjsN = A_11;
		this.TkLNsEzTCTMTJBNgRrQaLgwRGJmu = A_12;
		this.PFlGofCUpLONEryDzZTPIvfFVdYv = A_6 < 0 || A_7 < 0;
		if (A_6 > A_7 || A_7 - A_6 < 2)
		{
			if (A_6 == 0 && A_7 < 0 && A_8 == 0 && A_9 < 0)
			{
				this.PFlGofCUpLONEryDzZTPIvfFVdYv = false;
			}
			if (A_5 > 1 && A_5 < 32)
			{
				int num = 1 << A_5;
				if (this.PFlGofCUpLONEryDzZTPIvfFVdYv)
				{
					this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = 0;
					this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = num * -1;
					this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = num - 1;
				}
				else
				{
					this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = num >> 1;
					this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = 0;
					this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = num - 1;
				}
			}
			else if (this.PFlGofCUpLONEryDzZTPIvfFVdYv)
			{
				this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = 0;
				this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = -32768;
				this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = 32767;
			}
			else
			{
				this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = 32768;
				this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = 0;
				this.VxZbiKkJPElQhAzUErrYHRKeKrgdB = 65535;
			}
		}
		else
		{
			this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = (this.VxZbiKkJPElQhAzUErrYHRKeKrgdB - this.eaxFXRfqkdTNbzWpgixfuzDYUnDr) / 2;
		}
		this.HByWzYOaQdIccRjwcUHTJoQXcSuBA = 0;
		this.DAVsnLWbiyXbHcJrCNdzPWEpuyfu = -65535;
		this.WgQrnUsPxjtFSgnDMPQOYRtTLQJX = 65535;
		if (this.PFlGofCUpLONEryDzZTPIvfFVdYv)
		{
			this.RPvjuidUnqCWmLdYiuGkNoyBxJOs();
			this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = A_7 + 1 + A_6;
		}
		if (A_13)
		{
			this.eaxFXRfqkdTNbzWpgixfuzDYUnDr = 0;
			this.vBJgFvsGjyxcoZSoJBTmRLjmZRir = 0;
			this.DAVsnLWbiyXbHcJrCNdzPWEpuyfu = 0;
		}
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0000532F File Offset: 0x0000352F
	public override void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		this.fMhqucJRJNsUdAJvmXXypyMclolM = (uint)this.vBJgFvsGjyxcoZSoJBTmRLjmZRir;
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x0001F490 File Offset: 0x0001D690
	private static float zJpjOSRFkZpWbatQUHWlcLuzzWuE(float A_0, float A_1, float A_2, float A_3, float A_4)
	{
		float num = A_2 - A_1;
		float num2;
		if (MathTools.Approximately(num, 0f))
		{
			num2 = A_3;
		}
		else
		{
			float num3 = A_4 - A_3;
			num2 = (A_0 - A_1) * num3 / num + A_3;
		}
		return num2;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
	private static int zJpjOSRFkZpWbatQUHWlcLuzzWuE(int A_0, int A_1, int A_2, int A_3, int A_4)
	{
		int num = A_2 - A_1;
		long num2;
		if (num == 0)
		{
			num2 = (long)A_3;
		}
		else
		{
			int num3 = A_4 - A_3;
			num2 = (long)(A_0 - A_1) * (long)num3 / (long)num + (long)A_3;
		}
		return (int)num2;
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x0001F4F4 File Offset: 0x0001D6F4
	private void RPvjuidUnqCWmLdYiuGkNoyBxJOs()
	{
		if (this.MzJWidnoTIfpJaAvWRxlptInstrBA <= 0 || this.MzJWidnoTIfpJaAvWRxlptInstrBA >= 32)
		{
			return;
		}
		int num = 1 << this.MzJWidnoTIfpJaAvWRxlptInstrBA;
		int num2 = num >> 1;
		this.rOYgoQatBGkTVkijhZRsFNpzLIJvA = num2 - 1;
		this.SQPxIjlDFofOBJmFOJhTRzNnnfsw = num * -1;
		this.ONAbFDhyPcXEphTngJsYylcVQyadb = true;
	}

	// Token: 0x040006C7 RID: 1735
	public readonly bool PFlGofCUpLONEryDzZTPIvfFVdYv;

	// Token: 0x040006C8 RID: 1736
	private int rOYgoQatBGkTVkijhZRsFNpzLIJvA;

	// Token: 0x040006C9 RID: 1737
	private int SQPxIjlDFofOBJmFOJhTRzNnnfsw;

	// Token: 0x040006CA RID: 1738
	private bool ONAbFDhyPcXEphTngJsYylcVQyadb;

	// Token: 0x040006CB RID: 1739
	public readonly int eaxFXRfqkdTNbzWpgixfuzDYUnDr;

	// Token: 0x040006CC RID: 1740
	public readonly int VxZbiKkJPElQhAzUErrYHRKeKrgdB;

	// Token: 0x040006CD RID: 1741
	public readonly int vBJgFvsGjyxcoZSoJBTmRLjmZRir;

	// Token: 0x040006CE RID: 1742
	public readonly int DAVsnLWbiyXbHcJrCNdzPWEpuyfu;

	// Token: 0x040006CF RID: 1743
	public readonly int WgQrnUsPxjtFSgnDMPQOYRtTLQJX;

	// Token: 0x040006D0 RID: 1744
	public readonly int HByWzYOaQdIccRjwcUHTJoQXcSuBA;

	// Token: 0x040006D1 RID: 1745
	public readonly uint eTtDXXKXOdSNNHPoBCivJVbdhRYcb;

	// Token: 0x040006D2 RID: 1746
	public readonly uint vmPRJbcdImoMGOxivfAzUDQNJjsN;

	// Token: 0x040006D3 RID: 1747
	public readonly int TkLNsEzTCTMTJBNgRrQaLgwRGJmu;

	// Token: 0x040006D4 RID: 1748
	public uint fMhqucJRJNsUdAJvmXXypyMclolM;
}

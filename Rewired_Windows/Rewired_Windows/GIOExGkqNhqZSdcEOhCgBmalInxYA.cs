using System;

// Token: 0x020000F5 RID: 245
internal static class GIOExGkqNhqZSdcEOhCgBmalInxYA
{
	// Token: 0x060008A6 RID: 2214 RVA: 0x0002A1BC File Offset: 0x000283BC
	public unsafe static bool qKpRzgLaMJdgsiEoYlQejUjvLhUAb(float A_0, float A_1)
	{
		if (GIOExGkqNhqZSdcEOhCgBmalInxYA.EXcNhaHNQogkrDwzjojCFopFtDPdA(A_0 - A_1))
		{
			return true;
		}
		int num = *(int*)(&A_0);
		int num2 = *(int*)(&A_1);
		return num < 0 == num2 < 0 && Math.Abs(num - num2) <= 4;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x000074F5 File Offset: 0x000056F5
	public static bool EXcNhaHNQogkrDwzjojCFopFtDPdA(float A_0)
	{
		return Math.Abs(A_0) < 1E-06f;
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00007504 File Offset: 0x00005704
	public static bool KUBMgNWWLpjGEbnkAcciKzsYgZQhA(float A_0)
	{
		return GIOExGkqNhqZSdcEOhCgBmalInxYA.EXcNhaHNQogkrDwzjojCFopFtDPdA(A_0 - 1f);
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x0002A1FC File Offset: 0x000283FC
	public static bool wNFAGrHWMebhiAELMtZfYTWYbQVe(float A_0, float A_1, float A_2)
	{
		float num = A_0 - A_1;
		return -A_2 <= num && num <= A_2;
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x00007512 File Offset: 0x00005712
	public static float HCCqfjNcfqztgwaEeRBUFBWnhhgl(float A_0)
	{
		return A_0 * 360f;
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x0000751B File Offset: 0x0000571B
	public static float tNxoXMDDuSLocmANVmuOjgnRcrdO(float A_0)
	{
		return A_0 * 6.2831855f;
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x00007524 File Offset: 0x00005724
	public static float EEgebfFpNXgkrkOKvEErZrahESvfA(float A_0)
	{
		return A_0 * 400f;
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0000752D File Offset: 0x0000572D
	public static float tbQcKeKnPzAEuvMcnWbQdzDkldfPA(float A_0)
	{
		return A_0 / 360f;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x00007536 File Offset: 0x00005736
	public static float IVtlLSFMUaIOBYuyUJDJFuoDqtnB(float A_0)
	{
		return A_0 * 0.017453292f;
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0000753F File Offset: 0x0000573F
	public static float WxMlxoOWgmMVfwCOnciUqxYDnxci(float A_0)
	{
		return A_0 / 6.2831855f;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00007548 File Offset: 0x00005748
	public static float FhWGdNGiLthKawQgJCoDZkBCatknA(float A_0)
	{
		return A_0 * 63.661976f;
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00007551 File Offset: 0x00005751
	public static float xFTbRlQKUexmtcZmNLwfzQLEIzjG(float A_0)
	{
		return A_0 / 400f;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0000755A File Offset: 0x0000575A
	public static float QSGhJfVbVRfnYlVkQvcHSnPfVOVq(float A_0)
	{
		return A_0 * 0.9f;
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x00007563 File Offset: 0x00005763
	public static float ZpXBfvFZIMRdeGUUmVMYffzxHwWWA(float A_0)
	{
		return A_0 * 0.015707964f;
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0000756C File Offset: 0x0000576C
	public static float EKrekbPVGqFTgKaJFSPFiJsyRvNUA(float A_0)
	{
		return A_0 * 57.295776f;
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x00007575 File Offset: 0x00005775
	public static float pjuTfFOURnhnTDVlDebfhYBQODHt(float A_0, float A_1, float A_2)
	{
		if (A_0 < A_1)
		{
			return A_1;
		}
		if (A_0 <= A_2)
		{
			return A_0;
		}
		return A_2;
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x00007575 File Offset: 0x00005775
	public static int pjuTfFOURnhnTDVlDebfhYBQODHt(int A_0, int A_1, int A_2)
	{
		if (A_0 < A_1)
		{
			return A_1;
		}
		if (A_0 <= A_2)
		{
			return A_0;
		}
		return A_2;
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x00007584 File Offset: 0x00005784
	public static double dOanLGaLBMiozsVHeTQuBecFxfin(double A_0, double A_1, double A_2)
	{
		return (1.0 - A_2) * A_0 + A_2 * A_1;
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x00007597 File Offset: 0x00005797
	public static float dOanLGaLBMiozsVHeTQuBecFxfin(float A_0, float A_1, float A_2)
	{
		return (1f - A_2) * A_0 + A_2 * A_1;
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x000075A6 File Offset: 0x000057A6
	public static byte dOanLGaLBMiozsVHeTQuBecFxfin(byte A_0, byte A_1, float A_2)
	{
		return (byte)GIOExGkqNhqZSdcEOhCgBmalInxYA.dOanLGaLBMiozsVHeTQuBecFxfin((float)A_0, (float)A_1, A_2);
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x000075B3 File Offset: 0x000057B3
	public static float nTzMFxCMMhTEmSfsCVbdyebpKwAK(float A_0)
	{
		if (A_0 <= 0f)
		{
			return 0f;
		}
		if (A_0 < 1f)
		{
			return A_0 * A_0 * (3f - 2f * A_0);
		}
		return 1f;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x000075E2 File Offset: 0x000057E2
	public static float AYySusUGdUkAqDdHieGrfEyvdQdqA(float A_0)
	{
		if (A_0 <= 0f)
		{
			return 0f;
		}
		if (A_0 < 1f)
		{
			return A_0 * A_0 * A_0 * (A_0 * (A_0 * 6f - 15f) + 10f);
		}
		return 1f;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0000761B File Offset: 0x0000581B
	public static float xPqBYqeKTzxzdIeMsVZyxUfWtZoP(float A_0, float A_1)
	{
		if (A_1 == 0f)
		{
			return A_0;
		}
		return A_0 % A_1;
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0000762A File Offset: 0x0000582A
	public static float UedHdqVYpBvgzEgcVMqWFAIulBpy(float A_0)
	{
		return GIOExGkqNhqZSdcEOhCgBmalInxYA.xPqBYqeKTzxzdIeMsVZyxUfWtZoP(A_0, 6.2831855f);
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x0002A21C File Offset: 0x0002841C
	public static int hdUyNcfmPznIUVjfcEshDSEEutBCA(int A_0, int A_1, int A_2)
	{
		if (A_1 > A_2)
		{
			throw new ArgumentException(string.Format("min {0} should be less than or equal to max {1}", A_1, A_2), "min");
		}
		int num = A_2 - A_1 + 1;
		if (A_0 < A_1)
		{
			A_0 += num * ((A_1 - A_0) / num + 1);
		}
		return A_1 + (A_0 - A_1) % num;
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0002A26C File Offset: 0x0002846C
	public static float hdUyNcfmPznIUVjfcEshDSEEutBCA(float A_0, float A_1, float A_2)
	{
		if (GIOExGkqNhqZSdcEOhCgBmalInxYA.qKpRzgLaMJdgsiEoYlQejUjvLhUAb(A_1, A_2))
		{
			return A_1;
		}
		double num = (double)A_1;
		double num2 = (double)A_2;
		double num3 = (double)A_0;
		if (num > num2)
		{
			throw new ArgumentException(string.Format("min {0} should be less than or equal to max {1}", A_1, A_2), "min");
		}
		double num4 = num2 - num;
		return (float)(num + (num3 - num) - num4 * Math.Floor((num3 - num) / num4));
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x00007637 File Offset: 0x00005837
	public static float wNvxuxxphOPNXDqxGNSUiXefsIrO(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5, float A_6)
	{
		return (float)GIOExGkqNhqZSdcEOhCgBmalInxYA.wNvxuxxphOPNXDqxGNSUiXefsIrO((double)A_0, (double)A_1, (double)A_2, (double)A_3, (double)A_4, (double)A_5, (double)A_6);
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0002A2CC File Offset: 0x000284CC
	public static double wNvxuxxphOPNXDqxGNSUiXefsIrO(double A_0, double A_1, double A_2, double A_3, double A_4, double A_5, double A_6)
	{
		return A_0 * 2.718281828459045 - (Math.Pow(A_1 - A_3 / 2.0, 2.0) / (2.0 * Math.Pow(A_5, 2.0)) + Math.Pow(A_2 - A_4 / 2.0, 2.0) / (2.0 * Math.Pow(A_6, 2.0)));
	}

	// Token: 0x04000840 RID: 2112
	public const float pYicWxioXcPlTMPEvauJNCOjuDqgA = 1E-06f;

	// Token: 0x04000841 RID: 2113
	public const float tiXqHxrJxRQhMuKycWAfAnfQrJbu = 3.1415927f;

	// Token: 0x04000842 RID: 2114
	public const float sVEoaoRPoDPhpcQHcXbyiRmkQtTG = 6.2831855f;

	// Token: 0x04000843 RID: 2115
	public const float RKCgLzKKcETdGoBOkHmZEnUhIrNT = 1.5707964f;

	// Token: 0x04000844 RID: 2116
	public const float AYgGXREjvyQeAWmGYkjOWpGIHYun = 0.7853982f;
}

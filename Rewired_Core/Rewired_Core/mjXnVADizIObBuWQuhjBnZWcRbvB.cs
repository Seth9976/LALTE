using System;

// Token: 0x02000474 RID: 1140
internal static class mjXnVADizIObBuWQuhjBnZWcRbvB
{
	// Token: 0x06002E6F RID: 11887 RVA: 0x000B1F0C File Offset: 0x000B010C
	public static bool pDxCCiAHKDPRLsbJtBKcSijNlPmR(int A_0)
	{
		if ((A_0 & 1) != 0)
		{
			int num = (int)Math.Sqrt((double)A_0);
			for (int i = 3; i <= num; i += 2)
			{
				if (A_0 % i == 0)
				{
					return false;
				}
			}
			return true;
		}
		return A_0 == 2;
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x000B1F40 File Offset: 0x000B0140
	public static int XIiUcqEzETQViIPWobbOVmxYSFJr(int A_0)
	{
		if (A_0 < 0)
		{
			throw new ArgumentException("Arg_HTCapacityOverflow");
		}
		for (int i = 0; i < mjXnVADizIObBuWQuhjBnZWcRbvB.ovTVzHbwxUXLjNGqkZrGJaYwBNbq.Length; i++)
		{
			int num = mjXnVADizIObBuWQuhjBnZWcRbvB.ovTVzHbwxUXLjNGqkZrGJaYwBNbq[i];
			if (num >= A_0)
			{
				return num;
			}
		}
		for (int j = A_0 | 1; j < 2147483647; j += 2)
		{
			if (mjXnVADizIObBuWQuhjBnZWcRbvB.pDxCCiAHKDPRLsbJtBKcSijNlPmR(j) && (j - 1) % 101 != 0)
			{
				return j;
			}
		}
		return A_0;
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x00031A8A File Offset: 0x0002FC8A
	public static int HtjydNjwWdjotaImWrCqRnsgeGFc()
	{
		return mjXnVADizIObBuWQuhjBnZWcRbvB.ovTVzHbwxUXLjNGqkZrGJaYwBNbq[0];
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x000B1FA4 File Offset: 0x000B01A4
	public static int lmJEalJLhDlsRAHZfyVqUBDFoMjCA(int A_0)
	{
		int num = 2 * A_0;
		if (num > 2146435069 && 2146435069 > A_0)
		{
			return 2146435069;
		}
		return mjXnVADizIObBuWQuhjBnZWcRbvB.XIiUcqEzETQViIPWobbOVmxYSFJr(num);
	}

	// Token: 0x04001B67 RID: 7015
	public static readonly int[] ovTVzHbwxUXLjNGqkZrGJaYwBNbq = new int[]
	{
		3, 7, 11, 17, 23, 29, 37, 47, 59, 71,
		89, 107, 131, 163, 197, 239, 293, 353, 431, 521,
		631, 761, 919, 1103, 1327, 1597, 1931, 2333, 2801, 3371,
		4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591, 17519, 21023,
		25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363,
		156437, 187751, 225307, 270371, 324449, 389357, 467237, 560689, 672827, 807403,
		968897, 1162687, 1395263, 1674319, 2009191, 2411033, 2893249, 3471899, 4166287, 4999559,
		5999471, 7199369
	};

	// Token: 0x04001B68 RID: 7016
	public const int FPGEXcoLpKBsAhFTJcxddrFhRsjnb = 101;

	// Token: 0x04001B69 RID: 7017
	public const int zMVOcnIFpnlSgQNsSiRrytYThApL = 2146435069;
}

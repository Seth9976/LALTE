using System;

// Token: 0x02000157 RID: 343
internal struct zKkeUkaWzzdcbLwBnDguXkzKolyUA
{
	// Token: 0x06000B43 RID: 2883 RVA: 0x0002DCBC File Offset: 0x0002BEBC
	public static zKkeUkaWzzdcbLwBnDguXkzKolyUA WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		zKkeUkaWzzdcbLwBnDguXkzKolyUA zKkeUkaWzzdcbLwBnDguXkzKolyUA = default(zKkeUkaWzzdcbLwBnDguXkzKolyUA);
		if (zKkeUkaWzzdcbLwBnDguXkzKolyUA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			zKkeUkaWzzdcbLwBnDguXkzKolyUA.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToInt64(A_0, A_1);
		}
		else
		{
			zKkeUkaWzzdcbLwBnDguXkzKolyUA.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToInt32(A_0, A_1);
		}
		return zKkeUkaWzzdcbLwBnDguXkzKolyUA;
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x0000917B File Offset: 0x0000737B
	public static int WfGEyvRiPjxUePHmWkSVlGagAHSW(zKkeUkaWzzdcbLwBnDguXkzKolyUA A_0)
	{
		if (zKkeUkaWzzdcbLwBnDguXkzKolyUA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return (int)A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00009192 File Offset: 0x00007392
	public static long WfGEyvRiPjxUePHmWkSVlGagAHSW(zKkeUkaWzzdcbLwBnDguXkzKolyUA A_0)
	{
		if (zKkeUkaWzzdcbLwBnDguXkzKolyUA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return (long)A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x000091A9 File Offset: 0x000073A9
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (zKkeUkaWzzdcbLwBnDguXkzKolyUA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x0400154B RID: 5451
	private int aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x0400154C RID: 5452
	private long nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x0400154D RID: 5453
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = IntPtr.Size == 8;

	// Token: 0x0400154E RID: 5454
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = (zKkeUkaWzzdcbLwBnDguXkzKolyUA.McldJEKbjTghhIxtqFHsXTqEFAZfb ? 8 : 4);
}

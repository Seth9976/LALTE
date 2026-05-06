using System;

// Token: 0x0200012E RID: 302
internal struct brafocbYxaMKHoXGWBkwCFUXRxMTA
{
	// Token: 0x06000AC4 RID: 2756 RVA: 0x0002C5F0 File Offset: 0x0002A7F0
	public static brafocbYxaMKHoXGWBkwCFUXRxMTA WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		brafocbYxaMKHoXGWBkwCFUXRxMTA brafocbYxaMKHoXGWBkwCFUXRxMTA = default(brafocbYxaMKHoXGWBkwCFUXRxMTA);
		if (brafocbYxaMKHoXGWBkwCFUXRxMTA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			brafocbYxaMKHoXGWBkwCFUXRxMTA.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToUInt64(A_0, A_1);
		}
		else
		{
			brafocbYxaMKHoXGWBkwCFUXRxMTA.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToUInt32(A_0, A_1);
		}
		return brafocbYxaMKHoXGWBkwCFUXRxMTA;
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x00008E07 File Offset: 0x00007007
	public static uint WfGEyvRiPjxUePHmWkSVlGagAHSW(brafocbYxaMKHoXGWBkwCFUXRxMTA A_0)
	{
		if (brafocbYxaMKHoXGWBkwCFUXRxMTA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return (uint)A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00008E1E File Offset: 0x0000701E
	public static ulong WfGEyvRiPjxUePHmWkSVlGagAHSW(brafocbYxaMKHoXGWBkwCFUXRxMTA A_0)
	{
		if (brafocbYxaMKHoXGWBkwCFUXRxMTA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return (ulong)A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x00008E35 File Offset: 0x00007035
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (brafocbYxaMKHoXGWBkwCFUXRxMTA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x0400093F RID: 2367
	private uint aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x04000940 RID: 2368
	private ulong nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x04000941 RID: 2369
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = IntPtr.Size == 8;

	// Token: 0x04000942 RID: 2370
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = (brafocbYxaMKHoXGWBkwCFUXRxMTA.McldJEKbjTghhIxtqFHsXTqEFAZfb ? 8 : 4);
}

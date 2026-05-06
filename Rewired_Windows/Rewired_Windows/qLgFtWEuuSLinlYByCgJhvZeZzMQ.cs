using System;

// Token: 0x02000158 RID: 344
internal struct qLgFtWEuuSLinlYByCgJhvZeZzMQ
{
	// Token: 0x06000B48 RID: 2888 RVA: 0x0002DCF8 File Offset: 0x0002BEF8
	public static qLgFtWEuuSLinlYByCgJhvZeZzMQ WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		qLgFtWEuuSLinlYByCgJhvZeZzMQ qLgFtWEuuSLinlYByCgJhvZeZzMQ = default(qLgFtWEuuSLinlYByCgJhvZeZzMQ);
		if (qLgFtWEuuSLinlYByCgJhvZeZzMQ.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			qLgFtWEuuSLinlYByCgJhvZeZzMQ.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToUInt64(A_0, A_1);
		}
		else
		{
			qLgFtWEuuSLinlYByCgJhvZeZzMQ.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToUInt32(A_0, A_1);
		}
		return qLgFtWEuuSLinlYByCgJhvZeZzMQ;
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x000091E8 File Offset: 0x000073E8
	public static uint WfGEyvRiPjxUePHmWkSVlGagAHSW(qLgFtWEuuSLinlYByCgJhvZeZzMQ A_0)
	{
		if (qLgFtWEuuSLinlYByCgJhvZeZzMQ.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return (uint)A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x000091FF File Offset: 0x000073FF
	public static ulong WfGEyvRiPjxUePHmWkSVlGagAHSW(qLgFtWEuuSLinlYByCgJhvZeZzMQ A_0)
	{
		if (qLgFtWEuuSLinlYByCgJhvZeZzMQ.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return A_0.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return (ulong)A_0.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x00009216 File Offset: 0x00007416
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (qLgFtWEuuSLinlYByCgJhvZeZzMQ.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x0400154F RID: 5455
	private uint aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x04001550 RID: 5456
	private ulong nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x04001551 RID: 5457
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = IntPtr.Size == 8;

	// Token: 0x04001552 RID: 5458
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = (qLgFtWEuuSLinlYByCgJhvZeZzMQ.McldJEKbjTghhIxtqFHsXTqEFAZfb ? 8 : 4);
}

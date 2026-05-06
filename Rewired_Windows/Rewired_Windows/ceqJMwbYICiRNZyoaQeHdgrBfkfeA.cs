using System;
using System.Runtime.InteropServices;

// Token: 0x02000044 RID: 68
[StructLayout(2, Pack = 1)]
internal struct ceqJMwbYICiRNZyoaQeHdgrBfkfeA
{
	// Token: 0x060002B4 RID: 692 RVA: 0x00019D7C File Offset: 0x00017F7C
	public static ceqJMwbYICiRNZyoaQeHdgrBfkfeA WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		ceqJMwbYICiRNZyoaQeHdgrBfkfeA ceqJMwbYICiRNZyoaQeHdgrBfkfeA = default(ceqJMwbYICiRNZyoaQeHdgrBfkfeA);
		if (ceqJMwbYICiRNZyoaQeHdgrBfkfeA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToInt64(A_0, A_1);
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.zkuftTUjjPvWzkHwoTWTNyqnmCcp = new IntPtr(ceqJMwbYICiRNZyoaQeHdgrBfkfeA.nnaIKrpCIKATwFGfZNnEfHKTXmwz);
		}
		else
		{
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToInt32(A_0, A_1);
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.zkuftTUjjPvWzkHwoTWTNyqnmCcp = new IntPtr(ceqJMwbYICiRNZyoaQeHdgrBfkfeA.aCOAxooNQDJXpPAbJKTTaoYIShUL);
		}
		return ceqJMwbYICiRNZyoaQeHdgrBfkfeA;
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00019DDC File Offset: 0x00017FDC
	public static ceqJMwbYICiRNZyoaQeHdgrBfkfeA WfGEyvRiPjxUePHmWkSVlGagAHSW(IntPtr A_0)
	{
		ceqJMwbYICiRNZyoaQeHdgrBfkfeA ceqJMwbYICiRNZyoaQeHdgrBfkfeA = default(ceqJMwbYICiRNZyoaQeHdgrBfkfeA);
		ceqJMwbYICiRNZyoaQeHdgrBfkfeA.zkuftTUjjPvWzkHwoTWTNyqnmCcp = A_0;
		if (ceqJMwbYICiRNZyoaQeHdgrBfkfeA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.nnaIKrpCIKATwFGfZNnEfHKTXmwz = A_0.ToInt64();
		}
		else
		{
			ceqJMwbYICiRNZyoaQeHdgrBfkfeA.aCOAxooNQDJXpPAbJKTTaoYIShUL = A_0.ToInt32();
		}
		return ceqJMwbYICiRNZyoaQeHdgrBfkfeA;
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00003C07 File Offset: 0x00001E07
	public static IntPtr WfGEyvRiPjxUePHmWkSVlGagAHSW(ceqJMwbYICiRNZyoaQeHdgrBfkfeA A_0)
	{
		return A_0.zkuftTUjjPvWzkHwoTWTNyqnmCcp;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00003C0F File Offset: 0x00001E0F
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (ceqJMwbYICiRNZyoaQeHdgrBfkfeA.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x04000466 RID: 1126
	[FieldOffset(0)]
	private int aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x04000467 RID: 1127
	[FieldOffset(0)]
	private long nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x04000468 RID: 1128
	[FieldOffset(0)]
	private IntPtr zkuftTUjjPvWzkHwoTWTNyqnmCcp;

	// Token: 0x04000469 RID: 1129
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = ceqJMwbYICiRNZyoaQeHdgrBfkfeA.obMmHiIkNKZgcBKYqCrkfyVvPSwbA == 8;

	// Token: 0x0400046A RID: 1130
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = IntPtr.Size;
}

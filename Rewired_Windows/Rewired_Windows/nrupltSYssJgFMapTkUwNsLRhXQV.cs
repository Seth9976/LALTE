using System;
using System.Runtime.InteropServices;

// Token: 0x02000045 RID: 69
[StructLayout(2, Pack = 1)]
internal struct nrupltSYssJgFMapTkUwNsLRhXQV
{
	// Token: 0x060002B9 RID: 697 RVA: 0x00019E20 File Offset: 0x00018020
	public static nrupltSYssJgFMapTkUwNsLRhXQV WDWsetRZMcFRxQFCVfffbjVukjXtA(byte[] A_0, int A_1)
	{
		nrupltSYssJgFMapTkUwNsLRhXQV nrupltSYssJgFMapTkUwNsLRhXQV = default(nrupltSYssJgFMapTkUwNsLRhXQV);
		if (nrupltSYssJgFMapTkUwNsLRhXQV.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			nrupltSYssJgFMapTkUwNsLRhXQV.nnaIKrpCIKATwFGfZNnEfHKTXmwz = BitConverter.ToUInt64(A_0, A_1);
			nrupltSYssJgFMapTkUwNsLRhXQV.zkuftTUjjPvWzkHwoTWTNyqnmCcp = new IntPtr((long)nrupltSYssJgFMapTkUwNsLRhXQV.nnaIKrpCIKATwFGfZNnEfHKTXmwz);
		}
		else
		{
			nrupltSYssJgFMapTkUwNsLRhXQV.aCOAxooNQDJXpPAbJKTTaoYIShUL = BitConverter.ToUInt32(A_0, A_1);
			nrupltSYssJgFMapTkUwNsLRhXQV.zkuftTUjjPvWzkHwoTWTNyqnmCcp = new IntPtr((int)nrupltSYssJgFMapTkUwNsLRhXQV.aCOAxooNQDJXpPAbJKTTaoYIShUL);
		}
		return nrupltSYssJgFMapTkUwNsLRhXQV;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00003C48 File Offset: 0x00001E48
	public static IntPtr WfGEyvRiPjxUePHmWkSVlGagAHSW(nrupltSYssJgFMapTkUwNsLRhXQV A_0)
	{
		return A_0.zkuftTUjjPvWzkHwoTWTNyqnmCcp;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00019E80 File Offset: 0x00018080
	public static nrupltSYssJgFMapTkUwNsLRhXQV WfGEyvRiPjxUePHmWkSVlGagAHSW(IntPtr A_0)
	{
		nrupltSYssJgFMapTkUwNsLRhXQV nrupltSYssJgFMapTkUwNsLRhXQV = default(nrupltSYssJgFMapTkUwNsLRhXQV);
		nrupltSYssJgFMapTkUwNsLRhXQV.zkuftTUjjPvWzkHwoTWTNyqnmCcp = A_0;
		if (nrupltSYssJgFMapTkUwNsLRhXQV.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			nrupltSYssJgFMapTkUwNsLRhXQV.nnaIKrpCIKATwFGfZNnEfHKTXmwz = (ulong)A_0.ToInt64();
		}
		else
		{
			nrupltSYssJgFMapTkUwNsLRhXQV.aCOAxooNQDJXpPAbJKTTaoYIShUL = (uint)A_0.ToInt32();
		}
		return nrupltSYssJgFMapTkUwNsLRhXQV;
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00003C50 File Offset: 0x00001E50
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		if (nrupltSYssJgFMapTkUwNsLRhXQV.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return this.nnaIKrpCIKATwFGfZNnEfHKTXmwz.ToString();
		}
		return this.aCOAxooNQDJXpPAbJKTTaoYIShUL.ToString();
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00003C70 File Offset: 0x00001E70
	public int HbFnSpVsoFiTNskirNEMPEcWHNjs()
	{
		if (nrupltSYssJgFMapTkUwNsLRhXQV.McldJEKbjTghhIxtqFHsXTqEFAZfb)
		{
			return (int)this.nnaIKrpCIKATwFGfZNnEfHKTXmwz;
		}
		return (int)this.aCOAxooNQDJXpPAbJKTTaoYIShUL;
	}

	// Token: 0x0400046B RID: 1131
	[FieldOffset(0)]
	private uint aCOAxooNQDJXpPAbJKTTaoYIShUL;

	// Token: 0x0400046C RID: 1132
	[FieldOffset(0)]
	private ulong nnaIKrpCIKATwFGfZNnEfHKTXmwz;

	// Token: 0x0400046D RID: 1133
	[FieldOffset(0)]
	private IntPtr zkuftTUjjPvWzkHwoTWTNyqnmCcp;

	// Token: 0x0400046E RID: 1134
	private static readonly bool McldJEKbjTghhIxtqFHsXTqEFAZfb = nrupltSYssJgFMapTkUwNsLRhXQV.obMmHiIkNKZgcBKYqCrkfyVvPSwbA == 8;

	// Token: 0x0400046F RID: 1135
	public static readonly int obMmHiIkNKZgcBKYqCrkfyVvPSwbA = IntPtr.Size;
}

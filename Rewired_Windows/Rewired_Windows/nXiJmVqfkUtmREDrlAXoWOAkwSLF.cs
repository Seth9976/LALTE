using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Rewired.Utils;

// Token: 0x020000D5 RID: 213
[DefaultMember("Item")]
internal class nXiJmVqfkUtmREDrlAXoWOAkwSLF : IDisposable
{
	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000713 RID: 1811 RVA: 0x000060B8 File Offset: 0x000042B8
	public bool uomfEeAMCOPnXkOXLmHmgrbqCYTn
	{
		get
		{
			return this.RRuAwkcWZkefIAFBohHlRrdpsBtE.IsAllocated;
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000714 RID: 1812 RVA: 0x000060C5 File Offset: 0x000042C5
	// (set) Token: 0x06000715 RID: 1813 RVA: 0x000060CF File Offset: 0x000042CF
	public byte HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			return this.YjadBOIlTiEaBVPOJePjmMblCvBY[A_1];
		}
		set
		{
			this.YjadBOIlTiEaBVPOJePjmMblCvBY[A_1] = value;
		}
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x000060DA File Offset: 0x000042DA
	public nXiJmVqfkUtmREDrlAXoWOAkwSLF(int A_1)
	{
		if (A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("size must be > 0");
		}
		this.TfcoITEHymUuFoVrUrTpUjHRPjEI = A_1;
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new byte[A_1];
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00006104 File Offset: 0x00004304
	public IntPtr XENhlMoknOZVJdXzepJbitzoIfvR()
	{
		if (this.RRuAwkcWZkefIAFBohHlRrdpsBtE.IsAllocated)
		{
			return this.RRuAwkcWZkefIAFBohHlRrdpsBtE.AddrOfPinnedObject();
		}
		this.RRuAwkcWZkefIAFBohHlRrdpsBtE = GCHandle.Alloc(this.YjadBOIlTiEaBVPOJePjmMblCvBY, 3);
		return this.RRuAwkcWZkefIAFBohHlRrdpsBtE.AddrOfPinnedObject();
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0000613C File Offset: 0x0000433C
	public void ylSWokviuWxIQrwcubZGsMzztxGE()
	{
		if (!this.RRuAwkcWZkefIAFBohHlRrdpsBtE.IsAllocated)
		{
			return;
		}
		this.RRuAwkcWZkefIAFBohHlRrdpsBtE.Free();
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0002693C File Offset: 0x00024B3C
	public string BBaqIQpYygqONwqRFAgcKshGsxwb()
	{
		string text = "";
		for (int i = 0; i < this.TfcoITEHymUuFoVrUrTpUjHRPjEI; i++)
		{
			text = text + this.YjadBOIlTiEaBVPOJePjmMblCvBY[i].ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x00006157 File Offset: 0x00004357
	public bool PxYHmjnNWFVBNRzOXPADqFFHycNw(int A_1, byte A_2)
	{
		if (1 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("byteIndex");
		}
		if (A_2 >= 8)
		{
			throw new ArgumentOutOfRangeException("bit");
		}
		return ((int)this.YjadBOIlTiEaBVPOJePjmMblCvBY[A_1] & (1 << (int)A_2)) != 0;
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00006194 File Offset: 0x00004394
	public byte dCwduaCKqnqpfzhjLdBhcVyRiFfV(int A_1)
	{
		if (1 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return this.YjadBOIlTiEaBVPOJePjmMblCvBY[A_1];
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00026984 File Offset: 0x00024B84
	public unsafe short qptRNYVeXhwgrofeLsiEXprmvCdl(int A_1)
	{
		if (2 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return *(short*)(ptr + A_1);
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x000269CC File Offset: 0x00024BCC
	public unsafe ushort eMLfYvKEAERiTVeIXdajxPsyokAn(int A_1)
	{
		if (2 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return *(ushort*)(ptr + A_1);
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00026A14 File Offset: 0x00024C14
	public unsafe int xUVVLOwLqRcWXJpkpbEShNeqeugCb(int A_1)
	{
		if (4 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return *(int*)(ptr + A_1);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00026A5C File Offset: 0x00024C5C
	public unsafe uint DNvvphKVSUjfgPsrcfZcRdzohcMq(int A_1)
	{
		if (4 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return *(uint*)(ptr + A_1);
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00026AA4 File Offset: 0x00024CA4
	public unsafe long QAyiwRArSzbeGQyCqeMKVNtFnxCJA(int A_1)
	{
		if (8 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return *(long*)(ptr + A_1);
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00026AA4 File Offset: 0x00024CA4
	public unsafe ulong UFSaJrCyoGaggIoqgEnTfoOcDfhED(int A_1)
	{
		if (8 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY;
		byte* ptr;
		if ((yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || yjadBOIlTiEaBVPOJePjmMblCvBY.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &yjadBOIlTiEaBVPOJePjmMblCvBY[0];
		}
		return (ulong)(*(long*)(ptr + A_1));
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x00026AEC File Offset: 0x00024CEC
	public void GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
	{
		if (A_1 == null)
		{
			throw new ArgumentNullException("bytes");
		}
		int num = A_1.Length;
		if (num <= 0)
		{
			throw new ArgumentOutOfRangeException("bytes.Length must be > 0.");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be > 0");
		}
		if (A_2 > num)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be <= bufferLength.");
		}
		if (A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be <= Length.");
		}
		if (A_4 >= num)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be < bufferLength.");
		}
		if (A_4 < 0)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
		}
		if (A_3 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be < Length.");
		}
		if (A_3 < 0)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
		}
		if (A_4 + A_2 > num)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex + numBytesToRead must be < bufferLength.");
		}
		if (A_2 + A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
		}
		Array.Copy(this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_3, A_1, A_4, A_2);
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00026BC8 File Offset: 0x00024DC8
	public void GXiGCGCpRiqnkYPaBTGmAjPBzgur(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero)
		{
			throw new ArgumentNullException("bytes");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("bufferLength must be > 0.");
		}
		if (A_3 <= 0)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be > 0");
		}
		if (A_3 > A_2)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be <= bufferLength.");
		}
		if (A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead must be <= Length.");
		}
		if (A_5 >= A_2)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be < bufferLength.");
		}
		if (A_5 < 0)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
		}
		if (A_4 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be < Length.");
		}
		if (A_4 < 0)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
		}
		if (A_5 + A_3 > A_2)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex + numBytesToRead must be < bufferLength.");
		}
		if (A_3 + A_4 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
		}
		NativeTools.CopyMemory(this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_1, A_4, A_5, A_3, true);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x00026CB0 File Offset: 0x00024EB0
	public int DOqPqtUSteGxrAOCksLoDbPNuFbI(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
	{
		if (A_1 == null || A_2 <= 0)
		{
			return 0;
		}
		int num = A_1.Length;
		if (num == 0)
		{
			return 0;
		}
		if (A_3 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			return 0;
		}
		if (A_4 >= num)
		{
			return 0;
		}
		if (A_3 < 0)
		{
			A_3 = 0;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_3 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			A_2 = this.TfcoITEHymUuFoVrUrTpUjHRPjEI - A_3;
		}
		if (A_4 + A_2 > num)
		{
			A_2 = num - A_4;
		}
		if (A_2 == 0)
		{
			return 0;
		}
		Array.Copy(this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_3, A_1, A_4, A_2);
		return A_2;
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x00026D28 File Offset: 0x00024F28
	public int DOqPqtUSteGxrAOCksLoDbPNuFbI(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero || A_3 <= 0)
		{
			return 0;
		}
		if (A_4 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			return 0;
		}
		if (A_5 >= A_2)
		{
			return 0;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_5 < 0)
		{
			A_5 = 0;
		}
		if (A_4 + A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			A_3 = this.TfcoITEHymUuFoVrUrTpUjHRPjEI - A_4;
		}
		if (A_5 + A_3 > A_2)
		{
			A_3 = A_2 - A_5;
		}
		NativeTools.CopyMemory(this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_1, A_4, A_5, A_3, true);
		return A_3;
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x00026DA4 File Offset: 0x00024FA4
	public void zpImEztlbmJFIHORIfbHEQHggCPeA(int A_1, byte A_2, bool A_3)
	{
		if (1 + A_1 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("byteIndex");
		}
		if (A_2 >= 8)
		{
			throw new ArgumentOutOfRangeException("bit");
		}
		if (A_3)
		{
			byte[] yjadBOIlTiEaBVPOJePjmMblCvBY = this.YjadBOIlTiEaBVPOJePjmMblCvBY;
			yjadBOIlTiEaBVPOJePjmMblCvBY[A_1] |= (byte)(1 << (int)A_2);
			return;
		}
		byte[] yjadBOIlTiEaBVPOJePjmMblCvBY2 = this.YjadBOIlTiEaBVPOJePjmMblCvBY;
		yjadBOIlTiEaBVPOJePjmMblCvBY2[A_1] &= (byte)(~(byte)(1 << (int)A_2));
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x000061B8 File Offset: 0x000043B8
	public void nwgYbISDqWDditzpTSFUMDUHtvJr(byte A_1, int A_2)
	{
		if (1 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		this.YjadBOIlTiEaBVPOJePjmMblCvBY[A_2] = A_1;
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00026E10 File Offset: 0x00025010
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(short A_1, int A_2)
	{
		if (2 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(short*)(ptr + A_2) = A_1;
		array = null;
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x00026E10 File Offset: 0x00025010
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ushort A_1, int A_2)
	{
		if (2 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(short*)(ptr + A_2) = (short)A_1;
		array = null;
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x00026E5C File Offset: 0x0002505C
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(int A_1, int A_2)
	{
		if (4 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(int*)(ptr + A_2) = A_1;
		array = null;
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x00026E5C File Offset: 0x0002505C
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(uint A_1, int A_2)
	{
		if (4 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(int*)(ptr + A_2) = (int)A_1;
		array = null;
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x00026EA8 File Offset: 0x000250A8
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(long A_1, int A_2)
	{
		if (8 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(long*)(ptr + A_2) = A_1;
		array = null;
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x00026EA8 File Offset: 0x000250A8
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ulong A_1, int A_2)
	{
		if (8 + A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		byte[] array;
		byte* ptr;
		if ((array = this.YjadBOIlTiEaBVPOJePjmMblCvBY) == null || array.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &array[0];
		}
		*(long*)(ptr + A_2) = (long)A_1;
		array = null;
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x00026EF4 File Offset: 0x000250F4
	public void nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
	{
		if (A_1 == null)
		{
			throw new ArgumentNullException("bytes");
		}
		int num = A_1.Length;
		if (num <= 0)
		{
			throw new ArgumentOutOfRangeException("bytes.Length must be > 0.");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be > 0");
		}
		if (A_2 > num)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be <= bufferLength.");
		}
		if (A_2 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be <= Length.");
		}
		if (A_4 >= num)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be < bufferLength.");
		}
		if (A_4 < 0)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
		}
		if (A_3 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be < Length.");
		}
		if (A_3 < 0)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
		}
		if (A_4 + A_2 > num)
		{
			throw new ArgumentOutOfRangeException("readStartIndex + numBytesToWrite must be < bufferLength.");
		}
		if (A_2 + A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
		}
		Array.Copy(A_1, A_4, this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_3, A_2);
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x00026FD0 File Offset: 0x000251D0
	public void nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero)
		{
			throw new ArgumentNullException("bytes");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("bufferLength must be > 0.");
		}
		if (A_3 <= 0)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be > 0");
		}
		if (A_3 > A_2)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be <= bufferLength.");
		}
		if (A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite must be <= Length.");
		}
		if (A_5 >= A_2)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be < bufferLength.");
		}
		if (A_5 < 0)
		{
			throw new ArgumentOutOfRangeException("readStartIndex must be >= 0.");
		}
		if (A_4 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be < Length.");
		}
		if (A_4 < 0)
		{
			throw new ArgumentOutOfRangeException("writeStartIndex must be >= 0.");
		}
		if (A_5 + A_3 > A_2)
		{
			throw new ArgumentOutOfRangeException("readStartIndex + numBytesToWrite must be < bufferLength.");
		}
		if (A_3 + A_4 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
		}
		NativeTools.CopyMemory(A_1, this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_5, A_4, A_3, true);
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x000270B8 File Offset: 0x000252B8
	public int bxlaxIYLzMyGWhySzArSlnoYwYwg(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
	{
		if (A_1 == null)
		{
			return 0;
		}
		int num = A_1.Length;
		if (num == 0 || A_2 <= 0 || A_4 >= num || A_3 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			return 0;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_3 < 0)
		{
			A_3 = 0;
		}
		if (A_4 + A_2 > num)
		{
			A_2 = num - A_4;
		}
		if (A_2 + A_3 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			A_2 = this.TfcoITEHymUuFoVrUrTpUjHRPjEI - A_3;
		}
		Array.Copy(A_1, A_4, this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_3, A_2);
		return A_2;
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x00027128 File Offset: 0x00025328
	public int bxlaxIYLzMyGWhySzArSlnoYwYwg(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0 || A_3 <= 0 || A_5 >= A_2 || A_4 >= this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			return 0;
		}
		if (A_5 < 0)
		{
			A_5 = 0;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_5 + A_3 > A_2)
		{
			A_3 = A_2 - A_5;
		}
		if (A_3 + A_4 > this.TfcoITEHymUuFoVrUrTpUjHRPjEI)
		{
			A_3 = this.TfcoITEHymUuFoVrUrTpUjHRPjEI - A_4;
		}
		NativeTools.CopyMemory(A_1, this.YjadBOIlTiEaBVPOJePjmMblCvBY, A_5, A_4, A_3, true);
		return A_3;
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x000061DD File Offset: 0x000043DD
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		Array.Clear(this.YjadBOIlTiEaBVPOJePjmMblCvBY, 0, this.TfcoITEHymUuFoVrUrTpUjHRPjEI);
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x000271A4 File Offset: 0x000253A4
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		string text = "";
		for (int i = 0; i < this.TfcoITEHymUuFoVrUrTpUjHRPjEI; i++)
		{
			text = text + this.BcbHhTxAsuGccdDLVyUXLQVugytY(i).ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x000061F1 File Offset: 0x000043F1
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x000271EC File Offset: 0x000253EC
	protected override void WTQvnkMliBFNGuZSFAHeoKlfRulj()
	{
		try
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x00006200 File Offset: 0x00004400
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (this.RRuAwkcWZkefIAFBohHlRrdpsBtE.IsAllocated)
		{
			this.RRuAwkcWZkefIAFBohHlRrdpsBtE.Free();
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0000622C File Offset: 0x0000442C
	public static void jMisBpdWBJhxREBTuBDWCZMAvaxfA(nXiJmVqfkUtmREDrlAXoWOAkwSLF A_0, nXiJmVqfkUtmREDrlAXoWOAkwSLF A_1, int A_2)
	{
		Array.Copy(A_0.YjadBOIlTiEaBVPOJePjmMblCvBY, A_1.YjadBOIlTiEaBVPOJePjmMblCvBY, A_2);
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x00006240 File Offset: 0x00004440
	public static void jMisBpdWBJhxREBTuBDWCZMAvaxfA(nXiJmVqfkUtmREDrlAXoWOAkwSLF A_0, int A_1, nXiJmVqfkUtmREDrlAXoWOAkwSLF A_2, int A_3, int A_4)
	{
		Array.Copy(A_0.YjadBOIlTiEaBVPOJePjmMblCvBY, A_1, A_2.YjadBOIlTiEaBVPOJePjmMblCvBY, A_3, A_4);
	}

	// Token: 0x04000802 RID: 2050
	private readonly byte[] YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x04000803 RID: 2051
	public readonly int TfcoITEHymUuFoVrUrTpUjHRPjEI;

	// Token: 0x04000804 RID: 2052
	private GCHandle RRuAwkcWZkefIAFBohHlRrdpsBtE;

	// Token: 0x04000805 RID: 2053
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}

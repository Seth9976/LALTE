using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Rewired.Utils;

// Token: 0x020000D7 RID: 215
[DefaultMember("Item")]
internal struct MDFoUpaSTPHLrimHhihQDMNkVFqOA : IDisposable
{
	// Token: 0x17000165 RID: 357
	// (get) Token: 0x0600076B RID: 1899 RVA: 0x00006609 File Offset: 0x00004809
	public unsafe byte* KsXEUeJsdTCPmnUquPDPoAzncTDEA
	{
		get
		{
			return this.djfSGGywnSsURVUlRBWnhgJnlrEu;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x0600076C RID: 1900 RVA: 0x00006611 File Offset: 0x00004811
	public unsafe IntPtr XgFPRsCpmytdcrGPbYuLYNronJrt
	{
		get
		{
			return (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu);
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x0600076D RID: 1901 RVA: 0x0000661E File Offset: 0x0000481E
	public int TfcoITEHymUuFoVrUrTpUjHRPjEI
	{
		get
		{
			return this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB;
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x00006626 File Offset: 0x00004826
	// (set) Token: 0x0600076F RID: 1903 RVA: 0x00006644 File Offset: 0x00004844
	public unsafe byte HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			if (A_1 < 0 || A_1 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
			{
				throw new IndexOutOfRangeException();
			}
			return this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1];
		}
		set
		{
			if (A_1 < 0 || A_1 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
			{
				throw new IndexOutOfRangeException();
			}
			this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1] = value;
		}
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00006663 File Offset: 0x00004863
	public MDFoUpaSTPHLrimHhihQDMNkVFqOA(int A_1)
	{
		this.djfSGGywnSsURVUlRBWnhgJnlrEu = null;
		this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB = 0;
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = false;
		this.FMcBEpixbvEpdPvUiiKhIKlaZpIAB(A_1);
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x00006683 File Offset: 0x00004883
	public unsafe IntPtr aKNCbuJMGmWrPiRlTglFwmtqJSCiA(int A_1 = 0)
	{
		if (A_1 == 0)
		{
			return (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu);
		}
		if (A_1 < 0 || A_1 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		return (IntPtr)((void*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1));
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x000279AC File Offset: 0x00025BAC
	public unsafe string BBaqIQpYygqONwqRFAgcKshGsxwb()
	{
		string text = "";
		for (int i = 0; i < this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB; i++)
		{
			text = text + this.djfSGGywnSsURVUlRBWnhgJnlrEu[i].ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x000066B9 File Offset: 0x000048B9
	public unsafe bool PxYHmjnNWFVBNRzOXPADqFFHycNw(int A_1, byte A_2)
	{
		if (1 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("byteIndex");
		}
		if (A_2 >= 8)
		{
			throw new ArgumentOutOfRangeException("bit");
		}
		return ((int)this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1] & (1 << (int)A_2)) != 0;
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x000066F7 File Offset: 0x000048F7
	public unsafe byte dCwduaCKqnqpfzhjLdBhcVyRiFfV(int A_1)
	{
		if (1 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1];
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x0000671C File Offset: 0x0000491C
	public unsafe short qptRNYVeXhwgrofeLsiEXprmvCdl(int A_1)
	{
		if (2 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x00006741 File Offset: 0x00004941
	public unsafe ushort eMLfYvKEAERiTVeIXdajxPsyokAn(int A_1)
	{
		if (2 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(ushort*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x00006766 File Offset: 0x00004966
	public unsafe int xUVVLOwLqRcWXJpkpbEShNeqeugCb(int A_1)
	{
		if (4 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x0000678B File Offset: 0x0000498B
	public unsafe uint DNvvphKVSUjfgPsrcfZcRdzohcMq(int A_1)
	{
		if (4 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(uint*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x000067B0 File Offset: 0x000049B0
	public unsafe long QAyiwRArSzbeGQyCqeMKVNtFnxCJA(int A_1)
	{
		if (8 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x000067B0 File Offset: 0x000049B0
	public unsafe ulong UFSaJrCyoGaggIoqgEnTfoOcDfhED(int A_1)
	{
		if (8 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return (ulong)(*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1));
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x000279F0 File Offset: 0x00025BF0
	public unsafe void GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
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
		if (A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_2 + A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
		}
		NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_3, A_4, A_2, true);
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x00027AD4 File Offset: 0x00025CD4
	public unsafe void GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte* A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == null)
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
		if (A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_4 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 + A_4 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			throw new ArgumentOutOfRangeException("numBytesToRead + readStartIndex must be < Length.");
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_4, A_5, A_3);
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x000067D5 File Offset: 0x000049D5
	public unsafe void GXiGCGCpRiqnkYPaBTGmAjPBzgur(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		this.GXiGCGCpRiqnkYPaBTGmAjPBzgur((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x00027BB4 File Offset: 0x00025DB4
	public unsafe int DOqPqtUSteGxrAOCksLoDbPNuFbI(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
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
		if (A_3 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			A_2 = this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB - A_3;
		}
		if (A_4 + A_2 > num)
		{
			A_2 = num - A_4;
		}
		if (A_2 == 0)
		{
			return 0;
		}
		NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_3, A_4, A_2, true);
		return A_2;
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x00027C34 File Offset: 0x00025E34
	public unsafe int DOqPqtUSteGxrAOCksLoDbPNuFbI(byte* A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == null || A_3 <= 0)
		{
			return 0;
		}
		if (A_4 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_4 + A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			A_3 = this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB - A_4;
		}
		if (A_5 + A_3 > A_2)
		{
			A_3 = A_2 - A_5;
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_4, A_5, A_3);
		return A_3;
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x000067E9 File Offset: 0x000049E9
	public unsafe int DOqPqtUSteGxrAOCksLoDbPNuFbI(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero)
		{
			return 0;
		}
		return this.DOqPqtUSteGxrAOCksLoDbPNuFbI((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x00027CA8 File Offset: 0x00025EA8
	public unsafe void zpImEztlbmJFIHORIfbHEQHggCPeA(int A_1, byte A_2, bool A_3)
	{
		if (1 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("byteIndex");
		}
		if (A_2 >= 8)
		{
			throw new ArgumentOutOfRangeException("bit");
		}
		if (A_3)
		{
			byte* ptr = this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1;
			*ptr |= (byte)(1 << (int)A_2);
			return;
		}
		byte* ptr2 = this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1;
		*ptr2 &= (byte)(~(byte)(1 << (int)A_2));
	}

	// Token: 0x06000782 RID: 1922 RVA: 0x0000680C File Offset: 0x00004A0C
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(byte A_1, int A_2)
	{
		if (1 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_2] = A_1;
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00006832 File Offset: 0x00004A32
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(short A_1, int A_2)
	{
		if (2 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x00006832 File Offset: 0x00004A32
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ushort A_1, int A_2)
	{
		if (2 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (short)A_1;
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x00006858 File Offset: 0x00004A58
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(int A_1, int A_2)
	{
		if (4 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00006858 File Offset: 0x00004A58
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(uint A_1, int A_2)
	{
		if (4 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (int)A_1;
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0000687E File Offset: 0x00004A7E
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(long A_1, int A_2)
	{
		if (8 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x0000687E File Offset: 0x00004A7E
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ulong A_1, int A_2)
	{
		if (8 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (long)A_1;
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x00027D0C File Offset: 0x00025F0C
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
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
		if (A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_2 + A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
		}
		NativeTools.CopyMemory(A_1, (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_4, A_3, A_2, true);
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x00027DF0 File Offset: 0x00025FF0
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(byte* A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == null)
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
		if (A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_4 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 + A_4 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			throw new ArgumentOutOfRangeException("numBytesToWrite + writeStartIndex must be < Length.");
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(A_1, this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_5, A_4, A_3);
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x000068A4 File Offset: 0x00004AA4
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		this.nwgYbISDqWDditzpTSFUMDUHtvJr((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x00027ED0 File Offset: 0x000260D0
	public unsafe int bxlaxIYLzMyGWhySzArSlnoYwYwg(byte[] A_1, int A_2, int A_3 = 0, int A_4 = 0)
	{
		if (A_1 == null)
		{
			return 0;
		}
		int num = A_1.Length;
		if (num == 0 || A_2 <= 0 || A_4 >= num || A_3 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_2 + A_3 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			A_2 = this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB - A_3;
		}
		NativeTools.CopyMemory(A_1, (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_4, A_3, A_2, true);
		return A_2;
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00027F48 File Offset: 0x00026148
	public unsafe int bxlaxIYLzMyGWhySzArSlnoYwYwg(byte* A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == null || A_2 <= 0 || A_3 <= 0 || A_5 >= A_2 || A_4 >= this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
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
		if (A_3 + A_4 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB)
		{
			A_3 = this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB - A_4;
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(A_1, this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_5, A_4, A_3);
		return A_3;
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x000068B8 File Offset: 0x00004AB8
	public unsafe int bxlaxIYLzMyGWhySzArSlnoYwYwg(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		return this.bxlaxIYLzMyGWhySzArSlnoYwYwg((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00027FBC File Offset: 0x000261BC
	public unsafe bool FMcBEpixbvEpdPvUiiKhIKlaZpIAB(int A_1)
	{
		if (A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB == A_1)
		{
			return true;
		}
		this.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		if (A_1 == 0)
		{
			return true;
		}
		this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB = A_1;
		this.djfSGGywnSsURVUlRBWnhgJnlrEu = (byte*)(void*)Marshal.AllocHGlobal(A_1);
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		return true;
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x000068CC File Offset: 0x00004ACC
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		if (this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB == 0)
		{
			return;
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.cTsZVHeGFRloLVNXgDaHfncojlaCb(this.djfSGGywnSsURVUlRBWnhgJnlrEu, this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB);
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00028010 File Offset: 0x00026210
	public void GoEtwSwqvLfbMLPnJNtuwbpkDMmbA()
	{
		if (this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB == 0)
		{
			return;
		}
		try
		{
			if (this.djfSGGywnSsURVUlRBWnhgJnlrEu != null)
			{
				Marshal.FreeHGlobal(this.XgFPRsCpmytdcrGPbYuLYNronJrt);
			}
		}
		catch
		{
		}
		this.djfSGGywnSsURVUlRBWnhgJnlrEu = null;
		this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB = 0;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00028060 File Offset: 0x00026260
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		string text = "";
		for (int i = 0; i < this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB; i++)
		{
			text = text + this.dCwduaCKqnqpfzhjLdBhcVyRiFfV(i).ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x000068E8 File Offset: 0x00004AE8
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00006901 File Offset: 0x00004B01
	private void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00006611 File Offset: 0x00004811
	public unsafe static IntPtr WfGEyvRiPjxUePHmWkSVlGagAHSW(MDFoUpaSTPHLrimHhihQDMNkVFqOA A_0)
	{
		return (IntPtr)((void*)A_0.djfSGGywnSsURVUlRBWnhgJnlrEu);
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00006609 File Offset: 0x00004809
	public unsafe static void* WfGEyvRiPjxUePHmWkSVlGagAHSW(MDFoUpaSTPHLrimHhihQDMNkVFqOA A_0)
	{
		return (void*)A_0.djfSGGywnSsURVUlRBWnhgJnlrEu;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0000691B File Offset: 0x00004B1B
	public static bool jMisBpdWBJhxREBTuBDWCZMAvaxfA(MDFoUpaSTPHLrimHhihQDMNkVFqOA A_0, MDFoUpaSTPHLrimHhihQDMNkVFqOA A_1)
	{
		if (A_0.JFGgnlDwYvvzdbhYFJLvAGokmNyJB == 0)
		{
			A_1.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
			return true;
		}
		if (A_1.FMcBEpixbvEpdPvUiiKhIKlaZpIAB(A_0.JFGgnlDwYvvzdbhYFJLvAGokmNyJB))
		{
			A_1.nwgYbISDqWDditzpTSFUMDUHtvJr(A_0.djfSGGywnSsURVUlRBWnhgJnlrEu, A_0.JFGgnlDwYvvzdbhYFJLvAGokmNyJB, A_0.JFGgnlDwYvvzdbhYFJLvAGokmNyJB, 0, 0);
			return true;
		}
		return false;
	}

	// Token: 0x04000809 RID: 2057
	private unsafe byte* djfSGGywnSsURVUlRBWnhgJnlrEu;

	// Token: 0x0400080A RID: 2058
	private int JFGgnlDwYvvzdbhYFJLvAGokmNyJB;

	// Token: 0x0400080B RID: 2059
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}

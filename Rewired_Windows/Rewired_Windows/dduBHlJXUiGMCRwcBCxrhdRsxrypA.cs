using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Rewired.Utils;

// Token: 0x020000D6 RID: 214
[DefaultMember("Item")]
internal class dduBHlJXUiGMCRwcBCxrhdRsxrypA : IDisposable
{
	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000739 RID: 1849 RVA: 0x00006257 File Offset: 0x00004457
	public unsafe byte* KsXEUeJsdTCPmnUquPDPoAzncTDEA
	{
		get
		{
			return this.djfSGGywnSsURVUlRBWnhgJnlrEu;
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600073A RID: 1850 RVA: 0x0000625F File Offset: 0x0000445F
	public unsafe IntPtr XgFPRsCpmytdcrGPbYuLYNronJrt
	{
		get
		{
			return (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu);
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0000626C File Offset: 0x0000446C
	public int TfcoITEHymUuFoVrUrTpUjHRPjEI
	{
		get
		{
			return this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB;
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x0600073C RID: 1852 RVA: 0x00006274 File Offset: 0x00004474
	// (set) Token: 0x0600073D RID: 1853 RVA: 0x00006292 File Offset: 0x00004492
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

	// Token: 0x0600073E RID: 1854 RVA: 0x000062B1 File Offset: 0x000044B1
	public dduBHlJXUiGMCRwcBCxrhdRsxrypA(int A_1)
	{
		this.FMcBEpixbvEpdPvUiiKhIKlaZpIAB(A_1);
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x000062C1 File Offset: 0x000044C1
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

	// Token: 0x06000740 RID: 1856 RVA: 0x0002721C File Offset: 0x0002541C
	public unsafe string BBaqIQpYygqONwqRFAgcKshGsxwb()
	{
		string text = "";
		for (int i = 0; i < this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB; i++)
		{
			text = text + this.djfSGGywnSsURVUlRBWnhgJnlrEu[i].ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x000062F7 File Offset: 0x000044F7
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

	// Token: 0x06000742 RID: 1858 RVA: 0x00006335 File Offset: 0x00004535
	public unsafe byte dCwduaCKqnqpfzhjLdBhcVyRiFfV(int A_1)
	{
		if (1 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1];
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x0000635A File Offset: 0x0000455A
	public unsafe short qptRNYVeXhwgrofeLsiEXprmvCdl(int A_1)
	{
		if (2 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0000637F File Offset: 0x0000457F
	public unsafe ushort eMLfYvKEAERiTVeIXdajxPsyokAn(int A_1)
	{
		if (2 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(ushort*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x000063A4 File Offset: 0x000045A4
	public unsafe int xUVVLOwLqRcWXJpkpbEShNeqeugCb(int A_1)
	{
		if (4 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x000063C9 File Offset: 0x000045C9
	public unsafe uint DNvvphKVSUjfgPsrcfZcRdzohcMq(int A_1)
	{
		if (4 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(uint*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x000063EE File Offset: 0x000045EE
	public unsafe long QAyiwRArSzbeGQyCqeMKVNtFnxCJA(int A_1)
	{
		if (8 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x000063EE File Offset: 0x000045EE
	public unsafe ulong UFSaJrCyoGaggIoqgEnTfoOcDfhED(int A_1)
	{
		if (8 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return (ulong)(*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1));
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00006413 File Offset: 0x00004613
	public unsafe float VxdhOqHmGtqNbMjTdTZNkQpoRDBvA(int A_1)
	{
		if (4 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(float*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00006438 File Offset: 0x00004638
	public unsafe double PgtadQVbYEAtCjkBvyEmJLEUGxGWA(int A_1)
	{
		if (8 + A_1 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		return *(double*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_1);
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x00027260 File Offset: 0x00025460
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

	// Token: 0x0600074C RID: 1868 RVA: 0x00027344 File Offset: 0x00025544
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

	// Token: 0x0600074D RID: 1869 RVA: 0x0000645D File Offset: 0x0000465D
	public unsafe void GXiGCGCpRiqnkYPaBTGmAjPBzgur(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		this.GXiGCGCpRiqnkYPaBTGmAjPBzgur((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x00027424 File Offset: 0x00025624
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

	// Token: 0x0600074F RID: 1871 RVA: 0x000274A4 File Offset: 0x000256A4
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

	// Token: 0x06000750 RID: 1872 RVA: 0x00006471 File Offset: 0x00004671
	public unsafe int DOqPqtUSteGxrAOCksLoDbPNuFbI(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		if (A_1 == IntPtr.Zero)
		{
			return 0;
		}
		return this.DOqPqtUSteGxrAOCksLoDbPNuFbI((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x00027518 File Offset: 0x00025718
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

	// Token: 0x06000752 RID: 1874 RVA: 0x00006494 File Offset: 0x00004694
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(byte A_1, int A_2)
	{
		if (1 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_2] = A_1;
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x000064BA File Offset: 0x000046BA
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(short A_1, int A_2)
	{
		if (2 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x000064BA File Offset: 0x000046BA
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ushort A_1, int A_2)
	{
		if (2 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(short*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (short)A_1;
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x000064E0 File Offset: 0x000046E0
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(int A_1, int A_2)
	{
		if (4 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x000064E0 File Offset: 0x000046E0
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(uint A_1, int A_2)
	{
		if (4 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(int*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (int)A_1;
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x00006506 File Offset: 0x00004706
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(long A_1, int A_2)
	{
		if (8 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x00006506 File Offset: 0x00004706
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(ulong A_1, int A_2)
	{
		if (8 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(long*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = (long)A_1;
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x0000652C File Offset: 0x0000472C
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(float A_1, int A_2)
	{
		if (4 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(float*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x00006552 File Offset: 0x00004752
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(double A_1, int A_2)
	{
		if (8 + A_2 > this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB || A_2 < 0)
		{
			throw new ArgumentOutOfRangeException("startIndex");
		}
		*(double*)(this.djfSGGywnSsURVUlRBWnhgJnlrEu + A_2) = A_1;
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x0002757C File Offset: 0x0002577C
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

	// Token: 0x0600075C RID: 1884 RVA: 0x00027660 File Offset: 0x00025860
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

	// Token: 0x0600075D RID: 1885 RVA: 0x00006578 File Offset: 0x00004778
	public unsafe void nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		this.nwgYbISDqWDditzpTSFUMDUHtvJr((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x00027740 File Offset: 0x00025940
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

	// Token: 0x0600075F RID: 1887 RVA: 0x000277B8 File Offset: 0x000259B8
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

	// Token: 0x06000760 RID: 1888 RVA: 0x0000658C File Offset: 0x0000478C
	public unsafe int bxlaxIYLzMyGWhySzArSlnoYwYwg(IntPtr A_1, int A_2, int A_3, int A_4 = 0, int A_5 = 0)
	{
		return this.bxlaxIYLzMyGWhySzArSlnoYwYwg((byte*)(void*)A_1, A_2, A_3, A_4, A_5);
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0002782C File Offset: 0x00025A2C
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

	// Token: 0x06000762 RID: 1890 RVA: 0x000065A0 File Offset: 0x000047A0
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		if (this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB == 0)
		{
			return;
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.cTsZVHeGFRloLVNXgDaHfncojlaCb(this.djfSGGywnSsURVUlRBWnhgJnlrEu, this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB);
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00027880 File Offset: 0x00025A80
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

	// Token: 0x06000764 RID: 1892 RVA: 0x000278D0 File Offset: 0x00025AD0
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		string text = "";
		for (int i = 0; i < this.JFGgnlDwYvvzdbhYFJLvAGokmNyJB; i++)
		{
			text = text + this.dCwduaCKqnqpfzhjLdBhcVyRiFfV(i).ToString("x2") + " ";
		}
		return text;
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x000065BC File Offset: 0x000047BC
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00027918 File Offset: 0x00025B18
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

	// Token: 0x06000767 RID: 1895 RVA: 0x000065CB File Offset: 0x000047CB
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		this.GoEtwSwqvLfbMLPnJNtuwbpkDMmbA();
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x000065E5 File Offset: 0x000047E5
	public unsafe static IntPtr WfGEyvRiPjxUePHmWkSVlGagAHSW(dduBHlJXUiGMCRwcBCxrhdRsxrypA A_0)
	{
		if (A_0 == null)
		{
			return IntPtr.Zero;
		}
		return (IntPtr)((void*)A_0.djfSGGywnSsURVUlRBWnhgJnlrEu);
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x000065FB File Offset: 0x000047FB
	public unsafe static void* WfGEyvRiPjxUePHmWkSVlGagAHSW(dduBHlJXUiGMCRwcBCxrhdRsxrypA A_0)
	{
		if (A_0 == null)
		{
			return null;
		}
		return (void*)A_0.djfSGGywnSsURVUlRBWnhgJnlrEu;
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x00027948 File Offset: 0x00025B48
	public static bool jMisBpdWBJhxREBTuBDWCZMAvaxfA(dduBHlJXUiGMCRwcBCxrhdRsxrypA A_0, dduBHlJXUiGMCRwcBCxrhdRsxrypA A_1)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException("destination");
		}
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

	// Token: 0x04000806 RID: 2054
	private unsafe byte* djfSGGywnSsURVUlRBWnhgJnlrEu;

	// Token: 0x04000807 RID: 2055
	private int JFGgnlDwYvvzdbhYFJLvAGokmNyJB;

	// Token: 0x04000808 RID: 2056
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}

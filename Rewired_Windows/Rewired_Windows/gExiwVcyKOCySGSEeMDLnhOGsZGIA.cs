using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Rewired.Utils;

// Token: 0x020000DD RID: 221
[DefaultMember("Item")]
internal class gExiwVcyKOCySGSEeMDLnhOGsZGIA : IEnumerable<byte>, IDisposable, IEnumerable
{
	// Token: 0x17000170 RID: 368
	// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00006D39 File Offset: 0x00004F39
	public int TfcoITEHymUuFoVrUrTpUjHRPjEI
	{
		get
		{
			return this.nTAcykZjRrYDXiXDLlmxJjabApTF;
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00006D41 File Offset: 0x00004F41
	public bool mfzThJBopfpfZsHnazMrDDYERenR
	{
		get
		{
			return this.nTAcykZjRrYDXiXDLlmxJjabApTF <= 0 || this.djfSGGywnSsURVUlRBWnhgJnlrEu != null;
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x060007F5 RID: 2037 RVA: 0x00006D5B File Offset: 0x00004F5B
	// (set) Token: 0x060007F6 RID: 2038 RVA: 0x00006D79 File Offset: 0x00004F79
	public unsafe byte HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
			{
				throw new IndexOutOfRangeException();
			}
			return this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1];
		}
		set
		{
			if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
			{
				throw new IndexOutOfRangeException();
			}
			this.djfSGGywnSsURVUlRBWnhgJnlrEu[A_1] = value;
		}
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x00006D98 File Offset: 0x00004F98
	public gExiwVcyKOCySGSEeMDLnhOGsZGIA(int A_1)
	{
		this.cYNdcYIKkhRNrLhcVGWXnPGqABrWA(A_1);
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x00006DA7 File Offset: 0x00004FA7
	public unsafe gExiwVcyKOCySGSEeMDLnhOGsZGIA(params byte[] A_1)
		: this(A_1.Length)
	{
		Marshal.Copy(A_1, 0, (IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1.Length);
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00006DC7 File Offset: 0x00004FC7
	public gExiwVcyKOCySGSEeMDLnhOGsZGIA(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1)
		: this(A_1.nTAcykZjRrYDXiXDLlmxJjabApTF)
	{
		A_1.cQvLbnMpDzvhEinYNNuAgDCgbnsEA(this, 0, A_1.nTAcykZjRrYDXiXDLlmxJjabApTF, true);
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00006DE5 File Offset: 0x00004FE5
	public unsafe gExiwVcyKOCySGSEeMDLnhOGsZGIA(byte* A_1, int A_2)
		: this(A_2)
	{
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(A_1, this.djfSGGywnSsURVUlRBWnhgJnlrEu, 0, 0, A_2);
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00028E88 File Offset: 0x00027088
	public unsafe bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(byte* A_1, int A_2, int A_3, int A_4, bool A_5 = true)
	{
		if (A_1 == null)
		{
			if (A_5)
			{
				throw new ArgumentNullException("destination");
			}
			return false;
		}
		else if (A_3 < 0 || A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_3 >= A_2)
		{
			if (A_5)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_4 <= 0 || A_4 > this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_4 > A_2)
		{
			if (A_5)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return false;
		}
		else
		{
			int num = A_4 + A_3;
			if (num < this.nTAcykZjRrYDXiXDLlmxJjabApTF && num < A_2)
			{
				return jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_3, A_3, A_4);
			}
			if (A_5)
			{
				throw new ArgumentOutOfRangeException("startIndex + length must be < Length of either array");
			}
			return false;
		}
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00006DFE File Offset: 0x00004FFE
	public bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1, int A_2, int A_3, bool A_4 = true)
	{
		if (A_1 != null)
		{
			return this.cQvLbnMpDzvhEinYNNuAgDCgbnsEA(A_1.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1.nTAcykZjRrYDXiXDLlmxJjabApTF, A_2, A_3, A_4);
		}
		if (A_4)
		{
			throw new ArgumentNullException("destination");
		}
		return false;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00028F28 File Offset: 0x00027128
	public unsafe bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(byte[] A_1, int A_2, int A_3, bool A_4 = true)
	{
		if (A_1 == null)
		{
			if (A_4)
			{
				throw new ArgumentNullException("destination");
			}
			return false;
		}
		else if (A_2 < 0 || A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_2 >= A_1.Length)
		{
			if (A_4)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_3 <= 0 || A_3 > this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_3 > A_1.Length)
		{
			if (A_4)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return false;
		}
		else
		{
			int num = A_3 + A_2;
			if (num < this.nTAcykZjRrYDXiXDLlmxJjabApTF && num < A_1.Length)
			{
				return NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_2, A_2, A_3, A_4);
			}
			if (A_4)
			{
				throw new ArgumentOutOfRangeException("startIndex + length must be < Length of either array");
			}
			return false;
		}
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00028FCC File Offset: 0x000271CC
	public unsafe bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(byte* A_1, int A_2, int A_3, int A_4, int A_5, bool A_6 = true)
	{
		if (A_1 == null)
		{
			if (A_6)
			{
				throw new ArgumentNullException("destination");
			}
			return false;
		}
		else if (A_3 < 0 || A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			if (A_6)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_4 < 0 || A_4 >= A_2)
		{
			if (A_6)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_5 <= 0 || A_5 > this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_5 > A_2)
		{
			if (A_6)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return false;
		}
		else if (A_5 + A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			if (A_6)
			{
				throw new ArgumentOutOfRangeException("sourceStartIndex + length must be < source.Length");
			}
			return false;
		}
		else
		{
			if (A_5 + A_4 < A_2)
			{
				return jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_3, A_4, A_5);
			}
			if (A_6)
			{
				throw new ArgumentOutOfRangeException("destinationStartIndex + length must be < destination.Length");
			}
			return false;
		}
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00006E2A File Offset: 0x0000502A
	public bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1, int A_2, int A_3, int A_4, bool A_5 = true)
	{
		if (A_1 != null)
		{
			return this.cQvLbnMpDzvhEinYNNuAgDCgbnsEA(A_1.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1.nTAcykZjRrYDXiXDLlmxJjabApTF, A_2, A_3, A_4, A_5);
		}
		if (A_5)
		{
			throw new ArgumentNullException("destination");
		}
		return false;
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00029094 File Offset: 0x00027294
	public unsafe bool cQvLbnMpDzvhEinYNNuAgDCgbnsEA(byte[] A_1, int A_2, int A_3, int A_4, bool A_5 = true)
	{
		if (A_1 == null)
		{
			if (A_5)
			{
				throw new ArgumentNullException("destination");
			}
			return false;
		}
		else if (A_2 < 0 || A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			if (A_5)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_3 < 0 || A_3 >= A_1.Length)
		{
			if (A_5)
			{
				throw new IndexOutOfRangeException("startIndex");
			}
			return false;
		}
		else if (A_4 <= 0 || A_4 > this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_4 > A_1.Length)
		{
			if (A_5)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return false;
		}
		else if (A_4 + A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			if (A_5)
			{
				throw new ArgumentOutOfRangeException("sourceStartIndex + length must be < source.Length");
			}
			return false;
		}
		else
		{
			if (A_4 + A_3 < A_1.Length)
			{
				return NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_2, A_3, A_4, A_5);
			}
			if (A_5)
			{
				throw new ArgumentOutOfRangeException("destinationStartIndex + length must be < destination.Length");
			}
			return false;
		}
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x00029164 File Offset: 0x00027364
	public unsafe bool iovqqCEciabznUbiuHzqkgYiuasj(byte* A_1, int A_2, int A_3, int A_4)
	{
		if (A_1 == null)
		{
			return false;
		}
		if (A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_3 >= A_2)
		{
			return false;
		}
		if (A_3 < 0)
		{
			A_3 = 0;
		}
		int num = A_4 + A_3;
		if (num >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			A_4 = this.nTAcykZjRrYDXiXDLlmxJjabApTF - A_3;
		}
		if (num >= A_2)
		{
			A_4 = A_2 - A_3;
		}
		return A_4 > 0 && jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_3, A_3, A_4);
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x00006E58 File Offset: 0x00005058
	public bool iovqqCEciabznUbiuHzqkgYiuasj(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1, int A_2, int A_3)
	{
		return A_1 != null && this.iovqqCEciabznUbiuHzqkgYiuasj(A_1.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1.nTAcykZjRrYDXiXDLlmxJjabApTF, A_2, A_3);
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x000291C4 File Offset: 0x000273C4
	public unsafe bool iovqqCEciabznUbiuHzqkgYiuasj(byte[] A_1, int A_2, int A_3)
	{
		if (A_1 == null)
		{
			return false;
		}
		if (A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF || A_2 >= A_1.Length)
		{
			return false;
		}
		if (A_2 < 0)
		{
			A_2 = 0;
		}
		int num = A_3 + A_2;
		if (num >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			A_3 = this.nTAcykZjRrYDXiXDLlmxJjabApTF - A_2;
		}
		if (num >= A_1.Length)
		{
			A_3 = A_1.Length - A_2;
		}
		return A_3 > 0 && NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_2, A_2, A_3, false);
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x0002922C File Offset: 0x0002742C
	public unsafe bool iovqqCEciabznUbiuHzqkgYiuasj(byte* A_1, int A_2, int A_3, int A_4, int A_5)
	{
		if (A_1 == null)
		{
			return false;
		}
		if (A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			return false;
		}
		if (A_4 >= A_2)
		{
			return false;
		}
		if (A_3 < 0)
		{
			A_3 = 0;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_5 + A_3 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			A_5 = this.nTAcykZjRrYDXiXDLlmxJjabApTF - A_3;
		}
		if (A_5 + A_4 >= A_2)
		{
			A_5 = A_2 - A_4;
		}
		return A_5 > 0 && jdPxOBYUTPGnJQyGEPTRJoQwqlTP.eUZhIBQoxHVnmDpPtccEqPDGZkek(this.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1, A_3, A_4, A_5);
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00006E73 File Offset: 0x00005073
	public bool iovqqCEciabznUbiuHzqkgYiuasj(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1, int A_2, int A_3, int A_4)
	{
		return A_1 != null && this.iovqqCEciabznUbiuHzqkgYiuasj(A_1.djfSGGywnSsURVUlRBWnhgJnlrEu, A_1.nTAcykZjRrYDXiXDLlmxJjabApTF, A_2, A_3, A_4);
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x000292A0 File Offset: 0x000274A0
	public unsafe bool iovqqCEciabznUbiuHzqkgYiuasj(byte[] A_1, int A_2, int A_3, int A_4)
	{
		if (A_1 == null)
		{
			return false;
		}
		if (A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			return false;
		}
		if (A_3 >= A_1.Length)
		{
			return false;
		}
		if (A_2 < 0)
		{
			A_2 = 0;
		}
		if (A_3 < 0)
		{
			A_3 = 0;
		}
		if (A_4 + A_2 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			A_4 = this.nTAcykZjRrYDXiXDLlmxJjabApTF - A_2;
		}
		if (A_4 + A_3 >= A_1.Length)
		{
			A_4 = A_1.Length - A_3;
		}
		return A_4 > 0 && NativeTools.CopyMemory((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu), A_1, A_2, A_3, A_4, false);
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00006E90 File Offset: 0x00005090
	public void FMcBEpixbvEpdPvUiiKhIKlaZpIAB(int A_1)
	{
		if (A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("length must be >= 0");
		}
		if (this.nTAcykZjRrYDXiXDLlmxJjabApTF == A_1)
		{
			return;
		}
		this.cYNdcYIKkhRNrLhcVGWXnPGqABrWA(A_1);
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00006EB2 File Offset: 0x000050B2
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		if (this.nTAcykZjRrYDXiXDLlmxJjabApTF == 0)
		{
			return;
		}
		if (this.djfSGGywnSsURVUlRBWnhgJnlrEu == null)
		{
			return;
		}
		jdPxOBYUTPGnJQyGEPTRJoQwqlTP.cTsZVHeGFRloLVNXgDaHfncojlaCb(this.djfSGGywnSsURVUlRBWnhgJnlrEu, this.nTAcykZjRrYDXiXDLlmxJjabApTF);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00029318 File Offset: 0x00027518
	private unsafe void cYNdcYIKkhRNrLhcVGWXnPGqABrWA(int A_1)
	{
		if (A_1 == this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
			return;
		}
		if (this.nTAcykZjRrYDXiXDLlmxJjabApTF > 0)
		{
			this.nErceSJfsBmTuUNsIAJyEtaAaJVOA();
		}
		this.djfSGGywnSsURVUlRBWnhgJnlrEu = (byte*)(void*)Marshal.AllocHGlobal(A_1);
		if (this.djfSGGywnSsURVUlRBWnhgJnlrEu == null)
		{
			throw new Exception("Could not allocate memory for array.");
		}
		this.nTAcykZjRrYDXiXDLlmxJjabApTF = A_1;
		this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00006ED9 File Offset: 0x000050D9
	private unsafe void nErceSJfsBmTuUNsIAJyEtaAaJVOA()
	{
		if (this.djfSGGywnSsURVUlRBWnhgJnlrEu != null)
		{
			Marshal.FreeHGlobal((IntPtr)((void*)this.djfSGGywnSsURVUlRBWnhgJnlrEu));
		}
		this.djfSGGywnSsURVUlRBWnhgJnlrEu = null;
		this.nTAcykZjRrYDXiXDLlmxJjabApTF = 0;
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00006F04 File Offset: 0x00005104
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00029378 File Offset: 0x00027578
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

	// Token: 0x0600080D RID: 2061 RVA: 0x00006F13 File Offset: 0x00005113
	protected void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		this.nErceSJfsBmTuUNsIAJyEtaAaJVOA();
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00006F1B File Offset: 0x0000511B
	public IEnumerator<byte> GetEnumerator()
	{
		return new gExiwVcyKOCySGSEeMDLnhOGsZGIA.EQinJkGpBaNEgFZsOxfctdTWeoET(this);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00006F1B File Offset: 0x0000511B
	IEnumerator IEnumerable.GetEnumerator()
	{
		return new gExiwVcyKOCySGSEeMDLnhOGsZGIA.EQinJkGpBaNEgFZsOxfctdTWeoET(this);
	}

	// Token: 0x04000825 RID: 2085
	private int nTAcykZjRrYDXiXDLlmxJjabApTF;

	// Token: 0x04000826 RID: 2086
	private unsafe byte* djfSGGywnSsURVUlRBWnhgJnlrEu;

	// Token: 0x020000DE RID: 222
	private struct EQinJkGpBaNEgFZsOxfctdTWeoET : IEnumerator<byte>, IDisposable, IEnumerator
	{
		// Token: 0x06000810 RID: 2064 RVA: 0x00006F28 File Offset: 0x00005128
		public EQinJkGpBaNEgFZsOxfctdTWeoET(gExiwVcyKOCySGSEeMDLnhOGsZGIA A_1)
		{
			this.ByfztPesaiWcvTLTksLxuZTPBBzb = A_1;
			this.YBBfeaZmyLiYxIxIskpelZCOjzdC = -1;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00006F38 File Offset: 0x00005138
		public byte hIUzceRccpFAYrMSveMhNoCfeeWeA
		{
			get
			{
				return this.ByfztPesaiWcvTLTksLxuZTPBBzb.BcbHhTxAsuGccdDLVyUXLQVugytY(this.YBBfeaZmyLiYxIxIskpelZCOjzdC);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00006F4B File Offset: 0x0000514B
		object IEnumerator.Current
		{
			get
			{
				return this.ByfztPesaiWcvTLTksLxuZTPBBzb.BcbHhTxAsuGccdDLVyUXLQVugytY(this.YBBfeaZmyLiYxIxIskpelZCOjzdC);
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00002987 File Offset: 0x00000B87
		public void Dispose()
		{
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00006F63 File Offset: 0x00005163
		public bool MoveNext()
		{
			if (this.YBBfeaZmyLiYxIxIskpelZCOjzdC >= this.ByfztPesaiWcvTLTksLxuZTPBBzb.nTAcykZjRrYDXiXDLlmxJjabApTF - 1)
			{
				return false;
			}
			this.YBBfeaZmyLiYxIxIskpelZCOjzdC++;
			return true;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00006F8B File Offset: 0x0000518B
		public void Reset()
		{
			this.YBBfeaZmyLiYxIxIskpelZCOjzdC = 0;
		}

		// Token: 0x04000827 RID: 2087
		private gExiwVcyKOCySGSEeMDLnhOGsZGIA ByfztPesaiWcvTLTksLxuZTPBBzb;

		// Token: 0x04000828 RID: 2088
		private int YBBfeaZmyLiYxIxIskpelZCOjzdC;
	}
}

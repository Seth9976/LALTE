using System;

// Token: 0x020000DC RID: 220
internal class TrNGKqnfbhqWZMHupmyPutnDUhAx : IDisposable
{
	// Token: 0x1700016D RID: 365
	// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00006C78 File Offset: 0x00004E78
	public int oDmsHpejXSfKvICsNIsHCRzqRwpJ
	{
		get
		{
			return this.WtQBRZvZvGihTGdpCtkXDmerQGbK;
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00006C80 File Offset: 0x00004E80
	public int TfcoITEHymUuFoVrUrTpUjHRPjEI
	{
		get
		{
			return this.nTAcykZjRrYDXiXDLlmxJjabApTF;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00028948 File Offset: 0x00026B48
	public bool[] gMVPyYFKKSyOuMYHNljEOBzMqPHm
	{
		get
		{
			bool[] array;
			if ((array = this.mPzZcDPRAjMVCcyTWeuqZFNtbHjAA) == null)
			{
				array = (this.mPzZcDPRAjMVCcyTWeuqZFNtbHjAA = new bool[this.WtQBRZvZvGihTGdpCtkXDmerQGbK]);
			}
			return array;
		}
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00028974 File Offset: 0x00026B74
	public TrNGKqnfbhqWZMHupmyPutnDUhAx(int A_1, int A_2)
	{
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (A_2 <= 0)
		{
			throw new ArgumentOutOfRangeException("entryBitSize");
		}
		this.nTAcykZjRrYDXiXDLlmxJjabApTF = A_1;
		this.WtQBRZvZvGihTGdpCtkXDmerQGbK = A_2;
		int num = A_1 * A_2;
		int num2 = num / 8 + ((num % 8 != 0) ? 1 : 0);
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new dduBHlJXUiGMCRwcBCxrhdRsxrypA(num2);
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x000289D4 File Offset: 0x00026BD4
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, byte* A_2, int A_3)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			throw new IndexOutOfRangeException("index");
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (A_3 < this.WtQBRZvZvGihTGdpCtkXDmerQGbK)
		{
			throw new Exception("Buffer is too small to hold the data. Must be at least " + this.WtQBRZvZvGihTGdpCtkXDmerQGbK.ToString() + " bits.");
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < this.WtQBRZvZvGihTGdpCtkXDmerQGbK; i++)
		{
			int num3;
			byte b;
			this.qUGdbwNWyVVnusfNVaQGoIzcdkBF(A_1, i, out num3, out b);
			A_2[i] = (this.YjadBOIlTiEaBVPOJePjmMblCvBY.PxYHmjnNWFVBNRzOXPADqFFHycNw(num3, b) ? ((byte)((int)A_2[num] | (1 << num2))) : ((byte)((int)A_2[num] & ~(1 << num2))));
			num2++;
			if (num2 >= 8)
			{
				num++;
				num2 = 0;
			}
		}
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x00006C88 File Offset: 0x00004E88
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, IntPtr A_2, int A_3)
	{
		if (A_2 == IntPtr.Zero)
		{
			throw new ArgumentNullException("buffer");
		}
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, (byte*)(void*)A_2, A_3);
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x00028A94 File Offset: 0x00026C94
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out byte A_2)
	{
		byte b = 0;
		byte* ptr = &b;
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, ptr, 64);
		A_2 = b;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00028AB4 File Offset: 0x00026CB4
	public void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out sbyte A_2)
	{
		byte b;
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, out b);
		A_2 = (sbyte)b;
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00028AD0 File Offset: 0x00026CD0
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out short A_2)
	{
		short num = 0;
		byte* ptr = (byte*)(&num);
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, ptr, 64);
		A_2 = num;
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00028AF0 File Offset: 0x00026CF0
	public void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out ushort A_2)
	{
		short num;
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, out num);
		A_2 = (ushort)num;
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00028B0C File Offset: 0x00026D0C
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out int A_2)
	{
		int num = 0;
		byte* ptr = (byte*)(&num);
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, ptr, 64);
		A_2 = num;
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00028B2C File Offset: 0x00026D2C
	public void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out uint A_2)
	{
		int num;
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, out num);
		A_2 = (uint)num;
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00028B48 File Offset: 0x00026D48
	public unsafe void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out long A_2)
	{
		long num = 0L;
		byte* ptr = (byte*)(&num);
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, ptr, 64);
		A_2 = num;
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00028B6C File Offset: 0x00026D6C
	public void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, out ulong A_2)
	{
		long num;
		this.GywMuIIDSpvCbygKUXDNaSTjqUsv(A_1, out num);
		A_2 = (ulong)num;
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00028B88 File Offset: 0x00026D88
	public void GywMuIIDSpvCbygKUXDNaSTjqUsv(int A_1, bool[] A_2)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			throw new IndexOutOfRangeException("index");
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException("valueBuffer");
		}
		if (A_2.Length < this.WtQBRZvZvGihTGdpCtkXDmerQGbK)
		{
			throw new Exception("valueBuffer.Length must be >= " + this.WtQBRZvZvGihTGdpCtkXDmerQGbK.ToString());
		}
		for (int i = 0; i < this.WtQBRZvZvGihTGdpCtkXDmerQGbK; i++)
		{
			int num;
			byte b;
			this.qUGdbwNWyVVnusfNVaQGoIzcdkBF(A_1, i, out num, out b);
			A_2[i] = this.YjadBOIlTiEaBVPOJePjmMblCvBY.PxYHmjnNWFVBNRzOXPADqFFHycNw(num, b);
		}
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00028C14 File Offset: 0x00026E14
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, byte* A_2, int A_3)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			throw new IndexOutOfRangeException("index");
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (A_3 <= 0)
		{
			throw new Exception("bufferSize must be >= 0");
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < this.WtQBRZvZvGihTGdpCtkXDmerQGbK; i++)
		{
			int num3;
			byte b;
			this.qUGdbwNWyVVnusfNVaQGoIzcdkBF(A_1, i, out num3, out b);
			bool flag = i < A_3 && ((int)A_2[num] & (1 << num2)) != 0;
			this.YjadBOIlTiEaBVPOJePjmMblCvBY.zpImEztlbmJFIHORIfbHEQHggCPeA(num3, b, flag);
			num2++;
			if (num2 >= 8)
			{
				num++;
				num2 = 0;
			}
		}
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00006CB0 File Offset: 0x00004EB0
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, IntPtr A_2, int A_3)
	{
		if (A_2 == IntPtr.Zero)
		{
			throw new ArgumentNullException("buffer");
		}
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, (byte*)(void*)A_2, A_3);
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x00028CB4 File Offset: 0x00026EB4
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, byte A_2)
	{
		byte* ptr = &A_2;
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, ptr, 8);
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x00006CD8 File Offset: 0x00004ED8
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, sbyte A_2)
	{
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, (byte)A_2);
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x00028CD0 File Offset: 0x00026ED0
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, short A_2)
	{
		byte* ptr = (byte*)(&A_2);
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, ptr, 16);
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00006CE3 File Offset: 0x00004EE3
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, ushort A_2)
	{
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, (short)A_2);
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00028CEC File Offset: 0x00026EEC
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, int A_2)
	{
		byte* ptr = (byte*)(&A_2);
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, ptr, 32);
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00006CEE File Offset: 0x00004EEE
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, uint A_2)
	{
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, (int)A_2);
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00028D08 File Offset: 0x00026F08
	public unsafe void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, long A_2)
	{
		byte* ptr = (byte*)(&A_2);
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, ptr, 64);
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x00006CF8 File Offset: 0x00004EF8
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, ulong A_2)
	{
		this.axwYOWvrJIKuWrAclhSbZIxoLtoJ(A_1, (long)A_2);
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00028D24 File Offset: 0x00026F24
	public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, bool[] A_2)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			throw new IndexOutOfRangeException("index");
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException("valueBuffer");
		}
		if (A_2.Length < this.WtQBRZvZvGihTGdpCtkXDmerQGbK)
		{
			throw new Exception("valueBuffer.Length must be >= " + this.WtQBRZvZvGihTGdpCtkXDmerQGbK.ToString());
		}
		for (int i = 0; i < this.WtQBRZvZvGihTGdpCtkXDmerQGbK; i++)
		{
			int num;
			byte b;
			this.qUGdbwNWyVVnusfNVaQGoIzcdkBF(A_1, i, out num, out b);
			this.YjadBOIlTiEaBVPOJePjmMblCvBY.zpImEztlbmJFIHORIfbHEQHggCPeA(num, b, A_2[i]);
		}
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x00028DB0 File Offset: 0x00026FB0
	private void qUGdbwNWyVVnusfNVaQGoIzcdkBF(int A_1, int A_2, out int A_3, out byte A_4)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF)
		{
			throw new IndexOutOfRangeException("entryIndex");
		}
		if (A_2 < 0 || A_2 >= this.WtQBRZvZvGihTGdpCtkXDmerQGbK)
		{
			throw new ArgumentOutOfRangeException("bitOffset");
		}
		int num = A_1 * this.WtQBRZvZvGihTGdpCtkXDmerQGbK + A_2;
		A_3 = num / this.WtQBRZvZvGihTGdpCtkXDmerQGbK;
		A_4 = (byte)(num - A_3 * this.WtQBRZvZvGihTGdpCtkXDmerQGbK);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00028E14 File Offset: 0x00027014
	private int wgbdeMJDVwHwnBafdymYgEvZKgkr(int A_1, out byte A_2)
	{
		if (A_1 < 0 || A_1 >= this.nTAcykZjRrYDXiXDLlmxJjabApTF * this.WtQBRZvZvGihTGdpCtkXDmerQGbK)
		{
			throw new IndexOutOfRangeException("bitIndex");
		}
		int num = A_1 / this.WtQBRZvZvGihTGdpCtkXDmerQGbK;
		A_2 = (byte)(A_1 - num * this.WtQBRZvZvGihTGdpCtkXDmerQGbK);
		return num;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00006D02 File Offset: 0x00004F02
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00028E58 File Offset: 0x00027058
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

	// Token: 0x060007F2 RID: 2034 RVA: 0x00006D11 File Offset: 0x00004F11
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1 && this.YjadBOIlTiEaBVPOJePjmMblCvBY != null)
		{
			this.YjadBOIlTiEaBVPOJePjmMblCvBY.Dispose();
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x04000820 RID: 2080
	private readonly dduBHlJXUiGMCRwcBCxrhdRsxrypA YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x04000821 RID: 2081
	private bool[] mPzZcDPRAjMVCcyTWeuqZFNtbHjAA;

	// Token: 0x04000822 RID: 2082
	protected readonly int WtQBRZvZvGihTGdpCtkXDmerQGbK;

	// Token: 0x04000823 RID: 2083
	protected readonly int nTAcykZjRrYDXiXDLlmxJjabApTF;

	// Token: 0x04000824 RID: 2084
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}

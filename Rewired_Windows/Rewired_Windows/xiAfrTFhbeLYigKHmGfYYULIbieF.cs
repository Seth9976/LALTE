using System;
using Rewired.Utils;

// Token: 0x020000D8 RID: 216
internal class xiAfrTFhbeLYigKHmGfYYULIbieF : IDisposable
{
	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000798 RID: 1944 RVA: 0x0000695B File Offset: 0x00004B5B
	public int DvJJomexiQUIeJemhhaWJNuXoKdV
	{
		get
		{
			return this.KXbFxfsByJyubqZfLUjWcLHjURRk;
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000799 RID: 1945 RVA: 0x00006963 File Offset: 0x00004B63
	public int aJiggHIhPRLKpJTeiUKFcRCbEAGI
	{
		get
		{
			return this.oQgOEjJBAOxjowBUApeKiCNNNTFV;
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x0600079A RID: 1946 RVA: 0x0000696B File Offset: 0x00004B6B
	public bool fTUzejLYYfOEUQPzTOpjORQkUKeU
	{
		get
		{
			return this.CCloYCTOjJXVllviacUNKaIlYDmi;
		}
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00006973 File Offset: 0x00004B73
	public xiAfrTFhbeLYigKHmGfYYULIbieF(int A_1)
	{
		this.KXbFxfsByJyubqZfLUjWcLHjURRk = A_1;
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException("sizeInBytes");
		}
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new dduBHlJXUiGMCRwcBCxrhdRsxrypA(A_1);
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x000280A8 File Offset: 0x000262A8
	public unsafe int nwgYbISDqWDditzpTSFUMDUHtvJr(byte* A_1, int A_2, int A_3, out int A_4, out uint A_5)
	{
		A_4 = (int)this.nmBsLarPMvnbYsRISnKvyxmXrXGg;
		A_5 = this.FhvKQWRCUVZOvglDtrWJmBuvBfHy;
		if (A_1 == null || A_2 <= 0 || A_3 <= 0)
		{
			return 0;
		}
		if (A_3 > A_2)
		{
			A_3 = A_2;
		}
		int num = this.YjadBOIlTiEaBVPOJePjmMblCvBY.bxlaxIYLzMyGWhySzArSlnoYwYwg(A_1, A_2, A_3, (int)this.nmBsLarPMvnbYsRISnKvyxmXrXGg, 0);
		if (num == 0)
		{
			return 0;
		}
		if (num < A_3)
		{
			num += this.YjadBOIlTiEaBVPOJePjmMblCvBY.bxlaxIYLzMyGWhySzArSlnoYwYwg(A_1 + num, A_2 - num, A_3 - num, 0, 0);
		}
		this.UmlxScoMehtsInKwgElkdPkIJGxc(num);
		return num;
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0000699D File Offset: 0x00004B9D
	public unsafe int nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, int A_3, out int A_4, out uint A_5)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0 || A_3 <= 0)
		{
			A_4 = (int)this.nmBsLarPMvnbYsRISnKvyxmXrXGg;
			A_5 = this.FhvKQWRCUVZOvglDtrWJmBuvBfHy;
			return 0;
		}
		return this.nwgYbISDqWDditzpTSFUMDUHtvJr((byte*)(void*)A_1, A_2, A_3, out A_4, out A_5);
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x00028120 File Offset: 0x00026320
	public unsafe int nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1, int A_2, out int A_3, out uint A_4)
	{
		if (A_1 == null || A_2 <= 0)
		{
			A_3 = (int)this.nmBsLarPMvnbYsRISnKvyxmXrXGg;
			A_4 = this.FhvKQWRCUVZOvglDtrWJmBuvBfHy;
			return 0;
		}
		byte* ptr;
		if (A_1 == null || A_1.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &A_1[0];
		}
		return this.nwgYbISDqWDditzpTSFUMDUHtvJr(ptr, A_1.Length, A_2, out A_3, out A_4);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00028170 File Offset: 0x00026370
	public unsafe int nwgYbISDqWDditzpTSFUMDUHtvJr(byte* A_1, int A_2, int A_3)
	{
		int num;
		uint num2;
		return this.nwgYbISDqWDditzpTSFUMDUHtvJr(A_1, A_2, A_3, out num, out num2);
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x0002818C File Offset: 0x0002638C
	public int nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, int A_3)
	{
		int num;
		uint num2;
		return this.nwgYbISDqWDditzpTSFUMDUHtvJr(A_1, A_2, A_3, out num, out num2);
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x000281A8 File Offset: 0x000263A8
	public int nwgYbISDqWDditzpTSFUMDUHtvJr(byte[] A_1, int A_2)
	{
		int num;
		uint num2;
		return this.nwgYbISDqWDditzpTSFUMDUHtvJr(A_1, A_2, out num, out num2);
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x000281C4 File Offset: 0x000263C4
	public unsafe int GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte* A_1, int A_2, int A_3)
	{
		if (A_1 == null || A_2 <= 0 || A_3 <= 0 || this.oQgOEjJBAOxjowBUApeKiCNNNTFV == 0)
		{
			return 0;
		}
		if (A_3 > A_2)
		{
			A_3 = A_2;
		}
		if (A_3 > this.oQgOEjJBAOxjowBUApeKiCNNNTFV)
		{
			A_3 = this.oQgOEjJBAOxjowBUApeKiCNNNTFV;
		}
		int num = this.YjadBOIlTiEaBVPOJePjmMblCvBY.DOqPqtUSteGxrAOCksLoDbPNuFbI(A_1, A_2, A_3, (int)this.oJLFrHMXykFgUaTVeIzkTqTcdWpS, 0);
		if (num <= 0)
		{
			return 0;
		}
		if (num < A_3)
		{
			num += this.YjadBOIlTiEaBVPOJePjmMblCvBY.DOqPqtUSteGxrAOCksLoDbPNuFbI(A_1 + num, A_2 - num, A_3 - num, 0, 0);
		}
		this.uifTeRVonZezugcxuWzYuuyDkBBJA(num);
		return num;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x00028244 File Offset: 0x00026444
	public unsafe int GXiGCGCpRiqnkYPaBTGmAjPBzgur(byte[] A_1, int A_2)
	{
		if (A_1 == null || A_2 <= 0)
		{
			return 0;
		}
		byte* ptr;
		if (A_1 == null || A_1.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &A_1[0];
		}
		return this.GXiGCGCpRiqnkYPaBTGmAjPBzgur(ptr, A_1.Length, A_2);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x000069DB File Offset: 0x00004BDB
	public unsafe int GXiGCGCpRiqnkYPaBTGmAjPBzgur(IntPtr A_1, int A_2, int A_3)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0 || A_3 <= 0)
		{
			return 0;
		}
		return this.GXiGCGCpRiqnkYPaBTGmAjPBzgur((byte*)(void*)A_1, A_2, A_3);
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x00028280 File Offset: 0x00026480
	public unsafe int nFIUUePGzlAfTjJtrzszINywACRr(byte* A_1, int A_2, int A_3, int A_4)
	{
		if (A_1 == null || A_2 <= 0 || A_3 <= 0 || this.oQgOEjJBAOxjowBUApeKiCNNNTFV == 0 || A_4 < 0 || A_4 >= this.KXbFxfsByJyubqZfLUjWcLHjURRk)
		{
			return 0;
		}
		if (A_3 > A_2)
		{
			A_3 = A_2;
		}
		if (A_3 > this.oQgOEjJBAOxjowBUApeKiCNNNTFV)
		{
			A_3 = this.oQgOEjJBAOxjowBUApeKiCNNNTFV;
		}
		int num = this.YjadBOIlTiEaBVPOJePjmMblCvBY.DOqPqtUSteGxrAOCksLoDbPNuFbI(A_1, A_2, A_3, A_4, 0);
		if (num <= 0)
		{
			return 0;
		}
		if (num < A_3)
		{
			num += this.YjadBOIlTiEaBVPOJePjmMblCvBY.DOqPqtUSteGxrAOCksLoDbPNuFbI(A_1 + num, A_2 - num, A_3 - num, 0, 0);
		}
		return num;
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x00028304 File Offset: 0x00026504
	public unsafe int nFIUUePGzlAfTjJtrzszINywACRr(byte[] A_1, int A_2, int A_3)
	{
		if (A_1 == null || A_2 <= 0 || A_2 <= 0 || A_3 <= 0)
		{
			return 0;
		}
		byte* ptr;
		if (A_1 == null || A_1.Length == 0)
		{
			ptr = null;
		}
		else
		{
			ptr = &A_1[0];
		}
		return this.nFIUUePGzlAfTjJtrzszINywACRr(ptr, A_1.Length, A_2, A_3);
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x00006A02 File Offset: 0x00004C02
	public unsafe int nFIUUePGzlAfTjJtrzszINywACRr(IntPtr A_1, int A_2, int A_3, int A_4)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0 || A_3 <= 0 || A_4 <= 0)
		{
			return 0;
		}
		return this.nFIUUePGzlAfTjJtrzszINywACRr((byte*)(void*)A_1, A_2, A_3, A_4);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x00028348 File Offset: 0x00026548
	public bool mfzThJBopfpfZsHnazMrDDYERenR(int A_1, uint A_2)
	{
		if (A_1 < 0 || A_1 >= this.KXbFxfsByJyubqZfLUjWcLHjURRk)
		{
			return false;
		}
		if ((long)A_1 < this.nmBsLarPMvnbYsRISnKvyxmXrXGg)
		{
			if (A_2 == this.FhvKQWRCUVZOvglDtrWJmBuvBfHy)
			{
				return true;
			}
		}
		else if ((long)A_1 >= this.nmBsLarPMvnbYsRISnKvyxmXrXGg)
		{
			if (this.FhvKQWRCUVZOvglDtrWJmBuvBfHy == 0U)
			{
				return false;
			}
			if (this.FhvKQWRCUVZOvglDtrWJmBuvBfHy - 1U == A_2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x00006A30 File Offset: 0x00004C30
	public void TwWNlkfsBCbIPENOkwUuUfiAogeL()
	{
		this.nmBsLarPMvnbYsRISnKvyxmXrXGg = 0L;
		this.oJLFrHMXykFgUaTVeIzkTqTcdWpS = 0L;
		this.oQgOEjJBAOxjowBUApeKiCNNNTFV = 0;
		this.CCloYCTOjJXVllviacUNKaIlYDmi = false;
		this.FhvKQWRCUVZOvglDtrWJmBuvBfHy = 0U;
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0002839C File Offset: 0x0002659C
	private void UmlxScoMehtsInKwgElkdPkIJGxc(int A_1)
	{
		if (A_1 <= 0)
		{
			return;
		}
		int num = (int)this.nmBsLarPMvnbYsRISnKvyxmXrXGg;
		this.nmBsLarPMvnbYsRISnKvyxmXrXGg += (long)A_1;
		bool flag = false;
		if ((long)num < this.oJLFrHMXykFgUaTVeIzkTqTcdWpS)
		{
			if (this.nmBsLarPMvnbYsRISnKvyxmXrXGg > this.oJLFrHMXykFgUaTVeIzkTqTcdWpS)
			{
				flag = true;
			}
		}
		else if ((long)num > this.oJLFrHMXykFgUaTVeIzkTqTcdWpS)
		{
			if (this.nmBsLarPMvnbYsRISnKvyxmXrXGg - (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk > this.oJLFrHMXykFgUaTVeIzkTqTcdWpS)
			{
				flag = true;
			}
		}
		else if (this.oQgOEjJBAOxjowBUApeKiCNNNTFV > 0)
		{
			flag = true;
		}
		if (flag)
		{
			this.CCloYCTOjJXVllviacUNKaIlYDmi = true;
			this.oJLFrHMXykFgUaTVeIzkTqTcdWpS = this.nmBsLarPMvnbYsRISnKvyxmXrXGg;
			if (this.oJLFrHMXykFgUaTVeIzkTqTcdWpS >= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk)
			{
				this.oJLFrHMXykFgUaTVeIzkTqTcdWpS -= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk;
			}
		}
		if (this.nmBsLarPMvnbYsRISnKvyxmXrXGg >= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk)
		{
			this.nmBsLarPMvnbYsRISnKvyxmXrXGg -= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk;
			this.uGjuiFTnOIVhsaljhqVTVKTUlPAi();
		}
		this.oQgOEjJBAOxjowBUApeKiCNNNTFV = (int)MathTools.Clamp((long)this.oQgOEjJBAOxjowBUApeKiCNNNTFV + (long)A_1, 0L, (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk);
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x00028494 File Offset: 0x00026694
	private void uifTeRVonZezugcxuWzYuuyDkBBJA(int A_1)
	{
		if (A_1 <= 0)
		{
			return;
		}
		if (this.CCloYCTOjJXVllviacUNKaIlYDmi)
		{
			this.CCloYCTOjJXVllviacUNKaIlYDmi = false;
		}
		this.oJLFrHMXykFgUaTVeIzkTqTcdWpS += (long)A_1;
		if (this.oJLFrHMXykFgUaTVeIzkTqTcdWpS >= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk)
		{
			this.oJLFrHMXykFgUaTVeIzkTqTcdWpS -= (long)this.KXbFxfsByJyubqZfLUjWcLHjURRk;
		}
		long num = (long)this.oQgOEjJBAOxjowBUApeKiCNNNTFV - (long)A_1;
		this.oQgOEjJBAOxjowBUApeKiCNNNTFV = ((num < 0L) ? 0 : ((int)num));
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x00006A57 File Offset: 0x00004C57
	private void uGjuiFTnOIVhsaljhqVTVKTUlPAi()
	{
		if (this.FhvKQWRCUVZOvglDtrWJmBuvBfHy == 4294967295U)
		{
			this.FhvKQWRCUVZOvglDtrWJmBuvBfHy = 0U;
			return;
		}
		this.FhvKQWRCUVZOvglDtrWJmBuvBfHy += 1U;
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00006A78 File Offset: 0x00004C78
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x00028504 File Offset: 0x00026704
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

	// Token: 0x060007AF RID: 1967 RVA: 0x00006A87 File Offset: 0x00004C87
	protected void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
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

	// Token: 0x0400080C RID: 2060
	private readonly dduBHlJXUiGMCRwcBCxrhdRsxrypA YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x0400080D RID: 2061
	private readonly int KXbFxfsByJyubqZfLUjWcLHjURRk;

	// Token: 0x0400080E RID: 2062
	private long nmBsLarPMvnbYsRISnKvyxmXrXGg;

	// Token: 0x0400080F RID: 2063
	private long oJLFrHMXykFgUaTVeIzkTqTcdWpS;

	// Token: 0x04000810 RID: 2064
	private int oQgOEjJBAOxjowBUApeKiCNNNTFV;

	// Token: 0x04000811 RID: 2065
	private bool CCloYCTOjJXVllviacUNKaIlYDmi;

	// Token: 0x04000812 RID: 2066
	private uint FhvKQWRCUVZOvglDtrWJmBuvBfHy;

	// Token: 0x04000813 RID: 2067
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;
}

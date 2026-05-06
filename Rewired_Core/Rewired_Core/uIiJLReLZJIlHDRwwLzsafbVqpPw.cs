using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired;
using Rewired.Utils.Classes.Data;

// Token: 0x020000F7 RID: 247
internal class uIiJLReLZJIlHDRwwLzsafbVqpPw
{
	// Token: 0x1700028B RID: 651
	// (get) Token: 0x06000840 RID: 2112 RVA: 0x00017E7B File Offset: 0x0001607B
	public IList<InputAction> awgibQsNQkkwTbSqCHvQUOcPBDnq
	{
		get
		{
			return this.EbQzAGbMrjDnlbgBFJcBRDcvEtXe;
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06000841 RID: 2113 RVA: 0x00017E83 File Offset: 0x00016083
	public int tbbeFAaejACKtiQpBciUSBzLlIkuA
	{
		get
		{
			return this.yJaUdXcOavOdZtDyYFKRWetCUJdS;
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06000842 RID: 2114 RVA: 0x00017E8B File Offset: 0x0001608B
	public int nHeQDdgapjDlGtMsHeOFbFPCqZFr
	{
		get
		{
			return this.YqqlFBYqOtatwkcDBYffDtXJUIQK;
		}
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0004B298 File Offset: 0x00049498
	public uIiJLReLZJIlHDRwwLzsafbVqpPw(List<InputAction> A_1)
	{
		this.oEHiuRcydTQsiCWOBencDgmSyIOqA = new List<string>();
		this.bscedVFvGSPfSajjcsQkGiCRIGCSA = new List<int>();
		this.vLEHQZcdarDmRDnehGnWdtIXnAFfb = A_1.ToArray();
		this.yJaUdXcOavOdZtDyYFKRWetCUJdS = this.vLEHQZcdarDmRDnehGnWdtIXnAFfb.Length;
		int num = -1;
		for (int i = 0; i < this.yJaUdXcOavOdZtDyYFKRWetCUJdS; i++)
		{
			int id = this.vLEHQZcdarDmRDnehGnWdtIXnAFfb[i].id;
			if (id > num)
			{
				num = id;
			}
		}
		this.YqqlFBYqOtatwkcDBYffDtXJUIQK = num;
		this.UpnRBJBXHcpxLZBcJNvHImOQMbjI = new uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA[num + 1];
		for (int j = 0; j < this.yJaUdXcOavOdZtDyYFKRWetCUJdS; j++)
		{
			InputAction inputAction = this.vLEHQZcdarDmRDnehGnWdtIXnAFfb[j];
			this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[inputAction.id] = new uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA(inputAction, j);
		}
		this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA = new ADictionary<string, uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA>(this.yJaUdXcOavOdZtDyYFKRWetCUJdS, StringComparer.OrdinalIgnoreCase);
		for (int k = 0; k < this.yJaUdXcOavOdZtDyYFKRWetCUJdS; k++)
		{
			InputAction inputAction2 = this.vLEHQZcdarDmRDnehGnWdtIXnAFfb[k];
			try
			{
				this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA.Add(inputAction2.name, this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[inputAction2.id]);
			}
			catch
			{
				Logger.LogError("Duplicate Action name \"" + inputAction2.name + "\" found in Action list. Duplicate Action names are not allowed. If you have edited the data manually outside the Rewired Input Manager, remove any duplicate Actions.");
			}
		}
		this.EbQzAGbMrjDnlbgBFJcBRDcvEtXe = new ReadOnlyCollection<InputAction>(this.vLEHQZcdarDmRDnehGnWdtIXnAFfb);
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0004B3E0 File Offset: 0x000495E0
	public InputAction pUPiNUtjuwTnatUqXcHdmhDkfcIDA(string A_1, bool A_2 = false)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			return null;
		}
		uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA cCZEpvJbSriRZQUCKWHFuyUZgiiGA;
		if (!this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA.TryGetValue(A_1, out cCZEpvJbSriRZQUCKWHFuyUZgiiGA))
		{
			if (A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return null;
		}
		return cCZEpvJbSriRZQUCKWHFuyUZgiiGA.fPZzoKhgQfIIjgBiYIAwezBVbeACA;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00017E93 File Offset: 0x00016093
	public InputAction DnpnlQeETKPlXpmLGXkIHYrxDjKM(int A_1)
	{
		if (A_1 < 0)
		{
			return null;
		}
		if (A_1 > this.YqqlFBYqOtatwkcDBYffDtXJUIQK)
		{
			return null;
		}
		if (this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[A_1] == null)
		{
			return null;
		}
		return this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[A_1].fPZzoKhgQfIIjgBiYIAwezBVbeACA;
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00017EBF File Offset: 0x000160BF
	public InputAction hvhvqAplyNBnAjEIweuSVzcCIAlx(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.yJaUdXcOavOdZtDyYFKRWetCUJdS)
		{
			return null;
		}
		return this.vLEHQZcdarDmRDnehGnWdtIXnAFfb[A_1];
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0004B41C File Offset: 0x0004961C
	public int oduEuuzBeozCZJTpbQBXwPaWLmhB(string A_1, bool A_2 = false)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			return -1;
		}
		uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA cCZEpvJbSriRZQUCKWHFuyUZgiiGA;
		if (!this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA.TryGetValue(A_1, out cCZEpvJbSriRZQUCKWHFuyUZgiiGA))
		{
			if (A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return -1;
		}
		return cCZEpvJbSriRZQUCKWHFuyUZgiiGA.dhQPecCDwsWrrmBzPnbaDpQcxIsO;
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0004B458 File Offset: 0x00049658
	public int oduEuuzBeozCZJTpbQBXwPaWLmhB(int A_1, bool A_2 = false)
	{
		if (A_1 < 0 || A_1 > this.YqqlFBYqOtatwkcDBYffDtXJUIQK)
		{
			if (A_1 >= 0 && A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return -1;
		}
		uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA cCZEpvJbSriRZQUCKWHFuyUZgiiGA = this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[A_1];
		if (cCZEpvJbSriRZQUCKWHFuyUZgiiGA == null)
		{
			if (A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return -1;
		}
		return cCZEpvJbSriRZQUCKWHFuyUZgiiGA.dhQPecCDwsWrrmBzPnbaDpQcxIsO;
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x00017ED8 File Offset: 0x000160D8
	public bool oirkpidGrGGBVBwILhlOiBoRmAJx(string A_1, bool A_2 = false)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			return false;
		}
		if (!this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA.ContainsKey(A_1))
		{
			if (A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return false;
		}
		return true;
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x00017EFF File Offset: 0x000160FF
	public bool oirkpidGrGGBVBwILhlOiBoRmAJx(int A_1)
	{
		return A_1 >= 0 && A_1 <= this.YqqlFBYqOtatwkcDBYffDtXJUIQK && this.UpnRBJBXHcpxLZBcJNvHImOQMbjI[A_1] != null;
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x0004B4A4 File Offset: 0x000496A4
	public int mNNYTSkSpgdbvRduSGIPFrtWZXPT(string A_1, bool A_2 = false)
	{
		if (string.IsNullOrEmpty(A_1))
		{
			return -1;
		}
		uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA cCZEpvJbSriRZQUCKWHFuyUZgiiGA;
		if (!this.OFqlFBtZoOIvHMoDNtWoeAMFcMaKA.TryGetValue(A_1, out cCZEpvJbSriRZQUCKWHFuyUZgiiGA))
		{
			if (A_2)
			{
				this.bDFogemnLOYCUeZtcKktcmmqxMmc(A_1);
			}
			return -1;
		}
		return cCZEpvJbSriRZQUCKWHFuyUZgiiGA.NHvzsbMPCSvpkuzvqSnibRBvdYiN;
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x00017F1B File Offset: 0x0001611B
	private void bDFogemnLOYCUeZtcKktcmmqxMmc(string A_1)
	{
		if (this.oEHiuRcydTQsiCWOBencDgmSyIOqA.Contains(A_1))
		{
			return;
		}
		this.oEHiuRcydTQsiCWOBencDgmSyIOqA.Add(A_1);
		Logger.LogWarning("The Action \"" + A_1 + "\" does not exist. You can create Actions in the editor.");
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x00017F4D File Offset: 0x0001614D
	private void bDFogemnLOYCUeZtcKktcmmqxMmc(int A_1)
	{
		if (this.bscedVFvGSPfSajjcsQkGiCRIGCSA.Contains(A_1))
		{
			return;
		}
		this.bscedVFvGSPfSajjcsQkGiCRIGCSA.Add(A_1);
		Logger.LogWarning("No Action exists for Action Id " + A_1.ToString() + ". You can create Actions in the editor.");
	}

	// Token: 0x0400067D RID: 1661
	private InputAction[] vLEHQZcdarDmRDnehGnWdtIXnAFfb;

	// Token: 0x0400067E RID: 1662
	private ADictionary<string, uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA> OFqlFBtZoOIvHMoDNtWoeAMFcMaKA;

	// Token: 0x0400067F RID: 1663
	private uIiJLReLZJIlHDRwwLzsafbVqpPw.cCZEpvJbSriRZQUCKWHFuyUZgiiGA[] UpnRBJBXHcpxLZBcJNvHImOQMbjI;

	// Token: 0x04000680 RID: 1664
	private ReadOnlyCollection<InputAction> EbQzAGbMrjDnlbgBFJcBRDcvEtXe;

	// Token: 0x04000681 RID: 1665
	private int yJaUdXcOavOdZtDyYFKRWetCUJdS;

	// Token: 0x04000682 RID: 1666
	private int YqqlFBYqOtatwkcDBYffDtXJUIQK;

	// Token: 0x04000683 RID: 1667
	private List<string> oEHiuRcydTQsiCWOBencDgmSyIOqA;

	// Token: 0x04000684 RID: 1668
	private List<int> bscedVFvGSPfSajjcsQkGiCRIGCSA;

	// Token: 0x020000F8 RID: 248
	private class cCZEpvJbSriRZQUCKWHFuyUZgiiGA
	{
		// Token: 0x0600084E RID: 2126 RVA: 0x00017F85 File Offset: 0x00016185
		public cCZEpvJbSriRZQUCKWHFuyUZgiiGA(InputAction A_1, int A_2)
		{
			this.fPZzoKhgQfIIjgBiYIAwezBVbeACA = A_1;
			this.NHvzsbMPCSvpkuzvqSnibRBvdYiN = A_1.id;
			this.dhQPecCDwsWrrmBzPnbaDpQcxIsO = A_2;
		}

		// Token: 0x04000685 RID: 1669
		public readonly InputAction fPZzoKhgQfIIjgBiYIAwezBVbeACA;

		// Token: 0x04000686 RID: 1670
		public readonly int NHvzsbMPCSvpkuzvqSnibRBvdYiN;

		// Token: 0x04000687 RID: 1671
		public readonly int dhQPecCDwsWrrmBzPnbaDpQcxIsO;
	}
}

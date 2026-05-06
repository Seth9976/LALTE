using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Rewired;
using Rewired.Utils;

// Token: 0x020000CF RID: 207
internal class OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>
{
	// Token: 0x1700015B RID: 347
	// (get) Token: 0x060006EC RID: 1772 RVA: 0x00005ED7 File Offset: 0x000040D7
	public bool gzIIkMaidHPMuPBlPQsddPfxxIuE
	{
		get
		{
			return this.bbAGCpiWUqkpplauAnyKeaeNMapn == OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.AwaitingResult || this.bbAGCpiWUqkpplauAnyKeaeNMapn == OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.ResultReceived;
		}
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x00005EED File Offset: 0x000040ED
	public bool sCJPasdRFrnpnyaagiOrgFhXeJCIA()
	{
		bool flag = this.bbAGCpiWUqkpplauAnyKeaeNMapn == OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.ResultReceived;
		if (flag)
		{
			this.bbAGCpiWUqkpplauAnyKeaeNMapn = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.Idle;
		}
		return flag;
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x060006EE RID: 1774 RVA: 0x00005F02 File Offset: 0x00004102
	public \u0001 NBVgnobfqBhwNsXzcCxgJUycoAVE
	{
		get
		{
			return this.sMazgpWkAjyejGxsGoEtlwvUvlud;
		}
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x00026428 File Offset: 0x00024628
	public OIdhVqgnqKAGkyMQixLtMZRmyovQA(bool A_1, Func<\u0001> A_2)
	{
		this.QkjkdGFLYlbYKbagTUbnpUxSdtji = A_1;
		if (A_2 == null)
		{
			throw new ArgumentNullException("resultDelegate");
		}
		this.xDnhtCOdCyucvMXknaHvfNaqJbx = A_2;
		this.nAlktvKnOdUBWGQLNINBACMNUfDN = new WaitCallback(this.zNOKtOUvkNbeohDuLhfvwaMhGlDS);
		this.ieABsxelhlBAIRPvgzjFwNxiGAXm = new object();
		this.bbAGCpiWUqkpplauAnyKeaeNMapn = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.Idle;
		if (A_1)
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.oIrTcuCswyJjkBBXvJOwsdjRXbxT();
		}
	}

	// Token: 0x060006F0 RID: 1776 RVA: 0x00026484 File Offset: 0x00024684
	public bool VfwQnlbFhenbWmsaMZNkbKAbsjJe()
	{
		object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
		lock (obj)
		{
			if (this.bbAGCpiWUqkpplauAnyKeaeNMapn == OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.AwaitingResult)
			{
				return false;
			}
			this.sMazgpWkAjyejGxsGoEtlwvUvlud = default(\u0001);
			this.bbAGCpiWUqkpplauAnyKeaeNMapn = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.AwaitingResult;
		}
		if (this.QkjkdGFLYlbYKbagTUbnpUxSdtji)
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.ILbTWRaxtTVAFDJDrIpQCVJEQAxg(this.nAlktvKnOdUBWGQLNINBACMNUfDN);
		}
		else
		{
			ThreadPool.QueueUserWorkItem(this.nAlktvKnOdUBWGQLNINBACMNUfDN, this);
		}
		return true;
	}

	// Token: 0x060006F1 RID: 1777 RVA: 0x000264FC File Offset: 0x000246FC
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
		lock (obj)
		{
			this.sMazgpWkAjyejGxsGoEtlwvUvlud = default(\u0001);
			this.bbAGCpiWUqkpplauAnyKeaeNMapn = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.Idle;
		}
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x00026544 File Offset: 0x00024744
	private void zNOKtOUvkNbeohDuLhfvwaMhGlDS(object A_1)
	{
		object obj = this.ieABsxelhlBAIRPvgzjFwNxiGAXm;
		lock (obj)
		{
			if (this.bbAGCpiWUqkpplauAnyKeaeNMapn == OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.AwaitingResult)
			{
				this.sMazgpWkAjyejGxsGoEtlwvUvlud = this.xDnhtCOdCyucvMXknaHvfNaqJbx.Invoke();
				this.bbAGCpiWUqkpplauAnyKeaeNMapn = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN.ResultReceived;
			}
		}
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x00005F0A File Offset: 0x0000410A
	public void GrwGosUQDXkAAFogxIRNahwqTVnCA()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x0002659C File Offset: 0x0002479C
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

	// Token: 0x060006F5 RID: 1781 RVA: 0x00005F19 File Offset: 0x00004119
	protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1)
		{
			this.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		}
		if (this.QkjkdGFLYlbYKbagTUbnpUxSdtji)
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.UPabkNOlLzVoudQcMsGOpluBpDgb();
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x040007E8 RID: 2024
	private OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.hyKScjiJVcvawurokAhTckPoExeN bbAGCpiWUqkpplauAnyKeaeNMapn;

	// Token: 0x040007E9 RID: 2025
	private \u0001 sMazgpWkAjyejGxsGoEtlwvUvlud;

	// Token: 0x040007EA RID: 2026
	private WaitCallback nAlktvKnOdUBWGQLNINBACMNUfDN;

	// Token: 0x040007EB RID: 2027
	private object ieABsxelhlBAIRPvgzjFwNxiGAXm;

	// Token: 0x040007EC RID: 2028
	private Func<\u0001> xDnhtCOdCyucvMXknaHvfNaqJbx;

	// Token: 0x040007ED RID: 2029
	private bool QkjkdGFLYlbYKbagTUbnpUxSdtji;

	// Token: 0x040007EE RID: 2030
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x020000D0 RID: 208
	private enum hyKScjiJVcvawurokAhTckPoExeN
	{
		// Token: 0x040007F0 RID: 2032
		Idle,
		// Token: 0x040007F1 RID: 2033
		AwaitingResult,
		// Token: 0x040007F2 RID: 2034
		ResultReceived
	}

	// Token: 0x020000D1 RID: 209
	private sealed class NVwdvsEWaMIsyJoWjZVgBaNHKiPcA
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00005F41 File Offset: 0x00004141
		private static OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA cdEzfeHFrprGXdTcYSceuqASasuJ
		{
			get
			{
				return OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD ?? new OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA();
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x000265CC File Offset: 0x000247CC
		private OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey hZswqRxGYmyDasEwrgJIhtaZdBVb
		{
			get
			{
				OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey pyFyHIMRSCngODYpVGBPqfTnvdey;
				if ((pyFyHIMRSCngODYpVGBPqfTnvdey = this.wpQRJVABFdIjMDOqvgeXNOEDzfJkA) == null)
				{
					pyFyHIMRSCngODYpVGBPqfTnvdey = (this.wpQRJVABFdIjMDOqvgeXNOEDzfJkA = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey());
				}
				return pyFyHIMRSCngODYpVGBPqfTnvdey;
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000265F4 File Offset: 0x000247F4
		private NVwdvsEWaMIsyJoWjZVgBaNHKiPcA()
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA nvwdvsEWaMIsyJoWjZVgBaNHKiPcA = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD;
			if (nvwdvsEWaMIsyJoWjZVgBaNHKiPcA != null)
			{
				nvwdvsEWaMIsyJoWjZVgBaNHKiPcA.GrwGosUQDXkAAFogxIRNahwqTVnCA();
			}
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD = this;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00005F51 File Offset: 0x00004151
		private void FUTBsIsPJigmnHKEFJveDnlXGFLkA()
		{
			this.FAVWixlAISObclmWkaUKNORPVADq++;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00005F61 File Offset: 0x00004161
		private void tLTpDTQATyXsMdtCnTRkXHvWdcvC()
		{
			this.FAVWixlAISObclmWkaUKNORPVADq--;
			if (this.FAVWixlAISObclmWkaUKNORPVADq < 0)
			{
				Logger.LogError("SharedThread: Too many calls to Unregister.", true);
			}
			if (this.FAVWixlAISObclmWkaUKNORPVADq == 0)
			{
				this.GrwGosUQDXkAAFogxIRNahwqTVnCA();
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00005F93 File Offset: 0x00004193
		private void SXnpMpeNKGZaoucqVZdDTKBlcBqg(WaitCallback A_1)
		{
			this.hZswqRxGYmyDasEwrgJIhtaZdBVb.ILbTWRaxtTVAFDJDrIpQCVJEQAxg(A_1);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00005FA1 File Offset: 0x000041A1
		private void BgNsZoXuCyIxfEdNmIoDBNesCvMSA()
		{
			this.hZswqRxGYmyDasEwrgJIhtaZdBVb.XbZgrinPFLxJpZMzrnmlnzlrmCek();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00005FAE File Offset: 0x000041AE
		private bool nEeiKQCrirHzdgMnZLDoauvbRsXGc()
		{
			return this.hZswqRxGYmyDasEwrgJIhtaZdBVb.OkaeftqtroQqeGfdpLGwAvXCdUiy();
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00005FBB File Offset: 0x000041BB
		private void GrwGosUQDXkAAFogxIRNahwqTVnCA()
		{
			this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002661C File Offset: 0x0002481C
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

		// Token: 0x06000700 RID: 1792 RVA: 0x0002664C File Offset: 0x0002484C
		private void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
		{
			if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
			{
				return;
			}
			if (A_1 && this.wpQRJVABFdIjMDOqvgeXNOEDzfJkA != null)
			{
				this.wpQRJVABFdIjMDOqvgeXNOEDzfJkA.Dispose();
				this.wpQRJVABFdIjMDOqvgeXNOEDzfJkA = null;
			}
			this.FAVWixlAISObclmWkaUKNORPVADq = 0;
			if (OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD == this)
			{
				OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD = null;
			}
			this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00005FCA File Offset: 0x000041CA
		public static void oIrTcuCswyJjkBBXvJOwsdjRXbxT()
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.cdEzfeHFrprGXdTcYSceuqASasuJ.FUTBsIsPJigmnHKEFJveDnlXGFLkA();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002669C File Offset: 0x0002489C
		public static void UPabkNOlLzVoudQcMsGOpluBpDgb()
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA nvwdvsEWaMIsyJoWjZVgBaNHKiPcA = OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.dDbhYeeHmwUrLVwhRivLHFciSBD;
			if (nvwdvsEWaMIsyJoWjZVgBaNHKiPcA == null)
			{
				return;
			}
			nvwdvsEWaMIsyJoWjZVgBaNHKiPcA.tLTpDTQATyXsMdtCnTRkXHvWdcvC();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00005FD6 File Offset: 0x000041D6
		public static void ILbTWRaxtTVAFDJDrIpQCVJEQAxg(WaitCallback A_0)
		{
			OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.cdEzfeHFrprGXdTcYSceuqASasuJ.SXnpMpeNKGZaoucqVZdDTKBlcBqg(A_0);
		}

		// Token: 0x040007F3 RID: 2035
		private static OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA dDbhYeeHmwUrLVwhRivLHFciSBD;

		// Token: 0x040007F4 RID: 2036
		private OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey wpQRJVABFdIjMDOqvgeXNOEDzfJkA;

		// Token: 0x040007F5 RID: 2037
		private int FAVWixlAISObclmWkaUKNORPVADq;

		// Token: 0x040007F6 RID: 2038
		private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

		// Token: 0x020000D2 RID: 210
		private class pyFyHIMRSCngODYpVGBPqfTnvdey : IDisposable
		{
			// Token: 0x06000704 RID: 1796 RVA: 0x00005FE3 File Offset: 0x000041E3
			public pyFyHIMRSCngODYpVGBPqfTnvdey()
			{
				this.XyszFQmrKbCisSnvXBWvqTBDYvbQ = new object();
				this.DSLnatnuVzInYCMsaTzlQjRqEsbJ = new List<WaitCallback>();
				this.XzyfoAIDCgQBeZwWnPjLXLYdQwov = new List<WaitCallback>();
				this.SkKJSJkHVHEfuAujrirsqNmKLPRkA = new AutoResetEvent(false);
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x000266BC File Offset: 0x000248BC
			public void ILbTWRaxtTVAFDJDrIpQCVJEQAxg(WaitCallback A_1)
			{
				if (!this.FawREQQHeBgfMkLmZBzCTsBvUlss())
				{
					return;
				}
				if (A_1 == null)
				{
					throw new ArgumentNullException("waitCallback");
				}
				object xyszFQmrKbCisSnvXBWvqTBDYvbQ = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
				lock (xyszFQmrKbCisSnvXBWvqTBDYvbQ)
				{
					this.DSLnatnuVzInYCMsaTzlQjRqEsbJ.Add(A_1);
				}
				this.SkKJSJkHVHEfuAujrirsqNmKLPRkA.Set();
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x00006018 File Offset: 0x00004218
			public void XbZgrinPFLxJpZMzrnmlnzlrmCek()
			{
				this.orYIhoXZuPZNczdemDGJxfkVvmH();
			}

			// Token: 0x06000707 RID: 1799 RVA: 0x00006020 File Offset: 0x00004220
			public bool OkaeftqtroQqeGfdpLGwAvXCdUiy()
			{
				return this.FawREQQHeBgfMkLmZBzCTsBvUlss();
			}

			// Token: 0x06000708 RID: 1800 RVA: 0x00006028 File Offset: 0x00004228
			private bool FawREQQHeBgfMkLmZBzCTsBvUlss()
			{
				return !this.FNLBqpPaDzaDYBRIqunxNZiDjwrU && !this.ONxDitpYHYHAsIEhlFpruOorIQDHA && (this.bDqniNhGARzaLdSOTSKJrwfhKIAv || this.kfckAPlXzKjVkMUhYKyEDLgmKYFF != null || this.PLAzDOyDZirKrDllHGXgfdMlkGgQ());
			}

			// Token: 0x06000709 RID: 1801 RVA: 0x00026720 File Offset: 0x00024920
			private bool PLAzDOyDZirKrDllHGXgfdMlkGgQ()
			{
				OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey.XgkeupGFZbueGaIbdfaEesgpdheO xgkeupGFZbueGaIbdfaEesgpdheO = new OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey.XgkeupGFZbueGaIbdfaEesgpdheO();
				xgkeupGFZbueGaIbdfaEesgpdheO.baQQfoFeDWHwLVRgGsoljqIAnaiC = this;
				bool flag;
				try
				{
					xgkeupGFZbueGaIbdfaEesgpdheO.EaYiLUJqdoKWmGxoiWkKMxKgrQbOb = new ManualResetEvent(false);
					this.kfckAPlXzKjVkMUhYKyEDLgmKYFF = new Thread(new ThreadStart(xgkeupGFZbueGaIbdfaEesgpdheO.piKkZelJVdHBFHPDofbHUWOKBhpI));
					this.kfckAPlXzKjVkMUhYKyEDLgmKYFF.Start();
					xgkeupGFZbueGaIbdfaEesgpdheO.EaYiLUJqdoKWmGxoiWkKMxKgrQbOb.WaitOne();
					flag = true;
				}
				catch (Exception ex)
				{
					string text = "An exception occurred trying to initialize the thread pool.\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null), true);
					this.kfckAPlXzKjVkMUhYKyEDLgmKYFF = null;
					this.FNLBqpPaDzaDYBRIqunxNZiDjwrU = true;
					flag = false;
				}
				return flag;
			}

			// Token: 0x0600070A RID: 1802 RVA: 0x000267BC File Offset: 0x000249BC
			private void oTGNThvalmpUUzOlgrBZgWOqBJHC()
			{
				this.bDqniNhGARzaLdSOTSKJrwfhKIAv = true;
				object obj;
				while (!this.ONxDitpYHYHAsIEhlFpruOorIQDHA)
				{
					this.SkKJSJkHVHEfuAujrirsqNmKLPRkA.WaitOne();
					if (this.ONxDitpYHYHAsIEhlFpruOorIQDHA)
					{
						break;
					}
					obj = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
					lock (obj)
					{
						MiscTools.Swap<List<WaitCallback>>(ref this.DSLnatnuVzInYCMsaTzlQjRqEsbJ, ref this.XzyfoAIDCgQBeZwWnPjLXLYdQwov);
					}
					List<WaitCallback> xzyfoAIDCgQBeZwWnPjLXLYdQwov = this.XzyfoAIDCgQBeZwWnPjLXLYdQwov;
					int count = xzyfoAIDCgQBeZwWnPjLXLYdQwov.Count;
					if (count != 0)
					{
						for (int i = 0; i < count; i++)
						{
							try
							{
								xzyfoAIDCgQBeZwWnPjLXLYdQwov[i].Invoke(null);
							}
							catch (Exception ex)
							{
								string text = "Exception occurred in thread pool callback.\n";
								Exception ex2 = ex;
								Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null), true);
							}
						}
						xzyfoAIDCgQBeZwWnPjLXLYdQwov.Clear();
					}
				}
				obj = this.XyszFQmrKbCisSnvXBWvqTBDYvbQ;
				lock (obj)
				{
					this.DSLnatnuVzInYCMsaTzlQjRqEsbJ.Clear();
					this.XzyfoAIDCgQBeZwWnPjLXLYdQwov.Clear();
				}
				this.ONxDitpYHYHAsIEhlFpruOorIQDHA = false;
				this.bDqniNhGARzaLdSOTSKJrwfhKIAv = false;
			}

			// Token: 0x0600070B RID: 1803 RVA: 0x00006058 File Offset: 0x00004258
			private void sLKmqRrgqXStLVUdsEyXfUuscKkm()
			{
				this.kfckAPlXzKjVkMUhYKyEDLgmKYFF = null;
				this.FNLBqpPaDzaDYBRIqunxNZiDjwrU = false;
				this.ONxDitpYHYHAsIEhlFpruOorIQDHA = true;
			}

			// Token: 0x0600070C RID: 1804 RVA: 0x000268D8 File Offset: 0x00024AD8
			private void orYIhoXZuPZNczdemDGJxfkVvmH()
			{
				this.sLKmqRrgqXStLVUdsEyXfUuscKkm();
				try
				{
					this.SkKJSJkHVHEfuAujrirsqNmKLPRkA.Set();
				}
				catch (ObjectDisposedException)
				{
				}
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x0000606F File Offset: 0x0000426F
			public void Dispose()
			{
				this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x0002690C File Offset: 0x00024B0C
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

			// Token: 0x0600070F RID: 1807 RVA: 0x0000607E File Offset: 0x0000427E
			protected virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
			{
				if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
				{
					return;
				}
				this.orYIhoXZuPZNczdemDGJxfkVvmH();
				this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
			}

			// Token: 0x040007F7 RID: 2039
			private readonly object XyszFQmrKbCisSnvXBWvqTBDYvbQ;

			// Token: 0x040007F8 RID: 2040
			private List<WaitCallback> DSLnatnuVzInYCMsaTzlQjRqEsbJ;

			// Token: 0x040007F9 RID: 2041
			private List<WaitCallback> XzyfoAIDCgQBeZwWnPjLXLYdQwov;

			// Token: 0x040007FA RID: 2042
			private Thread kfckAPlXzKjVkMUhYKyEDLgmKYFF;

			// Token: 0x040007FB RID: 2043
			private AutoResetEvent SkKJSJkHVHEfuAujrirsqNmKLPRkA;

			// Token: 0x040007FC RID: 2044
			private bool bDqniNhGARzaLdSOTSKJrwfhKIAv;

			// Token: 0x040007FD RID: 2045
			private bool ONxDitpYHYHAsIEhlFpruOorIQDHA;

			// Token: 0x040007FE RID: 2046
			private bool FNLBqpPaDzaDYBRIqunxNZiDjwrU;

			// Token: 0x040007FF RID: 2047
			private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

			// Token: 0x020000D3 RID: 211
			[CompilerGenerated]
			private sealed class XgkeupGFZbueGaIbdfaEesgpdheO
			{
				// Token: 0x06000711 RID: 1809 RVA: 0x00006098 File Offset: 0x00004298
				internal void piKkZelJVdHBFHPDofbHUWOKBhpI()
				{
					this.EaYiLUJqdoKWmGxoiWkKMxKgrQbOb.Set();
					this.baQQfoFeDWHwLVRgGsoljqIAnaiC.oTGNThvalmpUUzOlgrBZgWOqBJHC();
				}

				// Token: 0x04000800 RID: 2048
				public OIdhVqgnqKAGkyMQixLtMZRmyovQA<\u0001>.NVwdvsEWaMIsyJoWjZVgBaNHKiPcA.pyFyHIMRSCngODYpVGBPqfTnvdey baQQfoFeDWHwLVRgGsoljqIAnaiC;

				// Token: 0x04000801 RID: 2049
				public ManualResetEvent EaYiLUJqdoKWmGxoiWkKMxKgrQbOb;
			}
		}
	}
}

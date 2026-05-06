using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Utils;
using Rewired.Utils.Classes.Utility;

// Token: 0x020000D9 RID: 217
internal class RauhFurgDdgjtQArVfdihLZySHYc : IDisposable
{
	// Token: 0x1700016C RID: 364
	// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00006AAF File Offset: 0x00004CAF
	public bool djvRdcEhRggETGTGhCdHWMgVOYsEb
	{
		get
		{
			return this.fDLhCqkkPvCVgYwxJCTLHGeMWeel();
		}
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00028534 File Offset: 0x00026734
	public RauhFurgDdgjtQArVfdihLZySHYc(int A_1, int A_2, Action<object> A_3 = null)
	{
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException("capacity");
		}
		this.YjadBOIlTiEaBVPOJePjmMblCvBY = new xiAfrTFhbeLYigKHmGfYYULIbieF(A_1);
		this.liZqVSGrZQuSElmpnimYQzgWMDZx = new ObjectPool<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>(A_2, new Func<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>(RauhFurgDdgjtQArVfdihLZySHYc.gEmYXIXYHAtcGYMiKGspLFaaXKCm.<>9.CKcRvHWgVThgIhecYeQABplvILes), new Action<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>(RauhFurgDdgjtQArVfdihLZySHYc.gEmYXIXYHAtcGYMiKGspLFaaXKCm.<>9.bhvUawHTYQtefZbNArCyTcYSavSO));
		this.YjbUMVQUtggZPvNoHeGpSIwEThCo = new Queue<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>(A_2);
		this.ZIyevScrvRbwPJtlPuAnpAVIwVJY = A_3;
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x000285C0 File Offset: 0x000267C0
	public unsafe bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(byte* A_1, int A_2, object A_3)
	{
		if (A_1 == null || A_2 <= 0)
		{
			return false;
		}
		int num;
		uint num2;
		if (this.YjadBOIlTiEaBVPOJePjmMblCvBY.nwgYbISDqWDditzpTSFUMDUHtvJr(A_1, A_2, A_2, out num, out num2) < A_2)
		{
			return false;
		}
		RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR geWlEqRkjNawoeiMLnxHKHxPpluR = this.liZqVSGrZQuSElmpnimYQzgWMDZx.Get();
		geWlEqRkjNawoeiMLnxHKHxPpluR.axwYOWvrJIKuWrAclhSbZIxoLtoJ(num, A_2, num2, A_3);
		this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Enqueue(geWlEqRkjNawoeiMLnxHKHxPpluR);
		return true;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x00006AB7 File Offset: 0x00004CB7
	public unsafe bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(byte* A_1, int A_2)
	{
		return this.VfwQnlbFhenbWmsaMZNkbKAbsjJe(A_1, A_2, null);
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00006AC2 File Offset: 0x00004CC2
	public unsafe bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(IntPtr A_1, int A_2, object A_3)
	{
		return !(A_1 == IntPtr.Zero) && A_2 > 0 && this.VfwQnlbFhenbWmsaMZNkbKAbsjJe((byte*)(void*)A_1, A_2, A_3);
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x00006AE5 File Offset: 0x00004CE5
	public bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(IntPtr A_1, int A_2)
	{
		return this.VfwQnlbFhenbWmsaMZNkbKAbsjJe(A_1, A_2, null);
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x00028614 File Offset: 0x00026814
	public unsafe bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(byte[] A_1, int A_2, object A_3, int A_4 = 0)
	{
		if (A_1 == null || A_2 > A_1.Length)
		{
			return false;
		}
		if (A_4 < 0)
		{
			A_4 = 0;
		}
		if (A_4 + A_2 > A_1.Length)
		{
			return false;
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
		byte* ptr2 = ptr + A_4;
		return this.VfwQnlbFhenbWmsaMZNkbKAbsjJe(ptr2, A_2, A_3);
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x00006AF0 File Offset: 0x00004CF0
	public bool VfwQnlbFhenbWmsaMZNkbKAbsjJe(byte[] A_1, int A_2, int A_3 = 0)
	{
		return this.VfwQnlbFhenbWmsaMZNkbKAbsjJe(A_1, A_2, null, A_3);
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x00028668 File Offset: 0x00026868
	public unsafe int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(byte* A_1, int A_2, out object A_3)
	{
		if (A_1 == null || A_2 <= 0)
		{
			A_3 = null;
			return -1;
		}
		RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR geWlEqRkjNawoeiMLnxHKHxPpluR = this.CMAvWdzDNvfbekIRWrXJbvWCBszbA(false);
		if (geWlEqRkjNawoeiMLnxHKHxPpluR == null)
		{
			A_3 = null;
			return -1;
		}
		if (A_2 < geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			Logger.LogError("The buffer is too small to hold the data. Call PeekDataLength before calling Peek to get the data length.", true);
			A_3 = null;
			return -1;
		}
		int num = this.YjadBOIlTiEaBVPOJePjmMblCvBY.nFIUUePGzlAfTjJtrzszINywACRr(A_1, A_2, geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ, geWlEqRkjNawoeiMLnxHKHxPpluR.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA);
		if (num != geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			Logger.LogError("Failure reading data from buffer!", true);
			A_3 = null;
			return -1;
		}
		A_3 = geWlEqRkjNawoeiMLnxHKHxPpluR.EoDBnAHXtBZlZSgmjWMymkoaHoPF;
		return num;
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x000286EC File Offset: 0x000268EC
	public unsafe int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(byte* A_1, int A_2)
	{
		object obj;
		return this.gnImYxjcWmPTIgbEPAfSGLjsOMrZ(A_1, A_2, out obj);
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x00006AFC File Offset: 0x00004CFC
	public unsafe int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(IntPtr A_1, int A_2, out object A_3)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0)
		{
			A_3 = null;
			return -1;
		}
		return this.gnImYxjcWmPTIgbEPAfSGLjsOMrZ((byte*)(void*)A_1, A_2, out A_3);
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x00028704 File Offset: 0x00026904
	public int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(IntPtr A_1, int A_2)
	{
		object obj;
		return this.gnImYxjcWmPTIgbEPAfSGLjsOMrZ(A_1, A_2, out obj);
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x0002871C File Offset: 0x0002691C
	public unsafe int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(byte[] A_1, out object A_2)
	{
		if (A_1 == null || A_1.Length == 0)
		{
			A_2 = null;
			return -1;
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
		return this.gnImYxjcWmPTIgbEPAfSGLjsOMrZ(ptr, A_1.Length, out A_2);
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00028758 File Offset: 0x00026958
	public int gnImYxjcWmPTIgbEPAfSGLjsOMrZ(byte[] A_1)
	{
		object obj;
		return this.gnImYxjcWmPTIgbEPAfSGLjsOMrZ(A_1, out obj);
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x00028770 File Offset: 0x00026970
	public int JiGcNfsQFRGYdetZNnCQiIEsBvWC()
	{
		RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR geWlEqRkjNawoeiMLnxHKHxPpluR = this.CMAvWdzDNvfbekIRWrXJbvWCBszbA(false);
		if (geWlEqRkjNawoeiMLnxHKHxPpluR == null)
		{
			return -1;
		}
		return geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ;
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x00028790 File Offset: 0x00026990
	public unsafe int CzzZBstpnrAaakXpmPaOzpxvCqiX(byte* A_1, int A_2, out object A_3)
	{
		if (A_1 == null || A_2 <= 0)
		{
			A_3 = null;
			return -1;
		}
		RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR geWlEqRkjNawoeiMLnxHKHxPpluR = this.CMAvWdzDNvfbekIRWrXJbvWCBszbA(true);
		if (geWlEqRkjNawoeiMLnxHKHxPpluR == null)
		{
			A_3 = null;
			return -1;
		}
		if (A_2 < geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			Logger.LogError("The buffer is too small to hold the data. Call PeekDataLength before calling Dequeue to get the data length.", true);
			A_3 = null;
			this.jEisggolFbbHIWFinfJHJnwUKlqO(geWlEqRkjNawoeiMLnxHKHxPpluR, true);
			return -1;
		}
		int num = this.YjadBOIlTiEaBVPOJePjmMblCvBY.nFIUUePGzlAfTjJtrzszINywACRr(A_1, A_2, geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ, geWlEqRkjNawoeiMLnxHKHxPpluR.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA);
		if (num != geWlEqRkjNawoeiMLnxHKHxPpluR.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			Logger.LogError("Failure reading data from buffer!", true);
			A_3 = null;
			this.jEisggolFbbHIWFinfJHJnwUKlqO(geWlEqRkjNawoeiMLnxHKHxPpluR, true);
			return -1;
		}
		A_3 = geWlEqRkjNawoeiMLnxHKHxPpluR.EoDBnAHXtBZlZSgmjWMymkoaHoPF;
		this.jEisggolFbbHIWFinfJHJnwUKlqO(geWlEqRkjNawoeiMLnxHKHxPpluR, false);
		return num;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00028828 File Offset: 0x00026A28
	public unsafe int CzzZBstpnrAaakXpmPaOzpxvCqiX(byte* A_1, int A_2)
	{
		object obj;
		return this.CzzZBstpnrAaakXpmPaOzpxvCqiX(A_1, A_2, out obj);
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00006B22 File Offset: 0x00004D22
	public unsafe int CzzZBstpnrAaakXpmPaOzpxvCqiX(IntPtr A_1, int A_2, out object A_3)
	{
		if (A_1 == IntPtr.Zero || A_2 <= 0)
		{
			A_3 = null;
			return -1;
		}
		return this.CzzZBstpnrAaakXpmPaOzpxvCqiX((byte*)(void*)A_1, A_2, out A_3);
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00028840 File Offset: 0x00026A40
	public int CzzZBstpnrAaakXpmPaOzpxvCqiX(IntPtr A_1, int A_2)
	{
		object obj;
		return this.CzzZBstpnrAaakXpmPaOzpxvCqiX(A_1, A_2, out obj);
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x00028858 File Offset: 0x00026A58
	public unsafe int CzzZBstpnrAaakXpmPaOzpxvCqiX(byte[] A_1, out object A_2)
	{
		if (A_1 == null || A_1.Length == 0)
		{
			A_2 = null;
			return -1;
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
		return this.CzzZBstpnrAaakXpmPaOzpxvCqiX(ptr, A_1.Length, out A_2);
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x00028894 File Offset: 0x00026A94
	public int CzzZBstpnrAaakXpmPaOzpxvCqiX(byte[] A_1)
	{
		object obj;
		return this.CzzZBstpnrAaakXpmPaOzpxvCqiX(A_1, out obj);
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00006B48 File Offset: 0x00004D48
	public void TwWNlkfsBCbIPENOkwUuUfiAogeL()
	{
		this.YjadBOIlTiEaBVPOJePjmMblCvBY.TwWNlkfsBCbIPENOkwUuUfiAogeL();
		while (this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Count > 0)
		{
			this.jEisggolFbbHIWFinfJHJnwUKlqO(this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Dequeue(), true);
		}
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x000288AC File Offset: 0x00026AAC
	private RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR CMAvWdzDNvfbekIRWrXJbvWCBszbA(bool A_1)
	{
		while (this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Count > 0)
		{
			RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR geWlEqRkjNawoeiMLnxHKHxPpluR = (A_1 ? this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Dequeue() : this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Peek());
			if (this.YjadBOIlTiEaBVPOJePjmMblCvBY.mfzThJBopfpfZsHnazMrDDYERenR(geWlEqRkjNawoeiMLnxHKHxPpluR.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA, geWlEqRkjNawoeiMLnxHKHxPpluR.kugoINvtMnRipPTtlYZJfEvkgqWk))
			{
				return geWlEqRkjNawoeiMLnxHKHxPpluR;
			}
			if (!A_1)
			{
				geWlEqRkjNawoeiMLnxHKHxPpluR = this.YjbUMVQUtggZPvNoHeGpSIwEThCo.Dequeue();
			}
			this.jEisggolFbbHIWFinfJHJnwUKlqO(geWlEqRkjNawoeiMLnxHKHxPpluR, true);
		}
		return null;
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00006B77 File Offset: 0x00004D77
	private bool fDLhCqkkPvCVgYwxJCTLHGeMWeel()
	{
		return this.CMAvWdzDNvfbekIRWrXJbvWCBszbA(false) != null;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00006B83 File Offset: 0x00004D83
	private void jEisggolFbbHIWFinfJHJnwUKlqO(RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR A_1, bool A_2)
	{
		if (A_1 == null)
		{
			return;
		}
		if (A_2 && this.ZIyevScrvRbwPJtlPuAnpAVIwVJY != null && A_1.EoDBnAHXtBZlZSgmjWMymkoaHoPF != null)
		{
			this.ZIyevScrvRbwPJtlPuAnpAVIwVJY.Invoke(A_1.EoDBnAHXtBZlZSgmjWMymkoaHoPF);
		}
		this.liZqVSGrZQuSElmpnimYQzgWMDZx.Return(A_1);
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00006BBA File Offset: 0x00004DBA
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x00028918 File Offset: 0x00026B18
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

	// Token: 0x060007CB RID: 1995 RVA: 0x00006BC9 File Offset: 0x00004DC9
	protected void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (A_1)
		{
			this.TwWNlkfsBCbIPENOkwUuUfiAogeL();
			if (this.YjadBOIlTiEaBVPOJePjmMblCvBY != null)
			{
				this.YjadBOIlTiEaBVPOJePjmMblCvBY.Dispose();
			}
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00006BF7 File Offset: 0x00004DF7
	public static bool bQhUOnUdUlNVhnJyuezyGqGDmuSz(RauhFurgDdgjtQArVfdihLZySHYc A_0, RauhFurgDdgjtQArVfdihLZySHYc A_1)
	{
		if (A_0 == null || A_1 == null)
		{
			return false;
		}
		MiscTools.Swap<xiAfrTFhbeLYigKHmGfYYULIbieF>(ref A_0.YjadBOIlTiEaBVPOJePjmMblCvBY, ref A_1.YjadBOIlTiEaBVPOJePjmMblCvBY);
		MiscTools.Swap<ObjectPool<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>>(ref A_0.liZqVSGrZQuSElmpnimYQzgWMDZx, ref A_1.liZqVSGrZQuSElmpnimYQzgWMDZx);
		MiscTools.Swap<Queue<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR>>(ref A_0.YjbUMVQUtggZPvNoHeGpSIwEThCo, ref A_1.YjbUMVQUtggZPvNoHeGpSIwEThCo);
		return true;
	}

	// Token: 0x04000814 RID: 2068
	private xiAfrTFhbeLYigKHmGfYYULIbieF YjadBOIlTiEaBVPOJePjmMblCvBY;

	// Token: 0x04000815 RID: 2069
	private ObjectPool<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR> liZqVSGrZQuSElmpnimYQzgWMDZx;

	// Token: 0x04000816 RID: 2070
	private Queue<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR> YjbUMVQUtggZPvNoHeGpSIwEThCo;

	// Token: 0x04000817 RID: 2071
	private Action<object> ZIyevScrvRbwPJtlPuAnpAVIwVJY;

	// Token: 0x04000818 RID: 2072
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x020000DA RID: 218
	private class GeWlEqRkjNawoeiMLnxHKHxPpluR
	{
		// Token: 0x060007CE RID: 1998 RVA: 0x00006C35 File Offset: 0x00004E35
		public void axwYOWvrJIKuWrAclhSbZIxoLtoJ(int A_1, int A_2, uint A_3, object A_4)
		{
			this.gAKLmsWgkGjvdaPIOHxyQFBtqjUfA = A_1;
			this.rAmAelRdcLYqicdyAGSjJRaEtevJ = A_2;
			this.kugoINvtMnRipPTtlYZJfEvkgqWk = A_3;
			this.EoDBnAHXtBZlZSgmjWMymkoaHoPF = A_4;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00006C54 File Offset: 0x00004E54
		public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
		{
			this.EoDBnAHXtBZlZSgmjWMymkoaHoPF = null;
		}

		// Token: 0x04000819 RID: 2073
		public int gAKLmsWgkGjvdaPIOHxyQFBtqjUfA;

		// Token: 0x0400081A RID: 2074
		public int rAmAelRdcLYqicdyAGSjJRaEtevJ;

		// Token: 0x0400081B RID: 2075
		public uint kugoINvtMnRipPTtlYZJfEvkgqWk;

		// Token: 0x0400081C RID: 2076
		public object EoDBnAHXtBZlZSgmjWMymkoaHoPF;
	}

	// Token: 0x020000DB RID: 219
	[CompilerGenerated]
	[Serializable]
	private sealed class gEmYXIXYHAtcGYMiKGspLFaaXKCm
	{
		// Token: 0x060007D2 RID: 2002 RVA: 0x00006C69 File Offset: 0x00004E69
		internal RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR CKcRvHWgVThgIhecYeQABplvILes()
		{
			return new RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00006C70 File Offset: 0x00004E70
		internal void bhvUawHTYQtefZbNArCyTcYSavSO(RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR A_1)
		{
			A_1.yRmkMAxGIOJeXQKvneVcaqCRKUbv();
		}

		// Token: 0x0400081D RID: 2077
		public static readonly RauhFurgDdgjtQArVfdihLZySHYc.gEmYXIXYHAtcGYMiKGspLFaaXKCm <>9 = new RauhFurgDdgjtQArVfdihLZySHYc.gEmYXIXYHAtcGYMiKGspLFaaXKCm();

		// Token: 0x0400081E RID: 2078
		public static Func<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR> <>9__6_0;

		// Token: 0x0400081F RID: 2079
		public static Action<RauhFurgDdgjtQArVfdihLZySHYc.GeWlEqRkjNawoeiMLnxHKHxPpluR> <>9__6_1;
	}
}

using System;
using Rewired;
using Rewired.Utils;
using UnityEngine;

// Token: 0x020001F8 RID: 504
internal class AlDcCOuAMVXjUVAxzcbHrHEdIkugA : BRWMaNVniWCpIgenQDyskXvwZAgR, IDisposable, nUdBqtJyPoWLYaUJYegHOzNtKdED, BxzEMjMPxoNSUJBHkRKZnLtSFddQ
{
	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x06001828 RID: 6184 RVA: 0x00022CE5 File Offset: 0x00020EE5
	public bool[] UYuzDhqNStaWJYxuOWzEBCIjasyO
	{
		get
		{
			if (this.pBqmpGJuJUebFPoJekIKvUQQTBaG.Current == null)
			{
				return null;
			}
			return this.pBqmpGJuJUebFPoJekIKvUQQTBaG.Current.effectiveValue;
		}
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x00022D06 File Offset: 0x00020F06
	public AlDcCOuAMVXjUVAxzcbHrHEdIkugA(JPSWDWWOyccZXQZmZhvVdInnbBCB A_1, nwoycjZxFvlmJHOCdBDcaJSmvusR A_2)
		: this(A_1, A_2, dpWdQnuqKWVRbiNAPYlphexkCFvI.Joystick)
	{
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x00022D11 File Offset: 0x00020F11
	protected AlDcCOuAMVXjUVAxzcbHrHEdIkugA(JPSWDWWOyccZXQZmZhvVdInnbBCB A_1, nwoycjZxFvlmJHOCdBDcaJSmvusR A_2, dpWdQnuqKWVRbiNAPYlphexkCFvI A_3)
		: this(A_1, A_2, A_3, A_2.iDYAHgITsXYbPFbMGjEmOEpRCJqCb, A_2.zZjWwYZInyqUlrargVncKPWdDpefA, A_2.UvagAbLZugugcxuTRTWBBVyzPWOu, A_2.MdTCIfhXwmBGVDnWXlGLNjESXtihA)
	{
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x0007B5A8 File Offset: 0x000797A8
	protected AlDcCOuAMVXjUVAxzcbHrHEdIkugA(BOwfwZjjtqenJixovtbFaLvtnapu A_1, nwoycjZxFvlmJHOCdBDcaJSmvusR A_2, dpWdQnuqKWVRbiNAPYlphexkCFvI A_3, int A_4, int A_5, int A_6, int A_7)
		: base(A_1, A_2, A_3)
	{
		this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb = A_4;
		this.zZjWwYZInyqUlrargVncKPWdDpefA = A_5;
		this.UvagAbLZugugcxuTRTWBBVyzPWOu = A_6;
		this.MdTCIfhXwmBGVDnWXlGLNjESXtihA = A_7;
		if (A_5 > 0)
		{
			this.LlReCdUtooCGVyUjYTcrZfgQwslr = new short[A_5];
		}
		this.pBqmpGJuJUebFPoJekIKvUQQTBaG = new ButtonLoopSet(ReInput.UserData.ConfigVars.updateLoop, A_4);
		if (A_6 > 0)
		{
			this.aIvGyhBRxUKwktpltGnjPHMcvTIe = new short[A_6];
		}
		if (A_7 > 0)
		{
			this.bvNsgBuLHMHQnmaNotvPqaePPNWq = new short[A_7 * 2];
		}
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x0007B634 File Offset: 0x00079834
	public void omLoNjSdvJomxtDINazTcOlWPflHA(PSPOZlBfFQISaQDvvVIkHKcMEvpq A_1, byte A_2, short A_3, double A_4)
	{
		this.lXFeftKlnwmQRDmrieJBndoYLgDk = true;
		switch (A_1)
		{
		case PSPOZlBfFQISaQDvvVIkHKcMEvpq.Button:
			if ((int)A_2 >= this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb)
			{
				return;
			}
			this.pBqmpGJuJUebFPoJekIKvUQQTBaG.SetValue((int)A_2, A_3 > 0, A_4);
			return;
		case PSPOZlBfFQISaQDvvVIkHKcMEvpq.Axis:
			if ((int)A_2 >= this.zZjWwYZInyqUlrargVncKPWdDpefA)
			{
				return;
			}
			this.LlReCdUtooCGVyUjYTcrZfgQwslr[(int)A_2] = A_3;
			return;
		case PSPOZlBfFQISaQDvvVIkHKcMEvpq.Hat:
			if ((int)A_2 >= this.UvagAbLZugugcxuTRTWBBVyzPWOu)
			{
				return;
			}
			this.aIvGyhBRxUKwktpltGnjPHMcvTIe[(int)A_2] = A_3;
			return;
		case PSPOZlBfFQISaQDvvVIkHKcMEvpq.Ball:
			if ((int)A_2 >= this.MdTCIfhXwmBGVDnWXlGLNjESXtihA)
			{
				return;
			}
			this.bvNsgBuLHMHQnmaNotvPqaePPNWq[(int)A_2] = A_3;
			return;
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x00022D34 File Offset: 0x00020F34
	public override void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_1)
	{
		this.pBqmpGJuJUebFPoJekIKvUQQTBaG.SetUpdateLoop(A_1);
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x00022D42 File Offset: 0x00020F42
	public override void SrbtuAtVbbQMJkIrOIPporBjBCCF()
	{
		this.pBqmpGJuJUebFPoJekIKvUQQTBaG.Current.ClearWasTrueThisFrame();
	}

	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x0600182F RID: 6191 RVA: 0x00022D54 File Offset: 0x00020F54
	public int FxRKQrUqHGDknsUORbTIHTXSPfehA
	{
		get
		{
			return this.zmUgThtjQBjKuexIKUhtWcZyDPqiA;
		}
	}

	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x06001830 RID: 6192 RVA: 0x00022D5C File Offset: 0x00020F5C
	public int FouqaXbPMLmGivWDAvgiaVPvsZqm
	{
		get
		{
			return this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb;
		}
	}

	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x06001831 RID: 6193 RVA: 0x00022D64 File Offset: 0x00020F64
	public int GWluVYiDjHIWaNzUilcUZQMYFgDV
	{
		get
		{
			return this.zZjWwYZInyqUlrargVncKPWdDpefA;
		}
	}

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x06001832 RID: 6194 RVA: 0x00022D6C File Offset: 0x00020F6C
	public int xSubzsGMLBCSbeTBOejxbasWJVtw
	{
		get
		{
			return this.UvagAbLZugugcxuTRTWBBVyzPWOu;
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x06001833 RID: 6195 RVA: 0x00022D74 File Offset: 0x00020F74
	public int FJMcNeZMOhvwGguVdwiAujZLfIGC
	{
		get
		{
			return this.MdTCIfhXwmBGVDnWXlGLNjESXtihA;
		}
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x06001834 RID: 6196 RVA: 0x00022D7C File Offset: 0x00020F7C
	public bool jeYnCeggwaBiYfdhfeqUbaMgHeOk
	{
		get
		{
			return this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb > 0 || this.zZjWwYZInyqUlrargVncKPWdDpefA > 0 || this.UvagAbLZugugcxuTRTWBBVyzPWOu > 0 || this.MdTCIfhXwmBGVDnWXlGLNjESXtihA > 0;
		}
	}

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x06001835 RID: 6197 RVA: 0x000227BB File Offset: 0x000209BB
	public InputSource EdpfcSbnrDESWHucCzSeuAoooFolA
	{
		get
		{
			return InputSource.SDL2;
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x06001836 RID: 6198 RVA: 0x00022DA4 File Offset: 0x00020FA4
	public bool XRTbTtKmlopWApGOZpqvoWcCPepNA
	{
		get
		{
			return this.lXFeftKlnwmQRDmrieJBndoYLgDk;
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x00022DAC File Offset: 0x00020FAC
	public float cxXCmhMcdojLErRUUhYxgIQZuqfj(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.zZjWwYZInyqUlrargVncKPWdDpefA)
		{
			return 0f;
		}
		return this.zTMuvZFRshmxlxYGeSuDngCpbiuK((int)this.LlReCdUtooCGVyUjYTcrZfgQwslr[A_1]);
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x00022DCF File Offset: 0x00020FCF
	public int EozljEeLiPxgYxJWjUbXylggTjRM(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.zZjWwYZInyqUlrargVncKPWdDpefA)
		{
			return 0;
		}
		return (int)this.LlReCdUtooCGVyUjYTcrZfgQwslr[A_1];
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x00022DE8 File Offset: 0x00020FE8
	public bool WVQtuQyuxFzOOleDuDTkRIEzEuydA(int A_1)
	{
		return A_1 >= 0 && A_1 < this.iDYAHgITsXYbPFbMGjEmOEpRCJqCb && this.pBqmpGJuJUebFPoJekIKvUQQTBaG.Current.effectiveValue[A_1];
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x00022E0B File Offset: 0x0002100B
	public int xpvNKgZoqDYGRpRgGReXawEOFzfn(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.UvagAbLZugugcxuTRTWBBVyzPWOu)
		{
			return -1;
		}
		return this.dtdjqiagBrOYnzArRyFcoSPWKNvA(this.aIvGyhBRxUKwktpltGnjPHMcvTIe[A_1]);
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x00022E2A File Offset: 0x0002102A
	public Vector2 WXRADtFKBZoraDnlsMxHUrhxlDAXA(int A_1)
	{
		return Vector2.zero;
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x0007B6C0 File Offset: 0x000798C0
	protected void oOiChAUJyrjsNRkmCzbkhTdcJwEA(JPSWDWWOyccZXQZmZhvVdInnbBCB A_1)
	{
		if (!base.ZRnDkninlwCFrGuoXTDNidowPhxLA)
		{
			return;
		}
		if (tXHSpTcMVHYVJDgJloKKnJSPZWvi.GJAVDFdKKeaokVFxliZOQazalXJv(A_1) <= 0)
		{
			return;
		}
		IntPtr intPtr = tXHSpTcMVHYVJDgJloKKnJSPZWvi.rwlHutUBzGQybIoEcJSEDGIsXzkD(A_1);
		if (intPtr == IntPtr.Zero)
		{
			return;
		}
		if (tXHSpTcMVHYVJDgJloKKnJSPZWvi.GwFWNrkAHDIKaKkBngKjXtaesgJGb(intPtr) != 0)
		{
			tXHSpTcMVHYVJDgJloKKnJSPZWvi.YPYVEVPfzwdEQbFZljKuIqHZLEjm(intPtr);
			return;
		}
		this.eLTtHViuHzdMZFSsGlPTDiEHyVmp = new KKZjyCusmlLOVjJTqivuSrnrEhbW(intPtr);
		this.KfZWTCxnOPEUmfGbxoLVkaytBdfT = true;
		this.NgJrSSCfdVptewrhtJeryVnMHIuI = tXHSpTcMVHYVJDgJloKKnJSPZWvi.owLLGBXoptCnUJbTudkujNheVlyBB(this.eLTtHViuHzdMZFSsGlPTDiEHyVmp) > 0;
		if (this.NgJrSSCfdVptewrhtJeryVnMHIuI)
		{
			this.JjyYZxEmBMlrNGnbVBDMcREoRquh = 2;
		}
		this.EhSVDUhSvMILqcqKEwBxDDKmSLde = new float[this.JjyYZxEmBMlrNGnbVBDMcREoRquh];
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x00022E31 File Offset: 0x00021031
	protected override void qpSexWGnkbaKiZLUHgdKNBGJmdUm()
	{
		this.oOiChAUJyrjsNRkmCzbkhTdcJwEA(this.jXlvqKjNqXFgqdDIWekKJqHvuROo as JPSWDWWOyccZXQZmZhvVdInnbBCB);
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x0007B75C File Offset: 0x0007995C
	protected override void brNCkNDfvBNOsgBNnPeBHpUmYqQS()
	{
		if (this.jXlvqKjNqXFgqdDIWekKJqHvuROo == null || !this.jXlvqKjNqXFgqdDIWekKJqHvuROo.IsValid)
		{
			return;
		}
		if (!this.XTONHzsBgNGmPYNPAbozfyuvzXCsA())
		{
			this.jXlvqKjNqXFgqdDIWekKJqHvuROo.Clear();
			return;
		}
		tXHSpTcMVHYVJDgJloKKnJSPZWvi.jZxBMlobzrSAxKHBDchOtfmLSqJG(this.jXlvqKjNqXFgqdDIWekKJqHvuROo);
		this.jXlvqKjNqXFgqdDIWekKJqHvuROo.Clear();
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x00022E44 File Offset: 0x00021044
	private float zTMuvZFRshmxlxYGeSuDngCpbiuK(int A_1)
	{
		if (A_1 == 0)
		{
			return 0f;
		}
		return MathTools.ValueInNewRange((float)A_1, -32767f, 32768f, -1f, 1f);
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x0007B7B0 File Offset: 0x000799B0
	private int dtdjqiagBrOYnzArRyFcoSPWKNvA(short A_1)
	{
		switch (A_1)
		{
		case 0:
			return -1;
		case 1:
			return 0;
		case 2:
			return 9000;
		case 3:
			return 4500;
		case 4:
			return 18000;
		case 6:
			return 13500;
		case 8:
			return 27000;
		case 9:
			return 31500;
		case 12:
			return 22500;
		}
		return -1;
	}

	// Token: 0x04000EFF RID: 3839
	public readonly int iDYAHgITsXYbPFbMGjEmOEpRCJqCb;

	// Token: 0x04000F00 RID: 3840
	public readonly int zZjWwYZInyqUlrargVncKPWdDpefA;

	// Token: 0x04000F01 RID: 3841
	public readonly int UvagAbLZugugcxuTRTWBBVyzPWOu;

	// Token: 0x04000F02 RID: 3842
	public readonly int MdTCIfhXwmBGVDnWXlGLNjESXtihA;

	// Token: 0x04000F03 RID: 3843
	public readonly short[] LlReCdUtooCGVyUjYTcrZfgQwslr;

	// Token: 0x04000F04 RID: 3844
	private readonly ButtonLoopSet pBqmpGJuJUebFPoJekIKvUQQTBaG;

	// Token: 0x04000F05 RID: 3845
	public readonly short[] aIvGyhBRxUKwktpltGnjPHMcvTIe;

	// Token: 0x04000F06 RID: 3846
	public readonly short[] bvNsgBuLHMHQnmaNotvPqaePPNWq;

	// Token: 0x04000F07 RID: 3847
	private bool lXFeftKlnwmQRDmrieJBndoYLgDk;
}

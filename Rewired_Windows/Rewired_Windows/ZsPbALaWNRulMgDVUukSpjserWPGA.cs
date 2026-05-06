using System;
using System.Runtime.InteropServices;

// Token: 0x0200004A RID: 74
internal class ZsPbALaWNRulMgDVUukSpjserWPGA : IDisposable
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x060002BF RID: 703 RVA: 0x00003CA8 File Offset: 0x00001EA8
	public int obMmHiIkNKZgcBKYqCrkfyVvPSwbA
	{
		get
		{
			return this.YayIvWVCmXsWkoUfamkmlTgaZbV;
		}
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00003CB0 File Offset: 0x00001EB0
	public unsafe ZsPbALaWNRulMgDVUukSpjserWPGA(int A_1)
	{
		if (A_1 <= 0)
		{
			throw new Exception("size must be > 0!");
		}
		this.YayIvWVCmXsWkoUfamkmlTgaZbV = A_1;
		this.OIjLaJptAZOcOnAvXIbPgkyDnKKd = 0U;
		this.xXPjklyWXhSsnhyyRMPmwefTeTWJA = (byte*)(void*)Marshal.AllocHGlobal(A_1);
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00019EC4 File Offset: 0x000180C4
	public unsafe bool nwgYbISDqWDditzpTSFUMDUHtvJr(IntPtr A_1, int A_2, out ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_3)
	{
		if (this.xXPjklyWXhSsnhyyRMPmwefTeTWJA == null || A_2 <= 0)
		{
			A_3 = default(ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF);
			return false;
		}
		if (A_2 > this.YayIvWVCmXsWkoUfamkmlTgaZbV)
		{
			throw new Exception("Length is larger than the buffer.");
		}
		if ((ulong)(this.OIjLaJptAZOcOnAvXIbPgkyDnKKd + (uint)A_2) >= (ulong)((long)this.YayIvWVCmXsWkoUfamkmlTgaZbV))
		{
			this.OIjLaJptAZOcOnAvXIbPgkyDnKKd = 0U;
			if (this.qYNoAQQNkwDYmCyxfDpEhBviOfIX == 254)
			{
				this.qYNoAQQNkwDYmCyxfDpEhBviOfIX = 0;
				this.eChAafDfyKgGECiZvaekciRrznCjA = true;
			}
			else
			{
				this.qYNoAQQNkwDYmCyxfDpEhBviOfIX += 1;
			}
		}
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.sZpAMEdJOxQeQRQQSGkziuhKiQXoA((void*)(this.xXPjklyWXhSsnhyyRMPmwefTeTWJA + this.OIjLaJptAZOcOnAvXIbPgkyDnKKd), (void*)A_1, new UIntPtr((uint)A_2));
		A_3 = new ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF(this.qYNoAQQNkwDYmCyxfDpEhBviOfIX, this.OIjLaJptAZOcOnAvXIbPgkyDnKKd, A_2);
		this.OIjLaJptAZOcOnAvXIbPgkyDnKKd += (uint)A_2;
		return true;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00019F88 File Offset: 0x00018188
	public int GXiGCGCpRiqnkYPaBTGmAjPBzgur(ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_1, byte[] A_2)
	{
		if (A_2 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (A_2.Length < A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			throw new Exception("Buffer is not large enough to hold the data.");
		}
		if (!this.VmrJhlSBcBLWegymlHFWSqejhjCE(ref A_1))
		{
			return -1;
		}
		Marshal.Copy(this.aKNCbuJMGmWrPiRlTglFwmtqJSCiA(A_1), A_2, 0, A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ);
		return A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ;
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00019FE4 File Offset: 0x000181E4
	public unsafe int GXiGCGCpRiqnkYPaBTGmAjPBzgur(ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_1, IntPtr A_2, int A_3)
	{
		if (A_2 == IntPtr.Zero)
		{
			throw new Exception("Buffer pointer is invalid.");
		}
		if (A_3 <= 0)
		{
			return -1;
		}
		if (A_3 < A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ)
		{
			throw new Exception("Buffer is not large enough to hold the data.");
		}
		if (!this.VmrJhlSBcBLWegymlHFWSqejhjCE(ref A_1))
		{
			return -1;
		}
		aPTFhcKXsMugbpYfeQRRuaRnxIuN.sZpAMEdJOxQeQRQQSGkziuhKiQXoA((void*)A_2, (void*)this.aKNCbuJMGmWrPiRlTglFwmtqJSCiA(A_1), new UIntPtr((uint)A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ));
		return A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00003CE6 File Offset: 0x00001EE6
	public unsafe IntPtr aKNCbuJMGmWrPiRlTglFwmtqJSCiA(ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_1)
	{
		if (this.xXPjklyWXhSsnhyyRMPmwefTeTWJA == null || !this.VmrJhlSBcBLWegymlHFWSqejhjCE(ref A_1))
		{
			return IntPtr.Zero;
		}
		return (IntPtr)((void*)(this.xXPjklyWXhSsnhyyRMPmwefTeTWJA + A_1.smZFTOLAUJdvNuUvLOfsnmoxuurG));
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00003D16 File Offset: 0x00001F16
	public unsafe bool uofBtPVXYUGITewcLubbkUZSsNLSA(ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_1, out IntPtr A_2)
	{
		if (this.xXPjklyWXhSsnhyyRMPmwefTeTWJA == null || !this.VmrJhlSBcBLWegymlHFWSqejhjCE(ref A_1))
		{
			A_2 = IntPtr.Zero;
			return false;
		}
		A_2 = (IntPtr)((void*)(this.xXPjklyWXhSsnhyyRMPmwefTeTWJA + A_1.smZFTOLAUJdvNuUvLOfsnmoxuurG));
		return true;
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0001A05C File Offset: 0x0001825C
	private bool VmrJhlSBcBLWegymlHFWSqejhjCE(ref ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF A_1)
	{
		int num = A_1.rAmAelRdcLYqicdyAGSjJRaEtevJ;
		if (num <= 0)
		{
			return false;
		}
		uint num2 = (uint)A_1.cdMgEYNmBreCWapOnGHQpfVnZoNbA;
		if (num2 > 254U)
		{
			return false;
		}
		if (num2 != (uint)this.qYNoAQQNkwDYmCyxfDpEhBviOfIX)
		{
			if (!this.eChAafDfyKgGECiZvaekciRrznCjA)
			{
				if (num2 + 1U != (uint)this.qYNoAQQNkwDYmCyxfDpEhBviOfIX)
				{
					return false;
				}
			}
			else if (num2 > (uint)this.qYNoAQQNkwDYmCyxfDpEhBviOfIX)
			{
				if (this.qYNoAQQNkwDYmCyxfDpEhBviOfIX != 0 || num2 != 254U)
				{
					return false;
				}
			}
			else if (num2 + 1U != (uint)this.qYNoAQQNkwDYmCyxfDpEhBviOfIX)
			{
				return false;
			}
			if (A_1.smZFTOLAUJdvNuUvLOfsnmoxuurG < this.OIjLaJptAZOcOnAvXIbPgkyDnKKd)
			{
				return false;
			}
		}
		else if ((ulong)A_1.smZFTOLAUJdvNuUvLOfsnmoxuurG + (ulong)((long)num) > (ulong)this.OIjLaJptAZOcOnAvXIbPgkyDnKKd)
		{
			return false;
		}
		return (ulong)A_1.smZFTOLAUJdvNuUvLOfsnmoxuurG + (ulong)((long)num) <= (ulong)((long)this.YayIvWVCmXsWkoUfamkmlTgaZbV);
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00003D4C File Offset: 0x00001F4C
	public void Dispose()
	{
		this.GrwGosUQDXkAAFogxIRNahwqTVnCA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0001A108 File Offset: 0x00018308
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

	// Token: 0x060002C9 RID: 713 RVA: 0x00003D5B File Offset: 0x00001F5B
	protected unsafe virtual void GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA)
		{
			return;
		}
		if (this.xXPjklyWXhSsnhyyRMPmwefTeTWJA != null)
		{
			Marshal.FreeHGlobal((IntPtr)((void*)this.xXPjklyWXhSsnhyyRMPmwefTeTWJA));
		}
		this.oceCNPFdzdXRWuZCiaVXCAdPuSIMA = true;
	}

	// Token: 0x04000481 RID: 1153
	private const byte yBDpylMNpmpkDuBYaoYTLasHLVtp = 254;

	// Token: 0x04000482 RID: 1154
	private uint OIjLaJptAZOcOnAvXIbPgkyDnKKd;

	// Token: 0x04000483 RID: 1155
	private int YayIvWVCmXsWkoUfamkmlTgaZbV;

	// Token: 0x04000484 RID: 1156
	private unsafe byte* xXPjklyWXhSsnhyyRMPmwefTeTWJA;

	// Token: 0x04000485 RID: 1157
	private byte qYNoAQQNkwDYmCyxfDpEhBviOfIX;

	// Token: 0x04000486 RID: 1158
	private bool eChAafDfyKgGECiZvaekciRrznCjA;

	// Token: 0x04000487 RID: 1159
	private bool oceCNPFdzdXRWuZCiaVXCAdPuSIMA;

	// Token: 0x0200004B RID: 75
	public struct CTvkogzvZrgvdoFLaiJFajTXIJYF
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00003D89 File Offset: 0x00001F89
		public byte cdMgEYNmBreCWapOnGHQpfVnZoNbA
		{
			get
			{
				return this.qYNoAQQNkwDYmCyxfDpEhBviOfIX;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00003D91 File Offset: 0x00001F91
		public uint smZFTOLAUJdvNuUvLOfsnmoxuurG
		{
			get
			{
				return this.saMoDXetbBOUtxerSCbjKbAHRMpXA;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00003D99 File Offset: 0x00001F99
		public int rAmAelRdcLYqicdyAGSjJRaEtevJ
		{
			get
			{
				return this.nTAcykZjRrYDXiXDLlmxJjabApTF;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00003DA1 File Offset: 0x00001FA1
		public CTvkogzvZrgvdoFLaiJFajTXIJYF(byte A_1, uint A_2, int A_3)
		{
			this.qYNoAQQNkwDYmCyxfDpEhBviOfIX = A_1;
			this.saMoDXetbBOUtxerSCbjKbAHRMpXA = A_2;
			this.nTAcykZjRrYDXiXDLlmxJjabApTF = A_3;
			if (this.nTAcykZjRrYDXiXDLlmxJjabApTF < 0)
			{
				this.nTAcykZjRrYDXiXDLlmxJjabApTF = 0;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00003DC8 File Offset: 0x00001FC8
		public static ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF njYFzWrFncfXuaCzQgbldydGFRcg
		{
			get
			{
				return ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF.iyLDtoAAoVTTWOjGPNzAspSxgVMS;
			}
		}

		// Token: 0x04000488 RID: 1160
		private byte qYNoAQQNkwDYmCyxfDpEhBviOfIX;

		// Token: 0x04000489 RID: 1161
		private uint saMoDXetbBOUtxerSCbjKbAHRMpXA;

		// Token: 0x0400048A RID: 1162
		private int nTAcykZjRrYDXiXDLlmxJjabApTF;

		// Token: 0x0400048B RID: 1163
		private static ZsPbALaWNRulMgDVUukSpjserWPGA.CTvkogzvZrgvdoFLaiJFajTXIJYF iyLDtoAAoVTTWOjGPNzAspSxgVMS;
	}
}

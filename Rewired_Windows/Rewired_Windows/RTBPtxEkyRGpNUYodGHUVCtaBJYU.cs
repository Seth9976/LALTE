using System;
using Rewired;
using Rewired.Platforms.Windows.WindowsGamingInput;

// Token: 0x02000067 RID: 103
internal sealed class RTBPtxEkyRGpNUYodGHUVCtaBJYU : LvxKRxBGoLdOxnlDAlWBTIHiDGDT
{
	// Token: 0x17000073 RID: 115
	// (get) Token: 0x060003B9 RID: 953 RVA: 0x00004243 File Offset: 0x00002443
	public dgXzEpWBmtAwcdmCeKrmlItfBabv wwrUuWUkuFkFsKQSpOPgFqpwtlbr
	{
		get
		{
			return this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA;
		}
	}

	// Token: 0x060003BA RID: 954 RVA: 0x0000424B File Offset: 0x0000244B
	public RTBPtxEkyRGpNUYodGHUVCtaBJYU(dgXzEpWBmtAwcdmCeKrmlItfBabv A_1, int A_2, Action<dgXzEpWBmtAwcdmCeKrmlItfBabv, CVOkSQrlWinPnGGnfRoOpwdBZJbj> A_3)
		: base(WGIDeviceType.Gamepad, A_1, A_2, 14, 6, 0)
	{
		if (dgXzEpWBmtAwcdmCeKrmlItfBabv.nHoBdOFLukwYbbbnKZvUEofQVGxRA(A_1, null))
		{
			throw new ArgumentNullException("gamepad");
		}
		if (A_3 == null)
		{
			throw new ArgumentNullException("commitVibrationDelegate");
		}
		this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA = A_1;
		this.ygJDgLvGjkbhTorvGENxcpFRbuBFA = A_3;
	}

	// Token: 0x060003BB RID: 955 RVA: 0x0001B494 File Offset: 0x00019694
	public void SKafFYgRMykEHISOizVznHJwmOrfb(dnlnIQjvgfrDMLHOyYCtQYJiWjaO A_1, double A_2)
	{
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(0, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.A) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(1, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.B) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(2, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.X) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(3, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.Y) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(4, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.LeftShoulder) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(5, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.RightShoulder) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(6, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.View) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(7, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.Menu) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(8, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.LeftThumbstick) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(9, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.RightThumbstick) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(10, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.DPadUp) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(11, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.DPadRight) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(12, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.DPadDown) > GamepadButtons.None, A_2);
		this.wFpiqDFGscollAItHNVQnpVhrAiYD.SetValue(13, (A_1.LvUKwXgAzNmdSRejgNvhWgcAhxQM & GamepadButtons.DPadLeft) > GamepadButtons.None, A_2);
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[0].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.qRgQBUlBTZtgEkaxsaImXlrLmJOT;
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[1].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.ypXJhoTiADPIgypVqLPokKSaeKvN;
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[2].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.CHNNgFzdHztlRIRAneezGEiyuaiQ;
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[3].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.LcSXlTfGsXNzQGyLFnUPkLSxDDdD;
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[4].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA;
		this.KVXAFjupTdNNiEpwibHnAiwKSYQnA[5].YrgAYpAZDOaABbrREYaBPPjtMBtBA = (float)A_1.xahzUdbtPEVSKHiUylEvoDobqUon;
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060003BC RID: 956 RVA: 0x000028E8 File Offset: 0x00000AE8
	public override bool vZsCFMzIQdCYrzpMHTZFDDnFjjqfA
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060003BD RID: 957 RVA: 0x0000428A File Offset: 0x0000248A
	public override int LivLFXmWygpJjzwKpGYiUVAeaupP
	{
		get
		{
			return 4;
		}
	}

	// Token: 0x060003BE RID: 958 RVA: 0x0000428D File Offset: 0x0000248D
	public override void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		base.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_1);
		this.mJxzDNyOGLZcABqSTbpWBfcVFQse();
	}

	// Token: 0x060003BF RID: 959 RVA: 0x0001B690 File Offset: 0x00019890
	public override void bULohHmWjBaCsMFjciwnoctJjkzc(LCXDCxFRiVYCKpeRaUWLhfWDglzNA A_1)
	{
		base.bULohHmWjBaCsMFjciwnoctJjkzc(A_1);
		RTBPtxEkyRGpNUYodGHUVCtaBJYU rtbptxEkyRGpNUYodGHUVCtaBJYU = A_1 as RTBPtxEkyRGpNUYodGHUVCtaBJYU;
		if (rtbptxEkyRGpNUYodGHUVCtaBJYU == null)
		{
			return;
		}
		this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA = rtbptxEkyRGpNUYodGHUVCtaBJYU.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x0001B6BC File Offset: 0x000198BC
	public override float HbbTbRFVTcBzgkcdLdXvTrSoXIfF(int A_1)
	{
		CVOkSQrlWinPnGGnfRoOpwdBZJbj cvokSQrlWinPnGGnfRoOpwdBZJbj = this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA.QkzYxcURQkmLrMnsreqiRwafOlQd;
		switch (A_1)
		{
		case 0:
			return (float)cvokSQrlWinPnGGnfRoOpwdBZJbj.lDzSjZnOyDFsCjsUCIIqjjqPkItx;
		case 1:
			return (float)cvokSQrlWinPnGGnfRoOpwdBZJbj.LpdOeEoeqTdbiXpDukjvBeBumvsq;
		case 2:
			return (float)cvokSQrlWinPnGGnfRoOpwdBZJbj.NjfbxqmQAVTWiGxRLAPZGrswtZFA;
		case 3:
			return (float)cvokSQrlWinPnGGnfRoOpwdBZJbj.xahzUdbtPEVSKHiUylEvoDobqUon;
		default:
			return 0f;
		}
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0001B714 File Offset: 0x00019914
	public override void vvdcSqUTHAhXvlKWfHpvBINTDtQIA(int A_1, float A_2, bool A_3)
	{
		if (A_1 < 0 || A_1 >= 4)
		{
			return;
		}
		if (A_2 < 0f)
		{
			A_2 = 0f;
		}
		else if (A_2 > 1f)
		{
			A_2 = 1f;
		}
		if (A_3)
		{
			this.nfWSDUVSUoJvekyJRjAUeGrGJKEY(ref this.NGLOozfpletKOJMxGquKvKyAwhhX);
		}
		switch (A_1)
		{
		case 0:
			this.NGLOozfpletKOJMxGquKvKyAwhhX.lDzSjZnOyDFsCjsUCIIqjjqPkItx = (double)A_2;
			break;
		case 1:
			this.NGLOozfpletKOJMxGquKvKyAwhhX.LpdOeEoeqTdbiXpDukjvBeBumvsq = (double)A_2;
			break;
		case 2:
			this.NGLOozfpletKOJMxGquKvKyAwhhX.NjfbxqmQAVTWiGxRLAPZGrswtZFA = (double)A_2;
			break;
		case 3:
			this.NGLOozfpletKOJMxGquKvKyAwhhX.xahzUdbtPEVSKHiUylEvoDobqUon = (double)A_2;
			break;
		}
		this.zeYMaUvrXGEAwtiIFlCqRAhUTGPg(false);
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x0000429C File Offset: 0x0000249C
	public override void yUJKoebjlETuxAzdtHdKeIGHUnQo()
	{
		this.nfWSDUVSUoJvekyJRjAUeGrGJKEY(ref this.NGLOozfpletKOJMxGquKvKyAwhhX);
		this.zeYMaUvrXGEAwtiIFlCqRAhUTGPg(true);
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x000042B1 File Offset: 0x000024B1
	private void mJxzDNyOGLZcABqSTbpWBfcVFQse()
	{
		if (this.BsdBovdwZZKAStDCJUgpMlBeqNJX)
		{
			this.XXJeZjIvoCbcSneTyeKUuplfVZVv();
		}
		this.NRFruPbvhmgWwVJNiJLzZBiGsjfF();
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x000042C7 File Offset: 0x000024C7
	private void NRFruPbvhmgWwVJNiJLzZBiGsjfF()
	{
		if (ReInput.unscaledTime < this.HIcYuVkBSNVqaTiNPcMECPXhVOXWA)
		{
			return;
		}
		if (!this.KkwYIWRQXebHjFHolMNFFIarsxoP(ref this.NGLOozfpletKOJMxGquKvKyAwhhX))
		{
			return;
		}
		this.zeYMaUvrXGEAwtiIFlCqRAhUTGPg(true);
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x000042ED File Offset: 0x000024ED
	private void zeYMaUvrXGEAwtiIFlCqRAhUTGPg(bool A_1)
	{
		this.BsdBovdwZZKAStDCJUgpMlBeqNJX = true;
		if (A_1)
		{
			this.VmFVKwdJjgkTBIJCxKdzCjsZKUzR();
		}
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x000042FF File Offset: 0x000024FF
	private void XXJeZjIvoCbcSneTyeKUuplfVZVv()
	{
		if (!this.BsdBovdwZZKAStDCJUgpMlBeqNJX)
		{
			return;
		}
		if (ReInput.unscaledTime < this.VuGeecsnJmeFDqlLMhupcocGEjvXA + 0.009999999776482582)
		{
			return;
		}
		this.VmFVKwdJjgkTBIJCxKdzCjsZKUzR();
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x0001B7B4 File Offset: 0x000199B4
	private void VmFVKwdJjgkTBIJCxKdzCjsZKUzR()
	{
		if (!this.KkwYIWRQXebHjFHolMNFFIarsxoP(ref this.NGLOozfpletKOJMxGquKvKyAwhhX) && !this.KkwYIWRQXebHjFHolMNFFIarsxoP(ref this.caVxglYnTVTVAuGlaBePjpBBLdpp))
		{
			this.BsdBovdwZZKAStDCJUgpMlBeqNJX = false;
			return;
		}
		this.ygJDgLvGjkbhTorvGENxcpFRbuBFA.Invoke(this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA, this.NGLOozfpletKOJMxGquKvKyAwhhX);
		double unscaledTime = ReInput.unscaledTime;
		this.HIcYuVkBSNVqaTiNPcMECPXhVOXWA = unscaledTime + 1.5;
		this.VuGeecsnJmeFDqlLMhupcocGEjvXA = unscaledTime;
		this.rXbRmHvcMWykzQpEdjdgONGuCcCJA(ref this.NGLOozfpletKOJMxGquKvKyAwhhX, ref this.caVxglYnTVTVAuGlaBePjpBBLdpp);
		this.BsdBovdwZZKAStDCJUgpMlBeqNJX = false;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x0001B834 File Offset: 0x00019A34
	private bool KkwYIWRQXebHjFHolMNFFIarsxoP(ref CVOkSQrlWinPnGGnfRoOpwdBZJbj A_1)
	{
		return A_1.lDzSjZnOyDFsCjsUCIIqjjqPkItx > 0.0 || A_1.LpdOeEoeqTdbiXpDukjvBeBumvsq > 0.0 || A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA > 0.0 || A_1.xahzUdbtPEVSKHiUylEvoDobqUon > 0.0;
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x00004328 File Offset: 0x00002528
	private void nfWSDUVSUoJvekyJRjAUeGrGJKEY(ref CVOkSQrlWinPnGGnfRoOpwdBZJbj A_1)
	{
		A_1.lDzSjZnOyDFsCjsUCIIqjjqPkItx = 0.0;
		A_1.LpdOeEoeqTdbiXpDukjvBeBumvsq = 0.0;
		A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA = 0.0;
		A_1.xahzUdbtPEVSKHiUylEvoDobqUon = 0.0;
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00004366 File Offset: 0x00002566
	private void rXbRmHvcMWykzQpEdjdgONGuCcCJA(ref CVOkSQrlWinPnGGnfRoOpwdBZJbj A_1, ref CVOkSQrlWinPnGGnfRoOpwdBZJbj A_2)
	{
		A_2.lDzSjZnOyDFsCjsUCIIqjjqPkItx = A_1.lDzSjZnOyDFsCjsUCIIqjjqPkItx;
		A_2.LpdOeEoeqTdbiXpDukjvBeBumvsq = A_1.LpdOeEoeqTdbiXpDukjvBeBumvsq;
		A_2.NjfbxqmQAVTWiGxRLAPZGrswtZFA = A_1.NjfbxqmQAVTWiGxRLAPZGrswtZFA;
		A_2.xahzUdbtPEVSKHiUylEvoDobqUon = A_1.xahzUdbtPEVSKHiUylEvoDobqUon;
	}

	// Token: 0x060003CB RID: 971 RVA: 0x0001B888 File Offset: 0x00019A88
	protected override bool GrwGosUQDXkAAFogxIRNahwqTVnCA(bool A_1)
	{
		if (base.GrwGosUQDXkAAFogxIRNahwqTVnCA(A_1))
		{
			return true;
		}
		if (A_1 && dgXzEpWBmtAwcdmCeKrmlItfBabv.BCEfFSCzhkjPlHIhWPPFtDbPTSJB(this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA, null))
		{
			try
			{
				this.HRHKFNkmJDkJyMHtQeTtdKQJhIpbA.QkzYxcURQkmLrMnsreqiRwafOlQd = default(CVOkSQrlWinPnGGnfRoOpwdBZJbj);
			}
			catch
			{
			}
		}
		return false;
	}

	// Token: 0x040004D4 RID: 1236
	private const int HMCjECmJwUrZfpiLrAJUoBZdEGkIA = 14;

	// Token: 0x040004D5 RID: 1237
	private const int SDjJdagqrhCgNtNyFiiKkVyHggeY = 6;

	// Token: 0x040004D6 RID: 1238
	private const int fCazXFatwdQjItjGmIZfhkYVhBGU = 0;

	// Token: 0x040004D7 RID: 1239
	private const int yWwRPLfZDVNArIcTqOdiSuBCOaqF = 4;

	// Token: 0x040004D8 RID: 1240
	private const bool bniZbaELVQduPyLUUMiwkSPtGTcc = true;

	// Token: 0x040004D9 RID: 1241
	private dgXzEpWBmtAwcdmCeKrmlItfBabv HRHKFNkmJDkJyMHtQeTtdKQJhIpbA;

	// Token: 0x040004DA RID: 1242
	private CVOkSQrlWinPnGGnfRoOpwdBZJbj NGLOozfpletKOJMxGquKvKyAwhhX;

	// Token: 0x040004DB RID: 1243
	private CVOkSQrlWinPnGGnfRoOpwdBZJbj caVxglYnTVTVAuGlaBePjpBBLdpp;

	// Token: 0x040004DC RID: 1244
	private double HIcYuVkBSNVqaTiNPcMECPXhVOXWA;

	// Token: 0x040004DD RID: 1245
	private bool BsdBovdwZZKAStDCJUgpMlBeqNJX;

	// Token: 0x040004DE RID: 1246
	private double VuGeecsnJmeFDqlLMhupcocGEjvXA;

	// Token: 0x040004DF RID: 1247
	private Action<dgXzEpWBmtAwcdmCeKrmlItfBabv, CVOkSQrlWinPnGGnfRoOpwdBZJbj> ygJDgLvGjkbhTorvGENxcpFRbuBFA;
}

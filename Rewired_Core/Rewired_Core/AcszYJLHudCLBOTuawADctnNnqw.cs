using System;
using Rewired;

// Token: 0x02000078 RID: 120
internal sealed class AcszYJLHudCLBOTuawADctnNnqw : IControllerTemplateElementSource, IControllerTemplateAxisSource, IControllerTemplateButtonSource
{
	// Token: 0x06000546 RID: 1350 RVA: 0x00044AF4 File Offset: 0x00042CF4
	internal AcszYJLHudCLBOTuawADctnNnqw(ControllerTemplateElementType A_1, bool A_2, IControllerElementTarget A_3, IControllerElementTarget A_4, IControllerElementTarget A_5)
	{
		if (A_3 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (A_5 == null)
		{
			throw new ArgumentNullException("positiveTarget");
		}
		if (A_4 == null)
		{
			throw new ArgumentNullException("negativeTarget");
		}
		this.QGMouvoHimcMgybItOPcFnXFejRhA = A_1;
		this.vTRiSSSNSCNjEOSfqGIjcpZClMDM = A_2;
		this.FGZCvxzkiYimYhhXQxnhPyQhawOaA = A_3;
		this.SZeOuhgfsPQMKuLLCYiAUtoIeSod = A_4;
		this.FlAQvmfHkRbhLHAVawwtGZDCzIXAA = A_5;
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000547 RID: 1351 RVA: 0x00015A61 File Offset: 0x00013C61
	ControllerTemplateElementSourceType IControllerTemplateElementSource.type
	{
		get
		{
			return HlJJhrOCNRZFbalBBztYxXocpltn.zpcmcolEtwqbjPHwnQsrNFwPxMEY(this.QGMouvoHimcMgybItOPcFnXFejRhA, false);
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000548 RID: 1352 RVA: 0x00015A6F File Offset: 0x00013C6F
	bool IControllerTemplateAxisSource.splitAxis
	{
		get
		{
			return this.vTRiSSSNSCNjEOSfqGIjcpZClMDM;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000549 RID: 1353 RVA: 0x00015A77 File Offset: 0x00013C77
	IControllerElementTarget IControllerTemplateAxisSource.fullTarget
	{
		get
		{
			return this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x0600054A RID: 1354 RVA: 0x00015A7F File Offset: 0x00013C7F
	IControllerElementTarget IControllerTemplateAxisSource.positiveTarget
	{
		get
		{
			return this.SZeOuhgfsPQMKuLLCYiAUtoIeSod;
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x0600054B RID: 1355 RVA: 0x00015A87 File Offset: 0x00013C87
	IControllerElementTarget IControllerTemplateAxisSource.negativeTarget
	{
		get
		{
			return this.FlAQvmfHkRbhLHAVawwtGZDCzIXAA;
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x0600054C RID: 1356 RVA: 0x00015A77 File Offset: 0x00013C77
	IControllerElementTarget IControllerTemplateButtonSource.target
	{
		get
		{
			return this.FGZCvxzkiYimYhhXQxnhPyQhawOaA;
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00015A8F File Offset: 0x00013C8F
	internal static AcszYJLHudCLBOTuawADctnNnqw oCqyOkBMTjujaNPunypvaiOHpJWL(ControllerTemplateElementType A_0)
	{
		return new AcszYJLHudCLBOTuawADctnNnqw(A_0, false, lmkdoADpBIptybpFoZYnzosbkFuL.oCqyOkBMTjujaNPunypvaiOHpJWL(), lmkdoADpBIptybpFoZYnzosbkFuL.oCqyOkBMTjujaNPunypvaiOHpJWL(), lmkdoADpBIptybpFoZYnzosbkFuL.oCqyOkBMTjujaNPunypvaiOHpJWL());
	}

	// Token: 0x04000373 RID: 883
	private ControllerTemplateElementType QGMouvoHimcMgybItOPcFnXFejRhA;

	// Token: 0x04000374 RID: 884
	private bool vTRiSSSNSCNjEOSfqGIjcpZClMDM;

	// Token: 0x04000375 RID: 885
	private IControllerElementTarget FGZCvxzkiYimYhhXQxnhPyQhawOaA;

	// Token: 0x04000376 RID: 886
	private IControllerElementTarget SZeOuhgfsPQMKuLLCYiAUtoIeSod;

	// Token: 0x04000377 RID: 887
	private IControllerElementTarget FlAQvmfHkRbhLHAVawwtGZDCzIXAA;
}

using System;
using System.Runtime.CompilerServices;
using Rewired;
using Rewired.Interfaces;
using Rewired.Utils.Classes.Utility;

// Token: 0x0200007B RID: 123
internal sealed class lmkdoADpBIptybpFoZYnzosbkFuL : IDisposable, IControllerElementTarget, IPoolableObject, IPoolableObject_Internal
{
	// Token: 0x06000565 RID: 1381 RVA: 0x00015BF3 File Offset: 0x00013DF3
	internal lmkdoADpBIptybpFoZYnzosbkFuL(Controller A_1, int A_2, AxisRange A_3)
	{
		this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1;
		this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_2;
		this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_3;
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x00015C10 File Offset: 0x00013E10
	internal void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(ControllerElementTarget A_1)
	{
		this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1.controller;
		this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_1.elementIdentifierId;
		this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1.axisRange;
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x00015C39 File Offset: 0x00013E39
	internal void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(IControllerElementTarget A_1)
	{
		this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = A_1.controller;
		this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_1.elementIdentifierId;
		this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1.axisRange;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x00015C5F File Offset: 0x00013E5F
	internal void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(lmkdoADpBIptybpFoZYnzosbkFuL A_1)
	{
		this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06000569 RID: 1385 RVA: 0x00015C68 File Offset: 0x00013E68
	public int elementIdentifierId
	{
		get
		{
			return this.GMCfhPDQGHVYePTmYCeGLnrvPnD;
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x0600056A RID: 1386 RVA: 0x00015C70 File Offset: 0x00013E70
	public AxisRange axisRange
	{
		get
		{
			return this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x0600056B RID: 1387 RVA: 0x00015C78 File Offset: 0x00013E78
	public bool hasTarget
	{
		get
		{
			return this.element != null;
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x0600056C RID: 1388 RVA: 0x00015C83 File Offset: 0x00013E83
	public ControllerElementType elementType
	{
		get
		{
			if (this.element == null)
			{
				return ControllerElementType.Axis;
			}
			return this.element.type;
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x0600056D RID: 1389 RVA: 0x00044C90 File Offset: 0x00042E90
	public string descriptiveName
	{
		get
		{
			if (this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb == null)
			{
				return string.Empty;
			}
			ControllerElementIdentifier elementIdentifierById = this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
			if (elementIdentifierById == null)
			{
				return string.Empty;
			}
			Controller.Element elementById = this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
			if (elementById == null)
			{
				return string.Empty;
			}
			return elementIdentifierById.GetDisplayName(elementById.type, this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA);
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x0600056E RID: 1390 RVA: 0x00015C9A File Offset: 0x00013E9A
	public Controller controller
	{
		get
		{
			return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x0600056F RID: 1391 RVA: 0x00015CA2 File Offset: 0x00013EA2
	public Controller.Element element
	{
		get
		{
			if (this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb == null)
			{
				return null;
			}
			if (this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD) == null)
			{
				return null;
			}
			return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000570 RID: 1392 RVA: 0x00015CD4 File Offset: 0x00013ED4
	public ControllerElementIdentifier eeIcmNMXIFRethJTwnPSTGNBHlQaA
	{
		get
		{
			if (this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb == null)
			{
				return null;
			}
			return this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000571 RID: 1393 RVA: 0x00015CF1 File Offset: 0x00013EF1
	// (set) Token: 0x06000572 RID: 1394 RVA: 0x00015CF9 File Offset: 0x00013EF9
	IObjectPool IPoolableObject_Internal.pool
	{
		get
		{
			return this.UuDEYwdpXNvqctyiYjfcsEUgoKNV;
		}
		set
		{
			this.UuDEYwdpXNvqctyiYjfcsEUgoKNV = value;
		}
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x00015D02 File Offset: 0x00013F02
	void IPoolableObject_Internal.qEPrqTBfRjAUpfydinQfNkZESWuKA()
	{
		this.jrvcFGeRdgfvwnPUNnLhWOITJfOgb = null;
		this.GMCfhPDQGHVYePTmYCeGLnrvPnD = -1;
		this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = AxisRange.Full;
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00015D19 File Offset: 0x00013F19
	void IPoolableObject.Return()
	{
		if (this.UuDEYwdpXNvqctyiYjfcsEUgoKNV == null)
		{
			return;
		}
		this.UuDEYwdpXNvqctyiYjfcsEUgoKNV.Return(this);
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00015D31 File Offset: 0x00013F31
	internal static lmkdoADpBIptybpFoZYnzosbkFuL MhsqbZbPJOnvVXrSREDMULmCAAzU()
	{
		if (lmkdoADpBIptybpFoZYnzosbkFuL.YojcEQEpNXnVMlKmoEBwrmdidWOYA == null)
		{
			lmkdoADpBIptybpFoZYnzosbkFuL.YojcEQEpNXnVMlKmoEBwrmdidWOYA = new ObjectPool<lmkdoADpBIptybpFoZYnzosbkFuL>(new Func<lmkdoADpBIptybpFoZYnzosbkFuL>(lmkdoADpBIptybpFoZYnzosbkFuL.atCZiNsvqgqugqbNOhZxcxtvKohF.<>9.vStbxlBELKpypmpFsEHYYWCzWJVwA));
		}
		return lmkdoADpBIptybpFoZYnzosbkFuL.YojcEQEpNXnVMlKmoEBwrmdidWOYA.Get();
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x00015D6D File Offset: 0x00013F6D
	internal static lmkdoADpBIptybpFoZYnzosbkFuL MhsqbZbPJOnvVXrSREDMULmCAAzU(ControllerElementTarget A_0)
	{
		lmkdoADpBIptybpFoZYnzosbkFuL lmkdoADpBIptybpFoZYnzosbkFuL = lmkdoADpBIptybpFoZYnzosbkFuL.MhsqbZbPJOnvVXrSREDMULmCAAzU();
		lmkdoADpBIptybpFoZYnzosbkFuL.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_0);
		return lmkdoADpBIptybpFoZYnzosbkFuL;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00015D7B File Offset: 0x00013F7B
	internal static void DmyCQiKYQkNoCeRVTEuGRXSuDhIr(lmkdoADpBIptybpFoZYnzosbkFuL A_0)
	{
		if (A_0 == null || lmkdoADpBIptybpFoZYnzosbkFuL.YojcEQEpNXnVMlKmoEBwrmdidWOYA == null)
		{
			return;
		}
		lmkdoADpBIptybpFoZYnzosbkFuL.YojcEQEpNXnVMlKmoEBwrmdidWOYA.Return(A_0);
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00015D94 File Offset: 0x00013F94
	internal static lmkdoADpBIptybpFoZYnzosbkFuL oCqyOkBMTjujaNPunypvaiOHpJWL()
	{
		return new lmkdoADpBIptybpFoZYnzosbkFuL(null, -1, AxisRange.Full);
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x00015D9E File Offset: 0x00013F9E
	void IDisposable.Dispose()
	{
		this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00044CF4 File Offset: 0x00042EF4
	protected override void vXMaErbskEnccyUWyRSfWJsZOxCB()
	{
		try
		{
			this.tGqzjExzBSlccHBnMfWxhJMKNAxAA(false);
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x00015DAD File Offset: 0x00013FAD
	private void tGqzjExzBSlccHBnMfWxhJMKNAxAA(bool A_1)
	{
		if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
		{
			return;
		}
		if (A_1)
		{
			((IPoolableObject)this).Return();
		}
		this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
	}

	// Token: 0x0400037C RID: 892
	private static ObjectPool<lmkdoADpBIptybpFoZYnzosbkFuL> YojcEQEpNXnVMlKmoEBwrmdidWOYA;

	// Token: 0x0400037D RID: 893
	private Controller jrvcFGeRdgfvwnPUNnLhWOITJfOgb;

	// Token: 0x0400037E RID: 894
	private int GMCfhPDQGHVYePTmYCeGLnrvPnD;

	// Token: 0x0400037F RID: 895
	private AxisRange eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;

	// Token: 0x04000380 RID: 896
	private IObjectPool UuDEYwdpXNvqctyiYjfcsEUgoKNV;

	// Token: 0x04000381 RID: 897
	private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

	// Token: 0x0200007C RID: 124
	[CompilerGenerated]
	[Serializable]
	private sealed class atCZiNsvqgqugqbNOhZxcxtvKohF
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x00015DD4 File Offset: 0x00013FD4
		internal lmkdoADpBIptybpFoZYnzosbkFuL vStbxlBELKpypmpFsEHYYWCzWJVwA()
		{
			return lmkdoADpBIptybpFoZYnzosbkFuL.oCqyOkBMTjujaNPunypvaiOHpJWL();
		}

		// Token: 0x04000382 RID: 898
		public static readonly lmkdoADpBIptybpFoZYnzosbkFuL.atCZiNsvqgqugqbNOhZxcxtvKohF <>9 = new lmkdoADpBIptybpFoZYnzosbkFuL.atCZiNsvqgqugqbNOhZxcxtvKohF();

		// Token: 0x04000383 RID: 899
		public static Func<lmkdoADpBIptybpFoZYnzosbkFuL> <>9__30_0;
	}
}

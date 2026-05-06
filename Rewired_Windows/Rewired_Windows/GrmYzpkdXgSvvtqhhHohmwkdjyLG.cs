using System;
using Rewired;
using Rewired.Utils.Classes.Utility;

// Token: 0x0200003E RID: 62
internal static class GrmYzpkdXgSvvtqhhHohmwkdjyLG
{
	// Token: 0x17000050 RID: 80
	// (get) Token: 0x06000259 RID: 601 RVA: 0x00003B4A File Offset: 0x00001D4A
	public static int spnXcmuQnvBgDHQwWdBOXZaiGATs
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.kQthlYEdGZCAwDqaroTaxoEHjgieA;
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x0600025A RID: 602 RVA: 0x00003B51 File Offset: 0x00001D51
	public static ThreadHelper eeBFHsNCLibymHnIeuVgliZyKVyR
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA;
		}
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x0600025B RID: 603 RVA: 0x00003B58 File Offset: 0x00001D58
	public static ThreadHelper wROxYzwWepYQGeSCVaNXBOuErmUL
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF;
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x0600025C RID: 604 RVA: 0x00003B51 File Offset: 0x00001D51
	public static ThreadHelper sKVpaQynDcgQVZolwLkjnbLLTMJp
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x0600025D RID: 605 RVA: 0x00003B58 File Offset: 0x00001D58
	public static ThreadHelper HFOBWwEMILqpFCGhCnhSAxJPLHpcA
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x0600025E RID: 606 RVA: 0x00003B51 File Offset: 0x00001D51
	public static ThreadHelper hlWJHSusgjZCILYuCmCsOguzNrfc
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA;
		}
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x0600025F RID: 607 RVA: 0x00003B51 File Offset: 0x00001D51
	public static ThreadHelper sleaQstThGfWJxeSAvPJGBUpEguCA
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA;
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000260 RID: 608 RVA: 0x00003B5F File Offset: 0x00001D5F
	public static bool RrjGVYHCVgOyZFugllpLZebsTujM
	{
		get
		{
			return GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA != null && GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA.isRunning;
		}
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00019968 File Offset: 0x00017B68
	public static void FawREQQHeBgfMkLmZBzCTsBvUlss(bool A_0)
	{
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.kQthlYEdGZCAwDqaroTaxoEHjgieA = ReInput.configVars.GetPlatformVar_joystickRefreshRate();
		if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA != null)
		{
			throw new Exception("Input Thread Manager is already initialized.");
		}
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA = ThreadHelper.CreateFixedTimeStep(GrmYzpkdXgSvvtqhhHohmwkdjyLG.kQthlYEdGZCAwDqaroTaxoEHjgieA, false, 0);
		GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA.Start(true);
		if (A_0)
		{
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF = ThreadHelper.CreateFixedTimeStep(100, false, 0);
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF.Start(true);
		}
		ReInput.UpdateStartedEvent += new Action<UpdateLoopType>(GrmYzpkdXgSvvtqhhHohmwkdjyLG.pJmtwqDAOtphnIDfTYyoWNRAeSYv);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x000199E4 File Offset: 0x00017BE4
	private static void pJmtwqDAOtphnIDfTYyoWNRAeSYv(UpdateLoopType A_0)
	{
		if (A_0 != UpdateLoopType.Update)
		{
			return;
		}
		int platformVar_joystickRefreshRate = ReInput.configVars.GetPlatformVar_joystickRefreshRate();
		if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.kQthlYEdGZCAwDqaroTaxoEHjgieA != platformVar_joystickRefreshRate)
		{
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.kQthlYEdGZCAwDqaroTaxoEHjgieA = platformVar_joystickRefreshRate;
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA.fixedTimeStepFPS = platformVar_joystickRefreshRate;
		}
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00019A1C File Offset: 0x00017C1C
	public static void GrwGosUQDXkAAFogxIRNahwqTVnCA()
	{
		ReInput.UpdateStartedEvent -= new Action<UpdateLoopType>(GrmYzpkdXgSvvtqhhHohmwkdjyLG.pJmtwqDAOtphnIDfTYyoWNRAeSYv);
		if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA != null)
		{
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA.WaitForActionQueueToFinish();
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA.Dispose();
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.bGeOoEPoWmXeWljbOORTLubvOOeA = null;
		}
		if (GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF != null)
		{
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF.WaitForActionQueueToFinish();
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF.Dispose();
			GrmYzpkdXgSvvtqhhHohmwkdjyLG.BLpjgPuREjbAXYADnXGarWcALpkF = null;
		}
	}

	// Token: 0x04000200 RID: 512
	private const bool AQKVbhgAfbkXXnLuEQVxZlGcjZFEA = false;

	// Token: 0x04000201 RID: 513
	private static int kQthlYEdGZCAwDqaroTaxoEHjgieA;

	// Token: 0x04000202 RID: 514
	private static ThreadHelper bGeOoEPoWmXeWljbOORTLubvOOeA;

	// Token: 0x04000203 RID: 515
	private static ThreadHelper BLpjgPuREjbAXYADnXGarWcALpkF;
}

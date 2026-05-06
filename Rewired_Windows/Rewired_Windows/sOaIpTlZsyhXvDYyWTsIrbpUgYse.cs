using System;
using System.Globalization;
using System.Runtime.CompilerServices;

// Token: 0x02000216 RID: 534
internal class sOaIpTlZsyhXvDYyWTsIrbpUgYse : pfEkINwKGJZTmlVgLWoXJJevscQy<CJbnfXIstdfurYicInLptPnGpDNx, DeKLoyNXUKYrOEECZAnXRBgexkLh>
{
	// Token: 0x06000DA6 RID: 3494 RVA: 0x0000A3BC File Offset: 0x000085BC
	public sOaIpTlZsyhXvDYyWTsIrbpUgYse()
	{
		this.LvUKwXgAzNmdSRejgNvhWgcAhxQM = new bool[8];
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0000A3D0 File Offset: 0x000085D0
	// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x0000A3D8 File Offset: 0x000085D8
	public int cLtYDLlFQWPUbhuqeJpqePaFXfqV { get; set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0000A3E1 File Offset: 0x000085E1
	// (set) Token: 0x06000DAA RID: 3498 RVA: 0x0000A3E9 File Offset: 0x000085E9
	public int UydCBCEBwmBRSokMcVkvzNzVaAXH { get; set; }

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0000A3F2 File Offset: 0x000085F2
	// (set) Token: 0x06000DAC RID: 3500 RVA: 0x0000A3FA File Offset: 0x000085FA
	public int KvdfQWOaLkUCanghPmNVByMCdbns { get; set; }

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0000A403 File Offset: 0x00008603
	// (set) Token: 0x06000DAE RID: 3502 RVA: 0x0000A40B File Offset: 0x0000860B
	public bool[] LvUKwXgAzNmdSRejgNvhWgcAhxQM { get; private set; }

	// Token: 0x06000DAF RID: 3503 RVA: 0x00032434 File Offset: 0x00030634
	public void Update(DeKLoyNXUKYrOEECZAnXRBgexkLh A_1)
	{
		int num = A_1.kpgIPrapgiFQfecDGwfvrTjmxEyBA;
		FLKWOQTIKXIKpJbinJkAoqNphetc flkwoqtikxikpJbinJkAoqNphetc = A_1.mPqykyDhUWDJEEXpbMisHZbSHgBQA;
		if (flkwoqtikxikpJbinJkAoqNphetc == FLKWOQTIKXIKpJbinJkAoqNphetc.X)
		{
			this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = num;
			return;
		}
		if (flkwoqtikxikpJbinJkAoqNphetc == FLKWOQTIKXIKpJbinJkAoqNphetc.Y)
		{
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH = num;
			return;
		}
		if (flkwoqtikxikpJbinJkAoqNphetc != FLKWOQTIKXIKpJbinJkAoqNphetc.Z)
		{
			int num2 = A_1.mPqykyDhUWDJEEXpbMisHZbSHgBQA - FLKWOQTIKXIKpJbinJkAoqNphetc.Buttons0;
			if (num2 >= 0 && num2 < 8)
			{
				this.LvUKwXgAzNmdSRejgNvhWgcAhxQM[num2] = (num & 128) != 0;
			}
			return;
		}
		this.KvdfQWOaLkUCanghPmNVByMCdbns = num;
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x0003249C File Offset: 0x0003069C
	public unsafe void MarshalFrom(IntPtr A_1)
	{
		CJbnfXIstdfurYicInLptPnGpDNx* ptr = (CJbnfXIstdfurYicInLptPnGpDNx*)(void*)A_1;
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = ptr->cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = ptr->UydCBCEBwmBRSokMcVkvzNzVaAXH;
		this.KvdfQWOaLkUCanghPmNVByMCdbns = ptr->KvdfQWOaLkUCanghPmNVByMCdbns;
		void* ptr2 = (void*)(&ptr->ibwyDUZsyWpaehwQXvhIfXeLXLaG);
		bool[] array;
		bool* ptr3;
		if ((array = this.LvUKwXgAzNmdSRejgNvhWgcAhxQM) == null || array.Length == 0)
		{
			ptr3 = null;
		}
		else
		{
			ptr3 = &array[0];
		}
		for (int i = 0; i < 8; i++)
		{
			ptr3[i] = (((byte*)ptr2)[i] & 128) > 0;
		}
		array = null;
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x00032520 File Offset: 0x00030720
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.InvariantCulture, "X: {0}, Y: {1}, Z: {2}, Buttons: {3}", new object[]
		{
			this.cLtYDLlFQWPUbhuqeJpqePaFXfqV,
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH,
			this.KvdfQWOaLkUCanghPmNVByMCdbns,
			ZiNOaFrniKUMktGdWABLCwLpDOLWA.KkhfMhigmwqOdGFoCBAsYUOMwehhB<bool>(";", this.LvUKwXgAzNmdSRejgNvhWgcAhxQM)
		});
	}

	// Token: 0x04002883 RID: 10371
	[CompilerGenerated]
	private int UymgKrfkrFkwYvDeaNOWelwrLdSUA;

	// Token: 0x04002884 RID: 10372
	[CompilerGenerated]
	private int HqubLSQLrpDmZEdUbmdUznOvMiPXA;

	// Token: 0x04002885 RID: 10373
	[CompilerGenerated]
	private int pWhsWLjlAphXScSddYBptoqfpoNH;

	// Token: 0x04002886 RID: 10374
	[CompilerGenerated]
	private bool[] DixibUSKnXnQPmIxMkLqdZMEWKQt;
}

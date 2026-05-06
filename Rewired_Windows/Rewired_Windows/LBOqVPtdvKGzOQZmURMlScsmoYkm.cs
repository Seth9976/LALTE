using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Config;
using Rewired.Utils;

// Token: 0x02000293 RID: 659
internal abstract class LBOqVPtdvKGzOQZmURMlScsmoYkm : naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x060013A6 RID: 5030 RVA: 0x0000C8D6 File Offset: 0x0000AAD6
	public LBOqVPtdvKGzOQZmURMlScsmoYkm(LBOqVPtdvKGzOQZmURMlScsmoYkm.HSDqRKCHcSHLIJkmKsjDLebUkJPsA A_1, byte A_2, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_3)
		: base(A_2, A_3)
	{
		this.CGSfcThUjAkZtfQNglqZXYZeqENQ = A_1;
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x0000C8E7 File Offset: 0x0000AAE7
	public virtual void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
	{
		if (this.CGSfcThUjAkZtfQNglqZXYZeqENQ == null)
		{
			return;
		}
		this.CGSfcThUjAkZtfQNglqZXYZeqENQ.LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(A_1);
	}

	// Token: 0x04002C78 RID: 11384
	internal LBOqVPtdvKGzOQZmURMlScsmoYkm.HSDqRKCHcSHLIJkmKsjDLebUkJPsA CGSfcThUjAkZtfQNglqZXYZeqENQ;

	// Token: 0x02000294 RID: 660
	internal abstract class HSDqRKCHcSHLIJkmKsjDLebUkJPsA
	{
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x0000C8FE File Offset: 0x0000AAFE
		protected int XWEQjGIZcaaKeoHoRiDgXuvgcMJDA
		{
			get
			{
				return this.NUJsgWTAZAYdjIZcJSqIADzPFflBA;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0000C906 File Offset: 0x0000AB06
		protected int[] ZYiIuzQExnrXHqWSGXuQsBZQHbEc
		{
			get
			{
				return this.kIOeJWFCfIgjdmlUgmqfWfArAPAD;
			}
		}

		// Token: 0x17000315 RID: 789
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x00038198 File Offset: 0x00036398
		public UpdateLoopType nrmYRgijMmnQxtAPugSqyjKUdiWL
		{
			set
			{
				if (this.QcViMzyKiznrSyRufrlkuBKvNNCb == (int)value)
				{
					return;
				}
				this.QcViMzyKiznrSyRufrlkuBKvNNCb = (int)value;
				this.EtiGofCkvoEseiIiGDrFfUhEJnAw = this.kIOeJWFCfIgjdmlUgmqfWfArAPAD[(int)value];
				this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = this.rHSroKgZXYclWmVyRsRFKeNwCapH[this.EtiGofCkvoEseiIiGDrFfUhEJnAw];
			}
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0000C90E File Offset: 0x0000AB0E
		public HSDqRKCHcSHLIJkmKsjDLebUkJPsA()
		{
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000381DC File Offset: 0x000363DC
		public void BBxBZofPZQyRnoisgTCyXNNVIzjBA(UpdateLoopSetting A_1, Func<UpdateLoopType, LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU> A_2)
		{
			if (this.XPreFomKiedepJAGQSrYDnErVKwaA)
			{
				Logger.LogError("Already initialized!");
				return;
			}
			this.kIOeJWFCfIgjdmlUgmqfWfArAPAD = new int[3];
			this.NUJsgWTAZAYdjIZcJSqIADzPFflBA = 0;
			List<LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU> list = new List<LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU>();
			using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
			{
				List<UpdateLoopType> list2 = tlist.list;
				EnumConverter.ToUpdateLoopTypes(A_1, list2);
				for (int i = 0; i < list2.Count; i++)
				{
					this.kIOeJWFCfIgjdmlUgmqfWfArAPAD[(int)list2[i]] = this.NUJsgWTAZAYdjIZcJSqIADzPFflBA;
					this.NUJsgWTAZAYdjIZcJSqIADzPFflBA++;
					list.Add(A_2.Invoke(list2[i]));
				}
			}
			this.rHSroKgZXYclWmVyRsRFKeNwCapH = list.ToArray();
			this.gHvqZIetRMnMXlDDLgSYcLOtlYqp = this.rHSroKgZXYclWmVyRsRFKeNwCapH[0];
			this.XPreFomKiedepJAGQSrYDnErVKwaA = true;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0000C91D File Offset: 0x0000AB1D
		private void qwFdrPzZrpwcUXNhKfnSyrtmfXdW(UpdateLoopType A_1, LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU A_2)
		{
			this.rHSroKgZXYclWmVyRsRFKeNwCapH[this.kIOeJWFCfIgjdmlUgmqfWfArAPAD[(int)A_1]] = A_2;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0000C92F File Offset: 0x0000AB2F
		public virtual void LJSeGEHKcCCCHrhWyKeIaqGIuFSmA(UpdateLoopType A_1)
		{
			if (this.QcViMzyKiznrSyRufrlkuBKvNNCb == (int)A_1)
			{
				return;
			}
			this.nrmYRgijMmnQxtAPugSqyjKUdiWL = A_1;
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x000382B0 File Offset: 0x000364B0
		public void TwWNlkfsBCbIPENOkwUuUfiAogeL()
		{
			for (int i = 0; i < this.NUJsgWTAZAYdjIZcJSqIADzPFflBA; i++)
			{
				this.rHSroKgZXYclWmVyRsRFKeNwCapH[i].TwWNlkfsBCbIPENOkwUuUfiAogeL();
			}
		}

		// Token: 0x04002C79 RID: 11385
		private int NUJsgWTAZAYdjIZcJSqIADzPFflBA;

		// Token: 0x04002C7A RID: 11386
		private int[] kIOeJWFCfIgjdmlUgmqfWfArAPAD;

		// Token: 0x04002C7B RID: 11387
		protected LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU[] rHSroKgZXYclWmVyRsRFKeNwCapH;

		// Token: 0x04002C7C RID: 11388
		public LBOqVPtdvKGzOQZmURMlScsmoYkm.ilCdSqziAYXHwzShJPXEDeSTwGwU gHvqZIetRMnMXlDDLgSYcLOtlYqp;

		// Token: 0x04002C7D RID: 11389
		private int EtiGofCkvoEseiIiGDrFfUhEJnAw;

		// Token: 0x04002C7E RID: 11390
		private int QcViMzyKiznrSyRufrlkuBKvNNCb = -1;

		// Token: 0x04002C7F RID: 11391
		private bool XPreFomKiedepJAGQSrYDnErVKwaA;
	}

	// Token: 0x02000295 RID: 661
	internal abstract class ilCdSqziAYXHwzShJPXEDeSTwGwU
	{
		// Token: 0x060013B0 RID: 5040 RVA: 0x0000C942 File Offset: 0x0000AB42
		public ilCdSqziAYXHwzShJPXEDeSTwGwU(UpdateLoopType A_1)
		{
			this.nrmYRgijMmnQxtAPugSqyjKUdiWL = A_1;
		}

		// Token: 0x060013B1 RID: 5041
		public abstract void TwWNlkfsBCbIPENOkwUuUfiAogeL();

		// Token: 0x04002C80 RID: 11392
		public readonly UpdateLoopType nrmYRgijMmnQxtAPugSqyjKUdiWL;
	}
}

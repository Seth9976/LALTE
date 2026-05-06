using System;
using System.Diagnostics;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049E RID: 1182
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal sealed class Stopwatch : StopwatchBase
	{
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x00032880 File Offset: 0x00030A80
		public static long frequency
		{
			get
			{
				return Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA;
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00032887 File Offset: 0x00030A87
		static Stopwatch()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Stopwatch.Global = stopwatch;
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000328A3 File Offset: 0x00030AA3
		public static Stopwatch StartNew()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			return stopwatch;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000328B0 File Offset: 0x00030AB0
		public static long ConvertTo100NSTicks(long ticks)
		{
			if (Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA == 10000000L)
			{
				return ticks;
			}
			return 10000000L / Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA;
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x000328CD File Offset: 0x00030ACD
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x000328DD File Offset: 0x00030ADD
		public override double offsetSeconds
		{
			get
			{
				return (double)this.tLHNDMsNIwSmDtJhgwAsNZGYnuSS / (double)Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA;
			}
			set
			{
				this.tLHNDMsNIwSmDtJhgwAsNZGYnuSS = (long)(value * (double)Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA);
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x000328EE File Offset: 0x00030AEE
		// (set) Token: 0x06002F90 RID: 12176 RVA: 0x000328F6 File Offset: 0x00030AF6
		public override long offsetTicks
		{
			get
			{
				return this.tLHNDMsNIwSmDtJhgwAsNZGYnuSS;
			}
			set
			{
				this.tLHNDMsNIwSmDtJhgwAsNZGYnuSS = value;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x000328FF File Offset: 0x00030AFF
		public override double elapsedSeconds
		{
			get
			{
				return (double)(this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedTicks + this.offsetTicks) / (double)Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA;
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002F92 RID: 12178 RVA: 0x0003291B File Offset: 0x00030B1B
		public override double elapsedSecondsRaw
		{
			get
			{
				return (double)this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedTicks / (double)Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA;
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x00032930 File Offset: 0x00030B30
		public override long elapsedMilliseconds
		{
			get
			{
				return (long)((double)(this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedTicks + this.offsetTicks) / (double)Stopwatch.BmCytucdOfgBZgoCpKuxfRoOFqnLA * 1000.0);
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x00032957 File Offset: 0x00030B57
		public override long elapsedMillisecondsRaw
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedMilliseconds;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x00032964 File Offset: 0x00030B64
		public override long elapsedTicks
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedTicks + this.tLHNDMsNIwSmDtJhgwAsNZGYnuSS;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x00032978 File Offset: 0x00030B78
		public override long elapsedTicksRaw
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.ElapsedTicks;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00032985 File Offset: 0x00030B85
		public override bool isRunning
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.IsRunning;
			}
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x00032992 File Offset: 0x00030B92
		public Stopwatch()
		{
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA = new Stopwatch();
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000329A5 File Offset: 0x00030BA5
		public override void Stop()
		{
			if (this == Stopwatch.Global)
			{
				throw new Exception("The Global Stopwatch cannot be stopped.");
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.Stop();
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000329C5 File Offset: 0x00030BC5
		public override void Start()
		{
			if (this == Stopwatch.Global)
			{
				return;
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.Start();
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000329DB File Offset: 0x00030BDB
		public override void Reset()
		{
			if (this == Stopwatch.Global)
			{
				throw new Exception("The Global Stopwatch cannot be reset.");
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.Reset();
		}

		// Token: 0x04001C04 RID: 7172
		private const long ckDfuyAwGSsHNPttFeOCNmgbCJbAb = 10000000L;

		// Token: 0x04001C05 RID: 7173
		public static readonly Stopwatch Global;

		// Token: 0x04001C06 RID: 7174
		private static long BmCytucdOfgBZgoCpKuxfRoOFqnLA = Stopwatch.Frequency;

		// Token: 0x04001C07 RID: 7175
		private Stopwatch fhfcTmFnofhzWFXSQUfGJutTSbefA;

		// Token: 0x04001C08 RID: 7176
		private long tLHNDMsNIwSmDtJhgwAsNZGYnuSS;
	}
}

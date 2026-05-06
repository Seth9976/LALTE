using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049F RID: 1183
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal sealed class UnityStopwatch : StopwatchBase
	{
		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002F9C RID: 12188 RVA: 0x000329FB File Offset: 0x00030BFB
		public static UnityStopwatch Global
		{
			get
			{
				UnityStopwatch unityStopwatch;
				if ((unityStopwatch = UnityStopwatch.dkncbZebIRzNFqCVhcoQvwjcmBXM) == null)
				{
					unityStopwatch = (UnityStopwatch.dkncbZebIRzNFqCVhcoQvwjcmBXM = new UnityStopwatch(true));
				}
				return unityStopwatch;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x00032A12 File Offset: 0x00030C12
		public static long frequency
		{
			get
			{
				return 10000000L;
			}
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x00032A1A File Offset: 0x00030C1A
		public static UnityStopwatch StartNew()
		{
			UnityStopwatch unityStopwatch = new UnityStopwatch(false);
			unityStopwatch.Start();
			return unityStopwatch;
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x00014DA7 File Offset: 0x00012FA7
		public static long ConvertTo100NSTicks(long ticks)
		{
			return ticks;
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x00032A28 File Offset: 0x00030C28
		// (set) Token: 0x06002FA1 RID: 12193 RVA: 0x00032A30 File Offset: 0x00030C30
		public override double offsetSeconds
		{
			get
			{
				return this.ZomvjwNJQwZTOtzBGRSVFRNVLfLt;
			}
			set
			{
				this.ZomvjwNJQwZTOtzBGRSVFRNVLfLt = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002FA2 RID: 12194 RVA: 0x00032A39 File Offset: 0x00030C39
		// (set) Token: 0x06002FA3 RID: 12195 RVA: 0x00032A4C File Offset: 0x00030C4C
		public override long offsetTicks
		{
			get
			{
				return (long)(this.ZomvjwNJQwZTOtzBGRSVFRNVLfLt * 10000000.0);
			}
			set
			{
				this.ZomvjwNJQwZTOtzBGRSVFRNVLfLt = (double)value / 10000000.0;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002FA4 RID: 12196 RVA: 0x00032A60 File Offset: 0x00030C60
		public override double elapsedSeconds
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.czSuwdOpqTzhDfnhhSKqZQOUYinm + this.offsetSeconds;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x00032A74 File Offset: 0x00030C74
		public override double elapsedSecondsRaw
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.czSuwdOpqTzhDfnhhSKqZQOUYinm;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002FA6 RID: 12198 RVA: 0x00032A81 File Offset: 0x00030C81
		public override long elapsedMilliseconds
		{
			get
			{
				return (long)((this.fhfcTmFnofhzWFXSQUfGJutTSbefA.czSuwdOpqTzhDfnhhSKqZQOUYinm + this.ZomvjwNJQwZTOtzBGRSVFRNVLfLt) * 1000.0);
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x00032AA0 File Offset: 0x00030CA0
		public override long elapsedMillisecondsRaw
		{
			get
			{
				return (long)(this.fhfcTmFnofhzWFXSQUfGJutTSbefA.czSuwdOpqTzhDfnhhSKqZQOUYinm * 1000.0);
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x00032AB8 File Offset: 0x00030CB8
		public override long elapsedTicks
		{
			get
			{
				return (long)(this.elapsedSeconds * 10000000.0);
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x00032ACB File Offset: 0x00030CCB
		public override long elapsedTicksRaw
		{
			get
			{
				return (long)(this.elapsedSecondsRaw * 10000000.0);
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x00032ADE File Offset: 0x00030CDE
		public override bool isRunning
		{
			get
			{
				return this.fhfcTmFnofhzWFXSQUfGJutTSbefA.QiPZBZOkvOPCOEBIbDBqLaFeHfpC;
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x00032AEB File Offset: 0x00030CEB
		public UnityStopwatch()
			: this(false)
		{
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x00032AF4 File Offset: 0x00030CF4
		private UnityStopwatch(bool A_1)
		{
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA = new UnityStopwatch.aLaFTtdfMNYeMFxrendaaHaoeGfl();
			this.AUefkZnLIJgmRFfCQaMocVdoBhMuA();
			if (A_1)
			{
				this.Start();
			}
			this.aVyzvzpFSWoEhfcQnGYLeOlOEDoIA = A_1;
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000B57B0 File Offset: 0x000B39B0
		~UnityStopwatch()
		{
			this.OYZVlApKyUlOyAluVKehOvCFCeEu();
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x00032B1D File Offset: 0x00030D1D
		public override void Stop()
		{
			if (this.aVyzvzpFSWoEhfcQnGYLeOlOEDoIA)
			{
				throw new Exception("The Global Stopwatch cannot be stopped.");
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.irFwmKIVXUfRRRAsCwUFZyTRxUci();
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x00032B3D File Offset: 0x00030D3D
		public override void Start()
		{
			if (this.aVyzvzpFSWoEhfcQnGYLeOlOEDoIA)
			{
				return;
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.bqgTaFXWfrcSGYSyKAPGsWhkLTeS();
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x00032B53 File Offset: 0x00030D53
		public override void Reset()
		{
			if (this.aVyzvzpFSWoEhfcQnGYLeOlOEDoIA)
			{
				throw new Exception("The Global Stopwatch cannot be reset.");
			}
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.uaQAiMSRTNHttQZtFveCeMbunbih();
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00032B73 File Offset: 0x00030D73
		private void AUefkZnLIJgmRFfCQaMocVdoBhMuA()
		{
			this.OYZVlApKyUlOyAluVKehOvCFCeEu();
			ReInput.BeforeTimeManagerUpdateEvent += new Action<UpdateLoopType>(this.MNgFrCujKeCDBKGisUtItwvkrBAUA);
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x00032B8C File Offset: 0x00030D8C
		private void OYZVlApKyUlOyAluVKehOvCFCeEu()
		{
			ReInput.BeforeTimeManagerUpdateEvent -= new Action<UpdateLoopType>(this.MNgFrCujKeCDBKGisUtItwvkrBAUA);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x00032B9F File Offset: 0x00030D9F
		private void MNgFrCujKeCDBKGisUtItwvkrBAUA(UpdateLoopType A_1)
		{
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
		}

		// Token: 0x04001C09 RID: 7177
		private const long ckDfuyAwGSsHNPttFeOCNmgbCJbAb = 10000000L;

		// Token: 0x04001C0A RID: 7178
		private static UnityStopwatch dkncbZebIRzNFqCVhcoQvwjcmBXM;

		// Token: 0x04001C0B RID: 7179
		private readonly UnityStopwatch.aLaFTtdfMNYeMFxrendaaHaoeGfl fhfcTmFnofhzWFXSQUfGJutTSbefA;

		// Token: 0x04001C0C RID: 7180
		private readonly bool aVyzvzpFSWoEhfcQnGYLeOlOEDoIA;

		// Token: 0x04001C0D RID: 7181
		private double ZomvjwNJQwZTOtzBGRSVFRNVLfLt;

		// Token: 0x020004A0 RID: 1184
		private class aLaFTtdfMNYeMFxrendaaHaoeGfl
		{
			// Token: 0x17000A62 RID: 2658
			// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x00032BAC File Offset: 0x00030DAC
			public bool QiPZBZOkvOPCOEBIbDBqLaFeHfpC
			{
				get
				{
					return this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy;
				}
			}

			// Token: 0x17000A63 RID: 2659
			// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x00032BB4 File Offset: 0x00030DB4
			public double czSuwdOpqTzhDfnhhSKqZQOUYinm
			{
				get
				{
					if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
					{
						return this.MhzmiEyCZkwfJbQeTjgDcbnQRjfh;
					}
					return (double)Time.realtimeSinceStartup - this.JiMrExIGxnbrZVLTvQiEcQNZdMIl;
				}
			}

			// Token: 0x06002FB7 RID: 12215 RVA: 0x00032BD2 File Offset: 0x00030DD2
			public void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
			{
				this.RvCpfyBotREkrkFVmXlCAaFnNvfw = (double)Time.realtimeSinceStartup;
			}

			// Token: 0x06002FB8 RID: 12216 RVA: 0x00032BE0 File Offset: 0x00030DE0
			public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS()
			{
				if (this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
				{
					return;
				}
				this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = true;
				this.JiMrExIGxnbrZVLTvQiEcQNZdMIl = this.RvCpfyBotREkrkFVmXlCAaFnNvfw;
			}

			// Token: 0x06002FB9 RID: 12217 RVA: 0x00032BFE File Offset: 0x00030DFE
			public void irFwmKIVXUfRRRAsCwUFZyTRxUci()
			{
				if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
				{
					return;
				}
				this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = false;
				this.MhzmiEyCZkwfJbQeTjgDcbnQRjfh += this.RvCpfyBotREkrkFVmXlCAaFnNvfw - this.JiMrExIGxnbrZVLTvQiEcQNZdMIl;
			}

			// Token: 0x06002FBA RID: 12218 RVA: 0x00032C2A File Offset: 0x00030E2A
			public void uaQAiMSRTNHttQZtFveCeMbunbih()
			{
				this.JiMrExIGxnbrZVLTvQiEcQNZdMIl = 0.0;
				this.MhzmiEyCZkwfJbQeTjgDcbnQRjfh = 0.0;
				bool cpsXfpMiMSSYlvsJcWLvXSPDrFKy = this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy;
				this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = false;
				if (cpsXfpMiMSSYlvsJcWLvXSPDrFKy)
				{
					this.bqgTaFXWfrcSGYSyKAPGsWhkLTeS();
				}
			}

			// Token: 0x04001C0E RID: 7182
			public const long rLOzLNVIjnXHruuQfIEMfiWiwMtM = 10000000L;

			// Token: 0x04001C0F RID: 7183
			private double RvCpfyBotREkrkFVmXlCAaFnNvfw;

			// Token: 0x04001C10 RID: 7184
			private bool CPsXfpMiMSSYlvsJcWLvXSPDrFKy;

			// Token: 0x04001C11 RID: 7185
			private double JiMrExIGxnbrZVLTvQiEcQNZdMIl;

			// Token: 0x04001C12 RID: 7186
			private double MhzmiEyCZkwfJbQeTjgDcbnQRjfh;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048F RID: 1167
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class ThreadHelper : IDisposable
	{
		// Token: 0x06002EFE RID: 12030 RVA: 0x000B4054 File Offset: 0x000B2254
		public static ThreadHelper Create(bool fixedTimeStep = false, int fixedTimeStepFPS = 100, bool useHighPrecisionTimer = false, int timeoutMS = 0)
		{
			ThreadHelper threadHelper;
			if (fixedTimeStep)
			{
				threadHelper = new ThreadHelper(fixedTimeStepFPS, useHighPrecisionTimer, timeoutMS);
			}
			else
			{
				threadHelper = new ThreadHelper(timeoutMS);
			}
			return threadHelper;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000322F4 File Offset: 0x000304F4
		public static ThreadHelper CreateFixedTimeStep(int timeStepFPS, int timeoutMS = 0)
		{
			return ThreadHelper.CreateFixedTimeStep(timeStepFPS, false, timeoutMS);
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000322FE File Offset: 0x000304FE
		public static ThreadHelper CreateFixedTimeStep(int timeStepFPS, bool useHighPrecisionTimer = false, int timeoutMS = 0)
		{
			return new ThreadHelper(timeStepFPS, useHighPrecisionTimer, timeoutMS);
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002F01 RID: 12033 RVA: 0x00032308 File Offset: 0x00030508
		public bool isRunning
		{
			get
			{
				return this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x00032310 File Offset: 0x00030510
		public bool isStopped
		{
			get
			{
				return !this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy && (this.VpydrJSbgBPGgGsizTgJbMXSRBhc == null || !this.VpydrJSbgBPGgGsizTgJbMXSRBhc.IsAlive);
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x00032334 File Offset: 0x00030534
		// (set) Token: 0x06002F04 RID: 12036 RVA: 0x00032352 File Offset: 0x00030552
		public bool useHighPrecitionTimer
		{
			get
			{
				return this.KFJxxGKSjDScxjSWKCjvZlKbwlMc || (long)this.PIGBmGcYvIEkesTrEQOlnIweoTYg >= 750L;
			}
			set
			{
				if (value == this.KFJxxGKSjDScxjSWKCjvZlKbwlMc)
				{
					return;
				}
				this.KFJxxGKSjDScxjSWKCjvZlKbwlMc = value;
				this.HeiYfHEQlhmiEmSznihKfkxzHJsh();
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002F05 RID: 12037 RVA: 0x0003236B File Offset: 0x0003056B
		public bool useFixedTimeStep
		{
			get
			{
				return this.YPqOORgOCZJXqSXJWfyOpmULyzoA;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x00032373 File Offset: 0x00030573
		// (set) Token: 0x06002F07 RID: 12039 RVA: 0x0003237B File Offset: 0x0003057B
		public int fixedTimeStepFPS
		{
			get
			{
				return this.PIGBmGcYvIEkesTrEQOlnIweoTYg;
			}
			set
			{
				this.PIGBmGcYvIEkesTrEQOlnIweoTYg = ((value > 0) ? value : 0);
				this.HeiYfHEQlhmiEmSznihKfkxzHJsh();
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x00032391 File Offset: 0x00030591
		// (set) Token: 0x06002F09 RID: 12041 RVA: 0x00032399 File Offset: 0x00030599
		public int timeoutMS
		{
			get
			{
				return this.VKsnhlleXeCbHgODkYKCDnqsyuyq;
			}
			set
			{
				this.VKsnhlleXeCbHgODkYKCDnqsyuyq = ((value > 0) ? value : 0);
				this.HeiYfHEQlhmiEmSznihKfkxzHJsh();
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x000323AF File Offset: 0x000305AF
		public uint tick
		{
			get
			{
				return this.uKFQQDmCDREmlZskuastfAFvKJNrA;
			}
		}

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06002F0B RID: 12043 RVA: 0x000323B7 File Offset: 0x000305B7
		// (remove) Token: 0x06002F0C RID: 12044 RVA: 0x000323D0 File Offset: 0x000305D0
		public event Action ThreadUpdateEvent
		{
			add
			{
				this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA = (Action)Delegate.Combine(this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA, value);
			}
			remove
			{
				this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA = (Action)Delegate.Remove(this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA, value);
			}
		}

		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06002F0D RID: 12045 RVA: 0x000B4078 File Offset: 0x000B2278
		// (remove) Token: 0x06002F0E RID: 12046 RVA: 0x000B40B0 File Offset: 0x000B22B0
		private event Action _ThreadStartedEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.cpwnnYKZtlBdGyaNobKcxWdTdOVs;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.cpwnnYKZtlBdGyaNobKcxWdTdOVs, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.cpwnnYKZtlBdGyaNobKcxWdTdOVs;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.cpwnnYKZtlBdGyaNobKcxWdTdOVs, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06002F0F RID: 12047 RVA: 0x000323E9 File Offset: 0x000305E9
		// (remove) Token: 0x06002F10 RID: 12048 RVA: 0x000323F2 File Offset: 0x000305F2
		public event Action ThreadStartedEvent
		{
			add
			{
				this._ThreadStartedEvent += value;
			}
			remove
			{
				this._ThreadStartedEvent -= value;
			}
		}

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06002F11 RID: 12049 RVA: 0x000B40E8 File Offset: 0x000B22E8
		// (remove) Token: 0x06002F12 RID: 12050 RVA: 0x000B4120 File Offset: 0x000B2320
		private event Action _ThreadPreStopEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.oPPNtUpHGrfczGDABQhORMPiwVBAA;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.oPPNtUpHGrfczGDABQhORMPiwVBAA, action3, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.oPPNtUpHGrfczGDABQhORMPiwVBAA;
				Action action2;
				do
				{
					action2 = action;
					Action action3 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.oPPNtUpHGrfczGDABQhORMPiwVBAA, action3, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06002F13 RID: 12051 RVA: 0x000323FB File Offset: 0x000305FB
		// (remove) Token: 0x06002F14 RID: 12052 RVA: 0x00032404 File Offset: 0x00030604
		public event Action ThreadPreStopEvent
		{
			add
			{
				this._ThreadPreStopEvent += value;
			}
			remove
			{
				this._ThreadPreStopEvent -= value;
			}
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x0003240D File Offset: 0x0003060D
		private ThreadHelper()
			: this(0)
		{
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x00032416 File Offset: 0x00030616
		private ThreadHelper(int A_1)
			: this(0, false, A_1)
		{
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000B4158 File Offset: 0x000B2358
		private ThreadHelper(int A_1, bool A_2, int A_3)
		{
			this.fhfcTmFnofhzWFXSQUfGJutTSbefA = Stopwatch.Global;
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_3 < 0)
			{
				A_3 = 0;
			}
			this.VKsnhlleXeCbHgODkYKCDnqsyuyq = A_3;
			this.PIGBmGcYvIEkesTrEQOlnIweoTYg = A_1;
			this.KFJxxGKSjDScxjSWKCjvZlKbwlMc = A_2;
			this.HeiYfHEQlhmiEmSznihKfkxzHJsh();
			this.bgpbdmbKhwIKbULVHYRqBWaXoBklA = new ManualResetEvent(false);
			this.ctRMXflIhoCndQnJSrCXoMrZqaXg = new ManualResetEvent(false);
			this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA = new AutoResetEvent(false);
			this.voQLjgUUmDpxoXFZcYTOSfiesaKm = new object();
			this.jGAYMNAuadEoOIrVcAiaEmOPhXGEA = new Queue<Action>();
			this.OyQTtmMHJoJuzdQcByiInfIlIMoP = new Queue<Action>();
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000B41E4 File Offset: 0x000B23E4
		public bool Start(bool wait)
		{
			if (this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
			{
				return false;
			}
			bool flag;
			try
			{
				this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.Reset();
				this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA.Reset();
				this.VpydrJSbgBPGgGsizTgJbMXSRBhc = new Thread(new ThreadStart(this.AKFUwmOyGgeatrMOSFeoFSSRaigab));
				this.VpydrJSbgBPGgGsizTgJbMXSRBhc.Start();
				if (wait)
				{
					this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.WaitOne();
				}
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000B4260 File Offset: 0x000B2460
		public void Stop(bool wait)
		{
			if (this.VpydrJSbgBPGgGsizTgJbMXSRBhc == null)
			{
				return;
			}
			if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
			{
				return;
			}
			if (!this.ZgrqVNZuukbrbrAtedxPtgFBAzPm)
			{
				return;
			}
			this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.Reset();
			this.ZgrqVNZuukbrbrAtedxPtgFBAzPm = false;
			this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA.Set();
			if (wait)
			{
				this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.WaitOne();
			}
			this.OZVDaFRsVlRllGdttvUMFdoyvTvs();
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000B42BC File Offset: 0x000B24BC
		public bool EnqueueAction(Action action)
		{
			if (action == null)
			{
				return false;
			}
			if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
			{
				return false;
			}
			if (!this.ZgrqVNZuukbrbrAtedxPtgFBAzPm)
			{
				return false;
			}
			this.ResetTimeout();
			object obj = this.voQLjgUUmDpxoXFZcYTOSfiesaKm;
			lock (obj)
			{
				this.jGAYMNAuadEoOIrVcAiaEmOPhXGEA.Enqueue(action);
				this.eDsiNKGpjbfMPJyNrHVlBCgcPUxJ = true;
				this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA.Set();
			}
			return true;
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x00032421 File Offset: 0x00030621
		public bool InvokeActionSync(Action action)
		{
			if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
			{
				return false;
			}
			if (!this.ZgrqVNZuukbrbrAtedxPtgFBAzPm)
			{
				return false;
			}
			this.EnqueueAction(action);
			this.WaitForActionQueueToFinish();
			return true;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x000B4330 File Offset: 0x000B2530
		public void WaitForActionQueueToFinish()
		{
			if (!this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy)
			{
				return;
			}
			if (!this.ZgrqVNZuukbrbrAtedxPtgFBAzPm)
			{
				return;
			}
			this.ResetTimeout();
			object obj = this.voQLjgUUmDpxoXFZcYTOSfiesaKm;
			lock (obj)
			{
				this.ctRMXflIhoCndQnJSrCXoMrZqaXg.Reset();
				this.qigLLUFyNtJxEXeNEKZusirXxGLg++;
			}
			this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA.Set();
			this.ctRMXflIhoCndQnJSrCXoMrZqaXg.WaitOne();
			obj = this.voQLjgUUmDpxoXFZcYTOSfiesaKm;
			lock (obj)
			{
				this.qigLLUFyNtJxEXeNEKZusirXxGLg--;
			}
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00032446 File Offset: 0x00030646
		public void ResetTimeout()
		{
			this.COKOTNUhGTewpbBNUcoMxOdEdCDuA = ((this.VKsnhlleXeCbHgODkYKCDnqsyuyq > 0) ? (this.fhfcTmFnofhzWFXSQUfGJutTSbefA.elapsedMillisecondsRaw + (long)this.VKsnhlleXeCbHgODkYKCDnqsyuyq) : 0L);
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000B43E0 File Offset: 0x000B25E0
		private void AKFUwmOyGgeatrMOSFeoFSSRaigab()
		{
			this.ResetTimeout();
			this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = true;
			this.ZgrqVNZuukbrbrAtedxPtgFBAzPm = true;
			this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.Set();
			if (this.cpwnnYKZtlBdGyaNobKcxWdTdOVs == null)
			{
				goto IL_018E;
			}
			Action action = this.cpwnnYKZtlBdGyaNobKcxWdTdOVs;
			lock (action)
			{
				try
				{
					this.cpwnnYKZtlBdGyaNobKcxWdTdOVs.Invoke();
					goto IL_018E;
				}
				catch (Exception ex)
				{
					string text = "Caught exception in thread start event callback.\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null), true);
					goto IL_018E;
				}
			}
			IL_0072:
			long num = this.fhfcTmFnofhzWFXSQUfGJutTSbefA.elapsedTicksRaw + this.amguIdhsILYYfdJUflraeXsRfJzh;
			this.erMSybrnAzbrmQZeZvgjTGPwbXZl();
			object obj = this.voQLjgUUmDpxoXFZcYTOSfiesaKm;
			lock (obj)
			{
				if (!this.eDsiNKGpjbfMPJyNrHVlBCgcPUxJ && this.qigLLUFyNtJxEXeNEKZusirXxGLg > 0)
				{
					this.ctRMXflIhoCndQnJSrCXoMrZqaXg.Set();
				}
			}
			if (this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA != null)
			{
				try
				{
					this.PLAcXCGxXxvOdsmdCfXZonbnBIVhA.Invoke();
				}
				catch (Exception ex3)
				{
					string text2 = "Exception occurred in a Thread Update Event callback.\n";
					Exception ex4 = ex3;
					Logger.LogError(text2 + ((ex4 != null) ? ex4.ToString() : null), true);
				}
			}
			if (this.YPqOORgOCZJXqSXJWfyOpmULyzoA)
			{
				if (this.KFJxxGKSjDScxjSWKCjvZlKbwlMc || (long)this.PIGBmGcYvIEkesTrEQOlnIweoTYg >= 750L)
				{
					while (this.fhfcTmFnofhzWFXSQUfGJutTSbefA.elapsedTicksRaw < num)
					{
					}
				}
				else
				{
					long num2 = num - this.fhfcTmFnofhzWFXSQUfGJutTSbefA.elapsedTicksRaw;
					if (num2 > 0L)
					{
						this.rbMaXhbXPSHRIPmoEhwYnlIaZUDfA.WaitOne(TimeSpan.FromTicks(Stopwatch.ConvertTo100NSTicks(num2)));
					}
				}
			}
			this.uKFQQDmCDREmlZskuastfAFvKJNrA = ((this.uKFQQDmCDREmlZskuastfAFvKJNrA == uint.MaxValue) ? 0U : (this.uKFQQDmCDREmlZskuastfAFvKJNrA + 1U));
			if (this.VKsnhlleXeCbHgODkYKCDnqsyuyq > 0 && this.fhfcTmFnofhzWFXSQUfGJutTSbefA.elapsedMillisecondsRaw >= this.COKOTNUhGTewpbBNUcoMxOdEdCDuA)
			{
				this.ZgrqVNZuukbrbrAtedxPtgFBAzPm = false;
			}
			IL_018E:
			if (!this.ZgrqVNZuukbrbrAtedxPtgFBAzPm)
			{
				if (this.oPPNtUpHGrfczGDABQhORMPiwVBAA != null)
				{
					action = this.oPPNtUpHGrfczGDABQhORMPiwVBAA;
					lock (action)
					{
						try
						{
							this.oPPNtUpHGrfczGDABQhORMPiwVBAA.Invoke();
						}
						catch (Exception ex5)
						{
							string text3 = "Caught exception in thread pre-stop event event callback.\n";
							Exception ex6 = ex5;
							Logger.LogError(text3 + ((ex6 != null) ? ex6.ToString() : null), true);
						}
					}
				}
				this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = false;
				this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.Set();
				return;
			}
			goto IL_0072;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000B4630 File Offset: 0x000B2830
		private void erMSybrnAzbrmQZeZvgjTGPwbXZl()
		{
			if (!this.eDsiNKGpjbfMPJyNrHVlBCgcPUxJ)
			{
				return;
			}
			object obj = this.voQLjgUUmDpxoXFZcYTOSfiesaKm;
			lock (obj)
			{
				MiscTools.Swap<Queue<Action>>(ref this.jGAYMNAuadEoOIrVcAiaEmOPhXGEA, ref this.OyQTtmMHJoJuzdQcByiInfIlIMoP);
				this.eDsiNKGpjbfMPJyNrHVlBCgcPUxJ = false;
				goto IL_006B;
			}
			IL_0037:
			Action action = this.OyQTtmMHJoJuzdQcByiInfIlIMoP.Dequeue();
			try
			{
				action.Invoke();
			}
			catch (Exception ex)
			{
				string text = "Exception occurred while processing thread Action queue.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null), true);
			}
			IL_006B:
			if (this.OyQTtmMHJoJuzdQcByiInfIlIMoP.Count <= 0)
			{
				return;
			}
			goto IL_0037;
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x0003246E File Offset: 0x0003066E
		private void HeiYfHEQlhmiEmSznihKfkxzHJsh()
		{
			if (this.PIGBmGcYvIEkesTrEQOlnIweoTYg <= 0)
			{
				this.YPqOORgOCZJXqSXJWfyOpmULyzoA = false;
			}
			else
			{
				this.YPqOORgOCZJXqSXJWfyOpmULyzoA = true;
				this.amguIdhsILYYfdJUflraeXsRfJzh = Stopwatch.frequency / (long)this.PIGBmGcYvIEkesTrEQOlnIweoTYg;
			}
			this.ResetTimeout();
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000B46D4 File Offset: 0x000B28D4
		private void OZVDaFRsVlRllGdttvUMFdoyvTvs()
		{
			this.VpydrJSbgBPGgGsizTgJbMXSRBhc = null;
			this.CPsXfpMiMSSYlvsJcWLvXSPDrFKy = false;
			this.ZgrqVNZuukbrbrAtedxPtgFBAzPm = false;
			this.jGAYMNAuadEoOIrVcAiaEmOPhXGEA.Clear();
			this.OyQTtmMHJoJuzdQcByiInfIlIMoP.Clear();
			this.eDsiNKGpjbfMPJyNrHVlBCgcPUxJ = false;
			this.qigLLUFyNtJxEXeNEKZusirXxGLg = 0;
			this.bgpbdmbKhwIKbULVHYRqBWaXoBklA.Reset();
			this.ctRMXflIhoCndQnJSrCXoMrZqaXg.Reset();
			this.COKOTNUhGTewpbBNUcoMxOdEdCDuA = 0L;
			this.uKFQQDmCDREmlZskuastfAFvKJNrA = 0U;
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000324A2 File Offset: 0x000306A2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x000B4744 File Offset: 0x000B2944
		~ThreadHelper()
		{
			this.Dispose(false);
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000324B1 File Offset: 0x000306B1
		protected void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			if (disposing)
			{
				this.Stop(true);
			}
			else
			{
				this.ZgrqVNZuukbrbrAtedxPtgFBAzPm = false;
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000324D6 File Offset: 0x000306D6
		[Conditional("DEBUG_THREAD_HELPER")]
		private static void NbtHxhoMoPNDxhrJMOJosmjMhyFm(object A_0)
		{
			if (A_0 == null)
			{
				return;
			}
			Logger.Log(A_0, true);
		}

		// Token: 0x04001BB7 RID: 7095
		private const uint NZgArfvHExLZrgCYKpNAAggFfWMAA = 750U;

		// Token: 0x04001BB8 RID: 7096
		private readonly Stopwatch fhfcTmFnofhzWFXSQUfGJutTSbefA;

		// Token: 0x04001BB9 RID: 7097
		private Thread VpydrJSbgBPGgGsizTgJbMXSRBhc;

		// Token: 0x04001BBA RID: 7098
		private ManualResetEvent bgpbdmbKhwIKbULVHYRqBWaXoBklA;

		// Token: 0x04001BBB RID: 7099
		private ManualResetEvent ctRMXflIhoCndQnJSrCXoMrZqaXg;

		// Token: 0x04001BBC RID: 7100
		private AutoResetEvent rbMaXhbXPSHRIPmoEhwYnlIaZUDfA;

		// Token: 0x04001BBD RID: 7101
		private bool ZgrqVNZuukbrbrAtedxPtgFBAzPm;

		// Token: 0x04001BBE RID: 7102
		private bool CPsXfpMiMSSYlvsJcWLvXSPDrFKy;

		// Token: 0x04001BBF RID: 7103
		private int qigLLUFyNtJxEXeNEKZusirXxGLg;

		// Token: 0x04001BC0 RID: 7104
		private bool KFJxxGKSjDScxjSWKCjvZlKbwlMc;

		// Token: 0x04001BC1 RID: 7105
		private int PIGBmGcYvIEkesTrEQOlnIweoTYg;

		// Token: 0x04001BC2 RID: 7106
		private long amguIdhsILYYfdJUflraeXsRfJzh;

		// Token: 0x04001BC3 RID: 7107
		private bool YPqOORgOCZJXqSXJWfyOpmULyzoA;

		// Token: 0x04001BC4 RID: 7108
		private int VKsnhlleXeCbHgODkYKCDnqsyuyq;

		// Token: 0x04001BC5 RID: 7109
		private long COKOTNUhGTewpbBNUcoMxOdEdCDuA;

		// Token: 0x04001BC6 RID: 7110
		private uint uKFQQDmCDREmlZskuastfAFvKJNrA;

		// Token: 0x04001BC7 RID: 7111
		private readonly object voQLjgUUmDpxoXFZcYTOSfiesaKm;

		// Token: 0x04001BC8 RID: 7112
		private Queue<Action> jGAYMNAuadEoOIrVcAiaEmOPhXGEA;

		// Token: 0x04001BC9 RID: 7113
		private Queue<Action> OyQTtmMHJoJuzdQcByiInfIlIMoP;

		// Token: 0x04001BCA RID: 7114
		private bool eDsiNKGpjbfMPJyNrHVlBCgcPUxJ;

		// Token: 0x04001BCB RID: 7115
		private Action PLAcXCGxXxvOdsmdCfXZonbnBIVhA;

		// Token: 0x04001BCC RID: 7116
		[CompilerGenerated]
		private Action cpwnnYKZtlBdGyaNobKcxWdTdOVs;

		// Token: 0x04001BCD RID: 7117
		[CompilerGenerated]
		private Action oPPNtUpHGrfczGDABQhORMPiwVBAA;

		// Token: 0x04001BCE RID: 7118
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
	}
}

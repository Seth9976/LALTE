using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200048A RID: 1162
	[CustomObfuscation(rename = false)]
	[Serializable]
	internal class FrameTimer
	{
		// Token: 0x06002EE6 RID: 12006 RVA: 0x0001212C File Offset: 0x0001032C
		public FrameTimer()
		{
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x00032172 File Offset: 0x00030372
		public FrameTimer(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x00032181 File Offset: 0x00030381
		public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS()
		{
			this.running = true;
			this.timeRemaining = this.length;
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x00032196 File Offset: 0x00030396
		public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS(double A_1)
		{
			this.running = true;
			this.length = A_1;
			this.timeRemaining = this.length;
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000B3F44 File Offset: 0x000B2144
		public bool mCOoPmlqmXBcfzoXPbliQNisdEYfA(double A_1, double A_2)
		{
			if (!this.running)
			{
				return false;
			}
			double num = ((A_2 > 0.0) ? (this.timeRemaining / A_2) : this.timeRemaining);
			num -= A_1;
			if (this.overrunBuffer > 0.0)
			{
				num -= this.overrunBuffer;
			}
			if (num <= 0.0)
			{
				this.running = false;
				if (num < 0.0)
				{
					this.overrunBuffer = num * -1.0;
				}
				else
				{
					this.overrunBuffer = 0.0;
				}
				return true;
			}
			this.timeRemaining = num * A_2;
			this.overrunBuffer = 0.0;
			return false;
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000321B2 File Offset: 0x000303B2
		public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.running = false;
			this.timeRemaining = 0.0;
			this.overrunBuffer = 0.0;
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000321D9 File Offset: 0x000303D9
		public void uOOplQYTzXuhaQEodMDHJBvqZjxl(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000321E2 File Offset: 0x000303E2
		public FrameTimer sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return (FrameTimer)base.MemberwiseClone();
		}

		// Token: 0x04001BAB RID: 7083
		public bool running;

		// Token: 0x04001BAC RID: 7084
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private double timeRemaining;

		// Token: 0x04001BAD RID: 7085
		public double length;

		// Token: 0x04001BAE RID: 7086
		public double overrunBuffer;
	}
}

using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000489 RID: 1161
	[CustomObfuscation(rename = false)]
	[Serializable]
	internal class Timer
	{
		// Token: 0x06002EDD RID: 11997 RVA: 0x0001212C File Offset: 0x0001032C
		public Timer()
		{
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x000320C1 File Offset: 0x000302C1
		public Timer(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x000320D0 File Offset: 0x000302D0
		public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS()
		{
			this.running = true;
			this.timer = this.length;
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000320E5 File Offset: 0x000302E5
		public void bqgTaFXWfrcSGYSyKAPGsWhkLTeS(double A_1)
		{
			this.running = true;
			this.length = A_1;
			this.timer = this.length;
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x00032101 File Offset: 0x00030301
		public void IhlZAPcaHCuDKzkGihYJMqeUDFnq()
		{
			this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			this.bqgTaFXWfrcSGYSyKAPGsWhkLTeS();
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x0003210F File Offset: 0x0003030F
		public bool mCOoPmlqmXBcfzoXPbliQNisdEYfA(double A_1)
		{
			if (!this.running)
			{
				return false;
			}
			this.timer -= A_1;
			if (this.timer <= 0.0)
			{
				this.running = false;
				return true;
			}
			return false;
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x00032144 File Offset: 0x00030344
		public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.running = false;
			this.timer = 0.0;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x0003215C File Offset: 0x0003035C
		public void uOOplQYTzXuhaQEodMDHJBvqZjxl(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x00032165 File Offset: 0x00030365
		public Timer sZhDNsbIbWdgAmGcBgachXIyfPjSA()
		{
			return (Timer)base.MemberwiseClone();
		}

		// Token: 0x04001BA8 RID: 7080
		public bool running;

		// Token: 0x04001BA9 RID: 7081
		[SerializeField]
		private double timer;

		// Token: 0x04001BAA RID: 7082
		public double length;
	}
}

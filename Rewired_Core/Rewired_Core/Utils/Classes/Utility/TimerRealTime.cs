using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000488 RID: 1160
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	internal class TimerRealTime
	{
		// Token: 0x06002ED5 RID: 11989 RVA: 0x0001212C File Offset: 0x0001032C
		public TimerRealTime()
		{
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x00032031 File Offset: 0x00030231
		public TimerRealTime(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002ED7 RID: 11991 RVA: 0x00032040 File Offset: 0x00030240
		public void Start()
		{
			this.running = true;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = this.length + ReInput.realTime;
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x0003205B File Offset: 0x0003025B
		public void Start(double inLength)
		{
			this.running = true;
			this.length = inLength;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = this.length + ReInput.realTime;
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x0003207D File Offset: 0x0003027D
		public bool Update()
		{
			if (!this.running)
			{
				return false;
			}
			if (ReInput.realTime >= this.ormOIsoUjxRnYTLniJpmnRUcSGMP)
			{
				this.running = false;
				return true;
			}
			return false;
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000320A0 File Offset: 0x000302A0
		public void Clear()
		{
			this.running = false;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = 0.0;
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000320B8 File Offset: 0x000302B8
		public void SetLength(double inLength)
		{
			this.length = inLength;
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x00032024 File Offset: 0x00030224
		public TimerAbs Clone()
		{
			return (TimerAbs)base.MemberwiseClone();
		}

		// Token: 0x04001BA5 RID: 7077
		public bool running;

		// Token: 0x04001BA6 RID: 7078
		[SerializeField]
		private double ormOIsoUjxRnYTLniJpmnRUcSGMP;

		// Token: 0x04001BA7 RID: 7079
		public double length;
	}
}

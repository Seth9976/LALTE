using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x02000487 RID: 1159
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	[Serializable]
	internal class TimerAbs
	{
		// Token: 0x06002ECD RID: 11981 RVA: 0x0001212C File Offset: 0x0001032C
		public TimerAbs()
		{
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x00031F94 File Offset: 0x00030194
		public TimerAbs(double A_1)
		{
			this.length = A_1;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x00031FA3 File Offset: 0x000301A3
		public void Start()
		{
			this.running = true;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = this.length + ReInput.unscaledTime;
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x00031FBE File Offset: 0x000301BE
		public void Start(double inLength)
		{
			this.running = true;
			this.length = inLength;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = this.length + ReInput.unscaledTime;
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x00031FE0 File Offset: 0x000301E0
		public bool Update()
		{
			if (!this.running)
			{
				return false;
			}
			if (ReInput.unscaledTime >= this.ormOIsoUjxRnYTLniJpmnRUcSGMP)
			{
				this.running = false;
				return true;
			}
			return false;
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x00032003 File Offset: 0x00030203
		public void Clear()
		{
			this.running = false;
			this.ormOIsoUjxRnYTLniJpmnRUcSGMP = 0.0;
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x0003201B File Offset: 0x0003021B
		public void SetLength(double inLength)
		{
			this.length = inLength;
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x00032024 File Offset: 0x00030224
		public TimerAbs Clone()
		{
			return (TimerAbs)base.MemberwiseClone();
		}

		// Token: 0x04001BA2 RID: 7074
		public bool running;

		// Token: 0x04001BA3 RID: 7075
		[SerializeField]
		private double ormOIsoUjxRnYTLniJpmnRUcSGMP;

		// Token: 0x04001BA4 RID: 7076
		public double length;
	}
}

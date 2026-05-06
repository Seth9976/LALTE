using System;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020003A3 RID: 931
	[Serializable]
	public class HardwareButtonInfo : IDeepCloneable
	{
		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000295FD File Offset: 0x000277FD
		public bool excludeFromPolling
		{
			get
			{
				return this._excludeFromPolling;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00029605 File Offset: 0x00027805
		public bool isPressureSensitive
		{
			get
			{
				return this._isPressureSensitive;
			}
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x0002960D File Offset: 0x0002780D
		public HardwareButtonInfo()
		{
			this._excludeFromPolling = false;
			this._isPressureSensitive = false;
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x00029623 File Offset: 0x00027823
		[CustomObfuscation(rename = false)]
		internal HardwareButtonInfo(bool A_1, bool A_2)
		{
			this._excludeFromPolling = A_1;
			this._isPressureSensitive = A_2;
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x00029639 File Offset: 0x00027839
		public object DeepClone()
		{
			return new HardwareButtonInfo(this._excludeFromPolling, this._isPressureSensitive);
		}

		// Token: 0x0400171B RID: 5915
		[SerializeField]
		internal bool _excludeFromPolling;

		// Token: 0x0400171C RID: 5916
		[SerializeField]
		internal bool _isPressureSensitive;
	}
}

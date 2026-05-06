using System;

namespace Rewired
{
	// Token: 0x0200011A RID: 282
	public sealed class CustomControllerMapSaveData : ControllerMapSaveData
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00019A02 File Offset: 0x00017C02
		public CustomController customController
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._controller as CustomController;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00019A2A File Offset: 0x00017C2A
		public CustomControllerMap customControllerMap
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._map as CustomControllerMap;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00019A52 File Offset: 0x00017C52
		public int customControllerSourceId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.customController.sourceControllerId;
			}
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00019954 File Offset: 0x00017B54
		internal CustomControllerMapSaveData(CustomController A_1, CustomControllerMap A_2)
			: base(A_1, A_2)
		{
		}
	}
}

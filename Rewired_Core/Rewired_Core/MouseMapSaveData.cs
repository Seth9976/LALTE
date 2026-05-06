using System;

namespace Rewired
{
	// Token: 0x02000118 RID: 280
	public sealed class MouseMapSaveData : ControllerMapSaveData
	{
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0001995E File Offset: 0x00017B5E
		public MouseMap keyboardMap
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return (MouseMap)this._map;
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00019954 File Offset: 0x00017B54
		internal MouseMapSaveData(Mouse A_1, MouseMap A_2)
			: base(A_1, A_2)
		{
		}
	}
}

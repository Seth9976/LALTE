using System;

namespace Rewired
{
	// Token: 0x02000117 RID: 279
	public sealed class KeyboardMapSaveData : ControllerMapSaveData
	{
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x0001992C File Offset: 0x00017B2C
		public KeyboardMap keyboardMap
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return (KeyboardMap)this._map;
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00019954 File Offset: 0x00017B54
		internal KeyboardMapSaveData(Keyboard A_1, KeyboardMap A_2)
			: base(A_1, A_2)
		{
		}
	}
}

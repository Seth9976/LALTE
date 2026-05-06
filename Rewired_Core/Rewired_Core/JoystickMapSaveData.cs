using System;

namespace Rewired
{
	// Token: 0x02000119 RID: 281
	public sealed class JoystickMapSaveData : ControllerMapSaveData
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00019986 File Offset: 0x00017B86
		public Joystick joystick
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._controller as Joystick;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x000199AE File Offset: 0x00017BAE
		public JoystickMap joystickMap
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._map as JoystickMap;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x000199D6 File Offset: 0x00017BD6
		public Guid joystickHardwareTypeGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.joystick.hardwareTypeGuid;
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00019954 File Offset: 0x00017B54
		internal JoystickMapSaveData(Joystick A_1, JoystickMap A_2)
			: base(A_1, A_2)
		{
		}
	}
}

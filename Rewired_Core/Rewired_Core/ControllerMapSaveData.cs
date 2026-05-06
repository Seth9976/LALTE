using System;

namespace Rewired
{
	// Token: 0x02000116 RID: 278
	public abstract class ControllerMapSaveData
	{
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x000197BF File Offset: 0x000179BF
		public ControllerMap map
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._map;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000197E2 File Offset: 0x000179E2
		public int categoryId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._map.categoryId;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0001980A File Offset: 0x00017A0A
		public int layoutId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this._map.layoutId;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00019832 File Offset: 0x00017A32
		public Type mapType
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._map.GetType();
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0001985A File Offset: 0x00017A5A
		public string mapTypeString
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._controller.mapTypeString;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00019886 File Offset: 0x00017A86
		public Controller controller
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._controller;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x000198A9 File Offset: 0x00017AA9
		public ControllerType controllerType
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return ControllerType.Keyboard;
				}
				return this._controller.type;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x000198D1 File Offset: 0x00017AD1
		public string controllerHardwareIdentifier
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return string.Empty;
				}
				return this._controller.hardwareIdentifier;
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0005438C File Offset: 0x0005258C
		public T GetMap<T>() where T : ControllerMap
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(T);
			}
			return this._map as T;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000198FD File Offset: 0x00017AFD
		internal ControllerMapSaveData(Controller A_1, ControllerMap A_2)
		{
			this._controller = A_1;
			this._map = A_2;
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0001991E File Offset: 0x00017B1E
		internal static \u0001 cAHKDQxRzrFTQhvTGuCoLfSLJeXq<\u0001>(Controller A_0, ControllerMap A_1) where \u0001 : ControllerMapSaveData
		{
			return (\u0001)((object)ControllerMapSaveData.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(A_0, A_1));
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000543CC File Offset: 0x000525CC
		internal static ControllerMapSaveData cAHKDQxRzrFTQhvTGuCoLfSLJeXq(Controller A_0, ControllerMap A_1)
		{
			ControllerType type = A_0.type;
			switch (type)
			{
			case ControllerType.Keyboard:
				return new KeyboardMapSaveData((Keyboard)A_0, (KeyboardMap)A_1);
			case ControllerType.Mouse:
				return new MouseMapSaveData((Mouse)A_0, (MouseMap)A_1);
			case ControllerType.Joystick:
				return new JoystickMapSaveData((Joystick)A_0, (JoystickMap)A_1);
			default:
				if (type != ControllerType.Custom)
				{
					throw new ArgumentNullException();
				}
				return new CustomControllerMapSaveData((CustomController)A_0, (CustomControllerMap)A_1);
			}
		}

		// Token: 0x04000769 RID: 1897
		protected Controller _controller;

		// Token: 0x0400076A RID: 1898
		protected ControllerMap _map;

		// Token: 0x0400076B RID: 1899
		internal readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
	}
}

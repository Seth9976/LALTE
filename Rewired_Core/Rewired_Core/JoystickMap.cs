using System;

namespace Rewired
{
	// Token: 0x0200012B RID: 299
	public sealed class JoystickMap : ControllerMapWithAxes
	{
		// Token: 0x06000C4E RID: 3150 RVA: 0x0001AB2D File Offset: 0x00018D2D
		public JoystickMap()
		{
			this._controllerType = ControllerType.Joystick;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0001AB01 File Offset: 0x00018D01
		public JoystickMap(JoystickMap A_1)
			: base(A_1)
		{
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0001AAB1 File Offset: 0x00018CB1
		internal void XFEgceEQAbHhgLFwgObDffOtswQlA(Guid A_1, int A_2, int A_3)
		{
			this._hardwareGuid = A_1;
			this._categoryId = A_2;
			this._layoutId = A_3;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0001AB3C File Offset: 0x00018D3C
		internal static JoystickMap GGaBEpxRLkDxLMAeKAjsDZppqrtOA(Guid A_0, int A_1, int A_2)
		{
			return new JoystickMap
			{
				_hardwareGuid = A_0,
				_categoryId = A_1,
				_layoutId = A_2,
				_sourceMapId = -1
			};
		}
	}
}

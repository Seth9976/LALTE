using System;

namespace Rewired
{
	// Token: 0x0200012A RID: 298
	public sealed class MouseMap : ControllerMapWithAxes
	{
		// Token: 0x06000C4A RID: 3146 RVA: 0x0001AAEB File Offset: 0x00018CEB
		public MouseMap()
		{
			this._controllerType = ControllerType.Mouse;
			this._controllerId = 0;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0001AB01 File Offset: 0x00018D01
		public MouseMap(MouseMap A_1)
			: base(A_1)
		{
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001AAB1 File Offset: 0x00018CB1
		internal void XFEgceEQAbHhgLFwgObDffOtswQlA(Guid A_1, int A_2, int A_3)
		{
			this._hardwareGuid = A_1;
			this._categoryId = A_2;
			this._layoutId = A_3;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001AB0A File Offset: 0x00018D0A
		internal static MouseMap GGaBEpxRLkDxLMAeKAjsDZppqrtOA(Guid A_0, int A_1, int A_2)
		{
			return new MouseMap
			{
				_hardwareGuid = A_0,
				_categoryId = A_1,
				_layoutId = A_2,
				_sourceMapId = -1
			};
		}
	}
}

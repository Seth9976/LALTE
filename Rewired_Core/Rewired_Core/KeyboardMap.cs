using System;

namespace Rewired
{
	// Token: 0x02000129 RID: 297
	public sealed class KeyboardMap : ControllerMap
	{
		// Token: 0x06000C46 RID: 3142 RVA: 0x0001AA92 File Offset: 0x00018C92
		public KeyboardMap()
		{
			this._controllerType = ControllerType.Keyboard;
			this._controllerId = 0;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0001AAA8 File Offset: 0x00018CA8
		public KeyboardMap(KeyboardMap A_1)
			: base(A_1)
		{
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0001AAB1 File Offset: 0x00018CB1
		internal void XFEgceEQAbHhgLFwgObDffOtswQlA(Guid A_1, int A_2, int A_3)
		{
			this._hardwareGuid = A_1;
			this._categoryId = A_2;
			this._layoutId = A_3;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		internal static KeyboardMap GGaBEpxRLkDxLMAeKAjsDZppqrtOA(Guid A_0, int A_1, int A_2)
		{
			return new KeyboardMap
			{
				_hardwareGuid = A_0,
				_categoryId = A_1,
				_layoutId = A_2,
				_sourceMapId = -1
			};
		}
	}
}

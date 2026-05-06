using System;

namespace Rewired
{
	// Token: 0x0200012C RID: 300
	public sealed class CustomControllerMap : ControllerMapWithAxes
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0001AB5F File Offset: 0x00018D5F
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0001AB67 File Offset: 0x00018D67
		public int sourceControllerId
		{
			get
			{
				return this.zmHVFfYhKmdJSjABvKAdiENNcybR;
			}
			set
			{
				this.zmHVFfYhKmdJSjABvKAdiENNcybR = value;
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0001AB70 File Offset: 0x00018D70
		public CustomControllerMap()
		{
			this._controllerType = ControllerType.Custom;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0001AB80 File Offset: 0x00018D80
		public CustomControllerMap(CustomControllerMap A_1)
			: base(A_1)
		{
			this.zmHVFfYhKmdJSjABvKAdiENNcybR = A_1.zmHVFfYhKmdJSjABvKAdiENNcybR;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0001AB95 File Offset: 0x00018D95
		internal void XFEgceEQAbHhgLFwgObDffOtswQlA(Guid A_1, int A_2, int A_3, int A_4)
		{
			this._hardwareGuid = A_1;
			this.zmHVFfYhKmdJSjABvKAdiENNcybR = A_2;
			this._categoryId = A_3;
			this._layoutId = A_4;
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0001ABB4 File Offset: 0x00018DB4
		internal static CustomControllerMap GGaBEpxRLkDxLMAeKAjsDZppqrtOA(Guid A_0, int A_1, int A_2, int A_3)
		{
			return new CustomControllerMap
			{
				_hardwareGuid = A_0,
				zmHVFfYhKmdJSjABvKAdiENNcybR = A_1,
				_sourceMapId = -1,
				_categoryId = A_2,
				_layoutId = A_3
			};
		}

		// Token: 0x040007F5 RID: 2037
		private int zmHVFfYhKmdJSjABvKAdiENNcybR;
	}
}

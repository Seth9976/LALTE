using System;

namespace Rewired
{
	// Token: 0x02000079 RID: 121
	public struct ControllerTemplateElementTarget
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00015AA7 File Offset: 0x00013CA7
		internal ControllerTemplateElementTarget(IControllerTemplateElement A_1, AxisRange A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("element");
			}
			this.WiTlcRBJEbLHjFLiDHKWjShdREfj = A_1;
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_2;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00015AC5 File Offset: 0x00013CC5
		public ControllerTemplateElementTarget(ControllerTemplateElementTarget A_1)
		{
			this.WiTlcRBJEbLHjFLiDHKWjShdREfj = A_1.WiTlcRBJEbLHjFLiDHKWjShdREfj;
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00015ADF File Offset: 0x00013CDF
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00015AE7 File Offset: 0x00013CE7
		public AxisRange axisRange
		{
			get
			{
				return this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
			}
			set
			{
				this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00015AF0 File Offset: 0x00013CF0
		public ControllerTemplateElementType elementType
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return ControllerTemplateElementType.Axis;
				}
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj.type;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00044B58 File Offset: 0x00042D58
		public string descriptiveName
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return string.Empty;
				}
				ControllerTemplateElementType type = this.WiTlcRBJEbLHjFLiDHKWjShdREfj.type;
				if (type == ControllerTemplateElementType.Axis)
				{
					return ((IControllerTemplateAxis)this.WiTlcRBJEbLHjFLiDHKWjShdREfj).GetDescriptiveName(this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA);
				}
				if (type != ControllerTemplateElementType.Button)
				{
					return this.WiTlcRBJEbLHjFLiDHKWjShdREfj.descriptiveName;
				}
				return ((IControllerTemplateButton)this.WiTlcRBJEbLHjFLiDHKWjShdREfj).descriptiveName;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00015B07 File Offset: 0x00013D07
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00015B0F File Offset: 0x00013D0F
		public IControllerTemplateElement element
		{
			get
			{
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj;
			}
			set
			{
				this.WiTlcRBJEbLHjFLiDHKWjShdREfj = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00015B18 File Offset: 0x00013D18
		public IControllerTemplate template
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return null;
				}
				return (this.WiTlcRBJEbLHjFLiDHKWjShdREfj as IControllerTemplateElement_Internal).parent;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00015B34 File Offset: 0x00013D34
		public bool hasTarget
		{
			get
			{
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj != null;
			}
		}

		// Token: 0x04000378 RID: 888
		private IControllerTemplateElement WiTlcRBJEbLHjFLiDHKWjShdREfj;

		// Token: 0x04000379 RID: 889
		private AxisRange eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
	}
}

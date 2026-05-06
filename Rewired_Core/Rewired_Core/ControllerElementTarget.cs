using System;

namespace Rewired
{
	// Token: 0x0200007A RID: 122
	public struct ControllerElementTarget
	{
		// Token: 0x06000558 RID: 1368 RVA: 0x00044BBC File Offset: 0x00042DBC
		public ControllerElementTarget(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("actionElementMap");
			}
			if (A_1.tFsoHCTfHePtKkQJgAyWMLArbiLv != null)
			{
				Controller controller = ReInput.KWUkZSLdLxJssmxBRStRwSxbtzOs.RlEkxOznXejsVEaEPDBrHSAOjDAV(A_1.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType, A_1.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerId, false);
				this.WiTlcRBJEbLHjFLiDHKWjShdREfj = controller.GetElementById(A_1._elementIdentifierId);
			}
			else
			{
				this.WiTlcRBJEbLHjFLiDHKWjShdREfj = null;
			}
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1._axisRange;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00015B3F File Offset: 0x00013D3F
		public ControllerElementTarget(ControllerElementTarget A_1)
		{
			this.WiTlcRBJEbLHjFLiDHKWjShdREfj = A_1.WiTlcRBJEbLHjFLiDHKWjShdREfj;
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00015B59 File Offset: 0x00013D59
		public ControllerElementTarget(IControllerElementTarget A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("other");
			}
			this.WiTlcRBJEbLHjFLiDHKWjShdREfj = A_1.element;
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_1.axisRange;
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00015B81 File Offset: 0x00013D81
		public int elementIdentifierId
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return -1;
				}
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj.id;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00015B98 File Offset: 0x00013D98
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00015BA0 File Offset: 0x00013DA0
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00015BA9 File Offset: 0x00013DA9
		public bool hasTarget
		{
			get
			{
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj != null;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00015BB4 File Offset: 0x00013DB4
		public ControllerElementType elementType
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return ControllerElementType.Axis;
				}
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj.type;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00044C28 File Offset: 0x00042E28
		public string descriptiveName
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return string.Empty;
				}
				ControllerElementIdentifier elementIdentifier = this.WiTlcRBJEbLHjFLiDHKWjShdREfj.elementIdentifier;
				if (elementIdentifier == null)
				{
					return string.Empty;
				}
				return elementIdentifier.GetDisplayName(this.WiTlcRBJEbLHjFLiDHKWjShdREfj.type, this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00015BCB File Offset: 0x00013DCB
		public Controller controller
		{
			get
			{
				if (this.WiTlcRBJEbLHjFLiDHKWjShdREfj == null)
				{
					return null;
				}
				return this.WiTlcRBJEbLHjFLiDHKWjShdREfj.jrvcFGeRdgfvwnPUNnLhWOITJfOgb;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00015BE2 File Offset: 0x00013DE2
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00015BEA File Offset: 0x00013DEA
		public Controller.Element element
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

		// Token: 0x06000564 RID: 1380 RVA: 0x00044C70 File Offset: 0x00042E70
		public static implicit operator ControllerElementTarget(ActionElementMap actionElementMap)
		{
			if (actionElementMap == null)
			{
				return default(ControllerElementTarget);
			}
			return new ControllerElementTarget(actionElementMap);
		}

		// Token: 0x0400037A RID: 890
		private Controller.Element WiTlcRBJEbLHjFLiDHKWjShdREfj;

		// Token: 0x0400037B RID: 891
		private AxisRange eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
	}
}

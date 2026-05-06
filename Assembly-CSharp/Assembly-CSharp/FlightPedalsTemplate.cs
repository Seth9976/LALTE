using System;

namespace Rewired
{
	// Token: 0x020001BE RID: 446
	public sealed class FlightPedalsTemplate : ControllerTemplate, IFlightPedalsTemplate, IControllerTemplate
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x000D9B3B File Offset: 0x000D7D3B
		IControllerTemplateAxis IFlightPedalsTemplate.leftPedal
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(0);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x000D9B44 File Offset: 0x000D7D44
		IControllerTemplateAxis IFlightPedalsTemplate.rightPedal
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(1);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x000D9B4D File Offset: 0x000D7D4D
		IControllerTemplateAxis IFlightPedalsTemplate.slide
		{
			get
			{
				return base.GetElement<IControllerTemplateAxis>(2);
			}
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000D9B56 File Offset: 0x000D7D56
		public FlightPedalsTemplate(object payload)
			: base(payload)
		{
		}

		// Token: 0x04001E23 RID: 7715
		public static readonly Guid typeGuid = new Guid("f6fe76f8-be2a-4db2-b853-9e3652075913");

		// Token: 0x04001E24 RID: 7716
		public const int elementId_leftPedal = 0;

		// Token: 0x04001E25 RID: 7717
		public const int elementId_rightPedal = 1;

		// Token: 0x04001E26 RID: 7718
		public const int elementId_slide = 2;
	}
}

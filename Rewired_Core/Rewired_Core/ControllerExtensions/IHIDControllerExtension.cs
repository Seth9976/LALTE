using System;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C5 RID: 965
	public interface IHIDControllerExtension
	{
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600260A RID: 9738
		ushort vendorId { get; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600260B RID: 9739
		ushort productId { get; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600260C RID: 9740
		string productName { get; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x0600260D RID: 9741
		string manufacturer { get; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x0600260E RID: 9742
		ushort usagePage { get; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x0600260F RID: 9743
		ushort usage { get; }
	}
}

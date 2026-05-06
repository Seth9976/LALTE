using System;

namespace Rewired
{
	// Token: 0x020000D7 RID: 215
	public interface IControllerElementTarget
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600070B RID: 1803
		int elementIdentifierId { get; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600070C RID: 1804
		AxisRange axisRange { get; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600070D RID: 1805
		bool hasTarget { get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600070E RID: 1806
		ControllerElementType elementType { get; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600070F RID: 1807
		string descriptiveName { get; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000710 RID: 1808
		Controller controller { get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000711 RID: 1809
		Controller.Element element { get; }
	}
}

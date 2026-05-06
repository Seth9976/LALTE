using System;

namespace UnityEngine.SearchService
{
	// Token: 0x020002D4 RID: 724
	[AttributeUsage(256)]
	[Obsolete("ObjectSelectorHandlerWithLabelsAttribute has been deprecated. Use SearchContextAttribute instead.")]
	public class ObjectSelectorHandlerWithLabelsAttribute : Attribute
	{
		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x00030C5F File Offset: 0x0002EE5F
		public string[] labels { get; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x00030C67 File Offset: 0x0002EE67
		public bool matchAll { get; }

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00030C6F File Offset: 0x0002EE6F
		public ObjectSelectorHandlerWithLabelsAttribute(params string[] labels)
		{
			this.labels = labels;
			this.matchAll = true;
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x00030C87 File Offset: 0x0002EE87
		public ObjectSelectorHandlerWithLabelsAttribute(bool matchAll, params string[] labels)
		{
			this.labels = labels;
			this.matchAll = matchAll;
		}
	}
}

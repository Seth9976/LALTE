using System;

namespace UnityEngine.SearchService
{
	// Token: 0x020002D5 RID: 725
	[AttributeUsage(256)]
	[Obsolete("ObjectSelectorHandlerWithTagsAttribute has been deprecated. Use SearchContextAttribute instead.")]
	public class ObjectSelectorHandlerWithTagsAttribute : Attribute
	{
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x00030C9F File Offset: 0x0002EE9F
		public string[] tags { get; }

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00030CA7 File Offset: 0x0002EEA7
		public ObjectSelectorHandlerWithTagsAttribute(params string[] tags)
		{
			this.tags = tags;
		}
	}
}

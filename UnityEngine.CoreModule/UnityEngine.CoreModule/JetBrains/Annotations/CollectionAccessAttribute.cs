using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000CD RID: 205
	[AttributeUsage(224)]
	public sealed class CollectionAccessAttribute : Attribute
	{
		// Token: 0x06000373 RID: 883 RVA: 0x00005E68 File Offset: 0x00004068
		public CollectionAccessAttribute(CollectionAccessType collectionAccessType)
		{
			this.CollectionAccessType = collectionAccessType;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00005E79 File Offset: 0x00004079
		public CollectionAccessType CollectionAccessType { get; }
	}
}

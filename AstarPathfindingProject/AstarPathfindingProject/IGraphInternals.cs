using System;
using System.Collections.Generic;
using Pathfinding.Serialization;

namespace Pathfinding
{
	// Token: 0x02000053 RID: 83
	public interface IGraphInternals
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003FD RID: 1021
		// (set) Token: 0x060003FE RID: 1022
		string SerializedEditorSettings { get; set; }

		// Token: 0x060003FF RID: 1023
		void OnDestroy();

		// Token: 0x06000400 RID: 1024
		void DestroyAllNodes();

		// Token: 0x06000401 RID: 1025
		IEnumerable<Progress> ScanInternal();

		// Token: 0x06000402 RID: 1026
		void SerializeExtraInfo(GraphSerializationContext ctx);

		// Token: 0x06000403 RID: 1027
		void DeserializeExtraInfo(GraphSerializationContext ctx);

		// Token: 0x06000404 RID: 1028
		void PostDeserialization(GraphSerializationContext ctx);

		// Token: 0x06000405 RID: 1029
		void DeserializeSettingsCompatibility(GraphSerializationContext ctx);
	}
}

using System;
using System.Collections.Generic;

namespace Pathfinding.Serialization
{
	// Token: 0x020000AC RID: 172
	public class GraphMeta
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x00033B90 File Offset: 0x00031D90
		public Type GetGraphType(int index, Type[] availableGraphTypes)
		{
			if (string.IsNullOrEmpty(this.typeNames[index]))
			{
				return null;
			}
			for (int i = 0; i < availableGraphTypes.Length; i++)
			{
				if (availableGraphTypes[i].FullName == this.typeNames[index])
				{
					return availableGraphTypes[i];
				}
			}
			throw new Exception("No graph of type '" + this.typeNames[index] + "' could be created, type does not exist");
		}

		// Token: 0x040004A0 RID: 1184
		public Version version;

		// Token: 0x040004A1 RID: 1185
		public int graphs;

		// Token: 0x040004A2 RID: 1186
		public List<string> guids;

		// Token: 0x040004A3 RID: 1187
		public List<string> typeNames;
	}
}

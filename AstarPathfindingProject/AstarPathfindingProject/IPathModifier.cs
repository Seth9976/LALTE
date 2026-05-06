using System;

namespace Pathfinding
{
	// Token: 0x02000073 RID: 115
	public interface IPathModifier
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000604 RID: 1540
		int Order { get; }

		// Token: 0x06000605 RID: 1541
		void Apply(Path path);

		// Token: 0x06000606 RID: 1542
		void PreProcess(Path path);
	}
}

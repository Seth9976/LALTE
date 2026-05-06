using System;

namespace Pathfinding
{
	// Token: 0x02000016 RID: 22
	public interface IUpdatableGraph
	{
		// Token: 0x0600018F RID: 399
		void UpdateArea(GraphUpdateObject o);

		// Token: 0x06000190 RID: 400
		void UpdateAreaInit(GraphUpdateObject o);

		// Token: 0x06000191 RID: 401
		void UpdateAreaPost(GraphUpdateObject o);

		// Token: 0x06000192 RID: 402
		GraphUpdateThreading CanUpdateAsync(GraphUpdateObject o);
	}
}

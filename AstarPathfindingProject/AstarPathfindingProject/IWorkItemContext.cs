using System;

namespace Pathfinding
{
	// Token: 0x02000048 RID: 72
	public interface IWorkItemContext
	{
		// Token: 0x0600034C RID: 844
		[Obsolete("Avoid using. This will force a full recalculation of the connected components. In most cases the HierarchicalGraph class takes care of things automatically behind the scenes now. In pretty much all cases you should be able to remove the call to this function.")]
		void QueueFloodFill();

		// Token: 0x0600034D RID: 845
		void EnsureValidFloodFill();

		// Token: 0x0600034E RID: 846
		void SetGraphDirty(NavGraph graph);
	}
}

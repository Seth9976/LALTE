using System;

namespace Pathfinding
{
	// Token: 0x02000012 RID: 18
	public class PathNNConstraint : NNConstraint
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000083D3 File Offset: 0x000065D3
		public new static PathNNConstraint Default
		{
			get
			{
				return new PathNNConstraint
				{
					constrainArea = true
				};
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000083E1 File Offset: 0x000065E1
		public virtual void SetStart(GraphNode node)
		{
			if (node != null)
			{
				this.area = (int)node.Area;
				return;
			}
			this.constrainArea = false;
		}
	}
}

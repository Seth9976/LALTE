using System;

namespace Pathfinding
{
	// Token: 0x02000047 RID: 71
	public struct AstarWorkItem
	{
		// Token: 0x06000348 RID: 840 RVA: 0x00012E48 File Offset: 0x00011048
		public AstarWorkItem(Func<bool, bool> update)
		{
			this.init = null;
			this.initWithContext = null;
			this.updateWithContext = null;
			this.update = update;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00012E66 File Offset: 0x00011066
		public AstarWorkItem(Func<IWorkItemContext, bool, bool> update)
		{
			this.init = null;
			this.initWithContext = null;
			this.updateWithContext = update;
			this.update = null;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00012E84 File Offset: 0x00011084
		public AstarWorkItem(Action init, Func<bool, bool> update = null)
		{
			this.init = init;
			this.initWithContext = null;
			this.update = update;
			this.updateWithContext = null;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00012EA2 File Offset: 0x000110A2
		public AstarWorkItem(Action<IWorkItemContext> init, Func<IWorkItemContext, bool, bool> update = null)
		{
			this.init = null;
			this.initWithContext = init;
			this.update = null;
			this.updateWithContext = update;
		}

		// Token: 0x04000223 RID: 547
		public Action init;

		// Token: 0x04000224 RID: 548
		public Action<IWorkItemContext> initWithContext;

		// Token: 0x04000225 RID: 549
		public Func<bool, bool> update;

		// Token: 0x04000226 RID: 550
		public Func<IWorkItemContext, bool, bool> updateWithContext;
	}
}

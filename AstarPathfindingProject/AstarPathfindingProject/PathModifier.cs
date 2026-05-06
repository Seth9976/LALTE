using System;

namespace Pathfinding
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public abstract class PathModifier : IPathModifier
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000607 RID: 1543
		public abstract int Order { get; }

		// Token: 0x06000608 RID: 1544 RVA: 0x0002405B File Offset: 0x0002225B
		public void Awake(Seeker seeker)
		{
			this.seeker = seeker;
			if (seeker != null)
			{
				seeker.RegisterModifier(this);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00024074 File Offset: 0x00022274
		public void OnDestroy(Seeker seeker)
		{
			if (seeker != null)
			{
				seeker.DeregisterModifier(this);
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00024086 File Offset: 0x00022286
		public virtual void PreProcess(Path path)
		{
		}

		// Token: 0x0600060B RID: 1547
		public abstract void Apply(Path path);

		// Token: 0x04000378 RID: 888
		[NonSerialized]
		public Seeker seeker;
	}
}

using System;

namespace Pathfinding
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public abstract class MonoModifier : VersionedMonoBehaviour, IPathModifier
	{
		// Token: 0x0600060D RID: 1549 RVA: 0x00024090 File Offset: 0x00022290
		protected virtual void OnEnable()
		{
			this.seeker = base.GetComponent<Seeker>();
			if (this.seeker != null)
			{
				this.seeker.RegisterModifier(this);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000240B8 File Offset: 0x000222B8
		protected virtual void OnDisable()
		{
			if (this.seeker != null)
			{
				this.seeker.DeregisterModifier(this);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600060F RID: 1551
		public abstract int Order { get; }

		// Token: 0x06000610 RID: 1552 RVA: 0x000240D4 File Offset: 0x000222D4
		public virtual void PreProcess(Path path)
		{
		}

		// Token: 0x06000611 RID: 1553
		public abstract void Apply(Path path);

		// Token: 0x04000379 RID: 889
		[NonSerialized]
		public Seeker seeker;
	}
}

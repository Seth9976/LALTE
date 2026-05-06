using System;

namespace Pathfinding
{
	// Token: 0x02000051 RID: 81
	public class PathNode
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000145BA File Offset: 0x000127BA
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000145C8 File Offset: 0x000127C8
		public uint cost
		{
			get
			{
				return this.flags & 268435455U;
			}
			set
			{
				this.flags = (this.flags & 4026531840U) | value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000145DE File Offset: 0x000127DE
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000145EF File Offset: 0x000127EF
		public bool flag1
		{
			get
			{
				return (this.flags & 268435456U) > 0U;
			}
			set
			{
				this.flags = (this.flags & 4026531839U) | (value ? 268435456U : 0U);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001460F File Offset: 0x0001280F
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00014620 File Offset: 0x00012820
		public bool flag2
		{
			get
			{
				return (this.flags & 536870912U) > 0U;
			}
			set
			{
				this.flags = (this.flags & 3758096383U) | (value ? 536870912U : 0U);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00014640 File Offset: 0x00012840
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00014648 File Offset: 0x00012848
		public uint G
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00014651 File Offset: 0x00012851
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00014659 File Offset: 0x00012859
		public uint H
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00014662 File Offset: 0x00012862
		public uint F
		{
			get
			{
				return this.g + this.h;
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00014671 File Offset: 0x00012871
		public void UpdateG(Path path)
		{
			this.g = this.parent.g + this.cost + path.GetTraversalCost(this.node);
		}

		// Token: 0x04000261 RID: 609
		public GraphNode node;

		// Token: 0x04000262 RID: 610
		public PathNode parent;

		// Token: 0x04000263 RID: 611
		public ushort pathID;

		// Token: 0x04000264 RID: 612
		public ushort heapIndex = ushort.MaxValue;

		// Token: 0x04000265 RID: 613
		private uint flags;

		// Token: 0x04000266 RID: 614
		private const uint CostMask = 268435455U;

		// Token: 0x04000267 RID: 615
		private const int Flag1Offset = 28;

		// Token: 0x04000268 RID: 616
		private const uint Flag1Mask = 268435456U;

		// Token: 0x04000269 RID: 617
		private const int Flag2Offset = 29;

		// Token: 0x0400026A RID: 618
		private const uint Flag2Mask = 536870912U;

		// Token: 0x0400026B RID: 619
		private uint g;

		// Token: 0x0400026C RID: 620
		private uint h;
	}
}

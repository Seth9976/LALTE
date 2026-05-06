using System;

namespace Pathfinding
{
	// Token: 0x02000011 RID: 17
	public class NNConstraint
	{
		// Token: 0x0600017E RID: 382 RVA: 0x000082E7 File Offset: 0x000064E7
		public virtual bool SuitableGraph(int graphIndex, NavGraph graph)
		{
			return this.graphMask.Contains(graphIndex);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000082F8 File Offset: 0x000064F8
		public virtual bool Suitable(GraphNode node)
		{
			return (!this.constrainWalkability || node.Walkable == this.walkable) && (!this.constrainArea || this.area < 0 || (ulong)node.Area == (ulong)((long)this.area)) && (!this.constrainTags || ((this.tags >> (int)node.Tag) & 1) != 0);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000835F File Offset: 0x0000655F
		public static NNConstraint Default
		{
			get
			{
				return new NNConstraint();
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00008366 File Offset: 0x00006566
		public static NNConstraint None
		{
			get
			{
				return new NNConstraint
				{
					constrainWalkability = false,
					constrainArea = false,
					constrainTags = false,
					constrainDistance = false,
					graphMask = -1
				};
			}
		}

		// Token: 0x040000E6 RID: 230
		public GraphMask graphMask = -1;

		// Token: 0x040000E7 RID: 231
		public bool constrainArea;

		// Token: 0x040000E8 RID: 232
		public int area = -1;

		// Token: 0x040000E9 RID: 233
		public bool constrainWalkability = true;

		// Token: 0x040000EA RID: 234
		public bool walkable = true;

		// Token: 0x040000EB RID: 235
		public bool distanceXZ;

		// Token: 0x040000EC RID: 236
		public bool constrainTags = true;

		// Token: 0x040000ED RID: 237
		public int tags = -1;

		// Token: 0x040000EE RID: 238
		public bool constrainDistance = true;
	}
}

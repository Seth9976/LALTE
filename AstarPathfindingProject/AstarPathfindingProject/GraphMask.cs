using System;

namespace Pathfinding
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public struct GraphMask
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008BF9 File Offset: 0x00006DF9
		public static GraphMask everything
		{
			get
			{
				return new GraphMask(-1);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00008C01 File Offset: 0x00006E01
		public GraphMask(int value)
		{
			this.value = value;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00008C0A File Offset: 0x00006E0A
		public static implicit operator int(GraphMask mask)
		{
			return mask.value;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008C12 File Offset: 0x00006E12
		public static implicit operator GraphMask(int mask)
		{
			return new GraphMask(mask);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008C1A File Offset: 0x00006E1A
		public static GraphMask operator &(GraphMask lhs, GraphMask rhs)
		{
			return new GraphMask(lhs.value & rhs.value);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00008C2E File Offset: 0x00006E2E
		public static GraphMask operator |(GraphMask lhs, GraphMask rhs)
		{
			return new GraphMask(lhs.value | rhs.value);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00008C42 File Offset: 0x00006E42
		public static GraphMask operator ~(GraphMask lhs)
		{
			return new GraphMask(~lhs.value);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00008C50 File Offset: 0x00006E50
		public bool Contains(int graphIndex)
		{
			return ((this.value >> graphIndex) & 1) != 0;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00008C62 File Offset: 0x00006E62
		public static GraphMask FromGraph(NavGraph graph)
		{
			return 1 << (int)graph.graphIndex;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00008C74 File Offset: 0x00006E74
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00008C84 File Offset: 0x00006E84
		public static GraphMask FromGraphName(string graphName)
		{
			NavGraph navGraph = AstarData.active.data.FindGraph((NavGraph g) => g.name == graphName);
			if (navGraph == null)
			{
				throw new ArgumentException("Could not find any graph with the name '" + graphName + "'");
			}
			return GraphMask.FromGraph(navGraph);
		}

		// Token: 0x04000114 RID: 276
		public int value;
	}
}

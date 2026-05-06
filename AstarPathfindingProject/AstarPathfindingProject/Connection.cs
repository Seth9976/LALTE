using System;

namespace Pathfinding
{
	// Token: 0x0200004A RID: 74
	public struct Connection
	{
		// Token: 0x0600035B RID: 859 RVA: 0x000130FC File Offset: 0x000112FC
		public Connection(GraphNode node, uint cost, byte shapeEdge = 255)
		{
			this.node = node;
			this.cost = cost;
			this.shapeEdge = shapeEdge;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00013113 File Offset: 0x00011313
		public override int GetHashCode()
		{
			return this.node.GetHashCode() ^ (int)this.cost;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00013128 File Offset: 0x00011328
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Connection connection = (Connection)obj;
			return connection.node == this.node && connection.cost == this.cost && connection.shapeEdge == this.shapeEdge;
		}

		// Token: 0x0400022D RID: 557
		public GraphNode node;

		// Token: 0x0400022E RID: 558
		public uint cost;

		// Token: 0x0400022F RID: 559
		public byte shapeEdge;
	}
}

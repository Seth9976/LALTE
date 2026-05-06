using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200004B RID: 75
	public abstract class GraphNode
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0001316D File Offset: 0x0001136D
		public NavGraph Graph
		{
			get
			{
				if (!this.Destroyed)
				{
					return AstarData.GetGraph(this);
				}
				return null;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0001317F File Offset: 0x0001137F
		protected GraphNode(AstarPath astar)
		{
			if (astar != null)
			{
				this.nodeIndex = astar.GetNewNodeIndex();
				astar.InitializeNode(this);
				return;
			}
			throw new Exception("No active AstarPath object to bind to");
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000131A8 File Offset: 0x000113A8
		public void Destroy()
		{
			if (this.Destroyed)
			{
				return;
			}
			this.ClearConnections(true);
			if (AstarPath.active != null)
			{
				AstarPath.active.DestroyNode(this);
			}
			this.NodeIndex = 268435454;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000361 RID: 865 RVA: 0x000131DD File Offset: 0x000113DD
		public bool Destroyed
		{
			get
			{
				return this.NodeIndex == 268435454;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000131EC File Offset: 0x000113EC
		// (set) Token: 0x06000363 RID: 867 RVA: 0x000131FA File Offset: 0x000113FA
		public int NodeIndex
		{
			get
			{
				return this.nodeIndex & 268435455;
			}
			private set
			{
				this.nodeIndex = (this.nodeIndex & -268435456) | value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00013210 File Offset: 0x00011410
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00013221 File Offset: 0x00011421
		internal bool TemporaryFlag1
		{
			get
			{
				return (this.nodeIndex & 268435456) != 0;
			}
			set
			{
				this.nodeIndex = (this.nodeIndex & -268435457) | (value ? 268435456 : 0);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00013241 File Offset: 0x00011441
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00013252 File Offset: 0x00011452
		internal bool TemporaryFlag2
		{
			get
			{
				return (this.nodeIndex & 536870912) != 0;
			}
			set
			{
				this.nodeIndex = (this.nodeIndex & -536870913) | (value ? 536870912 : 0);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00013272 File Offset: 0x00011472
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0001327A File Offset: 0x0001147A
		public uint Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00013283 File Offset: 0x00011483
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0001328B File Offset: 0x0001148B
		public uint Penalty
		{
			get
			{
				return this.penalty;
			}
			set
			{
				if (value > 16777215U)
				{
					Debug.LogWarning("Very high penalty applied. Are you sure negative values haven't underflowed?\nPenalty values this high could with long paths cause overflows and in some cases infinity loops because of that.\nPenalty value applied: " + value.ToString());
				}
				this.penalty = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000132B2 File Offset: 0x000114B2
		// (set) Token: 0x0600036D RID: 877 RVA: 0x000132BF File Offset: 0x000114BF
		public bool Walkable
		{
			get
			{
				return (this.flags & 1U) > 0U;
			}
			set
			{
				this.flags = (this.flags & 4294967294U) | (value ? 1U : 0U);
				AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000132E8 File Offset: 0x000114E8
		// (set) Token: 0x0600036F RID: 879 RVA: 0x000132F8 File Offset: 0x000114F8
		internal int HierarchicalNodeIndex
		{
			get
			{
				return (int)((this.flags & 262142U) >> 1);
			}
			set
			{
				this.flags = (this.flags & 4294705153U) | (uint)((uint)value << 1);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00013310 File Offset: 0x00011510
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00013321 File Offset: 0x00011521
		internal bool IsHierarchicalNodeDirty
		{
			get
			{
				return (this.flags & 262144U) > 0U;
			}
			set
			{
				this.flags = (this.flags & 4294705151U) | ((value ? 1U : 0U) << 18);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00013340 File Offset: 0x00011540
		public uint Area
		{
			get
			{
				return AstarPath.active.hierarchicalGraph.GetConnectedComponent(this.HierarchicalNodeIndex);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00013357 File Offset: 0x00011557
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00013368 File Offset: 0x00011568
		public uint GraphIndex
		{
			get
			{
				return (this.flags & 4278190080U) >> 24;
			}
			set
			{
				this.flags = (this.flags & 16777215U) | (value << 24);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00013381 File Offset: 0x00011581
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00013392 File Offset: 0x00011592
		public uint Tag
		{
			get
			{
				return (this.flags & 16252928U) >> 19;
			}
			set
			{
				this.flags = (this.flags & 4278714367U) | ((value << 19) & 16252928U);
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000133B1 File Offset: 0x000115B1
		public void SetConnectivityDirty()
		{
			AstarPath.active.hierarchicalGraph.AddDirtyNode(this);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000133C3 File Offset: 0x000115C3
		[Obsolete("This method is deprecated because it never did anything, you can safely remove any calls to this method")]
		public void RecalculateConnectionCosts()
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000133C8 File Offset: 0x000115C8
		public virtual void UpdateRecursiveG(Path path, PathNode pathNode, PathHandler handler)
		{
			pathNode.UpdateG(path);
			handler.heap.Add(pathNode);
			this.GetConnections(delegate(GraphNode other)
			{
				PathNode pathNode2 = handler.GetPathNode(other);
				if (pathNode2.parent == pathNode && pathNode2.pathID == handler.PathID)
				{
					other.UpdateRecursiveG(path, pathNode2, handler);
				}
			});
		}

		// Token: 0x0600037A RID: 890
		public abstract void GetConnections(Action<GraphNode> action);

		// Token: 0x0600037B RID: 891
		public abstract void AddConnection(GraphNode node, uint cost);

		// Token: 0x0600037C RID: 892
		public abstract void RemoveConnection(GraphNode node);

		// Token: 0x0600037D RID: 893
		public abstract void ClearConnections(bool alsoReverse);

		// Token: 0x0600037E RID: 894 RVA: 0x0001342C File Offset: 0x0001162C
		public virtual bool ContainsConnection(GraphNode node)
		{
			bool contains = false;
			this.GetConnections(delegate(GraphNode neighbour)
			{
				contains |= neighbour == node;
			});
			return contains;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00013465 File Offset: 0x00011665
		public virtual bool GetPortal(GraphNode other, List<Vector3> left, List<Vector3> right, bool backwards)
		{
			return false;
		}

		// Token: 0x06000380 RID: 896
		public abstract void Open(Path path, PathNode pathNode, PathHandler handler);

		// Token: 0x06000381 RID: 897 RVA: 0x00013468 File Offset: 0x00011668
		public virtual float SurfaceArea()
		{
			return 0f;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0001346F File Offset: 0x0001166F
		public virtual Vector3 RandomPointOnSurface()
		{
			return (Vector3)this.position;
		}

		// Token: 0x06000383 RID: 899
		public abstract Vector3 ClosestPointOnNode(Vector3 p);

		// Token: 0x06000384 RID: 900 RVA: 0x0001347C File Offset: 0x0001167C
		public virtual int GetGizmoHashCode()
		{
			return this.position.GetHashCode() ^ (int)(19U * this.Penalty) ^ (int)(41U * (this.flags & 4294443009U));
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000134A9 File Offset: 0x000116A9
		public virtual void SerializeNode(GraphSerializationContext ctx)
		{
			ctx.writer.Write(this.Penalty);
			ctx.writer.Write(this.Flags & 4294443009U);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000134D4 File Offset: 0x000116D4
		public virtual void DeserializeNode(GraphSerializationContext ctx)
		{
			this.Penalty = ctx.reader.ReadUInt32();
			this.Flags = (ctx.reader.ReadUInt32() & 4294443009U) | (this.Flags & 524286U);
			this.GraphIndex = ctx.graphIndex;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00013522 File Offset: 0x00011722
		public virtual void SerializeReferences(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00013524 File Offset: 0x00011724
		public virtual void DeserializeReferences(GraphSerializationContext ctx)
		{
		}

		// Token: 0x04000230 RID: 560
		private int nodeIndex;

		// Token: 0x04000231 RID: 561
		protected uint flags;

		// Token: 0x04000232 RID: 562
		private uint penalty;

		// Token: 0x04000233 RID: 563
		private const int NodeIndexMask = 268435455;

		// Token: 0x04000234 RID: 564
		private const int DestroyedNodeIndex = 268435454;

		// Token: 0x04000235 RID: 565
		private const int TemporaryFlag1Mask = 268435456;

		// Token: 0x04000236 RID: 566
		private const int TemporaryFlag2Mask = 536870912;

		// Token: 0x04000237 RID: 567
		public Int3 position;

		// Token: 0x04000238 RID: 568
		private const int FlagsWalkableOffset = 0;

		// Token: 0x04000239 RID: 569
		private const uint FlagsWalkableMask = 1U;

		// Token: 0x0400023A RID: 570
		private const int FlagsHierarchicalIndexOffset = 1;

		// Token: 0x0400023B RID: 571
		private const uint HierarchicalIndexMask = 262142U;

		// Token: 0x0400023C RID: 572
		private const int HierarchicalDirtyOffset = 18;

		// Token: 0x0400023D RID: 573
		private const uint HierarchicalDirtyMask = 262144U;

		// Token: 0x0400023E RID: 574
		private const int FlagsGraphOffset = 24;

		// Token: 0x0400023F RID: 575
		private const uint FlagsGraphMask = 4278190080U;

		// Token: 0x04000240 RID: 576
		public const uint MaxHierarchicalNodeIndex = 131071U;

		// Token: 0x04000241 RID: 577
		public const uint MaxGraphIndex = 255U;

		// Token: 0x04000242 RID: 578
		private const int FlagsTagOffset = 19;

		// Token: 0x04000243 RID: 579
		private const uint FlagsTagMask = 16252928U;
	}
}

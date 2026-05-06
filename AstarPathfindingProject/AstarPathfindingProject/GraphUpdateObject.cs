using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000018 RID: 24
	public class GraphUpdateObject
	{
		// Token: 0x1700006B RID: 107
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000851C File Offset: 0x0000671C
		[Obsolete("Not necessary anymore")]
		public bool requiresFloodFill
		{
			set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00008520 File Offset: 0x00006720
		public GraphUpdateStage stage
		{
			get
			{
				switch (this.internalStage)
				{
				case -3:
					return GraphUpdateStage.Aborted;
				case -1:
					return GraphUpdateStage.Created;
				case 0:
					return GraphUpdateStage.Applied;
				}
				return GraphUpdateStage.Pending;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00008558 File Offset: 0x00006758
		public virtual void WillUpdateNode(GraphNode node)
		{
			if (this.trackChangedNodes && node != null)
			{
				if (this.changedNodes == null)
				{
					this.changedNodes = ListPool<GraphNode>.Claim();
					this.backupData = ListPool<uint>.Claim();
					this.backupPositionData = ListPool<Int3>.Claim();
				}
				this.changedNodes.Add(node);
				this.backupPositionData.Add(node.position);
				this.backupData.Add(node.Penalty);
				this.backupData.Add(node.Flags);
				GridNode gridNode = node as GridNode;
				if (gridNode != null)
				{
					this.backupData.Add((uint)gridNode.InternalGridFlags);
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000085FC File Offset: 0x000067FC
		public virtual void RevertFromBackup()
		{
			if (!this.trackChangedNodes)
			{
				throw new InvalidOperationException("Changed nodes have not been tracked, cannot revert from backup. Please set trackChangedNodes to true before applying the update.");
			}
			if (this.changedNodes == null)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < this.changedNodes.Count; i++)
			{
				this.changedNodes[i].Penalty = this.backupData[num];
				num++;
				int hierarchicalNodeIndex = this.changedNodes[i].HierarchicalNodeIndex;
				this.changedNodes[i].Flags = this.backupData[num];
				this.changedNodes[i].HierarchicalNodeIndex = hierarchicalNodeIndex;
				num++;
				GridNode gridNode = this.changedNodes[i] as GridNode;
				if (gridNode != null)
				{
					gridNode.InternalGridFlags = (ushort)this.backupData[num];
					num++;
				}
				this.changedNodes[i].position = this.backupPositionData[i];
				this.changedNodes[i].SetConnectivityDirty();
			}
			ListPool<GraphNode>.Release(ref this.changedNodes);
			ListPool<uint>.Release(ref this.backupData);
			ListPool<Int3>.Release(ref this.backupPositionData);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00008728 File Offset: 0x00006928
		public virtual void Apply(GraphNode node)
		{
			if (this.shape == null || this.shape.Contains(node))
			{
				node.Penalty = (uint)((ulong)node.Penalty + (ulong)((long)this.addPenalty));
				if (this.modifyWalkability)
				{
					node.Walkable = this.setWalkability;
				}
				if (this.modifyTag)
				{
					node.Tag = (uint)this.setTag;
				}
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00008789 File Offset: 0x00006989
		public GraphUpdateObject()
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000087B8 File Offset: 0x000069B8
		public GraphUpdateObject(Bounds b)
		{
			this.bounds = b;
		}

		// Token: 0x040000FC RID: 252
		public Bounds bounds;

		// Token: 0x040000FD RID: 253
		public bool updatePhysics = true;

		// Token: 0x040000FE RID: 254
		public bool resetPenaltyOnPhysics = true;

		// Token: 0x040000FF RID: 255
		public bool updateErosion = true;

		// Token: 0x04000100 RID: 256
		public NNConstraint nnConstraint = NNConstraint.None;

		// Token: 0x04000101 RID: 257
		public int addPenalty;

		// Token: 0x04000102 RID: 258
		public bool modifyWalkability;

		// Token: 0x04000103 RID: 259
		public bool setWalkability;

		// Token: 0x04000104 RID: 260
		public bool modifyTag;

		// Token: 0x04000105 RID: 261
		public int setTag;

		// Token: 0x04000106 RID: 262
		public bool trackChangedNodes;

		// Token: 0x04000107 RID: 263
		public List<GraphNode> changedNodes;

		// Token: 0x04000108 RID: 264
		private List<uint> backupData;

		// Token: 0x04000109 RID: 265
		private List<Int3> backupPositionData;

		// Token: 0x0400010A RID: 266
		public GraphUpdateShape shape;

		// Token: 0x0400010B RID: 267
		internal int internalStage = -1;

		// Token: 0x0400010C RID: 268
		internal const int STAGE_CREATED = -1;

		// Token: 0x0400010D RID: 269
		internal const int STAGE_PENDING = -2;

		// Token: 0x0400010E RID: 270
		internal const int STAGE_ABORTED = -3;

		// Token: 0x0400010F RID: 271
		internal const int STAGE_APPLIED = 0;
	}
}

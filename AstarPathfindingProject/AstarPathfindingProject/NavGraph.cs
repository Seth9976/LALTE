using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000054 RID: 84
	public abstract class NavGraph : IGraphInternals
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00014800 File Offset: 0x00012A00
		internal bool exists
		{
			get
			{
				return this.active != null;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00014810 File Offset: 0x00012A10
		public virtual int CountNodes()
		{
			int count = 0;
			this.GetNodes(delegate(GraphNode node)
			{
				int count2 = count;
				count = count2 + 1;
			});
			return count;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00014844 File Offset: 0x00012A44
		public void GetNodes(Func<GraphNode, bool> action)
		{
			bool cont = true;
			this.GetNodes(delegate(GraphNode node)
			{
				if (cont)
				{
					cont &= action(node);
				}
			});
		}

		// Token: 0x06000409 RID: 1033
		public abstract void GetNodes(Action<GraphNode> action);

		// Token: 0x0600040A RID: 1034 RVA: 0x00014877 File Offset: 0x00012A77
		[Obsolete("Use the transform field (only available on some graph types) instead", true)]
		public void SetMatrix(Matrix4x4 m)
		{
			this.matrix = m;
			this.inverseMatrix = m.inverse;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0001488D File Offset: 0x00012A8D
		[Obsolete("Use RelocateNodes(Matrix4x4) instead. To keep the same behavior you can call RelocateNodes(newMatrix * oldMatrix.inverse).")]
		public void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
		{
			this.RelocateNodes(newMatrix * oldMatrix.inverse);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000148A4 File Offset: 0x00012AA4
		public virtual void RelocateNodes(Matrix4x4 deltaMatrix)
		{
			this.GetNodes(delegate(GraphNode node)
			{
				node.position = (Int3)deltaMatrix.MultiplyPoint((Vector3)node.position);
			});
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000148D0 File Offset: 0x00012AD0
		public NNInfoInternal GetNearest(Vector3 position)
		{
			return this.GetNearest(position, NNConstraint.None);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000148DE File Offset: 0x00012ADE
		public NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint)
		{
			return this.GetNearest(position, constraint, null);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000148EC File Offset: 0x00012AEC
		public virtual NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			float maxDistSqr = ((constraint == null || constraint.constrainDistance) ? AstarPath.active.maxNearestNodeDistanceSqr : float.PositiveInfinity);
			float minDist = float.PositiveInfinity;
			GraphNode minNode = null;
			float minConstDist = float.PositiveInfinity;
			GraphNode minConstNode = null;
			this.GetNodes(delegate(GraphNode node)
			{
				float sqrMagnitude = (position - (Vector3)node.position).sqrMagnitude;
				if (sqrMagnitude < minDist)
				{
					minDist = sqrMagnitude;
					minNode = node;
				}
				if (sqrMagnitude < minConstDist && sqrMagnitude < maxDistSqr && (constraint == null || constraint.Suitable(node)))
				{
					minConstDist = sqrMagnitude;
					minConstNode = node;
				}
			});
			NNInfoInternal nninfoInternal = new NNInfoInternal(minNode);
			nninfoInternal.constrainedNode = minConstNode;
			if (minConstNode != null)
			{
				nninfoInternal.constClampedPosition = (Vector3)minConstNode.position;
			}
			else if (minNode != null)
			{
				nninfoInternal.constrainedNode = minNode;
				nninfoInternal.constClampedPosition = (Vector3)minNode.position;
			}
			return nninfoInternal;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000149D7 File Offset: 0x00012BD7
		public virtual NNInfoInternal GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			return this.GetNearest(position, constraint);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000149E1 File Offset: 0x00012BE1
		protected virtual void OnDestroy()
		{
			this.DestroyAllNodes();
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000149E9 File Offset: 0x00012BE9
		protected virtual void DestroyAllNodes()
		{
			this.GetNodes(delegate(GraphNode node)
			{
				node.Destroy();
			});
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00014A10 File Offset: 0x00012C10
		[Obsolete("Use AstarPath.Scan instead")]
		public void ScanGraph()
		{
			this.Scan();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00014A18 File Offset: 0x00012C18
		public void Scan()
		{
			this.active.Scan(this);
		}

		// Token: 0x06000415 RID: 1045
		protected abstract IEnumerable<Progress> ScanInternal();

		// Token: 0x06000416 RID: 1046 RVA: 0x00014A26 File Offset: 0x00012C26
		protected virtual void SerializeExtraInfo(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00014A28 File Offset: 0x00012C28
		protected virtual void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00014A2A File Offset: 0x00012C2A
		protected virtual void PostDeserialization(GraphSerializationContext ctx)
		{
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00014A2C File Offset: 0x00012C2C
		protected virtual void DeserializeSettingsCompatibility(GraphSerializationContext ctx)
		{
			this.guid = new Pathfinding.Util.Guid(ctx.reader.ReadBytes(16));
			this.initialPenalty = ctx.reader.ReadUInt32();
			this.open = ctx.reader.ReadBoolean();
			this.name = ctx.reader.ReadString();
			this.drawGizmos = ctx.reader.ReadBoolean();
			this.infoScreenOpen = ctx.reader.ReadBoolean();
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00014AA8 File Offset: 0x00012CA8
		public virtual void OnDrawGizmos(RetainedGizmos gizmos, bool drawNodes)
		{
			if (!drawNodes)
			{
				return;
			}
			RetainedGizmos.Hasher hasher = new RetainedGizmos.Hasher(this.active);
			this.GetNodes(delegate(GraphNode node)
			{
				hasher.HashNode(node);
			});
			if (!gizmos.Draw(hasher))
			{
				using (GraphGizmoHelper gizmoHelper = gizmos.GetGizmoHelper(this.active, hasher))
				{
					this.GetNodes(new Action<GraphNode>(gizmoHelper.DrawConnections));
				}
			}
			if (this.active.showUnwalkableNodes)
			{
				this.DrawUnwalkableNodes(this.active.unwalkableNodeDebugSize);
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00014B50 File Offset: 0x00012D50
		protected void DrawUnwalkableNodes(float size)
		{
			Gizmos.color = AstarColor.UnwalkableNode;
			this.GetNodes(delegate(GraphNode node)
			{
				if (!node.Walkable)
				{
					Gizmos.DrawCube((Vector3)node.position, Vector3.one * size);
				}
			});
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00014B86 File Offset: 0x00012D86
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00014B8E File Offset: 0x00012D8E
		string IGraphInternals.SerializedEditorSettings
		{
			get
			{
				return this.serializedEditorSettings;
			}
			set
			{
				this.serializedEditorSettings = value;
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00014B97 File Offset: 0x00012D97
		void IGraphInternals.OnDestroy()
		{
			this.OnDestroy();
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00014B9F File Offset: 0x00012D9F
		void IGraphInternals.DestroyAllNodes()
		{
			this.DestroyAllNodes();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00014BA7 File Offset: 0x00012DA7
		IEnumerable<Progress> IGraphInternals.ScanInternal()
		{
			return this.ScanInternal();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00014BAF File Offset: 0x00012DAF
		void IGraphInternals.SerializeExtraInfo(GraphSerializationContext ctx)
		{
			this.SerializeExtraInfo(ctx);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00014BB8 File Offset: 0x00012DB8
		void IGraphInternals.DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			this.DeserializeExtraInfo(ctx);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00014BC1 File Offset: 0x00012DC1
		void IGraphInternals.PostDeserialization(GraphSerializationContext ctx)
		{
			this.PostDeserialization(ctx);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00014BCA File Offset: 0x00012DCA
		void IGraphInternals.DeserializeSettingsCompatibility(GraphSerializationContext ctx)
		{
			this.DeserializeSettingsCompatibility(ctx);
		}

		// Token: 0x04000273 RID: 627
		public AstarPath active;

		// Token: 0x04000274 RID: 628
		[JsonMember]
		public Pathfinding.Util.Guid guid;

		// Token: 0x04000275 RID: 629
		[JsonMember]
		public uint initialPenalty;

		// Token: 0x04000276 RID: 630
		[JsonMember]
		public bool open;

		// Token: 0x04000277 RID: 631
		public uint graphIndex;

		// Token: 0x04000278 RID: 632
		[JsonMember]
		public string name;

		// Token: 0x04000279 RID: 633
		[JsonMember]
		public bool drawGizmos = true;

		// Token: 0x0400027A RID: 634
		[JsonMember]
		public bool infoScreenOpen;

		// Token: 0x0400027B RID: 635
		[JsonMember]
		private string serializedEditorSettings;

		// Token: 0x0400027C RID: 636
		[Obsolete("Use the transform field (only available on some graph types) instead", true)]
		public Matrix4x4 matrix = Matrix4x4.identity;

		// Token: 0x0400027D RID: 637
		[Obsolete("Use the transform field (only available on some graph types) instead", true)]
		public Matrix4x4 inverseMatrix = Matrix4x4.identity;
	}
}

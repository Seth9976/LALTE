using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000065 RID: 101
	[JsonOptIn]
	[Preserve]
	public class PointGraph : NavGraph, IUpdatableGraph
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001F1ED File Offset: 0x0001D3ED
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001F1F5 File Offset: 0x0001D3F5
		public int nodeCount { get; protected set; }

		// Token: 0x06000565 RID: 1381 RVA: 0x0001F1FE File Offset: 0x0001D3FE
		public override int CountNodes()
		{
			return this.nodeCount;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001F208 File Offset: 0x0001D408
		public override void GetNodes(Action<GraphNode> action)
		{
			if (this.nodes == null)
			{
				return;
			}
			int nodeCount = this.nodeCount;
			for (int i = 0; i < nodeCount; i++)
			{
				action(this.nodes[i]);
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001F23F File Offset: 0x0001D43F
		public override NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			return this.GetNearestInternal(position, constraint, true);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001F24A File Offset: 0x0001D44A
		public override NNInfoInternal GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			return this.GetNearestInternal(position, constraint, false);
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001F258 File Offset: 0x0001D458
		private NNInfoInternal GetNearestInternal(Vector3 position, NNConstraint constraint, bool fastCheck)
		{
			if (this.nodes == null)
			{
				return default(NNInfoInternal);
			}
			Int3 @int = (Int3)position;
			if (!this.optimizeForSparseGraph)
			{
				float num = ((constraint == null || constraint.constrainDistance) ? AstarPath.active.maxNearestNodeDistanceSqr : float.PositiveInfinity);
				num *= 1000000f;
				NNInfoInternal nninfoInternal = new NNInfoInternal(null);
				long num2 = long.MaxValue;
				long num3 = long.MaxValue;
				for (int i = 0; i < this.nodeCount; i++)
				{
					PointNode pointNode = this.nodes[i];
					long sqrMagnitudeLong = (@int - pointNode.position).sqrMagnitudeLong;
					if (sqrMagnitudeLong < num2)
					{
						num2 = sqrMagnitudeLong;
						nninfoInternal.node = pointNode;
					}
					if (sqrMagnitudeLong < num3 && (float)sqrMagnitudeLong < num && (constraint == null || constraint.Suitable(pointNode)))
					{
						num3 = sqrMagnitudeLong;
						nninfoInternal.constrainedNode = pointNode;
					}
				}
				if (!fastCheck)
				{
					nninfoInternal.node = nninfoInternal.constrainedNode;
				}
				nninfoInternal.UpdateInfo();
				return nninfoInternal;
			}
			if (this.nearestNodeDistanceMode == PointGraph.NodeDistanceMode.Node)
			{
				return new NNInfoInternal(this.lookupTree.GetNearest(@int, fastCheck ? null : constraint));
			}
			GraphNode nearestConnection = this.lookupTree.GetNearestConnection(@int, fastCheck ? null : constraint, this.maximumConnectionLength);
			if (nearestConnection == null)
			{
				return default(NNInfoInternal);
			}
			return this.FindClosestConnectionPoint(nearestConnection as PointNode, position);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001F3AC File Offset: 0x0001D5AC
		private NNInfoInternal FindClosestConnectionPoint(PointNode node, Vector3 position)
		{
			Vector3 vector = (Vector3)node.position;
			Connection[] connections = node.connections;
			Vector3 vector2 = (Vector3)node.position;
			float num = float.PositiveInfinity;
			if (connections != null)
			{
				for (int i = 0; i < connections.Length; i++)
				{
					Vector3 vector3 = ((Vector3)connections[i].node.position + vector2) * 0.5f;
					Vector3 vector4 = VectorMath.ClosestPointOnSegment(vector2, vector3, position);
					float sqrMagnitude = (vector4 - position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						vector = vector4;
					}
				}
			}
			return new NNInfoInternal
			{
				node = node,
				clampedPosition = vector
			};
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001F45F File Offset: 0x0001D65F
		public PointNode AddNode(Int3 position)
		{
			return this.AddNode<PointNode>(new PointNode(this.active), position);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001F474 File Offset: 0x0001D674
		public T AddNode<T>(T node, Int3 position) where T : PointNode
		{
			if (this.nodes == null || this.nodeCount == this.nodes.Length)
			{
				PointNode[] array = new PointNode[(this.nodes != null) ? Math.Max(this.nodes.Length + 4, this.nodes.Length * 2) : 4];
				if (this.nodes != null)
				{
					this.nodes.CopyTo(array, 0);
				}
				this.nodes = array;
			}
			node.SetPosition(position);
			node.GraphIndex = this.graphIndex;
			node.Walkable = true;
			this.nodes[this.nodeCount] = node;
			int nodeCount = this.nodeCount;
			this.nodeCount = nodeCount + 1;
			if (this.optimizeForSparseGraph)
			{
				this.AddToLookup(node);
			}
			return node;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001F540 File Offset: 0x0001D740
		protected static int CountChildren(Transform tr)
		{
			int num = 0;
			foreach (object obj in tr)
			{
				Transform transform = (Transform)obj;
				num++;
				num += PointGraph.CountChildren(transform);
			}
			return num;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001F5A0 File Offset: 0x0001D7A0
		protected void AddChildren(ref int c, Transform tr)
		{
			foreach (object obj in tr)
			{
				Transform transform = (Transform)obj;
				this.nodes[c].position = (Int3)transform.position;
				this.nodes[c].Walkable = true;
				this.nodes[c].gameObject = transform.gameObject;
				c++;
				this.AddChildren(ref c, transform);
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001F638 File Offset: 0x0001D838
		public void RebuildNodeLookup()
		{
			if (!this.optimizeForSparseGraph || this.nodes == null)
			{
				this.lookupTree = new PointKDTree();
			}
			else
			{
				PointKDTree pointKDTree = this.lookupTree;
				GraphNode[] array = this.nodes;
				pointKDTree.Rebuild(array, 0, this.nodeCount);
			}
			this.RebuildConnectionDistanceLookup();
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001F684 File Offset: 0x0001D884
		public void RebuildConnectionDistanceLookup()
		{
			this.maximumConnectionLength = 0L;
			if (this.nearestNodeDistanceMode == PointGraph.NodeDistanceMode.Connection)
			{
				for (int i = 0; i < this.nodeCount; i++)
				{
					PointNode pointNode = this.nodes[i];
					Connection[] connections = pointNode.connections;
					if (connections != null)
					{
						for (int j = 0; j < connections.Length; j++)
						{
							long sqrMagnitudeLong = (pointNode.position - connections[j].node.position).sqrMagnitudeLong;
							this.RegisterConnectionLength(sqrMagnitudeLong);
						}
					}
				}
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001F703 File Offset: 0x0001D903
		private void AddToLookup(PointNode node)
		{
			this.lookupTree.Add(node);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001F711 File Offset: 0x0001D911
		public void RegisterConnectionLength(long sqrLength)
		{
			this.maximumConnectionLength = Math.Max(this.maximumConnectionLength, sqrLength);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001F728 File Offset: 0x0001D928
		protected virtual PointNode[] CreateNodes(int count)
		{
			PointNode[] array = new PointNode[count];
			for (int i = 0; i < this.nodeCount; i++)
			{
				array[i] = new PointNode(this.active);
			}
			return array;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001F75C File Offset: 0x0001D95C
		protected override IEnumerable<Progress> ScanInternal()
		{
			yield return new Progress(0f, "Searching for GameObjects");
			if (this.root == null)
			{
				GameObject[] gos = ((this.searchTag != null) ? GameObject.FindGameObjectsWithTag(this.searchTag) : null);
				if (gos == null)
				{
					this.nodes = new PointNode[0];
					this.nodeCount = 0;
				}
				else
				{
					yield return new Progress(0.1f, "Creating nodes");
					this.nodeCount = gos.Length;
					this.nodes = this.CreateNodes(this.nodeCount);
					for (int i = 0; i < gos.Length; i++)
					{
						this.nodes[i].position = (Int3)gos[i].transform.position;
						this.nodes[i].Walkable = true;
						this.nodes[i].gameObject = gos[i].gameObject;
					}
				}
				gos = null;
			}
			else
			{
				if (!this.recursive)
				{
					this.nodeCount = this.root.childCount;
					this.nodes = this.CreateNodes(this.nodeCount);
					int num = 0;
					using (IEnumerator enumerator = this.root.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							Transform transform = (Transform)obj;
							this.nodes[num].position = (Int3)transform.position;
							this.nodes[num].Walkable = true;
							this.nodes[num].gameObject = transform.gameObject;
							num++;
						}
						goto IL_024C;
					}
				}
				this.nodeCount = PointGraph.CountChildren(this.root);
				this.nodes = this.CreateNodes(this.nodeCount);
				int num2 = 0;
				this.AddChildren(ref num2, this.root);
			}
			IL_024C:
			yield return new Progress(0.15f, "Building node lookup");
			this.RebuildNodeLookup();
			foreach (Progress progress in this.ConnectNodesAsync())
			{
				yield return progress.MapTo(0.15f, 0.95f, null);
			}
			IEnumerator<Progress> enumerator2 = null;
			yield return new Progress(0.95f, "Building connection distances");
			this.RebuildConnectionDistanceLookup();
			yield break;
			yield break;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001F76C File Offset: 0x0001D96C
		public void ConnectNodes()
		{
			IEnumerator<Progress> enumerator = this.ConnectNodesAsync().GetEnumerator();
			while (enumerator.MoveNext())
			{
			}
			this.RebuildConnectionDistanceLookup();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001F793 File Offset: 0x0001D993
		private IEnumerable<Progress> ConnectNodesAsync()
		{
			if (this.maxDistance >= 0f)
			{
				List<Connection> connections = new List<Connection>();
				List<GraphNode> candidateConnections = new List<GraphNode>();
				long maxSquaredRange;
				if (this.maxDistance == 0f && (this.limits.x == 0f || this.limits.y == 0f || this.limits.z == 0f))
				{
					maxSquaredRange = long.MaxValue;
				}
				else
				{
					maxSquaredRange = (long)(Mathf.Max(this.limits.x, Mathf.Max(this.limits.y, Mathf.Max(this.limits.z, this.maxDistance))) * 1000f) + 1L;
					maxSquaredRange *= maxSquaredRange;
				}
				int num3;
				for (int i = 0; i < this.nodeCount; i = num3 + 1)
				{
					if (i % 512 == 0)
					{
						yield return new Progress((float)i / (float)this.nodeCount, "Connecting nodes");
					}
					connections.Clear();
					PointNode pointNode = this.nodes[i];
					if (this.optimizeForSparseGraph)
					{
						candidateConnections.Clear();
						this.lookupTree.GetInRange(pointNode.position, maxSquaredRange, candidateConnections);
						for (int j = 0; j < candidateConnections.Count; j++)
						{
							PointNode pointNode2 = candidateConnections[j] as PointNode;
							float num;
							if (pointNode2 != pointNode && this.IsValidConnection(pointNode, pointNode2, out num))
							{
								connections.Add(new Connection(pointNode2, (uint)Mathf.RoundToInt(num * 1000f), byte.MaxValue));
							}
						}
					}
					else
					{
						for (int k = 0; k < this.nodeCount; k++)
						{
							if (i != k)
							{
								PointNode pointNode3 = this.nodes[k];
								float num2;
								if (this.IsValidConnection(pointNode, pointNode3, out num2))
								{
									connections.Add(new Connection(pointNode3, (uint)Mathf.RoundToInt(num2 * 1000f), byte.MaxValue));
								}
							}
						}
					}
					pointNode.connections = connections.ToArray();
					pointNode.SetConnectivityDirty();
					num3 = i;
				}
				connections = null;
				candidateConnections = null;
			}
			yield break;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001F7A4 File Offset: 0x0001D9A4
		public virtual bool IsValidConnection(GraphNode a, GraphNode b, out float dist)
		{
			dist = 0f;
			if (!a.Walkable || !b.Walkable)
			{
				return false;
			}
			Vector3 vector = (Vector3)(b.position - a.position);
			if ((!Mathf.Approximately(this.limits.x, 0f) && Mathf.Abs(vector.x) > this.limits.x) || (!Mathf.Approximately(this.limits.y, 0f) && Mathf.Abs(vector.y) > this.limits.y) || (!Mathf.Approximately(this.limits.z, 0f) && Mathf.Abs(vector.z) > this.limits.z))
			{
				return false;
			}
			dist = vector.magnitude;
			if (this.maxDistance != 0f && dist >= this.maxDistance)
			{
				return false;
			}
			if (!this.raycast)
			{
				return true;
			}
			Ray ray = new Ray((Vector3)a.position, vector);
			Ray ray2 = new Ray((Vector3)b.position, -vector);
			if (this.use2DPhysics)
			{
				if (this.thickRaycast)
				{
					return !Physics2D.CircleCast(ray.origin, this.thickRaycastRadius, ray.direction, dist, this.mask) && !Physics2D.CircleCast(ray2.origin, this.thickRaycastRadius, ray2.direction, dist, this.mask);
				}
				return !Physics2D.Linecast((Vector3)a.position, (Vector3)b.position, this.mask) && !Physics2D.Linecast((Vector3)b.position, (Vector3)a.position, this.mask);
			}
			else
			{
				if (this.thickRaycast)
				{
					return !Physics.SphereCast(ray, this.thickRaycastRadius, dist, this.mask) && !Physics.SphereCast(ray2, this.thickRaycastRadius, dist, this.mask);
				}
				return !Physics.Linecast((Vector3)a.position, (Vector3)b.position, this.mask) && !Physics.Linecast((Vector3)b.position, (Vector3)a.position, this.mask);
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001FA59 File Offset: 0x0001DC59
		GraphUpdateThreading IUpdatableGraph.CanUpdateAsync(GraphUpdateObject o)
		{
			return GraphUpdateThreading.UnityThread;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001FA5C File Offset: 0x0001DC5C
		void IUpdatableGraph.UpdateAreaInit(GraphUpdateObject o)
		{
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001FA5E File Offset: 0x0001DC5E
		void IUpdatableGraph.UpdateAreaPost(GraphUpdateObject o)
		{
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001FA60 File Offset: 0x0001DC60
		void IUpdatableGraph.UpdateArea(GraphUpdateObject guo)
		{
			if (this.nodes == null)
			{
				return;
			}
			for (int i = 0; i < this.nodeCount; i++)
			{
				PointNode pointNode = this.nodes[i];
				if (guo.bounds.Contains((Vector3)pointNode.position))
				{
					guo.WillUpdateNode(pointNode);
					guo.Apply(pointNode);
				}
			}
			if (guo.updatePhysics)
			{
				Bounds bounds = guo.bounds;
				if (this.thickRaycast)
				{
					bounds.Expand(this.thickRaycastRadius * 2f);
				}
				List<Connection> list = ListPool<Connection>.Claim();
				for (int j = 0; j < this.nodeCount; j++)
				{
					PointNode pointNode2 = this.nodes[j];
					Vector3 vector = (Vector3)pointNode2.position;
					List<Connection> list2 = null;
					for (int k = 0; k < this.nodeCount; k++)
					{
						if (k != j)
						{
							Vector3 vector2 = (Vector3)this.nodes[k].position;
							if (VectorMath.SegmentIntersectsBounds(bounds, vector, vector2))
							{
								PointNode pointNode3 = this.nodes[k];
								bool flag = pointNode2.ContainsConnection(pointNode3);
								float num;
								bool flag2 = this.IsValidConnection(pointNode2, pointNode3, out num);
								if (list2 == null && flag != flag2)
								{
									list.Clear();
									list2 = list;
									list2.AddRange(pointNode2.connections);
								}
								if (!flag && flag2)
								{
									uint num2 = (uint)Mathf.RoundToInt(num * 1000f);
									list2.Add(new Connection(pointNode3, num2, byte.MaxValue));
									this.RegisterConnectionLength((pointNode3.position - pointNode2.position).sqrMagnitudeLong);
								}
								else if (flag && !flag2)
								{
									for (int l = 0; l < list2.Count; l++)
									{
										if (list2[l].node == pointNode3)
										{
											list2.RemoveAt(l);
											break;
										}
									}
								}
							}
						}
					}
					if (list2 != null)
					{
						pointNode2.connections = list2.ToArray();
						pointNode2.SetConnectivityDirty();
					}
				}
				ListPool<Connection>.Release(ref list);
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001FC5A File Offset: 0x0001DE5A
		protected override void PostDeserialization(GraphSerializationContext ctx)
		{
			this.RebuildNodeLookup();
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001FC62 File Offset: 0x0001DE62
		public override void RelocateNodes(Matrix4x4 deltaMatrix)
		{
			base.RelocateNodes(deltaMatrix);
			this.RebuildNodeLookup();
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001FC74 File Offset: 0x0001DE74
		protected override void DeserializeSettingsCompatibility(GraphSerializationContext ctx)
		{
			base.DeserializeSettingsCompatibility(ctx);
			this.root = ctx.DeserializeUnityObject() as Transform;
			this.searchTag = ctx.reader.ReadString();
			this.maxDistance = ctx.reader.ReadSingle();
			this.limits = ctx.DeserializeVector3();
			this.raycast = ctx.reader.ReadBoolean();
			this.use2DPhysics = ctx.reader.ReadBoolean();
			this.thickRaycast = ctx.reader.ReadBoolean();
			this.thickRaycastRadius = ctx.reader.ReadSingle();
			this.recursive = ctx.reader.ReadBoolean();
			ctx.reader.ReadBoolean();
			this.mask = ctx.reader.ReadInt32();
			this.optimizeForSparseGraph = ctx.reader.ReadBoolean();
			ctx.reader.ReadBoolean();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001FD5C File Offset: 0x0001DF5C
		protected override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (this.nodes == null)
			{
				ctx.writer.Write(-1);
			}
			ctx.writer.Write(this.nodeCount);
			for (int i = 0; i < this.nodeCount; i++)
			{
				if (this.nodes[i] == null)
				{
					ctx.writer.Write(-1);
				}
				else
				{
					ctx.writer.Write(0);
					this.nodes[i].SerializeNode(ctx);
				}
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		protected override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.nodes = null;
				return;
			}
			this.nodes = new PointNode[num];
			this.nodeCount = num;
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (ctx.reader.ReadInt32() != -1)
				{
					this.nodes[i] = new PointNode(this.active);
					this.nodes[i].DeserializeNode(ctx);
				}
			}
		}

		// Token: 0x0400030C RID: 780
		[JsonMember]
		public Transform root;

		// Token: 0x0400030D RID: 781
		[JsonMember]
		public string searchTag;

		// Token: 0x0400030E RID: 782
		[JsonMember]
		public float maxDistance;

		// Token: 0x0400030F RID: 783
		[JsonMember]
		public Vector3 limits;

		// Token: 0x04000310 RID: 784
		[JsonMember]
		public bool raycast = true;

		// Token: 0x04000311 RID: 785
		[JsonMember]
		public bool use2DPhysics;

		// Token: 0x04000312 RID: 786
		[JsonMember]
		public bool thickRaycast;

		// Token: 0x04000313 RID: 787
		[JsonMember]
		public float thickRaycastRadius = 1f;

		// Token: 0x04000314 RID: 788
		[JsonMember]
		public bool recursive = true;

		// Token: 0x04000315 RID: 789
		[JsonMember]
		public LayerMask mask;

		// Token: 0x04000316 RID: 790
		[JsonMember]
		public bool optimizeForSparseGraph;

		// Token: 0x04000317 RID: 791
		private PointKDTree lookupTree = new PointKDTree();

		// Token: 0x04000318 RID: 792
		private long maximumConnectionLength;

		// Token: 0x04000319 RID: 793
		public PointNode[] nodes;

		// Token: 0x0400031A RID: 794
		[JsonMember]
		public PointGraph.NodeDistanceMode nearestNodeDistanceMode;

		// Token: 0x02000114 RID: 276
		public enum NodeDistanceMode
		{
			// Token: 0x0400067A RID: 1658
			Node,
			// Token: 0x0400067B RID: 1659
			Connection
		}
	}
}

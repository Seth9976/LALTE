using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000058 RID: 88
	[JsonOptIn]
	[Preserve]
	public class GridGraph : NavGraph, IUpdatableGraph, ITransformedGraph, IRaycastableGraph
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x000151B3 File Offset: 0x000133B3
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.RemoveGridGraphFromStatic();
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000151C1 File Offset: 0x000133C1
		protected override void DestroyAllNodes()
		{
			this.GetNodes(delegate(GraphNode node)
			{
				(node as GridNodeBase).ClearCustomConnections(true);
				node.ClearConnections(false);
				node.Destroy();
			});
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000151E8 File Offset: 0x000133E8
		private void RemoveGridGraphFromStatic()
		{
			GridNode.ClearGridGraph(this.active.data.GetGraphIndex(this), this);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00015201 File Offset: 0x00013401
		public virtual bool uniformWidthDepthGrid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00015204 File Offset: 0x00013404
		public virtual int LayerCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00015207 File Offset: 0x00013407
		public override int CountNodes()
		{
			if (this.nodes == null)
			{
				return 0;
			}
			return this.nodes.Length;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001521C File Offset: 0x0001341C
		public override void GetNodes(Action<GraphNode> action)
		{
			if (this.nodes == null)
			{
				return;
			}
			for (int i = 0; i < this.nodes.Length; i++)
			{
				action(this.nodes[i]);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00015253 File Offset: 0x00013453
		protected bool useRaycastNormal
		{
			get
			{
				return Math.Abs(90f - this.maxSlope) > float.Epsilon;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0001526D File Offset: 0x0001346D
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00015275 File Offset: 0x00013475
		public Vector2 size { get; protected set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0001527E File Offset: 0x0001347E
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00015286 File Offset: 0x00013486
		public GraphTransform transform { get; private set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001528F File Offset: 0x0001348F
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x000152B8 File Offset: 0x000134B8
		public bool is2D
		{
			get
			{
				return Quaternion.Euler(this.rotation) * Vector3.up == -Vector3.forward;
			}
			set
			{
				if (value != this.is2D)
				{
					this.rotation = (value ? new Vector3(this.rotation.y - 90f, 270f, 90f) : new Vector3(0f, this.rotation.x + 90f, 0f));
				}
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001531C File Offset: 0x0001351C
		public GridGraph()
		{
			this.unclampedSize = new Vector2(10f, 10f);
			this.nodeSize = 1f;
			this.collision = new GraphCollision();
			this.transform = new GraphTransform(Matrix4x4.identity);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00015415 File Offset: 0x00013615
		public override void RelocateNodes(Matrix4x4 deltaMatrix)
		{
			throw new Exception("This method cannot be used for Grid Graphs. Please use the other overload of RelocateNodes instead");
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00015424 File Offset: 0x00013624
		public void RelocateNodes(Vector3 center, Quaternion rotation, float nodeSize, float aspectRatio = 1f, float isometricAngle = 0f)
		{
			GraphTransform previousTransform = this.transform;
			this.center = center;
			this.rotation = rotation.eulerAngles;
			this.aspectRatio = aspectRatio;
			this.isometricAngle = isometricAngle;
			this.SetDimensions(this.width, this.depth, nodeSize);
			this.GetNodes(delegate(GraphNode node)
			{
				GridNodeBase gridNodeBase = node as GridNodeBase;
				float y = previousTransform.InverseTransform((Vector3)node.position).y;
				node.position = this.GraphPointToWorld(gridNodeBase.XCoordinateInGrid, gridNodeBase.ZCoordinateInGrid, y);
			});
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00015493 File Offset: 0x00013693
		public Int3 GraphPointToWorld(int x, int z, float height)
		{
			return (Int3)this.transform.Transform(new Vector3((float)x + 0.5f, height, (float)z + 0.5f));
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000154BB File Offset: 0x000136BB
		public static float ConvertHexagonSizeToNodeSize(InspectorGridHexagonNodeSize mode, float value)
		{
			if (mode == InspectorGridHexagonNodeSize.Diameter)
			{
				value *= 1.5f / (float)Math.Sqrt(2.0);
			}
			else if (mode == InspectorGridHexagonNodeSize.Width)
			{
				value *= (float)Math.Sqrt(1.5);
			}
			return value;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000154F3 File Offset: 0x000136F3
		public static float ConvertNodeSizeToHexagonSize(InspectorGridHexagonNodeSize mode, float value)
		{
			if (mode == InspectorGridHexagonNodeSize.Diameter)
			{
				value *= (float)Math.Sqrt(2.0) / 1.5f;
			}
			else if (mode == InspectorGridHexagonNodeSize.Width)
			{
				value *= (float)Math.Sqrt(0.6666666865348816);
			}
			return value;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001552B File Offset: 0x0001372B
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00015533 File Offset: 0x00013733
		public int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001553C File Offset: 0x0001373C
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00015544 File Offset: 0x00013744
		public int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001554D File Offset: 0x0001374D
		public uint GetConnectionCost(int dir)
		{
			return this.neighbourCosts[dir];
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00015558 File Offset: 0x00013758
		public GridNode GetNodeConnection(GridNode node, int dir)
		{
			if (!node.HasConnectionInDirection(dir))
			{
				return null;
			}
			if (!node.EdgeNode)
			{
				return this.nodes[node.NodeInGridIndex + this.neighbourOffsets[dir]];
			}
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			return this.GetNodeConnection(nodeInGridIndex, num2, num, dir);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000155B4 File Offset: 0x000137B4
		public bool HasNodeConnection(GridNode node, int dir)
		{
			if (!node.HasConnectionInDirection(dir))
			{
				return false;
			}
			if (!node.EdgeNode)
			{
				return true;
			}
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			return this.HasNodeConnection(nodeInGridIndex, num2, num, dir);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000155FC File Offset: 0x000137FC
		public void SetNodeConnection(GridNode node, int dir, bool value)
		{
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex / this.Width;
			int num2 = nodeInGridIndex - num * this.Width;
			this.SetNodeConnection(nodeInGridIndex, num2, num, dir, value);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00015630 File Offset: 0x00013830
		private GridNode GetNodeConnection(int index, int x, int z, int dir)
		{
			if (!this.nodes[index].HasConnectionInDirection(dir))
			{
				return null;
			}
			int num = x + this.neighbourXOffsets[dir];
			if (num < 0 || num >= this.Width)
			{
				return null;
			}
			int num2 = z + this.neighbourZOffsets[dir];
			if (num2 < 0 || num2 >= this.Depth)
			{
				return null;
			}
			int num3 = index + this.neighbourOffsets[dir];
			return this.nodes[num3];
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001569A File Offset: 0x0001389A
		public void SetNodeConnection(int index, int x, int z, int dir, bool value)
		{
			this.nodes[index].SetConnectionInternal(dir, value);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000156B0 File Offset: 0x000138B0
		public bool HasNodeConnection(int index, int x, int z, int dir)
		{
			if (!this.nodes[index].HasConnectionInDirection(dir))
			{
				return false;
			}
			int num = x + this.neighbourXOffsets[dir];
			if (num < 0 || num >= this.Width)
			{
				return false;
			}
			int num2 = z + this.neighbourZOffsets[dir];
			return num2 >= 0 && num2 < this.Depth;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00015708 File Offset: 0x00013908
		public void SetGridShape(InspectorGridMode shape)
		{
			switch (shape)
			{
			case InspectorGridMode.Grid:
				this.isometricAngle = 0f;
				this.aspectRatio = 1f;
				this.uniformEdgeCosts = false;
				if (this.neighbours == NumNeighbours.Six)
				{
					this.neighbours = NumNeighbours.Eight;
				}
				break;
			case InspectorGridMode.IsometricGrid:
				this.uniformEdgeCosts = false;
				if (this.neighbours == NumNeighbours.Six)
				{
					this.neighbours = NumNeighbours.Eight;
				}
				this.isometricAngle = GridGraph.StandardIsometricAngle;
				break;
			case InspectorGridMode.Hexagonal:
				this.isometricAngle = GridGraph.StandardIsometricAngle;
				this.aspectRatio = 1f;
				this.uniformEdgeCosts = true;
				this.neighbours = NumNeighbours.Six;
				break;
			}
			this.inspectorGridMode = shape;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000157AB File Offset: 0x000139AB
		public void SetDimensions(int width, int depth, float nodeSize)
		{
			this.unclampedSize = new Vector2((float)width, (float)depth) * nodeSize;
			this.nodeSize = nodeSize;
			this.UpdateTransform();
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000157CF File Offset: 0x000139CF
		[Obsolete("Use SetDimensions instead")]
		public void UpdateSizeFromWidthDepth()
		{
			this.SetDimensions(this.width, this.depth, this.nodeSize);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x000157E9 File Offset: 0x000139E9
		[Obsolete("This method has been renamed to UpdateTransform")]
		public void GenerateMatrix()
		{
			this.UpdateTransform();
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000157F1 File Offset: 0x000139F1
		public void UpdateTransform()
		{
			this.CalculateDimensions(out this.width, out this.depth, out this.nodeSize);
			this.transform = this.CalculateTransform();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00015818 File Offset: 0x00013A18
		public GraphTransform CalculateTransform()
		{
			int num;
			int num2;
			float num3;
			this.CalculateDimensions(out num, out num2, out num3);
			Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 45f, 0f), Vector3.one);
			matrix4x = Matrix4x4.Scale(new Vector3(Mathf.Cos(0.017453292f * this.isometricAngle), 1f, 1f)) * matrix4x;
			matrix4x = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, -45f, 0f), Vector3.one) * matrix4x;
			return new GraphTransform(Matrix4x4.TRS((Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), new Vector3(this.aspectRatio, 1f, 1f)) * matrix4x).MultiplyPoint3x4(-new Vector3((float)num * num3, 0f, (float)num2 * num3) * 0.5f), Quaternion.Euler(this.rotation), new Vector3(num3 * this.aspectRatio, 1f, num3)) * matrix4x);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00015934 File Offset: 0x00013B34
		private void CalculateDimensions(out int width, out int depth, out float nodeSize)
		{
			Vector2 vector = this.unclampedSize;
			vector.x *= Mathf.Sign(vector.x);
			vector.y *= Mathf.Sign(vector.y);
			nodeSize = Mathf.Max(this.nodeSize, vector.x / 1024f);
			nodeSize = Mathf.Max(this.nodeSize, vector.y / 1024f);
			vector.x = ((vector.x < nodeSize) ? nodeSize : vector.x);
			vector.y = ((vector.y < nodeSize) ? nodeSize : vector.y);
			this.size = vector;
			width = Mathf.FloorToInt(this.size.x / nodeSize);
			depth = Mathf.FloorToInt(this.size.y / nodeSize);
			if (Mathf.Approximately(this.size.x / nodeSize, (float)Mathf.CeilToInt(this.size.x / nodeSize)))
			{
				width = Mathf.CeilToInt(this.size.x / nodeSize);
			}
			if (Mathf.Approximately(this.size.y / nodeSize, (float)Mathf.CeilToInt(this.size.y / nodeSize)))
			{
				depth = Mathf.CeilToInt(this.size.y / nodeSize);
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00015A8C File Offset: 0x00013C8C
		public override NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			if (this.nodes == null || this.depth * this.width != this.nodes.Length)
			{
				return default(NNInfoInternal);
			}
			position = this.transform.InverseTransform(position);
			float x = position.x;
			float z = position.z;
			int num = Mathf.Clamp((int)x, 0, this.width - 1);
			int num2 = Mathf.Clamp((int)z, 0, this.depth - 1);
			NNInfoInternal nninfoInternal = new NNInfoInternal(this.nodes[num2 * this.width + num]);
			float y = this.transform.InverseTransform((Vector3)this.nodes[num2 * this.width + num].position).y;
			nninfoInternal.clampedPosition = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)num, (float)num + 1f), y, Mathf.Clamp(z, (float)num2, (float)num2 + 1f)));
			return nninfoInternal;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00015B84 File Offset: 0x00013D84
		public override NNInfoInternal GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (this.nodes == null || this.depth * this.width != this.nodes.Length)
			{
				return default(NNInfoInternal);
			}
			Vector3 vector = position;
			position = this.transform.InverseTransform(position);
			float x = position.x;
			float z = position.z;
			int num = Mathf.Clamp((int)x, 0, this.width - 1);
			int num2 = Mathf.Clamp((int)z, 0, this.depth - 1);
			GridNode gridNode = this.nodes[num + num2 * this.width];
			GridNode gridNode2 = null;
			float num3 = float.PositiveInfinity;
			int num4 = 2;
			Vector3 vector2 = Vector3.zero;
			NNInfoInternal nninfoInternal = new NNInfoInternal(null);
			if (constraint == null || constraint.Suitable(gridNode))
			{
				gridNode2 = gridNode;
				num3 = ((Vector3)gridNode2.position - vector).sqrMagnitude;
				float y = this.transform.InverseTransform((Vector3)gridNode.position).y;
				vector2 = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)num, (float)num + 1f), y, Mathf.Clamp(z, (float)num2, (float)num2 + 1f)));
			}
			if (gridNode2 != null)
			{
				nninfoInternal.node = gridNode2;
				nninfoInternal.clampedPosition = vector2;
				if (num4 == 0)
				{
					return nninfoInternal;
				}
				num4--;
			}
			float num5 = ((constraint == null || constraint.constrainDistance) ? AstarPath.active.maxNearestNodeDistance : float.PositiveInfinity);
			float num6 = num5 * num5;
			int num7 = 1;
			while (this.nodeSize * (float)num7 <= num5)
			{
				bool flag = false;
				int i = num2 + num7;
				int num8 = i * this.width;
				int j;
				for (j = num - num7; j <= num + num7; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint == null || constraint.Suitable(this.nodes[j + num8]))
						{
							float sqrMagnitude = ((Vector3)this.nodes[j + num8].position - vector).sqrMagnitude;
							if (sqrMagnitude < num3 && sqrMagnitude < num6)
							{
								num3 = sqrMagnitude;
								gridNode2 = this.nodes[j + num8];
								vector2 = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)j, (float)j + 1f), this.transform.InverseTransform((Vector3)gridNode2.position).y, Mathf.Clamp(z, (float)i, (float)i + 1f)));
							}
						}
					}
				}
				i = num2 - num7;
				num8 = i * this.width;
				for (j = num - num7; j <= num + num7; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint == null || constraint.Suitable(this.nodes[j + num8]))
						{
							float sqrMagnitude2 = ((Vector3)this.nodes[j + num8].position - vector).sqrMagnitude;
							if (sqrMagnitude2 < num3 && sqrMagnitude2 < num6)
							{
								num3 = sqrMagnitude2;
								gridNode2 = this.nodes[j + num8];
								vector2 = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)j, (float)j + 1f), this.transform.InverseTransform((Vector3)gridNode2.position).y, Mathf.Clamp(z, (float)i, (float)i + 1f)));
							}
						}
					}
				}
				j = num - num7;
				for (i = num2 - num7 + 1; i <= num2 + num7 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint == null || constraint.Suitable(this.nodes[j + i * this.width]))
						{
							float sqrMagnitude3 = ((Vector3)this.nodes[j + i * this.width].position - vector).sqrMagnitude;
							if (sqrMagnitude3 < num3 && sqrMagnitude3 < num6)
							{
								num3 = sqrMagnitude3;
								gridNode2 = this.nodes[j + i * this.width];
								vector2 = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)j, (float)j + 1f), this.transform.InverseTransform((Vector3)gridNode2.position).y, Mathf.Clamp(z, (float)i, (float)i + 1f)));
							}
						}
					}
				}
				j = num + num7;
				for (i = num2 - num7 + 1; i <= num2 + num7 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						flag = true;
						if (constraint == null || constraint.Suitable(this.nodes[j + i * this.width]))
						{
							float sqrMagnitude4 = ((Vector3)this.nodes[j + i * this.width].position - vector).sqrMagnitude;
							if (sqrMagnitude4 < num3 && sqrMagnitude4 < num6)
							{
								num3 = sqrMagnitude4;
								gridNode2 = this.nodes[j + i * this.width];
								vector2 = this.transform.Transform(new Vector3(Mathf.Clamp(x, (float)j, (float)j + 1f), this.transform.InverseTransform((Vector3)gridNode2.position).y, Mathf.Clamp(z, (float)i, (float)i + 1f)));
							}
						}
					}
				}
				if (gridNode2 != null)
				{
					if (num4 == 0)
					{
						break;
					}
					num4--;
				}
				if (!flag)
				{
					break;
				}
				num7++;
			}
			nninfoInternal.node = gridNode2;
			nninfoInternal.clampedPosition = vector2;
			return nninfoInternal;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001618C File Offset: 0x0001438C
		public virtual void SetUpOffsetsAndCosts()
		{
			this.neighbourOffsets[0] = -this.width;
			this.neighbourOffsets[1] = 1;
			this.neighbourOffsets[2] = this.width;
			this.neighbourOffsets[3] = -1;
			this.neighbourOffsets[4] = -this.width + 1;
			this.neighbourOffsets[5] = this.width + 1;
			this.neighbourOffsets[6] = this.width - 1;
			this.neighbourOffsets[7] = -this.width - 1;
			uint num = (uint)Mathf.RoundToInt(this.nodeSize * 1000f);
			uint num2 = (this.uniformEdgeCosts ? num : ((uint)Mathf.RoundToInt(this.nodeSize * Mathf.Sqrt(2f) * 1000f)));
			this.neighbourCosts[0] = num;
			this.neighbourCosts[1] = num;
			this.neighbourCosts[2] = num;
			this.neighbourCosts[3] = num;
			this.neighbourCosts[4] = num2;
			this.neighbourCosts[5] = num2;
			this.neighbourCosts[6] = num2;
			this.neighbourCosts[7] = num2;
			this.neighbourXOffsets[0] = 0;
			this.neighbourXOffsets[1] = 1;
			this.neighbourXOffsets[2] = 0;
			this.neighbourXOffsets[3] = -1;
			this.neighbourXOffsets[4] = 1;
			this.neighbourXOffsets[5] = 1;
			this.neighbourXOffsets[6] = -1;
			this.neighbourXOffsets[7] = -1;
			this.neighbourZOffsets[0] = -1;
			this.neighbourZOffsets[1] = 0;
			this.neighbourZOffsets[2] = 1;
			this.neighbourZOffsets[3] = 0;
			this.neighbourZOffsets[4] = -1;
			this.neighbourZOffsets[5] = 1;
			this.neighbourZOffsets[6] = 1;
			this.neighbourZOffsets[7] = -1;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001631C File Offset: 0x0001451C
		protected override IEnumerable<Progress> ScanInternal()
		{
			if (this.nodeSize <= 0f)
			{
				yield break;
			}
			this.UpdateTransform();
			if (this.width > 1024 || this.depth > 1024)
			{
				Debug.LogError("One of the grid's sides is longer than 1024 nodes");
				yield break;
			}
			if (this.useJumpPointSearch)
			{
				Debug.LogError("Trying to use Jump Point Search, but support for it is not enabled. Please enable it in the inspector (Grid Graph settings).");
			}
			this.SetUpOffsetsAndCosts();
			GridNode.SetGridGraph((int)this.graphIndex, this);
			yield return new Progress(0.05f, "Creating nodes");
			this.nodes = new GridNode[this.width * this.depth];
			for (int i = 0; i < this.depth; i++)
			{
				for (int j = 0; j < this.width; j++)
				{
					int num = i * this.width + j;
					GridNode gridNode = (this.nodes[num] = new GridNode(this.active));
					gridNode.GraphIndex = this.graphIndex;
					gridNode.NodeInGridIndex = num;
				}
			}
			if (this.collision == null)
			{
				this.collision = new GraphCollision();
			}
			this.collision.Initialize(this.transform, this.nodeSize);
			this.textureData.Initialize();
			int progressCounter = 0;
			int num2;
			for (int z = 0; z < this.depth; z = num2 + 1)
			{
				if (progressCounter >= 1000)
				{
					progressCounter = 0;
					yield return new Progress(Mathf.Lerp(0.1f, 0.7f, (float)z / (float)this.depth), "Calculating positions");
				}
				progressCounter += this.width;
				for (int k = 0; k < this.width; k++)
				{
					this.RecalculateCell(k, z, true, true);
					this.textureData.Apply(this.nodes[z * this.width + k], k, z);
				}
				num2 = z;
			}
			progressCounter = 0;
			for (int z = 0; z < this.depth; z = num2 + 1)
			{
				if (progressCounter >= 1000)
				{
					progressCounter = 0;
					yield return new Progress(Mathf.Lerp(0.7f, 0.9f, (float)z / (float)this.depth), "Calculating connections");
				}
				progressCounter += this.width;
				for (int l = 0; l < this.width; l++)
				{
					this.CalculateConnections(l, z);
				}
				num2 = z;
			}
			yield return new Progress(0.95f, "Calculating erosion");
			this.ErodeWalkableArea();
			yield break;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001632C File Offset: 0x0001452C
		[Obsolete("Use RecalculateCell instead which works both for grid graphs and layered grid graphs")]
		public virtual void UpdateNodePositionCollision(GridNode node, int x, int z, bool resetPenalty = true)
		{
			this.RecalculateCell(x, z, resetPenalty, false);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001633C File Offset: 0x0001453C
		public virtual void RecalculateCell(int x, int z, bool resetPenalties = true, bool resetTags = true)
		{
			GridNode gridNode = this.nodes[z * this.width + x];
			gridNode.position = this.GraphPointToWorld(x, z, 0f);
			RaycastHit raycastHit;
			bool flag;
			Vector3 vector = this.collision.CheckHeight((Vector3)gridNode.position, out raycastHit, out flag);
			gridNode.position = (Int3)vector;
			if (resetPenalties)
			{
				gridNode.Penalty = this.initialPenalty;
				if (this.penaltyPosition)
				{
					gridNode.Penalty += (uint)Mathf.RoundToInt(((float)gridNode.position.y - this.penaltyPositionOffset) * this.penaltyPositionFactor);
				}
			}
			if (resetTags)
			{
				gridNode.Tag = 0U;
			}
			if (flag && this.useRaycastNormal && this.collision.heightCheck && raycastHit.normal != Vector3.zero)
			{
				float num = Vector3.Dot(raycastHit.normal.normalized, this.collision.up);
				if (this.penaltyAngle && resetPenalties)
				{
					gridNode.Penalty += (uint)Mathf.RoundToInt((1f - Mathf.Pow(num, this.penaltyAnglePower)) * this.penaltyAngleFactor);
				}
				float num2 = Mathf.Cos(this.maxSlope * 0.017453292f);
				if (num < num2)
				{
					flag = false;
				}
			}
			gridNode.Walkable = flag && this.collision.Check((Vector3)gridNode.position);
			gridNode.WalkableErosion = gridNode.Walkable;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000164B8 File Offset: 0x000146B8
		protected virtual bool ErosionAnyFalseConnections(GraphNode baseNode)
		{
			GridNode gridNode = baseNode as GridNode;
			if (this.neighbours == NumNeighbours.Six)
			{
				for (int i = 0; i < 6; i++)
				{
					if (!this.HasNodeConnection(gridNode, GridGraph.hexagonNeighbourIndices[i]))
					{
						return true;
					}
				}
			}
			else
			{
				for (int j = 0; j < 4; j++)
				{
					if (!this.HasNodeConnection(gridNode, j))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001650E File Offset: 0x0001470E
		private void ErodeNode(GraphNode node)
		{
			if (node.Walkable && this.ErosionAnyFalseConnections(node))
			{
				node.Walkable = false;
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00016528 File Offset: 0x00014728
		private void ErodeNodeWithTagsInit(GraphNode node)
		{
			if (node.Walkable && this.ErosionAnyFalseConnections(node))
			{
				node.Tag = (uint)this.erosionFirstTag;
				return;
			}
			node.Tag = 0U;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00016550 File Offset: 0x00014750
		private void ErodeNodeWithTags(GraphNode node, int iteration)
		{
			GridNodeBase gridNodeBase = node as GridNodeBase;
			if (gridNodeBase.Walkable && (ulong)gridNodeBase.Tag >= (ulong)((long)this.erosionFirstTag) && (ulong)gridNodeBase.Tag < (ulong)((long)(this.erosionFirstTag + iteration)))
			{
				if (this.neighbours == NumNeighbours.Six)
				{
					for (int i = 0; i < 6; i++)
					{
						GridNodeBase neighbourAlongDirection = gridNodeBase.GetNeighbourAlongDirection(GridGraph.hexagonNeighbourIndices[i]);
						if (neighbourAlongDirection != null)
						{
							uint tag = neighbourAlongDirection.Tag;
							if ((ulong)tag > (ulong)((long)(this.erosionFirstTag + iteration)) || (ulong)tag < (ulong)((long)this.erosionFirstTag))
							{
								neighbourAlongDirection.Tag = (uint)(this.erosionFirstTag + iteration);
							}
						}
					}
					return;
				}
				for (int j = 0; j < 4; j++)
				{
					GridNodeBase neighbourAlongDirection2 = gridNodeBase.GetNeighbourAlongDirection(j);
					if (neighbourAlongDirection2 != null)
					{
						uint tag2 = neighbourAlongDirection2.Tag;
						if ((ulong)tag2 > (ulong)((long)(this.erosionFirstTag + iteration)) || (ulong)tag2 < (ulong)((long)this.erosionFirstTag))
						{
							neighbourAlongDirection2.Tag = (uint)(this.erosionFirstTag + iteration);
						}
					}
				}
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001663B File Offset: 0x0001483B
		public virtual void ErodeWalkableArea()
		{
			this.ErodeWalkableArea(0, 0, this.Width, this.Depth);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00016654 File Offset: 0x00014854
		public void ErodeWalkableArea(int xmin, int zmin, int xmax, int zmax)
		{
			if (this.erosionUseTags)
			{
				if (this.erodeIterations + this.erosionFirstTag > 31)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Too few tags available for ",
						this.erodeIterations.ToString(),
						" erode iterations and starting with tag ",
						this.erosionFirstTag.ToString(),
						" (erodeIterations+erosionFirstTag > 31)"
					}), this.active);
					return;
				}
				if (this.erosionFirstTag <= 0)
				{
					Debug.LogError("First erosion tag must be greater or equal to 1", this.active);
					return;
				}
			}
			if (this.erodeIterations == 0)
			{
				return;
			}
			IntRect intRect = new IntRect(xmin, zmin, xmax - 1, zmax - 1);
			List<GraphNode> nodesInRegion = this.GetNodesInRegion(intRect);
			int count = nodesInRegion.Count;
			for (int i = 0; i < this.erodeIterations; i++)
			{
				if (this.erosionUseTags)
				{
					if (i == 0)
					{
						for (int j = 0; j < count; j++)
						{
							this.ErodeNodeWithTagsInit(nodesInRegion[j]);
						}
					}
					else
					{
						for (int k = 0; k < count; k++)
						{
							this.ErodeNodeWithTags(nodesInRegion[k], i);
						}
					}
				}
				else
				{
					for (int l = 0; l < count; l++)
					{
						this.ErodeNode(nodesInRegion[l]);
					}
					for (int m = 0; m < count; m++)
					{
						this.CalculateConnections(nodesInRegion[m] as GridNodeBase);
					}
				}
			}
			ListPool<GraphNode>.Release(ref nodesInRegion);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000167B4 File Offset: 0x000149B4
		public virtual bool IsValidConnection(GridNodeBase node1, GridNodeBase node2)
		{
			if (!node1.Walkable || !node2.Walkable)
			{
				return false;
			}
			if (this.maxClimb <= 0f || this.collision.use2D)
			{
				return true;
			}
			if (this.transform.onlyTranslational)
			{
				return (float)Math.Abs(node1.position.y - node2.position.y) <= this.maxClimb * 1000f;
			}
			Vector3 vector = (Vector3)node1.position;
			Vector3 vector2 = (Vector3)node2.position;
			Vector3 vector3 = this.transform.WorldUpAtGraphPosition(vector);
			return Math.Abs(Vector3.Dot(vector3, vector) - Vector3.Dot(vector3, vector2)) <= this.maxClimb;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00016870 File Offset: 0x00014A70
		public void CalculateConnectionsForCellAndNeighbours(int x, int z)
		{
			this.CalculateConnections(x, z);
			for (int i = 0; i < 8; i++)
			{
				int num = x + this.neighbourXOffsets[i];
				int num2 = z + this.neighbourZOffsets[i];
				if ((num >= 0) & (num2 >= 0) & (num < this.width) & (num2 < this.depth))
				{
					this.CalculateConnections(num, num2);
				}
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000168D4 File Offset: 0x00014AD4
		[Obsolete("Use the instance function instead")]
		public static void CalculateConnections(GridNode node)
		{
			(AstarData.GetGraph(node) as GridGraph).CalculateConnections(node);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000168E8 File Offset: 0x00014AE8
		public virtual void CalculateConnections(GridNodeBase node)
		{
			int nodeInGridIndex = node.NodeInGridIndex;
			int num = nodeInGridIndex % this.width;
			int num2 = nodeInGridIndex / this.width;
			this.CalculateConnections(num, num2);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00016914 File Offset: 0x00014B14
		[Obsolete("Use CalculateConnections(x,z) or CalculateConnections(node) instead")]
		public virtual void CalculateConnections(int x, int z, GridNode node)
		{
			this.CalculateConnections(x, z);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00016920 File Offset: 0x00014B20
		public virtual void CalculateConnections(int x, int z)
		{
			GridNode gridNode = this.nodes[z * this.width + x];
			if (!gridNode.Walkable)
			{
				gridNode.ResetConnectionsInternal();
				return;
			}
			int nodeInGridIndex = gridNode.NodeInGridIndex;
			if (this.neighbours == NumNeighbours.Four || this.neighbours == NumNeighbours.Eight)
			{
				int num = 0;
				for (int i = 0; i < 4; i++)
				{
					int num2 = x + this.neighbourXOffsets[i];
					int num3 = z + this.neighbourZOffsets[i];
					if ((num2 >= 0) & (num3 >= 0) & (num2 < this.width) & (num3 < this.depth))
					{
						GridNode gridNode2 = this.nodes[nodeInGridIndex + this.neighbourOffsets[i]];
						if (this.IsValidConnection(gridNode, gridNode2))
						{
							num |= 1 << i;
						}
					}
				}
				int num4 = 0;
				if (this.neighbours == NumNeighbours.Eight)
				{
					if (this.cutCorners)
					{
						for (int j = 0; j < 4; j++)
						{
							if ((((num >> j) | (num >> j + 1) | (num >> j + 1 - 4)) & 1) != 0)
							{
								int num5 = j + 4;
								int num6 = x + this.neighbourXOffsets[num5];
								int num7 = z + this.neighbourZOffsets[num5];
								if ((num6 >= 0) & (num7 >= 0) & (num6 < this.width) & (num7 < this.depth))
								{
									GridNode gridNode3 = this.nodes[nodeInGridIndex + this.neighbourOffsets[num5]];
									if (this.IsValidConnection(gridNode, gridNode3))
									{
										num4 |= 1 << num5;
									}
								}
							}
						}
					}
					else
					{
						for (int k = 0; k < 4; k++)
						{
							if (((num >> k) & 1) != 0 && (((num >> k + 1) | (num >> k + 1 - 4)) & 1) != 0)
							{
								GridNode gridNode4 = this.nodes[nodeInGridIndex + this.neighbourOffsets[k + 4]];
								if (this.IsValidConnection(gridNode, gridNode4))
								{
									num4 |= 1 << k + 4;
								}
							}
						}
					}
				}
				gridNode.SetAllConnectionInternal(num | num4);
				return;
			}
			gridNode.ResetConnectionsInternal();
			for (int l = 0; l < GridGraph.hexagonNeighbourIndices.Length; l++)
			{
				int num8 = GridGraph.hexagonNeighbourIndices[l];
				int num9 = x + this.neighbourXOffsets[num8];
				int num10 = z + this.neighbourZOffsets[num8];
				if ((num9 >= 0) & (num10 >= 0) & (num9 < this.width) & (num10 < this.depth))
				{
					GridNode gridNode5 = this.nodes[nodeInGridIndex + this.neighbourOffsets[num8]];
					gridNode.SetConnectionInternal(num8, this.IsValidConnection(gridNode, gridNode5));
				}
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00016BA8 File Offset: 0x00014DA8
		public override void OnDrawGizmos(RetainedGizmos gizmos, bool drawNodes)
		{
			using (GraphGizmoHelper singleFrameGizmoHelper = gizmos.GetSingleFrameGizmoHelper(this.active))
			{
				int num;
				int num2;
				float num3;
				this.CalculateDimensions(out num, out num2, out num3);
				Bounds bounds = default(Bounds);
				bounds.SetMinMax(Vector3.zero, new Vector3((float)num, 0f, (float)num2));
				GraphTransform graphTransform = this.CalculateTransform();
				singleFrameGizmoHelper.builder.DrawWireCube(graphTransform, bounds, Color.white);
				int num4 = ((this.nodes != null) ? this.nodes.Length : (-1));
				if (this is LayerGridGraph)
				{
					num4 = (((this as LayerGridGraph).nodes != null) ? (this as LayerGridGraph).nodes.Length : (-1));
				}
				if (drawNodes && this.width * this.depth * this.LayerCount != num4)
				{
					Color color = new Color(1f, 1f, 1f, 0.2f);
					for (int i = 0; i < num2; i++)
					{
						singleFrameGizmoHelper.builder.DrawLine(graphTransform.Transform(new Vector3(0f, 0f, (float)i)), graphTransform.Transform(new Vector3((float)num, 0f, (float)i)), color);
					}
					for (int j = 0; j < num; j++)
					{
						singleFrameGizmoHelper.builder.DrawLine(graphTransform.Transform(new Vector3((float)j, 0f, 0f)), graphTransform.Transform(new Vector3((float)j, 0f, (float)num2)), color);
					}
				}
			}
			if (!drawNodes)
			{
				return;
			}
			GridNodeBase[] array = ArrayPool<GridNodeBase>.Claim(1024 * this.LayerCount);
			for (int k = this.width / 32; k >= 0; k--)
			{
				for (int l = this.depth / 32; l >= 0; l--)
				{
					int nodesInRegion = this.GetNodesInRegion(new IntRect(k * 32, l * 32, (k + 1) * 32 - 1, (l + 1) * 32 - 1), array);
					RetainedGizmos.Hasher hasher = new RetainedGizmos.Hasher(this.active);
					hasher.AddHash(this.showMeshOutline ? 1 : 0);
					hasher.AddHash(this.showMeshSurface ? 1 : 0);
					hasher.AddHash(this.showNodeConnections ? 1 : 0);
					for (int m = 0; m < nodesInRegion; m++)
					{
						hasher.HashNode(array[m]);
					}
					if (!gizmos.Draw(hasher))
					{
						using (GraphGizmoHelper gizmoHelper = gizmos.GetGizmoHelper(this.active, hasher))
						{
							if (this.showNodeConnections)
							{
								for (int n = 0; n < nodesInRegion; n++)
								{
									if (array[n].Walkable)
									{
										gizmoHelper.DrawConnections(array[n]);
									}
								}
							}
							if (this.showMeshSurface || this.showMeshOutline)
							{
								this.CreateNavmeshSurfaceVisualization(array, nodesInRegion, gizmoHelper);
							}
						}
					}
				}
			}
			ArrayPool<GridNodeBase>.Release(ref array, false);
			if (this.active.showUnwalkableNodes)
			{
				base.DrawUnwalkableNodes(this.nodeSize * 0.3f);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00016ED4 File Offset: 0x000150D4
		private void CreateNavmeshSurfaceVisualization(GridNodeBase[] nodes, int nodeCount, GraphGizmoHelper helper)
		{
			int num = 0;
			for (int i = 0; i < nodeCount; i++)
			{
				if (nodes[i].Walkable)
				{
					num++;
				}
			}
			int[] array;
			if (this.neighbours != NumNeighbours.Six)
			{
				RuntimeHelpers.InitializeArray(array = new int[4], fieldof(<PrivateImplementationDetails>.BAED642339816AFFB3FE8719792D0E4CE82F12DB72B7373D244EAA65445800FE).FieldHandle);
			}
			else
			{
				array = GridGraph.hexagonNeighbourIndices;
			}
			int[] array2 = array;
			float num2 = ((this.neighbours == NumNeighbours.Six) ? 0.333333f : 0.5f);
			int num3 = array2.Length - 2;
			int num4 = 3 * num3;
			Vector3[] array3 = ArrayPool<Vector3>.Claim(num * num4);
			Color[] array4 = ArrayPool<Color>.Claim(num * num4);
			int num5 = 0;
			for (int j = 0; j < nodeCount; j++)
			{
				GridNodeBase gridNodeBase = nodes[j];
				if (gridNodeBase.Walkable)
				{
					Color color = helper.NodeColor(gridNodeBase);
					if (color.a > 0.001f)
					{
						for (int k = 0; k < array2.Length; k++)
						{
							int num6 = array2[k];
							int num7 = array2[(k + 1) % array2.Length];
							GridNodeBase gridNodeBase2 = null;
							GridNodeBase neighbourAlongDirection = gridNodeBase.GetNeighbourAlongDirection(num6);
							if (neighbourAlongDirection != null && this.neighbours != NumNeighbours.Six)
							{
								gridNodeBase2 = neighbourAlongDirection.GetNeighbourAlongDirection(num7);
							}
							GridNodeBase neighbourAlongDirection2 = gridNodeBase.GetNeighbourAlongDirection(num7);
							if (neighbourAlongDirection2 != null && gridNodeBase2 == null && this.neighbours != NumNeighbours.Six)
							{
								gridNodeBase2 = neighbourAlongDirection2.GetNeighbourAlongDirection(num6);
							}
							Vector3 vector = new Vector3((float)gridNodeBase.XCoordinateInGrid + 0.5f, 0f, (float)gridNodeBase.ZCoordinateInGrid + 0.5f);
							vector.x += (float)(this.neighbourXOffsets[num6] + this.neighbourXOffsets[num7]) * num2;
							vector.z += (float)(this.neighbourZOffsets[num6] + this.neighbourZOffsets[num7]) * num2;
							vector.y += this.transform.InverseTransform((Vector3)gridNodeBase.position).y;
							if (neighbourAlongDirection != null)
							{
								vector.y += this.transform.InverseTransform((Vector3)neighbourAlongDirection.position).y;
							}
							if (neighbourAlongDirection2 != null)
							{
								vector.y += this.transform.InverseTransform((Vector3)neighbourAlongDirection2.position).y;
							}
							if (gridNodeBase2 != null)
							{
								vector.y += this.transform.InverseTransform((Vector3)gridNodeBase2.position).y;
							}
							vector.y /= 1f + ((neighbourAlongDirection != null) ? 1f : 0f) + ((neighbourAlongDirection2 != null) ? 1f : 0f) + ((gridNodeBase2 != null) ? 1f : 0f);
							vector = this.transform.Transform(vector);
							array3[num5 + k] = vector;
						}
						if (this.neighbours == NumNeighbours.Six)
						{
							array3[num5 + 6] = array3[num5];
							array3[num5 + 7] = array3[num5 + 2];
							array3[num5 + 8] = array3[num5 + 3];
							array3[num5 + 9] = array3[num5];
							array3[num5 + 10] = array3[num5 + 3];
							array3[num5 + 11] = array3[num5 + 5];
						}
						else
						{
							array3[num5 + 4] = array3[num5];
							array3[num5 + 5] = array3[num5 + 2];
						}
						for (int l = 0; l < num4; l++)
						{
							array4[num5 + l] = color;
						}
						for (int m = 0; m < array2.Length; m++)
						{
							GridNodeBase neighbourAlongDirection3 = gridNodeBase.GetNeighbourAlongDirection(array2[(m + 1) % array2.Length]);
							if (neighbourAlongDirection3 == null || (this.showMeshOutline && gridNodeBase.NodeInGridIndex < neighbourAlongDirection3.NodeInGridIndex))
							{
								helper.builder.DrawLine(array3[num5 + m], array3[num5 + (m + 1) % array2.Length], (neighbourAlongDirection3 == null) ? Color.black : color);
							}
						}
						num5 += num4;
					}
				}
			}
			if (this.showMeshSurface)
			{
				helper.DrawTriangles(array3, array4, num5 * num3 / num4);
			}
			ArrayPool<Vector3>.Release(ref array3, false);
			ArrayPool<Color>.Release(ref array4, false);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001730C File Offset: 0x0001550C
		public IntRect GetRectFromBounds(Bounds bounds)
		{
			bounds = this.transform.InverseTransform(bounds);
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			int num = Mathf.RoundToInt(min.x - 0.5f);
			int num2 = Mathf.RoundToInt(max.x - 0.5f);
			int num3 = Mathf.RoundToInt(min.z - 0.5f);
			int num4 = Mathf.RoundToInt(max.z - 0.5f);
			IntRect intRect = new IntRect(num, num3, num2, num4);
			IntRect intRect2 = new IntRect(0, 0, this.width - 1, this.depth - 1);
			return IntRect.Intersection(intRect, intRect2);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000173A8 File Offset: 0x000155A8
		[Obsolete("This method has been renamed to GetNodesInRegion", true)]
		public List<GraphNode> GetNodesInArea(Bounds bounds)
		{
			return this.GetNodesInRegion(bounds);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000173B1 File Offset: 0x000155B1
		[Obsolete("This method has been renamed to GetNodesInRegion", true)]
		public List<GraphNode> GetNodesInArea(GraphUpdateShape shape)
		{
			return this.GetNodesInRegion(shape);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000173BA File Offset: 0x000155BA
		[Obsolete("This method has been renamed to GetNodesInRegion", true)]
		public List<GraphNode> GetNodesInArea(Bounds bounds, GraphUpdateShape shape)
		{
			return this.GetNodesInRegion(bounds, shape);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000173C4 File Offset: 0x000155C4
		public List<GraphNode> GetNodesInRegion(Bounds bounds)
		{
			return this.GetNodesInRegion(bounds, null);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000173CE File Offset: 0x000155CE
		public List<GraphNode> GetNodesInRegion(GraphUpdateShape shape)
		{
			return this.GetNodesInRegion(shape.GetBounds(), shape);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000173E0 File Offset: 0x000155E0
		protected virtual List<GraphNode> GetNodesInRegion(Bounds bounds, GraphUpdateShape shape)
		{
			IntRect rectFromBounds = this.GetRectFromBounds(bounds);
			if (this.nodes == null || !rectFromBounds.IsValid() || this.nodes.Length != this.width * this.depth)
			{
				return ListPool<GraphNode>.Claim();
			}
			List<GraphNode> list = ListPool<GraphNode>.Claim(rectFromBounds.Width * rectFromBounds.Height);
			for (int i = rectFromBounds.xmin; i <= rectFromBounds.xmax; i++)
			{
				for (int j = rectFromBounds.ymin; j <= rectFromBounds.ymax; j++)
				{
					int num = j * this.width + i;
					GraphNode graphNode = this.nodes[num];
					if (bounds.Contains((Vector3)graphNode.position) && (shape == null || shape.Contains((Vector3)graphNode.position)))
					{
						list.Add(graphNode);
					}
				}
			}
			return list;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000174B0 File Offset: 0x000156B0
		public virtual List<GraphNode> GetNodesInRegion(IntRect rect)
		{
			IntRect intRect = new IntRect(0, 0, this.width - 1, this.depth - 1);
			rect = IntRect.Intersection(rect, intRect);
			if (this.nodes == null || !rect.IsValid() || this.nodes.Length != this.width * this.depth)
			{
				return ListPool<GraphNode>.Claim(0);
			}
			List<GraphNode> list = ListPool<GraphNode>.Claim(rect.Width * rect.Height);
			for (int i = rect.ymin; i <= rect.ymax; i++)
			{
				int num = i * this.Width;
				for (int j = rect.xmin; j <= rect.xmax; j++)
				{
					list.Add(this.nodes[num + j]);
				}
			}
			return list;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00017570 File Offset: 0x00015770
		public virtual int GetNodesInRegion(IntRect rect, GridNodeBase[] buffer)
		{
			IntRect intRect = new IntRect(0, 0, this.width - 1, this.depth - 1);
			rect = IntRect.Intersection(rect, intRect);
			if (this.nodes == null || !rect.IsValid() || this.nodes.Length != this.width * this.depth)
			{
				return 0;
			}
			if (buffer.Length < rect.Width * rect.Height)
			{
				throw new ArgumentException("Buffer is too small");
			}
			int num = 0;
			int i = rect.ymin;
			while (i <= rect.ymax)
			{
				Array.Copy(this.nodes, i * this.Width + rect.xmin, buffer, num, rect.Width);
				i++;
				num += rect.Width;
			}
			return num;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001762E File Offset: 0x0001582E
		public virtual GridNodeBase GetNode(int x, int z)
		{
			if (x < 0 || z < 0 || x >= this.width || z >= this.depth)
			{
				return null;
			}
			return this.nodes[x + z * this.width];
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001765D File Offset: 0x0001585D
		GraphUpdateThreading IUpdatableGraph.CanUpdateAsync(GraphUpdateObject o)
		{
			return GraphUpdateThreading.UnityThread;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00017660 File Offset: 0x00015860
		void IUpdatableGraph.UpdateAreaInit(GraphUpdateObject o)
		{
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00017662 File Offset: 0x00015862
		void IUpdatableGraph.UpdateAreaPost(GraphUpdateObject o)
		{
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00017664 File Offset: 0x00015864
		protected void CalculateAffectedRegions(GraphUpdateObject o, out IntRect originalRect, out IntRect affectRect, out IntRect physicsRect, out bool willChangeWalkability, out int erosion)
		{
			Bounds bounds = this.transform.InverseTransform(o.bounds);
			Vector3 vector = bounds.min;
			Vector3 vector2 = bounds.max;
			int num = Mathf.RoundToInt(vector.x - 0.5f);
			int num2 = Mathf.RoundToInt(vector2.x - 0.5f);
			int num3 = Mathf.RoundToInt(vector.z - 0.5f);
			int num4 = Mathf.RoundToInt(vector2.z - 0.5f);
			originalRect = new IntRect(num, num3, num2, num4);
			affectRect = originalRect;
			physicsRect = originalRect;
			erosion = (o.updateErosion ? this.erodeIterations : 0);
			willChangeWalkability = o.updatePhysics || o.modifyWalkability;
			if (o.updatePhysics && !o.modifyWalkability && this.collision.collisionCheck)
			{
				Vector3 vector3 = new Vector3(this.collision.diameter, 0f, this.collision.diameter) * 0.5f;
				vector -= vector3 * 1.02f;
				vector2 += vector3 * 1.02f;
				physicsRect = new IntRect(Mathf.RoundToInt(vector.x - 0.5f), Mathf.RoundToInt(vector.z - 0.5f), Mathf.RoundToInt(vector2.x - 0.5f), Mathf.RoundToInt(vector2.z - 0.5f));
				affectRect = IntRect.Union(physicsRect, affectRect);
			}
			if (willChangeWalkability || erosion > 0)
			{
				affectRect = affectRect.Expand(erosion + 1);
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00017830 File Offset: 0x00015A30
		void IUpdatableGraph.UpdateArea(GraphUpdateObject o)
		{
			if (this.nodes == null || this.nodes.Length != this.width * this.depth)
			{
				Debug.LogWarning("The Grid Graph is not scanned, cannot update area");
				return;
			}
			IntRect intRect;
			IntRect intRect2;
			IntRect intRect3;
			bool flag;
			int num;
			this.CalculateAffectedRegions(o, out intRect, out intRect2, out intRect3, out flag, out num);
			IntRect intRect4 = new IntRect(0, 0, this.width - 1, this.depth - 1);
			IntRect intRect5 = IntRect.Intersection(intRect2, intRect4);
			for (int i = intRect5.ymin; i <= intRect5.ymax; i++)
			{
				for (int j = intRect5.xmin; j <= intRect5.xmax; j++)
				{
					o.WillUpdateNode(this.nodes[i * this.width + j]);
				}
			}
			if (o.updatePhysics && !o.modifyWalkability)
			{
				this.collision.Initialize(this.transform, this.nodeSize);
				intRect5 = IntRect.Intersection(intRect3, intRect4);
				for (int k = intRect5.ymin; k <= intRect5.ymax; k++)
				{
					for (int l = intRect5.xmin; l <= intRect5.xmax; l++)
					{
						this.RecalculateCell(l, k, o.resetPenaltyOnPhysics, false);
					}
				}
			}
			intRect5 = IntRect.Intersection(intRect, intRect4);
			for (int m = intRect5.ymin; m <= intRect5.ymax; m++)
			{
				for (int n = intRect5.xmin; n <= intRect5.xmax; n++)
				{
					int num2 = m * this.width + n;
					GridNode gridNode = this.nodes[num2];
					if (o.bounds.Contains((Vector3)gridNode.position))
					{
						if (flag)
						{
							gridNode.Walkable = gridNode.WalkableErosion;
							o.Apply(gridNode);
							gridNode.WalkableErosion = gridNode.Walkable;
						}
						else
						{
							o.Apply(gridNode);
						}
					}
				}
			}
			if (flag && num == 0)
			{
				intRect5 = IntRect.Intersection(intRect2, intRect4);
				for (int num3 = intRect5.xmin; num3 <= intRect5.xmax; num3++)
				{
					for (int num4 = intRect5.ymin; num4 <= intRect5.ymax; num4++)
					{
						this.CalculateConnections(num3, num4);
					}
				}
				return;
			}
			if (flag && num > 0)
			{
				IntRect intRect6 = IntRect.Union(intRect, intRect3).Expand(num);
				IntRect intRect7 = intRect6.Expand(num);
				intRect6 = IntRect.Intersection(intRect6, intRect4);
				intRect7 = IntRect.Intersection(intRect7, intRect4);
				for (int num5 = intRect7.xmin; num5 <= intRect7.xmax; num5++)
				{
					for (int num6 = intRect7.ymin; num6 <= intRect7.ymax; num6++)
					{
						int num7 = num6 * this.width + num5;
						GridNode gridNode2 = this.nodes[num7];
						bool walkable = gridNode2.Walkable;
						gridNode2.Walkable = gridNode2.WalkableErosion;
						if (!intRect6.Contains(num5, num6))
						{
							gridNode2.TmpWalkable = walkable;
						}
					}
				}
				for (int num8 = intRect7.xmin; num8 <= intRect7.xmax; num8++)
				{
					for (int num9 = intRect7.ymin; num9 <= intRect7.ymax; num9++)
					{
						this.CalculateConnections(num8, num9);
					}
				}
				this.ErodeWalkableArea(intRect7.xmin, intRect7.ymin, intRect7.xmax + 1, intRect7.ymax + 1);
				for (int num10 = intRect7.xmin; num10 <= intRect7.xmax; num10++)
				{
					for (int num11 = intRect7.ymin; num11 <= intRect7.ymax; num11++)
					{
						if (!intRect6.Contains(num10, num11))
						{
							int num12 = num11 * this.width + num10;
							GridNode gridNode3 = this.nodes[num12];
							gridNode3.Walkable = gridNode3.TmpWalkable;
						}
					}
				}
				for (int num13 = intRect7.xmin; num13 <= intRect7.xmax; num13++)
				{
					for (int num14 = intRect7.ymin; num14 <= intRect7.ymax; num14++)
					{
						this.CalculateConnections(num13, num14);
					}
				}
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00017C38 File Offset: 0x00015E38
		public bool Linecast(Vector3 from, Vector3 to)
		{
			GraphHitInfo graphHitInfo;
			return this.Linecast(from, to, null, out graphHitInfo);
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00017C50 File Offset: 0x00015E50
		public bool Linecast(Vector3 from, Vector3 to, GraphNode hint)
		{
			GraphHitInfo graphHitInfo;
			return this.Linecast(from, to, hint, out graphHitInfo);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00017C68 File Offset: 0x00015E68
		public bool Linecast(Vector3 from, Vector3 to, GraphNode hint, out GraphHitInfo hit)
		{
			return this.Linecast(from, to, hint, out hit, null);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00017C76 File Offset: 0x00015E76
		protected static float CrossMagnitude(Vector2 a, Vector2 b)
		{
			return a.x * b.y - b.x * a.y;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00017C93 File Offset: 0x00015E93
		protected static long CrossMagnitude(Int2 a, Int2 b)
		{
			return (long)a.x * (long)b.y - (long)b.x * (long)a.y;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00017CB4 File Offset: 0x00015EB4
		protected bool ClipLineSegmentToBounds(Vector3 a, Vector3 b, out Vector3 outA, out Vector3 outB)
		{
			if (a.x < 0f || a.z < 0f || a.x > (float)this.width || a.z > (float)this.depth || b.x < 0f || b.z < 0f || b.x > (float)this.width || b.z > (float)this.depth)
			{
				Vector3 vector = new Vector3(0f, 0f, 0f);
				Vector3 vector2 = new Vector3(0f, 0f, (float)this.depth);
				Vector3 vector3 = new Vector3((float)this.width, 0f, (float)this.depth);
				Vector3 vector4 = new Vector3((float)this.width, 0f, 0f);
				int num = 0;
				bool flag;
				Vector3 vector5 = VectorMath.SegmentIntersectionPointXZ(a, b, vector, vector2, out flag);
				if (flag)
				{
					num++;
					if (!VectorMath.RightOrColinearXZ(vector, vector2, a))
					{
						a = vector5;
					}
					else
					{
						b = vector5;
					}
				}
				vector5 = VectorMath.SegmentIntersectionPointXZ(a, b, vector2, vector3, out flag);
				if (flag)
				{
					num++;
					if (!VectorMath.RightOrColinearXZ(vector2, vector3, a))
					{
						a = vector5;
					}
					else
					{
						b = vector5;
					}
				}
				vector5 = VectorMath.SegmentIntersectionPointXZ(a, b, vector3, vector4, out flag);
				if (flag)
				{
					num++;
					if (!VectorMath.RightOrColinearXZ(vector3, vector4, a))
					{
						a = vector5;
					}
					else
					{
						b = vector5;
					}
				}
				vector5 = VectorMath.SegmentIntersectionPointXZ(a, b, vector4, vector, out flag);
				if (flag)
				{
					num++;
					if (!VectorMath.RightOrColinearXZ(vector4, vector, a))
					{
						a = vector5;
					}
					else
					{
						b = vector5;
					}
				}
				if (num == 0)
				{
					outA = Vector3.zero;
					outB = Vector3.zero;
					return false;
				}
			}
			outA = a;
			outB = b;
			return true;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00017E70 File Offset: 0x00016070
		public bool Linecast(Vector3 from, Vector3 to, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace)
		{
			return this.Linecast(from, to, out hit, trace, null);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00017E80 File Offset: 0x00016080
		public bool Linecast(Vector3 from, Vector3 to, out GraphHitInfo hit, List<GraphNode> trace, Func<GraphNode, bool> filter)
		{
			hit = default(GraphHitInfo);
			hit.origin = from;
			Vector3 vector = this.transform.InverseTransform(from);
			Vector3 vector2 = this.transform.InverseTransform(to);
			if (!this.ClipLineSegmentToBounds(vector, vector2, out vector, out vector2))
			{
				hit.point = to;
				return false;
			}
			GridNodeBase gridNodeBase = base.GetNearest(this.transform.Transform(vector), NNConstraint.None).node as GridNodeBase;
			GridNodeBase gridNodeBase2 = base.GetNearest(this.transform.Transform(vector2), NNConstraint.None).node as GridNodeBase;
			if (gridNodeBase != null && (!gridNodeBase.Walkable || (filter != null && !filter(gridNodeBase))))
			{
				hit.node = gridNodeBase;
				hit.point = this.transform.Transform(vector);
				hit.tangentOrigin = hit.point;
				return true;
			}
			Vector2 vector3 = new Vector2(vector.x - 0.5f, vector.z - 0.5f);
			Vector2 vector4 = new Vector2(vector2.x - 0.5f, vector2.z - 0.5f);
			if (gridNodeBase == null || gridNodeBase2 == null)
			{
				hit.node = null;
				hit.point = from;
				return true;
			}
			Vector2 vector5 = vector4 - vector3;
			Vector2 vector6 = new Vector2(Mathf.Sign(vector5.x), Mathf.Sign(vector5.y));
			float num = GridGraph.CrossMagnitude(vector5, vector6) * 0.5f;
			int num2 = ((vector5.y >= 0f) ? 0 : 3) ^ ((vector5.x >= 0f) ? 0 : 1);
			int num3 = (num2 + 1) & 3;
			int num4 = (num2 + 2) & 3;
			GridNodeBase gridNodeBase3 = gridNodeBase;
			while (gridNodeBase3.NodeInGridIndex != gridNodeBase2.NodeInGridIndex)
			{
				if (trace != null)
				{
					trace.Add(gridNodeBase3);
				}
				Vector2 vector7 = new Vector2((float)gridNodeBase3.XCoordinateInGrid, (float)gridNodeBase3.ZCoordinateInGrid);
				int num5 = ((GridGraph.CrossMagnitude(vector5, vector7 - vector3) + num < 0f) ? num4 : num3);
				GridNodeBase neighbourAlongDirection = gridNodeBase3.GetNeighbourAlongDirection(num5);
				if (neighbourAlongDirection == null || (filter != null && !filter(neighbourAlongDirection)))
				{
					Vector2 vector8 = new Vector2((float)this.neighbourXOffsets[num5], (float)this.neighbourZOffsets[num5]);
					Vector2 vector9 = new Vector2((float)this.neighbourXOffsets[(num5 - 1 + 4) & 3], (float)this.neighbourZOffsets[(num5 - 1 + 4) & 3]);
					Vector2 vector10 = new Vector2((float)this.neighbourXOffsets[(num5 + 1) & 3], (float)this.neighbourZOffsets[(num5 + 1) & 3]);
					Vector2 vector11 = vector7 + (vector8 + vector9) * 0.5f;
					Vector2 vector12 = VectorMath.LineIntersectionPoint(vector11, vector11 + vector10, vector3, vector4);
					Vector3 vector13 = this.transform.InverseTransform((Vector3)gridNodeBase3.position);
					Vector3 vector14 = new Vector3(vector12.x + 0.5f, vector13.y, vector12.y + 0.5f);
					Vector3 vector15 = new Vector3(vector11.x + 0.5f, vector13.y, vector11.y + 0.5f);
					hit.point = this.transform.Transform(vector14);
					hit.tangentOrigin = this.transform.Transform(vector15);
					hit.tangent = this.transform.TransformVector(new Vector3(vector10.x, 0f, vector10.y));
					hit.node = gridNodeBase3;
					return true;
				}
				gridNodeBase3 = neighbourAlongDirection;
			}
			if (trace != null)
			{
				trace.Add(gridNodeBase3);
			}
			if (gridNodeBase3 == gridNodeBase2)
			{
				hit.point = to;
				hit.node = gridNodeBase3;
				return false;
			}
			hit.point = (Vector3)gridNodeBase3.position;
			hit.tangentOrigin = hit.point;
			return true;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00018234 File Offset: 0x00016434
		public bool SnappedLinecast(Vector3 from, Vector3 to, GraphNode hint, out GraphHitInfo hit)
		{
			return this.Linecast((Vector3)base.GetNearest(from, NNConstraint.None).node.position, (Vector3)base.GetNearest(to, NNConstraint.None).node.position, hint, out hit);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00018280 File Offset: 0x00016480
		public bool Linecast(GridNodeBase fromNode, GridNodeBase toNode, Func<GraphNode, bool> filter = null)
		{
			Int2 @int = new Int2(toNode.XCoordinateInGrid - fromNode.XCoordinateInGrid, toNode.ZCoordinateInGrid - fromNode.ZCoordinateInGrid);
			long num = GridGraph.CrossMagnitude(@int, new Int2(Math.Sign(@int.x), Math.Sign(@int.y)));
			int num2 = 0;
			if (@int.x <= 0 && @int.y > 0)
			{
				num2 = 1;
			}
			else if (@int.x < 0 && @int.y <= 0)
			{
				num2 = 2;
			}
			else if (@int.x >= 0 && @int.y < 0)
			{
				num2 = 3;
			}
			int num3 = (num2 + 1) & 3;
			int num4 = (num2 + 2) & 3;
			int num5 = ((@int.x != 0 && @int.y != 0) ? (4 + ((num2 + 1) & 3)) : (-1));
			Int2 int2 = new Int2(0, 0);
			if (filter != null && fromNode != null && !filter(fromNode))
			{
				fromNode = null;
			}
			while (fromNode != null && fromNode.NodeInGridIndex != toNode.NodeInGridIndex)
			{
				long num6 = GridGraph.CrossMagnitude(@int, int2) * 2L + num;
				int num7 = ((num6 < 0L) ? num4 : num3);
				if (num6 == 0L && num5 != -1)
				{
					num7 = num5;
				}
				fromNode = fromNode.GetNeighbourAlongDirection(num7);
				if (filter != null && fromNode != null && !filter(fromNode))
				{
					fromNode = null;
				}
				int2 += new Int2(this.neighbourXOffsets[num7], this.neighbourZOffsets[num7]);
			}
			return fromNode != toNode;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x000183D0 File Offset: 0x000165D0
		public bool CheckConnection(GridNode node, int dir)
		{
			if (this.neighbours == NumNeighbours.Eight || this.neighbours == NumNeighbours.Six || dir < 4)
			{
				return this.HasNodeConnection(node, dir);
			}
			int num = (dir - 4 - 1) & 3;
			int num2 = (dir - 4 + 1) & 3;
			if (!this.HasNodeConnection(node, num) || !this.HasNodeConnection(node, num2))
			{
				return false;
			}
			GridNode gridNode = this.nodes[node.NodeInGridIndex + this.neighbourOffsets[num]];
			GridNode gridNode2 = this.nodes[node.NodeInGridIndex + this.neighbourOffsets[num2]];
			return gridNode.Walkable && gridNode2.Walkable && this.HasNodeConnection(gridNode2, num) && this.HasNodeConnection(gridNode, num2);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001847C File Offset: 0x0001667C
		protected override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			if (this.nodes == null)
			{
				ctx.writer.Write(-1);
				return;
			}
			ctx.writer.Write(this.nodes.Length);
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i].SerializeNode(ctx);
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000184D4 File Offset: 0x000166D4
		protected override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.nodes = null;
				return;
			}
			this.nodes = new GridNode[num];
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i] = new GridNode(this.active);
				this.nodes[i].DeserializeNode(ctx);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001853C File Offset: 0x0001673C
		protected override void DeserializeSettingsCompatibility(GraphSerializationContext ctx)
		{
			base.DeserializeSettingsCompatibility(ctx);
			this.aspectRatio = ctx.reader.ReadSingle();
			this.rotation = ctx.DeserializeVector3();
			this.center = ctx.DeserializeVector3();
			this.unclampedSize = ctx.DeserializeVector3();
			this.nodeSize = ctx.reader.ReadSingle();
			this.collision.DeserializeSettingsCompatibility(ctx);
			this.maxClimb = ctx.reader.ReadSingle();
			ctx.reader.ReadInt32();
			this.maxSlope = ctx.reader.ReadSingle();
			this.erodeIterations = ctx.reader.ReadInt32();
			this.erosionUseTags = ctx.reader.ReadBoolean();
			this.erosionFirstTag = ctx.reader.ReadInt32();
			ctx.reader.ReadBoolean();
			this.neighbours = (NumNeighbours)ctx.reader.ReadInt32();
			this.cutCorners = ctx.reader.ReadBoolean();
			this.penaltyPosition = ctx.reader.ReadBoolean();
			this.penaltyPositionFactor = ctx.reader.ReadSingle();
			this.penaltyAngle = ctx.reader.ReadBoolean();
			this.penaltyAngleFactor = ctx.reader.ReadSingle();
			this.penaltyAnglePower = ctx.reader.ReadSingle();
			this.isometricAngle = ctx.reader.ReadSingle();
			this.uniformEdgeCosts = ctx.reader.ReadBoolean();
			this.useJumpPointSearch = ctx.reader.ReadBoolean();
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x000186C0 File Offset: 0x000168C0
		protected override void PostDeserialization(GraphSerializationContext ctx)
		{
			this.UpdateTransform();
			this.SetUpOffsetsAndCosts();
			GridNode.SetGridGraph((int)this.graphIndex, this);
			if (this.nodes == null || this.nodes.Length == 0)
			{
				return;
			}
			if (this.width * this.depth != this.nodes.Length)
			{
				Debug.LogError("Node data did not match with bounds data. Probably a change to the bounds/width/depth data was made after scanning the graph just prior to saving it. Nodes will be discarded");
				this.nodes = new GridNode[0];
				return;
			}
			for (int i = 0; i < this.depth; i++)
			{
				for (int j = 0; j < this.width; j++)
				{
					GridNode gridNode = this.nodes[i * this.width + j];
					if (gridNode == null)
					{
						Debug.LogError("Deserialization Error : Couldn't cast the node to the appropriate type - GridGenerator");
						return;
					}
					gridNode.NodeInGridIndex = i * this.width + j;
				}
			}
		}

		// Token: 0x0400029C RID: 668
		[JsonMember]
		public InspectorGridMode inspectorGridMode;

		// Token: 0x0400029D RID: 669
		[JsonMember]
		public InspectorGridHexagonNodeSize inspectorHexagonSizeMode;

		// Token: 0x0400029E RID: 670
		public int width;

		// Token: 0x0400029F RID: 671
		public int depth;

		// Token: 0x040002A0 RID: 672
		[JsonMember]
		public float aspectRatio = 1f;

		// Token: 0x040002A1 RID: 673
		[JsonMember]
		public float isometricAngle;

		// Token: 0x040002A2 RID: 674
		public static readonly float StandardIsometricAngle = 90f - Mathf.Atan(1f / Mathf.Sqrt(2f)) * 57.29578f;

		// Token: 0x040002A3 RID: 675
		public static readonly float StandardDimetricAngle = Mathf.Acos(0.5f) * 57.29578f;

		// Token: 0x040002A4 RID: 676
		[JsonMember]
		public bool uniformEdgeCosts;

		// Token: 0x040002A5 RID: 677
		[JsonMember]
		public Vector3 rotation;

		// Token: 0x040002A6 RID: 678
		[JsonMember]
		public Vector3 center;

		// Token: 0x040002A7 RID: 679
		[JsonMember]
		public Vector2 unclampedSize;

		// Token: 0x040002A8 RID: 680
		[JsonMember]
		public float nodeSize = 1f;

		// Token: 0x040002A9 RID: 681
		[JsonMember]
		public GraphCollision collision;

		// Token: 0x040002AA RID: 682
		[JsonMember]
		public float maxClimb = 0.4f;

		// Token: 0x040002AB RID: 683
		[JsonMember]
		public float maxSlope = 90f;

		// Token: 0x040002AC RID: 684
		[JsonMember]
		public int erodeIterations;

		// Token: 0x040002AD RID: 685
		[JsonMember]
		public bool erosionUseTags;

		// Token: 0x040002AE RID: 686
		[JsonMember]
		public int erosionFirstTag = 1;

		// Token: 0x040002AF RID: 687
		[JsonMember]
		public NumNeighbours neighbours = NumNeighbours.Eight;

		// Token: 0x040002B0 RID: 688
		[JsonMember]
		public bool cutCorners = true;

		// Token: 0x040002B1 RID: 689
		[JsonMember]
		public float penaltyPositionOffset;

		// Token: 0x040002B2 RID: 690
		[JsonMember]
		public bool penaltyPosition;

		// Token: 0x040002B3 RID: 691
		[JsonMember]
		public float penaltyPositionFactor = 1f;

		// Token: 0x040002B4 RID: 692
		[JsonMember]
		public bool penaltyAngle;

		// Token: 0x040002B5 RID: 693
		[JsonMember]
		public float penaltyAngleFactor = 100f;

		// Token: 0x040002B6 RID: 694
		[JsonMember]
		public float penaltyAnglePower = 1f;

		// Token: 0x040002B7 RID: 695
		[JsonMember]
		public bool useJumpPointSearch;

		// Token: 0x040002B8 RID: 696
		[JsonMember]
		public bool showMeshOutline = true;

		// Token: 0x040002B9 RID: 697
		[JsonMember]
		public bool showNodeConnections;

		// Token: 0x040002BA RID: 698
		[JsonMember]
		public bool showMeshSurface = true;

		// Token: 0x040002BB RID: 699
		[JsonMember]
		public GridGraph.TextureData textureData = new GridGraph.TextureData();

		// Token: 0x040002BD RID: 701
		[NonSerialized]
		public readonly int[] neighbourOffsets = new int[8];

		// Token: 0x040002BE RID: 702
		[NonSerialized]
		public readonly uint[] neighbourCosts = new uint[8];

		// Token: 0x040002BF RID: 703
		[NonSerialized]
		public readonly int[] neighbourXOffsets = new int[8];

		// Token: 0x040002C0 RID: 704
		[NonSerialized]
		public readonly int[] neighbourZOffsets = new int[8];

		// Token: 0x040002C1 RID: 705
		internal static readonly int[] hexagonNeighbourIndices = new int[] { 0, 1, 5, 2, 3, 7 };

		// Token: 0x040002C2 RID: 706
		public const int getNearestForceOverlap = 2;

		// Token: 0x040002C3 RID: 707
		public GridNode[] nodes;

		// Token: 0x02000108 RID: 264
		public class TextureData
		{
			// Token: 0x06000A02 RID: 2562 RVA: 0x0003EC84 File Offset: 0x0003CE84
			public void Initialize()
			{
				if (this.enabled && this.source != null)
				{
					for (int i = 0; i < this.channels.Length; i++)
					{
						if (this.channels[i] != GridGraph.TextureData.ChannelUse.None)
						{
							try
							{
								this.data = this.source.GetPixels32();
								break;
							}
							catch (UnityException ex)
							{
								Debug.LogWarning(ex.ToString());
								this.data = null;
								break;
							}
						}
					}
				}
			}

			// Token: 0x06000A03 RID: 2563 RVA: 0x0003ECFC File Offset: 0x0003CEFC
			public void Apply(GridNode node, int x, int z)
			{
				if (this.enabled && this.data != null && x < this.source.width && z < this.source.height)
				{
					Color32 color = this.data[z * this.source.width + x];
					if (this.channels[0] != GridGraph.TextureData.ChannelUse.None)
					{
						this.ApplyChannel(node, x, z, (int)color.r, this.channels[0], this.factors[0]);
					}
					if (this.channels[1] != GridGraph.TextureData.ChannelUse.None)
					{
						this.ApplyChannel(node, x, z, (int)color.g, this.channels[1], this.factors[1]);
					}
					if (this.channels[2] != GridGraph.TextureData.ChannelUse.None)
					{
						this.ApplyChannel(node, x, z, (int)color.b, this.channels[2], this.factors[2]);
					}
					node.WalkableErosion = node.Walkable;
				}
			}

			// Token: 0x06000A04 RID: 2564 RVA: 0x0003EDE4 File Offset: 0x0003CFE4
			private void ApplyChannel(GridNode node, int x, int z, int value, GridGraph.TextureData.ChannelUse channelUse, float factor)
			{
				switch (channelUse)
				{
				case GridGraph.TextureData.ChannelUse.Penalty:
					node.Penalty += (uint)Mathf.RoundToInt((float)value * factor);
					return;
				case GridGraph.TextureData.ChannelUse.Position:
					node.position = GridNode.GetGridGraph(node.GraphIndex).GraphPointToWorld(x, z, (float)value);
					return;
				case GridGraph.TextureData.ChannelUse.WalkablePenalty:
					if (value == 0)
					{
						node.Walkable = false;
						return;
					}
					node.Penalty += (uint)Mathf.RoundToInt((float)(value - 1) * factor);
					return;
				default:
					return;
				}
			}

			// Token: 0x0400064A RID: 1610
			public bool enabled;

			// Token: 0x0400064B RID: 1611
			public Texture2D source;

			// Token: 0x0400064C RID: 1612
			public float[] factors = new float[3];

			// Token: 0x0400064D RID: 1613
			public GridGraph.TextureData.ChannelUse[] channels = new GridGraph.TextureData.ChannelUse[3];

			// Token: 0x0400064E RID: 1614
			private Color32[] data;

			// Token: 0x02000160 RID: 352
			public enum ChannelUse
			{
				// Token: 0x040007C6 RID: 1990
				None,
				// Token: 0x040007C7 RID: 1991
				Penalty,
				// Token: 0x040007C8 RID: 1992
				Position,
				// Token: 0x040007C9 RID: 1993
				WalkablePenalty
			}
		}
	}
}

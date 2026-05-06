using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200005A RID: 90
	[Preserve]
	public class LayerGridGraph : GridGraph, IUpdatableGraph
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x000187D6 File Offset: 0x000169D6
		protected override void OnDestroy()
		{
			base.OnDestroy();
			this.RemoveGridGraphFromStatic();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000187E4 File Offset: 0x000169E4
		private void RemoveGridGraphFromStatic()
		{
			LevelGridNode.SetGridGraph(this.active.data.GetGraphIndex(this), null);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x000187FD File Offset: 0x000169FD
		public override bool uniformWidthDepthGrid
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00018800 File Offset: 0x00016A00
		public override int LayerCount
		{
			get
			{
				return this.layerCount;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00018808 File Offset: 0x00016A08
		public override int CountNodes()
		{
			if (this.nodes == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i] != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00018844 File Offset: 0x00016A44
		public override void GetNodes(Action<GraphNode> action)
		{
			if (this.nodes == null)
			{
				return;
			}
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i] != null)
				{
					action(this.nodes[i]);
				}
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00018888 File Offset: 0x00016A88
		protected override List<GraphNode> GetNodesInRegion(Bounds b, GraphUpdateShape shape)
		{
			IntRect rectFromBounds = base.GetRectFromBounds(b);
			if (this.nodes == null || !rectFromBounds.IsValid() || this.nodes.Length != this.width * this.depth * this.layerCount)
			{
				return ListPool<GraphNode>.Claim();
			}
			List<GraphNode> list = ListPool<GraphNode>.Claim(rectFromBounds.Width * rectFromBounds.Height * this.layerCount);
			for (int i = 0; i < this.layerCount; i++)
			{
				int num = i * this.width * this.depth;
				for (int j = rectFromBounds.xmin; j <= rectFromBounds.xmax; j++)
				{
					for (int k = rectFromBounds.ymin; k <= rectFromBounds.ymax; k++)
					{
						int num2 = num + k * this.width + j;
						GraphNode graphNode = this.nodes[num2];
						if (graphNode != null && b.Contains((Vector3)graphNode.position) && (shape == null || shape.Contains((Vector3)graphNode.position)))
						{
							list.Add(graphNode);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000189A0 File Offset: 0x00016BA0
		public override List<GraphNode> GetNodesInRegion(IntRect rect)
		{
			List<GraphNode> list = ListPool<GraphNode>.Claim();
			IntRect intRect = new IntRect(0, 0, this.width - 1, this.depth - 1);
			rect = IntRect.Intersection(rect, intRect);
			if (this.nodes == null || !rect.IsValid() || this.nodes.Length != this.width * this.depth * this.layerCount)
			{
				return list;
			}
			for (int i = 0; i < this.layerCount; i++)
			{
				int num = i * base.Width * base.Depth;
				for (int j = rect.ymin; j <= rect.ymax; j++)
				{
					int num2 = num + j * base.Width;
					for (int k = rect.xmin; k <= rect.xmax; k++)
					{
						LevelGridNode levelGridNode = this.nodes[num2 + k];
						if (levelGridNode != null)
						{
							list.Add(levelGridNode);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00018A84 File Offset: 0x00016C84
		public override int GetNodesInRegion(IntRect rect, GridNodeBase[] buffer)
		{
			IntRect intRect = new IntRect(0, 0, this.width - 1, this.depth - 1);
			rect = IntRect.Intersection(rect, intRect);
			if (this.nodes == null || !rect.IsValid() || this.nodes.Length != this.width * this.depth * this.layerCount)
			{
				return 0;
			}
			int num = 0;
			try
			{
				for (int i = 0; i < this.layerCount; i++)
				{
					int num2 = i * base.Width * base.Depth;
					for (int j = rect.ymin; j <= rect.ymax; j++)
					{
						int num3 = num2 + j * base.Width;
						for (int k = rect.xmin; k <= rect.xmax; k++)
						{
							LevelGridNode levelGridNode = this.nodes[num3 + k];
							if (levelGridNode != null)
							{
								buffer[num] = levelGridNode;
								num++;
							}
						}
					}
				}
			}
			catch (IndexOutOfRangeException)
			{
				throw new ArgumentException("Buffer is too small");
			}
			return num;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00018B84 File Offset: 0x00016D84
		public override GridNodeBase GetNode(int x, int z)
		{
			if (x < 0 || z < 0 || x >= this.width || z >= this.depth)
			{
				return null;
			}
			return this.nodes[x + z * this.width];
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00018BB4 File Offset: 0x00016DB4
		public GridNodeBase GetNode(int x, int z, int layer)
		{
			if (x < 0 || z < 0 || x >= this.width || z >= this.depth || layer < 0 || layer >= this.layerCount)
			{
				return null;
			}
			return this.nodes[x + z * this.width + layer * this.width * this.depth];
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00018C0C File Offset: 0x00016E0C
		void IUpdatableGraph.UpdateArea(GraphUpdateObject o)
		{
			if (this.nodes == null || this.nodes.Length != this.width * this.depth * this.layerCount)
			{
				Debug.LogWarning("The Grid Graph is not scanned, cannot update area ");
				return;
			}
			IntRect intRect;
			IntRect intRect2;
			IntRect intRect3;
			bool flag;
			int num;
			base.CalculateAffectedRegions(o, out intRect, out intRect2, out intRect3, out flag, out num);
			bool flag2 = o is LayerGridGraphUpdate && ((LayerGridGraphUpdate)o).recalculateNodes;
			bool flag3 = ((o is LayerGridGraphUpdate) ? ((LayerGridGraphUpdate)o).preserveExistingNodes : (!o.resetPenaltyOnPhysics));
			if (o.trackChangedNodes && flag2)
			{
				Debug.LogError("Cannot track changed nodes when creating or deleting nodes.\nWill not update LayerGridGraph");
				return;
			}
			IntRect intRect4 = new IntRect(0, 0, this.width - 1, this.depth - 1);
			IntRect intRect5 = IntRect.Intersection(intRect2, intRect4);
			if (!flag2)
			{
				for (int i = intRect5.xmin; i <= intRect5.xmax; i++)
				{
					for (int j = intRect5.ymin; j <= intRect5.ymax; j++)
					{
						for (int k = 0; k < this.layerCount; k++)
						{
							o.WillUpdateNode(this.nodes[k * this.width * this.depth + j * this.width + i]);
						}
					}
				}
			}
			if (o.updatePhysics && !o.modifyWalkability)
			{
				this.collision.Initialize(base.transform, this.nodeSize);
				intRect5 = IntRect.Intersection(intRect3, intRect4);
				for (int l = intRect5.xmin; l <= intRect5.xmax; l++)
				{
					for (int m = intRect5.ymin; m <= intRect5.ymax; m++)
					{
						this.RecalculateCell(l, m, !flag3, false);
					}
				}
				for (int n = intRect5.xmin; n <= intRect5.xmax; n++)
				{
					for (int num2 = intRect5.ymin; num2 <= intRect5.ymax; num2++)
					{
						this.CalculateConnections(n, num2);
					}
				}
			}
			intRect5 = IntRect.Intersection(intRect, intRect4);
			for (int num3 = intRect5.xmin; num3 <= intRect5.xmax; num3++)
			{
				for (int num4 = intRect5.ymin; num4 <= intRect5.ymax; num4++)
				{
					for (int num5 = 0; num5 < this.layerCount; num5++)
					{
						int num6 = num5 * this.width * this.depth + num4 * this.width + num3;
						LevelGridNode levelGridNode = this.nodes[num6];
						if (levelGridNode != null)
						{
							if (flag)
							{
								levelGridNode.Walkable = levelGridNode.WalkableErosion;
								if (o.bounds.Contains((Vector3)levelGridNode.position))
								{
									o.Apply(levelGridNode);
								}
								levelGridNode.WalkableErosion = levelGridNode.Walkable;
							}
							else if (o.bounds.Contains((Vector3)levelGridNode.position))
							{
								o.Apply(levelGridNode);
							}
						}
					}
				}
			}
			if (flag && num == 0)
			{
				intRect5 = IntRect.Intersection(intRect2, intRect4);
				for (int num7 = intRect5.xmin; num7 <= intRect5.xmax; num7++)
				{
					for (int num8 = intRect5.ymin; num8 <= intRect5.ymax; num8++)
					{
						this.CalculateConnections(num7, num8);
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
				for (int num9 = intRect7.xmin; num9 <= intRect7.xmax; num9++)
				{
					for (int num10 = intRect7.ymin; num10 <= intRect7.ymax; num10++)
					{
						for (int num11 = 0; num11 < this.layerCount; num11++)
						{
							int num12 = num11 * this.width * this.depth + num10 * this.width + num9;
							LevelGridNode levelGridNode2 = this.nodes[num12];
							if (levelGridNode2 != null)
							{
								bool walkable = levelGridNode2.Walkable;
								levelGridNode2.Walkable = levelGridNode2.WalkableErosion;
								if (!intRect6.Contains(num9, num10))
								{
									levelGridNode2.TmpWalkable = walkable;
								}
							}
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
				base.ErodeWalkableArea(intRect7.xmin, intRect7.ymin, intRect7.xmax + 1, intRect7.ymax + 1);
				for (int num15 = intRect7.xmin; num15 <= intRect7.xmax; num15++)
				{
					for (int num16 = intRect7.ymin; num16 <= intRect7.ymax; num16++)
					{
						if (!intRect6.Contains(num15, num16))
						{
							for (int num17 = 0; num17 < this.layerCount; num17++)
							{
								int num18 = num17 * this.width * this.depth + num16 * this.width + num15;
								LevelGridNode levelGridNode3 = this.nodes[num18];
								if (levelGridNode3 != null)
								{
									levelGridNode3.Walkable = levelGridNode3.TmpWalkable;
								}
							}
						}
					}
				}
				for (int num19 = intRect7.xmin; num19 <= intRect7.xmax; num19++)
				{
					for (int num20 = intRect7.ymin; num20 <= intRect7.ymax; num20++)
					{
						this.CalculateConnections(num19, num20);
					}
				}
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00019190 File Offset: 0x00017390
		protected override IEnumerable<Progress> ScanInternal()
		{
			if (this.nodeSize <= 0f)
			{
				yield break;
			}
			base.UpdateTransform();
			if (this.width > 1024 || this.depth > 1024)
			{
				Debug.LogError("One of the grid's sides is longer than 1024 nodes");
				yield break;
			}
			this.lastScannedWidth = this.width;
			this.lastScannedDepth = this.depth;
			this.SetUpOffsetsAndCosts();
			LevelGridNode.SetGridGraph((int)this.graphIndex, this);
			this.maxClimb = Mathf.Clamp(this.maxClimb, 0f, this.characterHeight);
			this.collision = this.collision ?? new GraphCollision();
			this.collision.Initialize(base.transform, this.nodeSize);
			int progressCounter = 0;
			this.layerCount = 1;
			this.nodes = new LevelGridNode[this.width * this.depth * this.layerCount];
			int num;
			for (int z = 0; z < this.depth; z = num + 1)
			{
				if (progressCounter >= 1000)
				{
					progressCounter = 0;
					yield return new Progress(Mathf.Lerp(0f, 0.8f, (float)z / (float)this.depth), "Creating nodes");
				}
				progressCounter += this.width;
				for (int i = 0; i < this.width; i++)
				{
					this.RecalculateCell(i, z, true, true);
				}
				num = z;
			}
			for (int z = 0; z < this.depth; z = num + 1)
			{
				if (progressCounter >= 1000)
				{
					progressCounter = 0;
					yield return new Progress(Mathf.Lerp(0.8f, 0.9f, (float)z / (float)this.depth), "Calculating connections");
				}
				progressCounter += this.width;
				for (int j = 0; j < this.width; j++)
				{
					this.CalculateConnections(j, z);
				}
				num = z;
			}
			yield return new Progress(0.95f, "Calculating Erosion");
			for (int k = 0; k < this.nodes.Length; k++)
			{
				LevelGridNode levelGridNode = this.nodes[k];
				if (levelGridNode != null && !levelGridNode.HasAnyGridConnections())
				{
					levelGridNode.Walkable = false;
					levelGridNode.WalkableErosion = levelGridNode.Walkable;
				}
			}
			this.ErodeWalkableArea();
			yield break;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000191A0 File Offset: 0x000173A0
		protected static LayerGridGraph.HeightSample[] SampleHeights(GraphCollision collision, float mergeSpanRange, Vector3 position, out int numHits)
		{
			int num;
			RaycastHit[] array = collision.CheckHeightAll(position, out num);
			Array.Sort<RaycastHit>(array, 0, num, LayerGridGraph.comparer);
			if (num > LayerGridGraph.heightSampleBuffer.Length)
			{
				LayerGridGraph.heightSampleBuffer = new LayerGridGraph.HeightSample[Mathf.Max(LayerGridGraph.heightSampleBuffer.Length * 2, num)];
			}
			LayerGridGraph.HeightSample[] array2 = LayerGridGraph.heightSampleBuffer;
			if (num == 0)
			{
				LayerGridGraph.HeightSample[] array3 = array2;
				int num2 = 0;
				LayerGridGraph.HeightSample heightSample = new LayerGridGraph.HeightSample
				{
					position = position,
					height = float.PositiveInfinity,
					walkable = (!collision.unwalkableWhenNoGround && collision.Check(position))
				};
				array3[num2] = heightSample;
				numHits = 1;
				return array2;
			}
			int num3 = 0;
			for (int i = num - 1; i >= 0; i--)
			{
				if (i > 0 && array[i].distance - array[i - 1].distance <= mergeSpanRange)
				{
					i--;
				}
				LayerGridGraph.HeightSample[] array4 = array2;
				int num4 = num3;
				LayerGridGraph.HeightSample heightSample = new LayerGridGraph.HeightSample
				{
					position = array[i].point,
					hit = array[i],
					walkable = collision.Check(array[i].point),
					height = ((i > 0) ? (array[i].distance - array[i - 1].distance) : float.PositiveInfinity)
				};
				array4[num4] = heightSample;
				num3++;
			}
			numHits = num3;
			return array2;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00019304 File Offset: 0x00017504
		public override void RecalculateCell(int x, int z, bool resetPenalties = true, bool resetTags = true)
		{
			float num = Mathf.Cos(this.maxSlope * 0.017453292f);
			int num2;
			LayerGridGraph.HeightSample[] array = LayerGridGraph.SampleHeights(this.collision, this.mergeSpanRange, base.transform.Transform(new Vector3((float)x + 0.5f, 0f, (float)z + 0.5f)), out num2);
			if (num2 > this.layerCount)
			{
				if (num2 > 255)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Too many layers, a maximum of ",
						255.ToString(),
						" are allowed (required ",
						num2.ToString(),
						")"
					}));
					return;
				}
				this.AddLayers(num2 - this.layerCount);
			}
			int i;
			for (i = 0; i < num2; i++)
			{
				LayerGridGraph.HeightSample heightSample = array[i];
				int num3 = z * this.width + x + this.width * this.depth * i;
				LevelGridNode levelGridNode = this.nodes[num3];
				bool flag = levelGridNode == null;
				if (flag)
				{
					if (this.nodes[num3] != null)
					{
						this.nodes[num3].Destroy();
					}
					levelGridNode = (this.nodes[num3] = new LevelGridNode(this.active));
					levelGridNode.NodeInGridIndex = z * this.width + x;
					levelGridNode.LayerCoordinateInGrid = i;
					levelGridNode.GraphIndex = this.graphIndex;
				}
				levelGridNode.position = (Int3)heightSample.position;
				levelGridNode.Walkable = heightSample.walkable;
				levelGridNode.WalkableErosion = levelGridNode.Walkable;
				if (flag || resetPenalties)
				{
					levelGridNode.Penalty = this.initialPenalty;
					if (this.penaltyPosition)
					{
						levelGridNode.Penalty += (uint)Mathf.RoundToInt(((float)levelGridNode.position.y - this.penaltyPositionOffset) * this.penaltyPositionFactor);
					}
				}
				if (flag || resetTags)
				{
					levelGridNode.Tag = 0U;
				}
				if (heightSample.hit.normal != Vector3.zero && (this.penaltyAngle || num > 0.0001f))
				{
					float num4 = Vector3.Dot(heightSample.hit.normal.normalized, this.collision.up);
					if (resetTags && this.penaltyAngle)
					{
						levelGridNode.Penalty += (uint)Mathf.RoundToInt((1f - num4) * this.penaltyAngleFactor);
					}
					if (num4 < num)
					{
						levelGridNode.Walkable = false;
					}
				}
				if (heightSample.height < this.characterHeight)
				{
					levelGridNode.Walkable = false;
				}
				levelGridNode.WalkableErosion = levelGridNode.Walkable;
			}
			while (i < this.layerCount)
			{
				int num5 = z * this.width + x + this.width * this.depth * i;
				if (this.nodes[num5] != null)
				{
					this.nodes[num5].Destroy();
				}
				this.nodes[num5] = null;
				i++;
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000195E4 File Offset: 0x000177E4
		private void AddLayers(int count)
		{
			int num = this.layerCount + count;
			if (num > 255)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Too many layers, a maximum of ",
					255.ToString(),
					" are allowed (required ",
					num.ToString(),
					")"
				}));
				return;
			}
			Array array = this.nodes;
			this.nodes = new LevelGridNode[this.width * this.depth * num];
			array.CopyTo(this.nodes, 0);
			this.layerCount = num;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00019678 File Offset: 0x00017878
		protected override bool ErosionAnyFalseConnections(GraphNode baseNode)
		{
			LevelGridNode levelGridNode = baseNode as LevelGridNode;
			if (this.neighbours == NumNeighbours.Six)
			{
				for (int i = 0; i < 6; i++)
				{
					if (!levelGridNode.GetConnection(GridGraph.hexagonNeighbourIndices[i]))
					{
						return true;
					}
				}
			}
			else
			{
				for (int j = 0; j < 4; j++)
				{
					if (!levelGridNode.GetConnection(j))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000196CC File Offset: 0x000178CC
		public override void CalculateConnections(GridNodeBase baseNode)
		{
			LevelGridNode levelGridNode = baseNode as LevelGridNode;
			this.CalculateConnections(levelGridNode.XCoordinateInGrid, levelGridNode.ZCoordinateInGrid, levelGridNode.LayerCoordinateInGrid);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000196F8 File Offset: 0x000178F8
		[Obsolete("Use CalculateConnections(x,z,layerIndex) or CalculateConnections(node) instead")]
		public void CalculateConnections(int x, int z, int layerIndex, LevelGridNode node)
		{
			this.CalculateConnections(x, z, layerIndex);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00019704 File Offset: 0x00017904
		public override void CalculateConnections(int x, int z)
		{
			for (int i = 0; i < this.layerCount; i++)
			{
				this.CalculateConnections(x, z, i);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001972C File Offset: 0x0001792C
		public void CalculateConnections(int x, int z, int layerIndex)
		{
			LevelGridNode levelGridNode = this.nodes[z * this.width + x + this.width * this.depth * layerIndex];
			if (levelGridNode == null)
			{
				return;
			}
			levelGridNode.ResetAllGridConnections();
			if (!levelGridNode.Walkable)
			{
				return;
			}
			Vector3 vector = (Vector3)levelGridNode.position;
			Vector3 vector2 = base.transform.WorldUpAtGraphPosition(vector);
			float num = Vector3.Dot(vector, vector2);
			float num2;
			if (layerIndex == this.layerCount - 1 || this.nodes[levelGridNode.NodeInGridIndex + this.width * this.depth * (layerIndex + 1)] == null)
			{
				num2 = float.PositiveInfinity;
			}
			else
			{
				num2 = Math.Abs(num - Vector3.Dot((Vector3)this.nodes[levelGridNode.NodeInGridIndex + this.width * this.depth * (layerIndex + 1)].position, vector2));
			}
			for (int i = 0; i < 4; i++)
			{
				int num3 = x + this.neighbourXOffsets[i];
				int num4 = z + this.neighbourZOffsets[i];
				if (num3 >= 0 && num4 >= 0 && num3 < this.width && num4 < this.depth)
				{
					int num5 = num4 * this.width + num3;
					int num6 = 255;
					for (int j = 0; j < this.layerCount; j++)
					{
						GraphNode graphNode = this.nodes[num5 + this.width * this.depth * j];
						if (graphNode != null && graphNode.Walkable)
						{
							float num7 = Vector3.Dot((Vector3)graphNode.position, vector2);
							float num8;
							if (j == this.layerCount - 1 || this.nodes[num5 + this.width * this.depth * (j + 1)] == null)
							{
								num8 = float.PositiveInfinity;
							}
							else
							{
								num8 = Math.Abs(num7 - Vector3.Dot((Vector3)this.nodes[num5 + this.width * this.depth * (j + 1)].position, vector2));
							}
							float num9 = Mathf.Max(num7, num);
							if (Mathf.Min(num7 + num8, num + num2) - num9 >= this.characterHeight && Mathf.Abs(num7 - num) <= this.maxClimb)
							{
								num6 = j;
							}
						}
					}
					levelGridNode.SetConnectionValue(i, num6);
				}
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00019974 File Offset: 0x00017B74
		public override NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			if (this.nodes == null || this.depth * this.width * this.layerCount != this.nodes.Length)
			{
				return default(NNInfoInternal);
			}
			Vector3 vector = base.transform.InverseTransform(position);
			float x = vector.x;
			float z = vector.z;
			int num = Mathf.Clamp((int)x, 0, this.width - 1);
			int num2 = Mathf.Clamp((int)z, 0, this.depth - 1);
			LevelGridNode nearestNode = this.GetNearestNode(position, num, num2, null);
			NNInfoInternal nninfoInternal = new NNInfoInternal(nearestNode);
			float y = base.transform.InverseTransform((Vector3)nearestNode.position).y;
			nninfoInternal.clampedPosition = base.transform.Transform(new Vector3(Mathf.Clamp(x, (float)num, (float)num + 1f), y, Mathf.Clamp(z, (float)num2, (float)num2 + 1f)));
			return nninfoInternal;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00019A5C File Offset: 0x00017C5C
		private LevelGridNode GetNearestNode(Vector3 position, int x, int z, NNConstraint constraint)
		{
			int num = this.width * z + x;
			float num2 = float.PositiveInfinity;
			LevelGridNode levelGridNode = null;
			for (int i = 0; i < this.layerCount; i++)
			{
				LevelGridNode levelGridNode2 = this.nodes[num + this.width * this.depth * i];
				if (levelGridNode2 != null)
				{
					float sqrMagnitude = ((Vector3)levelGridNode2.position - position).sqrMagnitude;
					if (sqrMagnitude < num2 && (constraint == null || constraint.Suitable(levelGridNode2)))
					{
						num2 = sqrMagnitude;
						levelGridNode = levelGridNode2;
					}
				}
			}
			return levelGridNode;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00019AE4 File Offset: 0x00017CE4
		public override NNInfoInternal GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (this.nodes == null || this.depth * this.width * this.layerCount != this.nodes.Length || this.layerCount == 0)
			{
				return default(NNInfoInternal);
			}
			Vector3 vector = position;
			position = base.transform.InverseTransform(position);
			float x = position.x;
			float z = position.z;
			int num = Mathf.Clamp((int)x, 0, this.width - 1);
			int num2 = Mathf.Clamp((int)z, 0, this.depth - 1);
			float num3 = float.PositiveInfinity;
			int num4 = 2;
			LevelGridNode levelGridNode = this.GetNearestNode(vector, num, num2, constraint);
			if (levelGridNode != null)
			{
				num3 = ((Vector3)levelGridNode.position - vector).sqrMagnitude;
			}
			if (levelGridNode != null && num4 > 0)
			{
				num4--;
			}
			float num5 = (constraint.constrainDistance ? AstarPath.active.maxNearestNodeDistance : float.PositiveInfinity);
			float num6 = num5 * num5;
			int num7 = 1;
			for (;;)
			{
				int i = num2 + num7;
				if (this.nodeSize * (float)num7 > num5)
				{
					break;
				}
				int j;
				for (j = num - num7; j <= num + num7; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						LevelGridNode nearestNode = this.GetNearestNode(vector, j, i, constraint);
						if (nearestNode != null)
						{
							float sqrMagnitude = ((Vector3)nearestNode.position - vector).sqrMagnitude;
							if (sqrMagnitude < num3 && sqrMagnitude < num6)
							{
								num3 = sqrMagnitude;
								levelGridNode = nearestNode;
							}
						}
					}
				}
				i = num2 - num7;
				for (j = num - num7; j <= num + num7; j++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						LevelGridNode nearestNode2 = this.GetNearestNode(vector, j, i, constraint);
						if (nearestNode2 != null)
						{
							float sqrMagnitude2 = ((Vector3)nearestNode2.position - vector).sqrMagnitude;
							if (sqrMagnitude2 < num3 && sqrMagnitude2 < num6)
							{
								num3 = sqrMagnitude2;
								levelGridNode = nearestNode2;
							}
						}
					}
				}
				j = num - num7;
				for (i = num2 - num7 + 1; i <= num2 + num7 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						LevelGridNode nearestNode3 = this.GetNearestNode(vector, j, i, constraint);
						if (nearestNode3 != null)
						{
							float sqrMagnitude3 = ((Vector3)nearestNode3.position - vector).sqrMagnitude;
							if (sqrMagnitude3 < num3 && sqrMagnitude3 < num6)
							{
								num3 = sqrMagnitude3;
								levelGridNode = nearestNode3;
							}
						}
					}
				}
				j = num + num7;
				for (i = num2 - num7 + 1; i <= num2 + num7 - 1; i++)
				{
					if (j >= 0 && i >= 0 && j < this.width && i < this.depth)
					{
						LevelGridNode nearestNode4 = this.GetNearestNode(vector, j, i, constraint);
						if (nearestNode4 != null)
						{
							float sqrMagnitude4 = ((Vector3)nearestNode4.position - vector).sqrMagnitude;
							if (sqrMagnitude4 < num3 && sqrMagnitude4 < num6)
							{
								num3 = sqrMagnitude4;
								levelGridNode = nearestNode4;
							}
						}
					}
				}
				if (levelGridNode != null)
				{
					if (num4 == 0)
					{
						break;
					}
					num4--;
				}
				num7++;
			}
			NNInfoInternal nninfoInternal = new NNInfoInternal(levelGridNode);
			if (levelGridNode != null)
			{
				int xcoordinateInGrid = levelGridNode.XCoordinateInGrid;
				int zcoordinateInGrid = levelGridNode.ZCoordinateInGrid;
				nninfoInternal.clampedPosition = base.transform.Transform(new Vector3(Mathf.Clamp(x, (float)xcoordinateInGrid, (float)xcoordinateInGrid + 1f), base.transform.InverseTransform((Vector3)levelGridNode.position).y, Mathf.Clamp(z, (float)zcoordinateInGrid, (float)zcoordinateInGrid + 1f)));
			}
			return nninfoInternal;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00019E7B File Offset: 0x0001807B
		[Obsolete("Use node.GetConnection instead")]
		public static bool CheckConnection(LevelGridNode node, int dir)
		{
			return node.GetConnection(dir);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00019E84 File Offset: 0x00018084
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

		// Token: 0x060004A1 RID: 1185 RVA: 0x00019F00 File Offset: 0x00018100
		protected override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			int num = ctx.reader.ReadInt32();
			if (num == -1)
			{
				this.nodes = null;
				return;
			}
			this.nodes = new LevelGridNode[num];
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (ctx.reader.ReadInt32() != -1)
				{
					this.nodes[i] = new LevelGridNode(this.active);
					this.nodes[i].DeserializeNode(ctx);
				}
				else
				{
					this.nodes[i] = null;
				}
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00019F80 File Offset: 0x00018180
		protected override void PostDeserialization(GraphSerializationContext ctx)
		{
			base.UpdateTransform();
			this.lastScannedWidth = this.width;
			this.lastScannedDepth = this.depth;
			this.SetUpOffsetsAndCosts();
			LevelGridNode.SetGridGraph((int)this.graphIndex, this);
			if (this.nodes == null || this.nodes.Length == 0)
			{
				return;
			}
			if (this.width * this.depth * this.layerCount != this.nodes.Length)
			{
				Debug.LogError("Node data did not match with bounds data. Probably a change to the bounds/width/depth data was made after scanning the graph just prior to saving it. Nodes will be discarded");
				this.nodes = new LevelGridNode[0];
				return;
			}
			for (int i = 0; i < this.layerCount; i++)
			{
				for (int j = 0; j < this.depth; j++)
				{
					for (int k = 0; k < this.width; k++)
					{
						LevelGridNode levelGridNode = this.nodes[j * this.width + k + this.width * this.depth * i];
						if (levelGridNode != null)
						{
							levelGridNode.NodeInGridIndex = j * this.width + k;
							levelGridNode.LayerCoordinateInGrid = i;
						}
					}
				}
			}
		}

		// Token: 0x040002C9 RID: 713
		[JsonMember]
		internal int layerCount;

		// Token: 0x040002CA RID: 714
		[JsonMember]
		public float mergeSpanRange = 0.5f;

		// Token: 0x040002CB RID: 715
		[JsonMember]
		public float characterHeight = 0.4f;

		// Token: 0x040002CC RID: 716
		internal int lastScannedWidth;

		// Token: 0x040002CD RID: 717
		internal int lastScannedDepth;

		// Token: 0x040002CE RID: 718
		public new LevelGridNode[] nodes;

		// Token: 0x040002CF RID: 719
		private static readonly LayerGridGraph.HitComparer comparer = new LayerGridGraph.HitComparer();

		// Token: 0x040002D0 RID: 720
		private static LayerGridGraph.HeightSample[] heightSampleBuffer = new LayerGridGraph.HeightSample[4];

		// Token: 0x0200010C RID: 268
		protected struct HeightSample
		{
			// Token: 0x04000659 RID: 1625
			public Vector3 position;

			// Token: 0x0400065A RID: 1626
			public RaycastHit hit;

			// Token: 0x0400065B RID: 1627
			public float height;

			// Token: 0x0400065C RID: 1628
			public bool walkable;
		}

		// Token: 0x0200010D RID: 269
		private class HitComparer : IComparer<RaycastHit>
		{
			// Token: 0x06000A13 RID: 2579 RVA: 0x0003F2D0 File Offset: 0x0003D4D0
			public int Compare(RaycastHit a, RaycastHit b)
			{
				return a.distance.CompareTo(b.distance);
			}
		}
	}
}

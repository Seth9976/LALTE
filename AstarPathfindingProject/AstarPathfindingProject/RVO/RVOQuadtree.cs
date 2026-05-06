using System;
using Pathfinding.RVO.Sampled;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000CF RID: 207
	public class RVOQuadtree
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0003A421 File Offset: 0x00038621
		public void Clear()
		{
			this.nodes[0] = default(RVOQuadtree.Node);
			this.filledNodes = 1;
			this.maxRadius = 0f;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0003A447 File Offset: 0x00038647
		public void SetBounds(Rect r)
		{
			this.bounds = r;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0003A450 File Offset: 0x00038650
		private int GetNodeIndex()
		{
			if (this.filledNodes + 4 >= this.nodes.Length)
			{
				RVOQuadtree.Node[] array = new RVOQuadtree.Node[this.nodes.Length * 2];
				for (int i = 0; i < this.nodes.Length; i++)
				{
					array[i] = this.nodes[i];
				}
				this.nodes = array;
			}
			this.nodes[this.filledNodes] = default(RVOQuadtree.Node);
			this.nodes[this.filledNodes].child00 = this.filledNodes;
			this.filledNodes++;
			this.nodes[this.filledNodes] = default(RVOQuadtree.Node);
			this.nodes[this.filledNodes].child00 = this.filledNodes;
			this.filledNodes++;
			this.nodes[this.filledNodes] = default(RVOQuadtree.Node);
			this.nodes[this.filledNodes].child00 = this.filledNodes;
			this.filledNodes++;
			this.nodes[this.filledNodes] = default(RVOQuadtree.Node);
			this.nodes[this.filledNodes].child00 = this.filledNodes;
			this.filledNodes++;
			return this.filledNodes - 4;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0003A5B8 File Offset: 0x000387B8
		public void Insert(Agent agent)
		{
			int num = 0;
			Rect rect = this.bounds;
			Vector2 vector = new Vector2(agent.position.x, agent.position.y);
			agent.next = null;
			this.maxRadius = Math.Max(agent.radius, this.maxRadius);
			int num2 = 0;
			for (;;)
			{
				num2++;
				if (this.nodes[num].child00 == num)
				{
					if (this.nodes[num].count < 15 || num2 > 10)
					{
						break;
					}
					this.nodes[num].child00 = this.GetNodeIndex();
					this.nodes[num].Distribute(this.nodes, rect);
				}
				if (this.nodes[num].child00 != num)
				{
					Vector2 center = rect.center;
					if (vector.x > center.x)
					{
						if (vector.y > center.y)
						{
							num = this.nodes[num].child00 + 3;
							rect = Rect.MinMaxRect(center.x, center.y, rect.xMax, rect.yMax);
						}
						else
						{
							num = this.nodes[num].child00 + 2;
							rect = Rect.MinMaxRect(center.x, rect.yMin, rect.xMax, center.y);
						}
					}
					else if (vector.y > center.y)
					{
						num = this.nodes[num].child00 + 1;
						rect = Rect.MinMaxRect(rect.xMin, center.y, center.x, rect.yMax);
					}
					else
					{
						num = this.nodes[num].child00;
						rect = Rect.MinMaxRect(rect.xMin, rect.yMin, center.x, center.y);
					}
				}
			}
			this.nodes[num].Add(agent);
			RVOQuadtree.Node[] array = this.nodes;
			int num3 = num;
			array[num3].count = array[num3].count + 1;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0003A7CF File Offset: 0x000389CF
		public void CalculateSpeeds()
		{
			this.nodes[0].CalculateMaxSpeed(this.nodes, 0);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0003A7EC File Offset: 0x000389EC
		public void Query(Vector2 p, float speed, float timeHorizon, float agentRadius, Agent agent)
		{
			RVOQuadtree.QuadtreeQuery quadtreeQuery = default(RVOQuadtree.QuadtreeQuery);
			quadtreeQuery.p = p;
			quadtreeQuery.speed = speed;
			quadtreeQuery.timeHorizon = timeHorizon;
			quadtreeQuery.maxRadius = float.PositiveInfinity;
			quadtreeQuery.agentRadius = agentRadius;
			quadtreeQuery.agent = agent;
			quadtreeQuery.nodes = this.nodes;
			quadtreeQuery.QueryRec(0, this.bounds);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0003A852 File Offset: 0x00038A52
		public void DebugDraw()
		{
			this.DebugDrawRec(0, this.bounds);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0003A864 File Offset: 0x00038A64
		private void DebugDrawRec(int i, Rect r)
		{
			Debug.DrawLine(new Vector3(r.xMin, 0f, r.yMin), new Vector3(r.xMax, 0f, r.yMin), Color.white);
			Debug.DrawLine(new Vector3(r.xMax, 0f, r.yMin), new Vector3(r.xMax, 0f, r.yMax), Color.white);
			Debug.DrawLine(new Vector3(r.xMax, 0f, r.yMax), new Vector3(r.xMin, 0f, r.yMax), Color.white);
			Debug.DrawLine(new Vector3(r.xMin, 0f, r.yMax), new Vector3(r.xMin, 0f, r.yMin), Color.white);
			if (this.nodes[i].child00 != i)
			{
				Vector2 center = r.center;
				this.DebugDrawRec(this.nodes[i].child00 + 3, Rect.MinMaxRect(center.x, center.y, r.xMax, r.yMax));
				this.DebugDrawRec(this.nodes[i].child00 + 2, Rect.MinMaxRect(center.x, r.yMin, r.xMax, center.y));
				this.DebugDrawRec(this.nodes[i].child00 + 1, Rect.MinMaxRect(r.xMin, center.y, center.x, r.yMax));
				this.DebugDrawRec(this.nodes[i].child00, Rect.MinMaxRect(r.xMin, r.yMin, center.x, center.y));
			}
			for (Agent agent = this.nodes[i].linkedList; agent != null; agent = agent.next)
			{
				Vector2 position = this.nodes[i].linkedList.position;
				Debug.DrawLine(new Vector3(position.x, 0f, position.y) + Vector3.up, new Vector3(agent.position.x, 0f, agent.position.y) + Vector3.up, new Color(1f, 1f, 0f, 0.5f));
			}
		}

		// Token: 0x04000539 RID: 1337
		private const int LeafSize = 15;

		// Token: 0x0400053A RID: 1338
		private float maxRadius;

		// Token: 0x0400053B RID: 1339
		private RVOQuadtree.Node[] nodes = new RVOQuadtree.Node[16];

		// Token: 0x0400053C RID: 1340
		private int filledNodes = 1;

		// Token: 0x0400053D RID: 1341
		private Rect bounds;

		// Token: 0x02000154 RID: 340
		private struct Node
		{
			// Token: 0x06000AE6 RID: 2790 RVA: 0x000446EC File Offset: 0x000428EC
			public void Add(Agent agent)
			{
				agent.next = this.linkedList;
				this.linkedList = agent;
			}

			// Token: 0x06000AE7 RID: 2791 RVA: 0x00044704 File Offset: 0x00042904
			public void Distribute(RVOQuadtree.Node[] nodes, Rect r)
			{
				Vector2 center = r.center;
				while (this.linkedList != null)
				{
					Agent next = this.linkedList.next;
					int num = this.child00 + ((this.linkedList.position.x > center.x) ? 2 : 0) + ((this.linkedList.position.y > center.y) ? 1 : 0);
					nodes[num].Add(this.linkedList);
					this.linkedList = next;
				}
				this.count = 0;
			}

			// Token: 0x06000AE8 RID: 2792 RVA: 0x00044790 File Offset: 0x00042990
			public float CalculateMaxSpeed(RVOQuadtree.Node[] nodes, int index)
			{
				if (this.child00 == index)
				{
					for (Agent next = this.linkedList; next != null; next = next.next)
					{
						this.maxSpeed = Math.Max(this.maxSpeed, next.CalculatedSpeed);
					}
				}
				else
				{
					this.maxSpeed = Math.Max(nodes[this.child00].CalculateMaxSpeed(nodes, this.child00), nodes[this.child00 + 1].CalculateMaxSpeed(nodes, this.child00 + 1));
					this.maxSpeed = Math.Max(this.maxSpeed, nodes[this.child00 + 2].CalculateMaxSpeed(nodes, this.child00 + 2));
					this.maxSpeed = Math.Max(this.maxSpeed, nodes[this.child00 + 3].CalculateMaxSpeed(nodes, this.child00 + 3));
				}
				return this.maxSpeed;
			}

			// Token: 0x0400079D RID: 1949
			public int child00;

			// Token: 0x0400079E RID: 1950
			public Agent linkedList;

			// Token: 0x0400079F RID: 1951
			public byte count;

			// Token: 0x040007A0 RID: 1952
			public float maxSpeed;
		}

		// Token: 0x02000155 RID: 341
		private struct QuadtreeQuery
		{
			// Token: 0x06000AE9 RID: 2793 RVA: 0x00044874 File Offset: 0x00042A74
			public void QueryRec(int i, Rect r)
			{
				float num = Math.Min(Math.Max((this.nodes[i].maxSpeed + this.speed) * this.timeHorizon, this.agentRadius) + this.agentRadius, this.maxRadius);
				if (this.nodes[i].child00 == i)
				{
					for (Agent agent = this.nodes[i].linkedList; agent != null; agent = agent.next)
					{
						float num2 = this.agent.InsertAgentNeighbour(agent, num * num);
						if (num2 < this.maxRadius * this.maxRadius)
						{
							this.maxRadius = Mathf.Sqrt(num2);
						}
					}
					return;
				}
				Vector2 center = r.center;
				if (this.p.x - num < center.x)
				{
					if (this.p.y - num < center.y)
					{
						this.QueryRec(this.nodes[i].child00, Rect.MinMaxRect(r.xMin, r.yMin, center.x, center.y));
						num = Math.Min(num, this.maxRadius);
					}
					if (this.p.y + num > center.y)
					{
						this.QueryRec(this.nodes[i].child00 + 1, Rect.MinMaxRect(r.xMin, center.y, center.x, r.yMax));
						num = Math.Min(num, this.maxRadius);
					}
				}
				if (this.p.x + num > center.x)
				{
					if (this.p.y - num < center.y)
					{
						this.QueryRec(this.nodes[i].child00 + 2, Rect.MinMaxRect(center.x, r.yMin, r.xMax, center.y));
						num = Math.Min(num, this.maxRadius);
					}
					if (this.p.y + num > center.y)
					{
						this.QueryRec(this.nodes[i].child00 + 3, Rect.MinMaxRect(center.x, center.y, r.xMax, r.yMax));
					}
				}
			}

			// Token: 0x040007A1 RID: 1953
			public Vector2 p;

			// Token: 0x040007A2 RID: 1954
			public float speed;

			// Token: 0x040007A3 RID: 1955
			public float timeHorizon;

			// Token: 0x040007A4 RID: 1956
			public float agentRadius;

			// Token: 0x040007A5 RID: 1957
			public float maxRadius;

			// Token: 0x040007A6 RID: 1958
			public Agent agent;

			// Token: 0x040007A7 RID: 1959
			public RVOQuadtree.Node[] nodes;
		}
	}
}

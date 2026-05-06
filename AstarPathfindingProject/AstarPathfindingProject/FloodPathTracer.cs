using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200008A RID: 138
	public class FloodPathTracer : ABPath
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00028976 File Offset: 0x00026B76
		protected override bool hasEndPoint
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00028981 File Offset: 0x00026B81
		public static FloodPathTracer Construct(Vector3 start, FloodPath flood, OnPathDelegate callback = null)
		{
			FloodPathTracer path = PathPool.GetPath<FloodPathTracer>();
			path.Setup(start, flood, callback);
			return path;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00028991 File Offset: 0x00026B91
		protected void Setup(Vector3 start, FloodPath flood, OnPathDelegate callback)
		{
			this.flood = flood;
			if (flood == null || flood.PipelineState < PathState.Returned)
			{
				throw new ArgumentException("You must supply a calculated FloodPath to the 'flood' argument");
			}
			base.Setup(start, flood.originalStartPoint, callback);
			this.nnConstraint = new FloodPathConstraint(flood);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000289CB File Offset: 0x00026BCB
		protected override void Reset()
		{
			base.Reset();
			this.flood = null;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000289DA File Offset: 0x00026BDA
		protected override void Initialize()
		{
			if (this.startNode != null && this.flood.HasPathTo(this.startNode))
			{
				this.Trace(this.startNode);
				base.CompleteState = PathCompleteState.Complete;
				return;
			}
			base.FailWithError("Could not find valid start node");
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00028A16 File Offset: 0x00026C16
		protected override void CalculateStep(long targetTick)
		{
			if (base.CompleteState != PathCompleteState.Complete)
			{
				throw new Exception("Something went wrong. At this point the path should be completed");
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00028A2C File Offset: 0x00026C2C
		public void Trace(GraphNode from)
		{
			GraphNode graphNode = from;
			int num = 0;
			while (graphNode != null)
			{
				this.path.Add(graphNode);
				this.vectorPath.Add((Vector3)graphNode.position);
				graphNode = this.flood.GetParent(graphNode);
				num++;
				if (num > 1024)
				{
					Debug.LogWarning("Inifinity loop? >1024 node path. Remove this message if you really have that long paths (FloodPathTracer.cs, Trace function)");
					return;
				}
			}
		}

		// Token: 0x040003E9 RID: 1001
		protected FloodPath flood;
	}
}

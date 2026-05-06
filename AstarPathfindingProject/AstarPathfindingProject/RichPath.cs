using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200000A RID: 10
	public class RichPath
	{
		// Token: 0x0600013C RID: 316 RVA: 0x000062F7 File Offset: 0x000044F7
		public RichPath()
		{
			this.Clear();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00006310 File Offset: 0x00004510
		public void Clear()
		{
			this.parts.Clear();
			this.currentPart = 0;
			this.Endpoint = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006340 File Offset: 0x00004540
		public void Initialize(Seeker seeker, Path path, bool mergePartEndpoints, bool simplificationMode)
		{
			if (path.error)
			{
				throw new ArgumentException("Path has an error");
			}
			List<GraphNode> path2 = path.path;
			if (path2.Count == 0)
			{
				throw new ArgumentException("Path traverses no nodes");
			}
			this.seeker = seeker;
			for (int i = 0; i < this.parts.Count; i++)
			{
				RichFunnel richFunnel = this.parts[i] as RichFunnel;
				RichSpecial richSpecial = this.parts[i] as RichSpecial;
				if (richFunnel != null)
				{
					ObjectPool<RichFunnel>.Release(ref richFunnel);
				}
				else if (richSpecial != null)
				{
					ObjectPool<RichSpecial>.Release(ref richSpecial);
				}
			}
			this.Clear();
			this.Endpoint = path.vectorPath[path.vectorPath.Count - 1];
			for (int j = 0; j < path2.Count; j++)
			{
				if (path2[j] is TriangleMeshNode)
				{
					NavmeshBase navmeshBase = AstarData.GetGraph(path2[j]) as NavmeshBase;
					if (navmeshBase == null)
					{
						throw new Exception("Found a TriangleMeshNode that was not in a NavmeshBase graph");
					}
					RichFunnel richFunnel2 = ObjectPool<RichFunnel>.Claim().Initialize(this, navmeshBase);
					richFunnel2.funnelSimplification = simplificationMode;
					int num = j;
					uint graphIndex = path2[num].GraphIndex;
					while (j < path2.Count && (path2[j].GraphIndex == graphIndex || path2[j] is NodeLink3Node))
					{
						j++;
					}
					j--;
					if (num == 0)
					{
						richFunnel2.exactStart = path.vectorPath[0];
					}
					else
					{
						richFunnel2.exactStart = (Vector3)path2[mergePartEndpoints ? (num - 1) : num].position;
					}
					if (j == path2.Count - 1)
					{
						richFunnel2.exactEnd = path.vectorPath[path.vectorPath.Count - 1];
					}
					else
					{
						richFunnel2.exactEnd = (Vector3)path2[mergePartEndpoints ? (j + 1) : j].position;
					}
					richFunnel2.BuildFunnelCorridor(path2, num, j);
					this.parts.Add(richFunnel2);
				}
				else if (NodeLink2.GetNodeLink(path2[j]) != null)
				{
					NodeLink2 nodeLink = NodeLink2.GetNodeLink(path2[j]);
					int num2 = j;
					uint graphIndex2 = path2[num2].GraphIndex;
					j++;
					while (j < path2.Count && path2[j].GraphIndex == graphIndex2)
					{
						j++;
					}
					j--;
					if (j - num2 > 1)
					{
						throw new Exception("NodeLink2 path length greater than two (2) nodes. " + (j - num2).ToString());
					}
					if (j - num2 != 0)
					{
						RichSpecial richSpecial2 = ObjectPool<RichSpecial>.Claim().Initialize(nodeLink, path2[num2]);
						this.parts.Add(richSpecial2);
					}
				}
				else if (!(path2[j] is PointNode))
				{
					throw new InvalidOperationException("The RichAI movment script can only be used on recast/navmesh graphs. A node of type " + path2[j].GetType().Name + " was in the path.");
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00006641 File Offset: 0x00004841
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00006649 File Offset: 0x00004849
		public Vector3 Endpoint { get; private set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00006652 File Offset: 0x00004852
		public bool CompletedAllParts
		{
			get
			{
				return this.currentPart >= this.parts.Count;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000666A File Offset: 0x0000486A
		public bool IsLastPart
		{
			get
			{
				return this.currentPart >= this.parts.Count - 1;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006684 File Offset: 0x00004884
		public void NextPart()
		{
			this.currentPart = Mathf.Min(this.currentPart + 1, this.parts.Count);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000066A4 File Offset: 0x000048A4
		public RichPathPart GetCurrentPart()
		{
			if (this.parts.Count == 0)
			{
				return null;
			}
			if (this.currentPart >= this.parts.Count)
			{
				return this.parts[this.parts.Count - 1];
			}
			return this.parts[this.currentPart];
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006700 File Offset: 0x00004900
		public void GetRemainingPath(List<Vector3> buffer, Vector3 currentPosition, out bool requiresRepath)
		{
			buffer.Clear();
			buffer.Add(currentPosition);
			requiresRepath = false;
			for (int i = this.currentPart; i < this.parts.Count; i++)
			{
				RichPathPart richPathPart = this.parts[i];
				RichFunnel richFunnel = richPathPart as RichFunnel;
				if (richFunnel != null)
				{
					if (i != 0)
					{
						buffer.Add(richFunnel.exactStart);
					}
					bool flag;
					richFunnel.Update((i == 0) ? currentPosition : richFunnel.exactStart, buffer, int.MaxValue, out flag, out requiresRepath);
					if (requiresRepath)
					{
						return;
					}
				}
				else
				{
					RichSpecial richSpecial = richPathPart as RichSpecial;
				}
			}
		}

		// Token: 0x040000A8 RID: 168
		private int currentPart;

		// Token: 0x040000A9 RID: 169
		private readonly List<RichPathPart> parts = new List<RichPathPart>();

		// Token: 0x040000AA RID: 170
		public Seeker seeker;

		// Token: 0x040000AB RID: 171
		public ITransform transform;
	}
}

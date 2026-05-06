using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200004F RID: 79
	public abstract class Path : IPathInternals
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00013A12 File Offset: 0x00011C12
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00013A1A File Offset: 0x00011C1A
		public PathState PipelineState { get; private set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00013A23 File Offset: 0x00011C23
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00013A2C File Offset: 0x00011C2C
		public PathCompleteState CompleteState
		{
			get
			{
				return this.completeState;
			}
			protected set
			{
				object obj = this.stateLock;
				lock (obj)
				{
					if (this.completeState != PathCompleteState.Error)
					{
						this.completeState = value;
					}
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00013A78 File Offset: 0x00011C78
		public bool error
		{
			get
			{
				return this.CompleteState == PathCompleteState.Error;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00013A83 File Offset: 0x00011C83
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00013A8B File Offset: 0x00011C8B
		public string errorLog { get; private set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00013A94 File Offset: 0x00011C94
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00013A9C File Offset: 0x00011C9C
		public int searchedNodes { get; protected set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00013AA5 File Offset: 0x00011CA5
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00013AAD File Offset: 0x00011CAD
		bool IPathInternals.Pooled { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00013AB6 File Offset: 0x00011CB6
		[Obsolete("Has been renamed to 'Pooled' to use more widely underestood terminology", true)]
		internal bool recycled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00013AB9 File Offset: 0x00011CB9
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00013AC1 File Offset: 0x00011CC1
		public ushort pathID { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00013ACA File Offset: 0x00011CCA
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00013AD2 File Offset: 0x00011CD2
		public int[] tagPenalties
		{
			get
			{
				return this.manualTagPenalties;
			}
			set
			{
				if (value == null || value.Length != 32)
				{
					this.manualTagPenalties = null;
					this.internalTagPenalties = Path.ZeroTagPenalties;
					return;
				}
				this.manualTagPenalties = value;
				this.internalTagPenalties = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00013AFF File Offset: 0x00011CFF
		public virtual bool FloodingPath
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00013B04 File Offset: 0x00011D04
		public float GetTotalLength()
		{
			if (this.vectorPath == null)
			{
				return float.PositiveInfinity;
			}
			float num = 0f;
			for (int i = 0; i < this.vectorPath.Count - 1; i++)
			{
				num += Vector3.Distance(this.vectorPath[i], this.vectorPath[i + 1]);
			}
			return num;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00013B60 File Offset: 0x00011D60
		public IEnumerator WaitForPath()
		{
			if (this.PipelineState == PathState.Created)
			{
				throw new InvalidOperationException("This path has not been started yet");
			}
			while (this.PipelineState != PathState.Returned)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00013B6F File Offset: 0x00011D6F
		public void BlockUntilCalculated()
		{
			AstarPath.BlockUntilCalculated(this);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00013B78 File Offset: 0x00011D78
		internal uint CalculateHScore(GraphNode node)
		{
			switch (this.heuristic)
			{
			case Heuristic.Manhattan:
			{
				Int3 position = node.position;
				uint num = (uint)((float)(Math.Abs(this.hTarget.x - position.x) + Math.Abs(this.hTarget.y - position.y) + Math.Abs(this.hTarget.z - position.z)) * this.heuristicScale);
				if (this.hTargetNode != null)
				{
					num = Math.Max(num, AstarPath.active.euclideanEmbedding.GetHeuristic(node.NodeIndex, this.hTargetNode.NodeIndex));
				}
				return num;
			}
			case Heuristic.DiagonalManhattan:
			{
				Int3 @int = this.GetHTarget() - node.position;
				@int.x = Math.Abs(@int.x);
				@int.y = Math.Abs(@int.y);
				@int.z = Math.Abs(@int.z);
				int num2 = Math.Min(@int.x, @int.z);
				int num3 = Math.Max(@int.x, @int.z);
				uint num = (uint)((float)(14 * num2 / 10 + (num3 - num2) + @int.y) * this.heuristicScale);
				if (this.hTargetNode != null)
				{
					num = Math.Max(num, AstarPath.active.euclideanEmbedding.GetHeuristic(node.NodeIndex, this.hTargetNode.NodeIndex));
				}
				return num;
			}
			case Heuristic.Euclidean:
			{
				uint num = (uint)((float)(this.GetHTarget() - node.position).costMagnitude * this.heuristicScale);
				if (this.hTargetNode != null)
				{
					num = Math.Max(num, AstarPath.active.euclideanEmbedding.GetHeuristic(node.NodeIndex, this.hTargetNode.NodeIndex));
				}
				return num;
			}
			default:
				return 0U;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00013D3F File Offset: 0x00011F3F
		public uint GetTagPenalty(int tag)
		{
			return (uint)this.internalTagPenalties[tag];
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00013D49 File Offset: 0x00011F49
		protected Int3 GetHTarget()
		{
			return this.hTarget;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013D51 File Offset: 0x00011F51
		public bool CanTraverse(GraphNode node)
		{
			if (this.traversalProvider != null)
			{
				return this.traversalProvider.CanTraverse(this, node);
			}
			return node.Walkable && ((this.enabledTags >> (int)node.Tag) & 1) != 0;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013D88 File Offset: 0x00011F88
		public uint GetTraversalCost(GraphNode node)
		{
			if (this.traversalProvider != null)
			{
				return this.traversalProvider.GetTraversalCost(this, node);
			}
			return this.GetTagPenalty((int)node.Tag) + node.Penalty;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00013DB3 File Offset: 0x00011FB3
		public virtual uint GetConnectionSpecialCost(GraphNode a, GraphNode b, uint currentCost)
		{
			return currentCost;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013DB6 File Offset: 0x00011FB6
		public bool IsDone()
		{
			return this.PipelineState > PathState.Processing;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00013DC4 File Offset: 0x00011FC4
		void IPathInternals.AdvanceState(PathState s)
		{
			object obj = this.stateLock;
			lock (obj)
			{
				this.PipelineState = (PathState)Math.Max((int)this.PipelineState, (int)s);
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00013E10 File Offset: 0x00012010
		[Obsolete("Use the 'PipelineState' property instead")]
		public PathState GetState()
		{
			return this.PipelineState;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00013E18 File Offset: 0x00012018
		public void FailWithError(string msg)
		{
			this.Error();
			if (this.errorLog != "")
			{
				this.errorLog = this.errorLog + "\n" + msg;
				return;
			}
			this.errorLog = msg;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00013E51 File Offset: 0x00012051
		[Obsolete("Use FailWithError instead")]
		protected void LogError(string msg)
		{
			this.Log(msg);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00013E5A File Offset: 0x0001205A
		[Obsolete("Use FailWithError instead")]
		protected void Log(string msg)
		{
			this.errorLog += msg;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00013E6E File Offset: 0x0001206E
		public void Error()
		{
			this.CompleteState = PathCompleteState.Error;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00013E78 File Offset: 0x00012078
		private void ErrorCheck()
		{
			if (!this.hasBeenReset)
			{
				this.FailWithError("Please use the static Construct function for creating paths, do not use the normal constructors.");
			}
			if (((IPathInternals)this).Pooled)
			{
				this.FailWithError("The path is currently in a path pool. Are you sending the path for calculation twice?");
			}
			if (this.pathHandler == null)
			{
				this.FailWithError("Field pathHandler is not set. Please report this bug.");
			}
			if (this.PipelineState > PathState.Processing)
			{
				this.FailWithError("This path has already been processed. Do not request a path with the same path object twice.");
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00013ED4 File Offset: 0x000120D4
		protected virtual void OnEnterPool()
		{
			if (this.vectorPath != null)
			{
				ListPool<Vector3>.Release(ref this.vectorPath);
			}
			if (this.path != null)
			{
				ListPool<GraphNode>.Release(ref this.path);
			}
			this.callback = null;
			this.immediateCallback = null;
			this.traversalProvider = null;
			this.pathHandler = null;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00013F24 File Offset: 0x00012124
		protected virtual void Reset()
		{
			if (AstarPath.active == null)
			{
				throw new NullReferenceException("No AstarPath object found in the scene. Make sure there is one or do not create paths in Awake");
			}
			this.hasBeenReset = true;
			this.PipelineState = PathState.Created;
			this.releasedNotSilent = false;
			this.pathHandler = null;
			this.callback = null;
			this.immediateCallback = null;
			this.errorLog = "";
			this.completeState = PathCompleteState.NotCalculated;
			this.path = ListPool<GraphNode>.Claim();
			this.vectorPath = ListPool<Vector3>.Claim();
			this.currentR = null;
			this.duration = 0f;
			this.searchedNodes = 0;
			if (this.nnConstraint is PathNNConstraint)
			{
				this.nnConstraint.graphMask = -1;
				this.nnConstraint.constrainArea = false;
				this.nnConstraint.area = -1;
				this.nnConstraint.constrainWalkability = true;
				this.nnConstraint.walkable = true;
				this.nnConstraint.distanceXZ = false;
				this.nnConstraint.constrainTags = true;
				this.nnConstraint.tags = -1;
				this.nnConstraint.constrainDistance = true;
				this.nnConstraint.constrainArea = true;
			}
			else
			{
				this.nnConstraint = PathNNConstraint.Default;
			}
			this.next = null;
			this.heuristic = AstarPath.active.heuristic;
			this.heuristicScale = AstarPath.active.heuristicScale;
			this.enabledTags = -1;
			this.tagPenalties = null;
			this.pathID = AstarPath.active.GetNextPathID();
			this.hTarget = Int3.zero;
			this.hTargetNode = null;
			this.traversalProvider = null;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000140A4 File Offset: 0x000122A4
		public void Claim(object o)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			for (int i = 0; i < this.claimed.Count; i++)
			{
				if (this.claimed[i] == o)
				{
					throw new ArgumentException("You have already claimed the path with that object (" + ((o != null) ? o.ToString() : null) + "). Are you claiming the path with the same object twice?");
				}
			}
			this.claimed.Add(o);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00014111 File Offset: 0x00012311
		[Obsolete("Use Release(o, true) instead")]
		internal void ReleaseSilent(object o)
		{
			this.Release(o, true);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001411C File Offset: 0x0001231C
		public void Release(object o, bool silent = false)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o");
			}
			for (int i = 0; i < this.claimed.Count; i++)
			{
				if (this.claimed[i] == o)
				{
					this.claimed.RemoveAt(i);
					if (!silent)
					{
						this.releasedNotSilent = true;
					}
					if (this.claimed.Count == 0 && this.releasedNotSilent)
					{
						PathPool.Pool(this);
					}
					return;
				}
			}
			if (this.claimed.Count == 0)
			{
				throw new ArgumentException("You are releasing a path which is not claimed at all (most likely it has been pooled already). Are you releasing the path with the same object (" + ((o != null) ? o.ToString() : null) + ") twice?\nCheck out the documentation on path pooling for help.");
			}
			throw new ArgumentException("You are releasing a path which has not been claimed with this object (" + ((o != null) ? o.ToString() : null) + "). Are you releasing the path with the same object twice?\nCheck out the documentation on path pooling for help.");
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000141DC File Offset: 0x000123DC
		protected virtual void Trace(PathNode from)
		{
			PathNode pathNode = from;
			int num = 0;
			while (pathNode != null)
			{
				pathNode = pathNode.parent;
				num++;
				if (num > 2048)
				{
					Debug.LogWarning("Infinite loop? >2048 node path. Remove this message if you really have that long paths (Path.cs, Trace method)");
					break;
				}
			}
			if (this.path.Capacity < num)
			{
				this.path.Capacity = num;
			}
			if (this.vectorPath.Capacity < num)
			{
				this.vectorPath.Capacity = num;
			}
			pathNode = from;
			for (int i = 0; i < num; i++)
			{
				this.path.Add(pathNode.node);
				pathNode = pathNode.parent;
			}
			int num2 = num / 2;
			for (int j = 0; j < num2; j++)
			{
				GraphNode graphNode = this.path[j];
				this.path[j] = this.path[num - j - 1];
				this.path[num - j - 1] = graphNode;
			}
			for (int k = 0; k < num; k++)
			{
				this.vectorPath.Add((Vector3)this.path[k].position);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000142F4 File Offset: 0x000124F4
		protected void DebugStringPrefix(PathLog logMode, StringBuilder text)
		{
			text.Append(this.error ? "Path Failed : " : "Path Completed : ");
			text.Append("Computation Time ");
			text.Append(this.duration.ToString((logMode == PathLog.Heavy) ? "0.000 ms " : "0.00 ms "));
			text.Append("Searched Nodes ").Append(this.searchedNodes);
			if (!this.error)
			{
				text.Append(" Path Length ");
				text.Append((this.path == null) ? "Null" : this.path.Count.ToString());
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000143A0 File Offset: 0x000125A0
		protected void DebugStringSuffix(PathLog logMode, StringBuilder text)
		{
			if (this.error)
			{
				text.Append("\nError: ").Append(this.errorLog);
			}
			if (logMode == PathLog.Heavy && !AstarPath.active.IsUsingMultithreading)
			{
				text.Append("\nCallback references ");
				if (this.callback != null)
				{
					text.Append(this.callback.Target.GetType().FullName).AppendLine();
				}
				else
				{
					text.AppendLine("NULL");
				}
			}
			text.Append("\nPath Number ").Append(this.pathID).Append(" (unique id)");
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00014440 File Offset: 0x00012640
		protected virtual string DebugString(PathLog logMode)
		{
			if (logMode == PathLog.None || (!this.error && logMode == PathLog.OnlyErrors))
			{
				return "";
			}
			StringBuilder debugStringBuilder = this.pathHandler.DebugStringBuilder;
			debugStringBuilder.Length = 0;
			this.DebugStringPrefix(logMode, debugStringBuilder);
			this.DebugStringSuffix(logMode, debugStringBuilder);
			return debugStringBuilder.ToString();
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001448B File Offset: 0x0001268B
		protected virtual void ReturnPath()
		{
			if (this.callback != null)
			{
				this.callback(this);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000144A4 File Offset: 0x000126A4
		protected void PrepareBase(PathHandler pathHandler)
		{
			if (pathHandler.PathID > this.pathID)
			{
				pathHandler.ClearPathIDs();
			}
			this.pathHandler = pathHandler;
			pathHandler.InitializeForPath(this);
			if (this.internalTagPenalties == null || this.internalTagPenalties.Length != 32)
			{
				this.internalTagPenalties = Path.ZeroTagPenalties;
			}
			try
			{
				this.ErrorCheck();
			}
			catch (Exception ex)
			{
				this.FailWithError(ex.Message);
			}
		}

		// Token: 0x060003CB RID: 971
		protected abstract void Prepare();

		// Token: 0x060003CC RID: 972 RVA: 0x0001451C File Offset: 0x0001271C
		protected virtual void Cleanup()
		{
		}

		// Token: 0x060003CD RID: 973
		protected abstract void Initialize();

		// Token: 0x060003CE RID: 974
		protected abstract void CalculateStep(long targetTick);

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0001451E File Offset: 0x0001271E
		PathHandler IPathInternals.PathHandler
		{
			get
			{
				return this.pathHandler;
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00014526 File Offset: 0x00012726
		void IPathInternals.OnEnterPool()
		{
			this.OnEnterPool();
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001452E File Offset: 0x0001272E
		void IPathInternals.Reset()
		{
			this.Reset();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00014536 File Offset: 0x00012736
		void IPathInternals.ReturnPath()
		{
			this.ReturnPath();
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001453E File Offset: 0x0001273E
		void IPathInternals.PrepareBase(PathHandler handler)
		{
			this.PrepareBase(handler);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00014547 File Offset: 0x00012747
		void IPathInternals.Prepare()
		{
			this.Prepare();
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001454F File Offset: 0x0001274F
		void IPathInternals.Cleanup()
		{
			this.Cleanup();
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00014557 File Offset: 0x00012757
		void IPathInternals.Initialize()
		{
			this.Initialize();
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001455F File Offset: 0x0001275F
		void IPathInternals.CalculateStep(long targetTick)
		{
			this.CalculateStep(targetTick);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00014568 File Offset: 0x00012768
		string IPathInternals.DebugString(PathLog logMode)
		{
			return this.DebugString(logMode);
		}

		// Token: 0x04000245 RID: 581
		protected PathHandler pathHandler;

		// Token: 0x04000246 RID: 582
		public OnPathDelegate callback;

		// Token: 0x04000247 RID: 583
		public OnPathDelegate immediateCallback;

		// Token: 0x04000249 RID: 585
		private object stateLock = new object();

		// Token: 0x0400024A RID: 586
		public ITraversalProvider traversalProvider;

		// Token: 0x0400024B RID: 587
		protected PathCompleteState completeState;

		// Token: 0x0400024D RID: 589
		public List<GraphNode> path;

		// Token: 0x0400024E RID: 590
		public List<Vector3> vectorPath;

		// Token: 0x0400024F RID: 591
		protected PathNode currentR;

		// Token: 0x04000250 RID: 592
		public float duration;

		// Token: 0x04000253 RID: 595
		protected bool hasBeenReset;

		// Token: 0x04000254 RID: 596
		public NNConstraint nnConstraint = PathNNConstraint.Default;

		// Token: 0x04000255 RID: 597
		internal Path next;

		// Token: 0x04000256 RID: 598
		public Heuristic heuristic;

		// Token: 0x04000257 RID: 599
		public float heuristicScale = 1f;

		// Token: 0x04000259 RID: 601
		protected GraphNode hTargetNode;

		// Token: 0x0400025A RID: 602
		protected Int3 hTarget;

		// Token: 0x0400025B RID: 603
		public int enabledTags = -1;

		// Token: 0x0400025C RID: 604
		private static readonly int[] ZeroTagPenalties = new int[32];

		// Token: 0x0400025D RID: 605
		protected int[] internalTagPenalties;

		// Token: 0x0400025E RID: 606
		protected int[] manualTagPenalties;

		// Token: 0x0400025F RID: 607
		private List<object> claimed = new List<object>();

		// Token: 0x04000260 RID: 608
		private bool releasedNotSilent;
	}
}

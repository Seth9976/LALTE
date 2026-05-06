using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;

namespace Pathfinding
{
	// Token: 0x0200003A RID: 58
	internal class GraphUpdateProcessor
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000294 RID: 660 RVA: 0x0000E990 File Offset: 0x0000CB90
		// (remove) Token: 0x06000295 RID: 661 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		public event Action OnGraphsUpdated;

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000E9FD File Offset: 0x0000CBFD
		public bool IsAnyGraphUpdateQueued
		{
			get
			{
				return this.graphUpdateQueue.Count > 0;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000EA0D File Offset: 0x0000CC0D
		public bool IsAnyGraphUpdateInProgress
		{
			get
			{
				return this.anyGraphUpdateInProgress;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public GraphUpdateProcessor(AstarPath astar)
		{
			this.astar = astar;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000EA82 File Offset: 0x0000CC82
		public AstarWorkItem GetWorkItem()
		{
			return new AstarWorkItem(new Action(this.QueueGraphUpdatesInternal), new Func<bool, bool>(this.ProcessGraphUpdates));
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		public void EnableMultithreading()
		{
			if (this.graphUpdateThread == null || !this.graphUpdateThread.IsAlive)
			{
				this.asyncUpdateProfilingSampler = CustomSampler.Create("Graph Update", false);
				this.graphUpdateThread = new Thread(new ThreadStart(this.ProcessGraphUpdatesAsync));
				this.graphUpdateThread.IsBackground = true;
				this.graphUpdateThread.Priority = global::System.Threading.ThreadPriority.Lowest;
				this.graphUpdateThread.Start();
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000EB14 File Offset: 0x0000CD14
		public void DisableMultithreading()
		{
			if (this.graphUpdateThread != null && this.graphUpdateThread.IsAlive)
			{
				this.exitAsyncThread.Set();
				if (!this.graphUpdateThread.Join(5000))
				{
					Debug.LogError("Graph update thread did not exit in 5 seconds");
				}
				this.graphUpdateThread = null;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000EB65 File Offset: 0x0000CD65
		public void AddToQueue(GraphUpdateObject ob)
		{
			this.graphUpdateQueue.Enqueue(ob);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000EB74 File Offset: 0x0000CD74
		private void QueueGraphUpdatesInternal()
		{
			while (this.graphUpdateQueue.Count > 0)
			{
				GraphUpdateObject graphUpdateObject = this.graphUpdateQueue.Dequeue();
				if (graphUpdateObject.internalStage != -2)
				{
					Debug.LogError("Expected remaining graph updates to be pending");
				}
				else
				{
					graphUpdateObject.internalStage = 0;
					foreach (object obj in this.astar.data.GetUpdateableGraphs())
					{
						IUpdatableGraph updatableGraph = (IUpdatableGraph)obj;
						NavGraph navGraph = updatableGraph as NavGraph;
						if (graphUpdateObject.nnConstraint == null || graphUpdateObject.nnConstraint.SuitableGraph(this.astar.data.GetGraphIndex(navGraph), navGraph))
						{
							GraphUpdateProcessor.GUOSingle guosingle = default(GraphUpdateProcessor.GUOSingle);
							guosingle.order = GraphUpdateProcessor.GraphUpdateOrder.GraphUpdate;
							guosingle.obj = graphUpdateObject;
							guosingle.graph = updatableGraph;
							graphUpdateObject.internalStage++;
							this.graphUpdateQueueRegular.Enqueue(guosingle);
						}
					}
				}
			}
			GraphModifier.TriggerEvent(GraphModifier.EventType.PreUpdate);
			this.anyGraphUpdateInProgress = true;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000EC8C File Offset: 0x0000CE8C
		private bool ProcessGraphUpdates(bool force)
		{
			if (force)
			{
				this.asyncGraphUpdatesComplete.WaitOne();
			}
			else if (!this.asyncGraphUpdatesComplete.WaitOne(0))
			{
				return false;
			}
			this.ProcessPostUpdates();
			if (!this.ProcessRegularUpdates(force))
			{
				return false;
			}
			GraphModifier.TriggerEvent(GraphModifier.EventType.PostUpdate);
			if (this.OnGraphsUpdated != null)
			{
				this.OnGraphsUpdated();
			}
			this.anyGraphUpdateInProgress = false;
			return true;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		private bool ProcessRegularUpdates(bool force)
		{
			while (this.graphUpdateQueueRegular.Count > 0)
			{
				GraphUpdateProcessor.GUOSingle guosingle = this.graphUpdateQueueRegular.Peek();
				GraphUpdateThreading graphUpdateThreading = guosingle.graph.CanUpdateAsync(guosingle.obj);
				if (force || !Application.isPlaying || this.graphUpdateThread == null || !this.graphUpdateThread.IsAlive)
				{
					graphUpdateThreading &= (GraphUpdateThreading)(-2);
				}
				if ((graphUpdateThreading & GraphUpdateThreading.UnityInit) != GraphUpdateThreading.UnityThread)
				{
					if (this.StartAsyncUpdatesIfQueued())
					{
						return false;
					}
					guosingle.graph.UpdateAreaInit(guosingle.obj);
				}
				if ((graphUpdateThreading & GraphUpdateThreading.SeparateThread) != GraphUpdateThreading.UnityThread)
				{
					this.graphUpdateQueueRegular.Dequeue();
					this.graphUpdateQueueAsync.Enqueue(guosingle);
					if ((graphUpdateThreading & GraphUpdateThreading.UnityPost) != GraphUpdateThreading.UnityThread && this.StartAsyncUpdatesIfQueued())
					{
						return false;
					}
				}
				else
				{
					if (this.StartAsyncUpdatesIfQueued())
					{
						return false;
					}
					this.graphUpdateQueueRegular.Dequeue();
					try
					{
						guosingle.graph.UpdateArea(guosingle.obj);
					}
					catch (Exception ex)
					{
						string text = "Error while updating graphs\n";
						Exception ex2 = ex;
						Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
					}
					if ((graphUpdateThreading & GraphUpdateThreading.UnityPost) != GraphUpdateThreading.UnityThread)
					{
						guosingle.graph.UpdateAreaPost(guosingle.obj);
					}
					guosingle.obj.internalStage--;
				}
			}
			return !this.StartAsyncUpdatesIfQueued();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000EE30 File Offset: 0x0000D030
		private bool StartAsyncUpdatesIfQueued()
		{
			if (this.graphUpdateQueueAsync.Count > 0)
			{
				this.asyncGraphUpdatesComplete.Reset();
				this.graphUpdateAsyncEvent.Set();
				return true;
			}
			return false;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000EE5C File Offset: 0x0000D05C
		private void ProcessPostUpdates()
		{
			while (this.graphUpdateQueuePost.Count > 0)
			{
				GraphUpdateProcessor.GUOSingle guosingle = this.graphUpdateQueuePost.Dequeue();
				if ((guosingle.graph.CanUpdateAsync(guosingle.obj) & GraphUpdateThreading.UnityPost) != GraphUpdateThreading.UnityThread)
				{
					try
					{
						guosingle.graph.UpdateAreaPost(guosingle.obj);
					}
					catch (Exception ex)
					{
						string text = "Error while updating graphs (post step)\n";
						Exception ex2 = ex;
						Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				guosingle.obj.internalStage--;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000EEF0 File Offset: 0x0000D0F0
		private void ProcessGraphUpdatesAsync()
		{
			AutoResetEvent[] array = new AutoResetEvent[] { this.graphUpdateAsyncEvent, this.exitAsyncThread };
			for (;;)
			{
				WaitHandle[] array2 = array;
				if (WaitHandle.WaitAny(array2) == 1)
				{
					break;
				}
				while (this.graphUpdateQueueAsync.Count > 0)
				{
					GraphUpdateProcessor.GUOSingle guosingle = this.graphUpdateQueueAsync.Dequeue();
					try
					{
						if (guosingle.order != GraphUpdateProcessor.GraphUpdateOrder.GraphUpdate)
						{
							throw new NotSupportedException(guosingle.order.ToString() ?? "");
						}
						guosingle.graph.UpdateArea(guosingle.obj);
						this.graphUpdateQueuePost.Enqueue(guosingle);
					}
					catch (Exception ex)
					{
						string text = "Exception while updating graphs:\n";
						Exception ex2 = ex;
						Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				this.asyncGraphUpdatesComplete.Set();
			}
			while (this.graphUpdateQueueAsync.Count > 0)
			{
				this.graphUpdateQueueAsync.Dequeue().obj.internalStage = -3;
			}
			this.asyncGraphUpdatesComplete.Set();
			Profiler.EndThreadProfiling();
		}

		// Token: 0x040001C0 RID: 448
		private readonly AstarPath astar;

		// Token: 0x040001C1 RID: 449
		private Thread graphUpdateThread;

		// Token: 0x040001C2 RID: 450
		private bool anyGraphUpdateInProgress;

		// Token: 0x040001C3 RID: 451
		private CustomSampler asyncUpdateProfilingSampler;

		// Token: 0x040001C4 RID: 452
		private readonly Queue<GraphUpdateObject> graphUpdateQueue = new Queue<GraphUpdateObject>();

		// Token: 0x040001C5 RID: 453
		private readonly Queue<GraphUpdateProcessor.GUOSingle> graphUpdateQueueAsync = new Queue<GraphUpdateProcessor.GUOSingle>();

		// Token: 0x040001C6 RID: 454
		private readonly Queue<GraphUpdateProcessor.GUOSingle> graphUpdateQueuePost = new Queue<GraphUpdateProcessor.GUOSingle>();

		// Token: 0x040001C7 RID: 455
		private readonly Queue<GraphUpdateProcessor.GUOSingle> graphUpdateQueueRegular = new Queue<GraphUpdateProcessor.GUOSingle>();

		// Token: 0x040001C8 RID: 456
		private readonly ManualResetEvent asyncGraphUpdatesComplete = new ManualResetEvent(true);

		// Token: 0x040001C9 RID: 457
		private readonly AutoResetEvent graphUpdateAsyncEvent = new AutoResetEvent(false);

		// Token: 0x040001CA RID: 458
		private readonly AutoResetEvent exitAsyncThread = new AutoResetEvent(false);

		// Token: 0x020000F5 RID: 245
		private enum GraphUpdateOrder
		{
			// Token: 0x04000618 RID: 1560
			GraphUpdate
		}

		// Token: 0x020000F6 RID: 246
		private struct GUOSingle
		{
			// Token: 0x04000619 RID: 1561
			public GraphUpdateProcessor.GraphUpdateOrder order;

			// Token: 0x0400061A RID: 1562
			public IUpdatableGraph graph;

			// Token: 0x0400061B RID: 1563
			public GraphUpdateObject obj;
		}
	}
}

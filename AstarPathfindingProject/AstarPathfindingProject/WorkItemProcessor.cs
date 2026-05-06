using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000049 RID: 73
	internal class WorkItemProcessor : IWorkItemContext
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00012EC0 File Offset: 0x000110C0
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00012EC8 File Offset: 0x000110C8
		public bool workItemsInProgressRightNow { get; private set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00012ED1 File Offset: 0x000110D1
		public bool anyQueued
		{
			get
			{
				return this.workItems.Count > 0;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00012EE1 File Offset: 0x000110E1
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00012EE9 File Offset: 0x000110E9
		public bool workItemsInProgress { get; private set; }

		// Token: 0x06000354 RID: 852 RVA: 0x00012EF2 File Offset: 0x000110F2
		void IWorkItemContext.QueueFloodFill()
		{
			this.queuedWorkItemFloodFill = true;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00012EFB File Offset: 0x000110FB
		void IWorkItemContext.SetGraphDirty(NavGraph graph)
		{
			this.anyGraphsDirty = true;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00012F04 File Offset: 0x00011104
		public void EnsureValidFloodFill()
		{
			if (this.queuedWorkItemFloodFill)
			{
				this.astar.hierarchicalGraph.RecalculateAll();
				return;
			}
			this.astar.hierarchicalGraph.RecalculateIfNecessary();
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00012F2F File Offset: 0x0001112F
		public WorkItemProcessor(AstarPath astar)
		{
			this.astar = astar;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00012F50 File Offset: 0x00011150
		public void OnFloodFill()
		{
			this.queuedWorkItemFloodFill = false;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00012F59 File Offset: 0x00011159
		public void AddWorkItem(AstarWorkItem item)
		{
			this.workItems.Enqueue(item);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012F68 File Offset: 0x00011168
		public bool ProcessWorkItems(bool force)
		{
			if (this.workItemsInProgressRightNow)
			{
				throw new Exception("Processing work items recursively. Please do not wait for other work items to be completed inside work items. If you think this is not caused by any of your scripts, this might be a bug.");
			}
			Physics2D.SyncTransforms();
			this.workItemsInProgressRightNow = true;
			this.astar.data.LockGraphStructure(true);
			while (this.workItems.Count > 0)
			{
				if (!this.workItemsInProgress)
				{
					this.workItemsInProgress = true;
					this.queuedWorkItemFloodFill = false;
				}
				AstarWorkItem astarWorkItem = this.workItems[0];
				bool flag;
				try
				{
					if (astarWorkItem.init != null)
					{
						astarWorkItem.init();
						astarWorkItem.init = null;
					}
					if (astarWorkItem.initWithContext != null)
					{
						astarWorkItem.initWithContext(this);
						astarWorkItem.initWithContext = null;
					}
					this.workItems[0] = astarWorkItem;
					if (astarWorkItem.update != null)
					{
						flag = astarWorkItem.update(force);
					}
					else
					{
						flag = astarWorkItem.updateWithContext == null || astarWorkItem.updateWithContext(this, force);
					}
				}
				catch
				{
					this.workItems.Dequeue();
					this.workItemsInProgressRightNow = false;
					this.astar.data.UnlockGraphStructure();
					throw;
				}
				if (!flag)
				{
					if (force)
					{
						Debug.LogError("Misbehaving WorkItem. 'force'=true but the work item did not complete.\nIf force=true is passed to a WorkItem it should always return true.");
					}
					this.workItemsInProgressRightNow = false;
					this.astar.data.UnlockGraphStructure();
					return false;
				}
				this.workItems.Dequeue();
			}
			this.EnsureValidFloodFill();
			if (this.anyGraphsDirty)
			{
				GraphModifier.TriggerEvent(GraphModifier.EventType.PostUpdate);
			}
			this.anyGraphsDirty = false;
			this.workItemsInProgressRightNow = false;
			this.workItemsInProgress = false;
			this.astar.data.UnlockGraphStructure();
			return true;
		}

		// Token: 0x04000228 RID: 552
		private readonly AstarPath astar;

		// Token: 0x04000229 RID: 553
		private readonly WorkItemProcessor.IndexedQueue<AstarWorkItem> workItems = new WorkItemProcessor.IndexedQueue<AstarWorkItem>();

		// Token: 0x0400022A RID: 554
		private bool queuedWorkItemFloodFill;

		// Token: 0x0400022B RID: 555
		private bool anyGraphsDirty = true;

		// Token: 0x020000FD RID: 253
		private class IndexedQueue<T>
		{
			// Token: 0x17000167 RID: 359
			public T this[int index]
			{
				get
				{
					if (index < 0 || index >= this.Count)
					{
						throw new IndexOutOfRangeException();
					}
					return this.buffer[(this.start + index) % this.buffer.Length];
				}
				set
				{
					if (index < 0 || index >= this.Count)
					{
						throw new IndexOutOfRangeException();
					}
					this.buffer[(this.start + index) % this.buffer.Length] = value;
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0003E91A File Offset: 0x0003CB1A
			// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0003E922 File Offset: 0x0003CB22
			public int Count { get; private set; }

			// Token: 0x060009E6 RID: 2534 RVA: 0x0003E92C File Offset: 0x0003CB2C
			public void Enqueue(T item)
			{
				if (this.Count == this.buffer.Length)
				{
					T[] array = new T[this.buffer.Length * 2];
					for (int i = 0; i < this.Count; i++)
					{
						array[i] = this[i];
					}
					this.buffer = array;
					this.start = 0;
				}
				this.buffer[(this.start + this.Count) % this.buffer.Length] = item;
				int count = this.Count;
				this.Count = count + 1;
			}

			// Token: 0x060009E7 RID: 2535 RVA: 0x0003E9B8 File Offset: 0x0003CBB8
			public T Dequeue()
			{
				if (this.Count == 0)
				{
					throw new InvalidOperationException();
				}
				T t = this.buffer[this.start];
				this.start = (this.start + 1) % this.buffer.Length;
				int count = this.Count;
				this.Count = count - 1;
				return t;
			}

			// Token: 0x04000630 RID: 1584
			private T[] buffer = new T[4];

			// Token: 0x04000631 RID: 1585
			private int start;
		}
	}
}

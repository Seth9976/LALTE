using System;
using System.Collections.Generic;
using System.Threading;

namespace Pathfinding.Util
{
	// Token: 0x020000C5 RID: 197
	public class ParallelWorkQueue<T>
	{
		// Token: 0x06000861 RID: 2145 RVA: 0x00038CBB File Offset: 0x00036EBB
		public ParallelWorkQueue(Queue<T> queue)
		{
			this.queue = queue;
			this.initialCount = queue.Count;
			this.threadCount = Math.Min(this.initialCount, Math.Max(1, AstarPath.CalculateThreadCount(ThreadCount.AutomaticHighLoad)));
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00038CF4 File Offset: 0x00036EF4
		public IEnumerable<int> Run(int progressTimeoutMillis)
		{
			if (this.initialCount != this.queue.Count)
			{
				throw new InvalidOperationException("Queue has been modified since the constructor");
			}
			if (this.initialCount == 0)
			{
				yield break;
			}
			this.waitEvents = new ManualResetEvent[this.threadCount];
			for (int i = 0; i < this.waitEvents.Length; i++)
			{
				this.waitEvents[i] = new ManualResetEvent(false);
				ThreadPool.QueueUserWorkItem(delegate(object threadIndex)
				{
					this.RunTask((int)threadIndex);
				}, i);
			}
			for (;;)
			{
				WaitHandle[] array = this.waitEvents;
				if (WaitHandle.WaitAll(array, progressTimeoutMillis))
				{
					break;
				}
				Queue<T> queue = this.queue;
				int count;
				lock (queue)
				{
					count = this.queue.Count;
				}
				yield return this.initialCount - count;
			}
			if (this.innerException != null)
			{
				throw this.innerException;
			}
			yield break;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00038D0C File Offset: 0x00036F0C
		private void RunTask(int threadIndex)
		{
			try
			{
				for (;;)
				{
					Queue<T> queue = this.queue;
					T t;
					lock (queue)
					{
						if (this.queue.Count == 0)
						{
							break;
						}
						t = this.queue.Dequeue();
					}
					this.action(t, threadIndex);
				}
			}
			catch (Exception ex)
			{
				this.innerException = ex;
				Queue<T> queue = this.queue;
				lock (queue)
				{
					this.queue.Clear();
				}
			}
			finally
			{
				this.waitEvents[threadIndex].Set();
			}
		}

		// Token: 0x040004E1 RID: 1249
		public Action<T, int> action;

		// Token: 0x040004E2 RID: 1250
		public readonly int threadCount;

		// Token: 0x040004E3 RID: 1251
		private readonly Queue<T> queue;

		// Token: 0x040004E4 RID: 1252
		private readonly int initialCount;

		// Token: 0x040004E5 RID: 1253
		private ManualResetEvent[] waitEvents;

		// Token: 0x040004E6 RID: 1254
		private Exception innerException;
	}
}

using System;
using System.Collections.Generic;

namespace Pathfinding
{
	// Token: 0x02000045 RID: 69
	internal class PathReturnQueue
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0001275A File Offset: 0x0001095A
		public PathReturnQueue(object pathsClaimedSilentlyBy)
		{
			this.pathsClaimedSilentlyBy = pathsClaimedSilentlyBy;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00012774 File Offset: 0x00010974
		public void Enqueue(Path path)
		{
			Queue<Path> queue = this.pathReturnQueue;
			lock (queue)
			{
				this.pathReturnQueue.Enqueue(path);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000127BC File Offset: 0x000109BC
		public void ReturnPaths(bool timeSlice)
		{
			long num = (timeSlice ? (DateTime.UtcNow.Ticks + 10000L) : 0L);
			int num2 = 0;
			for (;;)
			{
				Queue<Path> queue = this.pathReturnQueue;
				Path path;
				lock (queue)
				{
					if (this.pathReturnQueue.Count == 0)
					{
						break;
					}
					path = this.pathReturnQueue.Dequeue();
				}
				((IPathInternals)path).ReturnPath();
				((IPathInternals)path).AdvanceState(PathState.Returned);
				path.Release(this.pathsClaimedSilentlyBy, true);
				num2++;
				if (num2 > 5 && timeSlice)
				{
					num2 = 0;
					if (DateTime.UtcNow.Ticks >= num)
					{
						break;
					}
				}
			}
		}

		// Token: 0x04000218 RID: 536
		private Queue<Path> pathReturnQueue = new Queue<Path>();

		// Token: 0x04000219 RID: 537
		private object pathsClaimedSilentlyBy;
	}
}

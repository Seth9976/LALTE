using System;
using System.Threading;

namespace Pathfinding
{
	// Token: 0x02000046 RID: 70
	internal class ThreadControlQueue
	{
		// Token: 0x06000339 RID: 825 RVA: 0x0001286C File Offset: 0x00010A6C
		public ThreadControlQueue(int numReceivers)
		{
			this.numReceivers = numReceivers;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00012892 File Offset: 0x00010A92
		public bool IsEmpty
		{
			get
			{
				return this.head == null;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0001289D File Offset: 0x00010A9D
		public bool IsTerminating
		{
			get
			{
				return this.terminate;
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000128A8 File Offset: 0x00010AA8
		public void Block()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.blocked = true;
				this.block.Reset();
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000128F8 File Offset: 0x00010AF8
		public void Unblock()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.blocked = false;
				this.block.Set();
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00012948 File Offset: 0x00010B48
		public void Lock()
		{
			Monitor.Enter(this.lockObj);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00012955 File Offset: 0x00010B55
		public void Unlock()
		{
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00012964 File Offset: 0x00010B64
		public bool AllReceiversBlocked
		{
			get
			{
				object obj = this.lockObj;
				bool flag2;
				lock (obj)
				{
					flag2 = this.blocked && this.blockedReceivers == this.numReceivers;
				}
				return flag2;
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000129BC File Offset: 0x00010BBC
		public void PushFront(Path path)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				if (!this.terminate)
				{
					if (this.tail == null)
					{
						this.head = path;
						this.tail = path;
						if (this.starving && !this.blocked)
						{
							this.starving = false;
							this.block.Set();
						}
						else
						{
							this.starving = false;
						}
					}
					else
					{
						path.next = this.head;
						this.head = path;
					}
				}
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00012A58 File Offset: 0x00010C58
		public void Push(Path path)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				if (!this.terminate)
				{
					if (this.tail == null)
					{
						this.head = path;
						this.tail = path;
						if (this.starving && !this.blocked)
						{
							this.starving = false;
							this.block.Set();
						}
						else
						{
							this.starving = false;
						}
					}
					else
					{
						this.tail.next = path;
						this.tail = path;
					}
				}
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00012AF4 File Offset: 0x00010CF4
		private void Starving()
		{
			this.starving = true;
			this.block.Reset();
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00012B0C File Offset: 0x00010D0C
		public void TerminateReceivers()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.terminate = true;
				this.block.Set();
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00012B5C File Offset: 0x00010D5C
		public Path Pop()
		{
			Monitor.Enter(this.lockObj);
			Path path2;
			try
			{
				if (this.terminate)
				{
					this.blockedReceivers++;
					throw new ThreadControlQueue.QueueTerminationException();
				}
				if (this.head == null)
				{
					this.Starving();
				}
				while (this.blocked || this.starving)
				{
					this.blockedReceivers++;
					if (this.blockedReceivers > this.numReceivers)
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"More receivers are blocked than specified in constructor (",
							this.blockedReceivers.ToString(),
							" > ",
							this.numReceivers.ToString(),
							")"
						}));
					}
					Monitor.Exit(this.lockObj);
					this.block.WaitOne();
					Monitor.Enter(this.lockObj);
					if (this.terminate)
					{
						throw new ThreadControlQueue.QueueTerminationException();
					}
					this.blockedReceivers--;
					if (this.head == null)
					{
						this.Starving();
					}
				}
				Path path = this.head;
				Path next = this.head.next;
				if (next == null)
				{
					this.tail = null;
				}
				this.head.next = null;
				this.head = next;
				path2 = path;
			}
			finally
			{
				if (Monitor.IsEntered(this.lockObj))
				{
					Monitor.Exit(this.lockObj);
				}
			}
			return path2;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00012CD4 File Offset: 0x00010ED4
		public void ReceiverTerminated()
		{
			Monitor.Enter(this.lockObj);
			this.blockedReceivers++;
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00012CFC File Offset: 0x00010EFC
		public Path PopNoBlock(bool blockedBefore)
		{
			Path path;
			lock (this.lockObj)
			{
				if (this.terminate)
				{
					this.blockedReceivers++;
					throw new ThreadControlQueue.QueueTerminationException();
				}
				if (this.head == null)
				{
					this.Starving();
				}
				if (this.blocked || this.starving)
				{
					if (!blockedBefore)
					{
						this.blockedReceivers++;
						if (this.terminate)
						{
							throw new ThreadControlQueue.QueueTerminationException();
						}
						if (this.blockedReceivers != this.numReceivers && this.blockedReceivers > this.numReceivers)
						{
							throw new InvalidOperationException(string.Concat(new string[]
							{
								"More receivers are blocked than specified in constructor (",
								this.blockedReceivers.ToString(),
								" > ",
								this.numReceivers.ToString(),
								")"
							}));
						}
					}
					path = null;
				}
				else
				{
					if (blockedBefore)
					{
						this.blockedReceivers--;
					}
					Path path2 = this.head;
					Path next = this.head.next;
					if (next == null)
					{
						this.tail = null;
					}
					this.head.next = null;
					this.head = next;
					path = path2;
				}
			}
			return path;
		}

		// Token: 0x0400021A RID: 538
		private Path head;

		// Token: 0x0400021B RID: 539
		private Path tail;

		// Token: 0x0400021C RID: 540
		private readonly object lockObj = new object();

		// Token: 0x0400021D RID: 541
		private readonly int numReceivers;

		// Token: 0x0400021E RID: 542
		private bool blocked;

		// Token: 0x0400021F RID: 543
		private int blockedReceivers;

		// Token: 0x04000220 RID: 544
		private bool starving;

		// Token: 0x04000221 RID: 545
		private bool terminate;

		// Token: 0x04000222 RID: 546
		private ManualResetEvent block = new ManualResetEvent(true);

		// Token: 0x020000FC RID: 252
		public class QueueTerminationException : Exception
		{
		}
	}
}

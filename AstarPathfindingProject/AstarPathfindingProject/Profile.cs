using System;
using System.Diagnostics;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000099 RID: 153
	public class Profile
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x0002C46F File Offset: 0x0002A66F
		public int ControlValue()
		{
			return this.control;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002C477 File Offset: 0x0002A677
		public Profile(string name)
		{
			this.name = name;
			this.watch = new Stopwatch();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002C49C File Offset: 0x0002A69C
		public static void WriteCSV(string path, params Profile[] profiles)
		{
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002C49E File Offset: 0x0002A69E
		public void Run(Action action)
		{
			action();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002C4A6 File Offset: 0x0002A6A6
		[Conditional("PROFILE")]
		public void Start()
		{
			this.watch.Start();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002C4B3 File Offset: 0x0002A6B3
		[Conditional("PROFILE")]
		public void Stop()
		{
			this.counter++;
			this.watch.Stop();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0002C4CE File Offset: 0x0002A6CE
		[Conditional("PROFILE")]
		public void Log()
		{
			global::UnityEngine.Debug.Log(this.ToString());
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0002C4DB File Offset: 0x0002A6DB
		[Conditional("PROFILE")]
		public void ConsoleLog()
		{
			Console.WriteLine(this.ToString());
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002C4E8 File Offset: 0x0002A6E8
		[Conditional("PROFILE")]
		public void Stop(int control)
		{
			this.counter++;
			this.watch.Stop();
			if (this.control == 1073741824)
			{
				this.control = control;
				return;
			}
			if (this.control != control)
			{
				throw new Exception("Control numbers do not match " + this.control.ToString() + " != " + control.ToString());
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0002C554 File Offset: 0x0002A754
		[Conditional("PROFILE")]
		public void Control(Profile other)
		{
			if (this.ControlValue() != other.ControlValue())
			{
				throw new Exception(string.Concat(new string[]
				{
					"Control numbers do not match (",
					this.name,
					" ",
					other.name,
					") ",
					this.ControlValue().ToString(),
					" != ",
					other.ControlValue().ToString()
				}));
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0002C5D4 File Offset: 0x0002A7D4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.name,
				" #",
				this.counter.ToString(),
				" ",
				this.watch.Elapsed.TotalMilliseconds.ToString("0.0 ms"),
				" avg: ",
				(this.watch.Elapsed.TotalMilliseconds / (double)this.counter).ToString("0.00 ms")
			});
		}

		// Token: 0x0400041D RID: 1053
		private const bool PROFILE_MEM = false;

		// Token: 0x0400041E RID: 1054
		public readonly string name;

		// Token: 0x0400041F RID: 1055
		private readonly Stopwatch watch;

		// Token: 0x04000420 RID: 1056
		private int counter;

		// Token: 0x04000421 RID: 1057
		private long mem;

		// Token: 0x04000422 RID: 1058
		private long smem;

		// Token: 0x04000423 RID: 1059
		private int control = 1073741824;

		// Token: 0x04000424 RID: 1060
		private const bool dontCountFirst = false;
	}
}

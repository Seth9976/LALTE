using System;

namespace Rewired.Utils.Classes.Utility
{
	// Token: 0x0200049D RID: 1181
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class StopwatchBase
	{
		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002F7A RID: 12154
		// (set) Token: 0x06002F7B RID: 12155
		public abstract double offsetSeconds { get; set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002F7C RID: 12156
		// (set) Token: 0x06002F7D RID: 12157
		public abstract long offsetTicks { get; set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002F7E RID: 12158
		public abstract double elapsedSeconds { get; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002F7F RID: 12159
		public abstract double elapsedSecondsRaw { get; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002F80 RID: 12160
		public abstract long elapsedMilliseconds { get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002F81 RID: 12161
		public abstract long elapsedMillisecondsRaw { get; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002F82 RID: 12162
		public abstract long elapsedTicks { get; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002F83 RID: 12163
		public abstract long elapsedTicksRaw { get; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002F84 RID: 12164
		public abstract bool isRunning { get; }

		// Token: 0x06002F85 RID: 12165
		public abstract void Stop();

		// Token: 0x06002F86 RID: 12166
		public abstract void Start();

		// Token: 0x06002F87 RID: 12167
		public abstract void Reset();
	}
}

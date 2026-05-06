using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000015 RID: 21
	public struct Progress
	{
		// Token: 0x0600018C RID: 396 RVA: 0x000084B9 File Offset: 0x000066B9
		public Progress(float progress, string description)
		{
			this.progress = progress;
			this.description = description;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000084C9 File Offset: 0x000066C9
		public Progress MapTo(float min, float max, string prefix = null)
		{
			return new Progress(Mathf.Lerp(min, max, this.progress), prefix + this.description);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000084EC File Offset: 0x000066EC
		public override string ToString()
		{
			return this.progress.ToString("0.0") + " " + this.description;
		}

		// Token: 0x040000F5 RID: 245
		public readonly float progress;

		// Token: 0x040000F6 RID: 246
		public readonly string description;
	}
}

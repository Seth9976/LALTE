using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class AutoRepathPolicy
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000DE00 File Offset: 0x0000C000
		public virtual bool ShouldRecalculatePath(IAstarAI ai)
		{
			if (this.mode == AutoRepathPolicy.Mode.Never || float.IsPositiveInfinity(ai.destination.x))
			{
				return false;
			}
			float num = Time.time - this.lastRepathTime;
			if (this.mode == AutoRepathPolicy.Mode.EveryNSeconds)
			{
				return num >= this.interval;
			}
			float num2 = (ai.destination - this.lastDestination).sqrMagnitude / Mathf.Max((ai.position - this.lastDestination).sqrMagnitude, ai.radius * ai.radius) * (this.sensitivity * this.sensitivity);
			return num2 > 1f || float.IsNaN(num2) || num >= this.maximumInterval * (1f - Mathf.Sqrt(num2));
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000DECB File Offset: 0x0000C0CB
		public virtual void Reset()
		{
			this.lastRepathTime = float.NegativeInfinity;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		public virtual void DidRecalculatePath(Vector3 destination)
		{
			this.lastRepathTime = Time.time;
			this.lastDestination = destination;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000DEEC File Offset: 0x0000C0EC
		public void DrawGizmos(IAstarAI ai)
		{
			if (this.visualizeSensitivity && !float.IsPositiveInfinity(this.lastDestination.x))
			{
				float num = Mathf.Sqrt(Mathf.Max((ai.position - this.lastDestination).sqrMagnitude, ai.radius * ai.radius) / (this.sensitivity * this.sensitivity));
				Draw.Gizmos.CircleXZ(this.lastDestination, num, Color.magenta, 0f, 6.2831855f);
			}
		}

		// Token: 0x040001AC RID: 428
		public AutoRepathPolicy.Mode mode = AutoRepathPolicy.Mode.Dynamic;

		// Token: 0x040001AD RID: 429
		public float interval = 0.5f;

		// Token: 0x040001AE RID: 430
		public float sensitivity = 10f;

		// Token: 0x040001AF RID: 431
		public float maximumInterval = 2f;

		// Token: 0x040001B0 RID: 432
		public bool visualizeSensitivity;

		// Token: 0x040001B1 RID: 433
		private Vector3 lastDestination = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

		// Token: 0x040001B2 RID: 434
		private float lastRepathTime = float.NegativeInfinity;

		// Token: 0x020000F2 RID: 242
		public enum Mode
		{
			// Token: 0x0400060B RID: 1547
			Never,
			// Token: 0x0400060C RID: 1548
			EveryNSeconds,
			// Token: 0x0400060D RID: 1549
			Dynamic
		}
	}
}

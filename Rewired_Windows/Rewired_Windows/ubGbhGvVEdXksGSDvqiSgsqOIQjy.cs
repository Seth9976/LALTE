using System;
using System.Collections.Generic;

// Token: 0x0200017D RID: 381
internal static class ubGbhGvVEdXksGSDvqiSgsqOIQjy
{
	// Token: 0x040017B7 RID: 6071
	public static readonly IEqualityComparer<IntPtr> HETRzqiOwxkoEFJmXIahXYNbkYpi = new ubGbhGvVEdXksGSDvqiSgsqOIQjy.OUBGZXbmeGkUcoIdqtlYrpvrgcCYA();

	// Token: 0x0200017E RID: 382
	internal class OUBGZXbmeGkUcoIdqtlYrpvrgcCYA : EqualityComparer<IntPtr>
	{
		// Token: 0x06000B63 RID: 2915 RVA: 0x00009324 File Offset: 0x00007524
		public override bool Equals(IntPtr A_1, IntPtr A_2)
		{
			return A_1 == A_2;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0000932D File Offset: 0x0000752D
		public override int GetHashCode(IntPtr A_1)
		{
			return A_1.GetHashCode();
		}
	}
}

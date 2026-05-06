using System;

namespace Rewired.Platforms.Windows.DirectInput
{
	// Token: 0x020000CC RID: 204
	public struct DirectInputInputRange
	{
		// Token: 0x060006CD RID: 1741 RVA: 0x00005E4E File Offset: 0x0000404E
		public DirectInputInputRange(int A_1, int A_2)
		{
			this = default(DirectInputInputRange);
			this.Minimum = A_1;
			this.Maximum = A_2;
		}

		// Token: 0x040007E0 RID: 2016
		public int Minimum;

		// Token: 0x040007E1 RID: 2017
		public int Maximum;

		// Token: 0x040007E2 RID: 2018
		public const int NoMinimum = -2147483648;

		// Token: 0x040007E3 RID: 2019
		public const int NoMaximum = 2147483647;
	}
}

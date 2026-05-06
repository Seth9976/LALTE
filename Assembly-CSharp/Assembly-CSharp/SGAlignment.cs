using System;

// Token: 0x02000062 RID: 98
[Flags]
public enum SGAlignment
{
	// Token: 0x040005BC RID: 1468
	Invalid = 0,
	// Token: 0x040005BD RID: 1469
	HLeft = 1,
	// Token: 0x040005BE RID: 1470
	HCenter = 2,
	// Token: 0x040005BF RID: 1471
	HRight = 4,
	// Token: 0x040005C0 RID: 1472
	VTop = 8,
	// Token: 0x040005C1 RID: 1473
	VCenter = 16,
	// Token: 0x040005C2 RID: 1474
	VBottom = 32,
	// Token: 0x040005C3 RID: 1475
	AllHorizontal = 7,
	// Token: 0x040005C4 RID: 1476
	AllVertical = 56
}

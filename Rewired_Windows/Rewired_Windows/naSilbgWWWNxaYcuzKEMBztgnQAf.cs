using System;
using Rewired;
using Rewired.Utils.Classes.Data;

// Token: 0x02000291 RID: 657
internal abstract class naSilbgWWWNxaYcuzKEMBztgnQAf
{
	// Token: 0x060013A3 RID: 5027 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
	public naSilbgWWWNxaYcuzKEMBztgnQAf(byte A_1, naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo A_2)
	{
		this.nXynQIDCaHMmMEWiqJMjoCjZMPug = A_1;
		this.eVVOBMihtXLCqwmrNeHuceipVtPp = A_2;
	}

	// Token: 0x060013A4 RID: 5028
	public abstract void CwNzGKiwukgOrPrCcBDTwrHkfBDu(NativeBuffer, double);

	// Token: 0x04002C6C RID: 11372
	public readonly byte nXynQIDCaHMmMEWiqJMjoCjZMPug;

	// Token: 0x04002C6D RID: 11373
	public readonly naSilbgWWWNxaYcuzKEMBztgnQAf.HIDInfo eVVOBMihtXLCqwmrNeHuceipVtPp;

	// Token: 0x02000292 RID: 658
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class HIDInfo
	{
		// Token: 0x04002C6E RID: 11374
		public ushort usagePage;

		// Token: 0x04002C6F RID: 11375
		public ushort usage;

		// Token: 0x04002C70 RID: 11376
		public int dataIndex;

		// Token: 0x04002C71 RID: 11377
		public int bitSize;

		// Token: 0x04002C72 RID: 11378
		public int logicalMin;

		// Token: 0x04002C73 RID: 11379
		public int logicalMax;

		// Token: 0x04002C74 RID: 11380
		public int physicalMin;

		// Token: 0x04002C75 RID: 11381
		public int physicalMax;

		// Token: 0x04002C76 RID: 11382
		public uint units;

		// Token: 0x04002C77 RID: 11383
		public uint unitsExp;
	}
}

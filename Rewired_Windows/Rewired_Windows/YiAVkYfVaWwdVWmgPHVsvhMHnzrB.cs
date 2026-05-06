using System;
using System.Runtime.InteropServices;

// Token: 0x02000290 RID: 656
internal struct YiAVkYfVaWwdVWmgPHVsvhMHnzrB
{
	// Token: 0x17000312 RID: 786
	// (get) Token: 0x0600139F RID: 5023 RVA: 0x0000C858 File Offset: 0x0000AA58
	public bool mfzThJBopfpfZsHnazMrDDYERenR
	{
		get
		{
			return this.haAfRbDTVOroiiLICqIwfeqrzgbuA != IntPtr.Zero && this.MkVwLPUPECCOVcEqzSQmNQFpQZVSA > 0 && this.BdvfOgeLGegbCqEUUUlqWPXQJvs > 0;
		}
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0000C880 File Offset: 0x0000AA80
	public YiAVkYfVaWwdVWmgPHVsvhMHnzrB(IntPtr A_1, int A_2, int A_3)
	{
		this.haAfRbDTVOroiiLICqIwfeqrzgbuA = A_1;
		this.MkVwLPUPECCOVcEqzSQmNQFpQZVSA = A_2;
		this.BdvfOgeLGegbCqEUUUlqWPXQJvs = A_3;
		this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN = QejIIYftuBwaRAfYxAKkDeUhVEdpB.None;
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0000C89E File Offset: 0x0000AA9E
	public void yRmkMAxGIOJeXQKvneVcaqCRKUbv()
	{
		this.haAfRbDTVOroiiLICqIwfeqrzgbuA = IntPtr.Zero;
		this.MkVwLPUPECCOVcEqzSQmNQFpQZVSA = 0;
		this.BdvfOgeLGegbCqEUUUlqWPXQJvs = 0;
		this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN = QejIIYftuBwaRAfYxAKkDeUhVEdpB.None;
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x00038080 File Offset: 0x00036280
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		string text = "OutputReport:\n";
		text = text + "buffer = " + ((this.haAfRbDTVOroiiLICqIwfeqrzgbuA == IntPtr.Zero) ? "NULL" : ("Is Valid (" + this.haAfRbDTVOroiiLICqIwfeqrzgbuA.ToString() + ")")) + "\n";
		text = text + "bufferLength = " + this.MkVwLPUPECCOVcEqzSQmNQFpQZVSA.ToString() + "\n";
		text = text + "reportLength = " + this.BdvfOgeLGegbCqEUUUlqWPXQJvs.ToString() + "\n";
		string text2 = text;
		string text3 = "options = ";
		int msfZAMTnnBaSKwhzTEMpkDQhxVgN = (int)this.MSfZAMTnnBaSKwhzTEMpkDQhxVgN;
		text = text2 + text3 + msfZAMTnnBaSKwhzTEMpkDQhxVgN.ToString() + "\n";
		if (this.haAfRbDTVOroiiLICqIwfeqrzgbuA != IntPtr.Zero)
		{
			text += "Buffer data:\n";
			for (int i = 0; i < this.BdvfOgeLGegbCqEUUUlqWPXQJvs; i++)
			{
				text += Marshal.ReadByte(this.haAfRbDTVOroiiLICqIwfeqrzgbuA, i).ToString("X2");
				if (i < this.BdvfOgeLGegbCqEUUUlqWPXQJvs - 1)
				{
					text += ", ";
				}
			}
		}
		return text;
	}

	// Token: 0x04002C68 RID: 11368
	public IntPtr haAfRbDTVOroiiLICqIwfeqrzgbuA;

	// Token: 0x04002C69 RID: 11369
	public int MkVwLPUPECCOVcEqzSQmNQFpQZVSA;

	// Token: 0x04002C6A RID: 11370
	public int BdvfOgeLGegbCqEUUUlqWPXQJvs;

	// Token: 0x04002C6B RID: 11371
	public QejIIYftuBwaRAfYxAKkDeUhVEdpB MSfZAMTnnBaSKwhzTEMpkDQhxVgN;
}

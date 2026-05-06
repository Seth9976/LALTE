using System;
using System.Collections.Generic;
using Rewired.Utils;

// Token: 0x020000AE RID: 174
internal class RPvPKJsKVrSRHegDNaIXNZVgazQJ : bpUBssujIQEmBvpnBdumwnjFQXdl
{
	// Token: 0x060005BE RID: 1470 RVA: 0x000055B1 File Offset: 0x000037B1
	public RPvPKJsKVrSRHegDNaIXNZVgazQJ()
	{
		this.PWjCwFJMrZqYYamlxJCTJdRtptrg = new List<sxbfoaCjBEMXLuETApuzqSftzNNcA>();
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x000055C4 File Offset: 0x000037C4
	public override void sxVJoAgvYHgZiBaUCwuUIXBERhHT(sxbfoaCjBEMXLuETApuzqSftzNNcA A_1)
	{
		this.PWjCwFJMrZqYYamlxJCTJdRtptrg.Add(A_1);
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x000055D2 File Offset: 0x000037D2
	public float RkDdVVtLxlrNafQFvKiRYwsfJzfO(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.UYQoYVKRDaWOtYNMfDMExQxtUuFi.Length)
		{
			return 0f;
		}
		return RPvPKJsKVrSRHegDNaIXNZVgazQJ.iILoKzyfhxJaZWuDKwVFNgksEBfbA(this.UYQoYVKRDaWOtYNMfDMExQxtUuFi[A_1].YrgAYpAZDOaABbrREYaBPPjtMBtBA);
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x000055FB File Offset: 0x000037FB
	public int xJqsJLgfGiCAukWZRvmJOrQrLLueA(int A_1)
	{
		if (A_1 < 0 || A_1 >= this.UYQoYVKRDaWOtYNMfDMExQxtUuFi.Length)
		{
			return 0;
		}
		return (int)this.UYQoYVKRDaWOtYNMfDMExQxtUuFi[A_1].fMhqucJRJNsUdAJvmXXypyMclolM;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0000561B File Offset: 0x0000381B
	public override void IfAnJJTrbwbpmZnHWfaFBeORBebOA()
	{
		if (this.ZvKESmAxPJZwAdTSzVnDQnUvnsdGA)
		{
			return;
		}
		this.ZvKESmAxPJZwAdTSzVnDQnUvnsdGA = true;
		this.UYQoYVKRDaWOtYNMfDMExQxtUuFi = this.PWjCwFJMrZqYYamlxJCTJdRtptrg.ToArray();
		this.PWjCwFJMrZqYYamlxJCTJdRtptrg = null;
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00002C2D File Offset: 0x00000E2D
	private static float iILoKzyfhxJaZWuDKwVFNgksEBfbA(int A_0)
	{
		if (A_0 == 0)
		{
			return 0f;
		}
		return MathTools.Clamp((float)MathTools.Abs(A_0) / 65535f * (float)MathTools.Sign(A_0), -1f, 1f);
	}

	// Token: 0x04000717 RID: 1815
	private List<sxbfoaCjBEMXLuETApuzqSftzNNcA> PWjCwFJMrZqYYamlxJCTJdRtptrg;

	// Token: 0x04000718 RID: 1816
	private sxbfoaCjBEMXLuETApuzqSftzNNcA[] UYQoYVKRDaWOtYNMfDMExQxtUuFi;

	// Token: 0x04000719 RID: 1817
	private bool ZvKESmAxPJZwAdTSzVnDQnUvnsdGA;
}

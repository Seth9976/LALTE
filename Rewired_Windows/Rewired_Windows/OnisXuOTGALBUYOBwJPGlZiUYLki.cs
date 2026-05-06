using System;
using Rewired.Utils;

// Token: 0x020002B5 RID: 693
internal class OnisXuOTGALBUYOBwJPGlZiUYLki
{
	// Token: 0x1400002B RID: 43
	// (add) Token: 0x0600141E RID: 5150 RVA: 0x0003995C File Offset: 0x00037B5C
	// (remove) Token: 0x0600141F RID: 5151 RVA: 0x00039994 File Offset: 0x00037B94
	public event Action UtKpjVHxCjmuqBcXEsXDJGhRYrer;

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06001420 RID: 5152 RVA: 0x0000CEA3 File Offset: 0x0000B0A3
	// (set) Token: 0x06001421 RID: 5153 RVA: 0x0000CEB1 File Offset: 0x0000B0B1
	public float dpDctmUGVNXkFOaLSKQoOHLGroeG
	{
		get
		{
			return this.FEEeEkWjCIfKTviryUUqvQmlHaGH(this.dRdchtHhNhGzGPPfZSNuItLJfGvaA);
		}
		set
		{
			this.dRdchtHhNhGzGPPfZSNuItLJfGvaA = this.aAecELGuxDzWBVOWLGZWQSEukYoT(value);
			if (this.UtKpjVHxCjmuqBcXEsXDJGhRYrer != null)
			{
				this.UtKpjVHxCjmuqBcXEsXDJGhRYrer.Invoke();
			}
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x0000CED3 File Offset: 0x0000B0D3
	// (set) Token: 0x06001423 RID: 5155 RVA: 0x0000CEDB File Offset: 0x0000B0DB
	public int bixaqUKvUdJEoeZestXAdanMNdddb
	{
		get
		{
			return this.dRdchtHhNhGzGPPfZSNuItLJfGvaA;
		}
		set
		{
			this.dRdchtHhNhGzGPPfZSNuItLJfGvaA = value;
			if (this.UtKpjVHxCjmuqBcXEsXDJGhRYrer != null)
			{
				this.UtKpjVHxCjmuqBcXEsXDJGhRYrer.Invoke();
			}
		}
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0000CEF7 File Offset: 0x0000B0F7
	public OnisXuOTGALBUYOBwJPGlZiUYLki(int A_1, int A_2)
	{
		this.eNIWPBJGopsarlegEMUPbrqpsZcb = A_1;
		this.cLGkiOAanoeaOCfGwfDxGTwDUQgkB = A_2;
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0000CF0D File Offset: 0x0000B10D
	private float FEEeEkWjCIfKTviryUUqvQmlHaGH(int A_1)
	{
		return MathTools.Clamp((float)A_1 / (float)this.cLGkiOAanoeaOCfGwfDxGTwDUQgkB, 0f, 1f);
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0000CF28 File Offset: 0x0000B128
	private int aAecELGuxDzWBVOWLGZWQSEukYoT(float A_1)
	{
		return MathTools.Clamp((int)(A_1 * (float)this.cLGkiOAanoeaOCfGwfDxGTwDUQgkB), this.eNIWPBJGopsarlegEMUPbrqpsZcb, this.cLGkiOAanoeaOCfGwfDxGTwDUQgkB);
	}

	// Token: 0x04002E63 RID: 11875
	private int dRdchtHhNhGzGPPfZSNuItLJfGvaA;

	// Token: 0x04002E64 RID: 11876
	private int eNIWPBJGopsarlegEMUPbrqpsZcb;

	// Token: 0x04002E65 RID: 11877
	private int cLGkiOAanoeaOCfGwfDxGTwDUQgkB;
}

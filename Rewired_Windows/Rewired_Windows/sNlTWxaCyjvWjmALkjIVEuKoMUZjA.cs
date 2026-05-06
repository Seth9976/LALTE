using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

// Token: 0x02000109 RID: 265
[DefaultMember("Item")]
[StructLayout(0, Pack = 4)]
internal struct sNlTWxaCyjvWjmALkjIVEuKoMUZjA : IEquatable<sNlTWxaCyjvWjmALkjIVEuKoMUZjA>, IFormattable
{
	// Token: 0x060009CF RID: 2511 RVA: 0x000085D0 File Offset: 0x000067D0
	public sNlTWxaCyjvWjmALkjIVEuKoMUZjA(float A_1)
	{
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_1;
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_1;
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x000085E0 File Offset: 0x000067E0
	public sNlTWxaCyjvWjmALkjIVEuKoMUZjA(float A_1, float A_2)
	{
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_1;
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_2;
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x000085F0 File Offset: 0x000067F0
	public sNlTWxaCyjvWjmALkjIVEuKoMUZjA(float[] A_1)
	{
		if (A_1 == null)
		{
			throw new ArgumentNullException("values");
		}
		if (A_1.Length != 2)
		{
			throw new ArgumentOutOfRangeException("values", "There must be two and only two input values for Vector2.");
		}
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_1[0];
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_1[1];
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00008628 File Offset: 0x00006828
	public bool oxbUpUDOUtpWCdQMAkNlWpmrDAikA
	{
		get
		{
			return GIOExGkqNhqZSdcEOhCgBmalInxYA.KUBMgNWWLpjGEbnkAcciKzsYgZQhA(this.cLtYDLlFQWPUbhuqeJpqePaFXfqV * this.cLtYDLlFQWPUbhuqeJpqePaFXfqV + this.UydCBCEBwmBRSokMcVkvzNzVaAXH * this.UydCBCEBwmBRSokMcVkvzNzVaAXH);
		}
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0000864A File Offset: 0x0000684A
	public bool EXcNhaHNQogkrDwzjojCFopFtDPdA
	{
		get
		{
			return this.cLtYDLlFQWPUbhuqeJpqePaFXfqV == 0f && this.UydCBCEBwmBRSokMcVkvzNzVaAXH == 0f;
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00008668 File Offset: 0x00006868
	// (set) Token: 0x060009D5 RID: 2517 RVA: 0x00008690 File Offset: 0x00006890
	public float HujgurddDZHvQmQJKkPMdiUfbjXIb
	{
		get
		{
			if (A_1 == 0)
			{
				return this.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
			}
			if (A_1 != 1)
			{
				throw new ArgumentOutOfRangeException("index", "Indices for Vector2 run from 0 to 1, inclusive.");
			}
			return this.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		}
		set
		{
			if (A_1 == 0)
			{
				this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = value;
				return;
			}
			if (A_1 != 1)
			{
				throw new ArgumentOutOfRangeException("index", "Indices for Vector2 run from 0 to 1, inclusive.");
			}
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH = value;
		}
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000086BA File Offset: 0x000068BA
	public float TfcoITEHymUuFoVrUrTpUjHRPjEI()
	{
		return (float)Math.Sqrt((double)(this.cLtYDLlFQWPUbhuqeJpqePaFXfqV * this.cLtYDLlFQWPUbhuqeJpqePaFXfqV + this.UydCBCEBwmBRSokMcVkvzNzVaAXH * this.UydCBCEBwmBRSokMcVkvzNzVaAXH));
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x000086DE File Offset: 0x000068DE
	public float VodgWDaHSreAFPPyPgcycEfbTeAI()
	{
		return this.cLtYDLlFQWPUbhuqeJpqePaFXfqV * this.cLtYDLlFQWPUbhuqeJpqePaFXfqV + this.UydCBCEBwmBRSokMcVkvzNzVaAXH * this.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0002B378 File Offset: 0x00029578
	public void TQdakdvdbSQxudQUDuzFFLfUUKqN()
	{
		float num = this.TfcoITEHymUuFoVrUrTpUjHRPjEI();
		if (!GIOExGkqNhqZSdcEOhCgBmalInxYA.EXcNhaHNQogkrDwzjojCFopFtDPdA(num))
		{
			float num2 = 1f / num;
			this.cLtYDLlFQWPUbhuqeJpqePaFXfqV *= num2;
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH *= num2;
		}
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x000086FB File Offset: 0x000068FB
	public float[] yamXfyrAmPqCCqsXjQmFuotrwOjX()
	{
		return new float[] { this.cLtYDLlFQWPUbhuqeJpqePaFXfqV, this.UydCBCEBwmBRSokMcVkvzNzVaAXH };
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x00008715 File Offset: 0x00006915
	public static void fEtBoqTTEIAJPXQjFupucJjmOZck(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x0000873C File Offset: 0x0000693C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA fEtBoqTTEIAJPXQjFupucJjmOZck(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0000875D File Offset: 0x0000695D
	public static void fEtBoqTTEIAJPXQjFupucJjmOZck(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref float A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1);
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0000877C File Offset: 0x0000697C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA fEtBoqTTEIAJPXQjFupucJjmOZck(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00008793 File Offset: 0x00006993
	public static void UOrQLHVKeiACkTqHZzZuYOOoUAwm(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x000087BA File Offset: 0x000069BA
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA UOrQLHVKeiACkTqHZzZuYOOoUAwm(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x000087DB File Offset: 0x000069DB
	public static void UOrQLHVKeiACkTqHZzZuYOOoUAwm(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref float A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1);
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x000087FA File Offset: 0x000069FA
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA UOrQLHVKeiACkTqHZzZuYOOoUAwm(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1);
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x00008811 File Offset: 0x00006A11
	public static void UOrQLHVKeiACkTqHZzZuYOOoUAwm(ref float A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00008830 File Offset: 0x00006A30
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA UOrQLHVKeiACkTqHZzZuYOOoUAwm(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x00008847 File Offset: 0x00006A47
	public static void esXlAnutHgufFNPOBsFHxTSjTClt(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1);
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x00008864 File Offset: 0x00006A64
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA esXlAnutHgufFNPOBsFHxTSjTClt(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1);
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0000887B File Offset: 0x00006A7B
	public static void esXlAnutHgufFNPOBsFHxTSjTClt(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x000088A2 File Offset: 0x00006AA2
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA esXlAnutHgufFNPOBsFHxTSjTClt(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x000088C3 File Offset: 0x00006AC3
	public static void eepyklyhQnhuUKeXZaKnWzSWTYQ(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV / A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH / A_1);
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x000088E0 File Offset: 0x00006AE0
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA eepyklyhQnhuUKeXZaKnWzSWTYQ(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV / A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH / A_1);
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x000088F7 File Offset: 0x00006AF7
	public static void eepyklyhQnhuUKeXZaKnWzSWTYQ(float A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 / A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 / A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x00008914 File Offset: 0x00006B14
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA eepyklyhQnhuUKeXZaKnWzSWTYQ(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 / A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 / A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0000892B File Offset: 0x00006B2B
	public static void BttdccBOBsugFbVwAnqzockeYSPA(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		A_1 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(-A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV, -A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x00008946 File Offset: 0x00006B46
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA BttdccBOBsugFbVwAnqzockeYSPA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(-A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV, -A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0002B3B8 File Offset: 0x000295B8
	public static void hazHhhyyugedRGBuCRsdFIEpEIeV(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, float A_3, float A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_5)
	{
		A_5 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_3 * (A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV) + A_4 * (A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV), A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_3 * (A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH) + A_4 * (A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH));
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0002B420 File Offset: 0x00029620
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA hazHhhyyugedRGBuCRsdFIEpEIeV(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, float A_3, float A_4)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.hazHhhyyugedRGBuCRsdFIEpEIeV(ref A_0, ref A_1, ref A_2, A_3, A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0002B440 File Offset: 0x00029640
	public static void pjuTfFOURnhnTDVlDebfhYBQODHt(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		num = ((num > A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV) ? A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV : num);
		num = ((num < A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV) ? A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV : num);
		float num2 = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		num2 = ((num2 > A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH) ? A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH : num2);
		num2 = ((num2 < A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH) ? A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH : num2);
		A_3 = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(num, num2);
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0002B4B4 File Offset: 0x000296B4
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA pjuTfFOURnhnTDVlDebfhYBQODHt(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.pjuTfFOURnhnTDVlDebfhYBQODHt(ref A_0, ref A_1, ref A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0002B4D0 File Offset: 0x000296D0
	public void ljasbUvbOIEvTpwMKgDpKqpSqcNIb()
	{
		this.cLtYDLlFQWPUbhuqeJpqePaFXfqV = ((this.cLtYDLlFQWPUbhuqeJpqePaFXfqV < 0f) ? 0f : ((this.cLtYDLlFQWPUbhuqeJpqePaFXfqV > 1f) ? 1f : this.cLtYDLlFQWPUbhuqeJpqePaFXfqV));
		this.UydCBCEBwmBRSokMcVkvzNzVaAXH = ((this.UydCBCEBwmBRSokMcVkvzNzVaAXH < 0f) ? 0f : ((this.UydCBCEBwmBRSokMcVkvzNzVaAXH > 1f) ? 1f : this.UydCBCEBwmBRSokMcVkvzNzVaAXH));
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0002B548 File Offset: 0x00029748
	public static void cDRTuOHpQPoLKIebVEapXMoumauO(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out float A_2)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		float num2 = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		A_2 = (float)Math.Sqrt((double)(num * num + num2 * num2));
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x0002B584 File Offset: 0x00029784
	public static float cDRTuOHpQPoLKIebVEapXMoumauO(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		float num2 = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		return (float)Math.Sqrt((double)(num * num + num2 * num2));
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0002B5BC File Offset: 0x000297BC
	public static void JNKsnATHfCTNJNOReLMrSaFxPyje(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out float A_2)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		float num2 = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		A_2 = num * num + num2 * num2;
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0002B5F0 File Offset: 0x000297F0
	public static float JNKsnATHfCTNJNOReLMrSaFxPyje(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		float num2 = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		return num * num + num2 * num2;
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0000895B File Offset: 0x00006B5B
	public static void DsoKKvFjHNAjJKdLTFVbxlIgrfYS(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out float A_2)
	{
		A_2 = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x0000897A File Offset: 0x00006B7A
	public static float DsoKKvFjHNAjJKdLTFVbxlIgrfYS(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x00008997 File Offset: 0x00006B97
	public static void TQdakdvdbSQxudQUDuzFFLfUUKqN(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		A_1 = A_0;
		A_1.TQdakdvdbSQxudQUDuzFFLfUUKqN();
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x000089AB File Offset: 0x00006BAB
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA TQdakdvdbSQxudQUDuzFFLfUUKqN(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0)
	{
		A_0.TQdakdvdbSQxudQUDuzFFLfUUKqN();
		return A_0;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x000089B5 File Offset: 0x00006BB5
	public static void dOanLGaLBMiozsVHeTQuBecFxfin(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, float A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3)
	{
		A_3.cLtYDLlFQWPUbhuqeJpqePaFXfqV = GIOExGkqNhqZSdcEOhCgBmalInxYA.dOanLGaLBMiozsVHeTQuBecFxfin(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_2);
		A_3.UydCBCEBwmBRSokMcVkvzNzVaAXH = GIOExGkqNhqZSdcEOhCgBmalInxYA.dOanLGaLBMiozsVHeTQuBecFxfin(A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH, A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH, A_2);
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0002B620 File Offset: 0x00029820
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA dOanLGaLBMiozsVHeTQuBecFxfin(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, float A_2)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.dOanLGaLBMiozsVHeTQuBecFxfin(ref A_0, ref A_1, A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x000089E7 File Offset: 0x00006BE7
	public static void nTzMFxCMMhTEmSfsCVbdyebpKwAK(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, float A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3)
	{
		A_2 = GIOExGkqNhqZSdcEOhCgBmalInxYA.nTzMFxCMMhTEmSfsCVbdyebpKwAK(A_2);
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.dOanLGaLBMiozsVHeTQuBecFxfin(ref A_0, ref A_1, A_2, out A_3);
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x0002B63C File Offset: 0x0002983C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA nTzMFxCMMhTEmSfsCVbdyebpKwAK(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, float A_2)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.nTzMFxCMMhTEmSfsCVbdyebpKwAK(ref A_0, ref A_1, A_2, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x0002B658 File Offset: 0x00029858
	public static void bnSiwqwsZZJQXigYSDlgGWqVyqUvA(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3, float A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_5)
	{
		float num = A_4 * A_4;
		float num2 = A_4 * num;
		float num3 = 2f * num2 - 3f * num + 1f;
		float num4 = -2f * num2 + 3f * num;
		float num5 = num2 - 2f * num + A_4;
		float num6 = num2 - num;
		A_5.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * num3 + A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV * num4 + A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV * num5 + A_3.cLtYDLlFQWPUbhuqeJpqePaFXfqV * num6;
		A_5.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * num3 + A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH * num4 + A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH * num5 + A_3.UydCBCEBwmBRSokMcVkvzNzVaAXH * num6;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x0002B704 File Offset: 0x00029904
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA bnSiwqwsZZJQXigYSDlgGWqVyqUvA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3, float A_4)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.bnSiwqwsZZJQXigYSDlgGWqVyqUvA(ref A_0, ref A_1, ref A_2, ref A_3, A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x0002B724 File Offset: 0x00029924
	public static void yXkeefCgflyFizlRPhkMxmMhBmiIA(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3, float A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_5)
	{
		float num = A_4 * A_4;
		float num2 = A_4 * num;
		A_5.cLtYDLlFQWPUbhuqeJpqePaFXfqV = 0.5f * (2f * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV + (-A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV) * A_4 + (2f * A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - 5f * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV + 4f * A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_3.cLtYDLlFQWPUbhuqeJpqePaFXfqV) * num + (-A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + 3f * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV - 3f * A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_3.cLtYDLlFQWPUbhuqeJpqePaFXfqV) * num2);
		A_5.UydCBCEBwmBRSokMcVkvzNzVaAXH = 0.5f * (2f * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH + (-A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH) * A_4 + (2f * A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - 5f * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH + 4f * A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_3.UydCBCEBwmBRSokMcVkvzNzVaAXH) * num + (-A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + 3f * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH - 3f * A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_3.UydCBCEBwmBRSokMcVkvzNzVaAXH) * num2);
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x0002B848 File Offset: 0x00029A48
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA yXkeefCgflyFizlRPhkMxmMhBmiIA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_3, float A_4)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.yXkeefCgflyFizlRPhkMxmMhBmiIA(ref A_0, ref A_1, ref A_2, ref A_3, A_4, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x0002B868 File Offset: 0x00029A68
	public static void kbdTmQNdCVmcxHgOTSLcVKDqpxdS(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV = ((A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV > A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV) ? A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV : A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV);
		A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH = ((A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH > A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH) ? A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH : A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x0002B8BC File Offset: 0x00029ABC
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA kbdTmQNdCVmcxHgOTSLcVKDqpxdS(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.kbdTmQNdCVmcxHgOTSLcVKDqpxdS(ref A_0, ref A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x0002B8D8 File Offset: 0x00029AD8
	public static void dZEtoiFeqXbhCiMMDeoCxdHUVRnv(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV = ((A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV < A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV) ? A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV : A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV);
		A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH = ((A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH < A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH) ? A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH : A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x0002B92C File Offset: 0x00029B2C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA dZEtoiFeqXbhCiMMDeoCxdHUVRnv(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.dZEtoiFeqXbhCiMMDeoCxdHUVRnv(ref A_0, ref A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x0002B948 File Offset: 0x00029B48
	public static void NhaPUWPLumfmJztUyZUcGeJzMIxA(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_2)
	{
		float num = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
		A_2.cLtYDLlFQWPUbhuqeJpqePaFXfqV = A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - 2f * num * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV;
		A_2.UydCBCEBwmBRSokMcVkvzNzVaAXH = A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - 2f * num * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH;
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x0002B9A8 File Offset: 0x00029BA8
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA NhaPUWPLumfmJztUyZUcGeJzMIxA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA.NhaPUWPLumfmJztUyZUcGeJzMIxA(ref A_0, ref A_1, out sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
		return sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x0002B9C4 File Offset: 0x00029BC4
	public static void MINcUPNKBAUSOuPppJLUqikwqdOd(sNlTWxaCyjvWjmALkjIVEuKoMUZjA[] A_0, params sNlTWxaCyjvWjmALkjIVEuKoMUZjA[] A_1)
	{
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (A_0.Length < A_1.Length)
		{
			throw new ArgumentOutOfRangeException("destination", "The destination array must be of same length or larger length than the source array.");
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA = A_1[i];
			for (int j = 0; j < i; j++)
			{
				sNlTWxaCyjvWjmALkjIVEuKoMUZjA = sNlTWxaCyjvWjmALkjIVEuKoMUZjA.YgzGQYBcqHdhckNQtzbEJXBbbnIXA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA, sNlTWxaCyjvWjmALkjIVEuKoMUZjA.PdGeFdJVhJebZPveWgcqGsQlazUB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA.DsoKKvFjHNAjJKdLTFVbxlIgrfYS(A_0[j], sNlTWxaCyjvWjmALkjIVEuKoMUZjA) / sNlTWxaCyjvWjmALkjIVEuKoMUZjA.DsoKKvFjHNAjJKdLTFVbxlIgrfYS(A_0[j], A_0[j]), A_0[j]));
			}
			A_0[i] = sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		}
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x0002BA64 File Offset: 0x00029C64
	public static void VgunZReemOazWVPwHbLMERWkqSPwA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA[] A_0, params sNlTWxaCyjvWjmALkjIVEuKoMUZjA[] A_1)
	{
		if (A_1 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (A_0.Length < A_1.Length)
		{
			throw new ArgumentOutOfRangeException("destination", "The destination array must be of same length or larger length than the source array.");
		}
		for (int i = 0; i < A_1.Length; i++)
		{
			sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA = A_1[i];
			for (int j = 0; j < i; j++)
			{
				sNlTWxaCyjvWjmALkjIVEuKoMUZjA = sNlTWxaCyjvWjmALkjIVEuKoMUZjA.YgzGQYBcqHdhckNQtzbEJXBbbnIXA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA, sNlTWxaCyjvWjmALkjIVEuKoMUZjA.PdGeFdJVhJebZPveWgcqGsQlazUB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA.DsoKKvFjHNAjJKdLTFVbxlIgrfYS(A_0[j], sNlTWxaCyjvWjmALkjIVEuKoMUZjA), A_0[j]));
			}
			sNlTWxaCyjvWjmALkjIVEuKoMUZjA.TQdakdvdbSQxudQUDuzFFLfUUKqN();
			A_0[i] = sNlTWxaCyjvWjmALkjIVEuKoMUZjA;
		}
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x0000873C File Offset: 0x0000693C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA fQhAhrAvKUALNHupfuiTyFQleikW(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x000088A2 File Offset: 0x00006AA2
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA PdGeFdJVhJebZPveWgcqGsQlazUB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x0000350E File Offset: 0x0000170E
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA grNrLZzZBaaWoGqkButvSRDSRrAL(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0)
	{
		return A_0;
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x000087BA File Offset: 0x000069BA
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA YgzGQYBcqHdhckNQtzbEJXBbbnIXA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x00008946 File Offset: 0x00006B46
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA xjSAohAgFOGvEsTCJCXNDARKrPvQA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(-A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV, -A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x000089FA File Offset: 0x00006BFA
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA PdGeFdJVhJebZPveWgcqGsQlazUB(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_0, A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_0);
	}

	// Token: 0x06000A11 RID: 2577 RVA: 0x00008864 File Offset: 0x00006A64
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA PdGeFdJVhJebZPveWgcqGsQlazUB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV * A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH * A_1);
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x000088E0 File Offset: 0x00006AE0
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA LMoTWszaJFrhuqoBkNxhiJjZZboB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV / A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH / A_1);
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x00008914 File Offset: 0x00006B14
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA LMoTWszaJFrhuqoBkNxhiJjZZboB(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 / A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 / A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A14 RID: 2580 RVA: 0x00008A11 File Offset: 0x00006C11
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA LMoTWszaJFrhuqoBkNxhiJjZZboB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV / A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH / A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x0000877C File Offset: 0x0000697C
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA fQhAhrAvKUALNHupfuiTyFQleikW(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV + A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH + A_1);
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x00008A32 File Offset: 0x00006C32
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA fQhAhrAvKUALNHupfuiTyFQleikW(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 + A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 + A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x000087FA File Offset: 0x000069FA
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA YgzGQYBcqHdhckNQtzbEJXBbbnIXA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, float A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0.cLtYDLlFQWPUbhuqeJpqePaFXfqV - A_1, A_0.UydCBCEBwmBRSokMcVkvzNzVaAXH - A_1);
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x00008830 File Offset: 0x00006A30
	public static sNlTWxaCyjvWjmALkjIVEuKoMUZjA YgzGQYBcqHdhckNQtzbEJXBbbnIXA(float A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(A_0 - A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, A_0 - A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x00008A49 File Offset: 0x00006C49
	public static bool nHoBdOFLukwYbbbnKZvUEofQVGxRA(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return A_0.yWYtDZhABSkYOjJVZboiuvlmCIkG(ref A_1);
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x00008A54 File Offset: 0x00006C54
	public static bool BCEfFSCzhkjPlHIhWPPFtDbPTSJB(sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_0, sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return !A_0.yWYtDZhABSkYOjJVZboiuvlmCIkG(ref A_1);
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x00008A62 File Offset: 0x00006C62
	public override string riWBxDLsiZRTjjTBXlCbqizaZtXb()
	{
		return string.Format(CultureInfo.CurrentCulture, "X:{0} Y:{1}", new object[] { this.cLtYDLlFQWPUbhuqeJpqePaFXfqV, this.UydCBCEBwmBRSokMcVkvzNzVaAXH });
	}

	// Token: 0x06000A1C RID: 2588 RVA: 0x0002BAF8 File Offset: 0x00029CF8
	public string riWBxDLsiZRTjjTBXlCbqizaZtXb(string A_1)
	{
		if (A_1 == null)
		{
			return this.ToString();
		}
		return string.Format(CultureInfo.CurrentCulture, "X:{0} Y:{1}", new object[]
		{
			this.cLtYDLlFQWPUbhuqeJpqePaFXfqV.ToString(A_1, CultureInfo.CurrentCulture),
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH.ToString(A_1, CultureInfo.CurrentCulture)
		});
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x00008A95 File Offset: 0x00006C95
	public string riWBxDLsiZRTjjTBXlCbqizaZtXb(IFormatProvider A_1)
	{
		return string.Format(A_1, "X:{0} Y:{1}", new object[] { this.cLtYDLlFQWPUbhuqeJpqePaFXfqV, this.UydCBCEBwmBRSokMcVkvzNzVaAXH });
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00008AC4 File Offset: 0x00006CC4
	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (format == null)
		{
			this.riWBxDLsiZRTjjTBXlCbqizaZtXb(formatProvider);
		}
		return string.Format(formatProvider, "X:{0} Y:{1}", new object[]
		{
			this.cLtYDLlFQWPUbhuqeJpqePaFXfqV.ToString(format, formatProvider),
			this.UydCBCEBwmBRSokMcVkvzNzVaAXH.ToString(format, formatProvider)
		});
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00008B02 File Offset: 0x00006D02
	public override int UHVHwFgBMyYBEVsNLIpJhrmGyjFw()
	{
		return (this.cLtYDLlFQWPUbhuqeJpqePaFXfqV.GetHashCode() * 397) ^ this.UydCBCEBwmBRSokMcVkvzNzVaAXH.GetHashCode();
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x00008B21 File Offset: 0x00006D21
	public bool yWYtDZhABSkYOjJVZboiuvlmCIkG(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA A_1)
	{
		return GIOExGkqNhqZSdcEOhCgBmalInxYA.qKpRzgLaMJdgsiEoYlQejUjvLhUAb(A_1.cLtYDLlFQWPUbhuqeJpqePaFXfqV, this.cLtYDLlFQWPUbhuqeJpqePaFXfqV) && GIOExGkqNhqZSdcEOhCgBmalInxYA.qKpRzgLaMJdgsiEoYlQejUjvLhUAb(A_1.UydCBCEBwmBRSokMcVkvzNzVaAXH, this.UydCBCEBwmBRSokMcVkvzNzVaAXH);
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x00008B49 File Offset: 0x00006D49
	public bool Equals(sNlTWxaCyjvWjmALkjIVEuKoMUZjA other)
	{
		return this.yWYtDZhABSkYOjJVZboiuvlmCIkG(ref other);
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x0002BB54 File Offset: 0x00029D54
	public override bool yWYtDZhABSkYOjJVZboiuvlmCIkG(object A_1)
	{
		if (!(A_1 is sNlTWxaCyjvWjmALkjIVEuKoMUZjA))
		{
			return false;
		}
		sNlTWxaCyjvWjmALkjIVEuKoMUZjA sNlTWxaCyjvWjmALkjIVEuKoMUZjA = (sNlTWxaCyjvWjmALkjIVEuKoMUZjA)A_1;
		return this.yWYtDZhABSkYOjJVZboiuvlmCIkG(ref sNlTWxaCyjvWjmALkjIVEuKoMUZjA);
	}

	// Token: 0x0400087B RID: 2171
	public static readonly int GEMzPPYFeXEHigrohdQnflLEADyjb = Marshal.SizeOf(typeof(sNlTWxaCyjvWjmALkjIVEuKoMUZjA));

	// Token: 0x0400087C RID: 2172
	public static readonly sNlTWxaCyjvWjmALkjIVEuKoMUZjA yKLREKoyCGmaHsLahjyNbiscbjfGb = default(sNlTWxaCyjvWjmALkjIVEuKoMUZjA);

	// Token: 0x0400087D RID: 2173
	public static readonly sNlTWxaCyjvWjmALkjIVEuKoMUZjA JoQOkZlPaHkHRwhDqtLceAWWOfGR = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(1f, 0f);

	// Token: 0x0400087E RID: 2174
	public static readonly sNlTWxaCyjvWjmALkjIVEuKoMUZjA ibMxWpCHwFYsxnDkCIhorLtmUhhJ = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(0f, 1f);

	// Token: 0x0400087F RID: 2175
	public static readonly sNlTWxaCyjvWjmALkjIVEuKoMUZjA YjQLdAWuKCSHeWSuSJunRRVtqMbW = new sNlTWxaCyjvWjmALkjIVEuKoMUZjA(1f, 1f);

	// Token: 0x04000880 RID: 2176
	public float cLtYDLlFQWPUbhuqeJpqePaFXfqV;

	// Token: 0x04000881 RID: 2177
	public float UydCBCEBwmBRSokMcVkvzNzVaAXH;
}

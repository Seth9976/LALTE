using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200005F RID: 95
	public class HableCurve
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000E45A File Offset: 0x0000C65A
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000E462 File Offset: 0x0000C662
		public float whitePoint { get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000E46B File Offset: 0x0000C66B
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000E473 File Offset: 0x0000C673
		public float inverseWhitePoint { get; private set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000E47C File Offset: 0x0000C67C
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000E484 File Offset: 0x0000C684
		internal float x0 { get; private set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000E48D File Offset: 0x0000C68D
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000E495 File Offset: 0x0000C695
		internal float x1 { get; private set; }

		// Token: 0x060001BB RID: 443 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
		public HableCurve()
		{
			for (int i = 0; i < 3; i++)
			{
				this.m_Segments[i] = new HableCurve.Segment();
			}
			this.uniforms = new HableCurve.Uniforms(this);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
		public float Eval(float x)
		{
			float num = x * this.inverseWhitePoint;
			int num2 = ((num < this.x0) ? 0 : ((num < this.x1) ? 1 : 2));
			return this.m_Segments[num2].Eval(num);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000E524 File Offset: 0x0000C724
		public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma)
		{
			HableCurve.DirectParams directParams = default(HableCurve.DirectParams);
			toeLength = Mathf.Pow(Mathf.Clamp01(toeLength), 2.2f);
			toeStrength = Mathf.Clamp01(toeStrength);
			shoulderAngle = Mathf.Clamp01(shoulderAngle);
			shoulderStrength = Mathf.Clamp(shoulderStrength, 1E-05f, 0.99999f);
			shoulderLength = Mathf.Max(0f, shoulderLength);
			gamma = Mathf.Max(1E-05f, gamma);
			float num = toeLength * 0.5f;
			float num2 = (1f - toeStrength) * num;
			float num3 = 1f - num2;
			float num4 = num + num3;
			float num5 = (1f - shoulderStrength) * num3;
			float num6 = num + num5;
			float num7 = num2 + num5;
			float num8 = RuntimeUtilities.Exp2(shoulderLength) - 1f;
			float num9 = num4 + num8;
			directParams.x0 = num;
			directParams.y0 = num2;
			directParams.x1 = num6;
			directParams.y1 = num7;
			directParams.W = num9;
			directParams.gamma = gamma;
			directParams.overshootX = directParams.W * 2f * shoulderAngle * shoulderLength;
			directParams.overshootY = 0.5f * shoulderAngle * shoulderLength;
			this.InitSegments(directParams);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000E638 File Offset: 0x0000C838
		private void InitSegments(HableCurve.DirectParams srcParams)
		{
			HableCurve.DirectParams directParams = srcParams;
			this.whitePoint = srcParams.W;
			this.inverseWhitePoint = 1f / srcParams.W;
			directParams.W = 1f;
			directParams.x0 /= srcParams.W;
			directParams.x1 /= srcParams.W;
			directParams.overshootX = srcParams.overshootX / srcParams.W;
			float num;
			float num2;
			this.AsSlopeIntercept(out num, out num2, directParams.x0, directParams.x1, directParams.y0, directParams.y1);
			float gamma = srcParams.gamma;
			HableCurve.Segment segment = this.m_Segments[1];
			segment.offsetX = -(num2 / num);
			segment.offsetY = 0f;
			segment.scaleX = 1f;
			segment.scaleY = 1f;
			segment.lnA = gamma * Mathf.Log(num);
			segment.B = gamma;
			float num3 = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x0);
			float num4 = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x1);
			directParams.y0 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y0, directParams.gamma));
			directParams.y1 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y1, directParams.gamma));
			directParams.overshootY = Mathf.Pow(1f + directParams.overshootY, directParams.gamma) - 1f;
			this.x0 = directParams.x0;
			this.x1 = directParams.x1;
			HableCurve.Segment segment2 = this.m_Segments[0];
			segment2.offsetX = 0f;
			segment2.offsetY = 0f;
			segment2.scaleX = 1f;
			segment2.scaleY = 1f;
			float num5;
			float num6;
			this.SolveAB(out num5, out num6, directParams.x0, directParams.y0, num3);
			segment2.lnA = num5;
			segment2.B = num6;
			HableCurve.Segment segment3 = this.m_Segments[2];
			float num7 = 1f + directParams.overshootX - directParams.x1;
			float num8 = 1f + directParams.overshootY - directParams.y1;
			float num9;
			float num10;
			this.SolveAB(out num9, out num10, num7, num8, num4);
			segment3.offsetX = 1f + directParams.overshootX;
			segment3.offsetY = 1f + directParams.overshootY;
			segment3.scaleX = -1f;
			segment3.scaleY = -1f;
			segment3.lnA = num9;
			segment3.B = num10;
			float num11 = this.m_Segments[2].Eval(1f);
			float num12 = 1f / num11;
			this.m_Segments[0].offsetY *= num12;
			this.m_Segments[0].scaleY *= num12;
			this.m_Segments[1].offsetY *= num12;
			this.m_Segments[1].scaleY *= num12;
			this.m_Segments[2].offsetY *= num12;
			this.m_Segments[2].scaleY *= num12;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000E951 File Offset: 0x0000CB51
		private void SolveAB(out float lnA, out float B, float x0, float y0, float m)
		{
			B = m * x0 / y0;
			lnA = Mathf.Log(y0) - B * Mathf.Log(x0);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000E970 File Offset: 0x0000CB70
		private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1)
		{
			float num = y1 - y0;
			float num2 = x1 - x0;
			if (num2 == 0f)
			{
				m = 1f;
			}
			else
			{
				m = num / num2;
			}
			b = y0 - x0 * m;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000E9A7 File Offset: 0x0000CBA7
		private float EvalDerivativeLinearGamma(float m, float b, float g, float x)
		{
			return g * m * Mathf.Pow(m * x + b, g - 1f);
		}

		// Token: 0x040001B2 RID: 434
		private readonly HableCurve.Segment[] m_Segments = new HableCurve.Segment[3];

		// Token: 0x040001B3 RID: 435
		public readonly HableCurve.Uniforms uniforms;

		// Token: 0x0200008C RID: 140
		private class Segment
		{
			// Token: 0x06000248 RID: 584 RVA: 0x00011388 File Offset: 0x0000F588
			public float Eval(float x)
			{
				float num = (x - this.offsetX) * this.scaleX;
				float num2 = 0f;
				if (num > 0f)
				{
					num2 = Mathf.Exp(this.lnA + this.B * Mathf.Log(num));
				}
				return num2 * this.scaleY + this.offsetY;
			}

			// Token: 0x04000302 RID: 770
			public float offsetX;

			// Token: 0x04000303 RID: 771
			public float offsetY;

			// Token: 0x04000304 RID: 772
			public float scaleX;

			// Token: 0x04000305 RID: 773
			public float scaleY;

			// Token: 0x04000306 RID: 774
			public float lnA;

			// Token: 0x04000307 RID: 775
			public float B;
		}

		// Token: 0x0200008D RID: 141
		private struct DirectParams
		{
			// Token: 0x04000308 RID: 776
			internal float x0;

			// Token: 0x04000309 RID: 777
			internal float y0;

			// Token: 0x0400030A RID: 778
			internal float x1;

			// Token: 0x0400030B RID: 779
			internal float y1;

			// Token: 0x0400030C RID: 780
			internal float W;

			// Token: 0x0400030D RID: 781
			internal float overshootX;

			// Token: 0x0400030E RID: 782
			internal float overshootY;

			// Token: 0x0400030F RID: 783
			internal float gamma;
		}

		// Token: 0x0200008E RID: 142
		public class Uniforms
		{
			// Token: 0x0600024A RID: 586 RVA: 0x000113E4 File Offset: 0x0000F5E4
			internal Uniforms(HableCurve parent)
			{
				this.parent = parent;
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x0600024B RID: 587 RVA: 0x000113F3 File Offset: 0x0000F5F3
			public Vector4 curve
			{
				get
				{
					return new Vector4(this.parent.inverseWhitePoint, this.parent.x0, this.parent.x1, 0f);
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x0600024C RID: 588 RVA: 0x00011420 File Offset: 0x0000F620
			public Vector4 toeSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[0];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x0600024D RID: 589 RVA: 0x00011458 File Offset: 0x0000F658
			public Vector4 toeSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[0];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600024E RID: 590 RVA: 0x00011490 File Offset: 0x0000F690
			public Vector4 midSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[1];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600024F RID: 591 RVA: 0x000114C8 File Offset: 0x0000F6C8
			public Vector4 midSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[1];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000250 RID: 592 RVA: 0x00011500 File Offset: 0x0000F700
			public Vector4 shoSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[2];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000251 RID: 593 RVA: 0x00011538 File Offset: 0x0000F738
			public Vector4 shoSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[2];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x04000310 RID: 784
			private HableCurve parent;
		}
	}
}

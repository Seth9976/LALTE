using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public sealed class Spline
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0001055C File Offset: 0x0000E75C
		public Spline(AnimationCurve curve, float zeroValue, bool loop, Vector2 bounds)
		{
			this.curve = curve;
			this.m_ZeroValue = zeroValue;
			this.m_Loop = loop;
			this.m_Range = bounds.magnitude;
			this.cachedData = new float[128];
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public void Cache(int frame)
		{
			if (frame == this.frameCount)
			{
				return;
			}
			int length = this.curve.length;
			if (this.m_Loop && length > 1)
			{
				if (this.m_InternalLoopingCurve == null)
				{
					this.m_InternalLoopingCurve = new AnimationCurve();
				}
				Keyframe keyframe = this.curve[length - 1];
				keyframe.time -= this.m_Range;
				Keyframe keyframe2 = this.curve[0];
				keyframe2.time += this.m_Range;
				this.m_InternalLoopingCurve.keys = this.curve.keys;
				this.m_InternalLoopingCurve.AddKey(keyframe);
				this.m_InternalLoopingCurve.AddKey(keyframe2);
			}
			for (int i = 0; i < 128; i++)
			{
				this.cachedData[i] = this.Evaluate((float)i * 0.0078125f, length);
			}
			this.frameCount = Time.renderedFrameCount;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00010696 File Offset: 0x0000E896
		public float Evaluate(float t, int length)
		{
			if (length == 0)
			{
				return this.m_ZeroValue;
			}
			if (!this.m_Loop || length == 1)
			{
				return this.curve.Evaluate(t);
			}
			return this.m_InternalLoopingCurve.Evaluate(t);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000106C7 File Offset: 0x0000E8C7
		public float Evaluate(float t)
		{
			return this.Evaluate(t, this.curve.length);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000106DB File Offset: 0x0000E8DB
		public override int GetHashCode()
		{
			return 17 * 23 + this.curve.GetHashCode();
		}

		// Token: 0x04000250 RID: 592
		public const int k_Precision = 128;

		// Token: 0x04000251 RID: 593
		public const float k_Step = 0.0078125f;

		// Token: 0x04000252 RID: 594
		public AnimationCurve curve;

		// Token: 0x04000253 RID: 595
		[SerializeField]
		private bool m_Loop;

		// Token: 0x04000254 RID: 596
		[SerializeField]
		private float m_ZeroValue;

		// Token: 0x04000255 RID: 597
		[SerializeField]
		private float m_Range;

		// Token: 0x04000256 RID: 598
		private AnimationCurve m_InternalLoopingCurve;

		// Token: 0x04000257 RID: 599
		private int frameCount = -1;

		// Token: 0x04000258 RID: 600
		public float[] cachedData;
	}
}

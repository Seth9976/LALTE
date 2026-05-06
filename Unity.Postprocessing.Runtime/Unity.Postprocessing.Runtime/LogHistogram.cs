using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000061 RID: 97
	internal sealed class LogHistogram
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000E9F6 File Offset: 0x0000CBF6
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000E9FE File Offset: 0x0000CBFE
		public ComputeBuffer data { get; private set; }

		// Token: 0x060001C5 RID: 453 RVA: 0x0000EA08 File Offset: 0x0000CC08
		public void Generate(PostProcessRenderContext context)
		{
			if (this.data == null)
			{
				this.data = new ComputeBuffer(128, 4);
			}
			Vector4 histogramScaleOffsetRes = this.GetHistogramScaleOffsetRes(context);
			ComputeShader exposureHistogram = context.resources.computeShaders.exposureHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("LogHistogram");
			int num = exposureHistogram.FindKernel("KEyeHistogramClear");
			command.SetComputeBufferParam(exposureHistogram, num, "_HistogramBuffer", this.data);
			uint num2;
			uint num3;
			uint num4;
			exposureHistogram.GetKernelThreadGroupSizes(num, out num2, out num3, out num4);
			command.DispatchCompute(exposureHistogram, num, Mathf.CeilToInt(128f / num2), 1, 1);
			num = exposureHistogram.FindKernel("KEyeHistogram");
			command.SetComputeBufferParam(exposureHistogram, num, "_HistogramBuffer", this.data);
			command.SetComputeTextureParam(exposureHistogram, num, "_Source", context.source);
			command.SetComputeVectorParam(exposureHistogram, "_ScaleOffsetRes", histogramScaleOffsetRes);
			exposureHistogram.GetKernelThreadGroupSizes(num, out num2, out num3, out num4);
			command.DispatchCompute(exposureHistogram, num, Mathf.CeilToInt(histogramScaleOffsetRes.z / 2f / num2), Mathf.CeilToInt(histogramScaleOffsetRes.w / 2f / num3), 1);
			command.EndSample("LogHistogram");
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		public Vector4 GetHistogramScaleOffsetRes(PostProcessRenderContext context)
		{
			float num = 18f;
			float num2 = 1f / num;
			float num3 = 9f * num2;
			return new Vector4(num2, num3, (float)context.width, (float)context.height);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000EB74 File Offset: 0x0000CD74
		public void Release()
		{
			if (this.data != null)
			{
				this.data.Release();
			}
			this.data = null;
		}

		// Token: 0x040001B4 RID: 436
		public const int rangeMin = -9;

		// Token: 0x040001B5 RID: 437
		public const int rangeMax = 9;

		// Token: 0x040001B6 RID: 438
		private const int k_Bins = 128;
	}
}

using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public sealed class HistogramMonitor : Monitor
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00008FB2 File Offset: 0x000071B2
		internal override void OnDisable()
		{
			base.OnDisable();
			if (this.m_Data != null)
			{
				this.m_Data.Release();
			}
			this.m_Data = null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008FD4 File Offset: 0x000071D4
		internal override bool NeedsHalfRes()
		{
			return true;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00008FD7 File Offset: 0x000071D7
		internal override bool ShaderResourcesAvailable(PostProcessRenderContext context)
		{
			return context.resources.computeShaders.gammaHistogram;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00008FF0 File Offset: 0x000071F0
		internal override void Render(PostProcessRenderContext context)
		{
			base.CheckOutput(this.width, this.height);
			if (this.m_Data == null)
			{
				this.m_Data = new ComputeBuffer(256, 4);
			}
			ComputeShader gammaHistogram = context.resources.computeShaders.gammaHistogram;
			CommandBuffer command = context.command;
			command.BeginSample("GammaHistogram");
			int num = gammaHistogram.FindKernel("KHistogramClear");
			command.SetComputeBufferParam(gammaHistogram, num, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, num, Mathf.CeilToInt(16f), 1, 1);
			num = gammaHistogram.FindKernel("KHistogramGather");
			Vector4 vector = new Vector4((float)(context.width / 2), (float)(context.height / 2), (float)(RuntimeUtilities.isLinearColorSpace ? 1 : 0), (float)this.channel);
			command.SetComputeVectorParam(gammaHistogram, "_Params", vector);
			command.SetComputeTextureParam(gammaHistogram, num, "_Source", ShaderIDs.HalfResFinalCopy);
			command.SetComputeBufferParam(gammaHistogram, num, "_HistogramBuffer", this.m_Data);
			command.DispatchCompute(gammaHistogram, num, Mathf.CeilToInt(vector.x / 16f), Mathf.CeilToInt(vector.y / 16f), 1);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.gammaHistogram);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4((float)this.width, (float)this.height, 0f, 0f));
			propertySheet.properties.SetBuffer(ShaderIDs.HistogramBuffer, this.m_Data);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, base.output, propertySheet, 0, false, null);
			command.EndSample("GammaHistogram");
		}

		// Token: 0x040000F8 RID: 248
		public int width = 512;

		// Token: 0x040000F9 RID: 249
		public int height = 256;

		// Token: 0x040000FA RID: 250
		public HistogramMonitor.Channel channel = HistogramMonitor.Channel.Master;

		// Token: 0x040000FB RID: 251
		private ComputeBuffer m_Data;

		// Token: 0x040000FC RID: 252
		private const int k_NumBins = 256;

		// Token: 0x040000FD RID: 253
		private const int k_ThreadGroupSizeX = 16;

		// Token: 0x040000FE RID: 254
		private const int k_ThreadGroupSizeY = 16;

		// Token: 0x0200007C RID: 124
		public enum Channel
		{
			// Token: 0x040002B9 RID: 697
			Red,
			// Token: 0x040002BA RID: 698
			Green,
			// Token: 0x040002BB RID: 699
			Blue,
			// Token: 0x040002BC RID: 700
			Master
		}
	}
}

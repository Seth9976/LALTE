using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public sealed class WaveformMonitor : Monitor
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00009728 File Offset: 0x00007928
		internal override void OnDisable()
		{
			base.OnDisable();
			if (this.m_Data != null)
			{
				this.m_Data.Release();
			}
			this.m_Data = null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000974A File Offset: 0x0000794A
		internal override bool NeedsHalfRes()
		{
			return true;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000974D File Offset: 0x0000794D
		internal override bool ShaderResourcesAvailable(PostProcessRenderContext context)
		{
			return context.resources.computeShaders.waveform;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00009764 File Offset: 0x00007964
		internal override void Render(PostProcessRenderContext context)
		{
			float num = (float)context.width / 2f / ((float)context.height / 2f);
			int num2 = Mathf.FloorToInt((float)this.height * num);
			base.CheckOutput(num2, this.height);
			this.exposure = Mathf.Max(0f, this.exposure);
			int num3 = num2 * this.height;
			if (this.m_Data == null)
			{
				this.m_Data = new ComputeBuffer(num3, 16);
			}
			else if (this.m_Data.count < num3)
			{
				this.m_Data.Release();
				this.m_Data = new ComputeBuffer(num3, 16);
			}
			ComputeShader waveform = context.resources.computeShaders.waveform;
			CommandBuffer command = context.command;
			command.BeginSample("Waveform");
			Vector4 vector = new Vector4((float)num2, (float)this.height, (float)(RuntimeUtilities.isLinearColorSpace ? 1 : 0), 0f);
			int num4 = waveform.FindKernel("KWaveformClear");
			command.SetComputeBufferParam(waveform, num4, "_WaveformBuffer", this.m_Data);
			command.SetComputeVectorParam(waveform, "_Params", vector);
			command.DispatchCompute(waveform, num4, Mathf.CeilToInt((float)num2 / 16f), Mathf.CeilToInt((float)this.height / 16f), 1);
			command.GetTemporaryRT(ShaderIDs.WaveformSource, num2, this.height, 0, FilterMode.Bilinear, context.sourceFormat);
			command.BlitFullscreenTriangle(ShaderIDs.HalfResFinalCopy, ShaderIDs.WaveformSource, false, null);
			num4 = waveform.FindKernel("KWaveformGather");
			command.SetComputeBufferParam(waveform, num4, "_WaveformBuffer", this.m_Data);
			command.SetComputeTextureParam(waveform, num4, "_Source", ShaderIDs.WaveformSource);
			command.SetComputeVectorParam(waveform, "_Params", vector);
			command.DispatchCompute(waveform, num4, num2, Mathf.CeilToInt((float)this.height / 256f), 1);
			command.ReleaseTemporaryRT(ShaderIDs.WaveformSource);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.waveform);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4((float)num2, (float)this.height, this.exposure, 0f));
			propertySheet.properties.SetBuffer(ShaderIDs.WaveformBuffer, this.m_Data);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, base.output, propertySheet, 0, false, null);
			command.EndSample("Waveform");
		}

		// Token: 0x0400010E RID: 270
		public float exposure = 0.12f;

		// Token: 0x0400010F RID: 271
		public int height = 256;

		// Token: 0x04000110 RID: 272
		private ComputeBuffer m_Data;

		// Token: 0x04000111 RID: 273
		private const int k_ThreadGroupSize = 256;

		// Token: 0x04000112 RID: 274
		private const int k_ThreadGroupSizeX = 16;

		// Token: 0x04000113 RID: 275
		private const int k_ThreadGroupSizeY = 16;
	}
}

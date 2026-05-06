using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200003E RID: 62
	public abstract class Monitor
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000093EA File Offset: 0x000075EA
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000093F2 File Offset: 0x000075F2
		public RenderTexture output { get; protected set; }

		// Token: 0x060000AD RID: 173 RVA: 0x000093FB File Offset: 0x000075FB
		public bool IsRequestedAndSupported(PostProcessRenderContext context)
		{
			return this.requested && SystemInfo.supportsComputeShaders && !RuntimeUtilities.isAndroidOpenGL && this.ShaderResourcesAvailable(context);
		}

		// Token: 0x060000AE RID: 174
		internal abstract bool ShaderResourcesAvailable(PostProcessRenderContext context);

		// Token: 0x060000AF RID: 175 RVA: 0x0000941C File Offset: 0x0000761C
		internal virtual bool NeedsHalfRes()
		{
			return false;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00009420 File Offset: 0x00007620
		protected void CheckOutput(int width, int height)
		{
			if (this.output == null || !this.output.IsCreated() || this.output.width != width || this.output.height != height)
			{
				RuntimeUtilities.Destroy(this.output);
				this.output = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
				{
					anisoLevel = 0,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					useMipMap = false
				};
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000949A File Offset: 0x0000769A
		internal virtual void OnEnable()
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000949C File Offset: 0x0000769C
		internal virtual void OnDisable()
		{
			RuntimeUtilities.Destroy(this.output);
		}

		// Token: 0x060000B3 RID: 179
		internal abstract void Render(PostProcessRenderContext context);

		// Token: 0x04000108 RID: 264
		internal bool requested;
	}
}

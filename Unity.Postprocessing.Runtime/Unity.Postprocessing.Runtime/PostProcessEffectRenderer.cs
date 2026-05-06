using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000052 RID: 82
	public abstract class PostProcessEffectRenderer
	{
		// Token: 0x0600010E RID: 270 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		public virtual void Init()
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000A9DA File Offset: 0x00008BDA
		public virtual DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.None;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000A9DD File Offset: 0x00008BDD
		public virtual void ResetHistory()
		{
			this.m_ResetHistory = true;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000A9E6 File Offset: 0x00008BE6
		public virtual void Release()
		{
			this.ResetHistory();
		}

		// Token: 0x06000112 RID: 274
		public abstract void Render(PostProcessRenderContext context);

		// Token: 0x06000113 RID: 275
		internal abstract void SetSettings(PostProcessEffectSettings settings);

		// Token: 0x04000144 RID: 324
		protected bool m_ResetHistory = true;
	}
}

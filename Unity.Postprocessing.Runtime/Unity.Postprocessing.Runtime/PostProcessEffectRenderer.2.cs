using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000053 RID: 83
	public abstract class PostProcessEffectRenderer<T> : PostProcessEffectRenderer where T : PostProcessEffectSettings
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000A9FD File Offset: 0x00008BFD
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000AA05 File Offset: 0x00008C05
		public T settings { get; internal set; }

		// Token: 0x06000117 RID: 279 RVA: 0x0000AA0E File Offset: 0x00008C0E
		internal override void SetSettings(PostProcessEffectSettings settings)
		{
			this.settings = (T)((object)settings);
		}
	}
}

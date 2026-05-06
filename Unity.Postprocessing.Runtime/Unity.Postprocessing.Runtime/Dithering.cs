using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000022 RID: 34
	[Preserve]
	[Serializable]
	internal sealed class Dithering
	{
		// Token: 0x06000047 RID: 71 RVA: 0x000056B0 File Offset: 0x000038B0
		internal void Render(PostProcessRenderContext context)
		{
			Texture2D[] blueNoise = context.resources.blueNoise64;
			int num = this.m_NoiseTextureIndex + 1;
			this.m_NoiseTextureIndex = num;
			if (num >= blueNoise.Length)
			{
				this.m_NoiseTextureIndex = 0;
			}
			float num2 = (float)this.m_Random.NextDouble();
			float num3 = (float)this.m_Random.NextDouble();
			Texture2D texture2D = blueNoise[this.m_NoiseTextureIndex];
			PropertySheet uberSheet = context.uberSheet;
			uberSheet.properties.SetTexture(ShaderIDs.DitheringTex, texture2D);
			uberSheet.properties.SetVector(ShaderIDs.Dithering_Coords, new Vector4((float)context.screenWidth / (float)texture2D.width, (float)context.screenHeight / (float)texture2D.height, num2, num3));
		}

		// Token: 0x0400009B RID: 155
		private int m_NoiseTextureIndex;

		// Token: 0x0400009C RID: 156
		private Random m_Random = new Random(1234);
	}
}

using System;
using UnityEngine;

// Token: 0x02000088 RID: 136
public class InvertColorsPostEffect : MonoBehaviour
{
	// Token: 0x06000664 RID: 1636 RVA: 0x0002A73D File Offset: 0x0002893D
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, this.material);
	}

	// Token: 0x04000782 RID: 1922
	public Material material;
}

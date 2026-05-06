using System;
using UnityEngine;

// Token: 0x02000003 RID: 3
[CreateAssetMenu(fileName = "New RGBA Atlas", menuName = "Perspective Asset/RGBA Atlas", order = -500)]
public class RgbaAtlasGenerator : ScriptableObject
{
	// Token: 0x04000006 RID: 6
	public Texture2D red;

	// Token: 0x04000007 RID: 7
	public SGShaderParamTilingOffset redTilingOffset = new SGShaderParamTilingOffset("_RedTex", 1f, 1f);

	// Token: 0x04000008 RID: 8
	public Texture2D green;

	// Token: 0x04000009 RID: 9
	public SGShaderParamTilingOffset greenTilingOffset = new SGShaderParamTilingOffset("_GreenTex", 1f, 1f);

	// Token: 0x0400000A RID: 10
	public Texture2D blue;

	// Token: 0x0400000B RID: 11
	public SGShaderParamTilingOffset blueTilingOffset = new SGShaderParamTilingOffset("_BlueTex", 1f, 1f);

	// Token: 0x0400000C RID: 12
	public Texture2D alpha;

	// Token: 0x0400000D RID: 13
	public SGShaderParamTilingOffset alphaTilingOffset = new SGShaderParamTilingOffset("_AlphaTex", 1f, 1f);

	// Token: 0x0400000E RID: 14
	public Texture2D generatedTexture;
}

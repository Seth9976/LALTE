using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
[CreateAssetMenu(fileName = "New Distortion Texture Generator", menuName = "Perspective Asset/Distortion Generator", order = -500)]
public class DistortionTextureGenerator : ScriptableObject
{
	// Token: 0x04000001 RID: 1
	public Texture2D baseTexture;

	// Token: 0x04000002 RID: 2
	[Delayed]
	public int outputWidth = 32;

	// Token: 0x04000003 RID: 3
	[Delayed]
	public int outputHeight = 32;

	// Token: 0x04000004 RID: 4
	[HideInInspector]
	public string hashString;

	// Token: 0x04000005 RID: 5
	[SGReadOnly]
	public Texture2D generatedTexture;
}

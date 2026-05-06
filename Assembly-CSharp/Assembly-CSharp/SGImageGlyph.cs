using System;
using UnityEngine;

// Token: 0x02000067 RID: 103
[CreateAssetMenu(fileName = "New Icon Glyph", menuName = "Perspective Asset/Icon Glyph")]
public class SGImageGlyph : ScriptableObject
{
	// Token: 0x0600046C RID: 1132 RVA: 0x0001D238 File Offset: 0x0001B438
	public float GetAspect()
	{
		float num = 1f;
		float num2 = 1f;
		if (this.texture != null)
		{
			num = (float)this.texture.width;
			num2 = (float)this.texture.height;
		}
		else if (this.sprite != null && this.sprite.spriteSheet != null)
		{
			this.sprite.GetSize(out num, out num2);
		}
		return num / Mathf.Max(num2, 1f);
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x0001D2B2 File Offset: 0x0001B4B2
	public Texture GetTexture()
	{
		if (this.texture != null)
		{
			return this.texture;
		}
		if (this.sprite.IsValid())
		{
			return this.sprite.spriteSheet.spriteAtlas;
		}
		return Texture2D.blackTexture;
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x0001D2EC File Offset: 0x0001B4EC
	public void GetRenderInfo(out Texture hTexture, out Vector4 vTextureTilingOffset)
	{
		vTextureTilingOffset = SGImageGlyph.l_vDefaultTextureTilingOffset;
		if (this.texture != null)
		{
			hTexture = this.texture;
			return;
		}
		if (this.sprite != null && this.sprite.spriteSheet != null)
		{
			this.sprite.GetRenderValues(out hTexture, out vTextureTilingOffset);
			return;
		}
		hTexture = Texture2D.blackTexture;
	}

	// Token: 0x0400061D RID: 1565
	public string tag;

	// Token: 0x0400061E RID: 1566
	[Header("Conditions")]
	public string requiredFlag;

	// Token: 0x0400061F RID: 1567
	public string blockingFlag;

	// Token: 0x04000620 RID: 1568
	[Header("Image")]
	public Texture2D texture;

	// Token: 0x04000621 RID: 1569
	public SGSprite sprite = new SGSprite();

	// Token: 0x04000622 RID: 1570
	[Header("Size")]
	public int displayHeight = -1;

	// Token: 0x04000623 RID: 1571
	public float fontSizeToImageSizeScaler = 1f;

	// Token: 0x04000624 RID: 1572
	[Header("Alignment")]
	public int baseLineOffset;

	// Token: 0x04000625 RID: 1573
	[NonSerialized]
	private static Vector4 l_vDefaultTextureTilingOffset = new Vector4(1f, 1f, 0f, 0f);
}

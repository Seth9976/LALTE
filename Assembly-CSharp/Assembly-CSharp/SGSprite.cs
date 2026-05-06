using System;
using UnityEngine;

// Token: 0x0200003C RID: 60
[Serializable]
public class SGSprite
{
	// Token: 0x0600023A RID: 570 RVA: 0x000128A7 File Offset: 0x00010AA7
	public void CopyFrom(SGSprite hOther)
	{
		this.spriteIndex = hOther.spriteIndex;
		this.spriteSheet = hOther.spriteSheet;
	}

	// Token: 0x0600023B RID: 571 RVA: 0x000128C1 File Offset: 0x00010AC1
	public bool IsValid()
	{
		return this.spriteSheet != null && this.spriteSheet.spriteAtlas != null;
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000128E4 File Offset: 0x00010AE4
	public void ApplyToMaterial(Material hTarget)
	{
		Texture texture;
		Vector4 vector;
		this.GetRenderValues(out texture, out vector);
		hTarget.SetTexture(SGShaderParam.MainTex, texture);
		hTarget.SetVector(SGShaderParam.MainTex_ST, vector);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00012914 File Offset: 0x00010B14
	public void ApplyToBlock(MaterialPropertyBlock hTarget)
	{
		Texture texture;
		Vector4 vector;
		this.GetRenderValues(out texture, out vector);
		hTarget.SetTexture(SGShaderParam.MainTex, texture);
		hTarget.SetVector(SGShaderParam.MainTex_ST, vector);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00012944 File Offset: 0x00010B44
	public void GetRenderValues(out Texture hTexture, out Vector4 vTextureTilingOffset)
	{
		if (this.IsValid())
		{
			hTexture = this.spriteSheet.spriteAtlas;
			vTextureTilingOffset = this.spriteSheet.GetUVTransform(this.spriteIndex);
			return;
		}
		hTexture = Texture2D.blackTexture;
		vTextureTilingOffset = SGSpriteSheet.DefaultTextureTilingOffset;
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00012990 File Offset: 0x00010B90
	public void GetUvRect_NoValidation(out Rect rect)
	{
		float num = 1f / (float)this.spriteSheet.spriteAtlas.width;
		float num2 = 1f / (float)this.spriteSheet.spriteAtlas.height;
		rect = this.spriteSheet.GetPixelRect(this.spriteIndex);
		rect.x *= num;
		rect.width *= num;
		rect.y *= num2;
		rect.height *= num2;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00012A1C File Offset: 0x00010C1C
	public void GetUvRect(out Rect rect)
	{
		if (this.IsValid())
		{
			float num = 1f / (float)this.spriteSheet.spriteAtlas.width;
			float num2 = 1f / (float)this.spriteSheet.spriteAtlas.height;
			rect = this.spriteSheet.GetPixelRect(this.spriteIndex);
			rect.x *= num;
			rect.width *= num;
			rect.y *= num2;
			rect.height *= num2;
			return;
		}
		rect = default(Rect);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00012ABC File Offset: 0x00010CBC
	public float GetWidth()
	{
		float num = 0f;
		if (this.IsValid())
		{
			float num2;
			this.spriteSheet.GetSpriteSize(this.spriteIndex, out num, out num2);
		}
		return num;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00012AF0 File Offset: 0x00010CF0
	public float GetHeight()
	{
		float num = 0f;
		if (this.IsValid())
		{
			float num2;
			this.spriteSheet.GetSpriteSize(this.spriteIndex, out num2, out num);
		}
		return num;
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00012B24 File Offset: 0x00010D24
	public void GetSize(out float fWidth, out float fHeight)
	{
		if (this.IsValid())
		{
			this.spriteSheet.GetSpriteSize(this.spriteIndex, out fWidth, out fHeight);
			return;
		}
		fWidth = (fHeight = 0f);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x00012B5C File Offset: 0x00010D5C
	public void GetSize(out int nWidth, out int nHeight)
	{
		if (this.IsValid())
		{
			this.spriteSheet.GetSpriteSize(this.spriteIndex, out nWidth, out nHeight);
			return;
		}
		nWidth = (nHeight = 0);
	}

	// Token: 0x040004CA RID: 1226
	public SGSpriteSheet spriteSheet;

	// Token: 0x040004CB RID: 1227
	public int spriteIndex;
}

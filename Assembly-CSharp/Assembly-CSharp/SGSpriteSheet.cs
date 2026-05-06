using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003D RID: 61
[CreateAssetMenu(fileName = "New Sprite Sheet", menuName = "Perspective Asset/Spritesheet", order = -500)]
public class SGSpriteSheet : ScriptableObject
{
	// Token: 0x06000246 RID: 582 RVA: 0x00012B98 File Offset: 0x00010D98
	public int GetNumSprites()
	{
		if (this.spriteAtlas == null)
		{
			return 0;
		}
		if (this.mode == SGSpriteSheet.Mode.Manual)
		{
			return this.sprites.Count;
		}
		return Mathf.Max(this.spriteAtlas.width / this.spriteWidth, 1) * Mathf.Max(this.spriteAtlas.height / this.spriteHeight, 1);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x00012BFC File Offset: 0x00010DFC
	public void GetSpriteSize(int nSpriteIndex, out float fWidth, out float fHeight)
	{
		if (this.mode != SGSpriteSheet.Mode.Manual)
		{
			fWidth = (float)this.spriteWidth;
			fHeight = (float)this.spriteHeight;
			return;
		}
		if (nSpriteIndex < this.sprites.Count)
		{
			Vector2Int size = this.sprites[nSpriteIndex].size;
			fWidth = (float)size.x;
			fHeight = (float)size.y;
			return;
		}
		fWidth = (fHeight = 0f);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00012C6C File Offset: 0x00010E6C
	public void GetSpriteSize(int nSpriteIndex, out int nWidth, out int nHeight)
	{
		if (this.mode != SGSpriteSheet.Mode.Manual)
		{
			nWidth = this.spriteWidth;
			nHeight = this.spriteHeight;
			return;
		}
		if (nSpriteIndex < this.sprites.Count)
		{
			Vector2Int size = this.sprites[nSpriteIndex].size;
			nWidth = size.x;
			nHeight = size.y;
			return;
		}
		nWidth = (nHeight = 0);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x00012CD4 File Offset: 0x00010ED4
	public Vector4 GetUVTransform(int nSpriteIndex)
	{
		if (this.mode != SGSpriteSheet.Mode.Manual)
		{
			return SGSpriteSheet.GetUVTransformFromAutoSheet(this.spriteAtlas, nSpriteIndex, this.spriteWidth, this.spriteHeight);
		}
		if (this.spriteAtlas == null || nSpriteIndex >= this.sprites.Count)
		{
			return new Vector4(0f, 0f, 1f, 1f);
		}
		return SGHelpers.Atlasing.GetUVTransformFromPixelRect(this.sprites[nSpriteIndex], (float)this.spriteAtlas.width, (float)this.spriteAtlas.height);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00012D64 File Offset: 0x00010F64
	public Vector4 GetUVTransform(int nSpriteIndex, SGSpriteSheet.SpriteFlip nSpriteFlip)
	{
		Vector4 uvtransform = this.GetUVTransform(nSpriteIndex);
		if ((nSpriteFlip & SGSpriteSheet.SpriteFlip.Horizontal) != SGSpriteSheet.SpriteFlip.None)
		{
			uvtransform.z += uvtransform.x;
			uvtransform.x *= -1f;
		}
		if ((nSpriteFlip & SGSpriteSheet.SpriteFlip.Vertical) != SGSpriteSheet.SpriteFlip.None)
		{
			uvtransform.w += uvtransform.y;
			uvtransform.y *= -1f;
		}
		return uvtransform;
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00012DC6 File Offset: 0x00010FC6
	public void ApplyToBlock(int nSpriteIndex, MaterialPropertyBlock hBlock)
	{
		hBlock.SetTexture(SGShaderParam.MainTex, this.spriteAtlas);
		hBlock.SetVector(SGShaderParam.MainTex_ST, this.GetUVTransform(nSpriteIndex));
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00012DEB File Offset: 0x00010FEB
	public void ApplyToBlock(int nSpriteIndex, MaterialPropertyBlock hBlock, SGSpriteSheet.SpriteFlip nSpriteFlip)
	{
		hBlock.SetTexture(SGShaderParam.MainTex, this.spriteAtlas);
		hBlock.SetVector(SGShaderParam.MainTex_ST, this.GetUVTransform(nSpriteIndex, nSpriteFlip));
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00012E14 File Offset: 0x00011014
	public Rect GetPixelRect(int nSpriteIndex)
	{
		if (this.mode == SGSpriteSheet.Mode.Manual)
		{
			Rect rect = default(Rect);
			if (nSpriteIndex < this.sprites.Count)
			{
				RectInt rectInt = this.sprites[nSpriteIndex];
				rect.x = (float)rectInt.x;
				rect.y = (float)rectInt.y;
				rect.width = (float)rectInt.width;
				rect.height = (float)rectInt.height;
			}
			return rect;
		}
		return SGSpriteSheet.GetPixelRectFromAutoSheet(this.spriteAtlas, nSpriteIndex, this.spriteWidth, this.spriteHeight);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x00012EA4 File Offset: 0x000110A4
	public static Rect GetPixelRectFromAutoSheet(Texture2D hTexture, int nSpriteIndex, int nSpriteWidth, int nSpriteHeight)
	{
		if (hTexture == null)
		{
			return new Rect(0f, 0f, 1f, 1f);
		}
		int num = Mathf.Max(hTexture.width / nSpriteWidth, 1);
		int num2 = nSpriteIndex % num;
		int num3 = nSpriteIndex / num;
		return SGHelpers.Atlasing.GetPixelRect(num2, num3, nSpriteWidth, nSpriteHeight);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00012EF2 File Offset: 0x000110F2
	public static Vector4 GetUVTransformFromAutoSheet(Texture2D hTexture, int nSpriteIndex, int nSpriteWidth, int nSpriteHeight)
	{
		return SGHelpers.Atlasing.GetUVTransformFromPixelRect(SGSpriteSheet.GetPixelRectFromAutoSheet(hTexture, nSpriteIndex, nSpriteWidth, nSpriteHeight), (float)hTexture.width, (float)hTexture.height);
	}

	// Token: 0x040004CC RID: 1228
	public static readonly Vector4 DefaultTextureTilingOffset = new Vector4(1f, 1f, 0f, 0f);

	// Token: 0x040004CD RID: 1229
	public SGSpriteSheet.Mode mode;

	// Token: 0x040004CE RID: 1230
	public Texture2D spriteAtlas;

	// Token: 0x040004CF RID: 1231
	public int spriteWidth = 32;

	// Token: 0x040004D0 RID: 1232
	public int spriteHeight = 32;

	// Token: 0x040004D1 RID: 1233
	public List<RectInt> sprites = new List<RectInt>();

	// Token: 0x02000215 RID: 533
	[Flags]
	public enum SpriteFlip
	{
		// Token: 0x04002053 RID: 8275
		None = 0,
		// Token: 0x04002054 RID: 8276
		Horizontal = 1,
		// Token: 0x04002055 RID: 8277
		Vertical = 2
	}

	// Token: 0x02000216 RID: 534
	public enum Mode
	{
		// Token: 0x04002057 RID: 8279
		Auto,
		// Token: 0x04002058 RID: 8280
		Manual
	}
}

using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000190 RID: 400
public class UIElement_IntegerScaledImage : UIElement
{
	// Token: 0x0600142B RID: 5163 RVA: 0x000A9F7A File Offset: 0x000A817A
	public void SetTextureOverride(Texture hTexture)
	{
		this.m_hTextureOverride = hTexture;
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x000A9F83 File Offset: 0x000A8183
	public void SetMaterialOverride(Material hMaterial)
	{
		this.m_hMaterialOverride = hMaterial;
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x000A9F8C File Offset: 0x000A818C
	public Texture GetTexure()
	{
		if (!(this.m_hTextureOverride != null))
		{
			return this.useTexture;
		}
		return this.m_hTextureOverride;
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x000A9FA9 File Offset: 0x000A81A9
	public Material GetMaterial()
	{
		if (!(this.m_hMaterialOverride != null))
		{
			return this.useMaterial;
		}
		return this.m_hMaterialOverride;
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x000A9FC8 File Offset: 0x000A81C8
	public Matrix4x4 CalculateParentTransform()
	{
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		int num = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		UIElement.View parentView = base.GetParentView();
		if (parentView != UIElement.View.Screen)
		{
			if (parentView == UIElement.View.MiniView)
			{
				num = SGFW.DeviceSpecific.MINIVIEW_HEIGHT;
			}
		}
		else
		{
			num = SGFW.DeviceSpecific.SCREEN_HEIGHT;
		}
		int num2 = Mathf.Max(1, Mathf.FloorToInt((float)num / (float)this.nativeHeight));
		return localToWorldMatrix * Matrix4x4.Scale(new Vector3((float)num2, (float)num2, 1f));
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x000AA043 File Offset: 0x000A8243
	public Matrix4x4 GetTransform()
	{
		return this.CalculateParentTransform() * Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3((float)this.nativeWidth, (float)this.nativeHeight, 1f));
	}

	// Token: 0x06001431 RID: 5169 RVA: 0x000AA078 File Offset: 0x000A8278
	protected sealed override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		Material material = this.GetMaterial();
		if (material != null)
		{
			Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
			hCommandBuffer.DrawMesh(imageMesh, this.GetTransform(), material, 0, 0, this.GetTexturedBlock());
		}
	}

	// Token: 0x06001432 RID: 5170 RVA: 0x000AA0B4 File Offset: 0x000A82B4
	private MaterialPropertyBlock GetTexturedBlock()
	{
		MaterialPropertyBlock configuredSharedBlock = base.GetConfiguredSharedBlock();
		Texture texure = this.GetTexure();
		configuredSharedBlock.SetTexture(SGShaderParam.MainTex, (texure != null) ? texure : Texture2D.redTexture);
		return configuredSharedBlock;
	}

	// Token: 0x0400187A RID: 6266
	public int nativeWidth = 180;

	// Token: 0x0400187B RID: 6267
	public int nativeHeight = 180;

	// Token: 0x0400187C RID: 6268
	public Material useMaterial;

	// Token: 0x0400187D RID: 6269
	public Texture useTexture;

	// Token: 0x0400187E RID: 6270
	private Texture m_hTextureOverride;

	// Token: 0x0400187F RID: 6271
	private Material m_hMaterialOverride;
}

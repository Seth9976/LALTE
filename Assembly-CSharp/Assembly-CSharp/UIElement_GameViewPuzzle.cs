using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200018E RID: 398
public class UIElement_GameViewPuzzle : UIElement
{
	// Token: 0x06001420 RID: 5152 RVA: 0x000A971B File Offset: 0x000A791B
	public override void Init(SGGameUI.Category hParentCategory)
	{
		this.hAlign = UIElement.HAlign.Left;
		this.vAlign = UIElement.VAlign.Top;
		this.parentView = UIElement.View.GameView;
		this.renderQueue = UIElement.RenderQueue.OverViewBeforeTransition;
		base.Init(hParentCategory);
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x000A9740 File Offset: 0x000A7940
	public void SetGameViewMaterial(Material hGameViewMaterial)
	{
		this.m_hGameViewMaterial = hGameViewMaterial;
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x000A974C File Offset: 0x000A794C
	private void GetTransformFromRect(Rect rect, float fRotation, Rect uvRect, out Matrix4x4 mTransform, out Vector4 vUvTransform)
	{
		Vector3 vector = new Vector3(rect.width, rect.height, 1f);
		Vector3 vector2 = new Vector3(rect.x + rect.width * 0.5f, rect.y - rect.height * 0.5f, 1f);
		mTransform = Matrix4x4.TRS(vector2, Quaternion.Euler(0f, 0f, fRotation), vector);
		vUvTransform = SGHelpers.Atlasing.GetUVTransformFromPixelRect(uvRect, this.m_fScreenWidth, 1080f);
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x000A97E0 File Offset: 0x000A79E0
	private void DrawPuzzlePiece(Vector2 vPosition, float fRotation, Rect uvRect)
	{
		Rect rect = new Rect(vPosition.x, vPosition.y, uvRect.width, uvRect.height);
		Matrix4x4 matrix4x;
		Vector4 vector;
		this.GetTransformFromRect(rect, fRotation, uvRect, out matrix4x, out vector);
		this.m_hPropertyBlock.SetVector("_MainTex_ST", vector);
		this.m_hCommandBuffer.DrawMesh(this.m_hImageMesh, this.m_mParentTransform * matrix4x, this.m_hGameViewMaterial, 0, 0, this.m_hPropertyBlock);
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x000A9857 File Offset: 0x000A7A57
	public void UpdateGameViewPuzzle(float fDeltaTime, bool bInteractButton)
	{
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x000A985C File Offset: 0x000A7A5C
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (this.m_hGameViewMaterial == null)
		{
			return;
		}
		this.m_mParentTransform = base.transform.localToWorldMatrix;
		this.m_hCommandBuffer = hCommandBuffer;
		this.m_hImageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		this.m_hPropertyBlock = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		this.m_hPropertyBlock.SetTexture("_MainTex", this.m_hGameViewMaterial.mainTexture);
		this.m_fScreenWidth = base.GetViewResolutionInfo().m_fWidth;
		float num = this.m_fScreenWidth * 0.5f;
		float num2 = 540f;
		Rect rect = new Rect(0f, 0f, num, num2);
		Vector2 vector = new Vector2(num * 0.5f + Mathf.Sin(Time.realtimeSinceStartup) * num * 0.5f, 0f);
		this.DrawPuzzlePiece(vector, 0f, rect);
		vector.x = num;
		vector.y = -num2 * 0.5f - Mathf.Sin(Time.realtimeSinceStartup) * num2 * 0.5f;
		rect.x += num;
		this.DrawPuzzlePiece(vector, 0f, rect);
		this.m_hPropertyBlock = null;
		this.m_hCommandBuffer = null;
		this.m_hImageMesh = null;
	}

	// Token: 0x0400186F RID: 6255
	private Material m_hGameViewMaterial;

	// Token: 0x04001870 RID: 6256
	private Matrix4x4 m_mParentTransform;

	// Token: 0x04001871 RID: 6257
	private float m_fScreenWidth;

	// Token: 0x04001872 RID: 6258
	private const float m_fScreenHeight = 1080f;

	// Token: 0x04001873 RID: 6259
	private Mesh m_hImageMesh;

	// Token: 0x04001874 RID: 6260
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x04001875 RID: 6261
	private CommandBuffer m_hCommandBuffer;
}

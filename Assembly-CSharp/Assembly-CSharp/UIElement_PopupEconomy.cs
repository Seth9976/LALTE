using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019D RID: 413
public class UIElement_PopupEconomy : UIElement
{
	// Token: 0x0600151D RID: 5405 RVA: 0x000B3C54 File Offset: 0x000B1E54
	private void Awake()
	{
		this.m_hBackgroundMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		this.m_hBackroundMaterial = SGFW.TextHandler.GetRectMaterial();
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x000B3C74 File Offset: 0x000B1E74
	public void Clear()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
		this.m_fStateTime = 0f;
		this.m_nState = UIElement_PopupEconomy.STATE.Hidden;
		this.m_nStartAmount = 0;
		this.m_nTargetAmount = 0;
		this.m_nDisplayAmount = -1;
		this.m_sDisplayText = string.Empty;
		this.m_nQueuedAmountDiff = 0;
		this.m_bQueuedAmountPending = false;
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x000B3CCC File Offset: 0x000B1ECC
	private void GotoState(UIElement_PopupEconomy.STATE nState, bool bSilent = false)
	{
		switch (nState)
		{
		case UIElement_PopupEconomy.STATE.Hidden:
			this.m_nQueuedAmountDiff = 0;
			break;
		case UIElement_PopupEconomy.STATE.Show:
			this.m_nDisplayAmount = this.m_nStartAmount;
			this.m_sDisplayText = string.Format("${0}", this.m_nDisplayAmount);
			this.UpdateGlyphString();
			this.UpdateElementPosition();
			if (!bSilent)
			{
				this.config.showSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			break;
		}
		this.m_nState = nState;
		this.m_fStateTime = 0f;
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x000B3D74 File Offset: 0x000B1F74
	public void OnShow(int nDisplayAmount, bool bSilent = false)
	{
		if (this.m_nState != UIElement_PopupEconomy.STATE.Hidden)
		{
			return;
		}
		SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
		this.m_nTargetAmount = nDisplayAmount;
		this.m_nStartAmount = nDisplayAmount;
		this.GotoState(UIElement_PopupEconomy.STATE.Show, bSilent);
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x000B3DB0 File Offset: 0x000B1FB0
	public void OnHide(int nDiff = 0)
	{
		if (this.m_nState != UIElement_PopupEconomy.STATE.Show)
		{
			return;
		}
		if (nDiff != 0)
		{
			this.m_nTargetAmount = this.m_nStartAmount + nDiff;
			if (nDiff > 0)
			{
				this.m_nDisplayAmount = this.m_nTargetAmount;
				this.m_sDisplayText = string.Format("${0}", this.m_nDisplayAmount);
				return;
			}
		}
		else if (this.m_nTargetAmount == this.m_nStartAmount)
		{
			this.GotoState(UIElement_PopupEconomy.STATE.Hide, false);
		}
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x000B3E1C File Offset: 0x000B201C
	private void DrawBackground(CommandBuffer hCommandBuffer)
	{
		if (this.m_hGlyphString == null)
		{
			return;
		}
		float num = 600f;
		float backgroundHeight = this.config.backgroundHeight;
		float num2 = this.config.backgroundFadeDistance;
		float backgroundOffsetY = this.config.backgroundOffsetY;
		TextPreset textPreset = this.config.textPreset;
		Vector2 vector = new Vector2(2f, 2f);
		if (textPreset != null)
		{
			float num3 = Mathf.Max((float)textPreset.fontSize / 30f, 1f);
			vector *= num3;
		}
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(num, backgroundHeight, 1f);
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		float num4 = this.m_hGlyphString.GetTextWidthDynamic();
		if (this.config.backgroundFixedTextWidth > 0f)
		{
			num4 = this.config.backgroundFixedTextWidth;
		}
		UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.GetViewResolutionInfo(true, base.GetParentView());
		bool flag = true;
		bool flag2 = true;
		float num5 = num4 + this.config.textPadding + num2 + Mathf.Abs(this.config.showTranslateXMultiplier);
		switch (this.config.textPreset.textAligmentH)
		{
		case SGAlignmentHorizontal.Left:
			flag = false;
			zero2.x = -(viewResolutionInfo.m_fWidth * 0.5f);
			zero3.x = zero2.x + num5;
			break;
		case SGAlignmentHorizontal.Center:
			zero3.x = num5 * 0.5f;
			zero2.x = -num5 * 0.5f;
			break;
		case SGAlignmentHorizontal.Right:
			flag2 = false;
			zero3.x = viewResolutionInfo.m_fWidth * 0.5f;
			zero2.x = zero3.x - num5;
			break;
		}
		vector2.x = zero3.x - zero2.x;
		zero.x = Mathf.Lerp(zero2.x, zero3.x, 0.5f);
		if (textPreset != null)
		{
			SGAlignmentVertical textAligmentV = textPreset.textAligmentV;
			if (textAligmentV != SGAlignmentVertical.Top)
			{
				if (textAligmentV == SGAlignmentVertical.Bottom)
				{
					zero.y += vector2.y * 0.5f;
				}
			}
			else
			{
				zero.y -= vector2.y * 0.5f;
			}
		}
		zero.y += backgroundOffsetY;
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetVector("_RectWidthHeight", vector2 * this.m_fResolutionScaler);
		shared.SetFloat(SGShaderParam.AlphaScaler, this.m_fAlphaScaler * this.m_fBaseAlpha);
		shared.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
		num2 *= this.m_fResolutionScaler;
		Vector4 vector3;
		float num6;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero3 * this.m_fResolutionScaler, Vector3.left, num2, localToWorldMatrix, out vector3, out num6);
		Vector4 vector4;
		float num7;
		SGHelpers.Rendering.Utils.CalculateFadePlane(zero2 * this.m_fResolutionScaler, Vector3.right, num2, localToWorldMatrix, out vector4, out num7);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector4);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector3);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, flag ? num7 : 0f);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, flag2 ? num6 : 0f);
		Matrix4x4 matrix4x = Matrix4x4.TRS(zero * this.m_fResolutionScaler, Quaternion.identity, vector2 * this.m_fResolutionScaler);
		Matrix4x4 matrix4x2 = localToWorldMatrix * matrix4x;
		hCommandBuffer.DrawMesh(this.m_hBackgroundMesh, matrix4x2, this.m_hBackroundMaterial, 0, 0, shared);
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x000B419B File Offset: 0x000B239B
	public void OnQueue(int nAmountDiff)
	{
		if (this.m_nState == UIElement_PopupEconomy.STATE.Hidden)
		{
			return;
		}
		this.m_bQueuedAmountPending = true;
		this.m_nQueuedAmountDiff = nAmountDiff;
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x000B41B4 File Offset: 0x000B23B4
	public bool IsActive()
	{
		return this.m_nState > UIElement_PopupEconomy.STATE.Hidden;
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x000B41BF File Offset: 0x000B23BF
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.Refresh();
		if (this.m_hGlyphString != null)
		{
			this.DrawBackground(hCommandBuffer);
			this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x000B41E4 File Offset: 0x000B23E4
	private void Refresh()
	{
		this.UpdateElementPosition();
		this.UpdateGlyphString();
		if (this.m_hGlyphString != null)
		{
			Matrix4x4 matrix4x = base.transform.localToWorldMatrix;
			float num = 0f;
			switch (this.m_nState)
			{
			case UIElement_PopupEconomy.STATE.Show:
				num = this.m_fStateTime;
				break;
			case UIElement_PopupEconomy.STATE.Count:
				num = this.config.showAnimationTime;
				break;
			case UIElement_PopupEconomy.STATE.Hide:
				num = this.m_fStateTime;
				break;
			}
			float num2;
			float num3;
			this.config.GetAnimationOffsets(this.m_nState == UIElement_PopupEconomy.STATE.Hide, num, out num2, out num3);
			matrix4x *= Matrix4x4.Translate(new Vector3(num2 * this.m_fResolutionScaler, num3 * this.m_fResolutionScaler, 0f));
			this.m_hGlyphString.SetAlphaScaler(this.m_fAlphaScaler * this.m_fBaseAlpha);
			this.m_hGlyphString.UpdateWorldTransform(ref matrix4x);
		}
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x000B42BC File Offset: 0x000B24BC
	public bool OnUpdate(float fDeltaTime)
	{
		this.m_fStateTime += fDeltaTime;
		float num = 0f;
		switch (this.m_nState)
		{
		case UIElement_PopupEconomy.STATE.Show:
			num = this.config.fadeInAlpha.Evaluate(this.m_fStateTime / Mathf.Max(Mathf.Epsilon, this.config.fadeInTime));
			if (this.m_fStateTime > Mathf.Max(this.config.fadeInTime, this.config.showAnimationTime) && (this.m_nTargetAmount != this.m_nStartAmount || this.m_nQueuedAmountDiff != 0))
			{
				this.GotoState(UIElement_PopupEconomy.STATE.Count, false);
			}
			break;
		case UIElement_PopupEconomy.STATE.Count:
		{
			num = 1f;
			float num2 = this.config.countTimePerDollar * (float)Mathf.Abs(this.m_nStartAmount - this.m_nTargetAmount);
			int num3 = (int)Mathf.Lerp((float)this.m_nStartAmount, (float)this.m_nTargetAmount, Mathf.Clamp01(this.m_fStateTime / Mathf.Max(Mathf.Epsilon, num2)));
			if (num3 != this.m_nDisplayAmount && (this.m_nTargetAmount < this.m_nStartAmount || this.m_nQueuedAmountDiff != 0))
			{
				this.m_nDisplayAmount = num3;
				this.m_sDisplayText = string.Format("${0}", this.m_nDisplayAmount);
				this.config.countSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			float num4 = ((this.m_nTargetAmount > this.m_nStartAmount) ? this.config.delayBeforeHideDuringIncrease : this.config.delayBeforeHideDuringDecrease);
			if (this.m_fStateTime > num2 + num4)
			{
				if (this.m_bQueuedAmountPending)
				{
					this.m_fStateTime = 0f;
					this.m_bQueuedAmountPending = false;
					this.m_nStartAmount = this.m_nDisplayAmount;
					this.m_nTargetAmount = this.m_nStartAmount + this.m_nQueuedAmountDiff;
				}
				else
				{
					this.GotoState(UIElement_PopupEconomy.STATE.Hide, false);
				}
			}
			break;
		}
		case UIElement_PopupEconomy.STATE.Hide:
			num = this.config.fadeOutAlpha.Evaluate(this.m_fStateTime / Mathf.Max(Mathf.Epsilon, this.config.fadeOutTime));
			if (this.m_fStateTime > Mathf.Max(this.config.fadeOutTime, this.config.hideAnimationTime))
			{
				if (this.m_bQueuedAmountPending)
				{
					this.m_bQueuedAmountPending = false;
					SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
					this.m_nDisplayAmount += this.m_nQueuedAmountDiff;
					this.m_nStartAmount = (this.m_nTargetAmount = this.m_nDisplayAmount);
					this.GotoState(UIElement_PopupEconomy.STATE.Show, false);
				}
				else
				{
					this.GotoState(UIElement_PopupEconomy.STATE.Hidden, false);
				}
			}
			break;
		}
		this.UpdateGlyphString();
		base.SetParentViewOverride(true, this.config.parentView);
		base.SetRenderQueueOverride(true, this.config.renderQueue);
		base.SetAlphaScaler(num);
		return this.m_nState > UIElement_PopupEconomy.STATE.Hidden;
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x000B459C File Offset: 0x000B279C
	private void UpdateGlyphString()
	{
		if (this.m_nState == UIElement_PopupEconomy.STATE.Hidden)
		{
			SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
			return;
		}
		List<string> list;
		using (new SGScopedTempList<string>(out list))
		{
			SGGlyphCache.FontScaling fontScaling = base.GetFontScaling();
			float num = Mathf.Floor(UIElement.GetViewResolutionInfo(true, base.GetParentView()).m_fWidth - Mathf.Abs(this.config.textPadding * 2f));
			list.Add(this.m_sDisplayText);
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
				if (this.m_hGlyphString.NeedsRefresh(list, this.config.textPreset, num, fontScaling))
				{
					SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
				}
			}
			if (!string.IsNullOrEmpty(this.m_sDisplayText) && this.config.textPreset != null && this.m_hGlyphString == null)
			{
				this.m_hGlyphString = SGGlyphString.CreateGlyphString(list, this.config.textPreset, fontScaling);
				this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
				this.m_hGlyphString.SetTextRectWidth(num);
				this.m_hGlyphString.Apply(false);
			}
		}
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x000B46D0 File Offset: 0x000B28D0
	private void UpdateElementPosition()
	{
		this.hAlign = UIElement.HAlign.Center;
		this.vAlign = this.config.verticalAlignment;
		base.RecalculateTransform(true, true);
		base.SetOffsets(0f, this.config.offsetY, 0f, 0f);
	}

	// Token: 0x0400193F RID: 6463
	public PopupEconomyConfig config;

	// Token: 0x04001940 RID: 6464
	private float m_fStateTime;

	// Token: 0x04001941 RID: 6465
	private UIElement_PopupEconomy.STATE m_nState;

	// Token: 0x04001942 RID: 6466
	private int m_nStartAmount;

	// Token: 0x04001943 RID: 6467
	private int m_nTargetAmount;

	// Token: 0x04001944 RID: 6468
	private int m_nDisplayAmount = -1;

	// Token: 0x04001945 RID: 6469
	private string m_sDisplayText = string.Empty;

	// Token: 0x04001946 RID: 6470
	private int m_nQueuedAmountDiff;

	// Token: 0x04001947 RID: 6471
	private bool m_bQueuedAmountPending;

	// Token: 0x04001948 RID: 6472
	private Mesh m_hBackgroundMesh;

	// Token: 0x04001949 RID: 6473
	private Material m_hBackroundMaterial;

	// Token: 0x0400194A RID: 6474
	private SGGlyphString m_hGlyphString;

	// Token: 0x0200045D RID: 1117
	private enum STATE
	{
		// Token: 0x04002BB5 RID: 11189
		Hidden,
		// Token: 0x04002BB6 RID: 11190
		Show,
		// Token: 0x04002BB7 RID: 11191
		Count,
		// Token: 0x04002BB8 RID: 11192
		Hide
	}
}

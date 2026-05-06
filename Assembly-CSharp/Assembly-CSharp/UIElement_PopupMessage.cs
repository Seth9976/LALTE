using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019E RID: 414
public class UIElement_PopupMessage : UIElement
{
	// Token: 0x0600152B RID: 5419 RVA: 0x000B4737 File Offset: 0x000B2937
	public void Init(UIElement_PopupBackground hPopupBackground)
	{
		this.m_hPopupBackground = hPopupBackground;
		this.m_hPopupBackground.Init(this.config);
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x000B4751 File Offset: 0x000B2951
	public void SetMessage(PopupMessagesConfig.MessageType nMessageType, string sMessage, bool bStrike)
	{
		if (this.config.GetConfig(nMessageType).textPreset != null)
		{
			if (this.m_nMessageType != PopupMessagesConfig.MessageType.None)
			{
				this.OnDisplayEnd();
			}
			this.m_sMessage = sMessage;
			this.m_bStrike = bStrike;
			this.OnDisplayStart(nMessageType);
		}
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x000B4790 File Offset: 0x000B2990
	private void ApplyFade()
	{
		this.m_vSweepFadeIndices.x = -1;
		this.m_vSweepFadeIndices.y = -1;
		Vector4 vector = Vector3.up;
		vector.w = 100000f;
		Vector4 vector2 = vector;
		float num = -1f;
		float num2 = -1f;
		PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
		if (this.m_hGlyphString.GetNumCharacters() > 0 && messageTypeConfig.messageDisplayType == PopupMessagesConfig.MessageTypeConfig.MessageDisplayType.PrintCharacters && messageTypeConfig.printCharactersWithSweep)
		{
			num = messageTypeConfig.printFadeWidth;
			float num3 = 1f;
			if (this.m_bStrike)
			{
				float num4 = Mathf.Max(0f, this.m_fDisplayTime - messageTypeConfig.strikeStartDelay);
				if (messageTypeConfig.fixedStrikeTime > 0f)
				{
					num3 = num4 / messageTypeConfig.fixedStrikeTime;
				}
				else if (messageTypeConfig.perCharacterStrikeTime > 0f)
				{
					float num5 = (float)this.m_hGlyphString.GetNumCharacters() * messageTypeConfig.perCharacterStrikeTime;
					num3 = num4 / num5;
				}
			}
			else if (messageTypeConfig.fixedPrintTime > 0f)
			{
				num3 = this.m_fDisplayTime / messageTypeConfig.fixedPrintTime;
			}
			else if (messageTypeConfig.perCharacterPrintTime > 0f)
			{
				float num6 = (float)this.m_hGlyphString.GetNumCharacters() * messageTypeConfig.perCharacterPrintTime;
				num3 = this.m_fDisplayTime / num6;
			}
			Transform transform = base.transform;
			Bounds bounds = this.m_hGlyphString.GetBounds();
			int numLineWidths = this.m_hGlyphString.GetNumLineWidths();
			float num7 = 0f;
			for (int i = 0; i < numLineWidths; i++)
			{
				num7 += this.m_hGlyphString.GetLineWidth(i) + num;
			}
			float num8 = num7 * num3;
			float lineHeightDynamic = this.m_hGlyphString.GetLineHeightDynamic();
			float num9 = 0f;
			float num10 = -1f;
			int j;
			for (j = 0; j < numLineWidths; j++)
			{
				float num11 = num9;
				float num12 = this.m_hGlyphString.GetLineWidth(j) + num;
				num9 += num12;
				if (num9 > num8)
				{
					num10 = Mathf.InverseLerp(num11, num9, num8);
					break;
				}
			}
			if (j < numLineWidths)
			{
				this.m_vSweepFadeIndices.x = 0;
				this.m_vSweepFadeIndices.y = 0;
				int k = 0;
				int numGlyphMeshes = this.m_hGlyphString.GetNumGlyphMeshes();
				while (k < numGlyphMeshes)
				{
					SGGlyphMesh glyphMeshFromIndex = this.m_hGlyphString.GetGlyphMeshFromIndex(k);
					if (glyphMeshFromIndex.m_nLineIndex > j)
					{
						break;
					}
					this.m_vSweepFadeIndices.y = glyphMeshFromIndex.m_nCharacterInString;
					k++;
				}
				Vector3 center = bounds.center;
				center.x -= bounds.extents.x;
				center.y += bounds.extents.y;
				center.y -= (float)j * lineHeightDynamic * this.m_fResolutionScaler;
				float lineWidth = this.m_hGlyphString.GetLineWidth(j);
				float num13 = -(lineWidth * 0.5f);
				SGAlignmentHorizontal textAligmentH = messageTypeConfig.textPreset.textAligmentH;
				if (textAligmentH != SGAlignmentHorizontal.Left)
				{
					if (textAligmentH == SGAlignmentHorizontal.Right)
					{
						num13 = bounds.max.x - lineWidth * this.m_fResolutionScaler;
					}
				}
				else
				{
					num13 = 0f;
				}
				float num14 = num13 + (lineWidth + num) * this.m_fResolutionScaler;
				SGHelpers.Rendering.Utils.CalculateFadePlane(new Vector3(Mathf.Lerp(num13, num14, num10), 0f, 0f), Vector3.left, messageTypeConfig.printFadeWidth * this.m_fResolutionScaler, transform.localToWorldMatrix, out vector2, out num);
				SGHelpers.Rendering.Utils.CalculateFadePlane(center, Vector3.up, 0.001f, transform.localToWorldMatrix, out vector, out num2);
			}
		}
		this.m_hGlyphString.SetFadeParams(vector2, num, vector, num2, true);
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x000B4B1C File Offset: 0x000B2D1C
	private void GetDrawIndices(out int nDrawIndexStart, out int nDrawIndexEnd)
	{
		nDrawIndexStart = (nDrawIndexEnd = -1);
		PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
		if (messageTypeConfig.messageDisplayType == PopupMessagesConfig.MessageTypeConfig.MessageDisplayType.PrintCharacters)
		{
			if (messageTypeConfig.printCharactersWithSweep)
			{
				nDrawIndexStart = this.m_vSweepFadeIndices.x;
				nDrawIndexEnd = this.m_vSweepFadeIndices.y;
				return;
			}
			if (messageTypeConfig.fixedPrintTime > 0f)
			{
				nDrawIndexStart = 0;
				nDrawIndexEnd = Mathf.RoundToInt(Mathf.Lerp(0f, (float)this.m_hGlyphString.GetNumCharacters(), this.m_fDisplayTime / messageTypeConfig.fixedPrintTime));
				return;
			}
			if (messageTypeConfig.perCharacterPrintTime > 0f)
			{
				nDrawIndexStart = 0;
				nDrawIndexEnd = Mathf.FloorToInt(this.m_fDisplayTime / messageTypeConfig.perCharacterPrintTime);
			}
		}
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x000B4BD4 File Offset: 0x000B2DD4
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.Refresh();
		if (this.m_hGlyphString != null)
		{
			this.ApplyFade();
			int num;
			int num2;
			this.GetDrawIndices(out num, out num2);
			if (this.m_bStrike)
			{
				this.m_hGlyphString.SetRenderMode(SGGlyphString.RenderModeFlags.Content);
				PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
				float num3 = this.m_fAlphaScaler * Mathf.Clamp01(this.m_fDisplayTime / Mathf.Max(messageTypeConfig.backgroundFadeInTime, Mathf.Epsilon));
				this.m_hGlyphString.SetAlphaScaler(num3);
				Vector4 vector;
				float num4;
				Vector4 vector2;
				float num5;
				bool flag;
				bool fadeParams = this.m_hGlyphString.GetFadeParams(out vector, out num4, out vector2, out num5, out flag);
				if (fadeParams)
				{
					this.m_hGlyphString.SetFadeParams(Vector4.zero, -1f, Vector4.zero, -1f, false);
				}
				this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, num, num2);
				if (fadeParams)
				{
					this.m_hGlyphString.SetFadeParams(vector, num4, vector2, num5, flag);
				}
				this.m_hGlyphString.SetAlphaScaler(this.m_fAlphaScaler * this.m_fBaseAlpha);
				this.m_hGlyphString.SetRenderMode(SGGlyphString.RenderModeFlags.Strike);
				this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, num, num2);
				this.m_hGlyphString.SetRenderMode(SGGlyphString.RenderModeFlags.All);
				return;
			}
			this.m_hGlyphString.DrawInCommandBuffer(hCommandBuffer, num, num2);
		}
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x000B4D08 File Offset: 0x000B2F08
	private void Refresh()
	{
		this.UpdateElementPosition();
		this.UpdateGlyphString();
		if (this.m_hGlyphString != null)
		{
			Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
			this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
			this.m_hGlyphString.SetAlphaScaler(this.m_fAlphaScaler * this.m_fBaseAlpha);
			this.m_hGlyphString.UpdateWorldTransform(ref localToWorldMatrix);
		}
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x000B4D6C File Offset: 0x000B2F6C
	public bool OnUpdate(float fDeltaTime)
	{
		if (this.m_fDisplayTime >= 0f)
		{
			this.UpdateGlyphString();
			if (!this.m_bFirstFrame)
			{
				this.m_fDisplayTime += fDeltaTime;
			}
			this.m_bFirstFrame = false;
			PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
			float num = 0f;
			if (messageTypeConfig.messageDisplayType == PopupMessagesConfig.MessageTypeConfig.MessageDisplayType.PrintCharacters)
			{
				if (this.m_bStrike)
				{
					num = ((this.m_hGlyphString != null) ? ((float)this.m_hGlyphString.GetNumCharacters() * messageTypeConfig.perCharacterStrikeTime) : 0f);
				}
				else
				{
					num = ((this.m_hGlyphString != null) ? ((float)this.m_hGlyphString.GetNumCharacters() * messageTypeConfig.perCharacterPrintTime) : 0f);
				}
			}
			base.SetParentViewOverride(true, messageTypeConfig.parentView);
			base.SetRenderQueueOverride(true, messageTypeConfig.renderQueue);
			float alpha = messageTypeConfig.GetAlpha(this.m_bStrike, this.m_fDisplayTime, num);
			base.SetAlphaScaler(alpha);
			float num2 = alpha * Mathf.Clamp01(this.m_fDisplayTime / Mathf.Max(messageTypeConfig.backgroundFadeInTime, Mathf.Epsilon));
			this.m_hPopupBackground.SetMessageType(this.m_nMessageType);
			this.m_hPopupBackground.UpdateState(true, num2, this.m_hGlyphString.GetTextWidthDynamic());
			return this.m_fDisplayTime <= messageTypeConfig.GetTotalDisplayTime(this.m_bStrike, num);
		}
		return false;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x000B4EB4 File Offset: 0x000B30B4
	private void OnDisplayStart(PopupMessagesConfig.MessageType nMessageType)
	{
		this.m_nMessageType = nMessageType;
		this.m_fDisplayTime = 0f;
		this.m_bFirstFrame = true;
		this.UpdateGlyphString();
		this.UpdateElementPosition();
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x000B4EDC File Offset: 0x000B30DC
	private void UpdateGlyphString()
	{
		List<string> list;
		using (new SGScopedTempList<string>(out list))
		{
			PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
			SGGlyphCache.FontScaling fontScaling = base.GetFontScaling();
			float num = Mathf.Floor(UIElement.GetViewResolutionInfo(true, base.GetParentView()).m_fWidth - Mathf.Abs(messageTypeConfig.textPadding * 2f));
			if (!string.IsNullOrEmpty(this.m_sMessage))
			{
				if (this.m_bStrike)
				{
					list.Add("<strike>");
				}
				list.Add(this.m_sMessage);
			}
			if (this.m_hGlyphString != null)
			{
				this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
				if (this.m_hGlyphString.NeedsRefresh(list, messageTypeConfig.textPreset, num, fontScaling))
				{
					SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
				}
			}
			if (!string.IsNullOrEmpty(this.m_sMessage) && messageTypeConfig.textPreset != null && this.m_hGlyphString == null)
			{
				this.m_hGlyphString = SGGlyphString.CreateGlyphString(list, messageTypeConfig.textPreset, fontScaling);
				this.m_hGlyphString.SetUseDynamicScaling(this.autoScaleContent);
				this.m_hGlyphString.SetTextRectWidth(num);
				this.m_hGlyphString.Apply(false);
			}
		}
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x000B5028 File Offset: 0x000B3228
	private void UpdateElementPosition()
	{
		PopupMessagesConfig.MessageTypeConfig messageTypeConfig = this.config.GetConfig(this.m_nMessageType);
		this.hAlign = UIElement.HAlign.Center;
		this.vAlign = messageTypeConfig.verticalAlignment;
		float num;
		float num2;
		messageTypeConfig.GetAnimationOffsets(this.m_fDisplayTime, out num, out num2);
		base.SetOffsets(0f, messageTypeConfig.offsetY, num, num2);
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x000B507D File Offset: 0x000B327D
	public void OnDisplayEnd()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
		this.m_sMessage = string.Empty;
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x000B5095 File Offset: 0x000B3295
	public void Clear()
	{
		SGGlyphString.ReleaseInstance(ref this.m_hGlyphString);
		this.m_sMessage = string.Empty;
		this.m_fDisplayTime = 0f;
		this.m_hPopupBackground.gameObject.SetActive(false);
	}

	// Token: 0x0400194B RID: 6475
	public PopupMessagesConfig config;

	// Token: 0x0400194C RID: 6476
	private bool m_bStrike;

	// Token: 0x0400194D RID: 6477
	private string m_sMessage = string.Empty;

	// Token: 0x0400194E RID: 6478
	private float m_fDisplayTime = -1f;

	// Token: 0x0400194F RID: 6479
	private bool m_bFirstFrame = true;

	// Token: 0x04001950 RID: 6480
	private PopupMessagesConfig.MessageType m_nMessageType;

	// Token: 0x04001951 RID: 6481
	private SGGlyphString m_hGlyphString;

	// Token: 0x04001952 RID: 6482
	private Vector2Int m_vSweepFadeIndices = new Vector2Int(-1, -1);

	// Token: 0x04001953 RID: 6483
	private UIElement_PopupBackground m_hPopupBackground;
}

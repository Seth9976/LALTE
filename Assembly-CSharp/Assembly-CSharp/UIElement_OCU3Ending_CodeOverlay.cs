using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019A RID: 410
public class UIElement_OCU3Ending_CodeOverlay : UIElement
{
	// Token: 0x060014E9 RID: 5353 RVA: 0x000B0C60 File Offset: 0x000AEE60
	private void UseGlobalColors(bool bValue)
	{
		this.m_bGlobalColors = bValue;
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000B0C69 File Offset: 0x000AEE69
	public void SetGlobalColors(Color cEmissive01, Color cEmissive02, float fAlpha)
	{
		this.m_fGlobalCodeAlpha = fAlpha;
		this.m_cGlobalEmissive01 = cEmissive01;
		this.m_cGlobalEmissive02 = cEmissive02;
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x000B0C80 File Offset: 0x000AEE80
	public void OnReset()
	{
		this.m_fPrintTime = 0f;
		this.m_hCharacterPrintTiming.Clear();
		this.m_fTotalPrintTime = 0f;
		this.m_nLastPrintIndex = -1;
		this.m_bPrintingDone = false;
		this.m_hStrings.Clear();
		SGGlyphString.ReleaseInstances(this.m_hGlyphsStrings, true);
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x000B0CD3 File Offset: 0x000AEED3
	public void OnDisable()
	{
		SGGlyphString.ReleaseInstances(this.m_hGlyphsStrings, true);
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x000B0CE4 File Offset: 0x000AEEE4
	private void RecalculatePrintTiming()
	{
		if (this.m_bPrintingDone)
		{
			return;
		}
		this.m_hCharacterPrintTiming.Clear();
		this.m_fTotalPrintTime = 0f;
		SGGlyphString sgglyphString = ((this.m_hGlyphsStrings.Count > 0) ? this.m_hGlyphsStrings[this.m_hGlyphsStrings.Count - 1] : null);
		if (sgglyphString != null)
		{
			float printPerCharacterTime = this.config.codeOverlayTextPreset.printPerCharacterTime;
			if (printPerCharacterTime > 1E-05f)
			{
				int i = 0;
				int numCharacters = sgglyphString.GetNumCharacters();
				while (i < numCharacters)
				{
					this.m_hCharacterPrintTiming.Add(this.m_fTotalPrintTime);
					this.m_fTotalPrintTime += printPerCharacterTime;
					i++;
				}
				this.m_hCharacterPrintTiming.Add(this.m_fTotalPrintTime);
			}
		}
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x000B0D9C File Offset: 0x000AEF9C
	private void UpdatePrinting()
	{
		if (this.m_bPrintingDone)
		{
			return;
		}
		SGGlyphString sgglyphString = ((this.m_hGlyphsStrings.Count > 0) ? this.m_hGlyphsStrings[this.m_hGlyphsStrings.Count - 1] : null);
		if (sgglyphString == null)
		{
			return;
		}
		int num = -1;
		int num2 = this.m_hCharacterPrintTiming.Count - 1;
		int num3 = this.m_nLastPrintIndex + 1;
		while (num3 <= num2 && this.m_hCharacterPrintTiming[num3] < this.m_fPrintTime)
		{
			sgglyphString.GetGlyphMeshFromCharacterIndex(num3);
			if (num < 0)
			{
				num = 0;
			}
			this.m_nLastPrintIndex = num3;
			num3++;
		}
		if (num != 0)
		{
			if (num != 1)
			{
			}
		}
		else
		{
			SGScriptAudio.PlayOnce(this.config.codeOverlayPrintCharacterSound, SGGameAudio.CHANNEL.ID.SFX, null, 0f, 1f, null, 0f, 0f);
		}
		if (this.m_fPrintTime > this.m_fTotalPrintTime)
		{
			this.m_bPrintingDone = true;
		}
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x000B0E7C File Offset: 0x000AF07C
	public void AddCode(string sCodeString)
	{
		UIElement_OCU3Ending_CodeOverlay.CodeString codeString = default(UIElement_OCU3Ending_CodeOverlay.CodeString);
		codeString.m_sString = sCodeString;
		codeString.m_cEmissive01 = this.m_cGlobalEmissive01;
		codeString.m_cEmissive02 = this.m_cGlobalEmissive02;
		codeString.m_fAlpha = this.m_fGlobalCodeAlpha;
		if (this.m_hStrings.Count > 0 && !this.m_bPrintingDone)
		{
			SGScriptAudio.PlayOnce(this.config.codeOverlaySkipSound, SGGameAudio.CHANNEL.ID.SFX, null, 0f, 1f, null, 0f, 0f);
		}
		this.m_hStrings.Add(codeString);
		this.m_fPrintTime = 0f;
		this.m_hCharacterPrintTiming.Clear();
		this.m_fTotalPrintTime = 0f;
		this.m_nLastPrintIndex = -1;
		this.m_bPrintingDone = false;
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x000B0F40 File Offset: 0x000AF140
	public void UpdatePrintTime(float fDeltaTime)
	{
		this.m_fPrintTime += fDeltaTime;
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x000B0F50 File Offset: 0x000AF150
	private void RefreshText()
	{
		if (this.m_hStrings.Count != this.m_hGlyphsStrings.Count)
		{
			while (this.m_hStrings.Count > this.m_hGlyphsStrings.Count)
			{
				SGGlyphString sgglyphString = SGGlyphString.CreateGlyphString(this.m_hStrings[this.m_hGlyphsStrings.Count].m_sString, this.config.codeOverlayTextPreset, base.GetFontScaling());
				sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
				sgglyphString.SetTextRectWidth(this.m_fCachedViewWidth);
				sgglyphString.Apply(false);
				this.m_hGlyphsStrings.Add(sgglyphString);
			}
			while (this.m_hStrings.Count < this.m_hGlyphsStrings.Count)
			{
				this.m_hGlyphsStrings.RemoveAt(0);
			}
		}
		if (this.m_hStrings.Count > 0)
		{
			float num = 0f;
			int i = 0;
			int count = this.m_hStrings.Count;
			while (i < count)
			{
				this.RefreshTextIndex(i, ref num);
				i++;
			}
			float num2 = 1080f - this.config.codeOverlayBottomMargin - this.config.codeOverlayTopMargin;
			float num3 = 0f;
			if (num > num2)
			{
				num3 = num - num2;
			}
			num3 -= this.config.codeOverlayTopMargin;
			Vector3 vector = new Vector3(0f, num3, 0f);
			Vector4 vector2;
			Vector4 vector3;
			float num4;
			this.CalculateFadeShaderParams(this.m_hTransform, out vector2, out vector3, out num4);
			int j = 0;
			int count2 = this.m_hGlyphsStrings.Count;
			while (j < count2)
			{
				SGGlyphString sgglyphString2 = this.m_hGlyphsStrings[j];
				Matrix4x4 worldTransform_Translate = base.GetWorldTransform_Translate(vector);
				vector.y -= sgglyphString2.GetTextHeightDynamic();
				sgglyphString2.UpdateWorldTransform(ref worldTransform_Translate);
				sgglyphString2.SetFadeParams(vector2, num4, vector3, -1f, false);
				j++;
			}
			float num5 = 0f;
			while (this.m_hGlyphsStrings.Count > 1)
			{
				float textHeightDynamic = this.m_hGlyphsStrings[0].GetTextHeightDynamic();
				num5 += textHeightDynamic;
				if (-num3 + num5 >= 0f)
				{
					break;
				}
				this.RemoveCodeByIndex(0);
			}
		}
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x000B115C File Offset: 0x000AF35C
	private void CalculateFadeShaderParams(Transform hTransform, out Vector4 vTopPlane, out Vector4 vBottomPlane, out float fWorldFadeDistance)
	{
		Vector3 vector = new Vector3(0f, 540f, 0f);
		if (this.vAlign == UIElement.VAlign.Top)
		{
			vector.y = 0f;
		}
		Vector3 vector2 = vector;
		vector2.y -= this.config.codeOverlayFadeDistance;
		Vector3 vector3 = hTransform.TransformPoint(vector * this.m_fResolutionScaler);
		Vector3 vector4 = hTransform.TransformPoint(vector2 * this.m_fResolutionScaler);
		Vector3 vector5 = hTransform.TransformDirection(Vector3.down);
		Plane plane = new Plane(vector5, vector3);
		vTopPlane = plane.normal;
		vTopPlane.w = plane.distance;
		fWorldFadeDistance = plane.GetDistanceToPoint(vector4);
		vBottomPlane = Vector4.zero;
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x000B121E File Offset: 0x000AF41E
	public override void PreDrawUpdate()
	{
		if (this.config.codeOverlayTextPreset != null)
		{
			base.SetupRenderingForUIMode(this.config.codeOverlayTextPreset.uiRenderMode);
		}
		base.PreDrawUpdate();
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x000B124F File Offset: 0x000AF44F
	private void RemoveCodeByIndex(int nIndex)
	{
		if (nIndex < this.m_hGlyphsStrings.Count)
		{
			this.m_hGlyphsStrings[nIndex].Release();
			this.m_hGlyphsStrings.RemoveAt(nIndex);
			this.m_hStrings.RemoveAt(nIndex);
		}
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x000B1288 File Offset: 0x000AF488
	private void RefreshTextIndex(int nIndex, ref float fTotalHeight)
	{
		UIElement_OCU3Ending_CodeOverlay.CodeString codeString = this.m_hStrings[nIndex];
		SGGlyphString sgglyphString = this.m_hGlyphsStrings[nIndex];
		sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
		if (sgglyphString.NeedsRefresh(codeString.m_sString, this.config.codeOverlayTextPreset, this.m_fCachedViewWidth, base.GetFontScaling()))
		{
			sgglyphString.Release();
			sgglyphString = (this.m_hGlyphsStrings[nIndex] = SGGlyphString.CreateGlyphString(codeString.m_sString, this.config.codeOverlayTextPreset, base.GetFontScaling()));
			sgglyphString.SetUseDynamicScaling(this.autoScaleContent);
			sgglyphString.SetTextRectWidth(this.m_fCachedViewWidth);
			sgglyphString.Apply(false);
		}
		if (this.m_bGlobalColors)
		{
			sgglyphString.SetEmissiveColors(this.m_cGlobalEmissive01, this.m_cGlobalEmissive02);
			sgglyphString.SetAlphaScaler(this.m_fGlobalCodeAlpha);
		}
		else
		{
			sgglyphString.SetEmissiveColors(codeString.m_cEmissive01, codeString.m_cEmissive02);
			sgglyphString.SetAlphaScaler(codeString.m_fAlpha);
		}
		if (nIndex == this.m_hStrings.Count - 1)
		{
			fTotalHeight += sgglyphString.GetTextHeightAtIndexDynamic(this.GetCharactersToPrint());
			return;
		}
		fTotalHeight += sgglyphString.GetTextHeightDynamic();
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x000B13A2 File Offset: 0x000AF5A2
	private int GetCharactersToPrint()
	{
		return Mathf.FloorToInt(this.m_fPrintTime * (1f / Mathf.Max(float.Epsilon, this.config.codeOverlayTextPreset.printPerCharacterTime)));
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x000B13D0 File Offset: 0x000AF5D0
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (this.config == null || this.config.codeOverlayTextPreset == null)
		{
			this.OnReset();
			return;
		}
		this.m_fCachedViewWidth = UIElement.GetViewResolutionInfo(true, base.GetParentView()).m_fWidth;
		this.RefreshText();
		this.RecalculatePrintTiming();
		this.UpdatePrinting();
		int count = this.m_hGlyphsStrings.Count;
		if (count > 0)
		{
			int i = 0;
			int num = count - 1;
			while (i < num)
			{
				this.m_hGlyphsStrings[i].DrawInCommandBuffer(hCommandBuffer, -1, -1);
				i++;
			}
			SGGlyphString sgglyphString = this.m_hGlyphsStrings[count - 1];
			if (!this.m_bPrintingDone)
			{
				sgglyphString.DrawInCommandBuffer(hCommandBuffer, 0, Mathf.Max(0, this.m_nLastPrintIndex));
				return;
			}
			sgglyphString.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
	}

	// Token: 0x04001911 RID: 6417
	public OCU3EndingConfig config;

	// Token: 0x04001912 RID: 6418
	private List<UIElement_OCU3Ending_CodeOverlay.CodeString> m_hStrings = new List<UIElement_OCU3Ending_CodeOverlay.CodeString>(16);

	// Token: 0x04001913 RID: 6419
	private List<SGGlyphString> m_hGlyphsStrings = new List<SGGlyphString>(16);

	// Token: 0x04001914 RID: 6420
	private float m_fGlobalCodeAlpha;

	// Token: 0x04001915 RID: 6421
	private Color m_cGlobalEmissive01;

	// Token: 0x04001916 RID: 6422
	private Color m_cGlobalEmissive02;

	// Token: 0x04001917 RID: 6423
	private bool m_bGlobalColors = true;

	// Token: 0x04001918 RID: 6424
	private float m_fPrintTime;

	// Token: 0x04001919 RID: 6425
	private float m_fCachedViewWidth = -1f;

	// Token: 0x0400191A RID: 6426
	private bool m_bPrintingDone;

	// Token: 0x0400191B RID: 6427
	private int m_nLastPrintIndex = -1;

	// Token: 0x0400191C RID: 6428
	private float m_fTotalPrintTime;

	// Token: 0x0400191D RID: 6429
	private List<float> m_hCharacterPrintTiming = new List<float>(128);

	// Token: 0x02000456 RID: 1110
	private struct CodeString
	{
		// Token: 0x04002B96 RID: 11158
		public string m_sString;

		// Token: 0x04002B97 RID: 11159
		public float m_fAlpha;

		// Token: 0x04002B98 RID: 11160
		public Color m_cEmissive01;

		// Token: 0x04002B99 RID: 11161
		public Color m_cEmissive02;
	}
}

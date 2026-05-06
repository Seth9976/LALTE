using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class SelectableObject : MonoBehaviour, IActiveObject
{
	// Token: 0x0600115C RID: 4444 RVA: 0x0008EA5C File Offset: 0x0008CC5C
	public void Init(List<Renderer> hNoHighlightRenderers = null)
	{
		if (this.m_hTransform != null)
		{
			return;
		}
		this.m_hTransform = base.transform;
		SGHelpers.SharedLists.l_hRendererList.Clear();
		base.GetComponentsInChildren<Renderer>(true, SGHelpers.SharedLists.l_hRendererList);
		if (hNoHighlightRenderers != null)
		{
			for (int i = 0; i < hNoHighlightRenderers.Count; i++)
			{
				if (hNoHighlightRenderers[i] != null)
				{
					SGHelpers.SharedLists.l_hRendererList.Remove(hNoHighlightRenderers[i]);
				}
			}
		}
		this.m_hHighlightModifier.AddRenderers(SGHelpers.SharedLists.l_hRendererList);
		SGHelpers.SharedLists.l_hRendererList.Clear();
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x0008EAEC File Offset: 0x0008CCEC
	public void OnReset()
	{
		this.m_fCurrentAdditiveAmbience = 0f;
		this.m_fFadeBeginAdditiveAmbience = 0f;
		this.m_fFadeTargetAdditiveAmbience = 0f;
		this.m_fAdditiveAmbienceFadeTime = 0f;
		this.m_fAdditiveAmbienceCurrentTime = 0f;
		this.SetSelected(false, true);
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0008EB38 File Offset: 0x0008CD38
	public Transform GetTransform()
	{
		return this.m_hTransform;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0008EB40 File Offset: 0x0008CD40
	public Vector3 GetLookAtPos()
	{
		return this.m_hTransform.position;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0008EB4D File Offset: 0x0008CD4D
	public bool IsSelected()
	{
		return this.m_bSelected;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0008EB58 File Offset: 0x0008CD58
	public void SetSelected(bool bValue, bool bSnap = false)
	{
		if (bValue && !this.HasActiveHighlight())
		{
			SGFW.GameLogic.LevelLogic.AddActiveObject(this);
		}
		this.m_bSelected = bValue;
		if (bSnap)
		{
			this.m_fHighlightValue = (this.m_bSelected ? 1f : 0f);
			this.ApplyHighlight(this.m_fHighlightValue);
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0008EBB0 File Offset: 0x0008CDB0
	private bool HasActiveHighlight()
	{
		return this.m_bSelected || this.m_fHighlightValue > 0f;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x0008EBC9 File Offset: 0x0008CDC9
	public void ApplyHighlight(float fValue)
	{
		this.m_hHighlightModifier.Apply(fValue, this.m_fCurrentAdditiveAmbience);
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0008EBDD File Offset: 0x0008CDDD
	public void SetHighlightValue(float fValue)
	{
		this.m_fHighlightValue = Mathf.Clamp01(fValue);
		this.ApplyHighlight(this.m_fHighlightValue);
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0008EBF7 File Offset: 0x0008CDF7
	public void RequestAdditiveAmbience(float fValue, float fDelay, float fFadeTime)
	{
		this.m_fFadeBeginAdditiveAmbience = this.m_fCurrentAdditiveAmbience;
		this.m_fFadeTargetAdditiveAmbience = fValue;
		this.m_fAdditiveAmbienceFadeTime = fFadeTime;
		this.m_fAdditiveAmbienceCurrentTime = -fDelay;
		if (!this.HasActiveHighlight())
		{
			SGFW.GameLogic.LevelLogic.AddActiveObject(this);
		}
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0008EC34 File Offset: 0x0008CE34
	bool IActiveObject.ActiveUpdate(float fDeltaTime)
	{
		InteractSharedSettings interactShared = LevelConfig.Active.interactShared;
		if (fDeltaTime > 0f)
		{
			if (this.m_bSelected)
			{
				this.m_fHighlightValue += fDeltaTime / Mathf.Max(interactShared.puzzleViewHighlightFadeInTime, 0.0001f);
			}
			else
			{
				this.m_fHighlightValue -= fDeltaTime / Mathf.Max(interactShared.puzzleViewHighlightFadeOutTime, 0.0001f);
			}
			if (this.m_fAdditiveAmbienceCurrentTime < this.m_fAdditiveAmbienceFadeTime)
			{
				this.m_fAdditiveAmbienceCurrentTime += fDeltaTime;
				this.m_fCurrentAdditiveAmbience = Mathf.Lerp(this.m_fFadeBeginAdditiveAmbience, this.m_fFadeTargetAdditiveAmbience, this.m_fAdditiveAmbienceCurrentTime / Mathf.Max(this.m_fAdditiveAmbienceFadeTime, Mathf.Epsilon));
			}
		}
		this.m_fHighlightValue = Mathf.Clamp01(this.m_fHighlightValue);
		this.ApplyHighlight(this.m_fHighlightValue);
		return this.m_bSelected || this.m_fHighlightValue > 0f || this.m_fCurrentAdditiveAmbience != 0f;
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0008ED28 File Offset: 0x0008CF28
	void IActiveObject.OnActiveUpdateStart()
	{
		this.m_fHighlightValue = (this.m_bSelected ? 1f : 0f);
		this.ApplyHighlight(this.m_fHighlightValue);
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0008ED50 File Offset: 0x0008CF50
	void IActiveObject.OnActiveUpdateEnd()
	{
		this.m_bSelected = false;
		this.m_fHighlightValue = 0f;
		this.m_hHighlightModifier.Clear();
	}

	// Token: 0x0400142D RID: 5165
	private Transform m_hTransform;

	// Token: 0x0400142E RID: 5166
	private bool m_bSelected;

	// Token: 0x0400142F RID: 5167
	private float m_fCurrentAdditiveAmbience;

	// Token: 0x04001430 RID: 5168
	private float m_fFadeBeginAdditiveAmbience;

	// Token: 0x04001431 RID: 5169
	private float m_fFadeTargetAdditiveAmbience;

	// Token: 0x04001432 RID: 5170
	private float m_fAdditiveAmbienceFadeTime;

	// Token: 0x04001433 RID: 5171
	private float m_fAdditiveAmbienceCurrentTime;

	// Token: 0x04001434 RID: 5172
	private float m_fHighlightValue;

	// Token: 0x04001435 RID: 5173
	private HighlightModifier m_hHighlightModifier = new HighlightModifier();
}

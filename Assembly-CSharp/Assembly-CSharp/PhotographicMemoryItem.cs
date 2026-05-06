using System;
using UnityEngine;

// Token: 0x020000D2 RID: 210
[Serializable]
public class PhotographicMemoryItem
{
	// Token: 0x06000A11 RID: 2577 RVA: 0x00045728 File Offset: 0x00043928
	public void SetInteractInfoStringTag(string sTag)
	{
		this.m_sInteractInfoStringTag = sTag;
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x00045734 File Offset: 0x00043934
	public bool GenerateInteractInfoStringTag(out string sTag)
	{
		sTag = string.Empty;
		GameObject gameObject;
		Interact interact;
		if (SGHelpers.TryCastObject<GameObject>(this.reference, out gameObject) && gameObject.TryGetComponent<Interact>(out interact) && !string.IsNullOrEmpty(interact.infoString))
		{
			sTag = LevelLocalizationTools.CreateGeneratedTagBase("CONTEMPLATE_MEMORY_" + LevelLocalizationTools.SanitizeStringForTagUsage(gameObject.name) + "_INFOSTRING");
		}
		return !string.IsNullOrEmpty(sTag);
	}

	// Token: 0x06000A13 RID: 2579 RVA: 0x00045799 File Offset: 0x00043999
	public void ClearState()
	{
		this.m_nStateFlags = PhotographicMemoryItem.StateFlags.None;
	}

	// Token: 0x06000A14 RID: 2580 RVA: 0x000457A2 File Offset: 0x000439A2
	public bool SetRemembered(bool bValue)
	{
		if (this.IsRemembered() != bValue)
		{
			if (bValue)
			{
				this.m_nStateFlags |= PhotographicMemoryItem.StateFlags.Remembered;
			}
			else
			{
				this.m_nStateFlags &= (PhotographicMemoryItem.StateFlags)(-2);
			}
			ProgressHandler.Instance.OnMemoryStateChange(this, bValue);
			return true;
		}
		return false;
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x000457DE File Offset: 0x000439DE
	public PhotographicMemoryItem.StateFlags GetFlags()
	{
		return this.m_nStateFlags;
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x000457E6 File Offset: 0x000439E6
	public void SetFlags(PhotographicMemoryItem.StateFlags nStateFlags)
	{
		this.m_nStateFlags = nStateFlags;
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x000457EF File Offset: 0x000439EF
	public void SetFlag(PhotographicMemoryItem.StateFlags nStateFlag, bool bSet)
	{
		if (bSet)
		{
			this.m_nStateFlags |= nStateFlag;
			return;
		}
		this.m_nStateFlags &= ~nStateFlag;
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x00045812 File Offset: 0x00043A12
	public bool IsNew()
	{
		return (this.m_nStateFlags & PhotographicMemoryItem.StateFlags.New) != PhotographicMemoryItem.StateFlags.None && this.IsRemembered();
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x00045826 File Offset: 0x00043A26
	public bool IsRemembered()
	{
		return (this.m_nStateFlags & PhotographicMemoryItem.StateFlags.Remembered) > PhotographicMemoryItem.StateFlags.None;
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x00045833 File Offset: 0x00043A33
	public bool GetNotRememberedText(out string sText)
	{
		sText = this.notRememberedText;
		return !string.IsNullOrEmpty(sText);
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x00045848 File Offset: 0x00043A48
	public string GetName()
	{
		DocumentAsset documentAsset;
		if (SGHelpers.TryCastObject<DocumentAsset>(this.reference, out documentAsset))
		{
			return documentAsset.GetTitle();
		}
		GameObject gameObject;
		if (SGHelpers.TryCastObject<GameObject>(this.reference, out gameObject))
		{
			Interact interact;
			if (gameObject.TryGetComponent<Interact>(out interact) && !string.IsNullOrEmpty(interact.infoString))
			{
				return LevelLocalizationTools.SelectString(interact.infoString, this.m_sInteractInfoStringTag);
			}
			return gameObject.name;
		}
		else
		{
			AdventureGameScenario adventureGameScenario;
			if (SGHelpers.TryCastObject<AdventureGameScenario>(this.reference, out adventureGameScenario))
			{
				return adventureGameScenario.GetContemplateDisplayName();
			}
			FuzzyMap fuzzyMap;
			if (SGHelpers.TryCastObject<FuzzyMap>(this.reference, out fuzzyMap))
			{
				return fuzzyMap.GetContemplateDisplayName();
			}
			return "Invalid";
		}
	}

	// Token: 0x04000AC4 RID: 2756
	public global::UnityEngine.Object reference;

	// Token: 0x04000AC5 RID: 2757
	public string notRememberedText;

	// Token: 0x04000AC6 RID: 2758
	private PhotographicMemoryItem.StateFlags m_nStateFlags;

	// Token: 0x04000AC7 RID: 2759
	private string m_sInteractInfoStringTag = string.Empty;

	// Token: 0x020002D9 RID: 729
	public enum StateFlags
	{
		// Token: 0x04002443 RID: 9283
		None,
		// Token: 0x04002444 RID: 9284
		Remembered,
		// Token: 0x04002445 RID: 9285
		New
	}
}

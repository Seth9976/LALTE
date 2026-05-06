using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000167 RID: 359
[CreateAssetMenu(fileName = "New Document", menuName = "Perspective Asset/Document", order = -500)]
public class DocumentAsset : ScriptableObject, ISerializationCallbackReceiver
{
	// Token: 0x0600117C RID: 4476 RVA: 0x0008F770 File Offset: 0x0008D970
	public string GetTitle(SGTextHandler.Language nLanguage)
	{
		if (string.IsNullOrEmpty(this.title))
		{
			return base.name;
		}
		if (nLanguage == SGTextHandler.Language.English)
		{
			return this.title;
		}
		DocumentAsset.DocumentContent.Localization titleLocalization = this.GetTitleLocalization(nLanguage);
		if (titleLocalization == null)
		{
			return this.title;
		}
		if (!string.IsNullOrEmpty(titleLocalization.m_sProcessedText))
		{
			return titleLocalization.m_sProcessedText;
		}
		return titleLocalization.m_sText;
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0008F7C7 File Offset: 0x0008D9C7
	public string GetTitle()
	{
		return this.GetTitle(SGTextHandler.l_nCurrentLanguage);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0008F7D4 File Offset: 0x0008D9D4
	public DocumentAsset.DocumentContent.Localization GetTitleLocalization(SGTextHandler.Language nLanguage)
	{
		int i = 0;
		int count = this.m_hTitleLocalization.Count;
		while (i < count)
		{
			if (this.m_hTitleLocalization[i].m_nLanguage == nLanguage)
			{
				return this.m_hTitleLocalization[i];
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0008F81C File Offset: 0x0008DA1C
	public void SetTitle(SGTextHandler.Language nLanguage, string sTitle)
	{
		if (nLanguage == SGTextHandler.Language.English)
		{
			this.title = sTitle;
			return;
		}
		DocumentAsset.DocumentContent.Localization localization = this.GetTitleLocalization(nLanguage);
		if (localization == null)
		{
			localization = new DocumentAsset.DocumentContent.Localization();
			localization.m_nLanguage = nLanguage;
			this.m_hTitleLocalization.Add(localization);
		}
		localization.m_sText = sTitle;
		localization.ProcessLocalization();
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0008F865 File Offset: 0x0008DA65
	public bool HasTitle()
	{
		return !string.IsNullOrEmpty(this.title);
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0008F878 File Offset: 0x0008DA78
	public Vector2 GetDocumentSize()
	{
		Vector2 vector;
		vector.x = this.documentWidth;
		vector.y = this.documentHeight;
		DocumentAsset.LanguageOverrides languageOverrides;
		if (this.GetLanguageOverride(SGTextHandler.l_nCurrentLanguage, out languageOverrides))
		{
			if (languageOverrides.documentWidth > 0f)
			{
				vector.x = languageOverrides.documentWidth;
			}
			if (languageOverrides.documentHeight > 0f)
			{
				vector.y = languageOverrides.documentHeight;
			}
		}
		return vector;
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0008F8E4 File Offset: 0x0008DAE4
	public float GetDocumentWidth()
	{
		DocumentAsset.LanguageOverrides languageOverrides;
		if (this.GetLanguageOverride(SGTextHandler.l_nCurrentLanguage, out languageOverrides) && languageOverrides.documentWidth > 0f)
		{
			return languageOverrides.documentWidth;
		}
		return this.documentWidth;
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0008F91C File Offset: 0x0008DB1C
	public float GetDocumentHeight()
	{
		DocumentAsset.LanguageOverrides languageOverrides;
		if (this.GetLanguageOverride(SGTextHandler.l_nCurrentLanguage, out languageOverrides) && languageOverrides.documentHeight > 0f)
		{
			return languageOverrides.documentHeight;
		}
		return this.documentHeight;
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0008F954 File Offset: 0x0008DB54
	public bool GetForceNoScroll()
	{
		DocumentAsset.LanguageOverrides languageOverrides;
		if (this.GetLanguageOverride(SGTextHandler.l_nCurrentLanguage, out languageOverrides) && languageOverrides.scrollMode != DocumentAsset.OverrideNoScrollMode.UseDefault)
		{
			return languageOverrides.scrollMode == DocumentAsset.OverrideNoScrollMode.ForceNoScroll;
		}
		return this.forceNoScroll;
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0008F988 File Offset: 0x0008DB88
	private bool GetLanguageOverride(SGTextHandler.Language nLanguage, out DocumentAsset.LanguageOverrides hLanguageOverrideOut)
	{
		int i = 0;
		int count = this.languageOverrides.Count;
		while (i < count)
		{
			DocumentAsset.LanguageOverrides languageOverrides = this.languageOverrides[i];
			if (languageOverrides.language == nLanguage)
			{
				hLanguageOverrideOut = languageOverrides;
				return true;
			}
			i++;
		}
		hLanguageOverrideOut = null;
		return false;
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0008F9CC File Offset: 0x0008DBCC
	public void GetContentCount(out int nText, out int nImages)
	{
		nText = (nImages = 0);
		int i = 0;
		int count = this.content.Count;
		while (i < count)
		{
			DocumentAsset.DocumentContent.Type type = this.content[i].type;
			if (type != DocumentAsset.DocumentContent.Type.Text)
			{
				if (type == DocumentAsset.DocumentContent.Type.Image)
				{
					nImages++;
				}
			}
			else
			{
				nText++;
			}
			i++;
		}
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0008FA24 File Offset: 0x0008DC24
	public DocumentAsset.DocumentContent FindDocumentContentForImage(Texture2D hTexture)
	{
		int i = 0;
		int count = this.content.Count;
		while (i < count)
		{
			DocumentAsset.DocumentContent documentContent = this.content[i];
			if (documentContent.type == DocumentAsset.DocumentContent.Type.Image && documentContent.GetDefaultImage() == hTexture)
			{
				return documentContent;
			}
			i++;
		}
		return null;
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0008FA70 File Offset: 0x0008DC70
	public void OnBeforeSerialize()
	{
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0008FA74 File Offset: 0x0008DC74
	public void OnAfterDeserialize()
	{
		int i = 0;
		int count = this.m_hTitleLocalization.Count;
		while (i < count)
		{
			this.m_hTitleLocalization[i].ProcessLocalization();
			i++;
		}
		int j = 0;
		int count2 = this.content.Count;
		while (j < count2)
		{
			this.content[j].ProcessLocalization();
			j++;
		}
	}

	// Token: 0x0400144F RID: 5199
	[HideInInspector]
	public List<DocumentAsset.DocumentContent.Localization> m_hTitleLocalization = new List<DocumentAsset.DocumentContent.Localization>();

	// Token: 0x04001450 RID: 5200
	[SerializeField]
	private string title;

	// Token: 0x04001451 RID: 5201
	public bool canRemember;

	// Token: 0x04001452 RID: 5202
	public DocumentAsset.DocumentStatus documentStatus;

	// Token: 0x04001453 RID: 5203
	public UIElement.UIRenderMode renderMode;

	// Token: 0x04001454 RID: 5204
	public float documentWidth = 800f;

	// Token: 0x04001455 RID: 5205
	public float documentHeight = 800f;

	// Token: 0x04001456 RID: 5206
	public bool forceNoScroll;

	// Token: 0x04001457 RID: 5207
	public bool customDocumentFade;

	// Token: 0x04001458 RID: 5208
	public float customDocumentFadeDistance = 120f;

	// Token: 0x04001459 RID: 5209
	[NonSerialized]
	public SGAlignmentHorizontal documentHorizontalAlignment = SGAlignmentHorizontal.Center;

	// Token: 0x0400145A RID: 5210
	[NonSerialized]
	public SGAlignmentVertical documentVerticalAlignment = SGAlignmentVertical.Center;

	// Token: 0x0400145B RID: 5211
	public SGAlignmentVertical contentVerticalAlignment = SGAlignmentVertical.Center;

	// Token: 0x0400145C RID: 5212
	public float contentOffsetY;

	// Token: 0x0400145D RID: 5213
	public FogSettings renderSettings;

	// Token: 0x0400145E RID: 5214
	public MaterialProperties interactImage;

	// Token: 0x0400145F RID: 5215
	public bool isAutoScrollDocument;

	// Token: 0x04001460 RID: 5216
	public float autoScrollStart;

	// Token: 0x04001461 RID: 5217
	public float autoScrollPostContent;

	// Token: 0x04001462 RID: 5218
	public float autoScrollTime;

	// Token: 0x04001463 RID: 5219
	[NonSerialized]
	public float manualScrollStart;

	// Token: 0x04001464 RID: 5220
	[NonSerialized]
	public bool manualForceNoScroll;

	// Token: 0x04001465 RID: 5221
	public List<DocumentAsset.DocumentContent> content = new List<DocumentAsset.DocumentContent>();

	// Token: 0x04001466 RID: 5222
	public List<DocumentAsset.LanguageOverrides> languageOverrides = new List<DocumentAsset.LanguageOverrides>();

	// Token: 0x020003F8 RID: 1016
	public enum DocumentStatus
	{
		// Token: 0x0400290A RID: 10506
		Draft,
		// Token: 0x0400290B RID: 10507
		ReadyForLocalization,
		// Token: 0x0400290C RID: 10508
		Done
	}

	// Token: 0x020003F9 RID: 1017
	public enum OverrideNoScrollMode
	{
		// Token: 0x0400290E RID: 10510
		UseDefault,
		// Token: 0x0400290F RID: 10511
		UseScroll,
		// Token: 0x04002910 RID: 10512
		ForceNoScroll
	}

	// Token: 0x020003FA RID: 1018
	[Serializable]
	public class LanguageOverrides
	{
		// Token: 0x04002911 RID: 10513
		public SGTextHandler.Language language = SGTextHandler.Language.Invalid;

		// Token: 0x04002912 RID: 10514
		public float documentWidth = -1f;

		// Token: 0x04002913 RID: 10515
		public float documentHeight = -1f;

		// Token: 0x04002914 RID: 10516
		public DocumentAsset.OverrideNoScrollMode scrollMode;
	}

	// Token: 0x020003FB RID: 1019
	[Serializable]
	public class DocumentContent
	{
		// Token: 0x06001EDF RID: 7903 RVA: 0x000F0911 File Offset: 0x000EEB11
		public void SetOverrideImage(Texture2D hImage)
		{
			if (this.type == DocumentAsset.DocumentContent.Type.Image)
			{
				this.m_hImageOverride = hImage;
			}
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x000F0923 File Offset: 0x000EEB23
		public Texture2D GetImage()
		{
			if (this.m_hImageOverride != null)
			{
				return this.m_hImageOverride;
			}
			return this.image;
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x000F0940 File Offset: 0x000EEB40
		public Texture2D GetDefaultImage()
		{
			return this.image;
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000F0948 File Offset: 0x000EEB48
		public string GetText()
		{
			return this.GetLocalized(SGTextHandler.l_nCurrentLanguage);
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000F0958 File Offset: 0x000EEB58
		public DocumentAsset.DocumentContent.Localization FindLocalization(SGTextHandler.Language nLanguage)
		{
			int i = 0;
			int count = this.m_hLocalization.Count;
			while (i < count)
			{
				if (this.m_hLocalization[i].m_nLanguage == nLanguage)
				{
					return this.m_hLocalization[i];
				}
				i++;
			}
			return null;
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000F09A0 File Offset: 0x000EEBA0
		public string GetLocalized(SGTextHandler.Language nLanguage)
		{
			if (nLanguage == SGTextHandler.Language.English)
			{
				return this.text;
			}
			DocumentAsset.DocumentContent.Localization localization = this.FindLocalization(nLanguage);
			if (localization == null)
			{
				return this.text;
			}
			if (!string.IsNullOrEmpty(localization.m_sProcessedText))
			{
				return localization.m_sProcessedText;
			}
			return localization.m_sText;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000F09E4 File Offset: 0x000EEBE4
		public void SetLocalized(SGTextHandler.Language nLanguage, string sString)
		{
			if (nLanguage == SGTextHandler.Language.English)
			{
				this.text = sString;
				return;
			}
			DocumentAsset.DocumentContent.Localization localization = this.FindLocalization(nLanguage);
			if (localization == null)
			{
				localization = new DocumentAsset.DocumentContent.Localization();
				localization.m_nLanguage = nLanguage;
				this.m_hLocalization.Add(localization);
			}
			localization.m_sText = sString;
			localization.ProcessLocalization();
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000F0A2D File Offset: 0x000EEC2D
		public SGAlignment GetImageAlignment()
		{
			return (SGAlignment)(this.imageVerticalAlignment | (SGAlignmentVertical)this.imageHorizontalAlignment);
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000F0A3C File Offset: 0x000EEC3C
		public void ProcessLocalization()
		{
			int i = 0;
			int count = this.m_hLocalization.Count;
			while (i < count)
			{
				this.m_hLocalization[i].ProcessLocalization();
				i++;
			}
		}

		// Token: 0x04002915 RID: 10517
		public DocumentAsset.DocumentContent.Type type;

		// Token: 0x04002916 RID: 10518
		public DocumentAsset.DocumentContent.LayoutType layoutType;

		// Token: 0x04002917 RID: 10519
		public Vector2 offset = Vector2.zero;

		// Token: 0x04002918 RID: 10520
		[InlineEditableScriptableObject]
		public TextPreset textPreset;

		// Token: 0x04002919 RID: 10521
		[TextArea]
		[SerializeField]
		private string text;

		// Token: 0x0400291A RID: 10522
		public List<DocumentAsset.DocumentContent.Localization> m_hLocalization = new List<DocumentAsset.DocumentContent.Localization>();

		// Token: 0x0400291B RID: 10523
		[SerializeField]
		private Texture2D image;

		// Token: 0x0400291C RID: 10524
		private Texture2D m_hImageOverride;

		// Token: 0x0400291D RID: 10525
		public Vector2 imageSize;

		// Token: 0x0400291E RID: 10526
		public SGAlignmentVertical imageVerticalAlignment = SGAlignmentVertical.Top;

		// Token: 0x0400291F RID: 10527
		public SGAlignmentHorizontal imageHorizontalAlignment = SGAlignmentHorizontal.Center;

		// Token: 0x04002920 RID: 10528
		public float postContentOffset;

		// Token: 0x04002921 RID: 10529
		public float minHeight;

		// Token: 0x0200051F RID: 1311
		[Serializable]
		public class Localization
		{
			// Token: 0x060021FC RID: 8700 RVA: 0x000FF160 File Offset: 0x000FD360
			public void ProcessLocalization()
			{
				this.m_sProcessedText = string.Empty;
				switch (this.m_nLanguage)
				{
				case SGTextHandler.Language.Japanese:
					this.m_sProcessedText = SGEastAsianTextProcessing.Japanese.Process(this.m_sText);
					return;
				case SGTextHandler.Language.Spanish_Latam:
					break;
				case SGTextHandler.Language.Korean:
					this.m_sProcessedText = SGEastAsianTextProcessing.Korean.Process(this.m_sText);
					return;
				case SGTextHandler.Language.Traditional_Chinese:
					this.m_sProcessedText = SGEastAsianTextProcessing.TraditionalChinese.Process(this.m_sText);
					return;
				case SGTextHandler.Language.Simplified_Chinese:
					this.m_sProcessedText = SGEastAsianTextProcessing.SimplifiedChinese.Process(this.m_sText);
					break;
				default:
					return;
				}
			}

			// Token: 0x04002F9D RID: 12189
			public SGTextHandler.Language m_nLanguage;

			// Token: 0x04002F9E RID: 12190
			public string m_sText;

			// Token: 0x04002F9F RID: 12191
			[NonSerialized]
			public string m_sProcessedText;
		}

		// Token: 0x02000520 RID: 1312
		public enum Type
		{
			// Token: 0x04002FA1 RID: 12193
			Text,
			// Token: 0x04002FA2 RID: 12194
			Image
		}

		// Token: 0x02000521 RID: 1313
		public enum LayoutType
		{
			// Token: 0x04002FA4 RID: 12196
			Normal,
			// Token: 0x04002FA5 RID: 12197
			IgnoreContentHeight,
			// Token: 0x04002FA6 RID: 12198
			Free
		}
	}
}

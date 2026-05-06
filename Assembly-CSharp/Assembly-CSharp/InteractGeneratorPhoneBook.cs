using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000101 RID: 257
public class InteractGeneratorPhoneBook : InteractGeneratorBase
{
	// Token: 0x06000C72 RID: 3186 RVA: 0x00059AC4 File Offset: 0x00057CC4
	protected override void Init_Internal(Scene hScene)
	{
		PhoneBoothLogic firstSceneObjectOfType = SGHelpers.GetFirstSceneObjectOfType<PhoneBoothLogic>(hScene, true);
		if (firstSceneObjectOfType != null)
		{
			this.m_hEntries = firstSceneObjectOfType.phoneBookEntries;
		}
		this.m_nColumnsPerPage = this.columnsPerPage;
		this.m_hTextPreset = global::UnityEngine.Object.Instantiate<TextPreset>(this.textPresetTemplate);
		int num = Mathf.Max(1, Mathf.CeilToInt((float)this.m_hEntries.Count / (float)(this.namesPerColumn * this.m_nColumnsPerPage)));
		this.m_nContentStartIndex = this.template.content.Count;
		for (int i = 0; i < num; i++)
		{
			DocumentAsset documentAsset = global::UnityEngine.Object.Instantiate<DocumentAsset>(this.template);
			this.m_hGeneratedDocumentAssets.Add(documentAsset);
			for (int j = 0; j < this.namesPerColumn; j++)
			{
				DocumentAsset.DocumentContent documentContent = new DocumentAsset.DocumentContent();
				documentContent.textPreset = this.m_hTextPreset;
				documentAsset.content.Add(documentContent);
			}
		}
		this.UpdateContent();
		Interact interact;
		if (!base.TryGetComponent<Interact>(out interact))
		{
			interact = base.gameObject.AddComponent<Interact>();
			interact.infoString = "Telephone Book";
		}
		Interact.DIALOG dialog = null;
		int k = 0;
		int count = interact.hDialogs.Count;
		while (k < count)
		{
			Interact.DIALOG dialog2 = interact.hDialogs[k];
			if (dialog2.nTextMode == Interact.DIALOG.TEXTMODE.Document && dialog2.hDocuments.Count == 1 && dialog2.hDocuments[0].hDocumentAsset == this.template)
			{
				dialog = dialog2;
				this.m_nPhonebookDialogIndex = k;
				break;
			}
			k++;
		}
		if (dialog == null)
		{
			dialog = new Interact.DIALOG();
			dialog.nTextMode = Interact.DIALOG.TEXTMODE.Document;
			interact.hDialogs.Add(dialog);
		}
		dialog.hDocuments.Clear();
		if (this.frontCover != null)
		{
			Interact.DIALOGDOCUMENT dialogdocument = new Interact.DIALOGDOCUMENT();
			dialogdocument.hDocumentAsset = this.frontCover;
			dialog.hDocuments.Add(dialogdocument);
		}
		int l = 0;
		int count2 = this.m_hGeneratedDocumentAssets.Count;
		while (l < count2)
		{
			Interact.DIALOGDOCUMENT dialogdocument2 = new Interact.DIALOGDOCUMENT();
			dialogdocument2.hDocumentAsset = this.m_hGeneratedDocumentAssets[l];
			dialog.hDocuments.Add(dialogdocument2);
			l++;
		}
		if (this.backCover != null)
		{
			Interact.DIALOGDOCUMENT dialogdocument3 = new Interact.DIALOGDOCUMENT();
			dialogdocument3.hDocumentAsset = this.backCover;
			dialog.hDocuments.Add(dialogdocument3);
		}
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00059D10 File Offset: 0x00057F10
	public override void PostInteractHandlerInit(InteractHandler hInteractHandler)
	{
		Interact interact;
		if (this.m_nPhonebookDialogIndex != -1 && base.TryGetComponent<Interact>(out interact))
		{
			hInteractHandler.RegisterDynamicDocumentToInteractDialog(this.template, interact.hDialogs[this.m_nPhonebookDialogIndex]);
			if (this.m_hGeneratedDocumentAssets.Count > 0)
			{
				hInteractHandler.RegisterDocumentRemapping(this.m_hGeneratedDocumentAssets[0], this.template);
			}
		}
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00059D74 File Offset: 0x00057F74
	public void UpdateContent()
	{
		if (this.m_hTextPreset == null || this.m_hGeneratedDocumentAssets.Count == 0)
		{
			return;
		}
		float num = this.template.documentWidth - this.margin * 2f;
		float num2 = this.columnSpacing * (float)(this.columnsPerPage - 1);
		float num3 = (num - num2) / (float)this.columnsPerPage;
		int num4 = 0;
		this.m_hTextPreset.textRectMarginLeft = this.margin + (float)num4 * (num3 + this.columnSpacing);
		this.m_hTextPreset.textRectMarginRight = this.template.documentWidth - (this.m_hTextPreset.textRectMarginLeft + num3);
		this.m_hTextPreset.textRectMargins1.x = this.m_hTextPreset.textRectMarginLeft + this.addressOffsetX;
		this.m_hTextPreset.textRectMargins1.y = this.m_hTextPreset.textRectMarginRight;
		num4 = 1;
		this.m_hTextPreset.textRectMargins2.x = this.margin + (float)num4 * (num3 + this.columnSpacing);
		this.m_hTextPreset.textRectMargins2.y = this.template.documentWidth - (this.m_hTextPreset.textRectMargins2.x + num3);
		this.m_hTextPreset.textRectMargins3.x = this.m_hTextPreset.textRectMargins2.x + this.addressOffsetX;
		this.m_hTextPreset.textRectMargins3.y = this.m_hTextPreset.textRectMargins2.y;
		int num5 = 0;
		int count = this.m_hEntries.Count;
		StringBuilder stringBuilder = new StringBuilder(256);
		for (int i = 0; i < this.m_hGeneratedDocumentAssets.Count; i++)
		{
			DocumentAsset documentAsset = this.m_hGeneratedDocumentAssets[i];
			documentAsset.documentWidth = this.template.documentWidth;
			documentAsset.documentHeight = this.template.documentHeight;
			documentAsset.renderMode = this.template.renderMode;
			documentAsset.contentVerticalAlignment = this.template.contentVerticalAlignment;
			documentAsset.contentOffsetY = this.template.contentOffsetY;
			documentAsset.renderSettings = this.template.renderSettings;
			documentAsset.interactImage = this.template.interactImage;
			int j = this.m_nContentStartIndex;
			this.WriteEntries(stringBuilder, documentAsset, ref j, ref num5, count);
			int count2 = documentAsset.content.Count;
			while (j < count2)
			{
				documentAsset.content[j].postContentOffset = this.postPersonOffset;
				j++;
			}
		}
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x0005A000 File Offset: 0x00058200
	private void WriteEntries(StringBuilder hStringBuilderEntries, DocumentAsset hDocumentAsset, ref int nContentIter, ref int nNameIndex, int nNumNames)
	{
		hStringBuilderEntries.Clear();
		int num = Mathf.Min(nNumNames, nNameIndex + this.namesPerColumn);
		int count = hDocumentAsset.content.Count;
		int count2 = this.m_hEntries.Count;
		while (nNameIndex < num)
		{
			hStringBuilderEntries.Clear();
			int num2 = 0;
			int num3 = nNameIndex + num2++ * this.namesPerColumn;
			PhoneBoothLogic.PhoneBookEntry phoneBookEntry = this.m_hEntries[num3];
			InteractGeneratorPhoneBook.WritePhoneBookEntry(hStringBuilderEntries, phoneBookEntry, 0);
			if (this.m_nColumnsPerPage > 1)
			{
				int num4 = nNameIndex + num2++ * this.namesPerColumn;
				PhoneBoothLogic.PhoneBookEntry phoneBookEntry2 = ((num4 < count2) ? this.m_hEntries[num4] : null);
				if (phoneBookEntry2 != null)
				{
					hStringBuilderEntries.Append("\n<lineup><lineup>");
					InteractGeneratorPhoneBook.WritePhoneBookEntry(hStringBuilderEntries, phoneBookEntry2, 2);
				}
			}
			if (nContentIter < count)
			{
				List<DocumentAsset.DocumentContent> content = hDocumentAsset.content;
				int num5 = nContentIter;
				nContentIter = num5 + 1;
				DocumentAsset.DocumentContent documentContent = content[num5];
				documentContent.postContentOffset = this.postPersonOffset;
				documentContent.SetLocalized(SGTextHandler.Language.English, hStringBuilderEntries.ToString());
			}
			nNameIndex++;
		}
		nNameIndex += this.namesPerColumn * (this.m_nColumnsPerPage - 1);
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0005A11C File Offset: 0x0005831C
	private static void WritePhoneBookEntry(StringBuilder hStringBuilderEntries, PhoneBoothLogic.PhoneBookEntry hPhoneBookEntry, int nContentMarginBase)
	{
		if (hPhoneBookEntry != null)
		{
			int num = nContentMarginBase + 1;
			hStringBuilderEntries.AppendFormat("<m{0}><b>", nContentMarginBase);
			hStringBuilderEntries.Append(hPhoneBookEntry.sLastName);
			if (hPhoneBookEntry.sFirstName.Length > 0)
			{
				hStringBuilderEntries.Append(", ");
				hStringBuilderEntries.Append(hPhoneBookEntry.sFirstName);
			}
			hStringBuilderEntries.Append("</b>");
			hStringBuilderEntries.AppendFormat("\n<m{0}>", num);
			hStringBuilderEntries.Append(hPhoneBookEntry.sAdress);
			hStringBuilderEntries.Append('\n');
			hStringBuilderEntries.Append("<lineup><r>");
			hStringBuilderEntries.Append(hPhoneBookEntry.sPhoneNumber.Replace(' ', '\u00a0'));
		}
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0005A1D4 File Offset: 0x000583D4
	private void OnDestroy()
	{
		foreach (DocumentAsset documentAsset in this.m_hGeneratedDocumentAssets)
		{
			global::UnityEngine.Object.Destroy(documentAsset);
		}
		global::UnityEngine.Object.Destroy(this.m_hTextPreset);
	}

	// Token: 0x04000D73 RID: 3443
	[SGReadOnly]
	public int columnsPerPage = 2;

	// Token: 0x04000D74 RID: 3444
	public int namesPerColumn = 10;

	// Token: 0x04000D75 RID: 3445
	public float margin;

	// Token: 0x04000D76 RID: 3446
	public float columnSpacing = 20f;

	// Token: 0x04000D77 RID: 3447
	public float addressOffsetX;

	// Token: 0x04000D78 RID: 3448
	public float postPersonOffset;

	// Token: 0x04000D79 RID: 3449
	[Space(10f)]
	public DocumentAsset frontCover;

	// Token: 0x04000D7A RID: 3450
	public DocumentAsset template;

	// Token: 0x04000D7B RID: 3451
	public DocumentAsset backCover;

	// Token: 0x04000D7C RID: 3452
	[InlineEditableScriptableObject]
	public TextPreset textPresetTemplate;

	// Token: 0x04000D7D RID: 3453
	private int m_nColumnsPerPage = 2;

	// Token: 0x04000D7E RID: 3454
	private int m_nContentStartIndex;

	// Token: 0x04000D7F RID: 3455
	private int m_nPhonebookDialogIndex = -1;

	// Token: 0x04000D80 RID: 3456
	private List<DocumentAsset> m_hGeneratedDocumentAssets = new List<DocumentAsset>();

	// Token: 0x04000D81 RID: 3457
	[InlineEditableScriptableObject]
	private TextPreset m_hTextPreset;

	// Token: 0x04000D82 RID: 3458
	private List<PhoneBoothLogic.PhoneBookEntry> m_hEntries = new List<PhoneBoothLogic.PhoneBookEntry>();
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000192 RID: 402
public class UIElement_Inventory : UIElement
{
	// Token: 0x06001453 RID: 5203 RVA: 0x000AB0F4 File Offset: 0x000A92F4
	public void Awake()
	{
		this.m_hPropertyBlock = new MaterialPropertyBlock();
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x000AB101 File Offset: 0x000A9301
	public int GetNumColumns()
	{
		return Mathf.Max(this.inventoryConfig.itemColumns, (this.GetNumItems() - 1) / this.inventoryConfig.itemRows + 1);
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x000AB12C File Offset: 0x000A932C
	private void UpdateTimeSinceSelectionChangedArray()
	{
		if (this.inventoryConfig != null)
		{
			int num = Mathf.Max(this.GetNumColumns(), 1) * Mathf.Max(this.inventoryConfig.itemRows, 1);
			while (this.m_hSelectionData.Count < num)
			{
				this.m_hSelectionData.Add(new UIElement_Inventory.SelectionData());
			}
		}
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x000AB188 File Offset: 0x000A9388
	private void UpdateHighlights(float fDeltaTime, bool bSnap)
	{
		if (this.m_hRecentItem != null)
		{
			this.m_fTimeSinceRecentItemSet += fDeltaTime;
		}
		int num = 0;
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		float num2 = 1f;
		if (this.inventoryConfig.itemSelectionFadeTime > 0f && !bSnap)
		{
			num2 = fDeltaTime / this.inventoryConfig.itemSelectionFadeTime;
		}
		int numColumns = this.GetNumColumns();
		for (int i = 0; i < this.inventoryConfig.itemRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				if (num == selectedIndex)
				{
					this.m_hSelectionData[num].StepSelectionLerp(num2);
				}
				else if (this.inventoryConfig.itemSelectionFadeOut)
				{
					this.m_hSelectionData[num].StepSelectionLerp(-num2);
				}
				else
				{
					this.m_hSelectionData[num].StepSelectionLerp(-1f);
				}
				num++;
			}
		}
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x000AB270 File Offset: 0x000A9470
	public void OnShowInventory()
	{
		this.m_hMenuNavigator.Reset();
		if (this.inventoryConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.GetNumColumns(), this.inventoryConfig.itemRows);
		}
		this.m_hRecentItem = null;
		this.m_nRecentItemMode = UIElement_Inventory.RecentItemMode.Invalid;
		this.m_fTimeSinceRecentItemSet = -1f;
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateSelectedItem();
		this.UpdateHighlights(0f, true);
		this.m_hMenuNavigator.SetInputDelay(0.2f);
		this.m_hMenuNavigator.RequireReleasedInput();
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x000AB300 File Offset: 0x000A9500
	public void OnDisable()
	{
		int i = 0;
		int count = this.m_hSelectionData.Count;
		while (i < count)
		{
			UIElement_Inventory.SelectionData selectionData = this.m_hSelectionData[i];
			if (selectionData.m_hDisplayText != null)
			{
				selectionData.m_hDisplayText.Release();
				selectionData.m_hDisplayText = null;
			}
			i++;
		}
		if (this.m_hRecentItemText != null)
		{
			this.m_hRecentItemText.Release();
			this.m_hRecentItemText = null;
		}
		if (this.m_hInspectItemName != null)
		{
			this.m_hInspectItemName.Release();
			this.m_hInspectItemName = null;
		}
		if (this.m_hInspectItemDesc != null)
		{
			this.m_hInspectItemDesc.Release();
			this.m_hInspectItemDesc = null;
		}
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x000AB39A File Offset: 0x000A959A
	public void SetCurrentMode(UIElement_Inventory.InventoryMode nMode)
	{
		this.m_nMode = nMode;
		this.m_bPlayShowSoundPending = this.m_nMode == UIElement_Inventory.InventoryMode.Use;
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x000AB3B2 File Offset: 0x000A95B2
	public UIElement_Inventory.InventoryMode GetCurrentMode()
	{
		return this.m_nMode;
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x000AB3BC File Offset: 0x000A95BC
	public void SetRecentItem(InventoryItem hRecent, UIElement_Inventory.RecentItemMode nMode)
	{
		if (hRecent != this.m_hRecentItem && hRecent != null)
		{
			this.m_bPlayShowSoundPending = false;
			this.m_hRecentItem = hRecent;
			this.m_nRecentItemMode = nMode;
			this.m_fTimeSinceRecentItemSet = 0f;
			UIElement_Inventory.RecentItemMode nRecentItemMode = this.m_nRecentItemMode;
			if (nRecentItemMode == UIElement_Inventory.RecentItemMode.Added)
			{
				this.inventoryConfig.newItemSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			if (nRecentItemMode != UIElement_Inventory.RecentItemMode.Removed)
			{
				return;
			}
			this.inventoryConfig.removeItemSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		}
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x000AB475 File Offset: 0x000A9675
	public UIElement_Inventory.RecentItemMode GetRecentItemMode()
	{
		return this.m_nRecentItemMode;
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x000AB480 File Offset: 0x000A9680
	public void ClearSelection()
	{
		this.m_nSelectedX = 0;
		this.m_nSelectedY = 0;
		this.m_hInspectItem = null;
		this.m_hSelectedItem = null;
		this.m_hRecentItem = null;
		this.m_nRecentItemMode = UIElement_Inventory.RecentItemMode.Invalid;
		this.m_hMenuNavigator.SetSelectedIndex(0);
		if (this.inventoryConfig != null)
		{
			this.m_hMenuNavigator.SetNumOptions(this.GetNumColumns(), this.inventoryConfig.itemRows);
		}
		this.UpdateTimeSinceSelectionChangedArray();
		this.UpdateSelectedItem();
		this.UpdateHighlights(0f, true);
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x000AB506 File Offset: 0x000A9706
	public bool IsRecentItemScreen()
	{
		return this.m_hRecentItem != null;
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x000AB514 File Offset: 0x000A9714
	public bool IsInspectItemScreen()
	{
		return this.m_hInspectItem != null;
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x000AB524 File Offset: 0x000A9724
	public bool IsExitItemSelected()
	{
		return !(this.m_hRecentItem != null) && !(this.m_hInspectItem != null) && this.m_hSelectedItem != null && this.m_hSelectedItem == this.inventoryConfig.exitItem;
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x000AB575 File Offset: 0x000A9775
	public InventoryItem GetSelectedItem()
	{
		if (!(this.m_hRecentItem != null))
		{
			return this.m_hSelectedItem;
		}
		return this.m_hRecentItem;
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x000AB592 File Offset: 0x000A9792
	private int GetNumItems()
	{
		return InteractHandler.Instance.GetNumItems();
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x000AB59E File Offset: 0x000A979E
	private InventoryItem GetItemByIndex(int nIndex)
	{
		return InteractHandler.Instance.GetItemByIndex(nIndex);
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x000AB5AC File Offset: 0x000A97AC
	private bool UpdateSelectedItem()
	{
		InventoryItem hSelectedItem = this.m_hSelectedItem;
		this.m_hSelectedItem = this.GetItemByIndex(this.m_hMenuNavigator.GetSelectedIndex());
		return this.m_hSelectedItem != hSelectedItem;
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x000AB5E4 File Offset: 0x000A97E4
	public void UpdateInventory(float fDeltaTime, bool bInteractButton)
	{
		if (this.inventoryConfig == null)
		{
			return;
		}
		if (this.m_hRecentItem == null && this.m_hInspectItem == null)
		{
			if (this.m_bPlayShowSoundPending)
			{
				this.m_bPlayShowSoundPending = false;
				this.inventoryConfig.showSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, 0f, 1f, null, 0f, 0f);
			}
			this.m_hMenuNavigator.SetNumOptions(this.GetNumColumns(), this.inventoryConfig.itemRows);
			this.m_hMenuNavigator.SetSelectionWrapMode(this.inventoryConfig.wrapGridSelection ? SGMenuNavigator.SelectionWrapMode.Wrap : SGMenuNavigator.SelectionWrapMode.Clamp);
			this.UpdateTimeSinceSelectionChangedArray();
			if (this.m_fTimeSinceRecentItemSet < 0f)
			{
				if (this.m_hMenuNavigator.Update(fDeltaTime))
				{
					Vector2Int selected = this.m_hMenuNavigator.GetSelected();
					this.m_nSelectedX = selected.x;
					this.m_nSelectedY = selected.y;
					this.UpdateSelectedItem();
					if (this.m_nMode == UIElement_Inventory.InventoryMode.Use)
					{
						this.inventoryConfig.selectSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					}
				}
				else if (bInteractButton && this.m_hSelectedItem == null && this.m_nMode == UIElement_Inventory.InventoryMode.Use)
				{
					this.inventoryConfig.emptySlotSound.PlayOnce(SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				}
			}
			this.UpdateHighlights(fDeltaTime, false);
			if (bInteractButton && this.m_nMode == UIElement_Inventory.InventoryMode.Inspect && !this.IsExitItemSelected())
			{
				this.m_hInspectItem = this.GetSelectedItem();
				if (this.m_hInspectItem != null)
				{
					SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.inventoryConfig.inspectItemShow, FuzzyTransition.TransitionType.Interact, 0f);
					return;
				}
			}
		}
		else if (bInteractButton && this.m_nMode == UIElement_Inventory.InventoryMode.Inspect && this.m_hInspectItem != null)
		{
			this.m_hInspectItem = null;
			SGFW.GameLogic.LevelLogic.SetGameViewTransition(this.inventoryConfig.inspectItemHide, FuzzyTransition.TransitionType.Interact, 0f);
		}
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x000AB80C File Offset: 0x000A9A0C
	private void CheckRefresh(ref SGGlyphString hString, string sString, TextPreset hTextPreset, float fMaxWidth, SGGlyphCache.FontScaling nFontScaling)
	{
		if (hString != null)
		{
			hString.SetUseDynamicScaling(this.useDynamicTextScaling);
		}
		if (hString != null && hString.NeedsRefresh(sString, hTextPreset, fMaxWidth, nFontScaling))
		{
			hString.Release();
			hString = null;
		}
		if (hString == null)
		{
			hString = SGGlyphString.CreateGlyphString(sString, hTextPreset, nFontScaling);
			hString.SetUseDynamicScaling(this.useDynamicTextScaling);
			hString.SetTextRectWidth(fMaxWidth);
			hString.Apply(false);
		}
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x000AB874 File Offset: 0x000A9A74
	private void RefreshItemTexts()
	{
		float num = (float)this.inventoryConfig.pixelWidth / 0.16666667f;
		InventoryItem hRecentItem = this.m_hRecentItem;
		int i = 0;
		int count = this.m_hSelectionData.Count;
		while (i < count)
		{
			UIElement_Inventory.SelectionData selectionData = this.m_hSelectionData[i];
			InventoryItem itemByIndex = this.GetItemByIndex(i);
			if (itemByIndex == null || hRecentItem != null || selectionData.m_fSelectionLerp == 0f || i != this.m_hMenuNavigator.GetSelectedIndex())
			{
				if (selectionData.m_hDisplayText != null)
				{
					selectionData.m_hDisplayText.Release();
				}
				selectionData.m_hDisplayText = null;
			}
			else
			{
				string text = string.Empty;
				UIElement_Inventory.InventoryMode nMode = this.m_nMode;
				if (nMode != UIElement_Inventory.InventoryMode.Use)
				{
					if (nMode == UIElement_Inventory.InventoryMode.Inspect)
					{
						if (itemByIndex != this.inventoryConfig.exitItem)
						{
							text = "SGT_INVENTORY_INSPECT_ITEM";
						}
						else
						{
							text = "SGT_INVENTORY_BACK";
						}
					}
				}
				else if (itemByIndex != this.inventoryConfig.exitItem)
				{
					text = "SGT_INVENTORY_USE_ITEM";
				}
				else
				{
					text = itemByIndex.GetName();
				}
				string name = itemByIndex.GetName();
				SGTextProcessing.SetStringParamValue(0, name);
				if (name != this.m_sLastDisplayedItemName)
				{
					selectionData.ReleaseDisplayString();
					this.m_sLastDisplayedItemName = name;
				}
				this.CheckRefresh(ref selectionData.m_hDisplayText, text, this.inventoryConfig.displayItemTextPreset, num, this.m_nFontScaling);
			}
			i++;
		}
		if (hRecentItem != null)
		{
			string text2 = string.Empty;
			UIElement_Inventory.RecentItemMode nRecentItemMode = this.m_nRecentItemMode;
			if (nRecentItemMode != UIElement_Inventory.RecentItemMode.Added)
			{
				if (nRecentItemMode == UIElement_Inventory.RecentItemMode.Removed)
				{
					text2 = hRecentItem.GetItemRemovedText();
					if (hRecentItem == this.inventoryConfig.dollarItem && (Application.isPlaying ? InteractHandler.Instance.GetItemAquiredAmount() : 0) > 1)
					{
						text2 = hRecentItem.GetItemRemovedTextMulti();
					}
				}
			}
			else
			{
				text2 = hRecentItem.GetReceivedText();
				if (hRecentItem == this.inventoryConfig.dollarItem && (Application.isPlaying ? InteractHandler.Instance.GetItemAquiredAmount() : 0) > 1)
				{
					text2 = hRecentItem.GetReceivedTextMulti();
				}
			}
			this.CheckRefresh(ref this.m_hRecentItemText, text2, this.inventoryConfig.newItemReceivedPreset, num, this.m_nFontScaling);
		}
		else
		{
			if (this.m_hRecentItemText != null)
			{
				this.m_hRecentItemText.Release();
			}
			this.m_hRecentItemText = null;
		}
		if (this.m_hInspectItem != null)
		{
			this.CheckRefresh(ref this.m_hInspectItemName, this.m_hInspectItem.GetName(), this.inventoryConfig.inspectItemNamePreset, num, this.m_nFontScaling | SGGlyphCache.FontScaling.GroupInventoryInspect);
			this.CheckRefresh(ref this.m_hInspectItemDesc, this.m_hInspectItem.GetDescription(), this.inventoryConfig.inspectItemDescPreset, num, this.m_nFontScaling | SGGlyphCache.FontScaling.GroupInventoryInspect);
			return;
		}
		if (this.m_hInspectItemName != null)
		{
			this.m_hInspectItemName.Release();
		}
		this.m_hInspectItemName = null;
		if (this.m_hInspectItemDesc != null)
		{
			this.m_hInspectItemDesc.Release();
		}
		this.m_hInspectItemDesc = null;
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x000ABB54 File Offset: 0x000A9D54
	private void OnDestroy()
	{
		int i = 0;
		int count = this.m_hSelectionData.Count;
		while (i < count)
		{
			UIElement_Inventory.SelectionData selectionData = this.m_hSelectionData[i];
			if (selectionData.m_hDisplayText != null)
			{
				selectionData.m_hDisplayText.Release();
			}
			i++;
		}
		if (this.m_hRecentItemText != null)
		{
			this.m_hRecentItemText.Release();
		}
		if (this.m_hInspectItemName != null)
		{
			this.m_hInspectItemName.Release();
		}
		if (this.m_hInspectItemDesc != null)
		{
			this.m_hInspectItemDesc.Release();
		}
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x000ABBD4 File Offset: 0x000A9DD4
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (this.inventoryConfig != null)
		{
			this.RefreshItemTexts();
			if (this.IsRecentItemScreen())
			{
				this.DrawRecentItemScreen(hCommandBuffer);
				return;
			}
			if (this.IsInspectItemScreen())
			{
				this.DrawInspectItemScreen(hCommandBuffer);
				return;
			}
			this.DrawInventoryScreen(hCommandBuffer);
		}
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x000ABC28 File Offset: 0x000A9E28
	private void DrawNumber(Matrix4x4 mParentTransform, CommandBuffer hCommandBuffer, Color cColorTarget, Vector3 vIconPosition, Vector3 vIconScale, int nNumberToDisplay)
	{
		int num = SGFW.GameUtils.ExtractDigitsReversed(nNumberToDisplay, UIElement_Inventory.l_nIntegerCache);
		Vector3 vector = vIconPosition;
		vector.x += vIconScale.x * 0.5f;
		vector.y -= vIconScale.y * 0.5f;
		Vector3 vector2 = new Vector3(4f, 8f, 1f);
		Vector3 vector3 = vector;
		vector3.x -= vector2.x * 0.5f;
		vector3.y += vector2.y * 0.5f;
		vector3.y -= 3f;
		float num2 = this.m_fBaseAlpha * this.m_fAlphaScaler;
		SGSpriteSheet spriteSheet = this.inventoryConfig.spriteSheet;
		Texture2D texture2D = ((spriteSheet != null) ? spriteSheet.spriteAtlas : null);
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (texture2D != null && this.inventoryConfig.itemMaterial != null)
		{
			float num3 = (float)texture2D.width;
			float num4 = (float)texture2D.height;
			for (int i = 0; i < num; i++)
			{
				int num5 = UIElement_Inventory.l_nIntegerCache[i];
				int num6 = 63;
				if (num5 == 0 || num5 == 5)
				{
					num6 = 62;
				}
				Rect pixelRect = spriteSheet.GetPixelRect(num6);
				int num7 = 0;
				int num8;
				if (num5 == 0 || num5 == 5)
				{
					num8 = 3;
					if (num5 == 5)
					{
						num7 = 1;
					}
				}
				else if (num5 >= 6)
				{
					num7 = 1;
					num8 = num5 - 6;
				}
				else
				{
					num8 = num5 - 1;
				}
				pixelRect.width = vector2.x;
				pixelRect.height = vector2.y;
				pixelRect.x += (float)num8 * pixelRect.width;
				pixelRect.y += (float)num7 * pixelRect.height;
				this.m_hPropertyBlock.SetTexture("_MainTex", texture2D);
				this.m_hPropertyBlock.SetVector("_MainTex_ST", SGHelpers.Atlasing.GetUVTransformFromPixelRect(pixelRect, num3, num4));
				this.m_hPropertyBlock.SetColor("_ColorTarget", cColorTarget);
				this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
				this.m_hPropertyBlock.SetFloat("_AlphaScaler", num2 * cColorTarget.a);
				hCommandBuffer.DrawMesh(imageMesh, mParentTransform * Matrix4x4.TRS(vector3, Quaternion.identity, vector2), this.inventoryConfig.itemMaterial, 0, 0, this.m_hPropertyBlock);
				vector3.x -= vector2.x;
			}
		}
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x000ABEA0 File Offset: 0x000AA0A0
	private Matrix4x4 GetInventoryTransform()
	{
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		int scale = this.GetScale();
		return localToWorldMatrix * Matrix4x4.Scale(new Vector3((float)scale, (float)scale, 1f)) * Matrix4x4.Translate(new Vector3(0f, (float)(-(float)this.inventoryConfig.gridCenterOffset), 0f));
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x000ABF00 File Offset: 0x000AA100
	private int GetScale()
	{
		int gameview_RENDER_HEIGHT = SGFW.DeviceSpecific.GAMEVIEW_RENDER_HEIGHT;
		return Mathf.Max(1, Mathf.FloorToInt((float)gameview_RENDER_HEIGHT / 180f));
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x000ABF2C File Offset: 0x000AA12C
	private Matrix4x4 GetTextTransform(Vector3 vPosition)
	{
		if (this.useDynamicTextScaling)
		{
			Vector3 one = Vector3.one;
			one.x = (one.y = 0.16666667f);
			return this.GetInventoryTransform() * Matrix4x4.TRS(vPosition, Quaternion.identity, one);
		}
		int scale = this.GetScale();
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		vPosition.y += (float)(-(float)this.inventoryConfig.gridCenterOffset);
		return localToWorldMatrix * Matrix4x4.Translate(vPosition * (float)scale);
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x000ABFB4 File Offset: 0x000AA1B4
	private void DrawRecentItemScreen(CommandBuffer hCommandBuffer)
	{
		InventoryItem hRecentItem = this.m_hRecentItem;
		Matrix4x4 inventoryTransform = this.GetInventoryTransform();
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (this.inventoryConfig.backgroundImage != null && this.inventoryConfig.backgroundImageMaterial != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", this.inventoryConfig.backgroundImage);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 0f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num);
			hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.Scale(new Vector3((float)this.inventoryConfig.pixelWidth, (float)this.inventoryConfig.pixelHeight, 1f)), this.inventoryConfig.backgroundImageMaterial, 0, 0, this.m_hPropertyBlock);
		}
		float num2 = (float)this.inventoryConfig.newItemIconSize;
		float num3 = (float)this.inventoryConfig.newItemIconOffsetY - num2 * 0.5f;
		Vector3 zero = Vector3.zero;
		zero.y = num3;
		Vector3 vector = new Vector3(num2, num2, 1f);
		Color itemColorSelected = this.inventoryConfig.itemColorSelected;
		Texture2D itemSpriteTexture = this.inventoryConfig.GetItemSpriteTexture();
		Vector4 itemSpriteUVTransform = this.inventoryConfig.GetItemSpriteUVTransform(hRecentItem.iconAtlasIndex);
		if (itemSpriteTexture != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", itemSpriteTexture);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", itemSpriteUVTransform);
			this.m_hPropertyBlock.SetColor("_ColorTarget", itemColorSelected);
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num * itemColorSelected.a);
			hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.inventoryConfig.itemMaterial, 0, 0, this.m_hPropertyBlock);
		}
		float num4 = 1f;
		if (this.m_hRecentItemText != null)
		{
			Matrix4x4 textTransform = this.GetTextTransform(new Vector3(0f, (float)(-(float)this.inventoryConfig.newItemReceivedOffset)));
			this.m_hRecentItemText.SetAlphaScaler(num4);
			this.m_hRecentItemText.UpdateWorldTransform(ref textTransform);
			this.m_hRecentItemText.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x000AC228 File Offset: 0x000AA428
	private void DrawInspectItemScreen(CommandBuffer hCommandBuffer)
	{
		Matrix4x4 inventoryTransform = this.GetInventoryTransform();
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (this.inventoryConfig.backgroundImage != null && this.inventoryConfig.backgroundImageMaterial != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", this.inventoryConfig.backgroundImage);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 0f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num);
			hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.Scale(new Vector3((float)this.inventoryConfig.pixelWidth, (float)this.inventoryConfig.pixelHeight, 1f)), this.inventoryConfig.backgroundImageMaterial, 0, 0, this.m_hPropertyBlock);
		}
		float num2 = (float)this.inventoryConfig.inspectItemIconSize;
		float num3 = (float)this.inventoryConfig.inspectItemIconOffsetX - num2 * 0.5f;
		float num4 = (float)this.inventoryConfig.inspectItemIconOffsetY - num2 * 0.5f;
		Vector3 zero = Vector3.zero;
		zero.x = num3;
		zero.y = num4;
		Vector3 vector = new Vector3(num2, num2, 1f);
		Color color = this.inventoryConfig.itemColorSelected;
		Texture2D itemSpriteTexture = this.inventoryConfig.GetItemSpriteTexture();
		Vector4 vector2 = this.inventoryConfig.GetItemSpriteUVTransform(this.m_hInspectItem.iconAtlasIndex);
		if (itemSpriteTexture != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", itemSpriteTexture);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", vector2);
			this.m_hPropertyBlock.SetColor("_ColorTarget", color);
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num * color.a);
			hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.inventoryConfig.itemMaterial, 0, 0, this.m_hPropertyBlock);
			if (this.m_hInspectItem == this.inventoryConfig.dollarItem)
			{
				int num5 = (Application.isPlaying ? InteractHandler.Instance.GetItemDollarCount() : 0);
				this.DrawNumber(inventoryTransform, hCommandBuffer, color, zero, vector, num5);
			}
		}
		if (this.inventoryConfig.inspectItemLineSpriteIndex >= 0)
		{
			float num6 = (float)this.inventoryConfig.inspectItemLineWidth;
			float num7 = (float)this.inventoryConfig.inspectItemLineHeight;
			float num8 = (float)this.inventoryConfig.inspectItemLineOffsetX;
			float num9 = (float)this.inventoryConfig.inspectItemLineOffsetY;
			Vector3 zero2 = Vector3.zero;
			zero2.x = num8;
			zero2.y = num9;
			Vector3 vector3 = new Vector3(num6, num7, 1f);
			color = this.inventoryConfig.itemColorNotSelected;
			vector2 = this.inventoryConfig.GetItemSpriteUVTransform(this.inventoryConfig.inspectItemLineSpriteIndex);
			if (itemSpriteTexture != null)
			{
				this.m_hPropertyBlock.SetTexture("_MainTex", itemSpriteTexture);
				this.m_hPropertyBlock.SetVector("_MainTex_ST", vector2);
				this.m_hPropertyBlock.SetColor("_ColorTarget", color);
				this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
				this.m_hPropertyBlock.SetFloat("_AlphaScaler", num * color.a);
				hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.TRS(zero2, Quaternion.identity, vector3), this.inventoryConfig.itemMaterial, 0, 0, this.m_hPropertyBlock);
			}
		}
		float num10 = 1f;
		if (this.m_hInspectItemName != null)
		{
			Matrix4x4 textTransform = this.GetTextTransform(new Vector3((float)(-(float)this.inventoryConfig.inspectItemNameOffsetX), (float)(-(float)this.inventoryConfig.inspectItemNameOffsetY)));
			this.m_hInspectItemName.SetAlphaScaler(num10);
			this.m_hInspectItemName.UpdateWorldTransform(ref textTransform);
			this.m_hInspectItemName.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
		if (this.m_hInspectItemDesc != null)
		{
			Matrix4x4 textTransform2 = this.GetTextTransform(new Vector3((float)(-(float)this.inventoryConfig.inspectItemDescOffsetX), (float)(-(float)this.inventoryConfig.inspectItemDescOffsetY)));
			this.m_hInspectItemDesc.SetAlphaScaler(num10);
			this.m_hInspectItemDesc.UpdateWorldTransform(ref textTransform2);
			this.m_hInspectItemDesc.DrawInCommandBuffer(hCommandBuffer, -1, -1);
		}
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x000AC688 File Offset: 0x000AA888
	private void DrawInventoryScreen(CommandBuffer hCommandBuffer)
	{
		Matrix4x4 inventoryTransform = this.GetInventoryTransform();
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		Mesh imageMesh = SGHelpers.Rendering.Meshes.GetImageMesh();
		if (this.inventoryConfig.backgroundImage != null && this.inventoryConfig.backgroundImageMaterial != null)
		{
			this.m_hPropertyBlock.SetTexture("_MainTex", this.inventoryConfig.backgroundImage);
			this.m_hPropertyBlock.SetVector("_MainTex_ST", new Vector4(1f, 1f, 0f, 0f));
			this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 0f);
			this.m_hPropertyBlock.SetFloat("_AlphaScaler", num);
			hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.Scale(new Vector3((float)this.inventoryConfig.pixelWidth, (float)this.inventoryConfig.pixelHeight, 1f)), this.inventoryConfig.backgroundImageMaterial, 0, 0, this.m_hPropertyBlock);
		}
		int numColumns = this.GetNumColumns();
		float num2 = (float)this.inventoryConfig.itemIconSize;
		float num3 = (float)this.inventoryConfig.itemIconPadding;
		float num4 = -((float)(numColumns - 1) * (num2 + num3) * 0.5f);
		float num5 = (float)this.inventoryConfig.pixelHeight * 0.5f - (num2 + num3) * 0.5f;
		int num6 = 0;
		if (this.m_nSelectedX >= numColumns)
		{
			this.m_nSelectedX = numColumns - 1;
		}
		else if (this.m_nSelectedX < 0)
		{
			this.m_nSelectedX = 0;
		}
		if (this.m_nSelectedY >= this.inventoryConfig.itemRows)
		{
			this.m_nSelectedY = this.inventoryConfig.itemRows - 1;
		}
		else if (this.m_nSelectedY < 0)
		{
			this.m_nSelectedY = 0;
		}
		for (int i = 0; i < this.inventoryConfig.itemRows; i++)
		{
			for (int j = 0; j < numColumns; j++)
			{
				Vector3 zero = Vector3.zero;
				zero.x = num4 + (num2 + num3) * (float)j;
				zero.y = num5 - (num2 + num3) * (float)i;
				Vector3 vector = new Vector3(num2, num2, 1f);
				InventoryItem itemByIndex = this.GetItemByIndex(num6);
				Color color = Color.Lerp(this.inventoryConfig.itemColorNotSelected, this.inventoryConfig.itemColorSelected, this.inventoryConfig.itemSelectionFade.Evaluate(this.m_hSelectionData[num6].m_fSelectionLerp));
				int num7 = this.inventoryConfig.emptyFrameAtlasIndex;
				if (itemByIndex != null)
				{
					num7 = itemByIndex.iconAtlasIndex;
				}
				Texture2D itemSpriteTexture = this.inventoryConfig.GetItemSpriteTexture();
				Vector4 itemSpriteUVTransform = this.inventoryConfig.GetItemSpriteUVTransform(num7);
				if (itemSpriteTexture != null)
				{
					this.m_hPropertyBlock.SetTexture("_MainTex", itemSpriteTexture);
					this.m_hPropertyBlock.SetVector("_MainTex_ST", itemSpriteUVTransform);
					this.m_hPropertyBlock.SetColor("_ColorTarget", color);
					this.m_hPropertyBlock.SetFloat("_ColorTargetLerp", 1f);
					this.m_hPropertyBlock.SetFloat("_AlphaScaler", num * color.a);
					hCommandBuffer.DrawMesh(imageMesh, inventoryTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.inventoryConfig.itemMaterial, 0, 0, this.m_hPropertyBlock);
					if (itemByIndex == this.inventoryConfig.dollarItem)
					{
						int num8 = (Application.isPlaying ? InteractHandler.Instance.GetItemDollarCount() : 0);
						this.DrawNumber(inventoryTransform, hCommandBuffer, color, zero, vector, num8);
					}
				}
				num6++;
			}
		}
		int k = 0;
		int count = this.m_hSelectionData.Count;
		while (k < count)
		{
			UIElement_Inventory.SelectionData selectionData = this.m_hSelectionData[k];
			float num9 = num * this.inventoryConfig.itemSelectionFade.Evaluate(selectionData.m_fSelectionLerp);
			if (selectionData.m_hDisplayText != null)
			{
				Matrix4x4 textTransform = this.GetTextTransform(new Vector3((float)(-(float)this.inventoryConfig.displayItemTextOffsetX), (float)(-(float)this.inventoryConfig.displayItemTextOffsetY)));
				selectionData.m_hDisplayText.SetAlphaScaler(num9);
				selectionData.m_hDisplayText.UpdateWorldTransform(ref textTransform);
				selectionData.m_hDisplayText.DrawInCommandBuffer(hCommandBuffer, -1, -1);
			}
			k++;
		}
	}

	// Token: 0x0400188F RID: 6287
	private const int DEFAULT_MAX_ITEMS = 84;

	// Token: 0x04001890 RID: 6288
	[InlineEditableScriptableObject]
	public InventoryConfig inventoryConfig;

	// Token: 0x04001891 RID: 6289
	private bool useDynamicTextScaling;

	// Token: 0x04001892 RID: 6290
	private MaterialPropertyBlock m_hPropertyBlock;

	// Token: 0x04001893 RID: 6291
	private int m_nSelectedX;

	// Token: 0x04001894 RID: 6292
	private int m_nSelectedY;

	// Token: 0x04001895 RID: 6293
	private InventoryItem m_hSelectedItem;

	// Token: 0x04001896 RID: 6294
	private UIElement_Inventory.InventoryMode m_nMode;

	// Token: 0x04001897 RID: 6295
	private bool m_bPlayShowSoundPending;

	// Token: 0x04001898 RID: 6296
	private InventoryItem m_hInspectItem;

	// Token: 0x04001899 RID: 6297
	private SGGlyphString m_hInspectItemName;

	// Token: 0x0400189A RID: 6298
	private SGGlyphString m_hInspectItemDesc;

	// Token: 0x0400189B RID: 6299
	private InventoryItem m_hRecentItem;

	// Token: 0x0400189C RID: 6300
	private UIElement_Inventory.RecentItemMode m_nRecentItemMode;

	// Token: 0x0400189D RID: 6301
	private SGGlyphString m_hRecentItemText;

	// Token: 0x0400189E RID: 6302
	private float m_fTimeSinceRecentItemSet = -1f;

	// Token: 0x0400189F RID: 6303
	private SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.InventoryUI;

	// Token: 0x040018A0 RID: 6304
	private string m_sLastDisplayedItemName = string.Empty;

	// Token: 0x040018A1 RID: 6305
	private List<UIElement_Inventory.SelectionData> m_hSelectionData = new List<UIElement_Inventory.SelectionData>(SGHelpers.AllocateArrayWithInstances<UIElement_Inventory.SelectionData>(84));

	// Token: 0x040018A2 RID: 6306
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x040018A3 RID: 6307
	private static int[] l_nIntegerCache = new int[16];

	// Token: 0x02000449 RID: 1097
	public enum InventoryMode
	{
		// Token: 0x04002B43 RID: 11075
		Use,
		// Token: 0x04002B44 RID: 11076
		Inspect
	}

	// Token: 0x0200044A RID: 1098
	public enum RecentItemMode
	{
		// Token: 0x04002B46 RID: 11078
		Invalid,
		// Token: 0x04002B47 RID: 11079
		Added,
		// Token: 0x04002B48 RID: 11080
		Removed
	}

	// Token: 0x0200044B RID: 1099
	private class SelectionData
	{
		// Token: 0x06001FE1 RID: 8161 RVA: 0x000F6C02 File Offset: 0x000F4E02
		public void StepSelectionLerp(float fAmount)
		{
			this.m_fSelectionLerp = Mathf.Clamp01(this.m_fSelectionLerp + fAmount);
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000F6C17 File Offset: 0x000F4E17
		public void ReleaseDisplayString()
		{
			if (this.m_hDisplayText != null)
			{
				this.m_hDisplayText.Release();
				this.m_hDisplayText = null;
			}
		}

		// Token: 0x04002B49 RID: 11081
		public float m_fSelectionLerp;

		// Token: 0x04002B4A RID: 11082
		public SGGlyphString m_hDisplayText;
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200017F RID: 383
[CreateAssetMenu(fileName = "New Inventory Config", menuName = "Perspective Asset/Inventory Config", order = -500)]
public class InventoryConfig : ScriptableObject
{
	// Token: 0x06001326 RID: 4902 RVA: 0x000A1FC1 File Offset: 0x000A01C1
	public Texture2D GetItemSpriteTexture()
	{
		if (!(this.spriteSheet != null))
		{
			return null;
		}
		return this.spriteSheet.spriteAtlas;
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x000A1FDE File Offset: 0x000A01DE
	public Vector4 GetItemSpriteUVTransform(int nSpriteIndex)
	{
		if (this.spriteSheet != null)
		{
			return this.spriteSheet.GetUVTransform(nSpriteIndex);
		}
		return new Vector4(1f, 1f, 0f, 0f);
	}

	// Token: 0x0400174E RID: 5966
	[Header("Special Items")]
	public InventoryItem exitItem;

	// Token: 0x0400174F RID: 5967
	public InventoryItem dollarItem;

	// Token: 0x04001750 RID: 5968
	public List<InventoryItem> scriptPageItems = new List<InventoryItem>();

	// Token: 0x04001751 RID: 5969
	[Header("Inventory Display")]
	public const int nativeHeightInPixels = 180;

	// Token: 0x04001752 RID: 5970
	public int pixelWidth = 480;

	// Token: 0x04001753 RID: 5971
	public int pixelHeight = 300;

	// Token: 0x04001754 RID: 5972
	public int gridCenterOffset;

	// Token: 0x04001755 RID: 5973
	public Texture2D backgroundImage;

	// Token: 0x04001756 RID: 5974
	public Material backgroundImageMaterial;

	// Token: 0x04001757 RID: 5975
	public float itemSelectionFadeTime = 0.2f;

	// Token: 0x04001758 RID: 5976
	[CopyableAnimCurve(SGAnimCurveUIType.Normalized, 0f, 0f)]
	public AnimationCurve itemSelectionFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04001759 RID: 5977
	public bool itemSelectionFadeOut = true;

	// Token: 0x0400175A RID: 5978
	[InlineEditableScriptableObject]
	public TextPreset displayItemTextPreset;

	// Token: 0x0400175B RID: 5979
	public int displayItemTextOffsetX;

	// Token: 0x0400175C RID: 5980
	public int displayItemTextOffsetY;

	// Token: 0x0400175D RID: 5981
	[Header("Use Item Mode")]
	public SGScriptAudio showSound = new SGScriptAudio();

	// Token: 0x0400175E RID: 5982
	public SGScriptAudio selectSound = new SGScriptAudio();

	// Token: 0x0400175F RID: 5983
	public SGScriptAudio emptySlotSound = new SGScriptAudio();

	// Token: 0x04001760 RID: 5984
	[Header("Inspect Item Mode")]
	public int inspectItemIconSize = 16;

	// Token: 0x04001761 RID: 5985
	public int inspectItemIconOffsetX;

	// Token: 0x04001762 RID: 5986
	public int inspectItemIconOffsetY;

	// Token: 0x04001763 RID: 5987
	public int inspectItemLineSpriteIndex = -1;

	// Token: 0x04001764 RID: 5988
	public int inspectItemLineWidth = 240;

	// Token: 0x04001765 RID: 5989
	public int inspectItemLineHeight = 16;

	// Token: 0x04001766 RID: 5990
	public int inspectItemLineOffsetX;

	// Token: 0x04001767 RID: 5991
	public int inspectItemLineOffsetY;

	// Token: 0x04001768 RID: 5992
	[InlineEditableScriptableObject]
	public TextPreset inspectItemNamePreset;

	// Token: 0x04001769 RID: 5993
	public int inspectItemNameOffsetX;

	// Token: 0x0400176A RID: 5994
	public int inspectItemNameOffsetY;

	// Token: 0x0400176B RID: 5995
	[InlineEditableScriptableObject]
	public TextPreset inspectItemDescPreset;

	// Token: 0x0400176C RID: 5996
	public int inspectItemDescOffsetX;

	// Token: 0x0400176D RID: 5997
	public int inspectItemDescOffsetY;

	// Token: 0x0400176E RID: 5998
	public TransitionSettings inspectItemShow;

	// Token: 0x0400176F RID: 5999
	public TransitionSettings inspectItemHide;

	// Token: 0x04001770 RID: 6000
	[Header("Add/Remove Item")]
	public int newItemIconSize = 16;

	// Token: 0x04001771 RID: 6001
	public int newItemIconOffsetY;

	// Token: 0x04001772 RID: 6002
	[InlineEditableScriptableObject]
	public TextPreset newItemReceivedPreset;

	// Token: 0x04001773 RID: 6003
	public int newItemReceivedOffset = 32;

	// Token: 0x04001774 RID: 6004
	public SGScriptAudio newItemSound = new SGScriptAudio();

	// Token: 0x04001775 RID: 6005
	public SGScriptAudio removeItemSound = new SGScriptAudio();

	// Token: 0x04001776 RID: 6006
	[Header("Inventory Grid")]
	public bool wrapGridSelection = true;

	// Token: 0x04001777 RID: 6007
	public int itemColumns = 6;

	// Token: 0x04001778 RID: 6008
	public int itemRows = 3;

	// Token: 0x04001779 RID: 6009
	public int itemIconSize = 32;

	// Token: 0x0400177A RID: 6010
	public int itemIconPadding = 4;

	// Token: 0x0400177B RID: 6011
	public Material itemMaterial;

	// Token: 0x0400177C RID: 6012
	[ColorUsage(true, true)]
	public Color itemColorSelected = new Color(0.85f, 0.85f, 0.85f, 1f);

	// Token: 0x0400177D RID: 6013
	[ColorUsage(true, true)]
	public Color itemColorNotSelected = new Color(0.25f, 0.25f, 0.25f, 1f);

	// Token: 0x0400177E RID: 6014
	[Header("Sprite Sheet")]
	public SGSpriteSheet spriteSheet;

	// Token: 0x0400177F RID: 6015
	[HideInInspector]
	public int emptyFrameAtlasIndex;
}

using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000193 RID: 403
public class UIElement_Map : UIElement
{
	// Token: 0x06001473 RID: 5235 RVA: 0x000ACB20 File Offset: 0x000AAD20
	public void OnShowMap(FuzzyMap hMap)
	{
		this.m_hActiveMap = hMap;
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x000ACB29 File Offset: 0x000AAD29
	public void OnHideMap()
	{
		this.m_hActiveMap = null;
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x000ACB32 File Offset: 0x000AAD32
	public void OnDisable()
	{
		this.m_hMapNameString.ReleaseString();
		this.m_hRoomNameString.ReleaseString();
		this.m_hMapDescriptionString.ReleaseString();
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x000ACB58 File Offset: 0x000AAD58
	private void UpdateDescriptionString(SGGlyphString.DynamicDrawString hDrawString, string sText, TextPreset hTextPreset, Vector3 vWorldPos, float fTextRectWidth)
	{
		SGGlyphCache.FontScaling fontScaling = base.GetFontScaling() | SGGlyphCache.FontScaling.GroupMaps;
		if (!string.IsNullOrEmpty(sText))
		{
			float num = 0f;
			if (fTextRectWidth > 0f)
			{
				vWorldPos.x += fTextRectWidth * 0.5f;
			}
			hDrawString.UpdateString(sText, ref num, hTextPreset, fTextRectWidth, fontScaling, this.autoScaleContent);
			Matrix4x4 worldTransform_Translate = base.GetWorldTransform_Translate(vWorldPos);
			hDrawString.UpdateWorldTransform(ref worldTransform_Translate, 1f);
			return;
		}
		hDrawString.ReleaseString();
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x000ACBCC File Offset: 0x000AADCC
	private bool ApplyVisitRoomRenderState(ref UIElement_Map.VisitedRoomRenderState nCurrentRenderState, UIElement_Map.VisitedRoomRenderState nNextRenderState, float fHighlightTime, MaterialPropertyBlock hPropertyBlock)
	{
		if (nNextRenderState == UIElement_Map.VisitedRoomRenderState.Unknown)
		{
			return false;
		}
		float num = 0f;
		if (fHighlightTime > 0f)
		{
			num = this.config.hoverEmissiveTransitionCurve.ExtEvaluateNormalized(this.config.hoverTransitionTime, fHighlightTime);
		}
		switch (nNextRenderState)
		{
		case UIElement_Map.VisitedRoomRenderState.Visited:
		{
			hPropertyBlock.Clear();
			Color visitedEmissive01Hover = this.config.visitedEmissive01Hover;
			Color visitedEmissive02Hover = this.config.visitedEmissive02Hover;
			Color visitedEmissive01Hover2 = this.config.visitedEmissive01Hover;
			Color visitedEmissive02Hover2 = this.config.visitedEmissive02Hover;
			visitedEmissive01Hover.a = (visitedEmissive02Hover.a = 0f);
			visitedEmissive02Hover2.a = (visitedEmissive01Hover2.a = 1f);
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, Color.Lerp(visitedEmissive01Hover, visitedEmissive01Hover2, num));
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, Color.Lerp(visitedEmissive02Hover, visitedEmissive02Hover2, num));
			hPropertyBlock.SetTexture(SGShaderParam.MainTex, Texture2D.blackTexture);
			break;
		}
		case UIElement_Map.VisitedRoomRenderState.Unvisited:
			hPropertyBlock.Clear();
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, Color.Lerp(this.config.unvisitedEmissive01, this.config.unvisitedEmissive01Hover, num));
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, Color.Lerp(this.config.unvisitedEmissive02, this.config.unvisitedEmissive02Hover, num));
			hPropertyBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
			break;
		case UIElement_Map.VisitedRoomRenderState.Current:
		{
			hPropertyBlock.Clear();
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, Color.Lerp(this.config.currentRoomEmissive01, this.config.currentRoomEmissive01Hover, num));
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, Color.Lerp(this.config.currentRoomEmissive02, this.config.currentRoomEmissive02Hover, num));
			float highlightCurrentRoomAlpha = this.config.GetHighlightCurrentRoomAlpha(this.logic.GetTime());
			float hoverCurrentRoomAlpha = this.config.GetHoverCurrentRoomAlpha(this.logic.GetTime());
			hPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, Mathf.Lerp(highlightCurrentRoomAlpha, hoverCurrentRoomAlpha, num));
			hPropertyBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
			break;
		}
		}
		nCurrentRenderState = nNextRenderState;
		return true;
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x000ACDE8 File Offset: 0x000AAFE8
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.UpdateDescriptionString(this.m_hMapNameString, this.m_hActiveMap.GetMapName(), this.config.mapNameTextPreset, this.config.GetMapNamePositionWorld(), -1f);
		string text;
		if (this.logic.GetHoveredRoomName(out text))
		{
			this.UpdateDescriptionString(this.m_hRoomNameString, text, this.config.roomNamePreset, this.config.GetRoomNamePositionWorld(), this.config.maxTextWidth);
			this.m_hRoomNameString.SetAlpha(this.logic.GetHoveredRoomAlpha());
		}
		else
		{
			this.m_hRoomNameString.ReleaseString();
		}
		FuzzyMap.Room currentRoom = this.logic.GetCurrentRoom();
		this.UpdateDescriptionString(this.m_hMapDescriptionString, this.m_hActiveMap.GetMapDescription(), this.config.mapDescriptionPreset, this.config.GetMapDescriptionPositionWorld(), this.config.maxTextWidth);
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		Vector3 vector = new Vector3((float)this.m_hActiveMap.renderOffset.x, (float)(-(float)this.m_hActiveMap.renderOffset.y));
		UIElement_Map.VisitedRoomRenderState visitedRoomRenderState = UIElement_Map.VisitedRoomRenderState.Unknown;
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.unvisitedEmissive01);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.unvisitedEmissive02);
		shared.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
		Matrix4x4 worldTransform_TranslateScale = base.GetWorldTransform_TranslateScale(vector, Vector3.one);
		int i = 0;
		int count = this.m_hActiveMap.rooms.Count;
		while (i < count)
		{
			FuzzyMap.Room room = this.m_hActiveMap.rooms[i];
			Mesh mesh = room.GetMesh();
			if (mesh != null)
			{
				UIElement_Map.VisitedRoomRenderState visitedRoomRenderState2;
				if (room == currentRoom && this.config.geoTagMode == FuzzyMapConfig.GeoTagMode.HighlightRoom)
				{
					visitedRoomRenderState2 = UIElement_Map.VisitedRoomRenderState.Current;
				}
				else if (!this.logic.HasVisitedMapRoom(this.m_hActiveMap, room.guid))
				{
					visitedRoomRenderState2 = UIElement_Map.VisitedRoomRenderState.Unvisited;
				}
				else
				{
					visitedRoomRenderState2 = UIElement_Map.VisitedRoomRenderState.Visited;
				}
				if (this.ApplyVisitRoomRenderState(ref visitedRoomRenderState, visitedRoomRenderState2, room.m_fHighlightTimer, shared))
				{
					UIElement.DrawPropertyBlockWithMesh(hCommandBuffer, mesh, worldTransform_TranslateScale, this.config.material, shared);
				}
			}
			i++;
		}
		shared.Clear();
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.emissive01);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.emissive02);
		shared.SetTexture(SGShaderParam.MainTex, this.m_hActiveMap.mapTexture);
		Vector3 vector2 = new Vector3((float)this.m_hActiveMap.mapTexture.width, (float)this.m_hActiveMap.mapTexture.height, 1f);
		UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, base.GetWorldTransform_TranslateScale(vector, vector2), this.config.material, shared);
		InteractHandler instance = InteractHandler.Instance;
		shared.SetColor(SGShaderParam.EmissiveColor, this.config.emissive01);
		shared.SetColor(SGShaderParam.EmissiveColor2, this.config.emissive02);
		Mesh imageMeshTopLeft = SGHelpers.Rendering.Meshes.GetImageMeshTopLeft();
		int j = 0;
		int count2 = this.m_hActiveMap.icons.Count;
		while (j < count2)
		{
			FuzzyMap.MapIcon mapIcon = this.m_hActiveMap.icons[j];
			if (mapIcon.IsValid())
			{
				if (!string.IsNullOrEmpty(mapIcon.flag))
				{
					if (mapIcon.flagMode == FuzzyMap.MapIcon.FlagMode.Blocking)
					{
						if (instance.HasFlag(mapIcon.flag))
						{
							goto IL_03BC;
						}
					}
					else if (!instance.HasFlag(mapIcon.flag))
					{
						goto IL_03BC;
					}
				}
				int num;
				if (this.logic.GetIconSpriteIndexOverride(mapIcon.name, out num))
				{
					UIElement_Map.l_hTempSprite.spriteSheet = mapIcon.sprite.spriteSheet;
					UIElement_Map.l_hTempSprite.spriteIndex = num;
					UIElement_Map.l_hTempSprite.ApplyToBlock(shared);
				}
				else
				{
					mapIcon.sprite.ApplyToBlock(shared);
				}
				UIElement.DrawPropertyBlockWithMesh(hCommandBuffer, imageMeshTopLeft, worldTransform_TranslateScale * mapIcon.GetWorldTransform(), this.config.material, shared);
			}
			IL_03BC:
			j++;
		}
		shared.SetVector(SGShaderParam.MainTex_ST, new Vector4(1f, 1f, 0f, 0f));
		this.DrawDynamicMapIcon(this.config.cursor, this.logic.GetCursorPos(), ref worldTransform_TranslateScale, shared, hCommandBuffer, this.logic.GetCursorTime());
		if (this.config.geoTagMode == FuzzyMapConfig.GeoTagMode.Icon && currentRoom != null)
		{
			this.DrawDynamicMapIcon(this.config.geoTag, currentRoom.cursorStartPoint, ref worldTransform_TranslateScale, shared, hCommandBuffer, this.logic.GetTime());
		}
		this.m_hRoomNameString.DrawInCommandBuffer(hCommandBuffer);
		this.m_hMapNameString.DrawInCommandBuffer(hCommandBuffer);
		this.m_hMapDescriptionString.DrawInCommandBuffer(hCommandBuffer);
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x000AD270 File Offset: 0x000AB470
	private void DrawDynamicMapIcon(FuzzyMapConfig.DynamicMapIcon hMapIcon, Vector3 vPosition, ref Matrix4x4 mParentTransform, MaterialPropertyBlock hBlock, CommandBuffer hCommandBuffer, float fTime)
	{
		if (hMapIcon.texture != null)
		{
			float scale = hMapIcon.GetScale(fTime);
			vPosition = FuzzyMap.TextureToWorld(vPosition);
			Matrix4x4 matrix4x = mParentTransform * Matrix4x4.TRS(vPosition, Quaternion.identity, new Vector3((float)hMapIcon.texture.width + scale, (float)hMapIcon.texture.height + scale, 1f));
			hBlock.SetTexture(SGShaderParam.MainTex, hMapIcon.texture);
			hBlock.SetFloat(SGShaderParam.AlphaScaler, hMapIcon.GetAlpha(fTime));
			UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, matrix4x, this.config.material, hBlock);
		}
	}

	// Token: 0x040018A4 RID: 6308
	public FuzzyMapLogic logic;

	// Token: 0x040018A5 RID: 6309
	public FuzzyMapConfig config;

	// Token: 0x040018A6 RID: 6310
	private FuzzyMap m_hActiveMap;

	// Token: 0x040018A7 RID: 6311
	private SGGlyphString.DynamicDrawString m_hMapNameString = new SGGlyphString.DynamicDrawString();

	// Token: 0x040018A8 RID: 6312
	private SGGlyphString.DynamicDrawString m_hRoomNameString = new SGGlyphString.DynamicDrawString();

	// Token: 0x040018A9 RID: 6313
	private SGGlyphString.DynamicDrawString m_hMapDescriptionString = new SGGlyphString.DynamicDrawString();

	// Token: 0x040018AA RID: 6314
	private static SGSprite l_hTempSprite = new SGSprite();

	// Token: 0x0200044C RID: 1100
	private enum VisitedRoomRenderState
	{
		// Token: 0x04002B4C RID: 11084
		Unknown = -1,
		// Token: 0x04002B4D RID: 11085
		Visited,
		// Token: 0x04002B4E RID: 11086
		Unvisited,
		// Token: 0x04002B4F RID: 11087
		Current
	}
}

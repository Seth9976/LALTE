using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200017E RID: 382
[CreateAssetMenu(fileName = "New Map Config", menuName = "Perspective Asset/Map Config", order = -500)]
public class FuzzyMapConfig : ScriptableObject
{
	// Token: 0x06001320 RID: 4896 RVA: 0x000A1C90 File Offset: 0x0009FE90
	public float GetHighlightCurrentRoomAlpha(float fTime)
	{
		if (this.highlightCurrentRoomAnimationTime <= 0f)
		{
			return this.highlightCurrentRoomAlpha.Evaluate(0f);
		}
		return this.highlightCurrentRoomAlpha.Evaluate(Mathf.Repeat(fTime, this.highlightCurrentRoomAnimationTime) / this.highlightCurrentRoomAnimationTime);
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x000A1CCE File Offset: 0x0009FECE
	public Vector3 GetMapNamePositionWorld()
	{
		return FuzzyMap.TextureToWorld(this.mapNamePositionX, this.mapNamePositionY);
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x000A1CE6 File Offset: 0x0009FEE6
	public Vector3 GetRoomNamePositionWorld()
	{
		return FuzzyMap.TextureToWorld(this.roomNamePositionX, this.roomNamePositionY);
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x000A1CFE File Offset: 0x0009FEFE
	public Vector3 GetMapDescriptionPositionWorld()
	{
		return FuzzyMap.TextureToWorld(this.mapDescriptionPositionX, this.mapDescriptionPositionY);
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x000A1D16 File Offset: 0x0009FF16
	public float GetHoverCurrentRoomAlpha(float fTime)
	{
		if (this.highlightCurrentRoomAnimationTime <= 0f)
		{
			return this.hoverCurrentRoomAlpha.Evaluate(0f);
		}
		return this.hoverCurrentRoomAlpha.Evaluate(Mathf.Repeat(fTime, this.highlightCurrentRoomAnimationTime) / this.highlightCurrentRoomAnimationTime);
	}

	// Token: 0x04001729 RID: 5929
	public Material material;

	// Token: 0x0400172A RID: 5930
	public TextPreset mapNameTextPreset;

	// Token: 0x0400172B RID: 5931
	public TextPreset roomNamePreset;

	// Token: 0x0400172C RID: 5932
	public TextPreset mapDescriptionPreset;

	// Token: 0x0400172D RID: 5933
	public AnimationCurve roomNameFadeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x0400172E RID: 5934
	public float roomNameFadeCurveTime = 0.125f;

	// Token: 0x0400172F RID: 5935
	public FuzzyMapConfig.GeoTagMode geoTagMode;

	// Token: 0x04001730 RID: 5936
	public AnimationCurve highlightCurrentRoomAlpha = AnimationCurve.Constant(0f, 1f, 1f);

	// Token: 0x04001731 RID: 5937
	public float highlightCurrentRoomAnimationTime = 1f;

	// Token: 0x04001732 RID: 5938
	public FuzzyMapConfig.DynamicMapIcon geoTag = new FuzzyMapConfig.DynamicMapIcon();

	// Token: 0x04001733 RID: 5939
	public FuzzyMapConfig.DynamicMapIcon cursor = new FuzzyMapConfig.DynamicMapIcon();

	// Token: 0x04001734 RID: 5940
	public Vector2 cursorDefaultPosition = new Vector2(960f, 540f);

	// Token: 0x04001735 RID: 5941
	public float cursorPixelsPerSecond = 10f;

	// Token: 0x04001736 RID: 5942
	public float mapNamePositionX;

	// Token: 0x04001737 RID: 5943
	public float mapNamePositionY;

	// Token: 0x04001738 RID: 5944
	public float roomNamePositionX;

	// Token: 0x04001739 RID: 5945
	public float roomNamePositionY;

	// Token: 0x0400173A RID: 5946
	public float mapDescriptionPositionX;

	// Token: 0x0400173B RID: 5947
	public float mapDescriptionPositionY;

	// Token: 0x0400173C RID: 5948
	public float maxTextWidth = -1f;

	// Token: 0x0400173D RID: 5949
	public List<GameObject> mapPrefabs = new List<GameObject>();

	// Token: 0x0400173E RID: 5950
	[ColorUsage(false, true)]
	public Color emissive01 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x0400173F RID: 5951
	[ColorUsage(false, true)]
	public Color emissive02 = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001740 RID: 5952
	public bool showUnvisitedRooms = true;

	// Token: 0x04001741 RID: 5953
	[Header("Unvisited Rooms")]
	[ColorUsage(false, true)]
	public Color unvisitedEmissive01 = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001742 RID: 5954
	[ColorUsage(false, true)]
	public Color unvisitedEmissive02 = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001743 RID: 5955
	[ColorUsage(false, true)]
	public Color unvisitedEmissive01Hover = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001744 RID: 5956
	[ColorUsage(false, true)]
	public Color unvisitedEmissive02Hover = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001745 RID: 5957
	[Header("Visited Rooms")]
	[ColorUsage(false, true)]
	public Color visitedEmissive01Hover = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001746 RID: 5958
	[ColorUsage(false, true)]
	public Color visitedEmissive02Hover = new Color(0.5f, 0.5f, 0.5f, 0f);

	// Token: 0x04001747 RID: 5959
	[Header("Current Room")]
	[ColorUsage(false, true)]
	public Color currentRoomEmissive01 = new Color(0.75f, 0.75f, 0.75f, 0f);

	// Token: 0x04001748 RID: 5960
	[ColorUsage(false, true)]
	public Color currentRoomEmissive02 = new Color(0.75f, 0.75f, 0.75f, 0f);

	// Token: 0x04001749 RID: 5961
	[ColorUsage(false, true)]
	public Color currentRoomEmissive01Hover = new Color(0.75f, 0.75f, 0.75f, 0f);

	// Token: 0x0400174A RID: 5962
	[ColorUsage(false, true)]
	public Color currentRoomEmissive02Hover = new Color(0.75f, 0.75f, 0.75f, 0f);

	// Token: 0x0400174B RID: 5963
	public AnimationCurve hoverCurrentRoomAlpha = AnimationCurve.Constant(0f, 1f, 1f);

	// Token: 0x0400174C RID: 5964
	public float hoverTransitionTime = 1f;

	// Token: 0x0400174D RID: 5965
	public AnimationCurve hoverEmissiveTransitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x0200042D RID: 1069
	public enum GeoTagMode
	{
		// Token: 0x04002A75 RID: 10869
		Icon,
		// Token: 0x04002A76 RID: 10870
		HighlightRoom
	}

	// Token: 0x0200042E RID: 1070
	[Serializable]
	public class DynamicMapIcon
	{
		// Token: 0x06001F94 RID: 8084 RVA: 0x000F52C8 File Offset: 0x000F34C8
		public float GetScale(float fTime)
		{
			if (this.animationTime <= 0f)
			{
				return this.additiveScaleCurve.Evaluate(0f);
			}
			return this.additiveScaleCurve.Evaluate(Mathf.Repeat(fTime, this.animationTime) / this.animationTime);
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x000F5306 File Offset: 0x000F3506
		public float GetAlpha(float fTime)
		{
			if (this.animationTime <= 0f)
			{
				return this.alphaCurve.Evaluate(0f);
			}
			return this.alphaCurve.Evaluate(Mathf.Repeat(fTime, this.animationTime) / this.animationTime);
		}

		// Token: 0x04002A77 RID: 10871
		public Texture2D texture;

		// Token: 0x04002A78 RID: 10872
		public AnimationCurve alphaCurve = AnimationCurve.Constant(0f, 1f, 1f);

		// Token: 0x04002A79 RID: 10873
		public SGScaledAnimationCurve additiveScaleCurve = new SGScaledAnimationCurve(AnimationCurve.Constant(0f, 1f, 0f), 1f);

		// Token: 0x04002A7A RID: 10874
		public float animationTime = 1.25f;
	}
}

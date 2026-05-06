using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C1 RID: 193
public class AdventureGameHotSpot : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x06000903 RID: 2307 RVA: 0x0003E633 File Offset: 0x0003C833
	public string GetHoverText()
	{
		return LevelLocalizationTools.SelectString(this.hoverText, this.hoverTextTag);
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x0003E646 File Offset: 0x0003C846
	public static bool GetImageFromIndex(int nIndex, List<Texture2D> hImages, out Texture2D hTexture)
	{
		hTexture = null;
		if (nIndex >= 0 && hImages.Count > 0)
		{
			hTexture = hImages[nIndex % hImages.Count];
		}
		return hTexture != null;
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x0003E670 File Offset: 0x0003C870
	public bool GetImageFromIndex(int nIndex, out Texture2D hTexture)
	{
		hTexture = ((nIndex < this.defaultState.images.Count) ? this.defaultState.images[nIndex] : null);
		return hTexture != null;
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0003E6A4 File Offset: 0x0003C8A4
	public bool IsInHotspot(Vector2 vLocalCursorPos)
	{
		vLocalCursorPos.x = Mathf.Round(vLocalCursorPos.x);
		vLocalCursorPos.y = Mathf.Round(vLocalCursorPos.y);
		switch (this.shape)
		{
		case AdventureGameHotSpot.HotSpotShape.UseSprite:
			if (this.defaultState.images.Count > 0 && this.defaultState.images[0] != null)
			{
				Texture2D texture2D = this.defaultState.images[0];
				Rect rect = new Rect((float)(-(float)texture2D.width / 2), (float)(-(float)texture2D.height / 2), (float)texture2D.width, (float)texture2D.height);
				if (rect.Contains(vLocalCursorPos))
				{
					return true;
				}
			}
			break;
		case AdventureGameHotSpot.HotSpotShape.Rectangle:
		{
			Vector2 vector = vLocalCursorPos;
			int i = 0;
			int count = this.shapeRects.Count;
			while (i < count)
			{
				if (AdventureGameHotSpot.CheckShapeRect(vector, this.shapeRects[i]))
				{
					return true;
				}
				i++;
			}
			return AdventureGameHotSpot.CheckShapeRect(vector, this.shapeRect);
		}
		case AdventureGameHotSpot.HotSpotShape.Polygon:
		{
			if (this.polygon.Count < 3 || !this.polygonRect.Contains(vLocalCursorPos))
			{
				return false;
			}
			Vector2 vector2 = vLocalCursorPos - Vector2.left * this.polygonRect.width * 2f;
			int num = 0;
			int j = 0;
			int count2 = this.polygon.Count;
			while (j < count2)
			{
				if (SGLineTools.LineSegmentIntersection(vector2, vLocalCursorPos, this.polygon[j], this.polygon[(j + 1) % count2]))
				{
					num++;
				}
				j++;
			}
			return num % 2 == 1;
		}
		}
		return false;
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0003E855 File Offset: 0x0003CA55
	private static bool CheckShapeRect(Vector2 vRectangleCheckPos, Rect shapeRect)
	{
		vRectangleCheckPos.x += shapeRect.width / 2f;
		vRectangleCheckPos.y += shapeRect.height / 2f;
		return shapeRect.Contains(vRectangleCheckPos);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0003E890 File Offset: 0x0003CA90
	public void UpdatePolygonRect()
	{
		if (this.shape == AdventureGameHotSpot.HotSpotShape.Polygon && this.polygon.Count >= 3)
		{
			Vector2 vector = this.polygon[0];
			float num = vector.x;
			float num2 = vector.x;
			float num3 = vector.y;
			float num4 = vector.y;
			int i = 0;
			int count = this.polygon.Count;
			while (i < count)
			{
				vector = this.polygon[i];
				num = Mathf.Min(num, vector.x);
				num2 = Mathf.Max(num2, vector.x);
				num3 = Mathf.Min(num3, vector.y);
				num4 = Mathf.Max(num4, vector.y);
				i++;
			}
			this.polygonRect.Set(num, num3, num2 - num, num4 - num3);
			return;
		}
		this.polygonRect.Set(0f, 0f, 0f, 0f);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0003E97A File Offset: 0x0003CB7A
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x0003E97C File Offset: 0x0003CB7C
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		this.UpdatePolygonRect();
	}

	// Token: 0x040009CF RID: 2511
	public int renderLayer;

	// Token: 0x040009D0 RID: 2512
	public string hoverText;

	// Token: 0x040009D1 RID: 2513
	[NonSerialized]
	public string hoverTextTag;

	// Token: 0x040009D2 RID: 2514
	public AdventureGameHotSpot.State defaultState = new AdventureGameHotSpot.State();

	// Token: 0x040009D3 RID: 2515
	public List<AdventureGameHotSpot.State> additionalStates = new List<AdventureGameHotSpot.State>();

	// Token: 0x040009D4 RID: 2516
	[HideInInspector]
	public AdventureGameHotSpot.HotSpotShape shape = AdventureGameHotSpot.HotSpotShape.Rectangle;

	// Token: 0x040009D5 RID: 2517
	[HideInInspector]
	public Rect shapeRect = new Rect(0f, 0f, 10f, 10f);

	// Token: 0x040009D6 RID: 2518
	[HideInInspector]
	public List<Rect> shapeRects = new List<Rect>();

	// Token: 0x040009D7 RID: 2519
	[HideInInspector]
	public List<Vector2> polygon = new List<Vector2>();

	// Token: 0x040009D8 RID: 2520
	private Rect polygonRect;

	// Token: 0x040009D9 RID: 2521
	[NonSerialized]
	public int m_nRuntimeInteger;

	// Token: 0x020002C1 RID: 705
	public enum HotSpotShape
	{
		// Token: 0x040023E1 RID: 9185
		None = -1,
		// Token: 0x040023E2 RID: 9186
		UseSprite,
		// Token: 0x040023E3 RID: 9187
		Rectangle = 2,
		// Token: 0x040023E4 RID: 9188
		Polygon,
		// Token: 0x040023E5 RID: 9189
		CustomLogic
	}

	// Token: 0x020002C2 RID: 706
	[Serializable]
	public class EVENT
	{
		// Token: 0x06001CA9 RID: 7337 RVA: 0x000E8A41 File Offset: 0x000E6C41
		public bool TryGetReference<ReferenceType>(out ReferenceType hReference) where ReferenceType : global::UnityEngine.Object
		{
			hReference = this.reference as ReferenceType;
			return hReference != null;
		}

		// Token: 0x040023E6 RID: 9190
		public AdventureGameHotSpot.EVENT.TYPE eventType;

		// Token: 0x040023E7 RID: 9191
		public bool booleanParam;

		// Token: 0x040023E8 RID: 9192
		public global::UnityEngine.Object reference;

		// Token: 0x02000501 RID: 1281
		public enum TYPE
		{
			// Token: 0x04002EDF RID: 11999
			Invalid,
			// Token: 0x04002EE0 RID: 12000
			EnableHotSpot,
			// Token: 0x04002EE1 RID: 12001
			DisableHotSpot,
			// Token: 0x04002EE2 RID: 12002
			GotoSubScene,
			// Token: 0x04002EE3 RID: 12003
			EnableCondition,
			// Token: 0x04002EE4 RID: 12004
			DisableCondition,
			// Token: 0x04002EE5 RID: 12005
			AddDollar,
			// Token: 0x04002EE6 RID: 12006
			ChangeCurrentScene,
			// Token: 0x04002EE7 RID: 12007
			LogicCallback,
			// Token: 0x04002EE8 RID: 12008
			AddMemory,
			// Token: 0x04002EE9 RID: 12009
			PlayTransition
		}
	}

	// Token: 0x020002C3 RID: 707
	[Serializable]
	public class AudioOverride
	{
		// Token: 0x040023E9 RID: 9193
		public AudioPreset onTriggerAudio;

		// Token: 0x040023EA RID: 9194
		public List<AdventureGameCondition> requiredConditions = new List<AdventureGameCondition>();

		// Token: 0x040023EB RID: 9195
		public List<AdventureGameCondition> blockingConditions = new List<AdventureGameCondition>();
	}

	// Token: 0x020002C4 RID: 708
	[Serializable]
	public class State
	{
		// Token: 0x06001CAC RID: 7340 RVA: 0x000E8A90 File Offset: 0x000E6C90
		public bool OverrideImages()
		{
			return (this.overrides & AdventureGameHotSpot.State.Overrides.Images) > AdventureGameHotSpot.State.Overrides.None;
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000E8A9D File Offset: 0x000E6C9D
		public bool OverrideTriggerAudio()
		{
			return (this.overrides & AdventureGameHotSpot.State.Overrides.TriggerAudio) > AdventureGameHotSpot.State.Overrides.None;
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000E8AAA File Offset: 0x000E6CAA
		public bool OverrideInspectTextAudio()
		{
			return (this.overrides & AdventureGameHotSpot.State.Overrides.InspectTextAudio) > AdventureGameHotSpot.State.Overrides.None;
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000E8AB7 File Offset: 0x000E6CB7
		public bool OverrideInspectEffect()
		{
			return (this.overrides & AdventureGameHotSpot.State.Overrides.InspectEffect) > AdventureGameHotSpot.State.Overrides.None;
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000E8AC4 File Offset: 0x000E6CC4
		public bool HasInspectText()
		{
			return !string.IsNullOrEmpty(this.inspectText);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x000E8AD4 File Offset: 0x000E6CD4
		public string GetInspectText(int nIndex)
		{
			if (nIndex == -1)
			{
				return LevelLocalizationTools.SelectString(this.inspectText, this.inspectTextTag);
			}
			return LevelLocalizationTools.SelectString(this.followingInspectText[nIndex], this.followingInspectTextTags[nIndex]);
		}

		// Token: 0x040023EC RID: 9196
		public string name;

		// Token: 0x040023ED RID: 9197
		public AdventureGameHotSpot.State.Overrides overrides;

		// Token: 0x040023EE RID: 9198
		public List<AdventureGameCondition> requiredConditions = new List<AdventureGameCondition>();

		// Token: 0x040023EF RID: 9199
		public List<AdventureGameCondition> blockingConditions = new List<AdventureGameCondition>();

		// Token: 0x040023F0 RID: 9200
		public List<Texture2D> images = new List<Texture2D>();

		// Token: 0x040023F1 RID: 9201
		public AudioPreset onTriggerAudio;

		// Token: 0x040023F2 RID: 9202
		public List<AdventureGameHotSpot.AudioOverride> onTriggerAudioOverrides = new List<AdventureGameHotSpot.AudioOverride>();

		// Token: 0x040023F3 RID: 9203
		public AudioPreset inspectTextAudio;

		// Token: 0x040023F4 RID: 9204
		public SGGameEffect3D inspectEffect;

		// Token: 0x040023F5 RID: 9205
		[Min(0f)]
		public float inspectTextDelay;

		// Token: 0x040023F6 RID: 9206
		[TextArea(4, 4)]
		public string inspectText;

		// Token: 0x040023F7 RID: 9207
		[NonSerialized]
		public string inspectTextTag;

		// Token: 0x040023F8 RID: 9208
		[TextArea(4, 4)]
		public List<string> followingInspectText = new List<string>();

		// Token: 0x040023F9 RID: 9209
		[NonSerialized]
		public string[] followingInspectTextTags;

		// Token: 0x040023FA RID: 9210
		public List<AdventureGameHotSpot.EVENT> inspectTextEvents = new List<AdventureGameHotSpot.EVENT>();

		// Token: 0x040023FB RID: 9211
		public List<AdventureGameHotSpot.EVENT> events = new List<AdventureGameHotSpot.EVENT>();

		// Token: 0x02000502 RID: 1282
		[Flags]
		public enum Overrides
		{
			// Token: 0x04002EEB RID: 12011
			None = 0,
			// Token: 0x04002EEC RID: 12012
			Images = 1,
			// Token: 0x04002EED RID: 12013
			TriggerAudio = 2,
			// Token: 0x04002EEE RID: 12014
			InspectTextAudio = 4,
			// Token: 0x04002EEF RID: 12015
			InspectEffect = 8
		}
	}
}

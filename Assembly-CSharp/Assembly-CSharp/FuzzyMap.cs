using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200017D RID: 381
public class FuzzyMap : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x06001312 RID: 4882 RVA: 0x000A195C File Offset: 0x0009FB5C
	public void InitMeshes()
	{
		int i = 0;
		int count = this.rooms.Count;
		while (i < count)
		{
			this.rooms[i].InitRuntimeMesh();
			i++;
		}
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x000A1994 File Offset: 0x0009FB94
	public void InitRuntimeTags()
	{
		string text = LevelLocalizationTools.CreateGeneratedTagBase("MAP_" + LevelLocalizationTools.SanitizeStringForTagUsage(this.localizationTag));
		if (LevelLocalizationTools.NeedsLocalization(this.mapName))
		{
			this.mapNameTag = string.Format("{0}_MAPNAME", text);
		}
		if (LevelLocalizationTools.NeedsLocalization(this.mapDescription))
		{
			this.mapDescriptionTag = string.Format("{0}_MAPDESC", text);
		}
		if (LevelLocalizationTools.NeedsLocalization(this.contemplateDisplayName))
		{
			this.contemplateDisplayNameTag = string.Format("{0}_CONTEMPLATE_NAME", text);
		}
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x000A1A18 File Offset: 0x0009FC18
	public bool HasRoom(string sGuid)
	{
		int i = 0;
		int count = this.rooms.Count;
		while (i < count)
		{
			if (this.rooms[i].guid == sGuid)
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x000A1A5C File Offset: 0x0009FC5C
	public bool GetRoomFromGuid(string sGuid, out FuzzyMap.Room hRoom)
	{
		hRoom = null;
		int i = 0;
		int count = this.rooms.Count;
		while (i < count)
		{
			if (this.rooms[i].guid == sGuid)
			{
				hRoom = this.rooms[i];
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x000A1AAE File Offset: 0x0009FCAE
	public string GetMapDescription()
	{
		return LevelLocalizationTools.SelectString(this.mapDescription, this.mapDescriptionTag);
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x000A1AC1 File Offset: 0x0009FCC1
	public string GetMapName()
	{
		return LevelLocalizationTools.SelectString(this.mapName, this.mapNameTag);
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x000A1AD4 File Offset: 0x0009FCD4
	public string GetContemplateDisplayName()
	{
		if (!string.IsNullOrEmpty(this.contemplateDisplayName))
		{
			return LevelLocalizationTools.SelectString(this.contemplateDisplayName, this.contemplateDisplayNameTag);
		}
		return this.GetMapName();
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x000A1AFC File Offset: 0x0009FCFC
	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		int i = 0;
		int count = this.rooms.Count;
		while (i < count)
		{
			if (string.IsNullOrEmpty(this.rooms[i].guid))
			{
				this.rooms[i].guid = SGHelpers.GenerateShortGUIDString();
			}
			i++;
		}
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x000A1B50 File Offset: 0x0009FD50
	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		this.InitRuntimeTags();
		int i = 0;
		int count = this.rooms.Count;
		while (i < count)
		{
			this.rooms[i].RecalculateRect();
			i++;
		}
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x000A1B8C File Offset: 0x0009FD8C
	public static Vector2 WorldToTexture(Vector2 vWorld)
	{
		vWorld.x += 960f;
		vWorld.y += 540f;
		vWorld.y = 1080f - vWorld.y;
		return vWorld;
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x000A1BC4 File Offset: 0x0009FDC4
	public static Vector2 WorldToTexture(float fWorldX, float fWorldY)
	{
		Vector2 vector;
		vector.x = fWorldX + 960f;
		vector.y = fWorldY + 540f;
		vector.y = 1080f - vector.y;
		return vector;
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x000A1C01 File Offset: 0x0009FE01
	public static Vector2 TextureToWorld(Vector2 vTexture)
	{
		vTexture.x -= 960f;
		vTexture.y = 1080f - vTexture.y;
		vTexture.y -= 540f;
		return vTexture;
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x000A1C38 File Offset: 0x0009FE38
	public static Vector2 TextureToWorld(float fTextureX, float fTextureY)
	{
		Vector2 vector;
		vector.x = fTextureX - 960f;
		vector.y = 1080f - fTextureY;
		vector.y -= 540f;
		return vector;
	}

	// Token: 0x0400171E RID: 5918
	public string localizationTag;

	// Token: 0x0400171F RID: 5919
	[TextArea(4, 4)]
	public string mapName;

	// Token: 0x04001720 RID: 5920
	[NonSerialized]
	public string mapNameTag;

	// Token: 0x04001721 RID: 5921
	[TextArea(4, 4)]
	public string mapDescription;

	// Token: 0x04001722 RID: 5922
	[NonSerialized]
	public string mapDescriptionTag;

	// Token: 0x04001723 RID: 5923
	public string contemplateDisplayName;

	// Token: 0x04001724 RID: 5924
	[NonSerialized]
	public string contemplateDisplayNameTag;

	// Token: 0x04001725 RID: 5925
	public Texture2D mapTexture;

	// Token: 0x04001726 RID: 5926
	public Vector2Int renderOffset;

	// Token: 0x04001727 RID: 5927
	public List<FuzzyMap.Room> rooms = new List<FuzzyMap.Room>();

	// Token: 0x04001728 RID: 5928
	public List<FuzzyMap.MapIcon> icons = new List<FuzzyMap.MapIcon>();

	// Token: 0x0200042A RID: 1066
	[Serializable]
	public struct MapRoomReference
	{
		// Token: 0x06001F84 RID: 8068 RVA: 0x000F4CC0 File Offset: 0x000F2EC0
		public bool IsValid()
		{
			FuzzyMap fuzzyMap;
			return !(this.mapPrefab == null) && this.mapPrefab.TryGetComponent<FuzzyMap>(out fuzzyMap) && fuzzyMap.HasRoom(this.roomGuid);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000F4CFC File Offset: 0x000F2EFC
		public bool GetRoomInstance(out FuzzyMap.Room hRoomOut)
		{
			hRoomOut = null;
			FuzzyMap fuzzyMap;
			return !(this.mapPrefab == null) && this.mapPrefab.TryGetComponent<FuzzyMap>(out fuzzyMap) && fuzzyMap.GetRoomFromGuid(this.roomGuid, out hRoomOut);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x000F4D3A File Offset: 0x000F2F3A
		public bool GetMapAndRoomInstance(out FuzzyMap hMap, out FuzzyMap.Room hRoomOut)
		{
			hRoomOut = null;
			hMap = null;
			return !(this.mapPrefab == null) && this.mapPrefab.TryGetComponent<FuzzyMap>(out hMap) && hMap.GetRoomFromGuid(this.roomGuid, out hRoomOut);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000F4D70 File Offset: 0x000F2F70
		public bool GetLogicLookupInfo(out GameObject hPrefab, out string sGuid)
		{
			hPrefab = null;
			sGuid = string.Empty;
			if (!this.IsValid())
			{
				return false;
			}
			hPrefab = this.mapPrefab;
			sGuid = this.roomGuid;
			return true;
		}

		// Token: 0x04002A61 RID: 10849
		public GameObject mapPrefab;

		// Token: 0x04002A62 RID: 10850
		public string roomGuid;
	}

	// Token: 0x0200042B RID: 1067
	[Serializable]
	public class Room
	{
		// Token: 0x06001F88 RID: 8072 RVA: 0x000F4D98 File Offset: 0x000F2F98
		public void RecalculateMesh(PolygonCollider2D hTempCollider)
		{
			hTempCollider.points = this.polygon.ToArray();
			Mesh mesh = hTempCollider.CreateMesh(false, false);
			this.meshVertices = mesh.vertices;
			this.meshIndices = mesh.GetIndices(0);
			this.meshUVs = new Vector2[this.meshVertices.Length];
			Array.Reverse<int>(this.meshIndices);
			int i = 0;
			int num = this.meshVertices.Length;
			while (i < num)
			{
				Vector3 vector = this.meshVertices[i];
				this.meshVertices[i] = FuzzyMap.TextureToWorld(vector);
				this.meshUVs[i] = new Vector2(vector.x / 1920f, vector.y / 1080f);
				i++;
			}
			this.InitRuntimeMesh();
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000F4E64 File Offset: 0x000F3064
		public void InitRuntimeMesh()
		{
			this.runtimeMesh = new Mesh();
			this.runtimeMesh.vertices = this.meshVertices;
			this.runtimeMesh.uv = this.meshUVs;
			this.runtimeMesh.SetIndices(this.meshIndices, MeshTopology.Triangles, 0);
			this.runtimeMesh.UploadMeshData(false);
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000F4EBD File Offset: 0x000F30BD
		public Mesh GetMesh()
		{
			if (!this.showUnvisitedOnMap)
			{
				return null;
			}
			if (this.runtimeMesh == null)
			{
				this.InitRuntimeMesh();
			}
			return this.runtimeMesh;
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000F4EE4 File Offset: 0x000F30E4
		public Room()
		{
			this.polygon.Add(new Vector2(this.cursorStartPoint.x - 100f, this.cursorStartPoint.y + 100f));
			this.polygon.Add(new Vector2(this.cursorStartPoint.x + 100f, this.cursorStartPoint.y + 100f));
			this.polygon.Add(new Vector2(this.cursorStartPoint.x + 100f, this.cursorStartPoint.y - 100f));
			this.polygon.Add(new Vector2(this.cursorStartPoint.x - 100f, this.cursorStartPoint.y - 100f));
			this.RecalculateRect();
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x000F5014 File Offset: 0x000F3214
		public void RecalculateRect()
		{
			if (this.polygon.Count >= 3)
			{
				Vector2 vector = this.polygon[0];
				float num = vector.x;
				float num2 = vector.x;
				float num3 = vector.y;
				float num4 = vector.y;
				int i = 1;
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

		// Token: 0x06001F8D RID: 8077 RVA: 0x000F50F4 File Offset: 0x000F32F4
		public bool CheckIntersection(Vector2 vPosition)
		{
			if (this.polygon.Count < 3 || !this.polygonRect.Contains(vPosition))
			{
				return false;
			}
			Vector2 vector = vPosition - Vector2.left * this.polygonRect.width * 2f;
			int num = 0;
			int i = 0;
			int count = this.polygon.Count;
			while (i < count)
			{
				if (SGLineTools.LineSegmentIntersection(vector, vPosition, this.polygon[i], this.polygon[(i + 1) % count]))
				{
					num++;
				}
				i++;
			}
			return num % 2 == 1;
		}

		// Token: 0x04002A63 RID: 10851
		public string name;

		// Token: 0x04002A64 RID: 10852
		public string uiMapNameTag;

		// Token: 0x04002A65 RID: 10853
		[SGReadOnly]
		public string guid;

		// Token: 0x04002A66 RID: 10854
		public Vector2 cursorStartPoint = new Vector2(960f, 540f);

		// Token: 0x04002A67 RID: 10855
		public List<Vector2> polygon = new List<Vector2>(4);

		// Token: 0x04002A68 RID: 10856
		public bool showUnvisitedOnMap = true;

		// Token: 0x04002A69 RID: 10857
		private Mesh runtimeMesh;

		// Token: 0x04002A6A RID: 10858
		private Rect polygonRect;

		// Token: 0x04002A6B RID: 10859
		[HideInInspector]
		public Vector3[] meshVertices = new Vector3[0];

		// Token: 0x04002A6C RID: 10860
		[HideInInspector]
		public Vector2[] meshUVs = new Vector2[0];

		// Token: 0x04002A6D RID: 10861
		[HideInInspector]
		public int[] meshIndices = new int[0];

		// Token: 0x04002A6E RID: 10862
		[NonSerialized]
		public float m_fHighlightTimer;
	}

	// Token: 0x0200042C RID: 1068
	[Serializable]
	public class MapIcon
	{
		// Token: 0x06001F8E RID: 8078 RVA: 0x000F518E File Offset: 0x000F338E
		public MapIcon()
		{
			this.position.x = 960f;
			this.position.y = 540f;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x000F51C1 File Offset: 0x000F33C1
		public bool IsValid()
		{
			return this.sprite.IsValid();
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000F51D0 File Offset: 0x000F33D0
		public Matrix4x4 GetWorldTransform()
		{
			float num;
			float num2;
			this.sprite.GetSize(out num, out num2);
			return Matrix4x4.TRS(this.GetWorldPos(), Quaternion.identity, new Vector3(num, num2, 1f));
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000F5208 File Offset: 0x000F3408
		public Vector3 GetWorldPos()
		{
			return FuzzyMap.TextureToWorld(this.position);
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000F521C File Offset: 0x000F341C
		public Rect GetTextureRect()
		{
			float num;
			float num2;
			this.sprite.GetSize(out num, out num2);
			return new Rect(this.position.x, this.position.y, num, num2);
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x000F5258 File Offset: 0x000F3458
		public bool CheckIntersection(Vector2 vPosition)
		{
			if (vPosition.x < this.position.x || vPosition.y < this.position.y)
			{
				return false;
			}
			float num;
			float num2;
			this.sprite.GetSize(out num, out num2);
			return vPosition.x < this.position.x + num && vPosition.y < this.position.y + num2;
		}

		// Token: 0x04002A6F RID: 10863
		public string name;

		// Token: 0x04002A70 RID: 10864
		[FormerlySerializedAs("blockingFlag")]
		public string flag;

		// Token: 0x04002A71 RID: 10865
		public FuzzyMap.MapIcon.FlagMode flagMode;

		// Token: 0x04002A72 RID: 10866
		public SGSprite sprite = new SGSprite();

		// Token: 0x04002A73 RID: 10867
		public Vector2 position;

		// Token: 0x0200052F RID: 1327
		public enum FlagMode
		{
			// Token: 0x04002FF2 RID: 12274
			Blocking,
			// Token: 0x04002FF3 RID: 12275
			Required
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Token: 0x02000177 RID: 375
public class SaveGameObjectLookup : MonoBehaviour
{
	// Token: 0x060012BB RID: 4795 RVA: 0x0009F6DC File Offset: 0x0009D8DC
	public bool FindAssetGUID(global::UnityEngine.Object hObject, out string sGUID)
	{
		int i = 0;
		int count = this.m_hAssetEntries.Count;
		while (i < count)
		{
			if (this.m_hAssetEntries[i].m_hObject == hObject)
			{
				sGUID = this.m_hAssetEntries[i].m_lookupID.m_sPath;
				return true;
			}
			i++;
		}
		sGUID = string.Empty;
		return false;
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x0009F73C File Offset: 0x0009D93C
	public static int GetChildDuplicateIndex(Transform hTransform)
	{
		string name = hTransform.name;
		int num = 0;
		Transform parent = hTransform.parent;
		if (parent != null)
		{
			int i = 0;
			int childCount = parent.childCount;
			while (i < childCount)
			{
				Transform child = parent.GetChild(i);
				if (child == hTransform)
				{
					break;
				}
				if (child.name == name)
				{
					num++;
				}
				i++;
			}
		}
		else
		{
			hTransform.gameObject.scene.GetRootGameObjects(SaveGameObjectLookup.l_hTempList);
			int j = 0;
			int count = SaveGameObjectLookup.l_hTempList.Count;
			while (j < count)
			{
				Transform transform = SaveGameObjectLookup.l_hTempList[j].transform;
				if (transform == hTransform)
				{
					break;
				}
				if (transform.name == name)
				{
					num++;
				}
				j++;
			}
			SaveGameObjectLookup.l_hTempList.Clear();
		}
		return num;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0009F814 File Offset: 0x0009DA14
	public static string MakePath(GameObject hGameObject)
	{
		if (SaveGameObjectLookup.l_hSharedStringBuilder == null)
		{
			SaveGameObjectLookup.l_hSharedStringBuilder = new StringBuilder(64);
		}
		SaveGameObjectLookup.l_hSharedStringBuilder.Length = 0;
		Transform transform = hGameObject.transform;
		string name = transform.name;
		int num = SaveGameObjectLookup.GetChildDuplicateIndex(transform);
		if (num != 0)
		{
			SaveGameObjectLookup.l_hSharedStringBuilder.AppendFormat("{0}:{1}", name, num);
		}
		else
		{
			SaveGameObjectLookup.l_hSharedStringBuilder.Append(name);
		}
		while ((transform = transform.parent) != null)
		{
			num = SaveGameObjectLookup.GetChildDuplicateIndex(transform);
			if (num == 0)
			{
				SaveGameObjectLookup.l_hSharedStringBuilder.Insert(0, string.Format("{0}/", transform.name));
			}
			else
			{
				SaveGameObjectLookup.l_hSharedStringBuilder.Insert(0, string.Format("{0}:{1}/", transform.name, num));
			}
		}
		SaveGameObjectLookup.l_hSharedStringBuilder.Insert(0, "path:/");
		return SaveGameObjectLookup.l_hSharedStringBuilder.ToString();
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x0009F8F4 File Offset: 0x0009DAF4
	public Transform GetDynamicInteractsParent()
	{
		Transform transform = base.transform;
		Transform transform2 = transform.Find("dynamic_interacts");
		if (transform2 == null)
		{
			transform2 = new GameObject("dynamic_interacts").transform;
			transform2.SetParent(transform, false);
		}
		return transform2;
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x0009F936 File Offset: 0x0009DB36
	public GameObject GetContemplateInstance()
	{
		return this.m_hContemplateInstance;
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0009F93E File Offset: 0x0009DB3E
	public void CreateContemplateInstanceFromPrefab(GameObject hPrefab)
	{
		this.m_hContemplateInstance = global::UnityEngine.Object.Instantiate<GameObject>(hPrefab);
		this.m_hContemplateInstance.transform.SetParent(base.transform, false);
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x0009F964 File Offset: 0x0009DB64
	public Transform GetDynamicInteractReferencesParent()
	{
		Transform transform = base.transform;
		Transform transform2 = transform.Find("dynamic_interact_references");
		if (transform2 == null)
		{
			transform2 = new GameObject("dynamic_interact_references").transform;
			transform2.SetParent(transform, false);
		}
		return transform2;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0009F9A6 File Offset: 0x0009DBA6
	public uint GetSaveID()
	{
		return this.saveID;
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0009F9B0 File Offset: 0x0009DBB0
	public int GetRoomParentID(RoomParent hRoomParent)
	{
		int i = 0;
		int count = this.m_hRoomParentLookup.Count;
		while (i < count)
		{
			if (this.m_hRoomParentLookup[i].m_hRoomParent == hRoomParent)
			{
				return this.m_hRoomParentLookup[i].m_nID;
			}
			i++;
		}
		return 0;
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x0009FA01 File Offset: 0x0009DC01
	public List<InventoryItem> GetExistingItems()
	{
		return this.m_hExistingItems;
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0009FA0C File Offset: 0x0009DC0C
	public void Awake()
	{
		int i = 0;
		int count = this.m_hExistingItems.Count;
		while (i < count)
		{
			InventoryItem inventoryItem = this.m_hExistingItems[i];
			if (inventoryItem != null)
			{
				inventoryItem.GetLocalizationTags();
			}
			i++;
		}
		int j = 0;
		int count2 = this.m_hSceneEntries.Count;
		while (j < count2)
		{
			SaveGameObjectLookup.Entry entry = this.m_hSceneEntries[j];
			if (entry.m_hTransform != null && !string.IsNullOrEmpty(entry.m_lookupID.m_sPath))
			{
				this.m_hLookupGUIDToTransform.Add(entry.m_lookupID.m_sPath, entry.m_hTransform);
				this.m_hTransformToLookupGUID.Add(entry.m_hTransform, entry.m_lookupID.m_sPath);
			}
			j++;
		}
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0009FAD4 File Offset: 0x0009DCD4
	private static void DeconstructPath(string sPath, int nStartIndex, out string sChildName, out int nDuplicateIndex, out int nNextChildIndex)
	{
		nDuplicateIndex = 0;
		int num = sPath.IndexOf('/', nStartIndex);
		int num2 = sPath.IndexOf(':', nStartIndex);
		if (num != -1 && num2 > num)
		{
			num2 = -1;
		}
		if (num == -1)
		{
			nNextChildIndex = -1;
		}
		else
		{
			nNextChildIndex = num + 1;
		}
		int num3 = ((num2 != -1) ? num2 : num);
		if (num3 == -1)
		{
			sChildName = sPath.Substring(nStartIndex);
		}
		else
		{
			sChildName = sPath.Substring(nStartIndex, num3 - nStartIndex);
		}
		if (num2 != -1)
		{
			int num4 = num2 + 1;
			string text = string.Empty;
			if (num == -1)
			{
				text = sPath.Substring(num4);
			}
			else
			{
				text = sPath.Substring(num4, num - num4);
			}
			if (!int.TryParse(text, out nDuplicateIndex))
			{
				nDuplicateIndex = 0;
			}
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0009FB70 File Offset: 0x0009DD70
	private static Transform Find(List<GameObject> hGameObjectRoots, string sPath, int nStartIndex, out int nNextChildStart)
	{
		int num = 0;
		nNextChildStart = -1;
		int num2 = -1;
		string text;
		SaveGameObjectLookup.DeconstructPath(sPath, nStartIndex, out text, out num, out num2);
		int num3 = 0;
		int i = 0;
		int count = hGameObjectRoots.Count;
		while (i < count)
		{
			Transform transform = hGameObjectRoots[i].transform;
			if (transform.name == text)
			{
				if (num3 == num)
				{
					nNextChildStart = num2;
					return transform;
				}
				num3++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0009FBDC File Offset: 0x0009DDDC
	private static Transform Find(Transform hRoot, string sPath, int nStartIndex, out int nNextChildStart)
	{
		int num = 0;
		nNextChildStart = -1;
		int num2 = -1;
		string text;
		SaveGameObjectLookup.DeconstructPath(sPath, nStartIndex, out text, out num, out num2);
		int num3 = 0;
		int i = 0;
		int childCount = hRoot.childCount;
		while (i < childCount)
		{
			Transform child = hRoot.GetChild(i);
			if (child.name == text)
			{
				if (num3 == num)
				{
					nNextChildStart = num2;
					return child;
				}
				num3++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x0009FC40 File Offset: 0x0009DE40
	private GameObject FindGameObjectByPath(string sPath)
	{
		if (sPath.Length <= 1)
		{
			return null;
		}
		GameObject gameObject = null;
		sPath.IndexOf('/', 1);
		base.gameObject.scene.GetRootGameObjects(SaveGameObjectLookup.l_hRootObjectsCache);
		int num = -1;
		Transform transform = SaveGameObjectLookup.Find(SaveGameObjectLookup.l_hRootObjectsCache, sPath, 1, out num);
		while (transform != null && num != -1)
		{
			transform = SaveGameObjectLookup.Find(transform, sPath, num, out num);
		}
		if (transform != null && num == -1)
		{
			gameObject = transform.gameObject;
		}
		SaveGameObjectLookup.l_hRootObjectsCache.Clear();
		return gameObject;
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x0009FCC8 File Offset: 0x0009DEC8
	private global::UnityEngine.Object FindAsset(SaveGameObjectLookup.LookupID nLookupID)
	{
		int i = 0;
		int count = this.m_hAssetEntries.Count;
		while (i < count)
		{
			if (this.m_hAssetEntries[i].m_lookupID.m_sPath == nLookupID.m_sPath)
			{
				return this.m_hAssetEntries[i].m_hObject;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x0009FD24 File Offset: 0x0009DF24
	private GameObject FindGameObject(SaveGameObjectLookup.LookupID nLookupID)
	{
		if (nLookupID.m_nGUID == 0L && nLookupID.m_sPath.StartsWith("path:"))
		{
			return this.FindGameObjectByPath(nLookupID.m_sPath.Substring(5));
		}
		if (nLookupID.m_nGUID == 0L)
		{
			Transform transform;
			if (Application.isPlaying && this.m_hLookupGUIDToTransform.TryGetValue(nLookupID.m_sPath, out transform))
			{
				return transform.gameObject;
			}
			int i = 0;
			int count = this.m_hSceneEntries.Count;
			while (i < count)
			{
				if (this.m_hSceneEntries[i].CompareLookupID(nLookupID.m_sPath))
				{
					return this.m_hSceneEntries[i].m_hTransform.gameObject;
				}
				i++;
			}
		}
		else
		{
			int j = 0;
			int count2 = this.m_hSceneEntries.Count;
			while (j < count2)
			{
				if (this.m_hSceneEntries[j].CompareLookupID(nLookupID.m_nGUID))
				{
					return this.m_hSceneEntries[j].m_hTransform.gameObject;
				}
				j++;
			}
		}
		return null;
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0009FE2C File Offset: 0x0009E02C
	private SaveGameObjectLookup.LookupID FindGUID_Asset(global::UnityEngine.Object hObject)
	{
		int i = 0;
		int count = this.m_hAssetEntries.Count;
		while (i < count)
		{
			if (this.m_hAssetEntries[i].m_hObject == hObject)
			{
				return this.m_hAssetEntries[i].m_lookupID;
			}
			i++;
		}
		return default(SaveGameObjectLookup.LookupID);
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0009FE80 File Offset: 0x0009E080
	private SaveGameObjectLookup.LookupID FindGUID_Transform(Transform hTransform)
	{
		string text;
		if (Application.isPlaying && this.m_hTransformToLookupGUID.TryGetValue(hTransform, out text))
		{
			return new SaveGameObjectLookup.LookupID(text);
		}
		int i = 0;
		int count = this.m_hSceneEntries.Count;
		while (i < count)
		{
			if (this.m_hSceneEntries[i].m_hTransform == hTransform)
			{
				return this.m_hSceneEntries[i].m_lookupID;
			}
			i++;
		}
		return default(SaveGameObjectLookup.LookupID);
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x0009FEF4 File Offset: 0x0009E0F4
	public void WriteReferece_Assets<AssetType>(BinaryWriter hBinaryWriter, List<AssetType> hAssetList) where AssetType : global::UnityEngine.Object
	{
		int count = hAssetList.Count;
		hBinaryWriter.Write(count);
		for (int i = 0; i < count; i++)
		{
			this.WriteReference_Asset(hBinaryWriter, hAssetList[i]);
		}
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0009FF30 File Offset: 0x0009E130
	public void WriteReference_Asset(BinaryWriter hBinaryWriter, global::UnityEngine.Object hAsset)
	{
		SaveGameObjectLookup.LookupID lookupID = this.FindGUID_Asset(hAsset);
		hBinaryWriter.Write(lookupID.m_nGUID);
		hBinaryWriter.Write((lookupID.m_sPath == null) ? string.Empty : lookupID.m_sPath);
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x0009FF6C File Offset: 0x0009E16C
	public void WriteReference(BinaryWriter hBinaryWriter, GameObject hGameObject)
	{
		this.WriteReference(hBinaryWriter, (hGameObject != null) ? hGameObject.transform : null);
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x0009FF88 File Offset: 0x0009E188
	public void WriteReference(BinaryWriter hBinaryWriter, Transform hTransform)
	{
		SaveGameObjectLookup.LookupID lookupID = default(SaveGameObjectLookup.LookupID);
		if (hTransform != null)
		{
			GameObject gameObject = hTransform.gameObject;
			lookupID = this.FindGUID_Transform(gameObject.transform);
			if (lookupID.IsNull())
			{
				lookupID.m_sPath = SaveGameObjectLookup.MakePath(gameObject);
			}
		}
		hBinaryWriter.Write(lookupID.m_nGUID);
		hBinaryWriter.Write((lookupID.m_sPath == null) ? string.Empty : lookupID.m_sPath);
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0009FFF8 File Offset: 0x0009E1F8
	public void ReadReference_Assets<ReferencedAssetType>(BinaryReader hBinaryReader, List<ReferencedAssetType> hAssets) where ReferencedAssetType : global::UnityEngine.Object
	{
		int num = hBinaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			ReferencedAssetType referencedAssetType = this.ReadReference_Asset<ReferencedAssetType>(hBinaryReader);
			if (referencedAssetType != null)
			{
				hAssets.Add(referencedAssetType);
			}
		}
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x000A0038 File Offset: 0x0009E238
	public ReferencedAssetType ReadReference_Asset<ReferencedAssetType>(BinaryReader hBinaryReader) where ReferencedAssetType : global::UnityEngine.Object
	{
		SaveGameObjectLookup.LookupID lookupID = default(SaveGameObjectLookup.LookupID);
		lookupID.m_nGUID = hBinaryReader.ReadInt64();
		lookupID.m_sPath = hBinaryReader.ReadString();
		if (lookupID.IsNull())
		{
			return default(ReferencedAssetType);
		}
		return this.FindAsset(lookupID) as ReferencedAssetType;
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x000A008C File Offset: 0x0009E28C
	public Transform ReadReferenceTransform(BinaryReader hBinaryReader)
	{
		GameObject gameObject = this.ReadReference(hBinaryReader);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.transform;
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x000A00B4 File Offset: 0x0009E2B4
	public GameObject ReadReference(BinaryReader hBinaryReader)
	{
		SaveGameObjectLookup.LookupID lookupID = default(SaveGameObjectLookup.LookupID);
		lookupID.m_nGUID = hBinaryReader.ReadInt64();
		lookupID.m_sPath = hBinaryReader.ReadString();
		if (lookupID.IsNull())
		{
			return null;
		}
		return this.FindGameObject(lookupID);
	}

	// Token: 0x04001681 RID: 5761
	private static List<GameObject> l_hTempList = new List<GameObject>(32);

	// Token: 0x04001682 RID: 5762
	private static StringBuilder l_hSharedStringBuilder = new StringBuilder(64);

	// Token: 0x04001683 RID: 5763
	[HideInInspector]
	public uint saveID;

	// Token: 0x04001684 RID: 5764
	[Header("Updated on play/save")]
	[SerializeField]
	private List<SaveGameObjectLookup.Entry> m_hSceneEntries = new List<SaveGameObjectLookup.Entry>();

	// Token: 0x04001685 RID: 5765
	[SerializeField]
	private List<SaveGameObjectLookup.GenericEntry> m_hAssetEntries = new List<SaveGameObjectLookup.GenericEntry>();

	// Token: 0x04001686 RID: 5766
	[SerializeField]
	private List<InventoryItem> m_hExistingItems = new List<InventoryItem>();

	// Token: 0x04001687 RID: 5767
	[SerializeField]
	private List<NotebookEntry> m_hExistingNotes = new List<NotebookEntry>();

	// Token: 0x04001688 RID: 5768
	[SerializeField]
	private int m_nRoomParentID = 1500;

	// Token: 0x04001689 RID: 5769
	[SerializeField]
	private List<SaveGameObjectLookup.RoomParentLookup> m_hRoomParentLookup = new List<SaveGameObjectLookup.RoomParentLookup>();

	// Token: 0x0400168A RID: 5770
	[Header("Manual")]
	public GameObject itemFailIteract;

	// Token: 0x0400168B RID: 5771
	[Header("Updated during build")]
	[SerializeField]
	private GameObject m_hContemplateInstance;

	// Token: 0x0400168C RID: 5772
	public string[] m_hNumDollarsInLocation = new string[0];

	// Token: 0x0400168D RID: 5773
	private Dictionary<string, Transform> m_hLookupGUIDToTransform = new Dictionary<string, Transform>();

	// Token: 0x0400168E RID: 5774
	private Dictionary<Transform, string> m_hTransformToLookupGUID = new Dictionary<Transform, string>();

	// Token: 0x0400168F RID: 5775
	private static List<GameObject> l_hRootObjectsCache = new List<GameObject>(16);

	// Token: 0x0200041B RID: 1051
	[Serializable]
	private struct LookupID
	{
		// Token: 0x06001F39 RID: 7993 RVA: 0x000F2F8C File Offset: 0x000F118C
		public LookupID(long nGUID)
		{
			this.m_nGUID = nGUID;
			this.m_sPath = string.Empty;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x000F2FA0 File Offset: 0x000F11A0
		public LookupID(string sPath)
		{
			this.m_sPath = sPath;
			this.m_nGUID = 0L;
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x000F2FB1 File Offset: 0x000F11B1
		public bool IsNull()
		{
			return this.m_nGUID == 0L && string.IsNullOrEmpty(this.m_sPath);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000F2FC8 File Offset: 0x000F11C8
		public override string ToString()
		{
			if (this.IsNull())
			{
				return "NULL";
			}
			if (this.m_nGUID != 0L)
			{
				return this.m_nGUID.ToString();
			}
			return this.m_sPath;
		}

		// Token: 0x04002A14 RID: 10772
		public long m_nGUID;

		// Token: 0x04002A15 RID: 10773
		public string m_sPath;
	}

	// Token: 0x0200041C RID: 1052
	[Serializable]
	private struct Entry
	{
		// Token: 0x06001F3D RID: 7997 RVA: 0x000F2FF2 File Offset: 0x000F11F2
		public Entry(Transform hTransform, SaveGameObjectLookup.LookupID lookupID)
		{
			this.m_lookupID = lookupID;
			this.m_hTransform = hTransform;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x000F3002 File Offset: 0x000F1202
		public bool CompareLookupID(string sPath)
		{
			return this.m_lookupID.m_sPath == sPath;
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x000F3015 File Offset: 0x000F1215
		public bool CompareLookupID(long nGUID)
		{
			return this.m_lookupID.m_nGUID == nGUID;
		}

		// Token: 0x04002A16 RID: 10774
		public SaveGameObjectLookup.LookupID m_lookupID;

		// Token: 0x04002A17 RID: 10775
		public Transform m_hTransform;
	}

	// Token: 0x0200041D RID: 1053
	[Serializable]
	private struct GenericEntry
	{
		// Token: 0x06001F40 RID: 8000 RVA: 0x000F3025 File Offset: 0x000F1225
		public GenericEntry(global::UnityEngine.Object hObject, SaveGameObjectLookup.LookupID lookupID)
		{
			this.m_lookupID = lookupID;
			this.m_hObject = hObject;
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000F3035 File Offset: 0x000F1235
		public bool CompareLookupID(string sPath)
		{
			return this.m_lookupID.m_sPath == sPath;
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000F3048 File Offset: 0x000F1248
		public bool CompareLookupID(long nGUID)
		{
			return this.m_lookupID.m_nGUID == nGUID;
		}

		// Token: 0x04002A18 RID: 10776
		public SaveGameObjectLookup.LookupID m_lookupID;

		// Token: 0x04002A19 RID: 10777
		public global::UnityEngine.Object m_hObject;
	}

	// Token: 0x0200041E RID: 1054
	[Serializable]
	private class RoomParentLookup
	{
		// Token: 0x06001F43 RID: 8003 RVA: 0x000F3058 File Offset: 0x000F1258
		public RoomParentLookup(int nID, RoomParent hRoomParent)
		{
			this.m_nID = nID;
			this.m_hRoomParent = hRoomParent;
		}

		// Token: 0x04002A1A RID: 10778
		public RoomParent m_hRoomParent;

		// Token: 0x04002A1B RID: 10779
		public int m_nID;
	}
}

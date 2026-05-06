using System;
using System.IO;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x020000AA RID: 170
	public class GraphSerializationContext
	{
		// Token: 0x06000790 RID: 1936 RVA: 0x000328C3 File Offset: 0x00030AC3
		public GraphSerializationContext(BinaryReader reader, GraphNode[] id2NodeMapping, uint graphIndex, GraphMeta meta)
		{
			this.reader = reader;
			this.id2NodeMapping = id2NodeMapping;
			this.graphIndex = graphIndex;
			this.meta = meta;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x000328E8 File Offset: 0x00030AE8
		public GraphSerializationContext(BinaryWriter writer)
		{
			this.writer = writer;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000328F7 File Offset: 0x00030AF7
		public void SerializeNodeReference(GraphNode node)
		{
			this.writer.Write((node == null) ? (-1) : node.NodeIndex);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00032910 File Offset: 0x00030B10
		public GraphNode DeserializeNodeReference()
		{
			int num = this.reader.ReadInt32();
			if (this.id2NodeMapping == null)
			{
				throw new Exception("Calling DeserializeNodeReference when not deserializing node references");
			}
			if (num == -1)
			{
				return null;
			}
			GraphNode graphNode = this.id2NodeMapping[num];
			if (graphNode == null)
			{
				throw new Exception("Invalid id (" + num.ToString() + ")");
			}
			return graphNode;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00032969 File Offset: 0x00030B69
		public void SerializeVector3(Vector3 v)
		{
			this.writer.Write(v.x);
			this.writer.Write(v.y);
			this.writer.Write(v.z);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0003299E File Offset: 0x00030B9E
		public Vector3 DeserializeVector3()
		{
			return new Vector3(this.reader.ReadSingle(), this.reader.ReadSingle(), this.reader.ReadSingle());
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000329C6 File Offset: 0x00030BC6
		public void SerializeInt3(Int3 v)
		{
			this.writer.Write(v.x);
			this.writer.Write(v.y);
			this.writer.Write(v.z);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x000329FB File Offset: 0x00030BFB
		public Int3 DeserializeInt3()
		{
			return new Int3(this.reader.ReadInt32(), this.reader.ReadInt32(), this.reader.ReadInt32());
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00032A23 File Offset: 0x00030C23
		public int DeserializeInt(int defaultValue)
		{
			if (this.reader.BaseStream.Position <= this.reader.BaseStream.Length - 4L)
			{
				return this.reader.ReadInt32();
			}
			return defaultValue;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00032A57 File Offset: 0x00030C57
		public float DeserializeFloat(float defaultValue)
		{
			if (this.reader.BaseStream.Position <= this.reader.BaseStream.Length - 4L)
			{
				return this.reader.ReadSingle();
			}
			return defaultValue;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00032A8C File Offset: 0x00030C8C
		public global::UnityEngine.Object DeserializeUnityObject()
		{
			if (this.reader.ReadInt32() == 2147483647)
			{
				return null;
			}
			string text = this.reader.ReadString();
			string text2 = this.reader.ReadString();
			string text3 = this.reader.ReadString();
			Type type = Type.GetType(text2);
			if (type == null)
			{
				Debug.LogError("Could not find type '" + text2 + "'. Cannot deserialize Unity reference");
				return null;
			}
			if (!string.IsNullOrEmpty(text3))
			{
				UnityReferenceHelper[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(UnityReferenceHelper)) as UnityReferenceHelper[];
				int i = 0;
				while (i < array.Length)
				{
					if (array[i].GetGUID() == text3)
					{
						if (type == typeof(GameObject))
						{
							return array[i].gameObject;
						}
						return array[i].GetComponent(type);
					}
					else
					{
						i++;
					}
				}
			}
			global::UnityEngine.Object[] array2 = Resources.LoadAll(text, type);
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].name == text || array2.Length == 1)
				{
					return array2[j];
				}
			}
			return null;
		}

		// Token: 0x0400048A RID: 1162
		private readonly GraphNode[] id2NodeMapping;

		// Token: 0x0400048B RID: 1163
		public readonly BinaryReader reader;

		// Token: 0x0400048C RID: 1164
		public readonly BinaryWriter writer;

		// Token: 0x0400048D RID: 1165
		public readonly uint graphIndex;

		// Token: 0x0400048E RID: 1166
		public readonly GraphMeta meta;
	}
}

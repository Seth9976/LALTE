using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Pathfinding.Ionic.Zip;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x020000AB RID: 171
	public class AstarSerializer
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x00032BA0 File Offset: 0x00030DA0
		private static StringBuilder GetStringBuilder()
		{
			AstarSerializer._stringBuilder.Length = 0;
			return AstarSerializer._stringBuilder;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00032BB2 File Offset: 0x00030DB2
		public AstarSerializer(AstarData data, GameObject contextRoot)
			: this(data, SerializeSettings.Settings, contextRoot)
		{
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00032BC1 File Offset: 0x00030DC1
		public AstarSerializer(AstarData data, SerializeSettings settings, GameObject contextRoot)
		{
			this.data = data;
			this.contextRoot = contextRoot;
			this.settings = settings;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public void SetGraphIndexOffset(int offset)
		{
			this.graphIndexOffset = offset;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00032BF9 File Offset: 0x00030DF9
		private void AddChecksum(byte[] bytes)
		{
			this.checksum = Checksum.GetChecksum(bytes, this.checksum);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00032C0D File Offset: 0x00030E0D
		private void AddEntry(string name, byte[] bytes)
		{
			this.zip.AddEntry(name, bytes);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00032C1D File Offset: 0x00030E1D
		public uint GetChecksum()
		{
			return this.checksum;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00032C25 File Offset: 0x00030E25
		public void OpenSerialize()
		{
			this.zipStream = new MemoryStream();
			this.zip = new ZipFile();
			this.zip.AlternateEncoding = Encoding.UTF8;
			this.zip.AlternateEncodingUsage = ZipOption.Always;
			this.meta = new GraphMeta();
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00032C64 File Offset: 0x00030E64
		public byte[] CloseSerialize()
		{
			byte[] array = this.SerializeMeta();
			this.AddChecksum(array);
			this.AddEntry("meta.json", array);
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			foreach (ZipEntry zipEntry in this.zip.Entries)
			{
				zipEntry.AccessedTime = dateTime;
				zipEntry.CreationTime = dateTime;
				zipEntry.LastModified = dateTime;
				zipEntry.ModifiedTime = dateTime;
			}
			this.zip.Save(this.zipStream);
			this.zip.Dispose();
			array = this.zipStream.ToArray();
			this.zip = null;
			this.zipStream = null;
			return array;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00032D2C File Offset: 0x00030F2C
		public void SerializeGraphs(NavGraph[] _graphs)
		{
			if (this.graphs != null)
			{
				throw new InvalidOperationException("Cannot serialize graphs multiple times.");
			}
			this.graphs = _graphs;
			if (this.zip == null)
			{
				throw new NullReferenceException("You must not call CloseSerialize before a call to this function");
			}
			if (this.graphs == null)
			{
				this.graphs = new NavGraph[0];
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					byte[] array = this.Serialize(this.graphs[i]);
					this.AddChecksum(array);
					this.AddEntry("graph" + i.ToString() + ".json", array);
				}
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00032DCC File Offset: 0x00030FCC
		private byte[] SerializeMeta()
		{
			if (this.graphs == null)
			{
				throw new Exception("No call to SerializeGraphs has been done");
			}
			this.meta.version = AstarPath.Version;
			this.meta.graphs = this.graphs.Length;
			this.meta.guids = new List<string>();
			this.meta.typeNames = new List<string>();
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.meta.guids.Add(this.graphs[i].guid.ToString());
					this.meta.typeNames.Add(this.graphs[i].GetType().FullName);
				}
				else
				{
					this.meta.guids.Add(null);
					this.meta.typeNames.Add(null);
				}
			}
			StringBuilder stringBuilder = AstarSerializer.GetStringBuilder();
			TinyJsonSerializer.Serialize(this.meta, stringBuilder);
			return this.encoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00032EE0 File Offset: 0x000310E0
		public byte[] Serialize(NavGraph graph)
		{
			StringBuilder stringBuilder = AstarSerializer.GetStringBuilder();
			TinyJsonSerializer.Serialize(graph, stringBuilder);
			return this.encoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00032F0B File Offset: 0x0003110B
		[Obsolete("Not used anymore. You can safely remove the call to this function.")]
		public void SerializeNodes()
		{
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00032F10 File Offset: 0x00031110
		private static int GetMaxNodeIndexInAllGraphs(NavGraph[] graphs)
		{
			int maxIndex = 0;
			Action<GraphNode> <>9__0;
			for (int i = 0; i < graphs.Length; i++)
			{
				if (graphs[i] != null)
				{
					NavGraph navGraph = graphs[i];
					Action<GraphNode> action;
					if ((action = <>9__0) == null)
					{
						action = (<>9__0 = delegate(GraphNode node)
						{
							maxIndex = Math.Max(node.NodeIndex, maxIndex);
							if (node.NodeIndex == -1)
							{
								Debug.LogError("Graph contains destroyed nodes. This is a bug.");
							}
						});
					}
					navGraph.GetNodes(action);
				}
			}
			return maxIndex;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00032F6C File Offset: 0x0003116C
		private static byte[] SerializeNodeIndices(NavGraph[] graphs)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter writer = new BinaryWriter(memoryStream);
			int maxNodeIndexInAllGraphs = AstarSerializer.GetMaxNodeIndexInAllGraphs(graphs);
			writer.Write(maxNodeIndexInAllGraphs);
			int maxNodeIndex2 = 0;
			Action<GraphNode> <>9__0;
			for (int i = 0; i < graphs.Length; i++)
			{
				if (graphs[i] != null)
				{
					NavGraph navGraph = graphs[i];
					Action<GraphNode> action;
					if ((action = <>9__0) == null)
					{
						action = (<>9__0 = delegate(GraphNode node)
						{
							maxNodeIndex2 = Math.Max(node.NodeIndex, maxNodeIndex2);
							writer.Write(node.NodeIndex);
						});
					}
					navGraph.GetNodes(action);
				}
			}
			if (maxNodeIndex2 != maxNodeIndexInAllGraphs)
			{
				throw new Exception("Some graphs are not consistent in their GetNodes calls, sequential calls give different results.");
			}
			byte[] array = memoryStream.ToArray();
			writer.Close();
			return array;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0003300C File Offset: 0x0003120C
		private static byte[] SerializeGraphExtraInfo(NavGraph graph)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			GraphSerializationContext graphSerializationContext = new GraphSerializationContext(binaryWriter);
			((IGraphInternals)graph).SerializeExtraInfo(graphSerializationContext);
			byte[] array = memoryStream.ToArray();
			binaryWriter.Close();
			return array;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00033040 File Offset: 0x00031240
		private static byte[] SerializeGraphNodeReferences(NavGraph graph)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			GraphSerializationContext ctx = new GraphSerializationContext(binaryWriter);
			graph.GetNodes(delegate(GraphNode node)
			{
				node.SerializeReferences(ctx);
			});
			binaryWriter.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00033088 File Offset: 0x00031288
		public void SerializeExtraInfo()
		{
			if (!this.settings.nodes)
			{
				return;
			}
			if (this.graphs == null)
			{
				throw new InvalidOperationException("Cannot serialize extra info with no serialized graphs (call SerializeGraphs first)");
			}
			byte[] array = AstarSerializer.SerializeNodeIndices(this.graphs);
			this.AddChecksum(array);
			this.AddEntry("graph_references.binary", array);
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					array = AstarSerializer.SerializeGraphExtraInfo(this.graphs[i]);
					this.AddChecksum(array);
					this.AddEntry("graph" + i.ToString() + "_extra.binary", array);
					array = AstarSerializer.SerializeGraphNodeReferences(this.graphs[i]);
					this.AddChecksum(array);
					this.AddEntry("graph" + i.ToString() + "_references.binary", array);
				}
			}
			array = this.SerializeNodeLinks();
			this.AddChecksum(array);
			this.AddEntry("node_link2.binary", array);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00033170 File Offset: 0x00031370
		private byte[] SerializeNodeLinks()
		{
			MemoryStream memoryStream = new MemoryStream();
			NodeLink2.SerializeReferences(new GraphSerializationContext(new BinaryWriter(memoryStream)));
			return memoryStream.ToArray();
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0003318C File Offset: 0x0003138C
		private ZipEntry GetEntry(string name)
		{
			return this.zip[name];
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0003319A File Offset: 0x0003139A
		private bool ContainsEntry(string name)
		{
			return this.GetEntry(name) != null;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000331A8 File Offset: 0x000313A8
		public bool OpenDeserialize(byte[] bytes)
		{
			this.zipStream = new MemoryStream();
			this.zipStream.Write(bytes, 0, bytes.Length);
			this.zipStream.Position = 0L;
			try
			{
				this.zip = ZipFile.Read(this.zipStream);
			}
			catch (Exception ex)
			{
				string text = "Caught exception when loading from zip\n";
				Exception ex2 = ex;
				Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				this.zipStream.Dispose();
				return false;
			}
			if (this.ContainsEntry("meta.json"))
			{
				this.meta = this.DeserializeMeta(this.GetEntry("meta.json"));
			}
			else
			{
				if (!this.ContainsEntry("meta.binary"))
				{
					throw new Exception("No metadata found in serialized data.");
				}
				this.meta = this.DeserializeBinaryMeta(this.GetEntry("meta.binary"));
			}
			if (AstarSerializer.FullyDefinedVersion(this.meta.version) > AstarSerializer.FullyDefinedVersion(AstarPath.Version))
			{
				string[] array = new string[5];
				array[0] = "Trying to load data from a newer version of the A* Pathfinding Project\nCurrent version: ";
				int num = 1;
				Version version = AstarPath.Version;
				array[num] = ((version != null) ? version.ToString() : null);
				array[2] = " Data version: ";
				int num2 = 3;
				Version version2 = this.meta.version;
				array[num2] = ((version2 != null) ? version2.ToString() : null);
				array[4] = "\nThis is usually fine as the stored data is usually backwards and forwards compatible.\nHowever node data (not settings) can get corrupted between versions (even though I try my best to keep compatibility), so it is recommended to recalculate any caches (those for faster startup) and resave any files. Even if it seems to load fine, it might cause subtle bugs.\n";
				Debug.LogWarning(string.Concat(array));
			}
			return true;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00033300 File Offset: 0x00031500
		private static Version FullyDefinedVersion(Version v)
		{
			return new Version(Mathf.Max(v.Major, 0), Mathf.Max(v.Minor, 0), Mathf.Max(v.Build, 0), Mathf.Max(v.Revision, 0));
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00033337 File Offset: 0x00031537
		public void CloseDeserialize()
		{
			this.zipStream.Dispose();
			this.zip.Dispose();
			this.zip = null;
			this.zipStream = null;
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00033360 File Offset: 0x00031560
		private NavGraph DeserializeGraph(int zipIndex, int graphIndex, Type[] availableGraphTypes)
		{
			Type graphType = this.meta.GetGraphType(zipIndex, availableGraphTypes);
			if (object.Equals(graphType, null))
			{
				return null;
			}
			NavGraph navGraph = this.data.CreateGraph(graphType);
			navGraph.graphIndex = (uint)graphIndex;
			string text = "graph" + zipIndex.ToString() + ".json";
			string text2 = "graph" + zipIndex.ToString() + ".binary";
			if (this.ContainsEntry(text))
			{
				TinyJsonDeserializer.Deserialize(AstarSerializer.GetString(this.GetEntry(text)), graphType, navGraph, this.contextRoot);
			}
			else
			{
				if (!this.ContainsEntry(text2))
				{
					throw new FileNotFoundException(string.Concat(new string[]
					{
						"Could not find data for graph ",
						zipIndex.ToString(),
						" in zip. Entry 'graph",
						zipIndex.ToString(),
						".json' does not exist"
					}));
				}
				GraphSerializationContext graphSerializationContext = new GraphSerializationContext(AstarSerializer.GetBinaryReader(this.GetEntry(text2)), null, navGraph.graphIndex, this.meta);
				((IGraphInternals)navGraph).DeserializeSettingsCompatibility(graphSerializationContext);
			}
			if (navGraph.guid.ToString() != this.meta.guids[zipIndex])
			{
				string text3 = "Guid in graph file not equal to guid defined in meta file. Have you edited the data manually?\n";
				Pathfinding.Util.Guid guid = navGraph.guid;
				throw new Exception(text3 + guid.ToString() + " != " + this.meta.guids[zipIndex]);
			}
			return navGraph;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000334C4 File Offset: 0x000316C4
		public NavGraph[] DeserializeGraphs(Type[] availableGraphTypes)
		{
			List<NavGraph> list = new List<NavGraph>();
			this.graphIndexInZip = new Dictionary<NavGraph, int>();
			for (int i = 0; i < this.meta.graphs; i++)
			{
				int num = list.Count + this.graphIndexOffset;
				NavGraph navGraph = this.DeserializeGraph(i, num, availableGraphTypes);
				if (navGraph != null)
				{
					list.Add(navGraph);
					this.graphIndexInZip[navGraph] = i;
				}
			}
			this.graphs = list.ToArray();
			return this.graphs;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0003353C File Offset: 0x0003173C
		private bool DeserializeExtraInfo(NavGraph graph)
		{
			ZipEntry entry = this.GetEntry("graph" + this.graphIndexInZip[graph].ToString() + "_extra.binary");
			if (entry == null)
			{
				return false;
			}
			GraphSerializationContext graphSerializationContext = new GraphSerializationContext(AstarSerializer.GetBinaryReader(entry), null, graph.graphIndex, this.meta);
			((IGraphInternals)graph).DeserializeExtraInfo(graphSerializationContext);
			return true;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0003359C File Offset: 0x0003179C
		private bool AnyDestroyedNodesInGraphs()
		{
			bool result = false;
			Action<GraphNode> <>9__0;
			for (int i = 0; i < this.graphs.Length; i++)
			{
				NavGraph navGraph = this.graphs[i];
				Action<GraphNode> action;
				if ((action = <>9__0) == null)
				{
					action = (<>9__0 = delegate(GraphNode node)
					{
						if (node.Destroyed)
						{
							result = true;
						}
					});
				}
				navGraph.GetNodes(action);
			}
			return result;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000335FC File Offset: 0x000317FC
		private GraphNode[] DeserializeNodeReferenceMap()
		{
			ZipEntry entry = this.GetEntry("graph_references.binary");
			if (entry == null)
			{
				throw new Exception("Node references not found in the data. Was this loaded from an older version of the A* Pathfinding Project?");
			}
			BinaryReader reader = AstarSerializer.GetBinaryReader(entry);
			int num = reader.ReadInt32();
			GraphNode[] int2Node = new GraphNode[num + 1];
			try
			{
				Action<GraphNode> <>9__0;
				for (int i = 0; i < this.graphs.Length; i++)
				{
					NavGraph navGraph = this.graphs[i];
					Action<GraphNode> action;
					if ((action = <>9__0) == null)
					{
						action = (<>9__0 = delegate(GraphNode node)
						{
							int num2 = reader.ReadInt32();
							int2Node[num2] = node;
						});
					}
					navGraph.GetNodes(action);
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Some graph(s) has thrown an exception during GetNodes, or some graph(s) have deserialized more or fewer nodes than were serialized", ex);
			}
			if (reader.BaseStream.Position != reader.BaseStream.Length)
			{
				throw new Exception((reader.BaseStream.Length / 4L).ToString() + " nodes were serialized, but only data for " + (reader.BaseStream.Position / 4L).ToString() + " nodes was found. The data looks corrupt.");
			}
			reader.Close();
			return int2Node;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00033734 File Offset: 0x00031934
		private void DeserializeNodeReferences(NavGraph graph, GraphNode[] int2Node)
		{
			int num = this.graphIndexInZip[graph];
			ZipEntry entry = this.GetEntry("graph" + num.ToString() + "_references.binary");
			if (entry == null)
			{
				throw new Exception("Node references for graph " + num.ToString() + " not found in the data. Was this loaded from an older version of the A* Pathfinding Project?");
			}
			BinaryReader binaryReader = AstarSerializer.GetBinaryReader(entry);
			GraphSerializationContext ctx = new GraphSerializationContext(binaryReader, int2Node, graph.graphIndex, this.meta);
			graph.GetNodes(delegate(GraphNode node)
			{
				node.DeserializeReferences(ctx);
			});
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000337C0 File Offset: 0x000319C0
		public void DeserializeExtraInfo()
		{
			bool flag = false;
			for (int i = 0; i < this.graphs.Length; i++)
			{
				flag |= this.DeserializeExtraInfo(this.graphs[i]);
			}
			if (!flag)
			{
				return;
			}
			if (this.AnyDestroyedNodesInGraphs())
			{
				Debug.LogError("Graph contains destroyed nodes. This is a bug.");
			}
			GraphNode[] array = this.DeserializeNodeReferenceMap();
			for (int j = 0; j < this.graphs.Length; j++)
			{
				this.DeserializeNodeReferences(this.graphs[j], array);
			}
			this.DeserializeNodeLinks(array);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0003383C File Offset: 0x00031A3C
		private void DeserializeNodeLinks(GraphNode[] int2Node)
		{
			ZipEntry entry = this.GetEntry("node_link2.binary");
			if (entry == null)
			{
				return;
			}
			NodeLink2.DeserializeReferences(new GraphSerializationContext(AstarSerializer.GetBinaryReader(entry), int2Node, 0U, this.meta));
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00033874 File Offset: 0x00031A74
		public void PostDeserialization()
		{
			for (int i = 0; i < this.graphs.Length; i++)
			{
				GraphSerializationContext graphSerializationContext = new GraphSerializationContext(null, null, 0U, this.meta);
				((IGraphInternals)this.graphs[i]).PostDeserialization(graphSerializationContext);
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000338B4 File Offset: 0x00031AB4
		public void DeserializeEditorSettingsCompatibility()
		{
			for (int i = 0; i < this.graphs.Length; i++)
			{
				ZipEntry entry = this.GetEntry("graph" + this.graphIndexInZip[this.graphs[i]].ToString() + "_editor.json");
				if (entry != null)
				{
					((IGraphInternals)this.graphs[i]).SerializedEditorSettings = AstarSerializer.GetString(entry);
				}
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0003391C File Offset: 0x00031B1C
		private static BinaryReader GetBinaryReader(ZipEntry entry)
		{
			MemoryStream memoryStream = new MemoryStream();
			entry.Extract(memoryStream);
			memoryStream.Position = 0L;
			return new BinaryReader(memoryStream);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00033944 File Offset: 0x00031B44
		private static string GetString(ZipEntry entry)
		{
			MemoryStream memoryStream = new MemoryStream();
			entry.Extract(memoryStream);
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream);
			string text = streamReader.ReadToEnd();
			streamReader.Dispose();
			return text;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00033979 File Offset: 0x00031B79
		private GraphMeta DeserializeMeta(ZipEntry entry)
		{
			return TinyJsonDeserializer.Deserialize(AstarSerializer.GetString(entry), typeof(GraphMeta), null, null) as GraphMeta;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00033998 File Offset: 0x00031B98
		private GraphMeta DeserializeBinaryMeta(ZipEntry entry)
		{
			GraphMeta graphMeta = new GraphMeta();
			BinaryReader binaryReader = AstarSerializer.GetBinaryReader(entry);
			if (binaryReader.ReadString() != "A*")
			{
				throw new Exception("Invalid magic number in saved data");
			}
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			int num3 = binaryReader.ReadInt32();
			int num4 = binaryReader.ReadInt32();
			if (num < 0)
			{
				graphMeta.version = new Version(0, 0);
			}
			else if (num2 < 0)
			{
				graphMeta.version = new Version(num, 0);
			}
			else if (num3 < 0)
			{
				graphMeta.version = new Version(num, num2);
			}
			else if (num4 < 0)
			{
				graphMeta.version = new Version(num, num2, num3);
			}
			else
			{
				graphMeta.version = new Version(num, num2, num3, num4);
			}
			graphMeta.graphs = binaryReader.ReadInt32();
			graphMeta.guids = new List<string>();
			int num5 = binaryReader.ReadInt32();
			for (int i = 0; i < num5; i++)
			{
				graphMeta.guids.Add(binaryReader.ReadString());
			}
			graphMeta.typeNames = new List<string>();
			num5 = binaryReader.ReadInt32();
			for (int j = 0; j < num5; j++)
			{
				graphMeta.typeNames.Add(binaryReader.ReadString());
			}
			binaryReader.Close();
			return graphMeta;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00033ACC File Offset: 0x00031CCC
		public static void SaveToFile(string path, byte[] data)
		{
			using (FileStream fileStream = new FileStream(path, FileMode.Create))
			{
				fileStream.Write(data, 0, data.Length);
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00033B08 File Offset: 0x00031D08
		public static byte[] LoadFromFile(string path)
		{
			byte[] array2;
			using (FileStream fileStream = new FileStream(path, FileMode.Open))
			{
				byte[] array = new byte[(int)fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				array2 = array;
			}
			return array2;
		}

		// Token: 0x0400048F RID: 1167
		private AstarData data;

		// Token: 0x04000490 RID: 1168
		private ZipFile zip;

		// Token: 0x04000491 RID: 1169
		private MemoryStream zipStream;

		// Token: 0x04000492 RID: 1170
		private GraphMeta meta;

		// Token: 0x04000493 RID: 1171
		private SerializeSettings settings;

		// Token: 0x04000494 RID: 1172
		private GameObject contextRoot;

		// Token: 0x04000495 RID: 1173
		private NavGraph[] graphs;

		// Token: 0x04000496 RID: 1174
		private Dictionary<NavGraph, int> graphIndexInZip;

		// Token: 0x04000497 RID: 1175
		private int graphIndexOffset;

		// Token: 0x04000498 RID: 1176
		private const string binaryExt = ".binary";

		// Token: 0x04000499 RID: 1177
		private const string jsonExt = ".json";

		// Token: 0x0400049A RID: 1178
		private uint checksum = uint.MaxValue;

		// Token: 0x0400049B RID: 1179
		private UTF8Encoding encoding = new UTF8Encoding();

		// Token: 0x0400049C RID: 1180
		private static StringBuilder _stringBuilder = new StringBuilder();

		// Token: 0x0400049D RID: 1181
		public static readonly Version V3_8_3 = new Version(3, 8, 3);

		// Token: 0x0400049E RID: 1182
		public static readonly Version V3_9_0 = new Version(3, 9, 0);

		// Token: 0x0400049F RID: 1183
		public static readonly Version V4_1_0 = new Version(4, 1, 0);
	}
}

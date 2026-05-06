using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Pathfinding.Serialization;
using Pathfinding.Util;
using Pathfinding.WindowsStore;
using UnityEngine;
using UnityEngine.Serialization;

namespace Pathfinding
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	public class AstarData
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008CDC File Offset: 0x00006EDC
		public static AstarPath active
		{
			get
			{
				return AstarPath.active;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00008CE3 File Offset: 0x00006EE3
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00008CEB File Offset: 0x00006EEB
		public NavMeshGraph navmesh { get; private set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00008CF4 File Offset: 0x00006EF4
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00008CFC File Offset: 0x00006EFC
		public GridGraph gridGraph { get; private set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00008D05 File Offset: 0x00006F05
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00008D0D File Offset: 0x00006F0D
		public LayerGridGraph layerGridGraph { get; private set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00008D16 File Offset: 0x00006F16
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00008D1E File Offset: 0x00006F1E
		public PointGraph pointGraph { get; private set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00008D27 File Offset: 0x00006F27
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x00008D2F File Offset: 0x00006F2F
		public RecastGraph recastGraph { get; private set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x00008D38 File Offset: 0x00006F38
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00008D40 File Offset: 0x00006F40
		public Type[] graphTypes { get; private set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00008D49 File Offset: 0x00006F49
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00008D84 File Offset: 0x00006F84
		private byte[] data
		{
			get
			{
				if (this.upgradeData != null && this.upgradeData.Length != 0)
				{
					this.data = this.upgradeData;
					this.upgradeData = null;
				}
				if (this.dataString == null)
				{
					return null;
				}
				return Convert.FromBase64String(this.dataString);
			}
			set
			{
				this.dataString = ((value != null) ? Convert.ToBase64String(value) : null);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00008D98 File Offset: 0x00006F98
		public byte[] GetData()
		{
			return this.data;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00008DA0 File Offset: 0x00006FA0
		public void SetData(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00008DA9 File Offset: 0x00006FA9
		public void Awake()
		{
			this.graphs = new NavGraph[0];
			if (this.cacheStartup && this.file_cachedStartup != null)
			{
				this.LoadFromCache();
				return;
			}
			this.DeserializeGraphs();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00008DDA File Offset: 0x00006FDA
		internal void LockGraphStructure(bool allowAddingGraphs = false)
		{
			this.graphStructureLocked.Add(allowAddingGraphs);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00008DE8 File Offset: 0x00006FE8
		internal void UnlockGraphStructure()
		{
			if (this.graphStructureLocked.Count == 0)
			{
				throw new InvalidOperationException();
			}
			this.graphStructureLocked.RemoveAt(this.graphStructureLocked.Count - 1);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008E18 File Offset: 0x00007018
		private PathProcessor.GraphUpdateLock AssertSafe(bool onlyAddingGraph = false)
		{
			if (this.graphStructureLocked.Count > 0)
			{
				bool flag = true;
				for (int i = 0; i < this.graphStructureLocked.Count; i++)
				{
					flag &= this.graphStructureLocked[i];
				}
				if (!onlyAddingGraph || !flag)
				{
					throw new InvalidOperationException("Graphs cannot be added, removed or serialized while the graph structure is locked. This is the case when a graph is currently being scanned and when executing graph updates and work items.\nHowever as a special case, graphs can be added inside work items.");
				}
			}
			PathProcessor.GraphUpdateLock graphUpdateLock = AstarData.active.PausePathfinding();
			if (!AstarData.active.IsInsideWorkItem)
			{
				AstarData.active.FlushWorkItems();
				AstarData.active.pathReturnQueue.ReturnPaths(false);
			}
			return graphUpdateLock;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00008E9C File Offset: 0x0000709C
		public void GetNodes(Action<GraphNode> callback)
		{
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].GetNodes(callback);
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00008ED4 File Offset: 0x000070D4
		public void UpdateShortcuts()
		{
			this.navmesh = (NavMeshGraph)this.FindGraphOfType(typeof(NavMeshGraph));
			this.gridGraph = (GridGraph)this.FindGraphOfType(typeof(GridGraph));
			this.layerGridGraph = (LayerGridGraph)this.FindGraphOfType(typeof(LayerGridGraph));
			this.pointGraph = (PointGraph)this.FindGraphOfType(typeof(PointGraph));
			this.recastGraph = (RecastGraph)this.FindGraphOfType(typeof(RecastGraph));
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00008F68 File Offset: 0x00007168
		public void LoadFromCache()
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(false);
			if (this.file_cachedStartup != null)
			{
				byte[] bytes = this.file_cachedStartup.bytes;
				this.DeserializeGraphs(bytes);
				GraphModifier.TriggerEvent(GraphModifier.EventType.PostCacheLoad);
			}
			else
			{
				Debug.LogError("Can't load from cache since the cache is empty");
			}
			graphUpdateLock.Release();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008FB8 File Offset: 0x000071B8
		public byte[] SerializeGraphs()
		{
			return this.SerializeGraphs(SerializeSettings.Settings);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008FC8 File Offset: 0x000071C8
		public byte[] SerializeGraphs(SerializeSettings settings)
		{
			uint num;
			return this.SerializeGraphs(settings, out num);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008FE0 File Offset: 0x000071E0
		public byte[] SerializeGraphs(SerializeSettings settings, out uint checksum)
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(false);
			AstarSerializer astarSerializer = new AstarSerializer(this, settings, AstarData.active.gameObject);
			astarSerializer.OpenSerialize();
			astarSerializer.SerializeGraphs(this.graphs);
			astarSerializer.SerializeExtraInfo();
			byte[] array = astarSerializer.CloseSerialize();
			checksum = astarSerializer.GetChecksum();
			graphUpdateLock.Release();
			return array;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00009034 File Offset: 0x00007234
		public void DeserializeGraphs()
		{
			if (this.data != null)
			{
				this.DeserializeGraphs(this.data);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000904C File Offset: 0x0000724C
		private void ClearGraphs()
		{
			if (this.graphs == null)
			{
				return;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					((IGraphInternals)this.graphs[i]).OnDestroy();
					this.graphs[i].active = null;
				}
			}
			this.graphs = new NavGraph[0];
			this.UpdateShortcuts();
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000090AC File Offset: 0x000072AC
		public void OnDestroy()
		{
			this.ClearGraphs();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000090B4 File Offset: 0x000072B4
		public void DeserializeGraphs(byte[] bytes)
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(false);
			this.ClearGraphs();
			this.DeserializeGraphsAdditive(bytes);
			graphUpdateLock.Release();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000090E0 File Offset: 0x000072E0
		public void DeserializeGraphsAdditive(byte[] bytes)
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(false);
			try
			{
				if (bytes == null)
				{
					throw new ArgumentNullException("bytes");
				}
				AstarSerializer astarSerializer = new AstarSerializer(this, AstarData.active.gameObject);
				if (astarSerializer.OpenDeserialize(bytes))
				{
					this.DeserializeGraphsPartAdditive(astarSerializer);
					astarSerializer.CloseDeserialize();
				}
				else
				{
					Debug.Log("Invalid data file (cannot read zip).\nThe data is either corrupt or it was saved using a 3.0.x or earlier version of the system");
				}
				AstarData.active.VerifyIntegrity();
			}
			catch (Exception ex)
			{
				string text = "Caught exception while deserializing data.\n";
				Exception ex2 = ex;
				Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				this.graphs = new NavGraph[0];
			}
			this.UpdateShortcuts();
			graphUpdateLock.Release();
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000918C File Offset: 0x0000738C
		private void DeserializeGraphsPartAdditive(AstarSerializer sr)
		{
			if (this.graphs == null)
			{
				this.graphs = new NavGraph[0];
			}
			List<NavGraph> list = new List<NavGraph>(this.graphs);
			sr.SetGraphIndexOffset(list.Count);
			if (this.graphTypes == null)
			{
				this.FindGraphTypes();
			}
			list.AddRange(sr.DeserializeGraphs(this.graphTypes));
			this.graphs = list.ToArray();
			sr.DeserializeEditorSettingsCompatibility();
			sr.DeserializeExtraInfo();
			int i;
			int l;
			for (i = 0; i < this.graphs.Length; i = l + 1)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].GetNodes(delegate(GraphNode node)
					{
						node.GraphIndex = (uint)i;
					});
				}
				l = i;
			}
			for (int j = 0; j < this.graphs.Length; j++)
			{
				for (int k = j + 1; k < this.graphs.Length; k++)
				{
					if (this.graphs[j] != null && this.graphs[k] != null && this.graphs[j].guid == this.graphs[k].guid)
					{
						Debug.LogWarning("Guid Conflict when importing graphs additively. Imported graph will get a new Guid.\nThis message is (relatively) harmless.");
						this.graphs[j].guid = Pathfinding.Util.Guid.NewGuid();
						break;
					}
				}
			}
			sr.PostDeserialization();
			AstarData.active.hierarchicalGraph.RecalculateIfNecessary();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000092F0 File Offset: 0x000074F0
		public void FindGraphTypes()
		{
			List<Type> list = new List<Type>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			int i = 0;
			while (i < assemblies.Length)
			{
				Assembly assembly = assemblies[i];
				Type[] array = null;
				try
				{
					array = assembly.GetTypes();
				}
				catch
				{
					goto IL_0082;
				}
				goto IL_0029;
				IL_0082:
				i++;
				continue;
				IL_0029:
				foreach (Type type in array)
				{
					Type type2 = type.BaseType;
					while (type2 != null)
					{
						if (object.Equals(type2, typeof(NavGraph)))
						{
							list.Add(type);
							break;
						}
						type2 = type2.BaseType;
					}
				}
				goto IL_0082;
			}
			this.graphTypes = list.ToArray();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000093A8 File Offset: 0x000075A8
		[Obsolete("If really necessary. Use System.Type.GetType instead.")]
		public Type GetGraphType(string type)
		{
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					return this.graphTypes[i];
				}
			}
			return null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000093E8 File Offset: 0x000075E8
		[Obsolete("Use CreateGraph(System.Type) instead")]
		public NavGraph CreateGraph(string type)
		{
			Debug.Log("Creating Graph of type '" + type + "'");
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					return this.CreateGraph(this.graphTypes[i]);
				}
			}
			Debug.LogError("Graph type (" + type + ") wasn't found");
			return null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00009457 File Offset: 0x00007657
		internal NavGraph CreateGraph(Type type)
		{
			NavGraph navGraph = Activator.CreateInstance(type) as NavGraph;
			navGraph.active = AstarData.active;
			return navGraph;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00009470 File Offset: 0x00007670
		[Obsolete("Use AddGraph(System.Type) instead")]
		public NavGraph AddGraph(string type)
		{
			NavGraph navGraph = null;
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					navGraph = this.CreateGraph(this.graphTypes[i]);
				}
			}
			if (navGraph == null)
			{
				Debug.LogError("No NavGraph of type '" + type + "' could be found");
				return null;
			}
			this.AddGraph(navGraph);
			return navGraph;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000094D8 File Offset: 0x000076D8
		public NavGraph AddGraph(Type type)
		{
			NavGraph navGraph = null;
			if (this.graphTypes == null)
			{
				this.FindGraphTypes();
			}
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (object.Equals(this.graphTypes[i], type))
				{
					navGraph = this.CreateGraph(this.graphTypes[i]);
				}
			}
			if (navGraph == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"No NavGraph of type '",
					(type != null) ? type.ToString() : null,
					"' could be found, ",
					this.graphTypes.Length.ToString(),
					" graph types are avaliable"
				}));
				return null;
			}
			this.AddGraph(navGraph);
			return navGraph;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00009580 File Offset: 0x00007780
		private void AddGraph(NavGraph graph)
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(true);
			bool flag = false;
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] == null)
				{
					this.graphs[i] = graph;
					graph.graphIndex = (uint)i;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (this.graphs != null && (long)this.graphs.Length >= 255L)
				{
					throw new Exception("Graph Count Limit Reached. You cannot have more than " + 255U.ToString() + " graphs.");
				}
				this.graphs = new List<NavGraph>(this.graphs ?? new NavGraph[0]) { graph }.ToArray();
				graph.graphIndex = (uint)(this.graphs.Length - 1);
			}
			this.UpdateShortcuts();
			graph.active = AstarData.active;
			graphUpdateLock.Release();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00009658 File Offset: 0x00007858
		public bool RemoveGraph(NavGraph graph)
		{
			PathProcessor.GraphUpdateLock graphUpdateLock = this.AssertSafe(false);
			((IGraphInternals)graph).OnDestroy();
			graph.active = null;
			int num = Array.IndexOf<NavGraph>(this.graphs, graph);
			if (num != -1)
			{
				this.graphs[num] = null;
			}
			this.UpdateShortcuts();
			graphUpdateLock.Release();
			return num != -1;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000096A8 File Offset: 0x000078A8
		public static NavGraph GetGraph(GraphNode node)
		{
			if (node == null)
			{
				return null;
			}
			AstarPath active = AstarPath.active;
			if (active == null)
			{
				return null;
			}
			AstarData data = active.data;
			if (data == null || data.graphs == null)
			{
				return null;
			}
			uint graphIndex = node.GraphIndex;
			if ((ulong)graphIndex >= (ulong)((long)data.graphs.Length))
			{
				return null;
			}
			return data.graphs[(int)graphIndex];
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00009700 File Offset: 0x00007900
		public NavGraph FindGraph(Func<NavGraph, bool> predicate)
		{
			if (this.graphs != null)
			{
				for (int i = 0; i < this.graphs.Length; i++)
				{
					if (this.graphs[i] != null && predicate(this.graphs[i]))
					{
						return this.graphs[i];
					}
				}
			}
			return null;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000974C File Offset: 0x0000794C
		public NavGraph FindGraphOfType(Type type)
		{
			return this.FindGraph((NavGraph graph) => object.Equals(graph.GetType(), type));
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00009778 File Offset: 0x00007978
		public NavGraph FindGraphWhichInheritsFrom(Type type)
		{
			return this.FindGraph((NavGraph graph) => WindowsStoreCompatibility.GetTypeInfo(type).IsAssignableFrom(WindowsStoreCompatibility.GetTypeInfo(graph.GetType())));
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000097A4 File Offset: 0x000079A4
		public IEnumerable FindGraphsOfType(Type type)
		{
			if (this.graphs == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.graphs.Length; i = num + 1)
			{
				if (this.graphs[i] != null && object.Equals(this.graphs[i].GetType(), type))
				{
					yield return this.graphs[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000097BB File Offset: 0x000079BB
		public IEnumerable GetUpdateableGraphs()
		{
			if (this.graphs == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.graphs.Length; i = num + 1)
			{
				if (this.graphs[i] is IUpdatableGraph)
				{
					yield return this.graphs[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000097CB File Offset: 0x000079CB
		[Obsolete("Obsolete because it is not used by the package internally and the use cases are few. Iterate through the graphs array instead.")]
		public IEnumerable GetRaycastableGraphs()
		{
			if (this.graphs == null)
			{
				yield break;
			}
			int num;
			for (int i = 0; i < this.graphs.Length; i = num + 1)
			{
				if (this.graphs[i] is IRaycastableGraph)
				{
					yield return this.graphs[i];
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000097DC File Offset: 0x000079DC
		public int GetGraphIndex(NavGraph graph)
		{
			if (graph == null)
			{
				throw new ArgumentNullException("graph");
			}
			int num = -1;
			if (this.graphs != null)
			{
				num = Array.IndexOf<NavGraph>(this.graphs, graph);
				if (num == -1)
				{
					Debug.LogError("Graph doesn't exist");
				}
			}
			return num;
		}

		// Token: 0x0400015F RID: 351
		[NonSerialized]
		public NavGraph[] graphs = new NavGraph[0];

		// Token: 0x04000160 RID: 352
		[SerializeField]
		private string dataString;

		// Token: 0x04000161 RID: 353
		[SerializeField]
		[FormerlySerializedAs("data")]
		private byte[] upgradeData;

		// Token: 0x04000162 RID: 354
		public TextAsset file_cachedStartup;

		// Token: 0x04000163 RID: 355
		public byte[] data_cachedStartup;

		// Token: 0x04000164 RID: 356
		[SerializeField]
		public bool cacheStartup;

		// Token: 0x04000165 RID: 357
		private List<bool> graphStructureLocked = new List<bool>();
	}
}

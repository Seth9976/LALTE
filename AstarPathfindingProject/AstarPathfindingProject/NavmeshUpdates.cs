using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007D RID: 125
	[Serializable]
	public class NavmeshUpdates
	{
		// Token: 0x06000653 RID: 1619 RVA: 0x00026D88 File Offset: 0x00024F88
		internal void OnEnable()
		{
			NavmeshClipper.AddEnableCallback(new Action<NavmeshClipper>(this.HandleOnEnableCallback), new Action<NavmeshClipper>(this.HandleOnDisableCallback));
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00026DA7 File Offset: 0x00024FA7
		internal void OnDisable()
		{
			NavmeshClipper.RemoveEnableCallback(new Action<NavmeshClipper>(this.HandleOnEnableCallback), new Action<NavmeshClipper>(this.HandleOnDisableCallback));
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00026DC8 File Offset: 0x00024FC8
		public void DiscardPending()
		{
			for (int i = 0; i < NavmeshClipper.allEnabled.Count; i++)
			{
				NavmeshClipper.allEnabled[i].NotifyUpdated();
			}
			NavGraph[] graphs = AstarPath.active.graphs;
			for (int j = 0; j < graphs.Length; j++)
			{
				NavmeshBase navmeshBase = graphs[j] as NavmeshBase;
				if (navmeshBase != null)
				{
					navmeshBase.navmeshUpdateData.forcedReloadRects.Clear();
				}
			}
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00026E30 File Offset: 0x00025030
		private void HandleOnEnableCallback(NavmeshClipper obj)
		{
			NavGraph[] graphs = AstarPath.active.graphs;
			for (int i = 0; i < graphs.Length; i++)
			{
				NavmeshBase navmeshBase = graphs[i] as NavmeshBase;
				if (navmeshBase != null)
				{
					navmeshBase.navmeshUpdateData.AddClipper(obj);
				}
			}
			obj.ForceUpdate();
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00026E74 File Offset: 0x00025074
		private void HandleOnDisableCallback(NavmeshClipper obj)
		{
			NavGraph[] graphs = AstarPath.active.graphs;
			for (int i = 0; i < graphs.Length; i++)
			{
				NavmeshBase navmeshBase = graphs[i] as NavmeshBase;
				if (navmeshBase != null)
				{
					navmeshBase.navmeshUpdateData.RemoveClipper(obj);
				}
			}
			this.lastUpdateTime = float.NegativeInfinity;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00026EC0 File Offset: 0x000250C0
		internal void Update()
		{
			if (AstarPath.active.isScanning)
			{
				return;
			}
			bool flag = false;
			NavGraph[] graphs = AstarPath.active.graphs;
			for (int i = 0; i < graphs.Length; i++)
			{
				NavmeshBase navmeshBase = graphs[i] as NavmeshBase;
				if (navmeshBase != null)
				{
					navmeshBase.navmeshUpdateData.Refresh(false);
					flag = navmeshBase.navmeshUpdateData.forcedReloadRects.Count > 0;
				}
			}
			if ((this.updateInterval >= 0f && Time.realtimeSinceStartup - this.lastUpdateTime > this.updateInterval) || flag)
			{
				this.ForceUpdate();
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00026F50 File Offset: 0x00025150
		public void ForceUpdate()
		{
			this.lastUpdateTime = Time.realtimeSinceStartup;
			List<NavmeshClipper> list = null;
			NavGraph[] graphs = AstarPath.active.graphs;
			for (int i = 0; i < graphs.Length; i++)
			{
				NavmeshBase navmeshBase = graphs[i] as NavmeshBase;
				if (navmeshBase != null)
				{
					navmeshBase.navmeshUpdateData.Refresh(false);
					TileHandler handler = navmeshBase.navmeshUpdateData.handler;
					if (handler != null)
					{
						List<IntRect> forcedReloadRects = navmeshBase.navmeshUpdateData.forcedReloadRects;
						GridLookup<NavmeshClipper>.Root allItems = handler.cuts.AllItems;
						if (forcedReloadRects.Count == 0)
						{
							bool flag = false;
							for (GridLookup<NavmeshClipper>.Root root = allItems; root != null; root = root.next)
							{
								if (root.obj.RequiresUpdate())
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								goto IL_016A;
							}
						}
						handler.StartBatchLoad();
						for (int j = 0; j < forcedReloadRects.Count; j++)
						{
							handler.ReloadInBounds(forcedReloadRects[j]);
						}
						forcedReloadRects.ClearFast<IntRect>();
						if (list == null)
						{
							list = ListPool<NavmeshClipper>.Claim();
						}
						for (GridLookup<NavmeshClipper>.Root root2 = allItems; root2 != null; root2 = root2.next)
						{
							if (root2.obj.RequiresUpdate())
							{
								handler.ReloadInBounds(root2.previousBounds);
								Rect bounds = root2.obj.GetBounds(handler.graph.transform);
								IntRect touchingTilesInGraphSpace = handler.graph.GetTouchingTilesInGraphSpace(bounds);
								handler.cuts.Move(root2.obj, touchingTilesInGraphSpace);
								handler.ReloadInBounds(touchingTilesInGraphSpace);
								list.Add(root2.obj);
							}
						}
						handler.EndBatchLoad();
					}
				}
				IL_016A:;
			}
			if (list != null)
			{
				for (int k = 0; k < list.Count; k++)
				{
					list[k].NotifyUpdated();
				}
				ListPool<NavmeshClipper>.Release(ref list);
			}
		}

		// Token: 0x040003C8 RID: 968
		public float updateInterval;

		// Token: 0x040003C9 RID: 969
		private float lastUpdateTime = float.NegativeInfinity;

		// Token: 0x02000132 RID: 306
		internal class NavmeshUpdateSettings
		{
			// Token: 0x06000A95 RID: 2709 RVA: 0x000425AD File Offset: 0x000407AD
			public NavmeshUpdateSettings(NavmeshBase graph)
			{
				this.graph = graph;
			}

			// Token: 0x06000A96 RID: 2710 RVA: 0x000425C8 File Offset: 0x000407C8
			public void Refresh(bool forceCreate = false)
			{
				if (!this.graph.enableNavmeshCutting)
				{
					if (this.handler != null)
					{
						this.handler.cuts.Clear();
						this.handler.ReloadInBounds(new IntRect(int.MinValue, int.MinValue, int.MaxValue, int.MaxValue));
						AstarPath.active.FlushGraphUpdates();
						AstarPath.active.FlushWorkItems();
						this.forcedReloadRects.ClearFast<IntRect>();
						this.handler = null;
						return;
					}
				}
				else if ((this.handler == null && (forceCreate || NavmeshClipper.allEnabled.Count > 0)) || (this.handler != null && !this.handler.isValid))
				{
					this.handler = new TileHandler(this.graph);
					for (int i = 0; i < NavmeshClipper.allEnabled.Count; i++)
					{
						this.AddClipper(NavmeshClipper.allEnabled[i]);
					}
					this.handler.CreateTileTypesFromGraph();
					this.forcedReloadRects.Add(new IntRect(int.MinValue, int.MinValue, int.MaxValue, int.MaxValue));
				}
			}

			// Token: 0x06000A97 RID: 2711 RVA: 0x000426DB File Offset: 0x000408DB
			public void OnRecalculatedTiles(NavmeshTile[] tiles)
			{
				this.Refresh(false);
				if (this.handler != null)
				{
					this.handler.OnRecalculatedTiles(tiles);
				}
			}

			// Token: 0x06000A98 RID: 2712 RVA: 0x000426F8 File Offset: 0x000408F8
			public void AddClipper(NavmeshClipper obj)
			{
				if (!obj.graphMask.Contains((int)this.graph.graphIndex))
				{
					return;
				}
				this.Refresh(true);
				if (this.handler == null)
				{
					return;
				}
				Rect bounds = obj.GetBounds(this.handler.graph.transform);
				IntRect touchingTilesInGraphSpace = this.handler.graph.GetTouchingTilesInGraphSpace(bounds);
				this.handler.cuts.Add(obj, touchingTilesInGraphSpace);
			}

			// Token: 0x06000A99 RID: 2713 RVA: 0x0004276C File Offset: 0x0004096C
			public void RemoveClipper(NavmeshClipper obj)
			{
				this.Refresh(false);
				if (this.handler == null)
				{
					return;
				}
				GridLookup<NavmeshClipper>.Root root = this.handler.cuts.GetRoot(obj);
				if (root != null)
				{
					this.forcedReloadRects.Add(root.previousBounds);
					this.handler.cuts.Remove(obj);
				}
			}

			// Token: 0x0400070C RID: 1804
			public TileHandler handler;

			// Token: 0x0400070D RID: 1805
			public readonly List<IntRect> forcedReloadRects = new List<IntRect>();

			// Token: 0x0400070E RID: 1806
			private readonly NavmeshBase graph;
		}
	}
}

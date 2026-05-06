using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000091 RID: 145
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_block_manager.php")]
	public class BlockManager : VersionedMonoBehaviour
	{
		// Token: 0x060006DD RID: 1757 RVA: 0x0002A18F File Offset: 0x0002838F
		private void Start()
		{
			if (!AstarPath.active)
			{
				throw new Exception("No AstarPath object in the scene");
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0002A1A8 File Offset: 0x000283A8
		public bool NodeContainsAnyOf(GraphNode node, List<SingleNodeBlocker> selector)
		{
			List<SingleNodeBlocker> list;
			if (!this.blocked.TryGetValue(node, out list))
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				SingleNodeBlocker singleNodeBlocker = list[i];
				for (int j = 0; j < selector.Count; j++)
				{
					if (singleNodeBlocker == selector[j])
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002A200 File Offset: 0x00028400
		public bool NodeContainsAnyExcept(GraphNode node, List<SingleNodeBlocker> selector)
		{
			List<SingleNodeBlocker> list;
			if (!this.blocked.TryGetValue(node, out list))
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				SingleNodeBlocker singleNodeBlocker = list[i];
				bool flag = false;
				for (int j = 0; j < selector.Count; j++)
				{
					if (singleNodeBlocker == selector[j])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0002A264 File Offset: 0x00028464
		public void InternalBlock(GraphNode node, SingleNodeBlocker blocker)
		{
			AstarPath.active.AddWorkItem(new AstarWorkItem(delegate
			{
				List<SingleNodeBlocker> list;
				if (!this.blocked.TryGetValue(node, out list))
				{
					list = (this.blocked[node] = ListPool<SingleNodeBlocker>.Claim());
				}
				list.Add(blocker);
			}, null));
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002A2A8 File Offset: 0x000284A8
		public void InternalUnblock(GraphNode node, SingleNodeBlocker blocker)
		{
			AstarPath.active.AddWorkItem(new AstarWorkItem(delegate
			{
				List<SingleNodeBlocker> list;
				if (this.blocked.TryGetValue(node, out list))
				{
					list.Remove(blocker);
					if (list.Count == 0)
					{
						this.blocked.Remove(node);
						ListPool<SingleNodeBlocker>.Release(ref list);
					}
				}
			}, null));
		}

		// Token: 0x04000404 RID: 1028
		private Dictionary<GraphNode, List<SingleNodeBlocker>> blocked = new Dictionary<GraphNode, List<SingleNodeBlocker>>();

		// Token: 0x02000134 RID: 308
		public enum BlockMode
		{
			// Token: 0x04000717 RID: 1815
			AllExceptSelector,
			// Token: 0x04000718 RID: 1816
			OnlySelector
		}

		// Token: 0x02000135 RID: 309
		public class TraversalProvider : ITraversalProvider
		{
			// Token: 0x1700017B RID: 379
			// (get) Token: 0x06000A9A RID: 2714 RVA: 0x000427C0 File Offset: 0x000409C0
			// (set) Token: 0x06000A9B RID: 2715 RVA: 0x000427C8 File Offset: 0x000409C8
			public BlockManager.BlockMode mode { get; private set; }

			// Token: 0x06000A9C RID: 2716 RVA: 0x000427D1 File Offset: 0x000409D1
			public TraversalProvider(BlockManager blockManager, BlockManager.BlockMode mode, List<SingleNodeBlocker> selector)
			{
				if (blockManager == null)
				{
					throw new ArgumentNullException("blockManager");
				}
				if (selector == null)
				{
					throw new ArgumentNullException("selector");
				}
				this.blockManager = blockManager;
				this.mode = mode;
				this.selector = selector;
			}

			// Token: 0x06000A9D RID: 2717 RVA: 0x00042810 File Offset: 0x00040A10
			public bool CanTraverse(Path path, GraphNode node)
			{
				if (!node.Walkable || ((path.enabledTags >> (int)node.Tag) & 1) == 0)
				{
					return false;
				}
				if (this.mode == BlockManager.BlockMode.OnlySelector)
				{
					return !this.blockManager.NodeContainsAnyOf(node, this.selector);
				}
				return !this.blockManager.NodeContainsAnyExcept(node, this.selector);
			}

			// Token: 0x06000A9E RID: 2718 RVA: 0x0004286F File Offset: 0x00040A6F
			public uint GetTraversalCost(Path path, GraphNode node)
			{
				return path.GetTagPenalty((int)node.Tag) + node.Penalty;
			}

			// Token: 0x04000719 RID: 1817
			private readonly BlockManager blockManager;

			// Token: 0x0400071B RID: 1819
			private readonly List<SingleNodeBlocker> selector;
		}
	}
}

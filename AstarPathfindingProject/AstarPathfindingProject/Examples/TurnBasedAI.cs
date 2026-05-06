using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Examples
{
	// Token: 0x020000D6 RID: 214
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_examples_1_1_turn_based_a_i.php")]
	public class TurnBasedAI : VersionedMonoBehaviour
	{
		// Token: 0x0600095C RID: 2396 RVA: 0x0003CE2F File Offset: 0x0003B02F
		private void Start()
		{
			this.blocker.BlockAtCurrentPosition();
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0003CE3C File Offset: 0x0003B03C
		protected override void Awake()
		{
			base.Awake();
			this.traversalProvider = new BlockManager.TraversalProvider(this.blockManager, BlockManager.BlockMode.AllExceptSelector, new List<SingleNodeBlocker> { this.blocker });
		}

		// Token: 0x04000595 RID: 1429
		public int movementPoints = 2;

		// Token: 0x04000596 RID: 1430
		public BlockManager blockManager;

		// Token: 0x04000597 RID: 1431
		public SingleNodeBlocker blocker;

		// Token: 0x04000598 RID: 1432
		public GraphNode targetNode;

		// Token: 0x04000599 RID: 1433
		public BlockManager.TraversalProvider traversalProvider;
	}
}

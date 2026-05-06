using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007F RID: 127
	[Obsolete("Use AstarPath.navmeshUpdates instead. You can safely remove this component.")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_tile_handler_helper.php")]
	public class TileHandlerHelper : VersionedMonoBehaviour
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00027366 File Offset: 0x00025566
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00027377 File Offset: 0x00025577
		public float updateInterval
		{
			get
			{
				return AstarPath.active.navmeshUpdates.updateInterval;
			}
			set
			{
				AstarPath.active.navmeshUpdates.updateInterval = value;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00027389 File Offset: 0x00025589
		[Obsolete("All navmesh/recast graphs now use navmesh cutting")]
		public void UseSpecifiedHandler(TileHandler newHandler)
		{
			throw new Exception("All navmesh/recast graphs now use navmesh cutting");
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00027395 File Offset: 0x00025595
		public void DiscardPending()
		{
			AstarPath.active.navmeshUpdates.DiscardPending();
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000273A6 File Offset: 0x000255A6
		public void ForceUpdate()
		{
			AstarPath.active.navmeshUpdates.ForceUpdate();
		}
	}
}

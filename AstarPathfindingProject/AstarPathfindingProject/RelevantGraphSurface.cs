using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007E RID: 126
	[AddComponentMenu("Pathfinding/Navmesh/RelevantGraphSurface")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_relevant_graph_surface.php")]
	public class RelevantGraphSurface : VersionedMonoBehaviour
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00027113 File Offset: 0x00025313
		public Vector3 Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0002711B File Offset: 0x0002531B
		public RelevantGraphSurface Next
		{
			get
			{
				return this.next;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00027123 File Offset: 0x00025323
		public RelevantGraphSurface Prev
		{
			get
			{
				return this.prev;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0002712B File Offset: 0x0002532B
		public static RelevantGraphSurface Root
		{
			get
			{
				return RelevantGraphSurface.root;
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00027132 File Offset: 0x00025332
		public void UpdatePosition()
		{
			this.position = base.transform.position;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00027145 File Offset: 0x00025345
		private void OnEnable()
		{
			this.UpdatePosition();
			if (RelevantGraphSurface.root == null)
			{
				RelevantGraphSurface.root = this;
				return;
			}
			this.next = RelevantGraphSurface.root;
			RelevantGraphSurface.root.prev = this;
			RelevantGraphSurface.root = this;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00027180 File Offset: 0x00025380
		private void OnDisable()
		{
			if (RelevantGraphSurface.root == this)
			{
				RelevantGraphSurface.root = this.next;
				if (RelevantGraphSurface.root != null)
				{
					RelevantGraphSurface.root.prev = null;
				}
			}
			else
			{
				if (this.prev != null)
				{
					this.prev.next = this.next;
				}
				if (this.next != null)
				{
					this.next.prev = this.prev;
				}
			}
			this.prev = null;
			this.next = null;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0002720C File Offset: 0x0002540C
		public static void UpdateAllPositions()
		{
			RelevantGraphSurface relevantGraphSurface = RelevantGraphSurface.root;
			while (relevantGraphSurface != null)
			{
				relevantGraphSurface.UpdatePosition();
				relevantGraphSurface = relevantGraphSurface.Next;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00027238 File Offset: 0x00025438
		public static void FindAllGraphSurfaces()
		{
			RelevantGraphSurface[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(RelevantGraphSurface)) as RelevantGraphSurface[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDisable();
				array[i].OnEnable();
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00027278 File Offset: 0x00025478
		public void OnDrawGizmos()
		{
			Gizmos.color = new Color(0.22352941f, 0.827451f, 0.18039216f, 0.4f);
			Gizmos.DrawLine(base.transform.position - Vector3.up * this.maxRange, base.transform.position + Vector3.up * this.maxRange);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000272E8 File Offset: 0x000254E8
		public void OnDrawGizmosSelected()
		{
			Gizmos.color = new Color(0.22352941f, 0.827451f, 0.18039216f);
			Gizmos.DrawLine(base.transform.position - Vector3.up * this.maxRange, base.transform.position + Vector3.up * this.maxRange);
		}

		// Token: 0x040003CA RID: 970
		private static RelevantGraphSurface root;

		// Token: 0x040003CB RID: 971
		public float maxRange = 1f;

		// Token: 0x040003CC RID: 972
		private RelevantGraphSurface prev;

		// Token: 0x040003CD RID: 973
		private RelevantGraphSurface next;

		// Token: 0x040003CE RID: 974
		private Vector3 position;
	}
}

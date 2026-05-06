using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000039 RID: 57
	[ExecuteInEditMode]
	public abstract class GraphModifier : VersionedMonoBehaviour
	{
		// Token: 0x06000281 RID: 641 RVA: 0x0000E678 File Offset: 0x0000C878
		protected static List<T> GetModifiersOfType<T>() where T : GraphModifier
		{
			GraphModifier graphModifier = GraphModifier.root;
			List<T> list = new List<T>();
			while (graphModifier != null)
			{
				T t = graphModifier as T;
				if (t != null)
				{
					list.Add(t);
				}
				graphModifier = graphModifier.next;
			}
			return list;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		public static void FindAllModifiers()
		{
			GraphModifier[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GraphModifier)) as GraphModifier[];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].enabled)
				{
					array[i].OnEnable();
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000E70C File Offset: 0x0000C90C
		public static void TriggerEvent(GraphModifier.EventType type)
		{
			if (!Application.isPlaying)
			{
				GraphModifier.FindAllModifiers();
			}
			GraphModifier graphModifier = GraphModifier.root;
			if (type <= GraphModifier.EventType.PreUpdate)
			{
				switch (type)
				{
				case GraphModifier.EventType.PostScan:
					while (graphModifier != null)
					{
						graphModifier.OnPostScan();
						graphModifier = graphModifier.next;
					}
					return;
				case GraphModifier.EventType.PreScan:
					while (graphModifier != null)
					{
						graphModifier.OnPreScan();
						graphModifier = graphModifier.next;
					}
					return;
				case (GraphModifier.EventType)3:
					break;
				case GraphModifier.EventType.LatePostScan:
					while (graphModifier != null)
					{
						graphModifier.OnLatePostScan();
						graphModifier = graphModifier.next;
					}
					return;
				default:
					if (type != GraphModifier.EventType.PreUpdate)
					{
						return;
					}
					while (graphModifier != null)
					{
						graphModifier.OnGraphsPreUpdate();
						graphModifier = graphModifier.next;
					}
					return;
				}
			}
			else
			{
				if (type == GraphModifier.EventType.PostUpdate)
				{
					while (graphModifier != null)
					{
						graphModifier.OnGraphsPostUpdate();
						graphModifier = graphModifier.next;
					}
					return;
				}
				if (type != GraphModifier.EventType.PostCacheLoad)
				{
					return;
				}
				while (graphModifier != null)
				{
					graphModifier.OnPostCacheLoad();
					graphModifier = graphModifier.next;
				}
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000E7E3 File Offset: 0x0000C9E3
		protected virtual void OnEnable()
		{
			this.RemoveFromLinkedList();
			this.AddToLinkedList();
			this.ConfigureUniqueID();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000E7F7 File Offset: 0x0000C9F7
		protected virtual void OnDisable()
		{
			this.RemoveFromLinkedList();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000E7FF File Offset: 0x0000C9FF
		protected override void Awake()
		{
			base.Awake();
			this.ConfigureUniqueID();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000E810 File Offset: 0x0000CA10
		private void ConfigureUniqueID()
		{
			GraphModifier graphModifier;
			if (GraphModifier.usedIDs.TryGetValue(this.uniqueID, out graphModifier) && graphModifier != this)
			{
				this.Reset();
			}
			GraphModifier.usedIDs[this.uniqueID] = this;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000E851 File Offset: 0x0000CA51
		private void AddToLinkedList()
		{
			if (GraphModifier.root == null)
			{
				GraphModifier.root = this;
				return;
			}
			this.next = GraphModifier.root;
			GraphModifier.root.prev = this;
			GraphModifier.root = this;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000E884 File Offset: 0x0000CA84
		private void RemoveFromLinkedList()
		{
			if (GraphModifier.root == this)
			{
				GraphModifier.root = this.next;
				if (GraphModifier.root != null)
				{
					GraphModifier.root.prev = null;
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

		// Token: 0x0600028A RID: 650 RVA: 0x0000E90F File Offset: 0x0000CB0F
		protected virtual void OnDestroy()
		{
			GraphModifier.usedIDs.Remove(this.uniqueID);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000E922 File Offset: 0x0000CB22
		public virtual void OnPostScan()
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000E924 File Offset: 0x0000CB24
		public virtual void OnPreScan()
		{
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000E926 File Offset: 0x0000CB26
		public virtual void OnLatePostScan()
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000E928 File Offset: 0x0000CB28
		public virtual void OnPostCacheLoad()
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000E92A File Offset: 0x0000CB2A
		public virtual void OnGraphsPreUpdate()
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000E92C File Offset: 0x0000CB2C
		public virtual void OnGraphsPostUpdate()
		{
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E930 File Offset: 0x0000CB30
		protected override void Reset()
		{
			base.Reset();
			ulong num = (ulong)((long)global::UnityEngine.Random.Range(0, int.MaxValue));
			ulong num2 = (ulong)((ulong)((long)global::UnityEngine.Random.Range(0, int.MaxValue)) << 32);
			this.uniqueID = num | num2;
			GraphModifier.usedIDs[this.uniqueID] = this;
		}

		// Token: 0x040001BA RID: 442
		private static GraphModifier root;

		// Token: 0x040001BB RID: 443
		private GraphModifier prev;

		// Token: 0x040001BC RID: 444
		private GraphModifier next;

		// Token: 0x040001BD RID: 445
		[SerializeField]
		[HideInInspector]
		protected ulong uniqueID;

		// Token: 0x040001BE RID: 446
		protected static Dictionary<ulong, GraphModifier> usedIDs = new Dictionary<ulong, GraphModifier>();

		// Token: 0x020000F4 RID: 244
		public enum EventType
		{
			// Token: 0x04000611 RID: 1553
			PostScan = 1,
			// Token: 0x04000612 RID: 1554
			PreScan,
			// Token: 0x04000613 RID: 1555
			LatePostScan = 4,
			// Token: 0x04000614 RID: 1556
			PreUpdate = 8,
			// Token: 0x04000615 RID: 1557
			PostUpdate = 16,
			// Token: 0x04000616 RID: 1558
			PostCacheLoad = 32
		}
	}
}

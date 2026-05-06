using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007B RID: 123
	public abstract class NavmeshClipper : VersionedMonoBehaviour
	{
		// Token: 0x06000639 RID: 1593 RVA: 0x00026216 File Offset: 0x00024416
		public static void AddEnableCallback(Action<NavmeshClipper> onEnable, Action<NavmeshClipper> onDisable)
		{
			NavmeshClipper.OnEnableCallback = (Action<NavmeshClipper>)Delegate.Combine(NavmeshClipper.OnEnableCallback, onEnable);
			NavmeshClipper.OnDisableCallback = (Action<NavmeshClipper>)Delegate.Combine(NavmeshClipper.OnDisableCallback, onDisable);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00026242 File Offset: 0x00024442
		public static void RemoveEnableCallback(Action<NavmeshClipper> onEnable, Action<NavmeshClipper> onDisable)
		{
			NavmeshClipper.OnEnableCallback = (Action<NavmeshClipper>)Delegate.Remove(NavmeshClipper.OnEnableCallback, onEnable);
			NavmeshClipper.OnDisableCallback = (Action<NavmeshClipper>)Delegate.Remove(NavmeshClipper.OnDisableCallback, onDisable);
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0002626E File Offset: 0x0002446E
		public static List<NavmeshClipper> allEnabled
		{
			get
			{
				return NavmeshClipper.all;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00026275 File Offset: 0x00024475
		protected virtual void OnEnable()
		{
			if (NavmeshClipper.OnEnableCallback != null)
			{
				NavmeshClipper.OnEnableCallback(this);
			}
			this.listIndex = NavmeshClipper.all.Count;
			NavmeshClipper.all.Add(this);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x000262A4 File Offset: 0x000244A4
		protected virtual void OnDisable()
		{
			NavmeshClipper.all[this.listIndex] = NavmeshClipper.all[NavmeshClipper.all.Count - 1];
			NavmeshClipper.all[this.listIndex].listIndex = this.listIndex;
			NavmeshClipper.all.RemoveAt(NavmeshClipper.all.Count - 1);
			this.listIndex = -1;
			if (NavmeshClipper.OnDisableCallback != null)
			{
				NavmeshClipper.OnDisableCallback(this);
			}
		}

		// Token: 0x0600063E RID: 1598
		internal abstract void NotifyUpdated();

		// Token: 0x0600063F RID: 1599
		public abstract Rect GetBounds(GraphTransform transform);

		// Token: 0x06000640 RID: 1600
		public abstract bool RequiresUpdate();

		// Token: 0x06000641 RID: 1601
		public abstract void ForceUpdate();

		// Token: 0x040003AE RID: 942
		private static Action<NavmeshClipper> OnEnableCallback;

		// Token: 0x040003AF RID: 943
		private static Action<NavmeshClipper> OnDisableCallback;

		// Token: 0x040003B0 RID: 944
		private static readonly List<NavmeshClipper> all = new List<NavmeshClipper>();

		// Token: 0x040003B1 RID: 945
		private int listIndex = -1;

		// Token: 0x040003B2 RID: 946
		public GraphMask graphMask = GraphMask.everything;
	}
}

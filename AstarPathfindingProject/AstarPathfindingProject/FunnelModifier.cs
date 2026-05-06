using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000072 RID: 114
	[AddComponentMenu("Pathfinding/Modifiers/Funnel")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_funnel_modifier.php")]
	[Serializable]
	public class FunnelModifier : MonoModifier
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00023F25 File Offset: 0x00022125
		public override int Order
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00023F2C File Offset: 0x0002212C
		public override void Apply(Path p)
		{
			if (p.path == null || p.path.Count == 0 || p.vectorPath == null || p.vectorPath.Count == 0)
			{
				return;
			}
			List<Vector3> list = ListPool<Vector3>.Claim();
			List<Funnel.PathPart> list2 = Funnel.SplitIntoParts(p);
			if (list2.Count == 0)
			{
				return;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				Funnel.PathPart pathPart = list2[i];
				if (!pathPart.isLink)
				{
					Funnel.FunnelPortals funnelPortals = Funnel.ConstructFunnelPortals(p.path, pathPart);
					List<Vector3> list3 = Funnel.Calculate(funnelPortals, this.unwrap, this.splitAtEveryPortal);
					list.AddRange(list3);
					ListPool<Vector3>.Release(ref funnelPortals.left);
					ListPool<Vector3>.Release(ref funnelPortals.right);
					ListPool<Vector3>.Release(ref list3);
				}
				else
				{
					if (i == 0 || list2[i - 1].isLink)
					{
						list.Add(pathPart.startPoint);
					}
					if (i == list2.Count - 1 || list2[i + 1].isLink)
					{
						list.Add(pathPart.endPoint);
					}
				}
			}
			ListPool<Funnel.PathPart>.Release(ref list2);
			ListPool<Vector3>.Release(ref p.vectorPath);
			p.vectorPath = list;
		}

		// Token: 0x04000376 RID: 886
		public bool unwrap = true;

		// Token: 0x04000377 RID: 887
		public bool splitAtEveryPortal;
	}
}

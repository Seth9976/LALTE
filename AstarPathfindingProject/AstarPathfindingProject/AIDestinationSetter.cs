using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000003 RID: 3
	[UniqueComponent(tag = "ai.destination")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_a_i_destination_setter.php")]
	public class AIDestinationSetter : VersionedMonoBehaviour
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00003312 File Offset: 0x00001512
		private void OnEnable()
		{
			this.ai = base.GetComponent<IAstarAI>();
			if (this.ai != null)
			{
				IAstarAI astarAI = this.ai;
				astarAI.onSearchPath = (Action)Delegate.Combine(astarAI.onSearchPath, new Action(this.Update));
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000334F File Offset: 0x0000154F
		private void OnDisable()
		{
			if (this.ai != null)
			{
				IAstarAI astarAI = this.ai;
				astarAI.onSearchPath = (Action)Delegate.Remove(astarAI.onSearchPath, new Action(this.Update));
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003380 File Offset: 0x00001580
		private void Update()
		{
			if (this.target != null && this.ai != null)
			{
				this.ai.destination = this.target.position;
			}
		}

		// Token: 0x0400003D RID: 61
		public Transform target;

		// Token: 0x0400003E RID: 62
		private IAstarAI ai;
	}
}

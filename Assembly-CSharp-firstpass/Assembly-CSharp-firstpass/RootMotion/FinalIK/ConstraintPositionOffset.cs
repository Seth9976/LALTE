using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001A8 RID: 424
	[Serializable]
	public class ConstraintPositionOffset : Constraint
	{
		// Token: 0x06000B76 RID: 2934 RVA: 0x0000E590 File Offset: 0x0000C790
		public override void UpdateConstraint()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.isValid)
			{
				return;
			}
			if (!this.initiated)
			{
				this.defaultLocalPosition = this.transform.localPosition;
				this.lastLocalPosition = this.transform.localPosition;
				this.initiated = true;
			}
			if (this.positionChanged)
			{
				this.defaultLocalPosition = this.transform.localPosition;
			}
			this.transform.localPosition = this.defaultLocalPosition;
			this.transform.position += this.offset * this.weight;
			this.lastLocalPosition = this.transform.localPosition;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0000E647 File Offset: 0x0000C847
		public ConstraintPositionOffset()
		{
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0000E64F File Offset: 0x0000C84F
		public ConstraintPositionOffset(Transform transform)
		{
			this.transform = transform;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0000E65E File Offset: 0x0000C85E
		private bool positionChanged
		{
			get
			{
				return this.transform.localPosition != this.lastLocalPosition;
			}
		}

		// Token: 0x040007DC RID: 2012
		public Vector3 offset;

		// Token: 0x040007DD RID: 2013
		private Vector3 defaultLocalPosition;

		// Token: 0x040007DE RID: 2014
		private Vector3 lastLocalPosition;

		// Token: 0x040007DF RID: 2015
		private bool initiated;
	}
}

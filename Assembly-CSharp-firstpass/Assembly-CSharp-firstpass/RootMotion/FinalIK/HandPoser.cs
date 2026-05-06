using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E4 RID: 484
	public class HandPoser : Poser
	{
		// Token: 0x06000E6A RID: 3690 RVA: 0x00022DEC File Offset: 0x00020FEC
		public override void AutoMapping()
		{
			if (this.poseRoot == null)
			{
				this.poseChildren = new Transform[0];
			}
			else
			{
				this.poseChildren = this.poseRoot.GetComponentsInChildren<Transform>();
			}
			this._poseRoot = this.poseRoot;
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00022E27 File Offset: 0x00021027
		protected override void InitiatePoser()
		{
			this.children = base.GetComponentsInChildren<Transform>();
			this.StoreDefaultState();
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00022E3C File Offset: 0x0002103C
		protected override void FixPoserTransforms()
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				this.children[i].localPosition = this.defaultLocalPositions[i];
				this.children[i].localRotation = this.defaultLocalRotations[i];
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00022E90 File Offset: 0x00021090
		protected override void UpdatePoser()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.localPositionWeight <= 0f && this.localRotationWeight <= 0f)
			{
				return;
			}
			if (this._poseRoot != this.poseRoot)
			{
				this.AutoMapping();
			}
			if (this.poseRoot == null)
			{
				return;
			}
			if (this.children.Length != this.poseChildren.Length)
			{
				Warning.Log("Number of children does not match with the pose", base.transform, false);
				return;
			}
			float num = this.localRotationWeight * this.weight;
			float num2 = this.localPositionWeight * this.weight;
			for (int i = 0; i < this.children.Length; i++)
			{
				if (this.children[i] != base.transform)
				{
					this.children[i].localRotation = Quaternion.Lerp(this.children[i].localRotation, this.poseChildren[i].localRotation, num);
					this.children[i].localPosition = Vector3.Lerp(this.children[i].localPosition, this.poseChildren[i].localPosition, num2);
				}
			}
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00022FB0 File Offset: 0x000211B0
		protected void StoreDefaultState()
		{
			this.defaultLocalPositions = new Vector3[this.children.Length];
			this.defaultLocalRotations = new Quaternion[this.children.Length];
			for (int i = 0; i < this.children.Length; i++)
			{
				this.defaultLocalPositions[i] = this.children[i].localPosition;
				this.defaultLocalRotations[i] = this.children[i].localRotation;
			}
		}

		// Token: 0x04000A1E RID: 2590
		protected Transform[] children;

		// Token: 0x04000A1F RID: 2591
		private Transform _poseRoot;

		// Token: 0x04000A20 RID: 2592
		private Transform[] poseChildren;

		// Token: 0x04000A21 RID: 2593
		private Vector3[] defaultLocalPositions;

		// Token: 0x04000A22 RID: 2594
		private Quaternion[] defaultLocalRotations;
	}
}

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FSpine
{
	// Token: 0x02000211 RID: 529
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/FSpine Bone Connector")]
	public class FSpineBoneConnector : MonoBehaviour, IDropHandler, IEventSystemHandler, IFHierarchyIcon
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0003008E File Offset: 0x0002E28E
		public string EditorIconPath
		{
			get
			{
				return "Spine Animator/Spine Bone Connector Icon";
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00030095 File Offset: 0x0002E295
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00030098 File Offset: 0x0002E298
		private void Start()
		{
			if (!this.TargetBone)
			{
				Debug.LogError("No target bone in " + base.name + " for Spine Bone Connector Component!");
				global::UnityEngine.Object.Destroy(this);
			}
			if (this.TargetSpineAnimator)
			{
				this.TargetSpineAnimator.AddConnector(this);
			}
			else
			{
				Debug.LogError("No target SpineAnimator in " + base.name + " for Spine Bone Connector Component!");
				global::UnityEngine.Object.Destroy(this);
			}
			if (!this.PositionAnimated)
			{
				this.animatorStatePosition = this.TargetBone.InverseTransformVector(base.transform.position - this.TargetBone.position);
			}
			if (!this.RotationAnimated)
			{
				this.animatorStateRotation = base.transform.localRotation;
			}
			this.targetBoneStateRotation = this.TargetBone.localRotation;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0003016C File Offset: 0x0002E36C
		internal void RememberAnimatorState()
		{
			if (this.PositionAnimated)
			{
				this.animatorStatePosition = this.TargetBone.InverseTransformVector(base.transform.position - this.TargetBone.position);
			}
			if (this.RotationAnimated)
			{
				this.animatorStateRotation = base.transform.localRotation;
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000301C8 File Offset: 0x0002E3C8
		internal void RefreshAnimatorState()
		{
			if (!base.enabled)
			{
				return;
			}
			base.transform.position = this.TargetBone.position + this.TargetBone.TransformVector(this.animatorStatePosition);
			base.transform.rotation = this.TargetBone.rotation * (this.animatorStateRotation * (this.Mirror ? this.targetBoneStateRotation : Quaternion.Inverse(this.targetBoneStateRotation))) * Quaternion.Euler(this.RotationCorrection);
		}

		// Token: 0x04000B40 RID: 2880
		[Space(5f)]
		public FSpineAnimator TargetSpineAnimator;

		// Token: 0x04000B41 RID: 2881
		public Transform TargetBone;

		// Token: 0x04000B42 RID: 2882
		[Space(3f)]
		[FPD_Width(130)]
		public bool PositionAnimated;

		// Token: 0x04000B43 RID: 2883
		[FPD_Width(130)]
		public bool RotationAnimated = true;

		// Token: 0x04000B44 RID: 2884
		[Space(3f)]
		public Vector3 RotationCorrection;

		// Token: 0x04000B45 RID: 2885
		public bool Mirror;

		// Token: 0x04000B46 RID: 2886
		private Vector3 animatorStatePosition;

		// Token: 0x04000B47 RID: 2887
		private Quaternion animatorStateRotation;

		// Token: 0x04000B48 RID: 2888
		private Quaternion targetBoneStateRotation;
	}
}

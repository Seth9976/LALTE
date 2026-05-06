using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001DC RID: 476
	public class TwistRelaxer : MonoBehaviour
	{
		// Token: 0x06000DD9 RID: 3545 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		public void Relax()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			Quaternion quaternion = base.transform.rotation;
			Quaternion quaternion2 = Quaternion.AngleAxis(this.twistAngleOffset, quaternion * this.twistAxis);
			quaternion = quaternion2 * quaternion;
			Vector3 vector = quaternion2 * this.parent.rotation * this.axisRelativeToParentDefault;
			Vector3 vector2 = quaternion2 * this.child.rotation * this.axisRelativeToChildDefault;
			Vector3 vector3 = Vector3.Slerp(vector, vector2, this.parentChildCrossfade);
			vector3 = Quaternion.Inverse(Quaternion.LookRotation(quaternion * this.axis, quaternion * this.twistAxis)) * vector3;
			float num = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
			Quaternion rotation = this.child.rotation;
			base.transform.rotation = Quaternion.AngleAxis(num * this.weight, quaternion * this.twistAxis) * quaternion;
			this.child.rotation = rotation;
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0001F8E8 File Offset: 0x0001DAE8
		private void Start()
		{
			if (this.parent == null)
			{
				this.parent = base.transform.parent;
			}
			if (this.child == null)
			{
				if (base.transform.childCount == 0)
				{
					Transform[] componentsInChildren = this.parent.GetComponentsInChildren<Transform>();
					for (int i = 1; i < componentsInChildren.Length; i++)
					{
						if (componentsInChildren[i] != base.transform)
						{
							this.child = componentsInChildren[i];
							break;
						}
					}
				}
				else
				{
					this.child = base.transform.GetChild(0);
				}
			}
			this.twistAxis = base.transform.InverseTransformDirection(this.child.position - base.transform.position);
			this.axis = new Vector3(this.twistAxis.y, this.twistAxis.z, this.twistAxis.x);
			Vector3 vector = base.transform.rotation * this.axis;
			this.axisRelativeToParentDefault = Quaternion.Inverse(this.parent.rotation) * vector;
			this.axisRelativeToChildDefault = Quaternion.Inverse(this.child.rotation) * vector;
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(iksolver.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostUpdate));
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0001FA59 File Offset: 0x0001DC59
		private void OnPostUpdate()
		{
			if (this.ik != null)
			{
				this.Relax();
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0001FA6F File Offset: 0x0001DC6F
		private void LateUpdate()
		{
			if (this.ik == null)
			{
				this.Relax();
			}
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0001FA85 File Offset: 0x0001DC85
		private void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iksolver.OnPostUpdate, new IKSolver.UpdateDelegate(this.OnPostUpdate));
			}
		}

		// Token: 0x040009BB RID: 2491
		public IK ik;

		// Token: 0x040009BC RID: 2492
		[Tooltip("If this is the forearm roll bone, the parent should be the forearm bone. If null, will be found automatically.")]
		public Transform parent;

		// Token: 0x040009BD RID: 2493
		[Tooltip("If this is the forearm roll bone, the child should be the hand bone. If null, will attempt to find automatically. Assign the hand manually if the hand bone is not a child of the roll bone.")]
		public Transform child;

		// Token: 0x040009BE RID: 2494
		[Tooltip("The weight of relaxing the twist of this Transform")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x040009BF RID: 2495
		[Tooltip("If 0.5, this Transform will be twisted half way from parent to child. If 1, the twist angle will be locked to the child and will rotate with along with it.")]
		[Range(0f, 1f)]
		public float parentChildCrossfade = 0.5f;

		// Token: 0x040009C0 RID: 2496
		[Tooltip("Rotation offset around the twist axis.")]
		[Range(-180f, 180f)]
		public float twistAngleOffset;

		// Token: 0x040009C1 RID: 2497
		private Vector3 twistAxis = Vector3.right;

		// Token: 0x040009C2 RID: 2498
		private Vector3 axis = Vector3.forward;

		// Token: 0x040009C3 RID: 2499
		private Vector3 axisRelativeToParentDefault;

		// Token: 0x040009C4 RID: 2500
		private Vector3 axisRelativeToChildDefault;
	}
}

using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E3 RID: 483
	public class GenericPoser : Poser
	{
		// Token: 0x06000E63 RID: 3683 RVA: 0x00022C20 File Offset: 0x00020E20
		[ContextMenu("Auto-Mapping")]
		public override void AutoMapping()
		{
			if (this.poseRoot == null)
			{
				this.maps = new GenericPoser.Map[0];
				return;
			}
			this.maps = new GenericPoser.Map[0];
			Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
			Transform[] componentsInChildren2 = this.poseRoot.GetComponentsInChildren<Transform>();
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				Transform targetNamed = this.GetTargetNamed(componentsInChildren[i].name, componentsInChildren2);
				if (targetNamed != null)
				{
					Array.Resize<GenericPoser.Map>(ref this.maps, this.maps.Length + 1);
					this.maps[this.maps.Length - 1] = new GenericPoser.Map(componentsInChildren[i], targetNamed);
				}
			}
			this.StoreDefaultState();
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00022CC8 File Offset: 0x00020EC8
		protected override void InitiatePoser()
		{
			this.StoreDefaultState();
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00022CD0 File Offset: 0x00020ED0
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
			if (this.poseRoot == null)
			{
				return;
			}
			float num = this.localRotationWeight * this.weight;
			float num2 = this.localPositionWeight * this.weight;
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].Update(num, num2);
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00022D54 File Offset: 0x00020F54
		protected override void FixPoserTransforms()
		{
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].FixTransform();
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00022D84 File Offset: 0x00020F84
		private void StoreDefaultState()
		{
			for (int i = 0; i < this.maps.Length; i++)
			{
				this.maps[i].StoreDefaultState();
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00022DB4 File Offset: 0x00020FB4
		private Transform GetTargetNamed(string tName, Transform[] array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].name == tName)
				{
					return array[i];
				}
			}
			return null;
		}

		// Token: 0x04000A1D RID: 2589
		public GenericPoser.Map[] maps;

		// Token: 0x02000290 RID: 656
		[Serializable]
		public class Map
		{
			// Token: 0x060012A9 RID: 4777 RVA: 0x00037C58 File Offset: 0x00035E58
			public Map(Transform bone, Transform target)
			{
				this.bone = bone;
				this.target = target;
				this.StoreDefaultState();
			}

			// Token: 0x060012AA RID: 4778 RVA: 0x00037C74 File Offset: 0x00035E74
			public void StoreDefaultState()
			{
				this.defaultLocalPosition = this.bone.localPosition;
				this.defaultLocalRotation = this.bone.localRotation;
			}

			// Token: 0x060012AB RID: 4779 RVA: 0x00037C98 File Offset: 0x00035E98
			public void FixTransform()
			{
				this.bone.localPosition = this.defaultLocalPosition;
				this.bone.localRotation = this.defaultLocalRotation;
			}

			// Token: 0x060012AC RID: 4780 RVA: 0x00037CBC File Offset: 0x00035EBC
			public void Update(float localRotationWeight, float localPositionWeight)
			{
				this.bone.localRotation = Quaternion.Lerp(this.bone.localRotation, this.target.localRotation, localRotationWeight);
				this.bone.localPosition = Vector3.Lerp(this.bone.localPosition, this.target.localPosition, localPositionWeight);
			}

			// Token: 0x04000CF9 RID: 3321
			public Transform bone;

			// Token: 0x04000CFA RID: 3322
			public Transform target;

			// Token: 0x04000CFB RID: 3323
			private Vector3 defaultLocalPosition;

			// Token: 0x04000CFC RID: 3324
			private Quaternion defaultLocalRotation;
		}
	}
}

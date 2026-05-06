using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001ED RID: 493
	public class AimPoser : MonoBehaviour
	{
		// Token: 0x06000EC9 RID: 3785 RVA: 0x000249E4 File Offset: 0x00022BE4
		public AimPoser.Pose GetPose(Vector3 localDirection)
		{
			if (this.poses.Length == 0)
			{
				return null;
			}
			for (int i = 0; i < this.poses.Length - 1; i++)
			{
				if (this.poses[i].IsInDirection(localDirection))
				{
					return this.poses[i];
				}
			}
			return this.poses[this.poses.Length - 1];
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00024A3C File Offset: 0x00022C3C
		public void SetPoseActive(AimPoser.Pose pose)
		{
			for (int i = 0; i < this.poses.Length; i++)
			{
				this.poses[i].SetAngleBuffer((this.poses[i] == pose) ? this.angleBuffer : 0f);
			}
		}

		// Token: 0x04000A68 RID: 2664
		public float angleBuffer = 5f;

		// Token: 0x04000A69 RID: 2665
		public AimPoser.Pose[] poses = new AimPoser.Pose[0];

		// Token: 0x02000297 RID: 663
		[Serializable]
		public class Pose
		{
			// Token: 0x060012C7 RID: 4807 RVA: 0x0003834C File Offset: 0x0003654C
			public bool IsInDirection(Vector3 d)
			{
				if (this.direction == Vector3.zero)
				{
					return false;
				}
				if (this.yaw <= 0f || this.pitch <= 0f)
				{
					return false;
				}
				if (this.yaw < 180f)
				{
					Vector3 forward = new Vector3(this.direction.x, 0f, this.direction.z);
					if (forward == Vector3.zero)
					{
						forward = Vector3.forward;
					}
					if (Vector3.Angle(new Vector3(d.x, 0f, d.z), forward) > this.yaw + this.angleBuffer)
					{
						return false;
					}
				}
				if (this.pitch >= 180f)
				{
					return true;
				}
				float num = Vector3.Angle(Vector3.up, this.direction);
				return Mathf.Abs(Vector3.Angle(Vector3.up, d) - num) < this.pitch + this.angleBuffer;
			}

			// Token: 0x060012C8 RID: 4808 RVA: 0x00038439 File Offset: 0x00036639
			public void SetAngleBuffer(float value)
			{
				this.angleBuffer = value;
			}

			// Token: 0x04000D17 RID: 3351
			public bool visualize = true;

			// Token: 0x04000D18 RID: 3352
			public string name;

			// Token: 0x04000D19 RID: 3353
			public Vector3 direction;

			// Token: 0x04000D1A RID: 3354
			public float yaw = 75f;

			// Token: 0x04000D1B RID: 3355
			public float pitch = 45f;

			// Token: 0x04000D1C RID: 3356
			private float angleBuffer;
		}
	}
}

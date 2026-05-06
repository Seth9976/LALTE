using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000192 RID: 402
	[Serializable]
	public class BipedLimbOrientations
	{
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0000A7B1 File Offset: 0x000089B1
		public BipedLimbOrientations(BipedLimbOrientations.LimbOrientation leftArm, BipedLimbOrientations.LimbOrientation rightArm, BipedLimbOrientations.LimbOrientation leftLeg, BipedLimbOrientations.LimbOrientation rightLeg)
		{
			this.leftArm = leftArm;
			this.rightArm = rightArm;
			this.leftLeg = leftLeg;
			this.rightLeg = rightLeg;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0000A7D8 File Offset: 0x000089D8
		public static BipedLimbOrientations UMA
		{
			get
			{
				return new BipedLimbOrientations(new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.forward), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.back), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0000A83C File Offset: 0x00008A3C
		public static BipedLimbOrientations MaxBiped
		{
			get
			{
				return new BipedLimbOrientations(new BipedLimbOrientations.LimbOrientation(Vector3.down, Vector3.down, Vector3.down), new BipedLimbOrientations.LimbOrientation(Vector3.down, Vector3.down, Vector3.up), new BipedLimbOrientations.LimbOrientation(Vector3.up, Vector3.up, Vector3.back), new BipedLimbOrientations.LimbOrientation(Vector3.up, Vector3.up, Vector3.back));
			}
		}

		// Token: 0x0400076C RID: 1900
		public BipedLimbOrientations.LimbOrientation leftArm;

		// Token: 0x0400076D RID: 1901
		public BipedLimbOrientations.LimbOrientation rightArm;

		// Token: 0x0400076E RID: 1902
		public BipedLimbOrientations.LimbOrientation leftLeg;

		// Token: 0x0400076F RID: 1903
		public BipedLimbOrientations.LimbOrientation rightLeg;

		// Token: 0x02000260 RID: 608
		[Serializable]
		public class LimbOrientation
		{
			// Token: 0x06001185 RID: 4485 RVA: 0x00030A8F File Offset: 0x0002EC8F
			public LimbOrientation(Vector3 upperBoneForwardAxis, Vector3 lowerBoneForwardAxis, Vector3 lastBoneLeftAxis)
			{
				this.upperBoneForwardAxis = upperBoneForwardAxis;
				this.lowerBoneForwardAxis = lowerBoneForwardAxis;
				this.lastBoneLeftAxis = lastBoneLeftAxis;
			}

			// Token: 0x04000B7F RID: 2943
			public Vector3 upperBoneForwardAxis;

			// Token: 0x04000B80 RID: 2944
			public Vector3 lowerBoneForwardAxis;

			// Token: 0x04000B81 RID: 2945
			public Vector3 lastBoneLeftAxis;
		}
	}
}

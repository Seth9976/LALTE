using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001CE RID: 462
	[Serializable]
	public class IKSolverArm : IKSolver
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x00017880 File Offset: 0x00015A80
		public override bool IsValid(ref string message)
		{
			if (this.chest.transform == null || this.shoulder.transform == null || this.upperArm.transform == null || this.forearm.transform == null || this.hand.transform == null)
			{
				message = "Please assign all bone slots of the Arm IK solver.";
				return false;
			}
			global::UnityEngine.Object[] array = new Transform[]
			{
				this.chest.transform,
				this.shoulder.transform,
				this.upperArm.transform,
				this.forearm.transform,
				this.hand.transform
			};
			Transform transform = (Transform)Hierarchy.ContainsDuplicate(array);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the ArmIK.";
				return false;
			}
			return true;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0001796C File Offset: 0x00015B6C
		public bool SetChain(Transform chest, Transform shoulder, Transform upperArm, Transform forearm, Transform hand, Transform root)
		{
			this.chest.transform = chest;
			this.shoulder.transform = shoulder;
			this.upperArm.transform = upperArm;
			this.forearm.transform = forearm;
			this.hand.transform = hand;
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000179C5 File Offset: 0x00015BC5
		public override IKSolver.Point[] GetPoints()
		{
			return new IKSolver.Point[] { this.chest, this.shoulder, this.upperArm, this.forearm, this.hand };
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000179FC File Offset: 0x00015BFC
		public override IKSolver.Point GetPoint(Transform transform)
		{
			if (this.chest.transform == transform)
			{
				return this.chest;
			}
			if (this.shoulder.transform == transform)
			{
				return this.shoulder;
			}
			if (this.upperArm.transform == transform)
			{
				return this.upperArm;
			}
			if (this.forearm.transform == transform)
			{
				return this.forearm;
			}
			if (this.hand.transform == transform)
			{
				return this.hand;
			}
			return null;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00017A8C File Offset: 0x00015C8C
		public override void StoreDefaultLocalState()
		{
			this.shoulder.StoreDefaultLocalState();
			this.upperArm.StoreDefaultLocalState();
			this.forearm.StoreDefaultLocalState();
			this.hand.StoreDefaultLocalState();
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00017ABA File Offset: 0x00015CBA
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			this.shoulder.FixTransform();
			this.upperArm.FixTransform();
			this.forearm.FixTransform();
			this.hand.FixTransform();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00017AF1 File Offset: 0x00015CF1
		protected override void OnInitiate()
		{
			this.IKPosition = this.hand.transform.position;
			this.IKRotation = this.hand.transform.rotation;
			this.Read();
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00017B25 File Offset: 0x00015D25
		protected override void OnUpdate()
		{
			this.Read();
			this.Solve();
			this.Write();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00017B39 File Offset: 0x00015D39
		private void Solve()
		{
			this.arm.PreSolve();
			this.arm.ApplyOffsets();
			this.arm.Solve(this.isLeft);
			this.arm.ResetOffsets();
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00017B70 File Offset: 0x00015D70
		private void Read()
		{
			this.arm.IKPosition = this.IKPosition;
			this.arm.positionWeight = this.IKPositionWeight;
			this.arm.IKRotation = this.IKRotation;
			this.arm.rotationWeight = this.IKRotationWeight;
			this.positions[0] = this.root.position;
			this.positions[1] = this.chest.transform.position;
			this.positions[2] = this.shoulder.transform.position;
			this.positions[3] = this.upperArm.transform.position;
			this.positions[4] = this.forearm.transform.position;
			this.positions[5] = this.hand.transform.position;
			this.rotations[0] = this.root.rotation;
			this.rotations[1] = this.chest.transform.rotation;
			this.rotations[2] = this.shoulder.transform.rotation;
			this.rotations[3] = this.upperArm.transform.rotation;
			this.rotations[4] = this.forearm.transform.rotation;
			this.rotations[5] = this.hand.transform.rotation;
			this.arm.Read(this.positions, this.rotations, false, false, true, false, false, 1, 2);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00017D28 File Offset: 0x00015F28
		private void Write()
		{
			this.arm.Write(ref this.positions, ref this.rotations);
			this.shoulder.transform.rotation = this.rotations[2];
			this.upperArm.transform.rotation = this.rotations[3];
			this.forearm.transform.rotation = this.rotations[4];
			this.hand.transform.rotation = this.rotations[5];
			this.forearm.transform.position = this.positions[4];
			this.hand.transform.position = this.positions[5];
		}

		// Token: 0x04000922 RID: 2338
		[Range(0f, 1f)]
		public float IKRotationWeight = 1f;

		// Token: 0x04000923 RID: 2339
		public Quaternion IKRotation = Quaternion.identity;

		// Token: 0x04000924 RID: 2340
		public IKSolver.Point chest = new IKSolver.Point();

		// Token: 0x04000925 RID: 2341
		public IKSolver.Point shoulder = new IKSolver.Point();

		// Token: 0x04000926 RID: 2342
		public IKSolver.Point upperArm = new IKSolver.Point();

		// Token: 0x04000927 RID: 2343
		public IKSolver.Point forearm = new IKSolver.Point();

		// Token: 0x04000928 RID: 2344
		public IKSolver.Point hand = new IKSolver.Point();

		// Token: 0x04000929 RID: 2345
		public bool isLeft;

		// Token: 0x0400092A RID: 2346
		public IKSolverVR.Arm arm = new IKSolverVR.Arm();

		// Token: 0x0400092B RID: 2347
		private Vector3[] positions = new Vector3[6];

		// Token: 0x0400092C RID: 2348
		private Quaternion[] rotations = new Quaternion[6];
	}
}

using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001D7 RID: 471
	[Serializable]
	public class IKSolverLeg : IKSolver
	{
		// Token: 0x06000D74 RID: 3444 RVA: 0x0001B684 File Offset: 0x00019884
		public override bool IsValid(ref string message)
		{
			if (this.pelvis.transform == null || this.thigh.transform == null || this.calf.transform == null || this.foot.transform == null || this.toe.transform == null)
			{
				message = "Please assign all bone slots of the Leg IK solver.";
				return false;
			}
			global::UnityEngine.Object[] array = new Transform[]
			{
				this.pelvis.transform,
				this.thigh.transform,
				this.calf.transform,
				this.foot.transform,
				this.toe.transform
			};
			Transform transform = (Transform)Hierarchy.ContainsDuplicate(array);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in the LegIK.";
				return false;
			}
			return true;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0001B770 File Offset: 0x00019970
		public bool SetChain(Transform pelvis, Transform thigh, Transform calf, Transform foot, Transform toe, Transform root)
		{
			this.pelvis.transform = pelvis;
			this.thigh.transform = thigh;
			this.calf.transform = calf;
			this.foot.transform = foot;
			this.toe.transform = toe;
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0001B7C9 File Offset: 0x000199C9
		public override IKSolver.Point[] GetPoints()
		{
			return new IKSolver.Point[] { this.pelvis, this.thigh, this.calf, this.foot, this.toe };
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0001B800 File Offset: 0x00019A00
		public override IKSolver.Point GetPoint(Transform transform)
		{
			if (this.pelvis.transform == transform)
			{
				return this.pelvis;
			}
			if (this.thigh.transform == transform)
			{
				return this.thigh;
			}
			if (this.calf.transform == transform)
			{
				return this.calf;
			}
			if (this.foot.transform == transform)
			{
				return this.foot;
			}
			if (this.toe.transform == transform)
			{
				return this.toe;
			}
			return null;
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0001B890 File Offset: 0x00019A90
		public override void StoreDefaultLocalState()
		{
			this.thigh.StoreDefaultLocalState();
			this.calf.StoreDefaultLocalState();
			this.foot.StoreDefaultLocalState();
			this.toe.StoreDefaultLocalState();
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0001B8BE File Offset: 0x00019ABE
		public override void FixTransforms()
		{
			if (!base.initiated)
			{
				return;
			}
			this.thigh.FixTransform();
			this.calf.FixTransform();
			this.foot.FixTransform();
			this.toe.FixTransform();
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0001B8F5 File Offset: 0x00019AF5
		protected override void OnInitiate()
		{
			this.IKPosition = this.toe.transform.position;
			this.IKRotation = this.toe.transform.rotation;
			this.Read();
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0001B929 File Offset: 0x00019B29
		protected override void OnUpdate()
		{
			this.Read();
			this.Solve();
			this.Write();
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0001B940 File Offset: 0x00019B40
		private void Solve()
		{
			this.leg.heelPositionOffset += this.heelOffset;
			this.leg.PreSolve();
			this.leg.ApplyOffsets();
			this.leg.Solve(true);
			this.leg.ResetOffsets();
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0001B998 File Offset: 0x00019B98
		private void Read()
		{
			this.leg.IKPosition = this.IKPosition;
			this.leg.positionWeight = this.IKPositionWeight;
			this.leg.IKRotation = this.IKRotation;
			this.leg.rotationWeight = this.IKRotationWeight;
			this.positions[0] = this.root.position;
			this.positions[1] = this.pelvis.transform.position;
			this.positions[2] = this.thigh.transform.position;
			this.positions[3] = this.calf.transform.position;
			this.positions[4] = this.foot.transform.position;
			this.positions[5] = this.toe.transform.position;
			this.rotations[0] = this.root.rotation;
			this.rotations[1] = this.pelvis.transform.rotation;
			this.rotations[2] = this.thigh.transform.rotation;
			this.rotations[3] = this.calf.transform.rotation;
			this.rotations[4] = this.foot.transform.rotation;
			this.rotations[5] = this.toe.transform.rotation;
			this.leg.Read(this.positions, this.rotations, false, false, false, true, true, 1, 2);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0001BB50 File Offset: 0x00019D50
		private void Write()
		{
			this.leg.Write(ref this.positions, ref this.rotations);
			this.thigh.transform.rotation = this.rotations[2];
			this.calf.transform.rotation = this.rotations[3];
			this.foot.transform.rotation = this.rotations[4];
			this.toe.transform.rotation = this.rotations[5];
			this.calf.transform.position = this.positions[3];
			this.foot.transform.position = this.positions[4];
		}

		// Token: 0x04000963 RID: 2403
		[Range(0f, 1f)]
		public float IKRotationWeight = 1f;

		// Token: 0x04000964 RID: 2404
		public Quaternion IKRotation = Quaternion.identity;

		// Token: 0x04000965 RID: 2405
		public IKSolver.Point pelvis = new IKSolver.Point();

		// Token: 0x04000966 RID: 2406
		public IKSolver.Point thigh = new IKSolver.Point();

		// Token: 0x04000967 RID: 2407
		public IKSolver.Point calf = new IKSolver.Point();

		// Token: 0x04000968 RID: 2408
		public IKSolver.Point foot = new IKSolver.Point();

		// Token: 0x04000969 RID: 2409
		public IKSolver.Point toe = new IKSolver.Point();

		// Token: 0x0400096A RID: 2410
		public IKSolverVR.Leg leg = new IKSolverVR.Leg();

		// Token: 0x0400096B RID: 2411
		public Vector3 heelOffset;

		// Token: 0x0400096C RID: 2412
		private Vector3[] positions = new Vector3[6];

		// Token: 0x0400096D RID: 2413
		private Quaternion[] rotations = new Quaternion[6];
	}
}

using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200018E RID: 398
	[Serializable]
	public class BakerTransform
	{
		// Token: 0x06000A8F RID: 2703 RVA: 0x00009BA0 File Offset: 0x00007DA0
		public BakerTransform(Transform transform, Transform root, bool recordPosition, bool isRootNode)
		{
			this.transform = transform;
			this.recordPosition = recordPosition || isRootNode;
			this.isRootNode = isRootNode;
			this.relativePath = string.Empty;
			this.Reset();
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00009BD2 File Offset: 0x00007DD2
		public void SetRelativeSpace(Vector3 position, Quaternion rotation)
		{
			this.relativePosition = position;
			this.relativeRotation = rotation;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00009BE4 File Offset: 0x00007DE4
		public void SetCurves(ref AnimationClip clip)
		{
			if (this.recordPosition)
			{
				clip.SetCurve(this.relativePath, typeof(Transform), "localPosition.x", this.posX);
				clip.SetCurve(this.relativePath, typeof(Transform), "localPosition.y", this.posY);
				clip.SetCurve(this.relativePath, typeof(Transform), "localPosition.z", this.posZ);
			}
			clip.SetCurve(this.relativePath, typeof(Transform), "localRotation.x", this.rotX);
			clip.SetCurve(this.relativePath, typeof(Transform), "localRotation.y", this.rotY);
			clip.SetCurve(this.relativePath, typeof(Transform), "localRotation.z", this.rotZ);
			clip.SetCurve(this.relativePath, typeof(Transform), "localRotation.w", this.rotW);
			if (this.isRootNode)
			{
				this.AddRootMotionCurves(ref clip);
			}
			clip.EnsureQuaternionContinuity();
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00009D00 File Offset: 0x00007F00
		private void AddRootMotionCurves(ref AnimationClip clip)
		{
			if (this.recordPosition)
			{
				clip.SetCurve("", typeof(Animator), "MotionT.x", this.posX);
				clip.SetCurve("", typeof(Animator), "MotionT.y", this.posY);
				clip.SetCurve("", typeof(Animator), "MotionT.z", this.posZ);
			}
			clip.SetCurve("", typeof(Animator), "MotionQ.x", this.rotX);
			clip.SetCurve("", typeof(Animator), "MotionQ.y", this.rotY);
			clip.SetCurve("", typeof(Animator), "MotionQ.z", this.rotZ);
			clip.SetCurve("", typeof(Animator), "MotionQ.w", this.rotW);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00009DFC File Offset: 0x00007FFC
		public void Reset()
		{
			this.posX = new AnimationCurve();
			this.posY = new AnimationCurve();
			this.posZ = new AnimationCurve();
			this.rotX = new AnimationCurve();
			this.rotY = new AnimationCurve();
			this.rotZ = new AnimationCurve();
			this.rotW = new AnimationCurve();
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00009E58 File Offset: 0x00008058
		public void ReduceKeyframes(float maxError)
		{
			BakerUtilities.ReduceKeyframes(this.rotX, maxError);
			BakerUtilities.ReduceKeyframes(this.rotY, maxError);
			BakerUtilities.ReduceKeyframes(this.rotZ, maxError);
			BakerUtilities.ReduceKeyframes(this.rotW, maxError);
			BakerUtilities.ReduceKeyframes(this.posX, maxError);
			BakerUtilities.ReduceKeyframes(this.posY, maxError);
			BakerUtilities.ReduceKeyframes(this.posZ, maxError);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00009EBC File Offset: 0x000080BC
		public void SetKeyframes(float time)
		{
			if (this.recordPosition)
			{
				Vector3 vector = this.transform.localPosition;
				if (this.isRootNode)
				{
					vector = this.transform.position - this.relativePosition;
				}
				this.posX.AddKey(time, vector.x);
				this.posY.AddKey(time, vector.y);
				this.posZ.AddKey(time, vector.z);
			}
			Quaternion quaternion = this.transform.localRotation;
			if (this.isRootNode)
			{
				quaternion = Quaternion.Inverse(this.relativeRotation) * this.transform.rotation;
			}
			this.rotX.AddKey(time, quaternion.x);
			this.rotY.AddKey(time, quaternion.y);
			this.rotZ.AddKey(time, quaternion.z);
			this.rotW.AddKey(time, quaternion.w);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00009FB4 File Offset: 0x000081B4
		public void AddLoopFrame(float time)
		{
			if (this.recordPosition && !this.isRootNode)
			{
				this.posX.AddKey(time, this.posX.keys[0].value);
				this.posY.AddKey(time, this.posY.keys[0].value);
				this.posZ.AddKey(time, this.posZ.keys[0].value);
			}
			this.rotX.AddKey(time, this.rotX.keys[0].value);
			this.rotY.AddKey(time, this.rotY.keys[0].value);
			this.rotZ.AddKey(time, this.rotZ.keys[0].value);
			this.rotW.AddKey(time, this.rotW.keys[0].value);
		}

		// Token: 0x0400074B RID: 1867
		public Transform transform;

		// Token: 0x0400074C RID: 1868
		public AnimationCurve posX;

		// Token: 0x0400074D RID: 1869
		public AnimationCurve posY;

		// Token: 0x0400074E RID: 1870
		public AnimationCurve posZ;

		// Token: 0x0400074F RID: 1871
		public AnimationCurve rotX;

		// Token: 0x04000750 RID: 1872
		public AnimationCurve rotY;

		// Token: 0x04000751 RID: 1873
		public AnimationCurve rotZ;

		// Token: 0x04000752 RID: 1874
		public AnimationCurve rotW;

		// Token: 0x04000753 RID: 1875
		private string relativePath;

		// Token: 0x04000754 RID: 1876
		private bool recordPosition;

		// Token: 0x04000755 RID: 1877
		private Vector3 relativePosition;

		// Token: 0x04000756 RID: 1878
		private bool isRootNode;

		// Token: 0x04000757 RID: 1879
		private Quaternion relativeRotation;
	}
}

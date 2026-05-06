using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200018C RID: 396
	[Serializable]
	public class BakerHumanoidQT
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x00009180 File Offset: 0x00007380
		public BakerHumanoidQT(string name)
		{
			this.Qx = name + "Q.x";
			this.Qy = name + "Q.y";
			this.Qz = name + "Q.z";
			this.Qw = name + "Q.w";
			this.Tx = name + "T.x";
			this.Ty = name + "T.y";
			this.Tz = name + "T.z";
			this.Reset();
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00009210 File Offset: 0x00007410
		public BakerHumanoidQT(Transform transform, AvatarIKGoal goal, string name)
		{
			this.transform = transform;
			this.goal = goal;
			this.Qx = name + "Q.x";
			this.Qy = name + "Q.y";
			this.Qz = name + "Q.z";
			this.Qw = name + "Q.w";
			this.Tx = name + "T.x";
			this.Ty = name + "T.y";
			this.Tz = name + "T.z";
			this.Reset();
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000092B0 File Offset: 0x000074B0
		public void Reset()
		{
			this.rotX = new AnimationCurve();
			this.rotY = new AnimationCurve();
			this.rotZ = new AnimationCurve();
			this.rotW = new AnimationCurve();
			this.posX = new AnimationCurve();
			this.posY = new AnimationCurve();
			this.posZ = new AnimationCurve();
			this.lastQ = Quaternion.identity;
			this.lastQSet = false;
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0000931C File Offset: 0x0000751C
		public void SetIKKeyframes(float time, Avatar avatar, float humanScale, Vector3 bodyPosition, Quaternion bodyRotation)
		{
			TQ ikgoalTQ = AvatarUtility.GetIKGoalTQ(avatar, humanScale, this.goal, new TQ(bodyPosition, bodyRotation), new TQ(this.transform.position, this.transform.rotation));
			Quaternion quaternion = ikgoalTQ.q;
			if (this.lastQSet)
			{
				quaternion = BakerUtilities.EnsureQuaternionContinuity(this.lastQ, ikgoalTQ.q);
			}
			this.lastQ = quaternion;
			this.lastQSet = true;
			this.rotX.AddKey(time, quaternion.x);
			this.rotY.AddKey(time, quaternion.y);
			this.rotZ.AddKey(time, quaternion.z);
			this.rotW.AddKey(time, quaternion.w);
			Vector3 t = ikgoalTQ.t;
			this.posX.AddKey(time, t.x);
			this.posY.AddKey(time, t.y);
			this.posZ.AddKey(time, t.z);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00009418 File Offset: 0x00007618
		public void SetKeyframes(float time, Vector3 pos, Quaternion rot)
		{
			this.rotX.AddKey(time, rot.x);
			this.rotY.AddKey(time, rot.y);
			this.rotZ.AddKey(time, rot.z);
			this.rotW.AddKey(time, rot.w);
			this.posX.AddKey(time, pos.x);
			this.posY.AddKey(time, pos.y);
			this.posZ.AddKey(time, pos.z);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000094AC File Offset: 0x000076AC
		public void MoveLastKeyframes(float time)
		{
			this.MoveLastKeyframe(time, this.rotX);
			this.MoveLastKeyframe(time, this.rotY);
			this.MoveLastKeyframe(time, this.rotZ);
			this.MoveLastKeyframe(time, this.rotW);
			this.MoveLastKeyframe(time, this.posX);
			this.MoveLastKeyframe(time, this.posY);
			this.MoveLastKeyframe(time, this.posZ);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00009514 File Offset: 0x00007714
		public void SetLoopFrame(float time)
		{
			BakerUtilities.SetLoopFrame(time, this.rotX);
			BakerUtilities.SetLoopFrame(time, this.rotY);
			BakerUtilities.SetLoopFrame(time, this.rotZ);
			BakerUtilities.SetLoopFrame(time, this.rotW);
			BakerUtilities.SetLoopFrame(time, this.posX);
			BakerUtilities.SetLoopFrame(time, this.posY);
			BakerUtilities.SetLoopFrame(time, this.posZ);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00009578 File Offset: 0x00007778
		private void MoveLastKeyframe(float time, AnimationCurve curve)
		{
			Keyframe[] keys = curve.keys;
			keys[keys.Length - 1].time = time;
			curve.keys = keys;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000095A4 File Offset: 0x000077A4
		public void MultiplyLength(AnimationCurve curve, float mlp)
		{
			Keyframe[] keys = curve.keys;
			for (int i = 0; i < keys.Length; i++)
			{
				Keyframe[] array = keys;
				int num = i;
				array[num].time = array[num].time * mlp;
			}
			curve.keys = keys;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000095E4 File Offset: 0x000077E4
		public void SetCurves(ref AnimationClip clip, float maxError, float lengthMlp)
		{
			this.MultiplyLength(this.rotX, lengthMlp);
			this.MultiplyLength(this.rotY, lengthMlp);
			this.MultiplyLength(this.rotZ, lengthMlp);
			this.MultiplyLength(this.rotW, lengthMlp);
			this.MultiplyLength(this.posX, lengthMlp);
			this.MultiplyLength(this.posY, lengthMlp);
			this.MultiplyLength(this.posZ, lengthMlp);
			BakerUtilities.ReduceKeyframes(this.rotX, maxError);
			BakerUtilities.ReduceKeyframes(this.rotY, maxError);
			BakerUtilities.ReduceKeyframes(this.rotZ, maxError);
			BakerUtilities.ReduceKeyframes(this.rotW, maxError);
			BakerUtilities.ReduceKeyframes(this.posX, maxError);
			BakerUtilities.ReduceKeyframes(this.posY, maxError);
			BakerUtilities.ReduceKeyframes(this.posZ, maxError);
			BakerUtilities.SetTangentMode(this.rotX);
			BakerUtilities.SetTangentMode(this.rotY);
			BakerUtilities.SetTangentMode(this.rotZ);
			BakerUtilities.SetTangentMode(this.rotW);
			clip.SetCurve(string.Empty, typeof(Animator), this.Qx, this.rotX);
			clip.SetCurve(string.Empty, typeof(Animator), this.Qy, this.rotY);
			clip.SetCurve(string.Empty, typeof(Animator), this.Qz, this.rotZ);
			clip.SetCurve(string.Empty, typeof(Animator), this.Qw, this.rotW);
			clip.SetCurve(string.Empty, typeof(Animator), this.Tx, this.posX);
			clip.SetCurve(string.Empty, typeof(Animator), this.Ty, this.posY);
			clip.SetCurve(string.Empty, typeof(Animator), this.Tz, this.posZ);
		}

		// Token: 0x04000736 RID: 1846
		private Transform transform;

		// Token: 0x04000737 RID: 1847
		private string Qx;

		// Token: 0x04000738 RID: 1848
		private string Qy;

		// Token: 0x04000739 RID: 1849
		private string Qz;

		// Token: 0x0400073A RID: 1850
		private string Qw;

		// Token: 0x0400073B RID: 1851
		private string Tx;

		// Token: 0x0400073C RID: 1852
		private string Ty;

		// Token: 0x0400073D RID: 1853
		private string Tz;

		// Token: 0x0400073E RID: 1854
		public AnimationCurve rotX;

		// Token: 0x0400073F RID: 1855
		public AnimationCurve rotY;

		// Token: 0x04000740 RID: 1856
		public AnimationCurve rotZ;

		// Token: 0x04000741 RID: 1857
		public AnimationCurve rotW;

		// Token: 0x04000742 RID: 1858
		public AnimationCurve posX;

		// Token: 0x04000743 RID: 1859
		public AnimationCurve posY;

		// Token: 0x04000744 RID: 1860
		public AnimationCurve posZ;

		// Token: 0x04000745 RID: 1861
		private AvatarIKGoal goal;

		// Token: 0x04000746 RID: 1862
		private Quaternion lastQ;

		// Token: 0x04000747 RID: 1863
		private bool lastQSet;
	}
}

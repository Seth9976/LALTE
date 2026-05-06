using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200018D RID: 397
	[Serializable]
	public class BakerMuscle
	{
		// Token: 0x06000A88 RID: 2696 RVA: 0x000097BA File Offset: 0x000079BA
		public BakerMuscle(int muscleIndex)
		{
			this.muscleIndex = muscleIndex;
			this.propertyName = this.MuscleNameToPropertyName(HumanTrait.MuscleName[muscleIndex]);
			this.Reset();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000097EC File Offset: 0x000079EC
		private string MuscleNameToPropertyName(string n)
		{
			if (n == "Left Index 1 Stretched")
			{
				return "LeftHand.Index.1 Stretched";
			}
			if (n == "Left Index 2 Stretched")
			{
				return "LeftHand.Index.2 Stretched";
			}
			if (n == "Left Index 3 Stretched")
			{
				return "LeftHand.Index.3 Stretched";
			}
			if (n == "Left Middle 1 Stretched")
			{
				return "LeftHand.Middle.1 Stretched";
			}
			if (n == "Left Middle 2 Stretched")
			{
				return "LeftHand.Middle.2 Stretched";
			}
			if (n == "Left Middle 3 Stretched")
			{
				return "LeftHand.Middle.3 Stretched";
			}
			if (n == "Left Ring 1 Stretched")
			{
				return "LeftHand.Ring.1 Stretched";
			}
			if (n == "Left Ring 2 Stretched")
			{
				return "LeftHand.Ring.2 Stretched";
			}
			if (n == "Left Ring 3 Stretched")
			{
				return "LeftHand.Ring.3 Stretched";
			}
			if (n == "Left Little 1 Stretched")
			{
				return "LeftHand.Little.1 Stretched";
			}
			if (n == "Left Little 2 Stretched")
			{
				return "LeftHand.Little.2 Stretched";
			}
			if (n == "Left Little 3 Stretched")
			{
				return "LeftHand.Little.3 Stretched";
			}
			if (n == "Left Thumb 1 Stretched")
			{
				return "LeftHand.Thumb.1 Stretched";
			}
			if (n == "Left Thumb 2 Stretched")
			{
				return "LeftHand.Thumb.2 Stretched";
			}
			if (n == "Left Thumb 3 Stretched")
			{
				return "LeftHand.Thumb.3 Stretched";
			}
			if (n == "Left Index Spread")
			{
				return "LeftHand.Index.Spread";
			}
			if (n == "Left Middle Spread")
			{
				return "LeftHand.Middle.Spread";
			}
			if (n == "Left Ring Spread")
			{
				return "LeftHand.Ring.Spread";
			}
			if (n == "Left Little Spread")
			{
				return "LeftHand.Little.Spread";
			}
			if (n == "Left Thumb Spread")
			{
				return "LeftHand.Thumb.Spread";
			}
			if (n == "Right Index 1 Stretched")
			{
				return "RightHand.Index.1 Stretched";
			}
			if (n == "Right Index 2 Stretched")
			{
				return "RightHand.Index.2 Stretched";
			}
			if (n == "Right Index 3 Stretched")
			{
				return "RightHand.Index.3 Stretched";
			}
			if (n == "Right Middle 1 Stretched")
			{
				return "RightHand.Middle.1 Stretched";
			}
			if (n == "Right Middle 2 Stretched")
			{
				return "RightHand.Middle.2 Stretched";
			}
			if (n == "Right Middle 3 Stretched")
			{
				return "RightHand.Middle.3 Stretched";
			}
			if (n == "Right Ring 1 Stretched")
			{
				return "RightHand.Ring.1 Stretched";
			}
			if (n == "Right Ring 2 Stretched")
			{
				return "RightHand.Ring.2 Stretched";
			}
			if (n == "Right Ring 3 Stretched")
			{
				return "RightHand.Ring.3 Stretched";
			}
			if (n == "Right Little 1 Stretched")
			{
				return "RightHand.Little.1 Stretched";
			}
			if (n == "Right Little 2 Stretched")
			{
				return "RightHand.Little.2 Stretched";
			}
			if (n == "Right Little 3 Stretched")
			{
				return "RightHand.Little.3 Stretched";
			}
			if (n == "Right Thumb 1 Stretched")
			{
				return "RightHand.Thumb.1 Stretched";
			}
			if (n == "Right Thumb 2 Stretched")
			{
				return "RightHand.Thumb.2 Stretched";
			}
			if (n == "Right Thumb 3 Stretched")
			{
				return "RightHand.Thumb.3 Stretched";
			}
			if (n == "Right Index Spread")
			{
				return "RightHand.Index.Spread";
			}
			if (n == "Right Middle Spread")
			{
				return "RightHand.Middle.Spread";
			}
			if (n == "Right Ring Spread")
			{
				return "RightHand.Ring.Spread";
			}
			if (n == "Right Little Spread")
			{
				return "RightHand.Little.Spread";
			}
			if (n == "Right Thumb Spread")
			{
				return "RightHand.Thumb.Spread";
			}
			return n;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00009AF4 File Offset: 0x00007CF4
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

		// Token: 0x06000A8B RID: 2699 RVA: 0x00009B31 File Offset: 0x00007D31
		public void SetCurves(ref AnimationClip clip, float maxError, float lengthMlp)
		{
			this.MultiplyLength(this.curve, lengthMlp);
			BakerUtilities.ReduceKeyframes(this.curve, maxError);
			clip.SetCurve(string.Empty, typeof(Animator), this.propertyName, this.curve);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00009B6E File Offset: 0x00007D6E
		public void Reset()
		{
			this.curve = new AnimationCurve();
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00009B7B File Offset: 0x00007D7B
		public void SetKeyframe(float time, float[] muscles)
		{
			this.curve.AddKey(time, muscles[this.muscleIndex]);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00009B92 File Offset: 0x00007D92
		public void SetLoopFrame(float time)
		{
			BakerUtilities.SetLoopFrame(time, this.curve);
		}

		// Token: 0x04000748 RID: 1864
		public AnimationCurve curve;

		// Token: 0x04000749 RID: 1865
		private int muscleIndex = -1;

		// Token: 0x0400074A RID: 1866
		private string propertyName;
	}
}

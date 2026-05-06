using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200018B RID: 395
	public static class BakerUtilities
	{
		// Token: 0x06000A79 RID: 2681 RVA: 0x00008E1D File Offset: 0x0000701D
		public static void ReduceKeyframes(AnimationCurve curve, float maxError)
		{
			if (maxError <= 0f)
			{
				return;
			}
			curve.keys = BakerUtilities.GetReducedKeyframes(curve, maxError);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00008E38 File Offset: 0x00007038
		public static Keyframe[] GetReducedKeyframes(AnimationCurve curve, float maxError)
		{
			Keyframe[] array = curve.keys;
			int num = 1;
			while (num < array.Length - 1 && array.Length > 2)
			{
				Keyframe[] array2 = new Keyframe[array.Length - 1];
				int num2 = 0;
				for (int i = 0; i < array.Length; i++)
				{
					if (num != i)
					{
						array2[num2] = new Keyframe(array[i].time, array[i].value, array[i].inTangent, array[i].outTangent);
						num2++;
					}
				}
				AnimationCurve animationCurve = new AnimationCurve();
				animationCurve.keys = array2;
				float num3 = Mathf.Abs(animationCurve.Evaluate(array[num].time) - array[num].value);
				float num4 = array[num].time + (array[num - 1].time - array[num].time) * 0.5f;
				float num5 = array[num].time + (array[num + 1].time - array[num].time) * 0.5f;
				float num6 = Mathf.Abs(animationCurve.Evaluate(num4) - curve.Evaluate(num4));
				float num7 = Mathf.Abs(animationCurve.Evaluate(num5) - curve.Evaluate(num5));
				if (num3 < maxError && num6 < maxError && num7 < maxError)
				{
					array = array2;
				}
				else
				{
					num++;
				}
			}
			return array;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00008FA8 File Offset: 0x000071A8
		public static void SetLoopFrame(float time, AnimationCurve curve)
		{
			Keyframe[] keys = curve.keys;
			keys[keys.Length - 1].value = keys[0].value;
			float num = Mathf.Lerp(keys[0].inTangent, keys[keys.Length - 1].inTangent, 0.5f);
			keys[0].inTangent = num;
			keys[keys.Length - 1].inTangent = num;
			float num2 = Mathf.Lerp(keys[0].outTangent, keys[keys.Length - 1].outTangent, 0.5f);
			keys[0].outTangent = num2;
			keys[keys.Length - 1].outTangent = num2;
			keys[keys.Length - 1].time = time;
			curve.keys = keys;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0000907A File Offset: 0x0000727A
		public static void SetTangentMode(AnimationCurve curve)
		{
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0000907C File Offset: 0x0000727C
		public static Quaternion EnsureQuaternionContinuity(Quaternion lastQ, Quaternion q)
		{
			Quaternion quaternion = new Quaternion(-q.x, -q.y, -q.z, -q.w);
			Quaternion quaternion2 = new Quaternion(Mathf.Lerp(lastQ.x, q.x, 0.5f), Mathf.Lerp(lastQ.y, q.y, 0.5f), Mathf.Lerp(lastQ.z, q.z, 0.5f), Mathf.Lerp(lastQ.w, q.w, 0.5f));
			Quaternion quaternion3 = new Quaternion(Mathf.Lerp(lastQ.x, quaternion.x, 0.5f), Mathf.Lerp(lastQ.y, quaternion.y, 0.5f), Mathf.Lerp(lastQ.z, quaternion.z, 0.5f), Mathf.Lerp(lastQ.w, quaternion.w, 0.5f));
			float num = Quaternion.Angle(lastQ, quaternion2);
			if (Quaternion.Angle(lastQ, quaternion3) >= num)
			{
				return q;
			}
			return quaternion;
		}
	}
}

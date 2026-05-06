using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x020001FE RID: 510
	public static class FAnimatorMethods
	{
		// Token: 0x06000F1B RID: 3867 RVA: 0x000275A8 File Offset: 0x000257A8
		public static void LerpFloatValue(this Animator animator, string name = "RunWalk", float value = 0f, float deltaSpeed = 8f)
		{
			float num = animator.GetFloat(name);
			num = Mathf.Lerp(num, value, Time.deltaTime * deltaSpeed);
			animator.SetFloat(name, num);
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000275D4 File Offset: 0x000257D4
		public static bool CheckAnimationEnd(this Animator animator, int layer = 0, bool reverse = false, bool checkAnimLoop = true)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(layer);
			if (!animator.IsInTransition(layer))
			{
				if (checkAnimLoop)
				{
					if (!currentAnimatorStateInfo.loop && !reverse)
					{
						if (currentAnimatorStateInfo.normalizedTime > 0.98f)
						{
							return true;
						}
						if (currentAnimatorStateInfo.normalizedTime < 0.02f)
						{
							return true;
						}
					}
				}
				else if (!reverse)
				{
					if (currentAnimatorStateInfo.normalizedTime > 0.98f)
					{
						return true;
					}
					if (currentAnimatorStateInfo.normalizedTime < 0.02f)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00027648 File Offset: 0x00025848
		public static void ResetLayersWeights(this Animator animator, float speed = 10f)
		{
			for (int i = 1; i < animator.layerCount; i++)
			{
				animator.SetLayerWeight(i, animator.GetLayerWeight(i).Lerp(0f, Time.deltaTime * speed));
			}
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00027688 File Offset: 0x00025888
		public static void LerpLayerWeight(this Animator animator, int layer = 0, float newValue = 1f, float speed = 8f)
		{
			float num = animator.GetLayerWeight(layer);
			num.Lerp(newValue, Time.deltaTime * speed);
			if (newValue == 1f && num > 0.999f)
			{
				num = 1f;
			}
			if (newValue == 0f && num < 0.01f)
			{
				num = 0f;
			}
			animator.SetLayerWeight(layer, num);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000276E0 File Offset: 0x000258E0
		public static bool StateExists(this Animator animator, string clipName, int layer = 0)
		{
			int num = Animator.StringToHash(clipName);
			return animator.HasState(layer, num);
		}
	}
}

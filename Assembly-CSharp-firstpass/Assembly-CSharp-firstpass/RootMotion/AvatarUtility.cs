using System;
using System.Reflection;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200018A RID: 394
	public class AvatarUtility
	{
		// Token: 0x06000A75 RID: 2677 RVA: 0x00008BF4 File Offset: 0x00006DF4
		public static Quaternion GetPostRotation(Avatar avatar, AvatarIKGoal avatarIKGoal)
		{
			int num = (int)AvatarUtility.HumanIDFromAvatarIKGoal(avatarIKGoal);
			if (num == 55)
			{
				throw new InvalidOperationException("Invalid human id.");
			}
			MethodInfo method = typeof(Avatar).GetMethod("GetPostRotation", BindingFlags.Instance | BindingFlags.NonPublic);
			if (method == null)
			{
				throw new InvalidOperationException("Cannot find GetPostRotation method.");
			}
			return (Quaternion)method.Invoke(avatar, new object[] { num });
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00008C5C File Offset: 0x00006E5C
		public static TQ GetIKGoalTQ(Avatar avatar, float humanScale, AvatarIKGoal avatarIKGoal, TQ bodyPositionRotation, TQ boneTQ)
		{
			int num = (int)AvatarUtility.HumanIDFromAvatarIKGoal(avatarIKGoal);
			if (num == 55)
			{
				throw new InvalidOperationException("Invalid human id.");
			}
			MethodInfo method = typeof(Avatar).GetMethod("GetAxisLength", BindingFlags.Instance | BindingFlags.NonPublic);
			if (method == null)
			{
				throw new InvalidOperationException("Cannot find GetAxisLength method.");
			}
			MethodInfo method2 = typeof(Avatar).GetMethod("GetPostRotation", BindingFlags.Instance | BindingFlags.NonPublic);
			if (method2 == null)
			{
				throw new InvalidOperationException("Cannot find GetPostRotation method.");
			}
			Quaternion quaternion = (Quaternion)method2.Invoke(avatar, new object[] { num });
			TQ tq = new TQ(boneTQ.t, boneTQ.q * quaternion);
			if (avatarIKGoal == AvatarIKGoal.LeftFoot || avatarIKGoal == AvatarIKGoal.RightFoot)
			{
				float num2 = (float)method.Invoke(avatar, new object[] { num });
				Vector3 vector = new Vector3(num2, 0f, 0f);
				tq.t += tq.q * vector;
			}
			Quaternion quaternion2 = Quaternion.Inverse(bodyPositionRotation.q);
			tq.t = quaternion2 * (tq.t - bodyPositionRotation.t);
			tq.q = quaternion2 * tq.q;
			tq.t /= humanScale;
			tq.q = Quaternion.LookRotation(tq.q * Vector3.forward, tq.q * Vector3.up);
			return tq;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00008DDC File Offset: 0x00006FDC
		public static HumanBodyBones HumanIDFromAvatarIKGoal(AvatarIKGoal avatarIKGoal)
		{
			HumanBodyBones humanBodyBones = HumanBodyBones.LastBone;
			switch (avatarIKGoal)
			{
			case AvatarIKGoal.LeftFoot:
				humanBodyBones = HumanBodyBones.LeftFoot;
				break;
			case AvatarIKGoal.RightFoot:
				humanBodyBones = HumanBodyBones.RightFoot;
				break;
			case AvatarIKGoal.LeftHand:
				humanBodyBones = HumanBodyBones.LeftHand;
				break;
			case AvatarIKGoal.RightHand:
				humanBodyBones = HumanBodyBones.RightHand;
				break;
			}
			return humanBodyBones;
		}
	}
}

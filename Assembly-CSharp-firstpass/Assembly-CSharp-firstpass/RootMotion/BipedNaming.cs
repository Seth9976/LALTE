using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000193 RID: 403
	public static class BipedNaming
	{
		// Token: 0x06000AAA RID: 2730 RVA: 0x0000A8A0 File Offset: 0x00008AA0
		public static Transform[] GetBonesOfType(BipedNaming.BoneType boneType, Transform[] bones)
		{
			Transform[] array = new Transform[0];
			foreach (Transform transform in bones)
			{
				if (transform != null && BipedNaming.GetBoneType(transform.name) == boneType)
				{
					Array.Resize<Transform>(ref array, array.Length + 1);
					array[array.Length - 1] = transform;
				}
			}
			return array;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0000A8F4 File Offset: 0x00008AF4
		public static Transform[] GetBonesOfSide(BipedNaming.BoneSide boneSide, Transform[] bones)
		{
			Transform[] array = new Transform[0];
			foreach (Transform transform in bones)
			{
				if (transform != null && BipedNaming.GetBoneSide(transform.name) == boneSide)
				{
					Array.Resize<Transform>(ref array, array.Length + 1);
					array[array.Length - 1] = transform;
				}
			}
			return array;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0000A948 File Offset: 0x00008B48
		public static Transform[] GetBonesOfTypeAndSide(BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide, Transform[] bones)
		{
			Transform[] bonesOfType = BipedNaming.GetBonesOfType(boneType, bones);
			return BipedNaming.GetBonesOfSide(boneSide, bonesOfType);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0000A964 File Offset: 0x00008B64
		public static Transform GetFirstBoneOfTypeAndSide(BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide, Transform[] bones)
		{
			Transform[] bonesOfTypeAndSide = BipedNaming.GetBonesOfTypeAndSide(boneType, boneSide, bones);
			if (bonesOfTypeAndSide.Length == 0)
			{
				return null;
			}
			return bonesOfTypeAndSide[0];
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0000A984 File Offset: 0x00008B84
		public static Transform GetNamingMatch(Transform[] transforms, params string[][] namings)
		{
			foreach (Transform transform in transforms)
			{
				bool flag = true;
				foreach (string[] array in namings)
				{
					if (!BipedNaming.matchesNaming(transform.name, array))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return transform;
				}
			}
			return null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0000A9DD File Offset: 0x00008BDD
		public static BipedNaming.BoneType GetBoneType(string boneName)
		{
			if (BipedNaming.isSpine(boneName))
			{
				return BipedNaming.BoneType.Spine;
			}
			if (BipedNaming.isHead(boneName))
			{
				return BipedNaming.BoneType.Head;
			}
			if (BipedNaming.isArm(boneName))
			{
				return BipedNaming.BoneType.Arm;
			}
			if (BipedNaming.isLeg(boneName))
			{
				return BipedNaming.BoneType.Leg;
			}
			if (BipedNaming.isTail(boneName))
			{
				return BipedNaming.BoneType.Tail;
			}
			if (BipedNaming.isEye(boneName))
			{
				return BipedNaming.BoneType.Eye;
			}
			return BipedNaming.BoneType.Unassigned;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0000AA1C File Offset: 0x00008C1C
		public static BipedNaming.BoneSide GetBoneSide(string boneName)
		{
			if (BipedNaming.isLeft(boneName))
			{
				return BipedNaming.BoneSide.Left;
			}
			if (BipedNaming.isRight(boneName))
			{
				return BipedNaming.BoneSide.Right;
			}
			return BipedNaming.BoneSide.Center;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0000AA33 File Offset: 0x00008C33
		public static Transform GetBone(Transform[] transforms, BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide = BipedNaming.BoneSide.Center, params string[][] namings)
		{
			return BipedNaming.GetNamingMatch(BipedNaming.GetBonesOfTypeAndSide(boneType, boneSide, transforms), namings);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000AA43 File Offset: 0x00008C43
		private static bool isLeft(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeLeft) || BipedNaming.lastLetter(boneName) == "L" || BipedNaming.firstLetter(boneName) == "L";
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0000AA76 File Offset: 0x00008C76
		private static bool isRight(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeRight) || BipedNaming.lastLetter(boneName) == "R" || BipedNaming.firstLetter(boneName) == "R";
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0000AAA9 File Offset: 0x00008CA9
		private static bool isSpine(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeSpine) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeSpine);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0000AAC8 File Offset: 0x00008CC8
		private static bool isHead(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeHead) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeHead);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0000AAE7 File Offset: 0x00008CE7
		private static bool isArm(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeArm) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeArm);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0000AB06 File Offset: 0x00008D06
		private static bool isLeg(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeLeg) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeLeg);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0000AB25 File Offset: 0x00008D25
		private static bool isTail(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeTail) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeTail);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0000AB44 File Offset: 0x00008D44
		private static bool isEye(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeEye) && !BipedNaming.excludesNaming(boneName, BipedNaming.typeExcludeEye);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0000AB63 File Offset: 0x00008D63
		private static bool isTypeExclude(string boneName)
		{
			return BipedNaming.matchesNaming(boneName, BipedNaming.typeExclude);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0000AB70 File Offset: 0x00008D70
		private static bool matchesNaming(string boneName, string[] namingConvention)
		{
			if (BipedNaming.excludesNaming(boneName, BipedNaming.typeExclude))
			{
				return false;
			}
			foreach (string text in namingConvention)
			{
				if (boneName.Contains(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0000ABAC File Offset: 0x00008DAC
		private static bool excludesNaming(string boneName, string[] namingConvention)
		{
			foreach (string text in namingConvention)
			{
				if (boneName.Contains(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0000ABDC File Offset: 0x00008DDC
		private static bool matchesLastLetter(string boneName, string[] namingConvention)
		{
			foreach (string text in namingConvention)
			{
				if (BipedNaming.LastLetterIs(boneName, text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0000AC09 File Offset: 0x00008E09
		private static bool LastLetterIs(string boneName, string letter)
		{
			return boneName.Substring(boneName.Length - 1, 1) == letter;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0000AC20 File Offset: 0x00008E20
		private static string firstLetter(string boneName)
		{
			if (boneName.Length > 0)
			{
				return boneName.Substring(0, 1);
			}
			return "";
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0000AC39 File Offset: 0x00008E39
		private static string lastLetter(string boneName)
		{
			if (boneName.Length > 0)
			{
				return boneName.Substring(boneName.Length - 1, 1);
			}
			return "";
		}

		// Token: 0x04000770 RID: 1904
		public static string[] typeLeft = new string[] { " L ", "_L_", "-L-", " l ", "_l_", "-l-", "Left", "left", "CATRigL" };

		// Token: 0x04000771 RID: 1905
		public static string[] typeRight = new string[] { " R ", "_R_", "-R-", " r ", "_r_", "-r-", "Right", "right", "CATRigR" };

		// Token: 0x04000772 RID: 1906
		public static string[] typeSpine = new string[]
		{
			"Spine", "spine", "Pelvis", "pelvis", "Root", "root", "Torso", "torso", "Body", "body",
			"Hips", "hips", "Neck", "neck", "Chest", "chest"
		};

		// Token: 0x04000773 RID: 1907
		public static string[] typeHead = new string[] { "Head", "head" };

		// Token: 0x04000774 RID: 1908
		public static string[] typeArm = new string[] { "Arm", "arm", "Hand", "hand", "Wrist", "Wrist", "Elbow", "elbow", "Palm", "palm" };

		// Token: 0x04000775 RID: 1909
		public static string[] typeLeg = new string[]
		{
			"Leg", "leg", "Thigh", "thigh", "Calf", "calf", "Femur", "femur", "Knee", "knee",
			"Foot", "foot", "Ankle", "ankle", "Hip", "hip"
		};

		// Token: 0x04000776 RID: 1910
		public static string[] typeTail = new string[] { "Tail", "tail" };

		// Token: 0x04000777 RID: 1911
		public static string[] typeEye = new string[] { "Eye", "eye" };

		// Token: 0x04000778 RID: 1912
		public static string[] typeExclude = new string[] { "Nub", "Dummy", "dummy", "Tip", "IK", "Mesh" };

		// Token: 0x04000779 RID: 1913
		public static string[] typeExcludeSpine = new string[] { "Head", "head" };

		// Token: 0x0400077A RID: 1914
		public static string[] typeExcludeHead = new string[] { "Top", "End" };

		// Token: 0x0400077B RID: 1915
		public static string[] typeExcludeArm = new string[]
		{
			"Collar", "collar", "Clavicle", "clavicle", "Finger", "finger", "Index", "index", "Mid", "mid",
			"Pinky", "pinky", "Ring", "Thumb", "thumb", "Adjust", "adjust", "Twist", "twist"
		};

		// Token: 0x0400077C RID: 1916
		public static string[] typeExcludeLeg = new string[] { "Toe", "toe", "Platform", "Adjust", "adjust", "Twist", "twist" };

		// Token: 0x0400077D RID: 1917
		public static string[] typeExcludeTail = new string[0];

		// Token: 0x0400077E RID: 1918
		public static string[] typeExcludeEye = new string[] { "Lid", "lid", "Brow", "brow", "Lash", "lash" };

		// Token: 0x0400077F RID: 1919
		public static string[] pelvis = new string[] { "Pelvis", "pelvis", "Hip", "hip" };

		// Token: 0x04000780 RID: 1920
		public static string[] hand = new string[] { "Hand", "hand", "Wrist", "wrist", "Palm", "palm" };

		// Token: 0x04000781 RID: 1921
		public static string[] foot = new string[] { "Foot", "foot", "Ankle", "ankle" };

		// Token: 0x02000261 RID: 609
		[Serializable]
		public enum BoneType
		{
			// Token: 0x04000B83 RID: 2947
			Unassigned,
			// Token: 0x04000B84 RID: 2948
			Spine,
			// Token: 0x04000B85 RID: 2949
			Head,
			// Token: 0x04000B86 RID: 2950
			Arm,
			// Token: 0x04000B87 RID: 2951
			Leg,
			// Token: 0x04000B88 RID: 2952
			Tail,
			// Token: 0x04000B89 RID: 2953
			Eye
		}

		// Token: 0x02000262 RID: 610
		[Serializable]
		public enum BoneSide
		{
			// Token: 0x04000B8B RID: 2955
			Center,
			// Token: 0x04000B8C RID: 2956
			Left,
			// Token: 0x04000B8D RID: 2957
			Right
		}
	}
}

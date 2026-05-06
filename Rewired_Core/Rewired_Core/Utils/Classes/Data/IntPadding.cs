using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D2 RID: 1234
	[Serializable]
	public class IntPadding
	{
		// Token: 0x060032B3 RID: 12979 RVA: 0x0003581E File Offset: 0x00033A1E
		public IntPadding()
		{
			this.top = 0;
			this.right = 0;
			this.bottom = 0;
			this.left = 0;
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x00035842 File Offset: 0x00033A42
		public IntPadding(int A_1, int A_2, int A_3, int A_4)
		{
			this.top = A_1;
			this.right = A_2;
			this.bottom = A_3;
			this.left = A_4;
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x00035867 File Offset: 0x00033A67
		public IntPadding Clone()
		{
			return new IntPadding(this.top, this.right, this.bottom, this.left);
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x00035886 File Offset: 0x00033A86
		public static IntPadding operator +(IntPadding value1, IntPadding value2)
		{
			return new IntPadding(value1.top + value2.top, value1.right + value2.right, value1.bottom + value2.bottom, value1.left + value2.left);
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x000358C1 File Offset: 0x00033AC1
		public static IntPadding operator -(IntPadding value1, IntPadding value2)
		{
			return new IntPadding(value1.top - value2.top, value1.right - value2.right, value1.bottom - value2.bottom, value1.left - value2.left);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000358FC File Offset: 0x00033AFC
		public static IntPadding operator *(IntPadding value1, IntPadding value2)
		{
			return new IntPadding(value1.top * value2.top, value1.right * value2.right, value1.bottom * value2.bottom, value1.left * value2.left);
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x00035937 File Offset: 0x00033B37
		public static IntPadding operator /(IntPadding value1, IntPadding value2)
		{
			return new IntPadding(value1.top / value2.top, value1.right / value2.right, value1.bottom / value2.bottom, value1.left / value2.left);
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00035972 File Offset: 0x00033B72
		public static IntPadding operator +(IntPadding value1, int value2)
		{
			return new IntPadding(value1.top + value2, value1.right + value2, value1.bottom + value2, value1.left + value2);
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x00035999 File Offset: 0x00033B99
		public static IntPadding operator -(IntPadding value1, int value2)
		{
			return new IntPadding(value1.top - value2, value1.right - value2, value1.bottom - value2, value1.left - value2);
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x000359C0 File Offset: 0x00033BC0
		public static IntPadding operator *(IntPadding value1, int value2)
		{
			return new IntPadding(value1.top * value2, value1.right * value2, value1.bottom * value2, value1.left * value2);
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x000359E7 File Offset: 0x00033BE7
		public static IntPadding operator /(IntPadding value1, int value2)
		{
			return new IntPadding(value1.top / value2, value1.right / value2, value1.bottom / value2, value1.left / value2);
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00035A0E File Offset: 0x00033C0E
		public static Vector4 operator +(IntPadding value1, float value2)
		{
			return new Vector4((float)value1.top + value2, (float)value1.right + value2, (float)value1.bottom + value2, (float)value1.left + value2);
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x00035A39 File Offset: 0x00033C39
		public static Vector4 operator -(IntPadding value1, float value2)
		{
			return new Vector4((float)value1.top - value2, (float)value1.right - value2, (float)value1.bottom - value2, (float)value1.left - value2);
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x00035A64 File Offset: 0x00033C64
		public static Vector4 operator *(IntPadding value1, float value2)
		{
			return new Vector4((float)value1.top * value2, (float)value1.right * value2, (float)value1.bottom * value2, (float)value1.left * value2);
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x00035A8F File Offset: 0x00033C8F
		public static Vector4 operator /(IntPadding value1, float value2)
		{
			return new Vector4((float)value1.top / value2, (float)value1.right / value2, (float)value1.bottom / value2, (float)value1.left / value2);
		}

		// Token: 0x04001CE2 RID: 7394
		public int top;

		// Token: 0x04001CE3 RID: 7395
		public int right;

		// Token: 0x04001CE4 RID: 7396
		public int bottom;

		// Token: 0x04001CE5 RID: 7397
		public int left;
	}
}

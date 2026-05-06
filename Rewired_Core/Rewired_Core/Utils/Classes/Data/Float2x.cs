using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D8 RID: 1240
	[Serializable]
	public struct Float2x : IEquatable<Float2x>
	{
		// Token: 0x17000B01 RID: 2817
		public float this[int index]
		{
			get
			{
				if (index == 0)
				{
					return this.a;
				}
				if (index != 1)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.b;
			}
			set
			{
				if (index == 0)
				{
					this.a = value;
					return;
				}
				if (index != 1)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.b = value;
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x00035D0E File Offset: 0x00033F0E
		public Float2x(float A_1, float A_2)
		{
			this.a = A_1;
			this.b = A_2;
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x00035D1E File Offset: 0x00033F1E
		public Float2x Clone()
		{
			return new Float2x(this.a, this.b);
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x00035D31 File Offset: 0x00033F31
		public static Float2x Clone(Float2x obj)
		{
			return obj.Clone();
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x000BE1E0 File Offset: 0x000BC3E0
		public static Float2x Zero
		{
			get
			{
				return default(Float2x);
			}
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x000BE1F8 File Offset: 0x000BC3F8
		public override bool Equals(object obj)
		{
			if (!(obj is Float2x))
			{
				return false;
			}
			Float2x float2x = (Float2x)obj;
			return float2x.a == this.a && float2x.b == this.b;
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00035D3A File Offset: 0x00033F3A
		public override int GetHashCode()
		{
			return (17 * 29 + this.a.GetHashCode()) * 29 + this.b.GetHashCode();
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00035D5C File Offset: 0x00033F5C
		public bool Equals(Float2x other)
		{
			return this.a == other.a && this.b == other.b;
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x00035D7C File Offset: 0x00033F7C
		public override string ToString()
		{
			return this.a.ToString() + ", " + this.b.ToString();
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x00035D9E File Offset: 0x00033F9E
		public static Float2x Add(Float2x value1, Float2x value2)
		{
			return value1 + value2;
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x00035DA7 File Offset: 0x00033FA7
		public static Float2x Subtract(Float2x value1, Float2x value2)
		{
			return value1 - value2;
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x00035DB0 File Offset: 0x00033FB0
		public static Float2x Multiply(Float2x value1, Float2x value2)
		{
			return value1 * value2;
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00035DB9 File Offset: 0x00033FB9
		public static Float2x Divide(Float2x value1, Float2x value2)
		{
			return value1 / value2;
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x00035DC2 File Offset: 0x00033FC2
		public static Func<Float2x, Float2x, Float2x> GetAdditionDelegate()
		{
			if (Float2x._additionDelegate == null)
			{
				Float2x._additionDelegate = new Func<Float2x, Float2x, Float2x>(Float2x.Add);
			}
			return Float2x._additionDelegate;
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00035DE1 File Offset: 0x00033FE1
		public static Func<Float2x, Float2x, Float2x> GetSubtractionDelegate()
		{
			if (Float2x._subtractionDelegate == null)
			{
				Float2x._subtractionDelegate = new Func<Float2x, Float2x, Float2x>(Float2x.Subtract);
			}
			return Float2x._subtractionDelegate;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x00035E00 File Offset: 0x00034000
		public static Func<Float2x, Float2x, Float2x> GetMultiplicationDelegate()
		{
			if (Float2x._multiplicationDelegate == null)
			{
				Float2x._multiplicationDelegate = new Func<Float2x, Float2x, Float2x>(Float2x.Multiply);
			}
			return Float2x._multiplicationDelegate;
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x00035E1F File Offset: 0x0003401F
		public static Func<Float2x, Float2x, Float2x> GetDivisionDelegate()
		{
			if (Float2x._divisionDelegate == null)
			{
				Float2x._divisionDelegate = new Func<Float2x, Float2x, Float2x>(Float2x.Multiply);
			}
			return Float2x._divisionDelegate;
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00035E3E File Offset: 0x0003403E
		public static implicit operator Float2x(Vector2 obj)
		{
			return new Float2x(obj.x, obj.y);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x00035E51 File Offset: 0x00034051
		public static implicit operator Vector2(Float2x obj)
		{
			return new Vector2(obj.a, obj.b);
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x00035E64 File Offset: 0x00034064
		public static Float2x operator +(Float2x value1, Float2x value2)
		{
			return new Float2x(value1.a + value2.a, value1.b + value2.b);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x00035E85 File Offset: 0x00034085
		public static Float2x operator -(Float2x value1, Float2x value2)
		{
			return new Float2x(value1.a - value2.a, value1.b - value2.b);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x00035EA6 File Offset: 0x000340A6
		public static Float2x operator *(Float2x value1, Float2x value2)
		{
			return new Float2x(value1.a * value2.a, value1.b * value2.b);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x00035EC7 File Offset: 0x000340C7
		public static Float2x operator /(Float2x value1, Float2x value2)
		{
			return new Float2x(value1.a / value2.a, value1.b / value2.b);
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x00035EE8 File Offset: 0x000340E8
		public static Float2x operator +(Float2x value1, float value2)
		{
			return new Float2x(value1.a + value2, value1.b + value2);
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x00035EFF File Offset: 0x000340FF
		public static Float2x operator -(Float2x value1, float value2)
		{
			return new Float2x(value1.a - value2, value1.b - value2);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x00035F16 File Offset: 0x00034116
		public static Float2x operator *(Float2x value1, float value2)
		{
			return new Float2x(value1.a * value2, value1.b * value2);
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x00035F2D File Offset: 0x0003412D
		public static Float2x operator /(Float2x value1, float value2)
		{
			return new Float2x(value1.a / value2, value1.b / value2);
		}

		// Token: 0x04001D01 RID: 7425
		public const int Length = 2;

		// Token: 0x04001D02 RID: 7426
		public float a;

		// Token: 0x04001D03 RID: 7427
		public float b;

		// Token: 0x04001D04 RID: 7428
		private static Func<Float2x, Float2x, Float2x> _additionDelegate;

		// Token: 0x04001D05 RID: 7429
		private static Func<Float2x, Float2x, Float2x> _subtractionDelegate;

		// Token: 0x04001D06 RID: 7430
		private static Func<Float2x, Float2x, Float2x> _multiplicationDelegate;

		// Token: 0x04001D07 RID: 7431
		private static Func<Float2x, Float2x, Float2x> _divisionDelegate;
	}
}

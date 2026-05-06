using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004DA RID: 1242
	[Serializable]
	public struct Float4x : IEquatable<Float4x>
	{
		// Token: 0x17000B05 RID: 2821
		public float this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return this.a;
				case 1:
					return this.b;
				case 2:
					return this.c;
				case 3:
					return this.d;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
			set
			{
				switch (index)
				{
				case 0:
					this.a = value;
					return;
				case 1:
					this.b = value;
					return;
				case 2:
					this.c = value;
					return;
				case 3:
					this.d = value;
					return;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0003628F File Offset: 0x0003448F
		public Float4x(float A_1, float A_2, float A_3, float A_4)
		{
			this.a = A_1;
			this.b = A_2;
			this.c = A_3;
			this.d = A_4;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000362AE File Offset: 0x000344AE
		public Float4x Clone()
		{
			return new Float4x(this.a, this.b, this.c, this.d);
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000362CD File Offset: 0x000344CD
		public static Float4x Clone(Float4x obj)
		{
			return obj.Clone();
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x000BE33C File Offset: 0x000BC53C
		public static Float4x Zero
		{
			get
			{
				return default(Float4x);
			}
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x000BE354 File Offset: 0x000BC554
		public override bool Equals(object obj)
		{
			if (!(obj is Float4x))
			{
				return false;
			}
			Float4x float4x = (Float4x)obj;
			return float4x.a == this.a && float4x.b == this.b && float4x.c == this.c && float4x.d == this.d;
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000362D6 File Offset: 0x000344D6
		public override int GetHashCode()
		{
			return (((17 * 29 + this.a.GetHashCode()) * 29 + this.b.GetHashCode()) * 29 + this.c.GetHashCode()) * 29 + this.d.GetHashCode();
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x00036316 File Offset: 0x00034516
		public bool Equals(Float4x other)
		{
			return this.a == other.a && this.b == other.b && this.c == other.c && this.d == other.d;
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000BE3AC File Offset: 0x000BC5AC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.a.ToString(),
				", ",
				this.b.ToString(),
				", ",
				this.c.ToString(),
				", ",
				this.d.ToString()
			});
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x00036352 File Offset: 0x00034552
		public static Float4x Add(Float4x value1, Float4x value2)
		{
			return value1 + value2;
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x0003635B File Offset: 0x0003455B
		public static Float4x Subtract(Float4x value1, Float4x value2)
		{
			return value1 - value2;
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x00036364 File Offset: 0x00034564
		public static Float4x Multiply(Float4x value1, Float4x value2)
		{
			return value1 * value2;
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x0003636D File Offset: 0x0003456D
		public static Float4x Divide(Float4x value1, Float4x value2)
		{
			return value1 / value2;
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x00036376 File Offset: 0x00034576
		public static Func<Float4x, Float4x, Float4x> GetAdditionDelegate()
		{
			if (Float4x._additionDelegate == null)
			{
				Float4x._additionDelegate = new Func<Float4x, Float4x, Float4x>(Float4x.Add);
			}
			return Float4x._additionDelegate;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x00036395 File Offset: 0x00034595
		public static Func<Float4x, Float4x, Float4x> GetSubtractionDelegate()
		{
			if (Float4x._subtractionDelegate == null)
			{
				Float4x._subtractionDelegate = new Func<Float4x, Float4x, Float4x>(Float4x.Subtract);
			}
			return Float4x._subtractionDelegate;
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x000363B4 File Offset: 0x000345B4
		public static Func<Float4x, Float4x, Float4x> GetMultiplicationDelegate()
		{
			if (Float4x._multiplicationDelegate == null)
			{
				Float4x._multiplicationDelegate = new Func<Float4x, Float4x, Float4x>(Float4x.Multiply);
			}
			return Float4x._multiplicationDelegate;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x000363D3 File Offset: 0x000345D3
		public static Func<Float4x, Float4x, Float4x> GetDivisionDelegate()
		{
			if (Float4x._divisionDelegate == null)
			{
				Float4x._divisionDelegate = new Func<Float4x, Float4x, Float4x>(Float4x.Multiply);
			}
			return Float4x._divisionDelegate;
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x000363F2 File Offset: 0x000345F2
		public static implicit operator Float4x(Vector4 obj)
		{
			return new Float4x(obj.x, obj.y, obj.z, obj.w);
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x00036411 File Offset: 0x00034611
		public static implicit operator Vector4(Float4x obj)
		{
			return new Vector4(obj.a, obj.b, obj.c, obj.d);
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x00036430 File Offset: 0x00034630
		public static Float4x operator +(Float4x value1, Float4x value2)
		{
			return new Float4x(value1.a + value2.a, value1.b + value2.b, value1.c + value2.c, value1.d + value2.d);
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0003646B File Offset: 0x0003466B
		public static Float4x operator -(Float4x value1, Float4x value2)
		{
			return new Float4x(value1.a - value2.a, value1.b - value2.b, value1.c - value2.c, value1.d - value2.d);
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x000364A6 File Offset: 0x000346A6
		public static Float4x operator *(Float4x value1, Float4x value2)
		{
			return new Float4x(value1.a * value2.a, value1.b * value2.b, value1.c * value2.c, value1.d * value2.d);
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x000364E1 File Offset: 0x000346E1
		public static Float4x operator /(Float4x value1, Float4x value2)
		{
			return new Float4x(value1.a / value2.a, value1.b / value2.b, value1.c / value2.c, value1.d / value2.d);
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x0003651C File Offset: 0x0003471C
		public static Float4x operator +(Float4x value1, float value2)
		{
			return new Float4x(value1.a + value2, value1.b + value2, value1.c + value2, value1.d + value2);
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x00036543 File Offset: 0x00034743
		public static Float4x operator -(Float4x value1, float value2)
		{
			return new Float4x(value1.a - value2, value1.b - value2, value1.c - value2, value1.d - value2);
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x0003656A File Offset: 0x0003476A
		public static Float4x operator *(Float4x value1, float value2)
		{
			return new Float4x(value1.a * value2, value1.b * value2, value1.c * value2, value1.d * value2);
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x00036591 File Offset: 0x00034791
		public static Float4x operator /(Float4x value1, float value2)
		{
			return new Float4x(value1.a / value2, value1.b / value2, value1.c / value2, value1.d / value2);
		}

		// Token: 0x04001D10 RID: 7440
		public const int Length = 4;

		// Token: 0x04001D11 RID: 7441
		public float a;

		// Token: 0x04001D12 RID: 7442
		public float b;

		// Token: 0x04001D13 RID: 7443
		public float c;

		// Token: 0x04001D14 RID: 7444
		public float d;

		// Token: 0x04001D15 RID: 7445
		private static Func<Float4x, Float4x, Float4x> _additionDelegate;

		// Token: 0x04001D16 RID: 7446
		private static Func<Float4x, Float4x, Float4x> _subtractionDelegate;

		// Token: 0x04001D17 RID: 7447
		private static Func<Float4x, Float4x, Float4x> _multiplicationDelegate;

		// Token: 0x04001D18 RID: 7448
		private static Func<Float4x, Float4x, Float4x> _divisionDelegate;
	}
}

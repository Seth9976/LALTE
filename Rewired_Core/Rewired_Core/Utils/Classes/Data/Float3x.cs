using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D9 RID: 1241
	[Serializable]
	public struct Float3x : IEquatable<Float3x>
	{
		// Token: 0x17000B03 RID: 2819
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
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x00035FB1 File Offset: 0x000341B1
		public Float3x(float A_1, float A_2, float A_3)
		{
			this.a = A_1;
			this.b = A_2;
			this.c = A_3;
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x00035FC8 File Offset: 0x000341C8
		public Float3x Clone()
		{
			return new Float3x(this.a, this.b, this.c);
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x00035FE1 File Offset: 0x000341E1
		public static Float3x Clone(Float3x obj)
		{
			return obj.Clone();
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600332D RID: 13101 RVA: 0x000BE234 File Offset: 0x000BC434
		public static Float3x Zero
		{
			get
			{
				return default(Float3x);
			}
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000BE24C File Offset: 0x000BC44C
		public override bool Equals(object obj)
		{
			if (!(obj is Float3x))
			{
				return false;
			}
			Float3x float3x = (Float3x)obj;
			return float3x.a == this.a && float3x.b == this.b && float3x.c == this.c;
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x00035FEA File Offset: 0x000341EA
		public override int GetHashCode()
		{
			return ((17 * 29 + this.a.GetHashCode()) * 29 + this.b.GetHashCode()) * 29 + this.c.GetHashCode();
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x0003601B File Offset: 0x0003421B
		public bool Equals(Float3x other)
		{
			return this.a == other.a && this.b == other.b && this.c == other.c;
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000BE298 File Offset: 0x000BC498
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				this.a.ToString(),
				", ",
				this.b.ToString(),
				", ",
				this.c.ToString()
			});
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00036049 File Offset: 0x00034249
		public static Float3x Add(Float3x value1, Float3x value2)
		{
			return value1 + value2;
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x00036052 File Offset: 0x00034252
		public static Float3x Subtract(Float3x value1, Float3x value2)
		{
			return value1 - value2;
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x0003605B File Offset: 0x0003425B
		public static Float3x Multiply(Float3x value1, Float3x value2)
		{
			return value1 * value2;
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x00036064 File Offset: 0x00034264
		public static Float3x Divide(Float3x value1, Float3x value2)
		{
			return value1 / value2;
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x0003606D File Offset: 0x0003426D
		public static Func<Float3x, Float3x, Float3x> GetAdditionDelegate()
		{
			if (Float3x._additionDelegate == null)
			{
				Float3x._additionDelegate = new Func<Float3x, Float3x, Float3x>(Float3x.Add);
			}
			return Float3x._additionDelegate;
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x0003608C File Offset: 0x0003428C
		public static Func<Float3x, Float3x, Float3x> GetSubtractionDelegate()
		{
			if (Float3x._subtractionDelegate == null)
			{
				Float3x._subtractionDelegate = new Func<Float3x, Float3x, Float3x>(Float3x.Subtract);
			}
			return Float3x._subtractionDelegate;
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x000360AB File Offset: 0x000342AB
		public static Func<Float3x, Float3x, Float3x> GetMultiplicationDelegate()
		{
			if (Float3x._multiplicationDelegate == null)
			{
				Float3x._multiplicationDelegate = new Func<Float3x, Float3x, Float3x>(Float3x.Multiply);
			}
			return Float3x._multiplicationDelegate;
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x000360CA File Offset: 0x000342CA
		public static Func<Float3x, Float3x, Float3x> GetDivisionDelegate()
		{
			if (Float3x._divisionDelegate == null)
			{
				Float3x._divisionDelegate = new Func<Float3x, Float3x, Float3x>(Float3x.Multiply);
			}
			return Float3x._divisionDelegate;
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x000360E9 File Offset: 0x000342E9
		public static implicit operator Float3x(Vector3 obj)
		{
			return new Float3x(obj.x, obj.y, obj.z);
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x00036102 File Offset: 0x00034302
		public static implicit operator Vector3(Float3x obj)
		{
			return new Vector3(obj.a, obj.b, obj.c);
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x0003611B File Offset: 0x0003431B
		public static Float3x operator +(Float3x value1, Float3x value2)
		{
			return new Float3x(value1.a + value2.a, value1.b + value2.b, value1.c + value2.c);
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x00036149 File Offset: 0x00034349
		public static Float3x operator -(Float3x value1, Float3x value2)
		{
			return new Float3x(value1.a - value2.a, value1.b - value2.b, value1.c - value2.c);
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x00036177 File Offset: 0x00034377
		public static Float3x operator *(Float3x value1, Float3x value2)
		{
			return new Float3x(value1.a * value2.a, value1.b * value2.b, value1.c * value2.c);
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x000361A5 File Offset: 0x000343A5
		public static Float3x operator /(Float3x value1, Float3x value2)
		{
			return new Float3x(value1.a / value2.a, value1.b / value2.b, value1.c / value2.c);
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x000361D3 File Offset: 0x000343D3
		public static Float3x operator +(Float3x value1, float value2)
		{
			return new Float3x(value1.a + value2, value1.b + value2, value1.c + value2);
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x000361F2 File Offset: 0x000343F2
		public static Float3x operator -(Float3x value1, float value2)
		{
			return new Float3x(value1.a - value2, value1.b - value2, value1.c - value2);
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x00036211 File Offset: 0x00034411
		public static Float3x operator *(Float3x value1, float value2)
		{
			return new Float3x(value1.a * value2, value1.b * value2, value1.c * value2);
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x00036230 File Offset: 0x00034430
		public static Float3x operator /(Float3x value1, float value2)
		{
			return new Float3x(value1.a / value2, value1.b / value2, value1.c / value2);
		}

		// Token: 0x04001D08 RID: 7432
		public const int Length = 3;

		// Token: 0x04001D09 RID: 7433
		public float a;

		// Token: 0x04001D0A RID: 7434
		public float b;

		// Token: 0x04001D0B RID: 7435
		public float c;

		// Token: 0x04001D0C RID: 7436
		private static Func<Float3x, Float3x, Float3x> _additionDelegate;

		// Token: 0x04001D0D RID: 7437
		private static Func<Float3x, Float3x, Float3x> _subtractionDelegate;

		// Token: 0x04001D0E RID: 7438
		private static Func<Float3x, Float3x, Float3x> _multiplicationDelegate;

		// Token: 0x04001D0F RID: 7439
		private static Func<Float3x, Float3x, Float3x> _divisionDelegate;
	}
}

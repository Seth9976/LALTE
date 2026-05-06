using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200003D RID: 61
	public struct Int3 : IEquatable<Int3>
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000FE38 File Offset: 0x0000E038
		public static Int3 zero
		{
			get
			{
				return default(Int3);
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000FE50 File Offset: 0x0000E050
		public Int3(Vector3 position)
		{
			this.x = (int)Math.Round((double)(position.x * 1000f));
			this.y = (int)Math.Round((double)(position.y * 1000f));
			this.z = (int)Math.Round((double)(position.z * 1000f));
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000FEA8 File Offset: 0x0000E0A8
		public Int3(int _x, int _y, int _z)
		{
			this.x = _x;
			this.y = _y;
			this.z = _z;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000FEBF File Offset: 0x0000E0BF
		public static bool operator ==(Int3 lhs, Int3 rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.z == rhs.z;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000FEED File Offset: 0x0000E0ED
		public static bool operator !=(Int3 lhs, Int3 rhs)
		{
			return lhs.x != rhs.x || lhs.y != rhs.y || lhs.z != rhs.z;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000FF1E File Offset: 0x0000E11E
		public static explicit operator Int3(Vector3 ob)
		{
			return new Int3((int)Math.Round((double)(ob.x * 1000f)), (int)Math.Round((double)(ob.y * 1000f)), (int)Math.Round((double)(ob.z * 1000f)));
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000FF5E File Offset: 0x0000E15E
		public static explicit operator Vector3(Int3 ob)
		{
			return new Vector3((float)ob.x * 0.001f, (float)ob.y * 0.001f, (float)ob.z * 0.001f);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000FF8C File Offset: 0x0000E18C
		public static Int3 operator -(Int3 lhs, Int3 rhs)
		{
			lhs.x -= rhs.x;
			lhs.y -= rhs.y;
			lhs.z -= rhs.z;
			return lhs;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000FFC2 File Offset: 0x0000E1C2
		public static Int3 operator -(Int3 lhs)
		{
			lhs.x = -lhs.x;
			lhs.y = -lhs.y;
			lhs.z = -lhs.z;
			return lhs;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000FFEF File Offset: 0x0000E1EF
		public static Int3 operator +(Int3 lhs, Int3 rhs)
		{
			lhs.x += rhs.x;
			lhs.y += rhs.y;
			lhs.z += rhs.z;
			return lhs;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00010025 File Offset: 0x0000E225
		public static Int3 operator *(Int3 lhs, int rhs)
		{
			lhs.x *= rhs;
			lhs.y *= rhs;
			lhs.z *= rhs;
			return lhs;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0001004C File Offset: 0x0000E24C
		public static Int3 operator *(Int3 lhs, float rhs)
		{
			lhs.x = (int)Math.Round((double)((float)lhs.x * rhs));
			lhs.y = (int)Math.Round((double)((float)lhs.y * rhs));
			lhs.z = (int)Math.Round((double)((float)lhs.z * rhs));
			return lhs;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000100A0 File Offset: 0x0000E2A0
		public static Int3 operator *(Int3 lhs, double rhs)
		{
			lhs.x = (int)Math.Round((double)lhs.x * rhs);
			lhs.y = (int)Math.Round((double)lhs.y * rhs);
			lhs.z = (int)Math.Round((double)lhs.z * rhs);
			return lhs;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000100F0 File Offset: 0x0000E2F0
		public static Int3 operator /(Int3 lhs, float rhs)
		{
			lhs.x = (int)Math.Round((double)((float)lhs.x / rhs));
			lhs.y = (int)Math.Round((double)((float)lhs.y / rhs));
			lhs.z = (int)Math.Round((double)((float)lhs.z / rhs));
			return lhs;
		}

		// Token: 0x17000082 RID: 130
		public int this[int i]
		{
			get
			{
				if (i == 0)
				{
					return this.x;
				}
				if (i != 1)
				{
					return this.z;
				}
				return this.y;
			}
			set
			{
				if (i == 0)
				{
					this.x = value;
					return;
				}
				if (i == 1)
				{
					this.y = value;
					return;
				}
				this.z = value;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00010180 File Offset: 0x0000E380
		public static float Angle(Int3 lhs, Int3 rhs)
		{
			double num = (double)Int3.Dot(lhs, rhs) / ((double)lhs.magnitude * (double)rhs.magnitude);
			num = ((num < -1.0) ? (-1.0) : ((num > 1.0) ? 1.0 : num));
			return (float)Math.Acos(num);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000101DF File Offset: 0x0000E3DF
		public static int Dot(Int3 lhs, Int3 rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0001020A File Offset: 0x0000E40A
		public static long DotLong(Int3 lhs, Int3 rhs)
		{
			return (long)lhs.x * (long)rhs.x + (long)lhs.y * (long)rhs.y + (long)lhs.z * (long)rhs.z;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0001023B File Offset: 0x0000E43B
		public Int3 Normal2D()
		{
			return new Int3(this.z, this.y, -this.x);
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00010258 File Offset: 0x0000E458
		public float magnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0001028C File Offset: 0x0000E48C
		public int costMagnitude
		{
			get
			{
				return (int)Math.Round((double)this.magnitude);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0001029C File Offset: 0x0000E49C
		public float sqrMagnitude
		{
			get
			{
				double num = (double)this.x;
				double num2 = (double)this.y;
				double num3 = (double)this.z;
				return (float)(num * num + num2 * num2 + num3 * num3);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002CF RID: 719 RVA: 0x000102CC File Offset: 0x0000E4CC
		public long sqrMagnitudeLong
		{
			get
			{
				long num = (long)this.x;
				long num2 = (long)this.y;
				long num3 = (long)this.z;
				return num * num + num2 * num2 + num3 * num3;
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x000102FA File Offset: 0x0000E4FA
		public static implicit operator string(Int3 obj)
		{
			return obj.ToString();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0001030C File Offset: 0x0000E50C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"( ",
				this.x.ToString(),
				", ",
				this.y.ToString(),
				", ",
				this.z.ToString(),
				")"
			});
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010370 File Offset: 0x0000E570
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Int3 @int = (Int3)obj;
			return this.x == @int.x && this.y == @int.y && this.z == @int.z;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000103B5 File Offset: 0x0000E5B5
		public bool Equals(Int3 other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000103E3 File Offset: 0x0000E5E3
		public override int GetHashCode()
		{
			return (this.x * 73856093) ^ (this.y * 19349663) ^ (this.z * 83492791);
		}

		// Token: 0x040001DF RID: 479
		public int x;

		// Token: 0x040001E0 RID: 480
		public int y;

		// Token: 0x040001E1 RID: 481
		public int z;

		// Token: 0x040001E2 RID: 482
		public const int Precision = 1000;

		// Token: 0x040001E3 RID: 483
		public const float FloatPrecision = 1000f;

		// Token: 0x040001E4 RID: 484
		public const float PrecisionFactor = 0.001f;
	}
}

using System;

namespace Pathfinding
{
	// Token: 0x0200003E RID: 62
	public struct Int2 : IEquatable<Int2>
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x0001040B File Offset: 0x0000E60B
		public Int2(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0001041B File Offset: 0x0000E61B
		public long sqrMagnitudeLong
		{
			get
			{
				return (long)this.x * (long)this.x + (long)this.y * (long)this.y;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001043C File Offset: 0x0000E63C
		public static Int2 operator +(Int2 a, Int2 b)
		{
			return new Int2(a.x + b.x, a.y + b.y);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0001045D File Offset: 0x0000E65D
		public static Int2 operator -(Int2 a, Int2 b)
		{
			return new Int2(a.x - b.x, a.y - b.y);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001047E File Offset: 0x0000E67E
		public static bool operator ==(Int2 a, Int2 b)
		{
			return a.x == b.x && a.y == b.y;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001049E File Offset: 0x0000E69E
		public static bool operator !=(Int2 a, Int2 b)
		{
			return a.x != b.x || a.y != b.y;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000104C1 File Offset: 0x0000E6C1
		public static long DotLong(Int2 a, Int2 b)
		{
			return (long)a.x * (long)b.x + (long)a.y * (long)b.y;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000104E4 File Offset: 0x0000E6E4
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			Int2 @int = (Int2)o;
			return this.x == @int.x && this.y == @int.y;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001051B File Offset: 0x0000E71B
		public bool Equals(Int2 other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001053B File Offset: 0x0000E73B
		public override int GetHashCode()
		{
			return this.x * 49157 + this.y * 98317;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010556 File Offset: 0x0000E756
		public static Int2 Min(Int2 a, Int2 b)
		{
			return new Int2(Math.Min(a.x, b.x), Math.Min(a.y, b.y));
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0001057F File Offset: 0x0000E77F
		public static Int2 Max(Int2 a, Int2 b)
		{
			return new Int2(Math.Max(a.x, b.x), Math.Max(a.y, b.y));
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public static Int2 FromInt3XZ(Int3 o)
		{
			return new Int2(o.x, o.z);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000105BB File Offset: 0x0000E7BB
		public static Int3 ToInt3XZ(Int2 o)
		{
			return new Int3(o.x, 0, o.y);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000105D0 File Offset: 0x0000E7D0
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"(",
				this.x.ToString(),
				", ",
				this.y.ToString(),
				")"
			});
		}

		// Token: 0x040001E5 RID: 485
		public int x;

		// Token: 0x040001E6 RID: 486
		public int y;
	}
}

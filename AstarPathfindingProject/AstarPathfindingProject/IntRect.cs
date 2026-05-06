using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public struct IntRect
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x000087EE File Offset: 0x000069EE
		public IntRect(int xmin, int ymin, int xmax, int ymax)
		{
			this.xmin = xmin;
			this.xmax = xmax;
			this.ymin = ymin;
			this.ymax = ymax;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000880D File Offset: 0x00006A0D
		public bool Contains(int x, int y)
		{
			return x >= this.xmin && y >= this.ymin && x <= this.xmax && y <= this.ymax;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00008838 File Offset: 0x00006A38
		public int Width
		{
			get
			{
				return this.xmax - this.xmin + 1;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00008849 File Offset: 0x00006A49
		public int Height
		{
			get
			{
				return this.ymax - this.ymin + 1;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000885A File Offset: 0x00006A5A
		public int Area
		{
			get
			{
				return this.Width * this.Height;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00008869 File Offset: 0x00006A69
		public bool IsValid()
		{
			return this.xmin <= this.xmax && this.ymin <= this.ymax;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000888C File Offset: 0x00006A8C
		public static bool operator ==(IntRect a, IntRect b)
		{
			return a.xmin == b.xmin && a.xmax == b.xmax && a.ymin == b.ymin && a.ymax == b.ymax;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000088C8 File Offset: 0x00006AC8
		public static bool operator !=(IntRect a, IntRect b)
		{
			return a.xmin != b.xmin || a.xmax != b.xmax || a.ymin != b.ymin || a.ymax != b.ymax;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00008908 File Offset: 0x00006B08
		public override bool Equals(object obj)
		{
			IntRect intRect = (IntRect)obj;
			return this.xmin == intRect.xmin && this.xmax == intRect.xmax && this.ymin == intRect.ymin && this.ymax == intRect.ymax;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00008956 File Offset: 0x00006B56
		public override int GetHashCode()
		{
			return (this.xmin * 131071) ^ (this.xmax * 3571) ^ (this.ymin * 3109) ^ (this.ymax * 7);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00008988 File Offset: 0x00006B88
		public static IntRect Intersection(IntRect a, IntRect b)
		{
			return new IntRect(Math.Max(a.xmin, b.xmin), Math.Max(a.ymin, b.ymin), Math.Min(a.xmax, b.xmax), Math.Min(a.ymax, b.ymax));
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000089DE File Offset: 0x00006BDE
		public static bool Intersects(IntRect a, IntRect b)
		{
			return a.xmin <= b.xmax && a.ymin <= b.ymax && a.xmax >= b.xmin && a.ymax >= b.ymin;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00008A20 File Offset: 0x00006C20
		public static IntRect Union(IntRect a, IntRect b)
		{
			return new IntRect(Math.Min(a.xmin, b.xmin), Math.Min(a.ymin, b.ymin), Math.Max(a.xmax, b.xmax), Math.Max(a.ymax, b.ymax));
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00008A76 File Offset: 0x00006C76
		public IntRect ExpandToContain(int x, int y)
		{
			return new IntRect(Math.Min(this.xmin, x), Math.Min(this.ymin, y), Math.Max(this.xmax, x), Math.Max(this.ymax, y));
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00008AAD File Offset: 0x00006CAD
		public IntRect Expand(int range)
		{
			return new IntRect(this.xmin - range, this.ymin - range, this.xmax + range, this.ymax + range);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00008AD4 File Offset: 0x00006CD4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[x: ",
				this.xmin.ToString(),
				"...",
				this.xmax.ToString(),
				", y: ",
				this.ymin.ToString(),
				"...",
				this.ymax.ToString(),
				"]"
			});
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008B50 File Offset: 0x00006D50
		public void DebugDraw(GraphTransform transform, Color color)
		{
			Vector3 vector = transform.Transform(new Vector3((float)this.xmin, 0f, (float)this.ymin));
			Vector3 vector2 = transform.Transform(new Vector3((float)this.xmin, 0f, (float)this.ymax));
			Vector3 vector3 = transform.Transform(new Vector3((float)this.xmax, 0f, (float)this.ymax));
			Vector3 vector4 = transform.Transform(new Vector3((float)this.xmax, 0f, (float)this.ymin));
			Debug.DrawLine(vector, vector2, color);
			Debug.DrawLine(vector2, vector3, color);
			Debug.DrawLine(vector3, vector4, color);
			Debug.DrawLine(vector4, vector, color);
		}

		// Token: 0x04000110 RID: 272
		public int xmin;

		// Token: 0x04000111 RID: 273
		public int ymin;

		// Token: 0x04000112 RID: 274
		public int xmax;

		// Token: 0x04000113 RID: 275
		public int ymax;
	}
}

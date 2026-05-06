using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000BC RID: 188
	public class PathInterpolator
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00035A88 File Offset: 0x00033C88
		public virtual Vector3 position
		{
			get
			{
				float num = ((this.currentSegmentLength > 0.0001f) ? ((this.currentDistance - this.distanceToSegmentStart) / this.currentSegmentLength) : 0f);
				return Vector3.Lerp(this.path[this.segmentIndex], this.path[this.segmentIndex + 1], num);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00035AE8 File Offset: 0x00033CE8
		public Vector3 endPoint
		{
			get
			{
				return this.path[this.path.Count - 1];
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00035B02 File Offset: 0x00033D02
		public Vector3 tangent
		{
			get
			{
				return this.path[this.segmentIndex + 1] - this.path[this.segmentIndex];
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00035B2D File Offset: 0x00033D2D
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00035B3C File Offset: 0x00033D3C
		public float remainingDistance
		{
			get
			{
				return this.totalDistance - this.distance;
			}
			set
			{
				this.distance = this.totalDistance - value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00035B4C File Offset: 0x00033D4C
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x00035B54 File Offset: 0x00033D54
		public float distance
		{
			get
			{
				return this.currentDistance;
			}
			set
			{
				this.currentDistance = value;
				while (this.currentDistance < this.distanceToSegmentStart)
				{
					if (this.segmentIndex <= 0)
					{
						break;
					}
					this.PrevSegment();
				}
				while (this.currentDistance > this.distanceToSegmentStart + this.currentSegmentLength && this.segmentIndex < this.path.Count - 2)
				{
					this.NextSegment();
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00035BB9 File Offset: 0x00033DB9
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00035BC1 File Offset: 0x00033DC1
		public int segmentIndex { get; private set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00035BCA File Offset: 0x00033DCA
		public bool valid
		{
			get
			{
				return this.path != null;
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00035BD8 File Offset: 0x00033DD8
		public void GetRemainingPath(List<Vector3> buffer)
		{
			if (!this.valid)
			{
				throw new Exception("PathInterpolator is not valid");
			}
			buffer.Add(this.position);
			for (int i = this.segmentIndex + 1; i < this.path.Count; i++)
			{
				buffer.Add(this.path[i]);
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00035C34 File Offset: 0x00033E34
		public void SetPath(List<Vector3> path)
		{
			this.path = path;
			this.currentDistance = 0f;
			this.segmentIndex = 0;
			this.distanceToSegmentStart = 0f;
			if (path == null)
			{
				this.totalDistance = float.PositiveInfinity;
				this.currentSegmentLength = float.PositiveInfinity;
				return;
			}
			if (path.Count < 2)
			{
				throw new ArgumentException("Path must have a length of at least 2");
			}
			this.currentSegmentLength = (path[1] - path[0]).magnitude;
			this.totalDistance = 0f;
			Vector3 vector = path[0];
			for (int i = 1; i < path.Count; i++)
			{
				Vector3 vector2 = path[i];
				this.totalDistance += (vector2 - vector).magnitude;
				vector = vector2;
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00035D00 File Offset: 0x00033F00
		public void MoveToSegment(int index, float fractionAlongSegment)
		{
			if (this.path == null)
			{
				return;
			}
			if (index < 0 || index >= this.path.Count - 1)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			while (this.segmentIndex > index)
			{
				this.PrevSegment();
			}
			while (this.segmentIndex < index)
			{
				this.NextSegment();
			}
			this.distance = this.distanceToSegmentStart + Mathf.Clamp01(fractionAlongSegment) * this.currentSegmentLength;
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00035D70 File Offset: 0x00033F70
		public void MoveToClosestPoint(Vector3 point)
		{
			if (this.path == null)
			{
				return;
			}
			float num = float.PositiveInfinity;
			float num2 = 0f;
			int num3 = 0;
			for (int i = 0; i < this.path.Count - 1; i++)
			{
				float num4 = VectorMath.ClosestPointOnLineFactor(this.path[i], this.path[i + 1], point);
				Vector3 vector = Vector3.Lerp(this.path[i], this.path[i + 1], num4);
				float sqrMagnitude = (point - vector).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					num2 = num4;
					num3 = i;
				}
			}
			this.MoveToSegment(num3, num2);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00035E1C File Offset: 0x0003401C
		public void MoveToLocallyClosestPoint(Vector3 point, bool allowForwards = true, bool allowBackwards = true)
		{
			if (this.path == null)
			{
				return;
			}
			while (allowForwards && this.segmentIndex < this.path.Count - 2)
			{
				if ((this.path[this.segmentIndex + 1] - point).sqrMagnitude > (this.path[this.segmentIndex] - point).sqrMagnitude)
				{
					break;
				}
				this.NextSegment();
			}
			while (allowBackwards && this.segmentIndex > 0 && (this.path[this.segmentIndex - 1] - point).sqrMagnitude <= (this.path[this.segmentIndex] - point).sqrMagnitude)
			{
				this.PrevSegment();
			}
			float num = 0f;
			float num2 = 0f;
			float num3 = float.PositiveInfinity;
			float num4 = float.PositiveInfinity;
			if (this.segmentIndex > 0)
			{
				num = VectorMath.ClosestPointOnLineFactor(this.path[this.segmentIndex - 1], this.path[this.segmentIndex], point);
				num3 = (Vector3.Lerp(this.path[this.segmentIndex - 1], this.path[this.segmentIndex], num) - point).sqrMagnitude;
			}
			if (this.segmentIndex < this.path.Count - 1)
			{
				num2 = VectorMath.ClosestPointOnLineFactor(this.path[this.segmentIndex], this.path[this.segmentIndex + 1], point);
				num4 = (Vector3.Lerp(this.path[this.segmentIndex], this.path[this.segmentIndex + 1], num2) - point).sqrMagnitude;
			}
			if (num3 < num4)
			{
				this.MoveToSegment(this.segmentIndex - 1, num);
				return;
			}
			this.MoveToSegment(this.segmentIndex, num2);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00036010 File Offset: 0x00034210
		public void MoveToCircleIntersection2D(Vector3 circleCenter3D, float radius, IMovementPlane transform)
		{
			if (this.path == null)
			{
				return;
			}
			while (this.segmentIndex < this.path.Count - 2 && VectorMath.ClosestPointOnLineFactor(this.path[this.segmentIndex], this.path[this.segmentIndex + 1], circleCenter3D) > 1f)
			{
				this.NextSegment();
			}
			Vector2 vector = transform.ToPlane(circleCenter3D);
			while (this.segmentIndex < this.path.Count - 2 && (transform.ToPlane(this.path[this.segmentIndex + 1]) - vector).sqrMagnitude <= radius * radius)
			{
				this.NextSegment();
			}
			float num = VectorMath.LineCircleIntersectionFactor(vector, transform.ToPlane(this.path[this.segmentIndex]), transform.ToPlane(this.path[this.segmentIndex + 1]), radius);
			this.MoveToSegment(this.segmentIndex, num);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00036118 File Offset: 0x00034318
		protected virtual void PrevSegment()
		{
			int segmentIndex = this.segmentIndex;
			this.segmentIndex = segmentIndex - 1;
			this.currentSegmentLength = (this.path[this.segmentIndex + 1] - this.path[this.segmentIndex]).magnitude;
			this.distanceToSegmentStart -= this.currentSegmentLength;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00036180 File Offset: 0x00034380
		protected virtual void NextSegment()
		{
			int segmentIndex = this.segmentIndex;
			this.segmentIndex = segmentIndex + 1;
			this.distanceToSegmentStart += this.currentSegmentLength;
			this.currentSegmentLength = (this.path[this.segmentIndex + 1] - this.path[this.segmentIndex]).magnitude;
		}

		// Token: 0x040004BD RID: 1213
		private List<Vector3> path;

		// Token: 0x040004BE RID: 1214
		private float distanceToSegmentStart;

		// Token: 0x040004BF RID: 1215
		private float currentDistance;

		// Token: 0x040004C0 RID: 1216
		private float currentSegmentLength = float.PositiveInfinity;

		// Token: 0x040004C1 RID: 1217
		private float totalDistance = float.PositiveInfinity;
	}
}

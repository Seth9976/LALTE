using System;
using UnityEngine;
using UnityEngine.AI;

namespace RootMotion.Demos
{
	// Token: 0x020001A3 RID: 419
	[Serializable]
	public class Navigator
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0000D9A6 File Offset: 0x0000BBA6
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0000D9AE File Offset: 0x0000BBAE
		public Vector3 normalizedDeltaPosition { get; private set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0000D9B7 File Offset: 0x0000BBB7
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0000D9BF File Offset: 0x0000BBBF
		public Navigator.State state { get; private set; }

		// Token: 0x06000B4B RID: 2891 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		public void Initiate(Transform transform)
		{
			this.transform = transform;
			this.path = new NavMeshPath();
			this.initiated = true;
			this.cornerIndex = 0;
			this.corners = new Vector3[0];
			this.state = Navigator.State.Idle;
			this.lastTargetPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0000DA24 File Offset: 0x0000BC24
		public void Update(Vector3 targetPosition)
		{
			if (!this.initiated)
			{
				Debug.LogError("Trying to update an uninitiated Navigator.");
				return;
			}
			switch (this.state)
			{
			case Navigator.State.Idle:
				if (this.activeTargetSeeking && Time.time > this.nextPathTime)
				{
					this.CalculatePath(targetPosition);
				}
				break;
			case Navigator.State.Seeking:
				this.normalizedDeltaPosition = Vector3.zero;
				if (this.path.status == NavMeshPathStatus.PathComplete)
				{
					this.corners = this.path.corners;
					this.cornerIndex = 0;
					if (this.corners.Length == 0)
					{
						Debug.LogWarning("Zero Corner Path", this.transform);
						this.Stop();
					}
					else
					{
						this.state = Navigator.State.OnPath;
					}
				}
				if (this.path.status == NavMeshPathStatus.PathPartial)
				{
					Debug.LogWarning("Path Partial", this.transform);
				}
				if (this.path.status == NavMeshPathStatus.PathInvalid)
				{
					Debug.LogWarning("Path Invalid", this.transform);
					return;
				}
				break;
			case Navigator.State.OnPath:
				if (this.activeTargetSeeking && Time.time > this.nextPathTime && this.HorDistance(targetPosition, this.lastTargetPosition) > this.recalculateOnPathDistance)
				{
					this.CalculatePath(targetPosition);
					return;
				}
				if (this.cornerIndex < this.corners.Length)
				{
					Vector3 vector = this.corners[this.cornerIndex] - this.transform.position;
					vector.y = 0f;
					float magnitude = vector.magnitude;
					if (magnitude > 0f)
					{
						this.normalizedDeltaPosition = vector / vector.magnitude;
					}
					else
					{
						this.normalizedDeltaPosition = Vector3.zero;
					}
					if (magnitude < this.cornerRadius)
					{
						this.cornerIndex++;
						if (this.cornerIndex >= this.corners.Length)
						{
							this.Stop();
							return;
						}
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0000DBE1 File Offset: 0x0000BDE1
		private void CalculatePath(Vector3 targetPosition)
		{
			if (this.Find(targetPosition))
			{
				this.lastTargetPosition = targetPosition;
				this.state = Navigator.State.Seeking;
			}
			else
			{
				this.Stop();
			}
			this.nextPathTime = Time.time + this.nextPathInterval;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0000DC14 File Offset: 0x0000BE14
		private bool Find(Vector3 targetPosition)
		{
			if (this.HorDistance(this.transform.position, targetPosition) < this.cornerRadius * 2f)
			{
				return false;
			}
			if (NavMesh.CalculatePath(this.transform.position, targetPosition, -1, this.path))
			{
				return true;
			}
			NavMeshHit navMeshHit = default(NavMeshHit);
			return NavMesh.SamplePosition(targetPosition, out navMeshHit, this.maxSampleDistance, -1) && NavMesh.CalculatePath(this.transform.position, navMeshHit.position, -1, this.path);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0000DC9B File Offset: 0x0000BE9B
		private void Stop()
		{
			this.state = Navigator.State.Idle;
			this.normalizedDeltaPosition = Vector3.zero;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		private float HorDistance(Vector3 p1, Vector3 p2)
		{
			return Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(p2.x, p2.z));
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		public void Visualize()
		{
			if (this.state == Navigator.State.Idle)
			{
				Gizmos.color = Color.gray;
			}
			if (this.state == Navigator.State.Seeking)
			{
				Gizmos.color = Color.red;
			}
			if (this.state == Navigator.State.OnPath)
			{
				Gizmos.color = Color.green;
			}
			if (this.corners.Length != 0 && this.state == Navigator.State.OnPath && this.cornerIndex == 0)
			{
				Gizmos.DrawLine(this.transform.position, this.corners[0]);
			}
			for (int i = 0; i < this.corners.Length; i++)
			{
				Gizmos.DrawSphere(this.corners[i], 0.1f);
			}
			if (this.corners.Length > 1)
			{
				for (int j = 0; j < this.corners.Length - 1; j++)
				{
					Gizmos.DrawLine(this.corners[j], this.corners[j + 1]);
				}
			}
			Gizmos.color = Color.white;
		}

		// Token: 0x040007BF RID: 1983
		[Tooltip("Should this Navigator be actively seeking a path.")]
		public bool activeTargetSeeking;

		// Token: 0x040007C0 RID: 1984
		[Tooltip("Increase this value if the character starts running in a circle, not able to reach the corner because of a too large turning radius.")]
		public float cornerRadius = 0.5f;

		// Token: 0x040007C1 RID: 1985
		[Tooltip("Recalculate path if target position has moved by this distance from the position it was at when the path was originally calculated")]
		public float recalculateOnPathDistance = 1f;

		// Token: 0x040007C2 RID: 1986
		[Tooltip("Sample within this distance from sourcePosition.")]
		public float maxSampleDistance = 5f;

		// Token: 0x040007C3 RID: 1987
		[Tooltip("Interval of updating the path")]
		public float nextPathInterval = 3f;

		// Token: 0x040007C6 RID: 1990
		private Transform transform;

		// Token: 0x040007C7 RID: 1991
		private int cornerIndex;

		// Token: 0x040007C8 RID: 1992
		private Vector3[] corners = new Vector3[0];

		// Token: 0x040007C9 RID: 1993
		private NavMeshPath path;

		// Token: 0x040007CA RID: 1994
		private Vector3 lastTargetPosition;

		// Token: 0x040007CB RID: 1995
		private bool initiated;

		// Token: 0x040007CC RID: 1996
		private float nextPathTime;

		// Token: 0x02000265 RID: 613
		public enum State
		{
			// Token: 0x04000B91 RID: 2961
			Idle,
			// Token: 0x04000B92 RID: 2962
			Seeking,
			// Token: 0x04000B93 RID: 2963
			OnPath
		}
	}
}

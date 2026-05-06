using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000009 RID: 9
	[AddComponentMenu("Pathfinding/AI/RichAI (3D, for navmesh)")]
	public class RichAI : AIBase, IAstarAI
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000056B8 File Offset: 0x000038B8
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000056C0 File Offset: 0x000038C0
		public bool traversingOffMeshLink { get; protected set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000056C9 File Offset: 0x000038C9
		public float remainingDistance
		{
			get
			{
				return this.distanceToSteeringTarget + Vector3.Distance(this.steeringTarget, this.richPath.Endpoint);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000056E8 File Offset: 0x000038E8
		public bool reachedEndOfPath
		{
			get
			{
				return this.approachingPathEndpoint && this.distanceToSteeringTarget < this.endReachedDistance;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00005704 File Offset: 0x00003904
		public bool reachedDestination
		{
			get
			{
				if (!this.reachedEndOfPath)
				{
					return false;
				}
				if (this.approachingPathEndpoint && this.distanceToSteeringTarget + this.movementPlane.ToPlane(base.destination - this.richPath.Endpoint).magnitude > this.endReachedDistance)
				{
					return false;
				}
				if (this.orientation != OrientationMode.YAxisForward)
				{
					float num;
					this.movementPlane.ToPlane(base.destination - base.position, out num);
					float num2 = this.tr.localScale.y * this.height;
					if (num > num2 || (double)num < (double)(-(double)num2) * 0.5)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000057B5 File Offset: 0x000039B5
		public bool hasPath
		{
			get
			{
				return this.richPath.GetCurrentPart() != null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000057C5 File Offset: 0x000039C5
		public bool pathPending
		{
			get
			{
				return this.waitingForPathCalculation || this.delayUpdatePath;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000057D7 File Offset: 0x000039D7
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000057DF File Offset: 0x000039DF
		public Vector3 steeringTarget { get; protected set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000057E8 File Offset: 0x000039E8
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000057F0 File Offset: 0x000039F0
		float IAstarAI.radius
		{
			get
			{
				return this.radius;
			}
			set
			{
				this.radius = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000057F9 File Offset: 0x000039F9
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00005801 File Offset: 0x00003A01
		float IAstarAI.height
		{
			get
			{
				return this.height;
			}
			set
			{
				this.height = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000580A File Offset: 0x00003A0A
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00005812 File Offset: 0x00003A12
		float IAstarAI.maxSpeed
		{
			get
			{
				return this.maxSpeed;
			}
			set
			{
				this.maxSpeed = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000581B File Offset: 0x00003A1B
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00005823 File Offset: 0x00003A23
		bool IAstarAI.canSearch
		{
			get
			{
				return base.canSearch;
			}
			set
			{
				base.canSearch = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000582C File Offset: 0x00003A2C
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00005834 File Offset: 0x00003A34
		bool IAstarAI.canMove
		{
			get
			{
				return this.canMove;
			}
			set
			{
				this.canMove = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000583D File Offset: 0x00003A3D
		public bool approachingPartEndpoint
		{
			get
			{
				return this.lastCorner && this.nextCorners.Count == 1;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00005857 File Offset: 0x00003A57
		public bool approachingPathEndpoint
		{
			get
			{
				return this.approachingPartEndpoint && this.richPath.IsLastPart;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005870 File Offset: 0x00003A70
		public override void Teleport(Vector3 newPosition, bool clearPath = true)
		{
			NNInfo nninfo = ((AstarPath.active != null) ? AstarPath.active.GetNearest(newPosition) : default(NNInfo));
			float num;
			this.movementPlane.ToPlane(newPosition, out num);
			newPosition = this.movementPlane.ToWorld(this.movementPlane.ToPlane((nninfo.node != null) ? nninfo.position : newPosition), num);
			base.Teleport(newPosition, clearPath);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000058E2 File Offset: 0x00003AE2
		protected override void OnDisable()
		{
			base.OnDisable();
			this.traversingOffMeshLink = false;
			base.StopAllCoroutines();
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600012A RID: 298 RVA: 0x000058F7 File Offset: 0x00003AF7
		protected override bool shouldRecalculatePath
		{
			get
			{
				return base.shouldRecalculatePath && !this.traversingOffMeshLink;
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000590C File Offset: 0x00003B0C
		public override void SearchPath()
		{
			if (this.traversingOffMeshLink)
			{
				this.delayUpdatePath = true;
				return;
			}
			base.SearchPath();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005924 File Offset: 0x00003B24
		protected override void OnPathComplete(Path p)
		{
			this.waitingForPathCalculation = false;
			p.Claim(this);
			if (p.error)
			{
				p.Release(this, false);
				return;
			}
			if (this.traversingOffMeshLink)
			{
				this.delayUpdatePath = true;
			}
			else
			{
				this.richPath.Initialize(this.seeker, p, true, this.funnelSimplification);
				RichFunnel richFunnel = this.richPath.GetCurrentPart() as RichFunnel;
				if (richFunnel != null)
				{
					if (this.updatePosition)
					{
						this.simulatedPosition = this.tr.position;
					}
					Vector2 vector = this.movementPlane.ToPlane(this.UpdateTarget(richFunnel));
					this.steeringTarget = this.nextCorners[0];
					Vector2 vector2 = this.movementPlane.ToPlane(this.steeringTarget);
					this.distanceToSteeringTarget = (vector2 - vector).magnitude;
					if (this.lastCorner && this.nextCorners.Count == 1 && this.distanceToSteeringTarget <= this.endReachedDistance)
					{
						this.NextPart();
					}
				}
			}
			p.Release(this, false);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005A2B File Offset: 0x00003C2B
		protected override void ClearPath()
		{
			base.CancelCurrentPathRequest();
			this.richPath.Clear();
			this.lastCorner = false;
			this.delayUpdatePath = false;
			this.distanceToSteeringTarget = float.PositiveInfinity;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005A58 File Offset: 0x00003C58
		protected void NextPart()
		{
			if (!this.richPath.CompletedAllParts)
			{
				if (!this.richPath.IsLastPart)
				{
					this.lastCorner = false;
				}
				this.richPath.NextPart();
				if (this.richPath.CompletedAllParts)
				{
					this.OnTargetReached();
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public void GetRemainingPath(List<Vector3> buffer, out bool stale)
		{
			this.richPath.GetRemainingPath(buffer, this.simulatedPosition, out stale);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005AB9 File Offset: 0x00003CB9
		protected virtual void OnTargetReached()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005ABC File Offset: 0x00003CBC
		protected virtual Vector3 UpdateTarget(RichFunnel fn)
		{
			this.nextCorners.Clear();
			bool flag;
			Vector3 vector = fn.Update(this.simulatedPosition, this.nextCorners, 2, out this.lastCorner, out flag);
			if (flag && !this.waitingForPathCalculation && base.canSearch)
			{
				this.SearchPath();
			}
			return vector;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005B08 File Offset: 0x00003D08
		protected override void MovementUpdateInternal(float deltaTime, out Vector3 nextPosition, out Quaternion nextRotation)
		{
			if (this.updatePosition)
			{
				this.simulatedPosition = this.tr.position;
			}
			if (this.updateRotation)
			{
				this.simulatedRotation = this.tr.rotation;
			}
			RichPathPart currentPart = this.richPath.GetCurrentPart();
			if (currentPart is RichSpecial)
			{
				if (!this.traversingOffMeshLink && !this.richPath.CompletedAllParts)
				{
					base.StartCoroutine(this.TraverseSpecial(currentPart as RichSpecial));
				}
				nextPosition = (this.steeringTarget = this.simulatedPosition);
				nextRotation = base.rotation;
				return;
			}
			RichFunnel richFunnel = currentPart as RichFunnel;
			if (richFunnel != null && !base.isStopped)
			{
				this.TraverseFunnel(richFunnel, deltaTime, out nextPosition, out nextRotation);
				return;
			}
			this.velocity2D -= Vector2.ClampMagnitude(this.velocity2D, this.acceleration * deltaTime);
			this.FinalMovement(this.simulatedPosition, deltaTime, float.PositiveInfinity, 1f, out nextPosition, out nextRotation);
			this.steeringTarget = this.simulatedPosition;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005C0C File Offset: 0x00003E0C
		private void TraverseFunnel(RichFunnel fn, float deltaTime, out Vector3 nextPosition, out Quaternion nextRotation)
		{
			Vector3 vector = this.UpdateTarget(fn);
			float num;
			Vector2 vector2 = this.movementPlane.ToPlane(vector, out num);
			if (Time.frameCount % 5 == 0 && this.wallForce > 0f && this.wallDist > 0f)
			{
				this.wallBuffer.Clear();
				fn.FindWalls(this.wallBuffer, this.wallDist);
			}
			this.steeringTarget = this.nextCorners[0];
			Vector2 vector3 = this.movementPlane.ToPlane(this.steeringTarget);
			Vector2 vector4 = vector3 - vector2;
			Vector2 vector5 = VectorMath.Normalize(vector4, out this.distanceToSteeringTarget);
			Vector2 vector6 = this.CalculateWallForce(vector2, num, vector5);
			Vector2 vector7;
			if (this.approachingPartEndpoint)
			{
				vector7 = ((this.slowdownTime > 0f) ? Vector2.zero : (vector5 * this.maxSpeed));
				vector6 *= Math.Min(this.distanceToSteeringTarget / 0.5f, 1f);
				if (this.distanceToSteeringTarget <= this.endReachedDistance)
				{
					this.NextPart();
				}
			}
			else
			{
				vector7 = (((this.nextCorners.Count > 1) ? this.movementPlane.ToPlane(this.nextCorners[1]) : (vector2 + 2f * vector4)) - vector3).normalized * this.maxSpeed;
			}
			Vector2 vector8 = this.movementPlane.ToPlane(this.simulatedRotation * ((this.orientation == OrientationMode.YAxisForward) ? Vector3.up : Vector3.forward));
			Vector2 vector9 = MovementUtilities.CalculateAccelerationToReachPoint(vector3 - vector2, vector7, this.velocity2D, this.acceleration, this.rotationSpeed, this.maxSpeed, vector8);
			this.velocity2D += (vector9 + vector6 * this.wallForce) * deltaTime;
			float num2 = this.distanceToSteeringTarget + Vector3.Distance(this.steeringTarget, fn.exactEnd);
			float num3 = ((num2 < this.maxSpeed * this.slowdownTime) ? Mathf.Sqrt(num2 / (this.maxSpeed * this.slowdownTime)) : 1f);
			this.FinalMovement(vector, deltaTime, num2, num3, out nextPosition, out nextRotation);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005E48 File Offset: 0x00004048
		private void FinalMovement(Vector3 position3D, float deltaTime, float distanceToEndOfPath, float slowdownFactor, out Vector3 nextPosition, out Quaternion nextRotation)
		{
			Vector2 vector = this.movementPlane.ToPlane(this.simulatedRotation * ((this.orientation == OrientationMode.YAxisForward) ? Vector3.up : Vector3.forward));
			this.velocity2D = MovementUtilities.ClampVelocity(this.velocity2D, this.maxSpeed, slowdownFactor, this.slowWhenNotFacingTarget && this.enableRotation, vector);
			base.ApplyGravity(deltaTime);
			if (this.rvoController != null && this.rvoController.enabled)
			{
				Vector3 vector2 = position3D + this.movementPlane.ToWorld(Vector2.ClampMagnitude(this.velocity2D, distanceToEndOfPath), 0f);
				this.rvoController.SetTarget(vector2, this.velocity2D.magnitude, this.maxSpeed);
			}
			Vector2 vector3 = (this.lastDeltaPosition = base.CalculateDeltaToMoveThisFrame(this.movementPlane.ToPlane(position3D), distanceToEndOfPath, deltaTime));
			float num = (this.approachingPartEndpoint ? Mathf.Clamp01(1.1f * slowdownFactor - 0.1f) : 1f);
			nextRotation = (this.enableRotation ? base.SimulateRotationTowards(vector3, this.rotationSpeed * num * deltaTime) : this.simulatedRotation);
			nextPosition = position3D + this.movementPlane.ToWorld(vector3, this.verticalVelocity * deltaTime);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005F9C File Offset: 0x0000419C
		protected override Vector3 ClampToNavmesh(Vector3 position, out bool positionChanged)
		{
			if (this.richPath != null)
			{
				RichFunnel richFunnel = this.richPath.GetCurrentPart() as RichFunnel;
				if (richFunnel != null)
				{
					Vector3 vector = richFunnel.ClampToNavmesh(position);
					Vector2 vector2 = this.movementPlane.ToPlane(vector - position);
					float sqrMagnitude = vector2.sqrMagnitude;
					if (sqrMagnitude > 1.0000001E-06f)
					{
						this.velocity2D -= vector2 * Vector2.Dot(vector2, this.velocity2D) / sqrMagnitude;
						if (this.rvoController != null && this.rvoController.enabled)
						{
							this.rvoController.SetCollisionNormal(vector2);
						}
						positionChanged = true;
						return position + this.movementPlane.ToWorld(vector2, 0f);
					}
				}
			}
			positionChanged = false;
			return position;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000606C File Offset: 0x0000426C
		private Vector2 CalculateWallForce(Vector2 position, float elevation, Vector2 directionToTarget)
		{
			if (this.wallForce <= 0f || this.wallDist <= 0f)
			{
				return Vector2.zero;
			}
			float num = 0f;
			float num2 = 0f;
			Vector3 vector = this.movementPlane.ToWorld(position, elevation);
			for (int i = 0; i < this.wallBuffer.Count; i += 2)
			{
				float sqrMagnitude = (VectorMath.ClosestPointOnSegment(this.wallBuffer[i], this.wallBuffer[i + 1], vector) - vector).sqrMagnitude;
				if (sqrMagnitude <= this.wallDist * this.wallDist)
				{
					Vector2 normalized = this.movementPlane.ToPlane(this.wallBuffer[i + 1] - this.wallBuffer[i]).normalized;
					float num3 = Vector2.Dot(directionToTarget, normalized);
					float num4 = 1f - Math.Max(0f, 2f * (sqrMagnitude / (this.wallDist * this.wallDist)) - 1f);
					if (num3 > 0f)
					{
						num2 = Math.Max(num2, num3 * num4);
					}
					else
					{
						num = Math.Max(num, -num3 * num4);
					}
				}
			}
			return new Vector2(directionToTarget.y, -directionToTarget.x) * (num2 - num);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000061BF File Offset: 0x000043BF
		protected virtual IEnumerator TraverseSpecial(RichSpecial link)
		{
			this.traversingOffMeshLink = true;
			this.velocity2D = Vector3.zero;
			IEnumerator enumerator = ((this.onTraverseOffMeshLink != null) ? this.onTraverseOffMeshLink(link) : this.TraverseOffMeshLinkFallback(link));
			yield return base.StartCoroutine(enumerator);
			this.traversingOffMeshLink = false;
			this.NextPart();
			if (this.delayUpdatePath)
			{
				this.delayUpdatePath = false;
				if (base.canSearch)
				{
					this.SearchPath();
				}
			}
			yield break;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000061D5 File Offset: 0x000043D5
		protected IEnumerator TraverseOffMeshLinkFallback(RichSpecial link)
		{
			float duration = ((this.maxSpeed > 0f) ? (Vector3.Distance(link.second.position, link.first.position) / this.maxSpeed) : 1f);
			float startTime = Time.time;
			for (;;)
			{
				Vector3 vector = Vector3.Lerp(link.first.position, link.second.position, Mathf.InverseLerp(startTime, startTime + duration, Time.time));
				if (this.updatePosition)
				{
					this.tr.position = vector;
				}
				else
				{
					this.simulatedPosition = vector;
				}
				if (Time.time >= startTime + duration)
				{
					break;
				}
				yield return null;
			}
			yield break;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000061EC File Offset: 0x000043EC
		protected override void OnDrawGizmos()
		{
			base.OnDrawGizmos();
			if (this.tr != null)
			{
				Gizmos.color = RichAI.GizmoColorPath;
				Vector3 vector = base.position;
				for (int i = 0; i < this.nextCorners.Count; i++)
				{
					Gizmos.DrawLine(vector, this.nextCorners[i]);
					vector = this.nextCorners[i];
				}
			}
		}

		// Token: 0x04000096 RID: 150
		public float acceleration = 5f;

		// Token: 0x04000097 RID: 151
		public float rotationSpeed = 360f;

		// Token: 0x04000098 RID: 152
		public float slowdownTime = 0.5f;

		// Token: 0x04000099 RID: 153
		public float endReachedDistance = 0.01f;

		// Token: 0x0400009A RID: 154
		public float wallForce = 3f;

		// Token: 0x0400009B RID: 155
		public float wallDist = 1f;

		// Token: 0x0400009C RID: 156
		public bool funnelSimplification;

		// Token: 0x0400009D RID: 157
		public bool slowWhenNotFacingTarget = true;

		// Token: 0x0400009E RID: 158
		public Func<RichSpecial, IEnumerator> onTraverseOffMeshLink;

		// Token: 0x0400009F RID: 159
		protected readonly RichPath richPath = new RichPath();

		// Token: 0x040000A0 RID: 160
		protected bool delayUpdatePath;

		// Token: 0x040000A1 RID: 161
		protected bool lastCorner;

		// Token: 0x040000A2 RID: 162
		protected float distanceToSteeringTarget = float.PositiveInfinity;

		// Token: 0x040000A3 RID: 163
		protected readonly List<Vector3> nextCorners = new List<Vector3>();

		// Token: 0x040000A4 RID: 164
		protected readonly List<Vector3> wallBuffer = new List<Vector3>();

		// Token: 0x040000A7 RID: 167
		protected static readonly Color GizmoColorPath = new Color(0.03137255f, 0.30588236f, 0.7607843f);
	}
}

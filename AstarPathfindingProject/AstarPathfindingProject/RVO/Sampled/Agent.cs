using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.RVO.Sampled
{
	// Token: 0x020000D5 RID: 213
	public class Agent : IAgent
	{
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0003BE08 File Offset: 0x0003A008
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x0003BE10 File Offset: 0x0003A010
		public Vector2 Position { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0003BE19 File Offset: 0x0003A019
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0003BE21 File Offset: 0x0003A021
		public float ElevationCoordinate { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0003BE2A File Offset: 0x0003A02A
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0003BE32 File Offset: 0x0003A032
		public Vector2 CalculatedTargetPoint { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0003BE3B File Offset: 0x0003A03B
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0003BE43 File Offset: 0x0003A043
		public float CalculatedSpeed { get; private set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0003BE4C File Offset: 0x0003A04C
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0003BE54 File Offset: 0x0003A054
		public bool Locked { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0003BE5D File Offset: 0x0003A05D
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0003BE65 File Offset: 0x0003A065
		public float Radius { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0003BE6E File Offset: 0x0003A06E
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0003BE76 File Offset: 0x0003A076
		public float Height { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0003BE7F File Offset: 0x0003A07F
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0003BE87 File Offset: 0x0003A087
		public float AgentTimeHorizon { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0003BE90 File Offset: 0x0003A090
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0003BE98 File Offset: 0x0003A098
		public float ObstacleTimeHorizon { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0003BEA1 File Offset: 0x0003A0A1
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0003BEA9 File Offset: 0x0003A0A9
		public int MaxNeighbours { get; set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0003BEB2 File Offset: 0x0003A0B2
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0003BEBA File Offset: 0x0003A0BA
		public int NeighbourCount { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0003BEC3 File Offset: 0x0003A0C3
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x0003BECB File Offset: 0x0003A0CB
		public RVOLayer Layer { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0003BED4 File Offset: 0x0003A0D4
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x0003BEDC File Offset: 0x0003A0DC
		public RVOLayer CollidesWith { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0003BEE5 File Offset: 0x0003A0E5
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0003BEED File Offset: 0x0003A0ED
		public bool DebugDraw
		{
			get
			{
				return this.debugDraw;
			}
			set
			{
				this.debugDraw = value && this.simulator != null && !this.simulator.Multithreading;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0003BF11 File Offset: 0x0003A111
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0003BF19 File Offset: 0x0003A119
		public float Priority { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0003BF22 File Offset: 0x0003A122
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x0003BF2A File Offset: 0x0003A12A
		public Action PreCalculationCallback { private get; set; }

		// Token: 0x06000945 RID: 2373 RVA: 0x0003BF33 File Offset: 0x0003A133
		public void SetTarget(Vector2 targetPoint, float desiredSpeed, float maxSpeed)
		{
			maxSpeed = Math.Max(maxSpeed, 0f);
			desiredSpeed = Math.Min(Math.Max(desiredSpeed, 0f), maxSpeed);
			this.nextTargetPoint = targetPoint;
			this.nextDesiredSpeed = desiredSpeed;
			this.nextMaxSpeed = maxSpeed;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0003BF6A File Offset: 0x0003A16A
		public void SetCollisionNormal(Vector2 normal)
		{
			this.collisionNormal = normal;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0003BF74 File Offset: 0x0003A174
		public void ForceSetVelocity(Vector2 velocity)
		{
			this.nextTargetPoint = (this.CalculatedTargetPoint = this.position + velocity * 1000f);
			this.nextDesiredSpeed = (this.CalculatedSpeed = velocity.magnitude);
			this.manuallyControlled = true;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0003BFC3 File Offset: 0x0003A1C3
		public List<ObstacleVertex> NeighbourObstacles
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0003BFC8 File Offset: 0x0003A1C8
		public Agent(Vector2 pos, float elevationCoordinate)
		{
			this.AgentTimeHorizon = 2f;
			this.ObstacleTimeHorizon = 2f;
			this.Height = 5f;
			this.Radius = 5f;
			this.MaxNeighbours = 10;
			this.Locked = false;
			this.Position = pos;
			this.ElevationCoordinate = elevationCoordinate;
			this.Layer = RVOLayer.DefaultAgent;
			this.CollidesWith = (RVOLayer)(-1);
			this.Priority = 0.5f;
			this.CalculatedTargetPoint = pos;
			this.CalculatedSpeed = 0f;
			this.SetTarget(pos, 0f, 0f);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0003C08C File Offset: 0x0003A28C
		public void BufferSwitch()
		{
			this.radius = this.Radius;
			this.height = this.Height;
			this.maxSpeed = this.nextMaxSpeed;
			this.desiredSpeed = this.nextDesiredSpeed;
			this.agentTimeHorizon = this.AgentTimeHorizon;
			this.obstacleTimeHorizon = this.ObstacleTimeHorizon;
			this.maxNeighbours = this.MaxNeighbours;
			this.locked = this.Locked && !this.manuallyControlled;
			this.position = this.Position;
			this.elevationCoordinate = this.ElevationCoordinate;
			this.collidesWith = this.CollidesWith;
			this.layer = this.Layer;
			if (this.locked)
			{
				this.desiredTargetPointInVelocitySpace = this.position;
				this.desiredVelocity = (this.currentVelocity = Vector2.zero);
				return;
			}
			this.desiredTargetPointInVelocitySpace = this.nextTargetPoint - this.position;
			this.currentVelocity = (this.CalculatedTargetPoint - this.position).normalized * this.CalculatedSpeed;
			this.desiredVelocity = this.desiredTargetPointInVelocitySpace.normalized * this.desiredSpeed;
			if (this.collisionNormal != Vector2.zero)
			{
				this.collisionNormal.Normalize();
				float num = Vector2.Dot(this.currentVelocity, this.collisionNormal);
				if (num < 0f)
				{
					this.currentVelocity -= this.collisionNormal * num;
				}
				this.collisionNormal = Vector2.zero;
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0003C21C File Offset: 0x0003A41C
		public void PreCalculation()
		{
			if (this.PreCalculationCallback != null)
			{
				this.PreCalculationCallback();
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0003C234 File Offset: 0x0003A434
		public void PostCalculation()
		{
			if (!this.manuallyControlled)
			{
				this.CalculatedTargetPoint = this.calculatedTargetPoint;
				this.CalculatedSpeed = this.calculatedSpeed;
			}
			List<ObstacleVertex> list = this.obstaclesBuffered;
			this.obstaclesBuffered = this.obstacles;
			this.obstacles = list;
			this.manuallyControlled = false;
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0003C284 File Offset: 0x0003A484
		public void CalculateNeighbours()
		{
			this.neighbours.Clear();
			this.neighbourDists.Clear();
			if (this.MaxNeighbours > 0 && !this.locked)
			{
				this.simulator.Quadtree.Query(this.position, this.maxSpeed, this.agentTimeHorizon, this.radius, this);
			}
			this.NeighbourCount = this.neighbours.Count;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0003C2F2 File Offset: 0x0003A4F2
		private static float Sqr(float x)
		{
			return x * x;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0003C2F8 File Offset: 0x0003A4F8
		internal float InsertAgentNeighbour(Agent agent, float rangeSq)
		{
			if (this == agent || (agent.layer & this.collidesWith) == (RVOLayer)0)
			{
				return rangeSq;
			}
			float sqrMagnitude = (agent.position - this.position).sqrMagnitude;
			if (sqrMagnitude < rangeSq)
			{
				if (this.neighbours.Count < this.maxNeighbours)
				{
					this.neighbours.Add(null);
					this.neighbourDists.Add(float.PositiveInfinity);
				}
				int num = this.neighbours.Count - 1;
				if (sqrMagnitude < this.neighbourDists[num])
				{
					while (num != 0 && sqrMagnitude < this.neighbourDists[num - 1])
					{
						this.neighbours[num] = this.neighbours[num - 1];
						this.neighbourDists[num] = this.neighbourDists[num - 1];
						num--;
					}
					this.neighbours[num] = agent;
					this.neighbourDists[num] = sqrMagnitude;
				}
				if (this.neighbours.Count == this.maxNeighbours)
				{
					rangeSq = this.neighbourDists[this.neighbourDists.Count - 1];
				}
			}
			return rangeSq;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0003C41D File Offset: 0x0003A61D
		private static Vector3 FromXZ(Vector2 p)
		{
			return new Vector3(p.x, 0f, p.y);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0003C435 File Offset: 0x0003A635
		private static Vector2 ToXZ(Vector3 p)
		{
			return new Vector2(p.x, p.z);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0003C448 File Offset: 0x0003A648
		private Vector2 To2D(Vector3 p, out float elevation)
		{
			if (this.simulator.movementPlane == MovementPlane.XY)
			{
				elevation = -p.z;
				return new Vector2(p.x, p.y);
			}
			elevation = p.y;
			return new Vector2(p.x, p.z);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0003C498 File Offset: 0x0003A698
		private static void DrawVO(Vector2 circleCenter, float radius, Vector2 origin)
		{
			float num = Mathf.Atan2((origin - circleCenter).y, (origin - circleCenter).x);
			float num2 = radius / (origin - circleCenter).magnitude;
			float num3 = ((num2 <= 1f) ? Mathf.Abs(Mathf.Acos(num2)) : 0f);
			Draw.Debug.CircleXZ(Agent.FromXZ(circleCenter), radius, Color.black, num - num3, num + num3);
			Vector2 vector = new Vector2(Mathf.Cos(num - num3), Mathf.Sin(num - num3)) * radius;
			Vector2 vector2 = new Vector2(Mathf.Cos(num + num3), Mathf.Sin(num + num3)) * radius;
			Vector2 vector3 = -new Vector2(-vector.y, vector.x);
			Vector2 vector4 = new Vector2(-vector2.y, vector2.x);
			vector += circleCenter;
			vector2 += circleCenter;
			Debug.DrawRay(Agent.FromXZ(vector), Agent.FromXZ(vector3).normalized * 100f, Color.black);
			Debug.DrawRay(Agent.FromXZ(vector2), Agent.FromXZ(vector4).normalized * 100f, Color.black);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0003C5DC File Offset: 0x0003A7DC
		internal void CalculateVelocity(Simulator.WorkerContext context)
		{
			if (this.manuallyControlled)
			{
				return;
			}
			if (this.locked)
			{
				this.calculatedSpeed = 0f;
				this.calculatedTargetPoint = this.position;
				return;
			}
			Agent.VOBuffer vos = context.vos;
			vos.Clear();
			this.GenerateObstacleVOs(vos);
			this.GenerateNeighbourAgentVOs(vos);
			if (!Agent.BiasDesiredVelocity(vos, ref this.desiredVelocity, ref this.desiredTargetPointInVelocitySpace, this.simulator.symmetryBreakingBias))
			{
				this.calculatedTargetPoint = this.desiredTargetPointInVelocitySpace + this.position;
				this.calculatedSpeed = this.desiredSpeed;
				if (this.DebugDraw)
				{
					Draw.Debug.CrossXZ(Agent.FromXZ(this.calculatedTargetPoint), Color.white, 1f);
				}
				return;
			}
			Vector2 vector = Vector2.zero;
			vector = this.GradientDescent(vos, this.currentVelocity, this.desiredVelocity);
			if (this.DebugDraw)
			{
				Draw.Debug.CrossXZ(Agent.FromXZ(vector + this.position), Color.white, 1f);
			}
			this.calculatedTargetPoint = this.position + vector;
			this.calculatedSpeed = Mathf.Min(vector.magnitude, this.maxSpeed);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0003C708 File Offset: 0x0003A908
		private static Color Rainbow(float v)
		{
			Color color = new Color(v, 0f, 0f);
			if (color.r > 1f)
			{
				color.g = color.r - 1f;
				color.r = 1f;
			}
			if (color.g > 1f)
			{
				color.b = color.g - 1f;
				color.g = 1f;
			}
			return color;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0003C780 File Offset: 0x0003A980
		private void GenerateObstacleVOs(Agent.VOBuffer vos)
		{
			float num = this.maxSpeed * this.obstacleTimeHorizon;
			for (int i = 0; i < this.simulator.obstacles.Count; i++)
			{
				ObstacleVertex obstacleVertex = this.simulator.obstacles[i];
				ObstacleVertex obstacleVertex2 = obstacleVertex;
				do
				{
					if (obstacleVertex2.ignore || (obstacleVertex2.layer & this.collidesWith) == (RVOLayer)0)
					{
						obstacleVertex2 = obstacleVertex2.next;
					}
					else
					{
						float num2;
						Vector2 vector = this.To2D(obstacleVertex2.position, out num2);
						float num3;
						Vector2 vector2 = this.To2D(obstacleVertex2.next.position, out num3);
						Vector2 normalized = (vector2 - vector).normalized;
						float num4 = Agent.VO.SignedDistanceFromLine(vector, normalized, this.position);
						if (num4 >= -0.01f && num4 < num)
						{
							float num5 = Vector2.Dot(this.position - vector, vector2 - vector) / (vector2 - vector).sqrMagnitude;
							float num6 = Mathf.Lerp(num2, num3, num5);
							if ((Vector2.Lerp(vector, vector2, num5) - this.position).sqrMagnitude < num * num && (this.simulator.movementPlane == MovementPlane.XY || (this.elevationCoordinate <= num6 + obstacleVertex2.height && this.elevationCoordinate + this.height >= num6)))
							{
								vos.Add(Agent.VO.SegmentObstacle(vector2 - this.position, vector - this.position, Vector2.zero, this.radius * 0.01f, 1f / this.ObstacleTimeHorizon, 1f / this.simulator.DeltaTime));
							}
						}
						obstacleVertex2 = obstacleVertex2.next;
					}
				}
				while (obstacleVertex2 != obstacleVertex && obstacleVertex2 != null && obstacleVertex2.next != null);
			}
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0003C954 File Offset: 0x0003AB54
		private void GenerateNeighbourAgentVOs(Agent.VOBuffer vos)
		{
			float num = 1f / this.agentTimeHorizon;
			Vector2 vector = this.currentVelocity;
			for (int i = 0; i < this.neighbours.Count; i++)
			{
				Agent agent = this.neighbours[i];
				if (agent != this)
				{
					float num2 = Math.Min(this.elevationCoordinate + this.height, agent.elevationCoordinate + agent.height);
					float num3 = Math.Max(this.elevationCoordinate, agent.elevationCoordinate);
					if (num2 - num3 >= 0f)
					{
						float num4 = this.radius + agent.radius;
						Vector2 vector2 = agent.position - this.position;
						float num5;
						if (agent.locked || agent.manuallyControlled)
						{
							num5 = 1f;
						}
						else if (agent.Priority > 1E-05f || this.Priority > 1E-05f)
						{
							num5 = agent.Priority / (this.Priority + agent.Priority);
						}
						else
						{
							num5 = 0.5f;
						}
						Vector2 vector3 = Vector2.Lerp(agent.currentVelocity, agent.desiredVelocity, 2f * num5 - 1f);
						Vector2 vector4 = Vector2.Lerp(vector, vector3, num5);
						vos.Add(new Agent.VO(vector2, vector4, num4, num, 1f / this.simulator.DeltaTime));
						if (this.DebugDraw)
						{
							Agent.DrawVO(this.position + vector2 * num + vector4, num4 * num, this.position + vector4);
						}
					}
				}
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0003CAE0 File Offset: 0x0003ACE0
		private Vector2 GradientDescent(Agent.VOBuffer vos, Vector2 sampleAround1, Vector2 sampleAround2)
		{
			float num;
			Vector2 vector = this.Trace(vos, sampleAround1, out num);
			if (this.DebugDraw)
			{
				Draw.Debug.CrossXZ(Agent.FromXZ(vector + this.position), Color.yellow, 0.5f);
			}
			float num2;
			Vector2 vector2 = this.Trace(vos, sampleAround2, out num2);
			if (this.DebugDraw)
			{
				Draw.Debug.CrossXZ(Agent.FromXZ(vector2 + this.position), Color.magenta, 0.5f);
			}
			if (num >= num2)
			{
				return vector2;
			}
			return vector;
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0003CB64 File Offset: 0x0003AD64
		private static bool BiasDesiredVelocity(Agent.VOBuffer vos, ref Vector2 desiredVelocity, ref Vector2 targetPointInVelocitySpace, float maxBiasRadians)
		{
			float magnitude = desiredVelocity.magnitude;
			float num = 0f;
			for (int i = 0; i < vos.length; i++)
			{
				float num2;
				vos.buffer[i].Gradient(desiredVelocity, out num2);
				num = Mathf.Max(num, num2);
			}
			bool flag = num > 0f;
			if (magnitude < 0.001f)
			{
				return flag;
			}
			float num3 = Mathf.Min(maxBiasRadians, num / magnitude);
			desiredVelocity += new Vector2(desiredVelocity.y, -desiredVelocity.x) * num3;
			targetPointInVelocitySpace += new Vector2(targetPointInVelocitySpace.y, -targetPointInVelocitySpace.x) * num3;
			return flag;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0003CC28 File Offset: 0x0003AE28
		private Vector2 EvaluateGradient(Agent.VOBuffer vos, Vector2 p, out float value)
		{
			Vector2 vector = Vector2.zero;
			value = 0f;
			for (int i = 0; i < vos.length; i++)
			{
				float num;
				Vector2 vector2 = vos.buffer[i].ScaledGradient(p, out num);
				if (num > value)
				{
					value = num;
					vector = vector2;
				}
			}
			Vector2 vector3 = this.desiredVelocity - p;
			float magnitude = vector3.magnitude;
			if (magnitude > 0.0001f)
			{
				vector += vector3 * (0.1f / magnitude);
				value += magnitude * 0.1f;
			}
			float sqrMagnitude = p.sqrMagnitude;
			if (sqrMagnitude > this.desiredSpeed * this.desiredSpeed)
			{
				float num2 = Mathf.Sqrt(sqrMagnitude);
				if (num2 > this.maxSpeed)
				{
					value += 3f * (num2 - this.maxSpeed);
					vector -= 3f * (p / num2);
				}
				float num3 = 0.2f;
				value += num3 * (num2 - this.desiredSpeed);
				vector -= num3 * (p / num2);
			}
			return vector;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0003CD40 File Offset: 0x0003AF40
		private Vector2 Trace(Agent.VOBuffer vos, Vector2 p, out float score)
		{
			float num = Mathf.Max(this.radius, 0.2f * this.desiredSpeed);
			float num2 = float.PositiveInfinity;
			Vector2 vector = p;
			for (int i = 0; i < 50; i++)
			{
				float num3 = 1f - (float)i / 50f;
				num3 = Agent.Sqr(num3) * num;
				float num4;
				Vector2 vector2 = this.EvaluateGradient(vos, p, out num4);
				if (num4 < num2)
				{
					num2 = num4;
					vector = p;
				}
				vector2.Normalize();
				vector2 *= num3;
				Vector2 vector3 = p;
				p += vector2;
				if (this.DebugDraw)
				{
					Debug.DrawLine(Agent.FromXZ(vector3 + this.position), Agent.FromXZ(p + this.position), Agent.Rainbow((float)i * 0.1f) * new Color(1f, 1f, 1f, 1f));
				}
			}
			score = num2;
			return vector;
		}

		// Token: 0x04000567 RID: 1383
		internal float radius;

		// Token: 0x04000568 RID: 1384
		internal float height;

		// Token: 0x04000569 RID: 1385
		internal float desiredSpeed;

		// Token: 0x0400056A RID: 1386
		internal float maxSpeed;

		// Token: 0x0400056B RID: 1387
		internal float agentTimeHorizon;

		// Token: 0x0400056C RID: 1388
		internal float obstacleTimeHorizon;

		// Token: 0x0400056D RID: 1389
		internal bool locked;

		// Token: 0x0400056E RID: 1390
		private RVOLayer layer;

		// Token: 0x0400056F RID: 1391
		private RVOLayer collidesWith;

		// Token: 0x04000570 RID: 1392
		private int maxNeighbours;

		// Token: 0x04000571 RID: 1393
		internal Vector2 position;

		// Token: 0x04000572 RID: 1394
		private float elevationCoordinate;

		// Token: 0x04000573 RID: 1395
		private Vector2 currentVelocity;

		// Token: 0x04000574 RID: 1396
		private Vector2 desiredTargetPointInVelocitySpace;

		// Token: 0x04000575 RID: 1397
		private Vector2 desiredVelocity;

		// Token: 0x04000576 RID: 1398
		private Vector2 nextTargetPoint;

		// Token: 0x04000577 RID: 1399
		private float nextDesiredSpeed;

		// Token: 0x04000578 RID: 1400
		private float nextMaxSpeed;

		// Token: 0x04000579 RID: 1401
		private Vector2 collisionNormal;

		// Token: 0x0400057A RID: 1402
		private bool manuallyControlled;

		// Token: 0x0400057B RID: 1403
		private bool debugDraw;

		// Token: 0x0400058B RID: 1419
		internal Agent next;

		// Token: 0x0400058C RID: 1420
		private float calculatedSpeed;

		// Token: 0x0400058D RID: 1421
		private Vector2 calculatedTargetPoint;

		// Token: 0x0400058E RID: 1422
		internal Simulator simulator;

		// Token: 0x0400058F RID: 1423
		private List<Agent> neighbours = new List<Agent>();

		// Token: 0x04000590 RID: 1424
		private List<float> neighbourDists = new List<float>();

		// Token: 0x04000591 RID: 1425
		private List<ObstacleVertex> obstaclesBuffered = new List<ObstacleVertex>();

		// Token: 0x04000592 RID: 1426
		private List<ObstacleVertex> obstacles = new List<ObstacleVertex>();

		// Token: 0x04000593 RID: 1427
		private const float DesiredVelocityWeight = 0.1f;

		// Token: 0x04000594 RID: 1428
		private const float WallWeight = 5f;

		// Token: 0x02000159 RID: 345
		internal struct VO
		{
			// Token: 0x06000AEE RID: 2798 RVA: 0x00044B60 File Offset: 0x00042D60
			public VO(Vector2 center, Vector2 offset, float radius, float inverseDt, float inverseDeltaTime)
			{
				this.weightFactor = 1f;
				this.weightBonus = 0f;
				this.circleCenter = center * inverseDt + offset;
				this.weightFactor = 4f * Mathf.Exp(-Agent.Sqr(center.sqrMagnitude / (radius * radius))) + 1f;
				if (center.magnitude < radius)
				{
					this.colliding = true;
					this.line1 = center.normalized * (center.magnitude - radius - 0.001f) * 0.3f * inverseDeltaTime;
					this.dir1 = new Vector2(this.line1.y, -this.line1.x).normalized;
					this.line1 += offset;
					this.cutoffDir = Vector2.zero;
					this.cutoffLine = Vector2.zero;
					this.dir2 = Vector2.zero;
					this.line2 = Vector2.zero;
					this.radius = 0f;
				}
				else
				{
					this.colliding = false;
					center *= inverseDt;
					radius *= inverseDt;
					Vector2 vector = center + offset;
					float num = center.magnitude - radius + 0.001f;
					this.cutoffLine = center.normalized * num;
					this.cutoffDir = new Vector2(-this.cutoffLine.y, this.cutoffLine.x).normalized;
					this.cutoffLine += offset;
					float num2 = Mathf.Atan2(-center.y, -center.x);
					float num3 = Mathf.Abs(Mathf.Acos(radius / center.magnitude));
					this.radius = radius;
					this.line1 = new Vector2(Mathf.Cos(num2 + num3), Mathf.Sin(num2 + num3));
					this.dir1 = new Vector2(this.line1.y, -this.line1.x);
					this.line2 = new Vector2(Mathf.Cos(num2 - num3), Mathf.Sin(num2 - num3));
					this.dir2 = new Vector2(this.line2.y, -this.line2.x);
					this.line1 = this.line1 * radius + vector;
					this.line2 = this.line2 * radius + vector;
				}
				this.segmentStart = Vector2.zero;
				this.segmentEnd = Vector2.zero;
				this.segment = false;
			}

			// Token: 0x06000AEF RID: 2799 RVA: 0x00044DF8 File Offset: 0x00042FF8
			public static Agent.VO SegmentObstacle(Vector2 segmentStart, Vector2 segmentEnd, Vector2 offset, float radius, float inverseDt, float inverseDeltaTime)
			{
				Agent.VO vo = default(Agent.VO);
				vo.weightFactor = 1f;
				vo.weightBonus = Mathf.Max(radius, 1f) * 40f;
				Vector3 vector = VectorMath.ClosestPointOnSegment(segmentStart, segmentEnd, Vector2.zero);
				if (vector.magnitude <= radius)
				{
					vo.colliding = true;
					vo.line1 = vector.normalized * (vector.magnitude - radius) * 0.3f * inverseDeltaTime;
					vo.dir1 = new Vector2(vo.line1.y, -vo.line1.x).normalized;
					vo.line1 += offset;
					vo.cutoffDir = Vector2.zero;
					vo.cutoffLine = Vector2.zero;
					vo.dir2 = Vector2.zero;
					vo.line2 = Vector2.zero;
					vo.radius = 0f;
					vo.segmentStart = Vector2.zero;
					vo.segmentEnd = Vector2.zero;
					vo.segment = false;
				}
				else
				{
					vo.colliding = false;
					segmentStart *= inverseDt;
					segmentEnd *= inverseDt;
					radius *= inverseDt;
					Vector2 normalized = (segmentEnd - segmentStart).normalized;
					vo.cutoffDir = normalized;
					vo.cutoffLine = segmentStart + new Vector2(-normalized.y, normalized.x) * radius;
					vo.cutoffLine += offset;
					float sqrMagnitude = segmentStart.sqrMagnitude;
					Vector2 vector2 = -VectorMath.ComplexMultiply(segmentStart, new Vector2(radius, Mathf.Sqrt(Mathf.Max(0f, sqrMagnitude - radius * radius)))) / sqrMagnitude;
					float sqrMagnitude2 = segmentEnd.sqrMagnitude;
					Vector2 vector3 = -VectorMath.ComplexMultiply(segmentEnd, new Vector2(radius, -Mathf.Sqrt(Mathf.Max(0f, sqrMagnitude2 - radius * radius)))) / sqrMagnitude2;
					vo.line1 = segmentStart + vector2 * radius + offset;
					vo.line2 = segmentEnd + vector3 * radius + offset;
					vo.dir1 = new Vector2(vector2.y, -vector2.x);
					vo.dir2 = new Vector2(vector3.y, -vector3.x);
					vo.segmentStart = segmentStart;
					vo.segmentEnd = segmentEnd;
					vo.radius = radius;
					vo.segment = true;
				}
				return vo;
			}

			// Token: 0x06000AF0 RID: 2800 RVA: 0x000450AD File Offset: 0x000432AD
			public static float SignedDistanceFromLine(Vector2 a, Vector2 dir, Vector2 p)
			{
				return (p.x - a.x) * dir.y - dir.x * (p.y - a.y);
			}

			// Token: 0x06000AF1 RID: 2801 RVA: 0x000450D8 File Offset: 0x000432D8
			public Vector2 ScaledGradient(Vector2 p, out float weight)
			{
				Vector2 vector = this.Gradient(p, out weight);
				if (weight > 0f)
				{
					vector *= 2f * this.weightFactor;
					weight *= 2f * this.weightFactor;
					weight += 1f + this.weightBonus;
				}
				return vector;
			}

			// Token: 0x06000AF2 RID: 2802 RVA: 0x00045130 File Offset: 0x00043330
			public Vector2 Gradient(Vector2 p, out float weight)
			{
				if (this.colliding)
				{
					float num = Agent.VO.SignedDistanceFromLine(this.line1, this.dir1, p);
					if (num >= 0f)
					{
						weight = num;
						return new Vector2(-this.dir1.y, this.dir1.x);
					}
					weight = 0f;
					return new Vector2(0f, 0f);
				}
				else
				{
					float num2 = Agent.VO.SignedDistanceFromLine(this.cutoffLine, this.cutoffDir, p);
					if (num2 <= 0f)
					{
						weight = 0f;
						return Vector2.zero;
					}
					float num3 = Agent.VO.SignedDistanceFromLine(this.line1, this.dir1, p);
					float num4 = Agent.VO.SignedDistanceFromLine(this.line2, this.dir2, p);
					if (num3 < 0f || num4 < 0f)
					{
						weight = 0f;
						return Vector2.zero;
					}
					Vector2 vector;
					if (Vector2.Dot(p - this.line1, this.dir1) > 0f && Vector2.Dot(p - this.line2, this.dir2) < 0f)
					{
						if (!this.segment)
						{
							float num5;
							vector = VectorMath.Normalize(p - this.circleCenter, out num5);
							weight = this.radius - num5;
							return vector;
						}
						if (num2 < this.radius)
						{
							Vector2 vector2 = VectorMath.ClosestPointOnSegment(this.segmentStart, this.segmentEnd, p);
							float num6;
							vector = VectorMath.Normalize(p - vector2, out num6);
							weight = this.radius - num6;
							return vector;
						}
					}
					if (this.segment && num2 < num3 && num2 < num4)
					{
						weight = num2;
						vector = new Vector2(-this.cutoffDir.y, this.cutoffDir.x);
						return vector;
					}
					if (num3 < num4)
					{
						weight = num3;
						vector = new Vector2(-this.dir1.y, this.dir1.x);
					}
					else
					{
						weight = num4;
						vector = new Vector2(-this.dir2.y, this.dir2.x);
					}
					return vector;
				}
			}

			// Token: 0x040007B0 RID: 1968
			private Vector2 line1;

			// Token: 0x040007B1 RID: 1969
			private Vector2 line2;

			// Token: 0x040007B2 RID: 1970
			private Vector2 dir1;

			// Token: 0x040007B3 RID: 1971
			private Vector2 dir2;

			// Token: 0x040007B4 RID: 1972
			private Vector2 cutoffLine;

			// Token: 0x040007B5 RID: 1973
			private Vector2 cutoffDir;

			// Token: 0x040007B6 RID: 1974
			private Vector2 circleCenter;

			// Token: 0x040007B7 RID: 1975
			private bool colliding;

			// Token: 0x040007B8 RID: 1976
			private float radius;

			// Token: 0x040007B9 RID: 1977
			private float weightFactor;

			// Token: 0x040007BA RID: 1978
			private float weightBonus;

			// Token: 0x040007BB RID: 1979
			private Vector2 segmentStart;

			// Token: 0x040007BC RID: 1980
			private Vector2 segmentEnd;

			// Token: 0x040007BD RID: 1981
			private bool segment;
		}

		// Token: 0x0200015A RID: 346
		internal class VOBuffer
		{
			// Token: 0x06000AF3 RID: 2803 RVA: 0x00045340 File Offset: 0x00043540
			public void Clear()
			{
				this.length = 0;
			}

			// Token: 0x06000AF4 RID: 2804 RVA: 0x00045349 File Offset: 0x00043549
			public VOBuffer(int n)
			{
				this.buffer = new Agent.VO[n];
				this.length = 0;
			}

			// Token: 0x06000AF5 RID: 2805 RVA: 0x00045364 File Offset: 0x00043564
			public void Add(Agent.VO vo)
			{
				if (this.length >= this.buffer.Length)
				{
					Agent.VO[] array = new Agent.VO[this.buffer.Length * 2];
					this.buffer.CopyTo(array, 0);
					this.buffer = array;
				}
				Agent.VO[] array2 = this.buffer;
				int num = this.length;
				this.length = num + 1;
				array2[num] = vo;
			}

			// Token: 0x040007BE RID: 1982
			public Agent.VO[] buffer;

			// Token: 0x040007BF RID: 1983
			public int length;
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000CA RID: 202
	public interface IAgent
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600088D RID: 2189
		// (set) Token: 0x0600088E RID: 2190
		Vector2 Position { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600088F RID: 2191
		// (set) Token: 0x06000890 RID: 2192
		float ElevationCoordinate { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000891 RID: 2193
		Vector2 CalculatedTargetPoint { get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000892 RID: 2194
		float CalculatedSpeed { get; }

		// Token: 0x06000893 RID: 2195
		void SetTarget(Vector2 targetPoint, float desiredSpeed, float maxSpeed);

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000894 RID: 2196
		// (set) Token: 0x06000895 RID: 2197
		bool Locked { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000896 RID: 2198
		// (set) Token: 0x06000897 RID: 2199
		float Radius { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000898 RID: 2200
		// (set) Token: 0x06000899 RID: 2201
		float Height { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600089A RID: 2202
		// (set) Token: 0x0600089B RID: 2203
		float AgentTimeHorizon { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600089C RID: 2204
		// (set) Token: 0x0600089D RID: 2205
		float ObstacleTimeHorizon { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600089E RID: 2206
		// (set) Token: 0x0600089F RID: 2207
		int MaxNeighbours { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060008A0 RID: 2208
		int NeighbourCount { get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060008A1 RID: 2209
		// (set) Token: 0x060008A2 RID: 2210
		RVOLayer Layer { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060008A3 RID: 2211
		// (set) Token: 0x060008A4 RID: 2212
		RVOLayer CollidesWith { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060008A5 RID: 2213
		// (set) Token: 0x060008A6 RID: 2214
		bool DebugDraw { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060008A7 RID: 2215
		[Obsolete]
		List<ObstacleVertex> NeighbourObstacles { get; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060008A8 RID: 2216
		// (set) Token: 0x060008A9 RID: 2217
		float Priority { get; set; }

		// Token: 0x17000125 RID: 293
		// (set) Token: 0x060008AA RID: 2218
		Action PreCalculationCallback { set; }

		// Token: 0x060008AB RID: 2219
		void SetCollisionNormal(Vector2 normal);

		// Token: 0x060008AC RID: 2220
		void ForceSetVelocity(Vector2 velocity);
	}
}

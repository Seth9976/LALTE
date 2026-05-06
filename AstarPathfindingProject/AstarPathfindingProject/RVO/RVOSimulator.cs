using System;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000D3 RID: 211
	[ExecuteInEditMode]
	[AddComponentMenu("Pathfinding/Local Avoidance/RVO Simulator")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_r_v_o_1_1_r_v_o_simulator.php")]
	public class RVOSimulator : VersionedMonoBehaviour
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0003BB6A File Offset: 0x00039D6A
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0003BB71 File Offset: 0x00039D71
		public static RVOSimulator active { get; private set; }

		// Token: 0x06000918 RID: 2328 RVA: 0x0003BB79 File Offset: 0x00039D79
		public Simulator GetSimulator()
		{
			if (this.simulator == null)
			{
				this.Awake();
			}
			return this.simulator;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0003BB8F File Offset: 0x00039D8F
		private void OnEnable()
		{
			RVOSimulator.active = this;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0003BB98 File Offset: 0x00039D98
		protected override void Awake()
		{
			base.Awake();
			RVOSimulator.active = this;
			if (this.simulator == null && Application.isPlaying)
			{
				int num = AstarPath.CalculateThreadCount(this.workerThreads);
				this.simulator = new Simulator(num, this.doubleBuffering, this.movementPlane);
			}
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0003BBE4 File Offset: 0x00039DE4
		private void Update()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (this.desiredSimulationFPS < 1)
			{
				this.desiredSimulationFPS = 1;
			}
			Simulator simulator = this.GetSimulator();
			simulator.DesiredDeltaTime = 1f / (float)this.desiredSimulationFPS;
			simulator.symmetryBreakingBias = this.symmetryBreakingBias;
			simulator.Update();
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0003BC33 File Offset: 0x00039E33
		private void OnDestroy()
		{
			RVOSimulator.active = null;
			if (this.simulator != null)
			{
				this.simulator.OnDestroy();
			}
		}

		// Token: 0x0400055D RID: 1373
		[Tooltip("Desired FPS for rvo simulation. It is usually not necessary to run a crowd simulation at a very high fps.\nUsually 10-30 fps is enough, but can be increased for better quality.\nThe rvo simulation will never run at a higher fps than the game")]
		public int desiredSimulationFPS = 20;

		// Token: 0x0400055E RID: 1374
		[Tooltip("Number of RVO worker threads. If set to None, no multithreading will be used.")]
		public ThreadCount workerThreads = ThreadCount.Two;

		// Token: 0x0400055F RID: 1375
		[Tooltip("Calculate local avoidance in between frames.\nThis can increase jitter in the agents' movement so use it only if you really need the performance boost. It will also reduce the responsiveness of the agents to the commands you send to them.")]
		public bool doubleBuffering;

		// Token: 0x04000560 RID: 1376
		[Tooltip("Bias agents to pass each other on the right side.\nIf the desired velocity of an agent puts it on a collision course with another agent or an obstacle its desired velocity will be rotated this number of radians (1 radian is approximately 57°) to the right. This helps to break up symmetries and makes it possible to resolve some situations much faster.\n\nWhen many agents have the same goal this can however have the side effect that the group clustered around the target point may as a whole start to spin around the target point.")]
		[Range(0f, 0.2f)]
		public float symmetryBreakingBias = 0.1f;

		// Token: 0x04000561 RID: 1377
		[Tooltip("Determines if the XY (2D) or XZ (3D) plane is used for movement")]
		public MovementPlane movementPlane;

		// Token: 0x04000562 RID: 1378
		public bool drawObstacles;

		// Token: 0x04000563 RID: 1379
		private Simulator simulator;
	}
}

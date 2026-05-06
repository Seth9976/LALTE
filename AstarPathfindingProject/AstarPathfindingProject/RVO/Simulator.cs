using System;
using System.Collections.Generic;
using System.Threading;
using Pathfinding.RVO.Sampled;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000CD RID: 205
	public class Simulator
	{
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x000399BC File Offset: 0x00037BBC
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x000399C4 File Offset: 0x00037BC4
		public RVOQuadtree Quadtree { get; private set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x000399CD File Offset: 0x00037BCD
		public float DeltaTime
		{
			get
			{
				return this.deltaTime;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000399D5 File Offset: 0x00037BD5
		public bool Multithreading
		{
			get
			{
				return this.workers != null && this.workers.Length != 0;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x000399EB File Offset: 0x00037BEB
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x000399F3 File Offset: 0x00037BF3
		public float DesiredDeltaTime
		{
			get
			{
				return this.desiredDeltaTime;
			}
			set
			{
				this.desiredDeltaTime = Math.Max(value, 0f);
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00039A06 File Offset: 0x00037C06
		public List<Agent> GetAgents()
		{
			return this.agents;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00039A0E File Offset: 0x00037C0E
		public List<ObstacleVertex> GetObstacles()
		{
			return this.obstacles;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00039A18 File Offset: 0x00037C18
		public Simulator(int workers, bool doubleBuffering, MovementPlane movementPlane)
		{
			this.workers = new Simulator.Worker[workers];
			this.doubleBuffering = doubleBuffering;
			this.DesiredDeltaTime = 1f;
			this.movementPlane = movementPlane;
			this.Quadtree = new RVOQuadtree();
			for (int i = 0; i < workers; i++)
			{
				this.workers[i] = new Simulator.Worker(this);
			}
			this.agents = new List<Agent>();
			this.obstacles = new List<ObstacleVertex>();
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00039AC0 File Offset: 0x00037CC0
		public void ClearAgents()
		{
			this.BlockUntilSimulationStepIsDone();
			for (int i = 0; i < this.agents.Count; i++)
			{
				this.agents[i].simulator = null;
			}
			this.agents.Clear();
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00039B08 File Offset: 0x00037D08
		public void OnDestroy()
		{
			if (this.workers != null)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].Terminate();
				}
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00039B40 File Offset: 0x00037D40
		public IAgent AddAgent(IAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("Agent must not be null");
			}
			Agent agent2 = agent as Agent;
			if (agent2 == null)
			{
				string text = "The agent must be of type Agent. Agent was of type ";
				Type type = agent.GetType();
				throw new ArgumentException(text + ((type != null) ? type.ToString() : null));
			}
			if (agent2.simulator != null && agent2.simulator == this)
			{
				throw new ArgumentException("The agent is already in the simulation");
			}
			if (agent2.simulator != null)
			{
				throw new ArgumentException("The agent is already added to another simulation");
			}
			agent2.simulator = this;
			this.BlockUntilSimulationStepIsDone();
			this.agents.Add(agent2);
			return agent;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00039BD0 File Offset: 0x00037DD0
		[Obsolete("Use AddAgent(Vector2,float) instead")]
		public IAgent AddAgent(Vector3 position)
		{
			return this.AddAgent(new Vector2(position.x, position.z), position.y);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00039BEF File Offset: 0x00037DEF
		public IAgent AddAgent(Vector2 position, float elevationCoordinate)
		{
			return this.AddAgent(new Agent(position, elevationCoordinate));
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00039C00 File Offset: 0x00037E00
		public void RemoveAgent(IAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("Agent must not be null");
			}
			Agent agent2 = agent as Agent;
			if (agent2 == null)
			{
				string text = "The agent must be of type Agent. Agent was of type ";
				Type type = agent.GetType();
				throw new ArgumentException(text + ((type != null) ? type.ToString() : null));
			}
			if (agent2.simulator != this)
			{
				throw new ArgumentException("The agent is not added to this simulation");
			}
			this.BlockUntilSimulationStepIsDone();
			agent2.simulator = null;
			if (!this.agents.Remove(agent2))
			{
				throw new ArgumentException("Critical Bug! This should not happen. Please report this.");
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00039C81 File Offset: 0x00037E81
		public ObstacleVertex AddObstacle(ObstacleVertex v)
		{
			if (v == null)
			{
				throw new ArgumentNullException("Obstacle must not be null");
			}
			this.BlockUntilSimulationStepIsDone();
			this.obstacles.Add(v);
			this.UpdateObstacles();
			return v;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00039CAA File Offset: 0x00037EAA
		public ObstacleVertex AddObstacle(Vector3[] vertices, float height, bool cycle = true)
		{
			return this.AddObstacle(vertices, height, Matrix4x4.identity, RVOLayer.DefaultObstacle, cycle);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00039CBC File Offset: 0x00037EBC
		public ObstacleVertex AddObstacle(Vector3[] vertices, float height, Matrix4x4 matrix, RVOLayer layer = RVOLayer.DefaultObstacle, bool cycle = true)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices must not be null");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("Less than 2 vertices in an obstacle");
			}
			ObstacleVertex obstacleVertex = null;
			ObstacleVertex obstacleVertex2 = null;
			this.BlockUntilSimulationStepIsDone();
			for (int i = 0; i < vertices.Length; i++)
			{
				ObstacleVertex obstacleVertex3 = new ObstacleVertex
				{
					prev = obstacleVertex2,
					layer = layer,
					height = height
				};
				if (obstacleVertex == null)
				{
					obstacleVertex = obstacleVertex3;
				}
				else
				{
					obstacleVertex2.next = obstacleVertex3;
				}
				obstacleVertex2 = obstacleVertex3;
			}
			if (cycle)
			{
				obstacleVertex2.next = obstacleVertex;
				obstacleVertex.prev = obstacleVertex2;
			}
			this.UpdateObstacle(obstacleVertex, vertices, matrix);
			this.obstacles.Add(obstacleVertex);
			return obstacleVertex;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00039D54 File Offset: 0x00037F54
		public ObstacleVertex AddObstacle(Vector3 a, Vector3 b, float height)
		{
			ObstacleVertex obstacleVertex = new ObstacleVertex();
			ObstacleVertex obstacleVertex2 = new ObstacleVertex();
			obstacleVertex.layer = RVOLayer.DefaultObstacle;
			obstacleVertex2.layer = RVOLayer.DefaultObstacle;
			obstacleVertex.prev = obstacleVertex2;
			obstacleVertex2.prev = obstacleVertex;
			obstacleVertex.next = obstacleVertex2;
			obstacleVertex2.next = obstacleVertex;
			obstacleVertex.position = a;
			obstacleVertex2.position = b;
			obstacleVertex.height = height;
			obstacleVertex2.height = height;
			obstacleVertex2.ignore = true;
			obstacleVertex.dir = new Vector2(b.x - a.x, b.z - a.z).normalized;
			obstacleVertex2.dir = -obstacleVertex.dir;
			this.BlockUntilSimulationStepIsDone();
			this.obstacles.Add(obstacleVertex);
			this.UpdateObstacles();
			return obstacleVertex;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00039E14 File Offset: 0x00038014
		public void UpdateObstacle(ObstacleVertex obstacle, Vector3[] vertices, Matrix4x4 matrix)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices must not be null");
			}
			if (obstacle == null)
			{
				throw new ArgumentNullException("Obstacle must not be null");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("Less than 2 vertices in an obstacle");
			}
			bool flag = matrix == Matrix4x4.identity;
			this.BlockUntilSimulationStepIsDone();
			int i = 0;
			ObstacleVertex obstacleVertex = obstacle;
			while (i < vertices.Length)
			{
				obstacleVertex.position = (flag ? vertices[i] : matrix.MultiplyPoint3x4(vertices[i]));
				obstacleVertex = obstacleVertex.next;
				i++;
				if (obstacleVertex == obstacle || obstacleVertex == null)
				{
					obstacleVertex = obstacle;
					do
					{
						if (obstacleVertex.next == null)
						{
							obstacleVertex.dir = Vector2.zero;
						}
						else
						{
							Vector3 vector = obstacleVertex.next.position - obstacleVertex.position;
							obstacleVertex.dir = new Vector2(vector.x, vector.z).normalized;
						}
						obstacleVertex = obstacleVertex.next;
					}
					while (obstacleVertex != obstacle && obstacleVertex != null);
					this.ScheduleCleanObstacles();
					this.UpdateObstacles();
					return;
				}
			}
			Debug.DrawLine(obstacleVertex.prev.position, obstacleVertex.position, Color.red);
			throw new ArgumentException("Obstacle has more vertices than supplied for updating (" + vertices.Length.ToString() + " supplied)");
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00039F42 File Offset: 0x00038142
		private void ScheduleCleanObstacles()
		{
			this.doCleanObstacles = true;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00039F4B File Offset: 0x0003814B
		private void CleanObstacles()
		{
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00039F4D File Offset: 0x0003814D
		public void RemoveObstacle(ObstacleVertex v)
		{
			if (v == null)
			{
				throw new ArgumentNullException("Vertex must not be null");
			}
			this.BlockUntilSimulationStepIsDone();
			this.obstacles.Remove(v);
			this.UpdateObstacles();
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00039F76 File Offset: 0x00038176
		public void UpdateObstacles()
		{
			this.doUpdateObstacles = true;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00039F80 File Offset: 0x00038180
		private void BuildQuadtree()
		{
			this.Quadtree.Clear();
			if (this.agents.Count > 0)
			{
				Rect rect = Rect.MinMaxRect(this.agents[0].position.x, this.agents[0].position.y, this.agents[0].position.x, this.agents[0].position.y);
				for (int i = 1; i < this.agents.Count; i++)
				{
					Vector2 position = this.agents[i].position;
					rect = Rect.MinMaxRect(Mathf.Min(rect.xMin, position.x), Mathf.Min(rect.yMin, position.y), Mathf.Max(rect.xMax, position.x), Mathf.Max(rect.yMax, position.y));
				}
				this.Quadtree.SetBounds(rect);
				for (int j = 0; j < this.agents.Count; j++)
				{
					this.Quadtree.Insert(this.agents[j]);
				}
			}
			this.Quadtree.CalculateSpeeds();
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0003A0C4 File Offset: 0x000382C4
		private void BlockUntilSimulationStepIsDone()
		{
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0003A104 File Offset: 0x00038304
		private void PreCalculation()
		{
			for (int i = 0; i < this.agents.Count; i++)
			{
				this.agents[i].PreCalculation();
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0003A138 File Offset: 0x00038338
		private void CleanAndUpdateObstaclesIfNecessary()
		{
			if (this.doCleanObstacles)
			{
				this.CleanObstacles();
				this.doCleanObstacles = false;
				this.doUpdateObstacles = true;
			}
			if (this.doUpdateObstacles)
			{
				this.doUpdateObstacles = false;
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0003A168 File Offset: 0x00038368
		public void Update()
		{
			if (this.lastStep < 0f)
			{
				this.lastStep = Time.time;
				this.deltaTime = this.DesiredDeltaTime;
			}
			if (Time.time - this.lastStep >= this.DesiredDeltaTime)
			{
				this.deltaTime = Time.time - this.lastStep;
				this.lastStep = Time.time;
				this.deltaTime = Math.Max(this.deltaTime, 0.0005f);
				if (this.Multithreading)
				{
					if (this.doubleBuffering)
					{
						for (int i = 0; i < this.workers.Length; i++)
						{
							this.workers[i].WaitOne();
						}
						for (int j = 0; j < this.agents.Count; j++)
						{
							this.agents[j].PostCalculation();
						}
					}
					this.PreCalculation();
					this.CleanAndUpdateObstaclesIfNecessary();
					this.BuildQuadtree();
					for (int k = 0; k < this.workers.Length; k++)
					{
						this.workers[k].start = k * this.agents.Count / this.workers.Length;
						this.workers[k].end = (k + 1) * this.agents.Count / this.workers.Length;
					}
					for (int l = 0; l < this.workers.Length; l++)
					{
						this.workers[l].Execute(1);
					}
					for (int m = 0; m < this.workers.Length; m++)
					{
						this.workers[m].WaitOne();
					}
					for (int n = 0; n < this.workers.Length; n++)
					{
						this.workers[n].Execute(0);
					}
					if (!this.doubleBuffering)
					{
						for (int num = 0; num < this.workers.Length; num++)
						{
							this.workers[num].WaitOne();
						}
						for (int num2 = 0; num2 < this.agents.Count; num2++)
						{
							this.agents[num2].PostCalculation();
						}
						return;
					}
				}
				else
				{
					this.PreCalculation();
					this.CleanAndUpdateObstaclesIfNecessary();
					this.BuildQuadtree();
					for (int num3 = 0; num3 < this.agents.Count; num3++)
					{
						this.agents[num3].BufferSwitch();
					}
					for (int num4 = 0; num4 < this.agents.Count; num4++)
					{
						this.agents[num4].CalculateNeighbours();
						this.agents[num4].CalculateVelocity(this.coroutineWorkerContext);
					}
					for (int num5 = 0; num5 < this.agents.Count; num5++)
					{
						this.agents[num5].PostCalculation();
					}
				}
			}
		}

		// Token: 0x0400052A RID: 1322
		private readonly bool doubleBuffering = true;

		// Token: 0x0400052B RID: 1323
		private float desiredDeltaTime = 0.05f;

		// Token: 0x0400052C RID: 1324
		private readonly Simulator.Worker[] workers;

		// Token: 0x0400052D RID: 1325
		private List<Agent> agents;

		// Token: 0x0400052E RID: 1326
		public List<ObstacleVertex> obstacles;

		// Token: 0x04000530 RID: 1328
		private float deltaTime;

		// Token: 0x04000531 RID: 1329
		private float lastStep = -99999f;

		// Token: 0x04000532 RID: 1330
		private bool doUpdateObstacles;

		// Token: 0x04000533 RID: 1331
		private bool doCleanObstacles;

		// Token: 0x04000534 RID: 1332
		public float symmetryBreakingBias = 0.1f;

		// Token: 0x04000535 RID: 1333
		public readonly MovementPlane movementPlane;

		// Token: 0x04000536 RID: 1334
		private Simulator.WorkerContext coroutineWorkerContext = new Simulator.WorkerContext();

		// Token: 0x02000152 RID: 338
		internal class WorkerContext
		{
			// Token: 0x0400078E RID: 1934
			public Agent.VOBuffer vos = new Agent.VOBuffer(16);

			// Token: 0x0400078F RID: 1935
			public const int KeepCount = 3;

			// Token: 0x04000790 RID: 1936
			public Vector2[] bestPos = new Vector2[3];

			// Token: 0x04000791 RID: 1937
			public float[] bestSizes = new float[3];

			// Token: 0x04000792 RID: 1938
			public float[] bestScores = new float[4];

			// Token: 0x04000793 RID: 1939
			public Vector2[] samplePos = new Vector2[50];

			// Token: 0x04000794 RID: 1940
			public float[] sampleSize = new float[50];
		}

		// Token: 0x02000153 RID: 339
		private class Worker
		{
			// Token: 0x06000AE1 RID: 2785 RVA: 0x0004450C File Offset: 0x0004270C
			public Worker(Simulator sim)
			{
				this.simulator = sim;
				new Thread(new ThreadStart(this.Run))
				{
					IsBackground = true,
					Name = "RVO Simulator Thread"
				}.Start();
			}

			// Token: 0x06000AE2 RID: 2786 RVA: 0x00044571 File Offset: 0x00042771
			public void Execute(int task)
			{
				this.task = task;
				this.waitFlag.Reset();
				this.runFlag.Set();
			}

			// Token: 0x06000AE3 RID: 2787 RVA: 0x00044590 File Offset: 0x00042790
			public void WaitOne()
			{
				if (!this.terminate)
				{
					this.waitFlag.Wait();
				}
			}

			// Token: 0x06000AE4 RID: 2788 RVA: 0x000445A5 File Offset: 0x000427A5
			public void Terminate()
			{
				this.WaitOne();
				this.terminate = true;
				this.Execute(-1);
			}

			// Token: 0x06000AE5 RID: 2789 RVA: 0x000445BC File Offset: 0x000427BC
			public void Run()
			{
				this.runFlag.Wait();
				this.runFlag.Reset();
				while (!this.terminate)
				{
					try
					{
						List<Agent> agents = this.simulator.GetAgents();
						if (this.task == 0)
						{
							for (int i = this.start; i < this.end; i++)
							{
								agents[i].CalculateNeighbours();
								agents[i].CalculateVelocity(this.context);
							}
						}
						else if (this.task == 1)
						{
							for (int j = this.start; j < this.end; j++)
							{
								agents[j].BufferSwitch();
							}
						}
						else
						{
							if (this.task != 2)
							{
								Debug.LogError("Invalid Task Number: " + this.task.ToString());
								throw new Exception("Invalid Task Number: " + this.task.ToString());
							}
							this.simulator.BuildQuadtree();
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(ex);
					}
					this.waitFlag.Set();
					this.runFlag.Wait();
					this.runFlag.Reset();
				}
			}

			// Token: 0x04000795 RID: 1941
			public int start;

			// Token: 0x04000796 RID: 1942
			public int end;

			// Token: 0x04000797 RID: 1943
			private readonly ManualResetEventSlim runFlag = new ManualResetEventSlim(false);

			// Token: 0x04000798 RID: 1944
			private readonly ManualResetEventSlim waitFlag = new ManualResetEventSlim(true);

			// Token: 0x04000799 RID: 1945
			private readonly Simulator simulator;

			// Token: 0x0400079A RID: 1946
			private int task;

			// Token: 0x0400079B RID: 1947
			private bool terminate;

			// Token: 0x0400079C RID: 1948
			private Simulator.WorkerContext context = new Simulator.WorkerContext();
		}
	}
}

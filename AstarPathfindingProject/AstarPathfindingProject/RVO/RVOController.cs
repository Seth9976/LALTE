using System;
using Pathfinding.Util;
using UnityEngine;
using UnityEngine.Serialization;

namespace Pathfinding.RVO
{
	// Token: 0x020000D0 RID: 208
	[AddComponentMenu("Pathfinding/Local Avoidance/RVO Controller")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_r_v_o_1_1_r_v_o_controller.php")]
	public class RVOController : VersionedMonoBehaviour
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0003AB15 File Offset: 0x00038D15
		// (set) Token: 0x060008D4 RID: 2260 RVA: 0x0003AB31 File Offset: 0x00038D31
		public float radius
		{
			get
			{
				if (this.ai != null)
				{
					return this.ai.radius;
				}
				return this.radiusBackingField;
			}
			set
			{
				if (this.ai != null)
				{
					this.ai.radius = value;
				}
				this.radiusBackingField = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0003AB4E File Offset: 0x00038D4E
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x0003AB6A File Offset: 0x00038D6A
		public float height
		{
			get
			{
				if (this.ai != null)
				{
					return this.ai.height;
				}
				return this.heightBackingField;
			}
			set
			{
				if (this.ai != null)
				{
					this.ai.height = value;
				}
				this.heightBackingField = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0003AB87 File Offset: 0x00038D87
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x0003ABA9 File Offset: 0x00038DA9
		public float center
		{
			get
			{
				if (this.ai != null)
				{
					return this.ai.height / 2f;
				}
				return this.centerBackingField;
			}
			set
			{
				this.centerBackingField = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0003ABB2 File Offset: 0x00038DB2
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x0003ABBA File Offset: 0x00038DBA
		[Obsolete("This field is obsolete in version 4.0 and will not affect anything. Use the LegacyRVOController if you need the old behaviour")]
		public LayerMask mask
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x0003ABBC File Offset: 0x00038DBC
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x0003ABBF File Offset: 0x00038DBF
		[Obsolete("This field is obsolete in version 4.0 and will not affect anything. Use the LegacyRVOController if you need the old behaviour")]
		public bool enableRotation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x0003ABC1 File Offset: 0x00038DC1
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x0003ABC8 File Offset: 0x00038DC8
		[Obsolete("This field is obsolete in version 4.0 and will not affect anything. Use the LegacyRVOController if you need the old behaviour")]
		public float rotationSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x0003ABCA File Offset: 0x00038DCA
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0003ABD1 File Offset: 0x00038DD1
		[Obsolete("This field is obsolete in version 4.0 and will not affect anything. Use the LegacyRVOController if you need the old behaviour")]
		public float maxSpeed
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0003ABD3 File Offset: 0x00038DD3
		public MovementPlane movementPlane
		{
			get
			{
				if (this.simulator != null)
				{
					return this.simulator.movementPlane;
				}
				if (RVOSimulator.active)
				{
					return RVOSimulator.active.movementPlane;
				}
				return MovementPlane.XZ;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0003AC01 File Offset: 0x00038E01
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0003AC09 File Offset: 0x00038E09
		public IAgent rvoAgent { get; private set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0003AC12 File Offset: 0x00038E12
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0003AC1A File Offset: 0x00038E1A
		public Simulator simulator { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0003AC23 File Offset: 0x00038E23
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0003AC45 File Offset: 0x00038E45
		protected IAstarAI ai
		{
			get
			{
				if (this.aiBackingField as MonoBehaviour == null)
				{
					this.aiBackingField = null;
				}
				return this.aiBackingField;
			}
			set
			{
				this.aiBackingField = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0003AC4E File Offset: 0x00038E4E
		public Vector3 position
		{
			get
			{
				return this.To3D(this.rvoAgent.Position, this.rvoAgent.ElevationCoordinate);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x0003AC6C File Offset: 0x00038E6C
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x0003AC9F File Offset: 0x00038E9F
		public Vector3 velocity
		{
			get
			{
				float num = ((Time.deltaTime > 0.0001f) ? Time.deltaTime : 0.02f);
				return this.CalculateMovementDelta(num) / num;
			}
			set
			{
				this.rvoAgent.ForceSetVelocity(this.To2D(value));
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0003ACB4 File Offset: 0x00038EB4
		public Vector3 CalculateMovementDelta(float deltaTime)
		{
			if (this.rvoAgent == null)
			{
				return Vector3.zero;
			}
			return this.To3D(Vector2.ClampMagnitude(this.rvoAgent.CalculatedTargetPoint - this.To2D((this.ai != null) ? this.ai.position : this.tr.position), this.rvoAgent.CalculatedSpeed * deltaTime), 0f);
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0003AD22 File Offset: 0x00038F22
		public Vector3 CalculateMovementDelta(Vector3 position, float deltaTime)
		{
			return this.To3D(Vector2.ClampMagnitude(this.rvoAgent.CalculatedTargetPoint - this.To2D(position), this.rvoAgent.CalculatedSpeed * deltaTime), 0f);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0003AD58 File Offset: 0x00038F58
		public void SetCollisionNormal(Vector3 normal)
		{
			this.rvoAgent.SetCollisionNormal(this.To2D(normal));
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0003AD6C File Offset: 0x00038F6C
		[Obsolete("Set the 'velocity' property instead")]
		public void ForceSetVelocity(Vector3 velocity)
		{
			this.velocity = velocity;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0003AD78 File Offset: 0x00038F78
		public Vector2 To2D(Vector3 p)
		{
			float num;
			return this.To2D(p, out num);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0003AD8E File Offset: 0x00038F8E
		public Vector2 To2D(Vector3 p, out float elevation)
		{
			if (this.movementPlane == MovementPlane.XY)
			{
				elevation = -p.z;
				return new Vector2(p.x, p.y);
			}
			elevation = p.y;
			return new Vector2(p.x, p.z);
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0003ADCD File Offset: 0x00038FCD
		public Vector3 To3D(Vector2 p, float elevationCoordinate)
		{
			if (this.movementPlane == MovementPlane.XY)
			{
				return new Vector3(p.x, p.y, -elevationCoordinate);
			}
			return new Vector3(p.x, elevationCoordinate, p.y);
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0003ADFE File Offset: 0x00038FFE
		private void OnDisable()
		{
			if (this.simulator == null)
			{
				return;
			}
			this.simulator.RemoveAgent(this.rvoAgent);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0003AE1C File Offset: 0x0003901C
		private void OnEnable()
		{
			this.tr = base.transform;
			this.ai = base.GetComponent<IAstarAI>();
			AIBase aibase = this.ai as AIBase;
			if (aibase != null)
			{
				aibase.FindComponents();
			}
			if (RVOSimulator.active == null)
			{
				Debug.LogError("No RVOSimulator component found in the scene. Please add one.");
				base.enabled = false;
				return;
			}
			this.simulator = RVOSimulator.active.GetSimulator();
			if (this.rvoAgent != null)
			{
				this.simulator.AddAgent(this.rvoAgent);
				return;
			}
			this.rvoAgent = this.simulator.AddAgent(Vector2.zero, 0f);
			this.rvoAgent.PreCalculationCallback = new Action(this.UpdateAgentProperties);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0003AED8 File Offset: 0x000390D8
		protected void UpdateAgentProperties()
		{
			Vector3 localScale = this.tr.localScale;
			this.rvoAgent.Radius = Mathf.Max(0.001f, this.radius * localScale.x);
			this.rvoAgent.AgentTimeHorizon = this.agentTimeHorizon;
			this.rvoAgent.ObstacleTimeHorizon = this.obstacleTimeHorizon;
			this.rvoAgent.Locked = this.locked;
			this.rvoAgent.MaxNeighbours = this.maxNeighbours;
			this.rvoAgent.DebugDraw = this.debug;
			this.rvoAgent.Layer = this.layer;
			this.rvoAgent.CollidesWith = this.collidesWith;
			this.rvoAgent.Priority = this.priority;
			float num;
			this.rvoAgent.Position = this.To2D((this.ai != null) ? this.ai.position : this.tr.position, out num);
			if (this.movementPlane == MovementPlane.XZ)
			{
				this.rvoAgent.Height = this.height * localScale.y;
				this.rvoAgent.ElevationCoordinate = num + (this.center - 0.5f * this.height) * localScale.y;
				return;
			}
			this.rvoAgent.Height = 1f;
			this.rvoAgent.ElevationCoordinate = 0f;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0003B036 File Offset: 0x00039236
		public void SetTarget(Vector3 pos, float speed, float maxSpeed)
		{
			if (this.simulator == null)
			{
				return;
			}
			this.rvoAgent.SetTarget(this.To2D(pos), speed, maxSpeed);
			if (this.lockWhenNotMoving)
			{
				this.locked = speed < 0.001f;
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0003B06C File Offset: 0x0003926C
		public void Move(Vector3 vel)
		{
			if (this.simulator == null)
			{
				return;
			}
			Vector2 vector = this.To2D(vel);
			float magnitude = vector.magnitude;
			this.rvoAgent.SetTarget(this.To2D((this.ai != null) ? this.ai.position : this.tr.position) + vector, magnitude, magnitude);
			if (this.lockWhenNotMoving)
			{
				this.locked = magnitude < 0.001f;
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0003B0E1 File Offset: 0x000392E1
		[Obsolete("Use transform.position instead, the RVOController can now handle that without any issues.")]
		public void Teleport(Vector3 pos)
		{
			this.tr.position = pos;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0003B0F0 File Offset: 0x000392F0
		private void OnDrawGizmos()
		{
			this.tr = base.transform;
			if (this.ai == null)
			{
				Color color = AIBase.ShapeGizmoColor * (this.locked ? 0.5f : 1f);
				Vector3 position = base.transform.position;
				Vector3 localScale = this.tr.localScale;
				if (this.movementPlane == MovementPlane.XY)
				{
					Draw.Gizmos.Cylinder(position, Vector3.forward, 0f, this.radius * localScale.x, color);
					return;
				}
				Draw.Gizmos.Cylinder(position + this.To3D(Vector2.zero, this.center - this.height * 0.5f) * localScale.y, this.To3D(Vector2.zero, 1f), this.height * localScale.y, this.radius * localScale.x, color);
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003B1DC File Offset: 0x000393DC
		protected override int OnUpgradeSerializedData(int version, bool unityThread)
		{
			if (version <= 1)
			{
				if (!unityThread)
				{
					return -1;
				}
				if (base.transform.localScale.y != 0f)
				{
					this.centerBackingField /= Mathf.Abs(base.transform.localScale.y);
				}
				if (base.transform.localScale.y != 0f)
				{
					this.heightBackingField /= Mathf.Abs(base.transform.localScale.y);
				}
				if (base.transform.localScale.x != 0f)
				{
					this.radiusBackingField /= Mathf.Abs(base.transform.localScale.x);
				}
			}
			return 2;
		}

		// Token: 0x0400053E RID: 1342
		[SerializeField]
		[FormerlySerializedAs("radius")]
		internal float radiusBackingField = 0.5f;

		// Token: 0x0400053F RID: 1343
		[SerializeField]
		[FormerlySerializedAs("height")]
		private float heightBackingField = 2f;

		// Token: 0x04000540 RID: 1344
		[SerializeField]
		[FormerlySerializedAs("center")]
		private float centerBackingField = 1f;

		// Token: 0x04000541 RID: 1345
		[Tooltip("A locked unit cannot move. Other units will still avoid it. But avoidance quality is not the best")]
		public bool locked;

		// Token: 0x04000542 RID: 1346
		[Tooltip("Automatically set #locked to true when desired velocity is approximately zero")]
		public bool lockWhenNotMoving;

		// Token: 0x04000543 RID: 1347
		[Tooltip("How far into the future to look for collisions with other agents (in seconds)")]
		public float agentTimeHorizon = 2f;

		// Token: 0x04000544 RID: 1348
		[Tooltip("How far into the future to look for collisions with obstacles (in seconds)")]
		public float obstacleTimeHorizon = 2f;

		// Token: 0x04000545 RID: 1349
		[Tooltip("Max number of other agents to take into account.\nA smaller value can reduce CPU load, a higher value can lead to better local avoidance quality.")]
		public int maxNeighbours = 10;

		// Token: 0x04000546 RID: 1350
		public RVOLayer layer = RVOLayer.DefaultAgent;

		// Token: 0x04000547 RID: 1351
		[EnumFlag]
		public RVOLayer collidesWith = (RVOLayer)(-1);

		// Token: 0x04000548 RID: 1352
		[HideInInspector]
		[Obsolete]
		public float wallAvoidForce = 1f;

		// Token: 0x04000549 RID: 1353
		[HideInInspector]
		[Obsolete]
		public float wallAvoidFalloff = 1f;

		// Token: 0x0400054A RID: 1354
		[Tooltip("How strongly other agents will avoid this agent")]
		[Range(0f, 1f)]
		public float priority = 0.5f;

		// Token: 0x0400054D RID: 1357
		protected Transform tr;

		// Token: 0x0400054E RID: 1358
		[SerializeField]
		[FormerlySerializedAs("ai")]
		private IAstarAI aiBackingField;

		// Token: 0x0400054F RID: 1359
		public bool debug;
	}
}

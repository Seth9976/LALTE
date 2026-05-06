using System;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000D4 RID: 212
	[AddComponentMenu("Pathfinding/Local Avoidance/Square Obstacle")]
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_r_v_o_1_1_r_v_o_square_obstacle.php")]
	public class RVOSquareObstacle : RVOObstacle
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0003BC70 File Offset: 0x00039E70
		protected override bool StaticObstacle
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0003BC73 File Offset: 0x00039E73
		protected override bool ExecuteInEditor
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0003BC76 File Offset: 0x00039E76
		protected override bool LocalCoordinates
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0003BC79 File Offset: 0x00039E79
		protected override float Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0003BC81 File Offset: 0x00039E81
		protected override bool AreGizmosDirty()
		{
			return false;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0003BC84 File Offset: 0x00039E84
		protected override void CreateObstacles()
		{
			this.size.x = Mathf.Abs(this.size.x);
			this.size.y = Mathf.Abs(this.size.y);
			this.height = Mathf.Abs(this.height);
			Vector3[] array = new Vector3[]
			{
				new Vector3(1f, 0f, -1f),
				new Vector3(1f, 0f, 1f),
				new Vector3(-1f, 0f, 1f),
				new Vector3(-1f, 0f, -1f)
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Scale(new Vector3(this.size.x * 0.5f, 0f, this.size.y * 0.5f));
				array[i] += new Vector3(this.center.x, 0f, this.center.y);
			}
			base.AddObstacle(array, this.height);
		}

		// Token: 0x04000564 RID: 1380
		public float height = 1f;

		// Token: 0x04000565 RID: 1381
		public Vector2 size = Vector3.one;

		// Token: 0x04000566 RID: 1382
		public Vector2 center = Vector3.zero;
	}
}

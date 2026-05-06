using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AE RID: 430
	public abstract class Grounder : MonoBehaviour
	{
		// Token: 0x06000B9F RID: 2975
		public abstract void ResetPosition();

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0000F233 File Offset: 0x0000D433
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0000F23B File Offset: 0x0000D43B
		public bool initiated { get; protected set; }

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0000F244 File Offset: 0x0000D444
		protected Vector3 GetSpineOffsetTarget()
		{
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.solver.legs.Length; i++)
			{
				vector += this.GetLegSpineBendVector(this.solver.legs[i]);
			}
			return vector;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0000F28A File Offset: 0x0000D48A
		protected void LogWarning(string message)
		{
			Warning.Log(message, base.transform, false);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0000F29C File Offset: 0x0000D49C
		private Vector3 GetLegSpineBendVector(Grounding.Leg leg)
		{
			Vector3 legSpineTangent = this.GetLegSpineTangent(leg);
			float num = (Vector3.Dot(this.solver.root.forward, legSpineTangent.normalized) + 1f) * 0.5f;
			float magnitude = (leg.IKPosition - leg.transform.position).magnitude;
			return legSpineTangent * magnitude * num;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0000F308 File Offset: 0x0000D508
		private Vector3 GetLegSpineTangent(Grounding.Leg leg)
		{
			Vector3 vector = leg.transform.position - this.solver.root.position;
			if (!this.solver.rotateSolver || this.solver.root.up == Vector3.up)
			{
				return new Vector3(vector.x, 0f, vector.z);
			}
			Vector3 up = this.solver.root.up;
			Vector3.OrthoNormalize(ref up, ref vector);
			return vector;
		}

		// Token: 0x06000BA6 RID: 2982
		protected abstract void OpenUserManual();

		// Token: 0x06000BA7 RID: 2983
		protected abstract void OpenScriptReference();

		// Token: 0x04000803 RID: 2051
		[Tooltip("The master weight. Use this to fade in/out the grounding effect.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04000804 RID: 2052
		[Tooltip("The Grounding solver. Not to confuse with IK solvers.")]
		public Grounding solver = new Grounding();

		// Token: 0x04000805 RID: 2053
		public Grounder.GrounderDelegate OnPreGrounder;

		// Token: 0x04000806 RID: 2054
		public Grounder.GrounderDelegate OnPostGrounder;

		// Token: 0x02000267 RID: 615
		// (Invoke) Token: 0x0600118D RID: 4493
		public delegate void GrounderDelegate();
	}
}

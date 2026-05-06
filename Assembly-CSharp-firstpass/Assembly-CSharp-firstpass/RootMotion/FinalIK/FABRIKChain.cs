using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001C2 RID: 450
	[Serializable]
	public class FABRIKChain
	{
		// Token: 0x06000C61 RID: 3169 RVA: 0x000125CC File Offset: 0x000107CC
		public bool IsValid(ref string message)
		{
			if (this.ik == null)
			{
				message = "IK unassigned in FABRIKChain.";
				return false;
			}
			return this.ik.solver.IsValid(ref message);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x000125FB File Offset: 0x000107FB
		public void Initiate()
		{
			this.ik.enabled = false;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0001260C File Offset: 0x0001080C
		public void Stage1(FABRIKChain[] chain)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				chain[this.children[i]].Stage1(chain);
			}
			if (this.children.Length == 0)
			{
				this.ik.solver.SolveForward(this.ik.solver.GetIKPosition());
				return;
			}
			this.ik.solver.SolveForward(this.GetCentroid(chain));
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00012680 File Offset: 0x00010880
		public void Stage2(Vector3 rootPosition, FABRIKChain[] chain)
		{
			this.ik.solver.SolveBackward(rootPosition);
			for (int i = 0; i < this.children.Length; i++)
			{
				chain[this.children[i]].Stage2(this.ik.solver.bones[this.ik.solver.bones.Length - 1].transform.position, chain);
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000126F0 File Offset: 0x000108F0
		private Vector3 GetCentroid(FABRIKChain[] chain)
		{
			Vector3 ikposition = this.ik.solver.GetIKPosition();
			if (this.pin >= 1f)
			{
				return ikposition;
			}
			float num = 0f;
			for (int i = 0; i < this.children.Length; i++)
			{
				num += chain[this.children[i]].pull;
			}
			if (num <= 0f)
			{
				return ikposition;
			}
			if (num < 1f)
			{
				num = 1f;
			}
			Vector3 vector = ikposition;
			for (int j = 0; j < this.children.Length; j++)
			{
				Vector3 vector2 = chain[this.children[j]].ik.solver.bones[0].solverPosition - ikposition;
				float num2 = chain[this.children[j]].pull / num;
				vector += vector2 * num2;
			}
			if (this.pin <= 0f)
			{
				return vector;
			}
			return vector + (ikposition - vector) * this.pin;
		}

		// Token: 0x0400086D RID: 2157
		public FABRIK ik;

		// Token: 0x0400086E RID: 2158
		[Range(0f, 1f)]
		public float pull = 1f;

		// Token: 0x0400086F RID: 2159
		[Range(0f, 1f)]
		public float pin = 1f;

		// Token: 0x04000870 RID: 2160
		public int[] children = new int[0];
	}
}

using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001F5 RID: 501
	public abstract class OffsetModifier : MonoBehaviour
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x000254B5 File Offset: 0x000236B5
		protected float deltaTime
		{
			get
			{
				return Time.time - this.lastTime;
			}
		}

		// Token: 0x06000EE5 RID: 3813
		protected abstract void OnModifyOffset();

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000254C3 File Offset: 0x000236C3
		protected virtual void Start()
		{
			base.StartCoroutine(this.Initiate());
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000254D2 File Offset: 0x000236D2
		private IEnumerator Initiate()
		{
			while (this.ik == null)
			{
				yield return null;
			}
			IKSolverFullBodyBiped solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.ModifyOffset));
			this.lastTime = Time.time;
			yield break;
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000254E4 File Offset: 0x000236E4
		private void ModifyOffset()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.deltaTime <= 0f)
			{
				return;
			}
			if (this.ik == null)
			{
				return;
			}
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			this.OnModifyOffset();
			this.lastTime = Time.time;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00025554 File Offset: 0x00023754
		protected void ApplyLimits(OffsetModifier.OffsetLimits[] limits)
		{
			foreach (OffsetModifier.OffsetLimits offsetLimits in limits)
			{
				offsetLimits.Apply(this.ik.solver.GetEffector(offsetLimits.effector), base.transform.rotation);
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0002559C File Offset: 0x0002379C
		protected virtual void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(this.ModifyOffset));
			}
		}

		// Token: 0x04000A8D RID: 2701
		[Tooltip("The master weight")]
		public float weight = 1f;

		// Token: 0x04000A8E RID: 2702
		[Tooltip("Reference to the FBBIK component")]
		public FullBodyBipedIK ik;

		// Token: 0x04000A8F RID: 2703
		protected float lastTime;

		// Token: 0x020002A0 RID: 672
		[Serializable]
		public class OffsetLimits
		{
			// Token: 0x060012FD RID: 4861 RVA: 0x00038FE4 File Offset: 0x000371E4
			public void Apply(IKEffector e, Quaternion rootRotation)
			{
				Vector3 vector = Quaternion.Inverse(rootRotation) * e.positionOffset;
				if (this.spring <= 0f)
				{
					if (this.x)
					{
						vector.x = Mathf.Clamp(vector.x, this.minX, this.maxX);
					}
					if (this.y)
					{
						vector.y = Mathf.Clamp(vector.y, this.minY, this.maxY);
					}
					if (this.z)
					{
						vector.z = Mathf.Clamp(vector.z, this.minZ, this.maxZ);
					}
				}
				else
				{
					if (this.x)
					{
						vector.x = this.SpringAxis(vector.x, this.minX, this.maxX);
					}
					if (this.y)
					{
						vector.y = this.SpringAxis(vector.y, this.minY, this.maxY);
					}
					if (this.z)
					{
						vector.z = this.SpringAxis(vector.z, this.minZ, this.maxZ);
					}
				}
				e.positionOffset = rootRotation * vector;
			}

			// Token: 0x060012FE RID: 4862 RVA: 0x00039109 File Offset: 0x00037309
			private float SpringAxis(float value, float min, float max)
			{
				if (value > min && value < max)
				{
					return value;
				}
				if (value < min)
				{
					return this.Spring(value, min, true);
				}
				return this.Spring(value, max, false);
			}

			// Token: 0x060012FF RID: 4863 RVA: 0x0003912C File Offset: 0x0003732C
			private float Spring(float value, float limit, bool negative)
			{
				float num = value - limit;
				float num2 = num * this.spring;
				if (negative)
				{
					return value + Mathf.Clamp(-num2, 0f, -num);
				}
				return value - Mathf.Clamp(num2, 0f, num);
			}

			// Token: 0x04000D51 RID: 3409
			[Tooltip("The effector type (this is just an enum)")]
			public FullBodyBipedEffector effector;

			// Token: 0x04000D52 RID: 3410
			[Tooltip("Spring force, if zero then this is a hard limit, if not, offset can exceed the limit.")]
			public float spring;

			// Token: 0x04000D53 RID: 3411
			[Tooltip("Which axes to limit the offset on?")]
			public bool x;

			// Token: 0x04000D54 RID: 3412
			[Tooltip("Which axes to limit the offset on?")]
			public bool y;

			// Token: 0x04000D55 RID: 3413
			[Tooltip("Which axes to limit the offset on?")]
			public bool z;

			// Token: 0x04000D56 RID: 3414
			[Tooltip("The limits")]
			public float minX;

			// Token: 0x04000D57 RID: 3415
			[Tooltip("The limits")]
			public float maxX;

			// Token: 0x04000D58 RID: 3416
			[Tooltip("The limits")]
			public float minY;

			// Token: 0x04000D59 RID: 3417
			[Tooltip("The limits")]
			public float maxY;

			// Token: 0x04000D5A RID: 3418
			[Tooltip("The limits")]
			public float minZ;

			// Token: 0x04000D5B RID: 3419
			[Tooltip("The limits")]
			public float maxZ;
		}
	}
}

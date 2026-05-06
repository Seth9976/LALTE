using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001AD RID: 429
	public class FingerRig : SolverManager
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0000EEAA File Offset: 0x0000D0AA
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x0000EEB2 File Offset: 0x0000D0B2
		public bool initiated { get; private set; }

		// Token: 0x06000B93 RID: 2963 RVA: 0x0000EEBC File Offset: 0x0000D0BC
		public bool IsValid(ref string errorMessage)
		{
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsValid(ref errorMessage))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0000EEEC File Offset: 0x0000D0EC
		[ContextMenu("Auto-detect")]
		public void AutoDetect()
		{
			this.fingers = new Finger[0];
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform[] array = new Transform[0];
				this.AddChildrenRecursive(base.transform.GetChild(i), ref array);
				if (array.Length == 3 || array.Length == 4)
				{
					Finger finger = new Finger();
					finger.bone1 = array[0];
					finger.bone2 = array[1];
					if (array.Length == 3)
					{
						finger.tip = array[2];
					}
					else
					{
						finger.bone3 = array[2];
						finger.tip = array[3];
					}
					finger.weight = 1f;
					Array.Resize<Finger>(ref this.fingers, this.fingers.Length + 1);
					this.fingers[this.fingers.Length - 1] = finger;
				}
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0000EFB8 File Offset: 0x0000D1B8
		public void AddFinger(Transform bone1, Transform bone2, Transform bone3, Transform tip, Transform target = null)
		{
			Finger finger = new Finger();
			finger.bone1 = bone1;
			finger.bone2 = bone2;
			finger.bone3 = bone3;
			finger.tip = tip;
			finger.target = target;
			Array.Resize<Finger>(ref this.fingers, this.fingers.Length + 1);
			this.fingers[this.fingers.Length - 1] = finger;
			this.initiated = false;
			finger.Initiate(base.transform, this.fingers.Length - 1);
			if (this.fingers[this.fingers.Length - 1].initiated)
			{
				this.initiated = true;
			}
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0000F054 File Offset: 0x0000D254
		public void RemoveFinger(int index)
		{
			if ((float)index < 0f || index >= this.fingers.Length)
			{
				Warning.Log("RemoveFinger index out of bounds.", base.transform, false);
				return;
			}
			if (this.fingers.Length == 1)
			{
				this.fingers = new Finger[0];
				return;
			}
			Finger[] array = new Finger[this.fingers.Length - 1];
			int num = 0;
			for (int i = 0; i < this.fingers.Length; i++)
			{
				if (i != index)
				{
					array[num] = this.fingers[i];
					num++;
				}
			}
			this.fingers = array;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0000F0DE File Offset: 0x0000D2DE
		private void AddChildrenRecursive(Transform parent, ref Transform[] array)
		{
			Array.Resize<Transform>(ref array, array.Length + 1);
			array[array.Length - 1] = parent;
			if (parent.childCount != 1)
			{
				return;
			}
			this.AddChildrenRecursive(parent.GetChild(0), ref array);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0000F110 File Offset: 0x0000D310
		protected override void InitiateSolver()
		{
			this.initiated = true;
			for (int i = 0; i < this.fingers.Length; i++)
			{
				this.fingers[i].Initiate(base.transform, i);
				if (!this.fingers[i].initiated)
				{
					this.initiated = false;
				}
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0000F164 File Offset: 0x0000D364
		public void UpdateFingerSolvers()
		{
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.weight);
			}
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0000F194 File Offset: 0x0000D394
		public void FixFingerTransforms()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixTransforms();
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0000F1CC File Offset: 0x0000D3CC
		public void StoreDefaultLocalState()
		{
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].StoreDefaultLocalState();
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0000F1F6 File Offset: 0x0000D3F6
		protected override void UpdateSolver()
		{
			this.UpdateFingerSolvers();
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0000F1FE File Offset: 0x0000D3FE
		protected override void FixTransforms()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			this.FixFingerTransforms();
		}

		// Token: 0x04000800 RID: 2048
		[Tooltip("The master weight for all fingers.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04000801 RID: 2049
		public Finger[] fingers = new Finger[0];
	}
}

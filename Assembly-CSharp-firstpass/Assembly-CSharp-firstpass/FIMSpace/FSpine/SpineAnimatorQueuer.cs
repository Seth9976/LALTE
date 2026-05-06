using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FSpine
{
	// Token: 0x02000214 RID: 532
	[DefaultExecutionOrder(-12)]
	[AddComponentMenu("FImpossible Creations/Spine Animator Utilities/Spine Animator Queuer")]
	public class SpineAnimatorQueuer : MonoBehaviour
	{
		// Token: 0x06001059 RID: 4185 RVA: 0x0003027C File Offset: 0x0002E47C
		private void Update()
		{
			for (int i = this.updateOrder.Count - 1; i >= 0; i--)
			{
				if (this.updateOrder[i] == null)
				{
					this.updateOrder.RemoveAt(i);
				}
				else
				{
					if (this.updateOrder[i].enabled)
					{
						this.updateOrder[i].enabled = false;
					}
					this.updateOrder[i].Update();
				}
			}
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x000302FC File Offset: 0x0002E4FC
		private void FixedUpdate()
		{
			for (int i = this.updateOrder.Count - 1; i >= 0; i--)
			{
				if (this.updateOrder[i] == null)
				{
					this.updateOrder.RemoveAt(i);
				}
				else
				{
					if (this.updateOrder[i].enabled)
					{
						this.updateOrder[i].enabled = false;
					}
					this.updateOrder[i].FixedUpdate();
				}
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0003037C File Offset: 0x0002E57C
		private void LateUpdate()
		{
			for (int i = 0; i < this.updateOrder.Count; i++)
			{
				if (this.SpineAnimatorsAmount < 1f)
				{
					this.updateOrder[i].SpineAnimatorAmount = this.SpineAnimatorsAmount;
				}
				this.updateOrder[i].LateUpdate();
			}
		}

		// Token: 0x04000B4A RID: 2890
		[Tooltip("Can be used to fade out all spine animators")]
		[FPD_Suffix(0f, 1f, FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float SpineAnimatorsAmount = 1f;

		// Token: 0x04000B4B RID: 2891
		[SerializeField]
		internal List<FSpineAnimator> updateOrder;
	}
}

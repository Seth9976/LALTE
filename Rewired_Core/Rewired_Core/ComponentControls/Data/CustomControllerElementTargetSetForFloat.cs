using System;
using UnityEngine;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x0200042E RID: 1070
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public class CustomControllerElementTargetSetForFloat : CustomControllerElementTargetSet
	{
		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x0002EC4C File Offset: 0x0002CE4C
		// (set) Token: 0x06002A64 RID: 10852 RVA: 0x0002EC54 File Offset: 0x0002CE54
		public bool splitValue
		{
			get
			{
				return this._splitValue;
			}
			set
			{
				this._splitValue = value;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x0002EC5D File Offset: 0x0002CE5D
		public CustomControllerElementTarget target
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x0002EC65 File Offset: 0x0002CE65
		public CustomControllerElementTarget positiveTarget
		{
			get
			{
				return this._positiveTarget;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x0002EC6D File Offset: 0x0002CE6D
		public CustomControllerElementTarget negativeTarget
		{
			get
			{
				return this._negativeTarget;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x0002EC75 File Offset: 0x0002CE75
		internal override int targetCount
		{
			get
			{
				if (!this._splitValue)
				{
					return 1;
				}
				return 2;
			}
		}

		// Token: 0x17000992 RID: 2450
		internal override CustomControllerElementTarget this[int index]
		{
			get
			{
				if (this._splitValue)
				{
					if (index == 0)
					{
						return this._positiveTarget;
					}
					if (index != 1)
					{
						throw new IndexOutOfRangeException();
					}
					return this._negativeTarget;
				}
				else
				{
					if (index == 0)
					{
						return this._target;
					}
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000A7C4C File Offset: 0x000A5E4C
		internal CustomControllerElementTargetSetForFloat()
		{
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000A7CC8 File Offset: 0x000A5EC8
		internal CustomControllerElementTargetSetForFloat(CustomControllerElementTarget A_1)
		{
			this._splitValue = false;
			this._target = A_1;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000A7D54 File Offset: 0x000A5F54
		internal CustomControllerElementTargetSetForFloat(CustomControllerElementTarget A_1, CustomControllerElementTarget A_2)
		{
			this._splitValue = true;
			this._positiveTarget = A_1;
			this._negativeTarget = A_2;
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x0002ECB8 File Offset: 0x0002CEB8
		internal override void ClearElementCaches()
		{
			if (this._target == null)
			{
				return;
			}
			this._target.ClearElementCaches();
		}

		// Token: 0x04001A20 RID: 6688
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Splits the value into positive and negative sides which can be assigned to different Custom Controller elements.")]
		private bool _splitValue;

		// Token: 0x04001A21 RID: 6689
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The target element. This is unused if Split Value is enabled.")]
		private CustomControllerElementTarget _target = new CustomControllerElementTarget(new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Axis
		})
		{
			valueRange = CustomControllerElementTarget.ValueRange.Full
		};

		// Token: 0x04001A22 RID: 6690
		[CustomObfuscation(rename = false)]
		[Tooltip("The positive target element. This is unused if Split Value is not enabled.")]
		[SerializeField]
		private CustomControllerElementTarget _positiveTarget = new CustomControllerElementTarget(new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Button
		})
		{
			valueRange = CustomControllerElementTarget.ValueRange.Positive,
			valueContribution = Pole.Positive
		};

		// Token: 0x04001A23 RID: 6691
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The negative target element. This is unused if Split Value is not enabled.")]
		private CustomControllerElementTarget _negativeTarget = new CustomControllerElementTarget(new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Button
		})
		{
			valueRange = CustomControllerElementTarget.ValueRange.Negative,
			valueContribution = Pole.Positive
		};
	}
}

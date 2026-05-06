using System;
using Rewired.ComponentControls.Data;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003E9 RID: 1001
	[DisallowMultipleComponent]
	[Serializable]
	public abstract class CustomControllerControl : ComponentControl
	{
		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x0002BC45 File Offset: 0x00029E45
		internal CustomController RSWmlfbhZHOlNoAFouVXPmljbOsJA
		{
			get
			{
				return base.fhBJpCGkvbjNTQwsvPMHZRTpQSfb() as CustomController;
			}
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0002BC52 File Offset: 0x00029E52
		[CustomObfuscation(rename = false)]
		internal CustomControllerControl()
		{
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x0002BC5A File Offset: 0x00029E5A
		internal override bool ldcnOdEgUArlYDiFmxNwkiulDLNn
		{
			get
			{
				return base.fhBJpCGkvbjNTQwsvPMHZRTpQSfb() as CustomController != null;
			}
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x0002BC6D File Offset: 0x00029E6D
		internal override void pTenyXLBTjpRqwpCEsqjEcNOYEcP()
		{
			base.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.InputSourceUpdateEvent += new Action(this.nLAJppPgEaXsOggoAtXGUPgyBBmK);
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x0002BC9B File Offset: 0x00029E9B
		internal override void UoLSJoiBIheYPTxGTPWfzYvWsanT()
		{
			base.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.InputSourceUpdateEvent -= new Action(this.nLAJppPgEaXsOggoAtXGUPgyBBmK);
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x0002BCC3 File Offset: 0x00029EC3
		[CustomObfuscation(rename = false)]
		internal override IComponentController FindController()
		{
			return UnityTools.GetComponentInSelfOrParents<CustomController>(base.transform);
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0002BCD0 File Offset: 0x00029ED0
		[CustomObfuscation(rename = false)]
		internal override Type GetRequiredControllerType()
		{
			return typeof(CustomController);
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x000A259C File Offset: 0x000A079C
		internal void TFzSnmRAgIGZGStLrHZVKKJWEGUS(CustomControllerElementTargetSet A_1, float A_2, float A_3)
		{
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			if (A_1 == null)
			{
				return;
			}
			CustomControllerElementTargetSetForFloat customControllerElementTargetSetForFloat = A_1 as CustomControllerElementTargetSetForFloat;
			if (customControllerElementTargetSetForFloat != null)
			{
				if (!customControllerElementTargetSetForFloat.splitValue)
				{
					this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.target, A_2, A_3);
					return;
				}
				this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.positiveTarget, A_2, A_3);
				this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.negativeTarget, A_2, A_3);
				return;
			}
			else
			{
				CustomControllerElementTargetSetForBoolean customControllerElementTargetSetForBoolean = A_1 as CustomControllerElementTargetSetForBoolean;
				if (customControllerElementTargetSetForBoolean != null)
				{
					this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForBoolean.target, A_2, A_3);
					return;
				}
				return;
			}
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000A2610 File Offset: 0x000A0810
		internal void TFzSnmRAgIGZGStLrHZVKKJWEGUS(CustomControllerElementTargetSet A_1, bool A_2)
		{
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			if (A_1 == null)
			{
				return;
			}
			CustomControllerElementTargetSetForBoolean customControllerElementTargetSetForBoolean = A_1 as CustomControllerElementTargetSetForBoolean;
			if (customControllerElementTargetSetForBoolean != null)
			{
				this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForBoolean.target, A_2);
				return;
			}
			CustomControllerElementTargetSetForFloat customControllerElementTargetSetForFloat = A_1 as CustomControllerElementTargetSetForFloat;
			if (customControllerElementTargetSetForFloat == null)
			{
				return;
			}
			if (!customControllerElementTargetSetForFloat.splitValue)
			{
				this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.target, A_2);
				return;
			}
			this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.positiveTarget, A_2);
			this.TFzSnmRAgIGZGStLrHZVKKJWEGUS(customControllerElementTargetSetForFloat.negativeTarget, A_2);
		}

		// Token: 0x0600277F RID: 10111
		internal abstract void iWpgjtHAjzPWaqRcNdtziJcgtGEPA();

		// Token: 0x06002780 RID: 10112 RVA: 0x000A2680 File Offset: 0x000A0880
		private void TFzSnmRAgIGZGStLrHZVKKJWEGUS(CustomControllerElementTarget A_1, float A_2, float A_3)
		{
			if (A_1 == null)
			{
				return;
			}
			CustomControllerElementSelector.ElementType elementType = A_1.element.elementType;
			if (elementType == CustomControllerElementSelector.ElementType.Axis)
			{
				switch (A_1.valueRange)
				{
				case CustomControllerElementTarget.ValueRange.Full:
					if (A_1.invert)
					{
						A_2 *= -1f;
					}
					break;
				case CustomControllerElementTarget.ValueRange.Positive:
					if (A_2 < 0f)
					{
						A_2 = 0f;
					}
					if (A_1.valueContribution == Pole.Negative)
					{
						A_2 *= -1f;
					}
					break;
				case CustomControllerElementTarget.ValueRange.Negative:
					if (A_2 > 0f)
					{
						A_2 = 0f;
					}
					if (A_1.valueContribution == Pole.Positive)
					{
						A_2 *= -1f;
					}
					break;
				}
				this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.SetAxisValue(A_1.element, A_2);
				return;
			}
			if (elementType != CustomControllerElementSelector.ElementType.Button)
			{
				throw new NotImplementedException();
			}
			switch (A_1.valueRange)
			{
			case CustomControllerElementTarget.ValueRange.Positive:
				if (A_2 < 0f)
				{
					A_2 = 0f;
				}
				break;
			case CustomControllerElementTarget.ValueRange.Negative:
				if (A_2 > 0f)
				{
					A_2 = 0f;
				}
				break;
			}
			this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.SetButtonValue(A_1.element, MathTools.Abs(A_2) >= MathTools.Abs(A_3));
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000A2794 File Offset: 0x000A0994
		private void TFzSnmRAgIGZGStLrHZVKKJWEGUS(CustomControllerElementTarget A_1, bool A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			CustomControllerElementSelector.ElementType elementType = A_1.element.elementType;
			if (elementType == CustomControllerElementSelector.ElementType.Axis)
			{
				float num = (A_2 ? 1f : 0f);
				if (A_1.valueRange == CustomControllerElementTarget.ValueRange.Full)
				{
					if (A_1.invert)
					{
						num *= -1f;
					}
				}
				else if (A_1.valueContribution == Pole.Negative)
				{
					num *= -1f;
				}
				this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.SetAxisValue(A_1.element, num);
				return;
			}
			if (elementType != CustomControllerElementSelector.ElementType.Button)
			{
				throw new NotImplementedException();
			}
			this.RSWmlfbhZHOlNoAFouVXPmljbOsJA.SetButtonValue(A_1.element, A_2);
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0002BCDC File Offset: 0x00029EDC
		private void nLAJppPgEaXsOggoAtXGUPgyBBmK()
		{
			if (base.CJaJCKqnepEKtjPjxPtxTkZuGMdjb() || !base.PtSREMhhJXEmbrypczTShWxHWdzI())
			{
				return;
			}
			this.iWpgjtHAjzPWaqRcNdtziJcgtGEPA();
		}
	}
}

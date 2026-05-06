using System;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002BE RID: 702
	[Serializable]
	public sealed class CustomCalculation_LogitechGRacingWheelPedals : CustomCalculation
	{
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x00025FF4 File Offset: 0x000241F4
		internal override TypeWrapper.DataType pFzcqLTsETeMKjUksZXGRJrsuMhL
		{
			get
			{
				return TypeWrapper.DataType.Single;
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x0008C20C File Offset: 0x0008A40C
		internal override bool EkzhzPECoCnVDzcErxLmoCGmdGmJ()
		{
			bool flag = false;
			base.ClearResult();
			if (base.DataCount >= 1)
			{
				this._result = this.yEaBqCieIfYCZCayvEKvXVvLksTXA();
				flag = true;
			}
			base.ClearData();
			this._resultIsValid = flag;
			return flag;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0008C24C File Offset: 0x0008A44C
		private float yEaBqCieIfYCZCayvEKvXVvLksTXA()
		{
			if (base.DataCount < 2)
			{
				return 0f;
			}
			float num = this._data[0];
			if (this._data[0].type != TypeWrapper.DataType.Single)
			{
				return 0f;
			}
			if (this._data[1].type != TypeWrapper.DataType.Single)
			{
				return 0f;
			}
			float num2 = this._data[0];
			float num3 = this._data[1];
			this.nRNnFXuTVJNBCsKPFMJfaeuQEchA(num2, num3);
			if (this.bgkQyrtCvCNuOgsyagmRzBqYqRPr == CustomCalculation_LogitechGRacingWheelPedals.Mode.SharedAxis)
			{
				float num4 = num3;
				num4 = MathTools.ValueInNewRange(num4, 0f, 1f, 1f, -1f);
				if (num4 > 0f)
				{
					if (num4 > 1f || 1f - num4 <= 0.001f)
					{
						num4 = 1f;
					}
				}
				else if (num4 < 0f && (num4 < -1f || num4 + 1f <= 0.001f))
				{
					num4 = -1f;
				}
				num = num4;
			}
			else if (this.bgkQyrtCvCNuOgsyagmRzBqYqRPr == CustomCalculation_LogitechGRacingWheelPedals.Mode.SeparateAxes)
			{
				num = num2;
			}
			return num;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0008C35C File Offset: 0x0008A55C
		private void nRNnFXuTVJNBCsKPFMJfaeuQEchA(float A_1, float A_2)
		{
			CustomCalculation_LogitechGRacingWheelPedals.Mode mode = this.bgkQyrtCvCNuOgsyagmRzBqYqRPr;
			if (mode != CustomCalculation_LogitechGRacingWheelPedals.Mode.SharedAxis)
			{
				if (mode != CustomCalculation_LogitechGRacingWheelPedals.Mode.SeparateAxes)
				{
					return;
				}
				if (MathTools.Abs(A_2) >= 0.01f && MathTools.Abs(A_1) <= 0.01f)
				{
					this.bgkQyrtCvCNuOgsyagmRzBqYqRPr = CustomCalculation_LogitechGRacingWheelPedals.Mode.SharedAxis;
				}
			}
			else if (MathTools.Abs(A_1) >= 0.01f && MathTools.Abs(A_2) <= 0.01f)
			{
				this.bgkQyrtCvCNuOgsyagmRzBqYqRPr = CustomCalculation_LogitechGRacingWheelPedals.Mode.SeparateAxes;
				return;
			}
		}

		// Token: 0x04001312 RID: 4882
		private const TypeWrapper.DataType resultType = TypeWrapper.DataType.Single;

		// Token: 0x04001313 RID: 4883
		private const float dead = 0.01f;

		// Token: 0x04001314 RID: 4884
		[NonSerialized]
		private CustomCalculation_LogitechGRacingWheelPedals.Mode bgkQyrtCvCNuOgsyagmRzBqYqRPr;

		// Token: 0x020002BF RID: 703
		public enum Mode
		{
			// Token: 0x04001316 RID: 4886
			SharedAxis,
			// Token: 0x04001317 RID: 4887
			SeparateAxes
		}
	}
}

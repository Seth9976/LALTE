using System;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public sealed class CustomCalculation_Accelerometer : CustomCalculation
	{
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x00025FF4 File Offset: 0x000241F4
		internal override TypeWrapper.DataType pFzcqLTsETeMKjUksZXGRJrsuMhL
		{
			get
			{
				return TypeWrapper.DataType.Single;
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0008BE68 File Offset: 0x0008A068
		internal override bool EkzhzPECoCnVDzcErxLmoCGmdGmJ()
		{
			bool flag = false;
			base.ClearResult();
			if (base.DataCount >= 1)
			{
				CustomCalculation_Accelerometer.CalculationType calculationType = this._calculationType;
				if (calculationType != CustomCalculation_Accelerometer.CalculationType.Pitch)
				{
					if (calculationType == CustomCalculation_Accelerometer.CalculationType.Roll)
					{
						this._result = this.LxShqBKXFrhqHmyASbLKacmcrHcP();
						flag = true;
					}
				}
				else
				{
					this._result = this.jLOcanIakuZJhsPISUFyvipkOioTA();
					flag = true;
				}
			}
			base.ClearData();
			this._resultIsValid = flag;
			return flag;
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0008BECC File Offset: 0x0008A0CC
		private float jLOcanIakuZJhsPISUFyvipkOioTA()
		{
			Vector3 vector = default(Vector3);
			int num = MathTools.Min(base.DataCount, 3);
			for (int i = 0; i < num; i++)
			{
				if (this._data[i].type == TypeWrapper.DataType.Single)
				{
					vector[i] = this._data[i];
				}
			}
			float num2;
			if (this._inputType == CustomCalculation_Accelerometer.InputType.Gravity)
			{
				if (vector.x == 0f && vector.y == 0f && vector.z == 0f)
				{
					return 0f;
				}
				num2 = -MathTools.Atan2(-vector.z, -vector.y) * 57.29578f;
			}
			else
			{
				num2 = 0f;
			}
			CustomCalculation_Accelerometer.OutputType outputType = this._outputType;
			if (outputType == CustomCalculation_Accelerometer.OutputType.Axis)
			{
				return this.jxspEpGupgYyQKmTxwEayBTqIENA(num2);
			}
			if (outputType == CustomCalculation_Accelerometer.OutputType.Angle)
			{
				return num2;
			}
			return 0f;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0008BFA4 File Offset: 0x0008A1A4
		private float LxShqBKXFrhqHmyASbLKacmcrHcP()
		{
			Vector3 vector = default(Vector3);
			int num = MathTools.Min(base.DataCount, 3);
			for (int i = 0; i < num; i++)
			{
				vector[i] = this._data[i];
			}
			float num2;
			if (this._inputType == CustomCalculation_Accelerometer.InputType.Gravity)
			{
				if (vector.x == 0f && vector.y == 0f && vector.z == 0f)
				{
					return 0f;
				}
				num2 = -MathTools.Atan2(vector.x, -vector.y) * 57.29578f;
			}
			else
			{
				num2 = 0f;
			}
			CustomCalculation_Accelerometer.OutputType outputType = this._outputType;
			if (outputType == CustomCalculation_Accelerometer.OutputType.Axis)
			{
				return this.jxspEpGupgYyQKmTxwEayBTqIENA(num2);
			}
			if (outputType == CustomCalculation_Accelerometer.OutputType.Angle)
			{
				return num2;
			}
			return 0f;
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x00025FF8 File Offset: 0x000241F8
		private float jxspEpGupgYyQKmTxwEayBTqIENA(float A_1)
		{
			if (A_1 == 0f)
			{
				return 0f;
			}
			return MathTools.Abs(A_1) / 180f * MathTools.Sign(A_1);
		}

		// Token: 0x040012FD RID: 4861
		public CustomCalculation_Accelerometer.CalculationType _calculationType;

		// Token: 0x040012FE RID: 4862
		public CustomCalculation_Accelerometer.InputType _inputType;

		// Token: 0x040012FF RID: 4863
		public CustomCalculation_Accelerometer.OutputType _outputType;

		// Token: 0x020002B8 RID: 696
		public enum CalculationType
		{
			// Token: 0x04001301 RID: 4865
			Pitch,
			// Token: 0x04001302 RID: 4866
			Roll
		}

		// Token: 0x020002B9 RID: 697
		public enum OutputType
		{
			// Token: 0x04001304 RID: 4868
			Axis,
			// Token: 0x04001305 RID: 4869
			Angle
		}

		// Token: 0x020002BA RID: 698
		public enum InputType
		{
			// Token: 0x04001307 RID: 4871
			Acceleration,
			// Token: 0x04001308 RID: 4872
			UserAcceleration,
			// Token: 0x04001309 RID: 4873
			Gravity
		}
	}
}

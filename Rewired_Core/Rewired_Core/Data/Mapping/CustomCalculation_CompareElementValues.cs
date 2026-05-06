using System;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002BB RID: 699
	[Serializable]
	public sealed class CustomCalculation_CompareElementValues : CustomCalculation
	{
		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x00025FF4 File Offset: 0x000241F4
		internal override TypeWrapper.DataType pFzcqLTsETeMKjUksZXGRJrsuMhL
		{
			get
			{
				return TypeWrapper.DataType.Single;
			}
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x0008C064 File Offset: 0x0008A264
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

		// Token: 0x06001E5A RID: 7770 RVA: 0x0008C0A4 File Offset: 0x0008A2A4
		private float yEaBqCieIfYCZCayvEKvXVvLksTXA()
		{
			int dataCount = base.DataCount;
			if (dataCount == 0)
			{
				return 0f;
			}
			float num = this._data[0];
			for (int i = 1; i < dataCount; i++)
			{
				if (this._data[i].type != TypeWrapper.DataType.Single)
				{
					throw new Exception("Data type must be the same on all data fields!");
				}
				float num2 = this._data[i];
				switch (this._comparisonType)
				{
				case CustomCalculation_CompareElementValues.ComparisonType.Min:
					num = Math.Min(num, num2);
					break;
				case CustomCalculation_CompareElementValues.ComparisonType.Max:
					num = Math.Max(num, num2);
					break;
				case CustomCalculation_CompareElementValues.ComparisonType.MinAbs:
					num = MathTools.MinMagnitude(num, num2);
					break;
				case CustomCalculation_CompareElementValues.ComparisonType.MaxAbs:
					num = MathTools.MaxMagnitude(num, num2);
					break;
				}
			}
			return num;
		}

		// Token: 0x0400130A RID: 4874
		private const TypeWrapper.DataType resultType = TypeWrapper.DataType.Single;

		// Token: 0x0400130B RID: 4875
		[SerializeField]
		private CustomCalculation_CompareElementValues.ComparisonType _comparisonType;

		// Token: 0x020002BC RID: 700
		public enum ComparisonType
		{
			// Token: 0x0400130D RID: 4877
			Min,
			// Token: 0x0400130E RID: 4878
			Max,
			// Token: 0x0400130F RID: 4879
			MinAbs,
			// Token: 0x04001310 RID: 4880
			MaxAbs
		}
	}
}

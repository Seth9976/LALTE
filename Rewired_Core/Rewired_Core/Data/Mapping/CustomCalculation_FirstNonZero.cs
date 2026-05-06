using System;
using Rewired.Utils.Classes.Data;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002BD RID: 701
	[Serializable]
	public sealed class CustomCalculation_FirstNonZero : CustomCalculation
	{
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x00025FF4 File Offset: 0x000241F4
		internal override TypeWrapper.DataType pFzcqLTsETeMKjUksZXGRJrsuMhL
		{
			get
			{
				return TypeWrapper.DataType.Single;
			}
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x0008C15C File Offset: 0x0008A35C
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

		// Token: 0x06001E5E RID: 7774 RVA: 0x0008C19C File Offset: 0x0008A39C
		private float yEaBqCieIfYCZCayvEKvXVvLksTXA()
		{
			int dataCount = base.DataCount;
			if (dataCount == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < dataCount; i++)
			{
				if (this._data[i].type != TypeWrapper.DataType.Single)
				{
					throw new Exception("Data type must be the same on all data fields!");
				}
				float num2 = this._data[i];
				if (num2 != 0f)
				{
					num = num2;
					break;
				}
			}
			return num;
		}

		// Token: 0x04001311 RID: 4881
		private const TypeWrapper.DataType resultType = TypeWrapper.DataType.Single;
	}
}

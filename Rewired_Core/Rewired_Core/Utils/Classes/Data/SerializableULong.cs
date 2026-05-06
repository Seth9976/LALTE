using System;
using UnityEngine;

namespace Rewired.Utils.Classes.Data
{
	// Token: 0x020004D3 RID: 1235
	[Serializable]
	public class SerializableULong
	{
		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060032C2 RID: 12994 RVA: 0x00035ABA File Offset: 0x00033CBA
		// (set) Token: 0x060032C3 RID: 12995 RVA: 0x00035ACE File Offset: 0x00033CCE
		public ulong value
		{
			get
			{
				return this.iAVjccjOHYbGdnoshqqtnqUIuNFx(this.ulong_32BitLow, this.ulong_32BitHigh);
			}
			set
			{
				this.XOcAYqjodASBzoXWbPMBcahxgyWHA(value, out this.ulong_32BitLow, out this.ulong_32BitHigh);
			}
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x0001212C File Offset: 0x0001032C
		public SerializableULong()
		{
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x00035AE3 File Offset: 0x00033CE3
		public SerializableULong(SerializableULong A_1)
		{
			this.ulong_32BitLow = A_1.ulong_32BitLow;
			this.ulong_32BitHigh = A_1.ulong_32BitHigh;
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x00035B03 File Offset: 0x00033D03
		private void XOcAYqjodASBzoXWbPMBcahxgyWHA(ulong A_1, out int A_2, out int A_3)
		{
			A_2 = (int)A_1;
			A_3 = (int)(A_1 >> 32);
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x000BD97C File Offset: 0x000BBB7C
		private ulong iAVjccjOHYbGdnoshqqtnqUIuNFx(int A_1, int A_2)
		{
			ulong num = (ulong)((long)A_1 & (long)((ulong)(-1)));
			ulong num2 = (ulong)((ulong)((long)A_2) << 32);
			return num | num2;
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x00035B10 File Offset: 0x00033D10
		public SerializableULong Clone()
		{
			return new SerializableULong
			{
				ulong_32BitLow = this.ulong_32BitLow,
				ulong_32BitHigh = this.ulong_32BitHigh
			};
		}

		// Token: 0x04001CE6 RID: 7398
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int ulong_32BitLow;

		// Token: 0x04001CE7 RID: 7399
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int ulong_32BitHigh;
	}
}

using System;
using System.Collections.Generic;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003B8 RID: 952
	[Preserve]
	[Serializable]
	public struct DualSenseTriggerEffectPositionValueSet
	{
		// Token: 0x0600258F RID: 9615 RVA: 0x0009FBEC File Offset: 0x0009DDEC
		public DualSenseTriggerEffectPositionValueSet(IList<byte> A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (A_1.Count != 10)
			{
				throw new ArgumentException("collection count must be " + 10.ToString());
			}
			this._position0 = A_1[0];
			this._position1 = A_1[1];
			this._position2 = A_1[2];
			this._position3 = A_1[3];
			this._position4 = A_1[4];
			this._position5 = A_1[5];
			this._position6 = A_1[6];
			this._position7 = A_1[7];
			this._position8 = A_1[8];
			this._position9 = A_1[9];
		}

		// Token: 0x17000852 RID: 2130
		public byte this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return this._position0;
				case 1:
					return this._position1;
				case 2:
					return this._position2;
				case 3:
					return this._position3;
				case 4:
					return this._position4;
				case 5:
					return this._position5;
				case 6:
					return this._position6;
				case 7:
					return this._position7;
				case 8:
					return this._position8;
				case 9:
					return this._position9;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
			set
			{
				switch (index)
				{
				case 0:
					this._position0 = value;
					return;
				case 1:
					this._position1 = value;
					return;
				case 2:
					this._position2 = value;
					return;
				case 3:
					this._position3 = value;
					return;
				case 4:
					this._position4 = value;
					return;
				case 5:
					this._position5 = value;
					return;
				case 6:
					this._position6 = value;
					return;
				case 7:
					this._position7 = value;
					return;
				case 8:
					this._position8 = value;
					return;
				case 9:
					this._position9 = value;
					return;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x0009FDD8 File Offset: 0x0009DFD8
		public byte[] ToArray()
		{
			byte[] array = new byte[10];
			this.CopyTo(array);
			return array;
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x0009FDF8 File Offset: 0x0009DFF8
		public void CopyTo(byte[] destination)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (destination.Length < 10)
			{
				throw new ArgumentException("destination.Length must be " + 10.ToString() + "or greater.");
			}
			destination[0] = this._position0;
			destination[1] = this._position1;
			destination[2] = this._position2;
			destination[3] = this._position3;
			destination[4] = this._position4;
			destination[5] = this._position5;
			destination[6] = this._position6;
			destination[7] = this._position7;
			destination[8] = this._position8;
			destination[9] = this._position9;
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x0009FE94 File Offset: 0x0009E094
		internal void PNqNuJPYlrlUlNduhySNIRbZSpaN(byte A_1, byte A_2)
		{
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				byte b = this[i];
				if (b < A_1)
				{
					this[i] = A_1;
					flag = true;
				}
				else if (b > A_2)
				{
					flag = true;
					this[i] = A_2;
				}
			}
			if (flag)
			{
				Logger.LogWarning("One or more values in trigger effect position value set was outside the allowed range and was clamped.", true);
			}
		}

		// Token: 0x04001767 RID: 5991
		public const int Count = 10;

		// Token: 0x04001768 RID: 5992
		[SerializeField]
		private byte _position0;

		// Token: 0x04001769 RID: 5993
		[SerializeField]
		private byte _position1;

		// Token: 0x0400176A RID: 5994
		[SerializeField]
		private byte _position2;

		// Token: 0x0400176B RID: 5995
		[SerializeField]
		private byte _position3;

		// Token: 0x0400176C RID: 5996
		[SerializeField]
		private byte _position4;

		// Token: 0x0400176D RID: 5997
		[SerializeField]
		private byte _position5;

		// Token: 0x0400176E RID: 5998
		[SerializeField]
		private byte _position6;

		// Token: 0x0400176F RID: 5999
		[SerializeField]
		private byte _position7;

		// Token: 0x04001770 RID: 6000
		[SerializeField]
		private byte _position8;

		// Token: 0x04001771 RID: 6001
		[SerializeField]
		private byte _position9;
	}
}

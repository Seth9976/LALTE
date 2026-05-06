using System;
using Rewired.Utils.Attributes;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003C6 RID: 966
	[Serializable]
	public struct NintendoSwitchGamepadVibration : IEquatable<NintendoSwitchGamepadVibration>
	{
		// Token: 0x06002610 RID: 9744 RVA: 0x000A0BB4 File Offset: 0x0009EDB4
		internal NintendoSwitchGamepadVibration(float A_1, float A_2, float A_3, float A_4)
		{
			if (A_1 < 0f)
			{
				A_1 = 0f;
			}
			if (A_1 > 1f)
			{
				A_1 = 1f;
			}
			if (A_2 < 0f)
			{
				A_2 = 0f;
			}
			if (A_3 < 0f)
			{
				A_3 = 0f;
			}
			if (A_3 > 1f)
			{
				A_3 = 1f;
			}
			if (A_4 < 0f)
			{
				A_4 = 0f;
			}
			this.amplitudeLow = A_1;
			this.frequencyLow = A_2;
			this.amplitudeHigh = A_3;
			this.frequencyHigh = A_4;
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0002A366 File Offset: 0x00028566
		public bool Equals(NintendoSwitchGamepadVibration other)
		{
			return this.amplitudeLow == other.amplitudeLow && this.frequencyLow == other.frequencyLow && this.amplitudeHigh == other.amplitudeHigh && this.frequencyHigh == other.frequencyHigh;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0002A3A2 File Offset: 0x000285A2
		public override bool Equals(object obj)
		{
			return obj != null && obj is NintendoSwitchGamepadVibration && this.Equals((NintendoSwitchGamepadVibration)obj);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x0002A3BD File Offset: 0x000285BD
		public override int GetHashCode()
		{
			return (((17 * 29 + this.amplitudeLow.GetHashCode()) * 29 + this.frequencyLow.GetHashCode()) * 29 + this.amplitudeHigh.GetHashCode()) * 29 + this.frequencyHigh.GetHashCode();
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x0002A366 File Offset: 0x00028566
		public static bool operator ==(NintendoSwitchGamepadVibration a, NintendoSwitchGamepadVibration b)
		{
			return a.amplitudeLow == b.amplitudeLow && a.frequencyLow == b.frequencyLow && a.amplitudeHigh == b.amplitudeHigh && a.frequencyHigh == b.frequencyHigh;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0002A3FD File Offset: 0x000285FD
		public static bool operator !=(NintendoSwitchGamepadVibration a, NintendoSwitchGamepadVibration b)
		{
			return !(a == b);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000A0C3C File Offset: 0x0009EE3C
		public override string ToString()
		{
			return string.Format("Low:{0}, {1}Hz, High:{2}, {3}Hz", new object[]
			{
				this.amplitudeLow.ToString("f3"),
				this.frequencyLow.ToString("f3"),
				this.amplitudeHigh.ToString("f3"),
				this.frequencyHigh.ToString("f3")
			});
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x000A0CA8 File Offset: 0x0009EEA8
		internal static NintendoSwitchGamepadVibration XBNiZyLuKHgAzhypWftzDGOGOsbgb
		{
			get
			{
				return default(NintendoSwitchGamepadVibration);
			}
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x0002A409 File Offset: 0x00028609
		public static NintendoSwitchGamepadVibration Create()
		{
			return new NintendoSwitchGamepadVibration(0f, 160f, 0f, 320f);
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x0002A424 File Offset: 0x00028624
		public static NintendoSwitchGamepadVibration Create(float amplitudeLow, float frequencyLow, float amplitudeHigh, float frequencyHigh)
		{
			return new NintendoSwitchGamepadVibration(amplitudeLow, frequencyLow, amplitudeHigh, frequencyHigh);
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x0002A42F File Offset: 0x0002862F
		public static NintendoSwitchGamepadVibration Create(float amplitudeLow, float amplitudeHigh)
		{
			return new NintendoSwitchGamepadVibration(amplitudeLow, 160f, amplitudeHigh, 320f);
		}

		// Token: 0x0400178C RID: 6028
		internal const int frequencyLowDefault = 160;

		// Token: 0x0400178D RID: 6029
		internal const int frequencyHighDefault = 320;

		// Token: 0x0400178E RID: 6030
		public const float frequencyLowMin = 40.875885f;

		// Token: 0x0400178F RID: 6031
		public const float frequencyLowMax = 626.28613f;

		// Token: 0x04001790 RID: 6032
		public const float frequencyHighMin = 81.75177f;

		// Token: 0x04001791 RID: 6033
		public const float frequencyHighMax = 1252.5723f;

		// Token: 0x04001792 RID: 6034
		[FieldRange(0f, 1f)]
		public float amplitudeLow;

		// Token: 0x04001793 RID: 6035
		[FieldRange(40.875885f, 626.28613f)]
		public float frequencyLow;

		// Token: 0x04001794 RID: 6036
		[FieldRange(0f, 1f)]
		public float amplitudeHigh;

		// Token: 0x04001795 RID: 6037
		[FieldRange(81.75177f, 1252.5723f)]
		public float frequencyHigh;
	}
}

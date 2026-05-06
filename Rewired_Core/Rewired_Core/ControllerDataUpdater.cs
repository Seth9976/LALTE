using System;

namespace Rewired
{
	// Token: 0x020000DB RID: 219
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class ControllerDataUpdater
	{
		// Token: 0x06000718 RID: 1816 RVA: 0x00047268 File Offset: 0x00045468
		public ControllerDataUpdater(InputSource A_1, int A_2, int A_3, UnknownControllerHat[] A_4)
		{
			if (A_2 < 0 || A_3 < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.source = A_1;
			this.axisCount = A_2;
			this.buttonCount = A_3;
			this.qBMlyCScvJrdgcIBihnydbytKQFzA = A_4;
			this.axisValues = new float[A_2];
			this.buttonValues = new bool[A_3];
			this.buttonPressureValues = new float[A_3];
			this.axisHasBeenPressedOSXLinux = new bool[A_2];
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000472D8 File Offset: 0x000454D8
		public bool IsUnknownHatCardinal(int buttonIndex)
		{
			if (this.qBMlyCScvJrdgcIBihnydbytKQFzA == null)
			{
				return false;
			}
			for (int i = 0; i < this.qBMlyCScvJrdgcIBihnydbytKQFzA.Length; i++)
			{
				if (this.qBMlyCScvJrdgcIBihnydbytKQFzA[i].IsButtonIndexCardinal(buttonIndex))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00047318 File Offset: 0x00045518
		public UnknownControllerHat.HatButtons GetUnknownHatButtons(int buttonIndex)
		{
			if (this.qBMlyCScvJrdgcIBihnydbytKQFzA == null)
			{
				return null;
			}
			for (int i = 0; i < this.qBMlyCScvJrdgcIBihnydbytKQFzA.Length; i++)
			{
				if (this.qBMlyCScvJrdgcIBihnydbytKQFzA[i].ContainsButtonIndex(buttonIndex))
				{
					return this.qBMlyCScvJrdgcIBihnydbytKQFzA[i].GetButtons();
				}
			}
			return null;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00047364 File Offset: 0x00045564
		public void ClearData()
		{
			Array.Clear(this.axisValues, 0, this.axisValues.Length);
			Array.Clear(this.buttonValues, 0, this.buttonValues.Length);
			Array.Clear(this.buttonPressureValues, 0, this.buttonPressureValues.Length);
			Array.Clear(this.axisHasBeenPressedOSXLinux, 0, this.axisHasBeenPressedOSXLinux.Length);
			this.hasReceivedInput = false;
		}

		// Token: 0x040005E1 RID: 1505
		public readonly InputSource source;

		// Token: 0x040005E2 RID: 1506
		public readonly int axisCount;

		// Token: 0x040005E3 RID: 1507
		public readonly int buttonCount;

		// Token: 0x040005E4 RID: 1508
		public readonly float[] axisValues;

		// Token: 0x040005E5 RID: 1509
		public readonly bool[] buttonValues;

		// Token: 0x040005E6 RID: 1510
		public readonly float[] buttonPressureValues;

		// Token: 0x040005E7 RID: 1511
		public readonly bool[] axisHasBeenPressedOSXLinux;

		// Token: 0x040005E8 RID: 1512
		private readonly UnknownControllerHat[] qBMlyCScvJrdgcIBihnydbytKQFzA;

		// Token: 0x040005E9 RID: 1513
		public bool hasReceivedInput;
	}
}

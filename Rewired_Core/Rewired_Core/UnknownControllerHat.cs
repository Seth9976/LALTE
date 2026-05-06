using System;
using Rewired.Utils;

namespace Rewired
{
	// Token: 0x0200001C RID: 28
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal class UnknownControllerHat
	{
		// Token: 0x06000188 RID: 392 RVA: 0x000123E9 File Offset: 0x000105E9
		public UnknownControllerHat(UnknownControllerHat.HatButtons A_1)
		{
			this.swIADBlyHtnCRdnytPiIcGxBOWeu = A_1;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00038DB0 File Offset: 0x00036FB0
		public bool ContainsButtonIndex(int index)
		{
			for (int i = 0; i < 8; i++)
			{
				if (this.swIADBlyHtnCRdnytPiIcGxBOWeu.Contains(index))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00038DDC File Offset: 0x00036FDC
		public bool IsButtonIndexCardinal(int index)
		{
			for (int i = 0; i < 8; i++)
			{
				if (this.swIADBlyHtnCRdnytPiIcGxBOWeu.IsCardinal(index))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000123F8 File Offset: 0x000105F8
		public UnknownControllerHat.HatButtons GetButtons()
		{
			return this.swIADBlyHtnCRdnytPiIcGxBOWeu;
		}

		// Token: 0x04000097 RID: 151
		private UnknownControllerHat.HatButtons swIADBlyHtnCRdnytPiIcGxBOWeu;

		// Token: 0x0200001D RID: 29
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
		[CustomObfuscation(rename = false)]
		public class HatButtons
		{
			// Token: 0x17000073 RID: 115
			public int this[int index]
			{
				get
				{
					return this.swIADBlyHtnCRdnytPiIcGxBOWeu[index];
				}
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0001240A File Offset: 0x0001060A
			public HatButtons(int[] A_1)
			{
				this.swIADBlyHtnCRdnytPiIcGxBOWeu = A_1;
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00038E08 File Offset: 0x00037008
			public void GetNeighbors(int button, out int neighbor1, out int neighbor2)
			{
				int num = this.IndexOf(button);
				if (num < 0)
				{
					neighbor1 = -1;
					neighbor2 = -1;
					return;
				}
				if (num > 0)
				{
					neighbor1 = this.swIADBlyHtnCRdnytPiIcGxBOWeu[num - 1];
				}
				else
				{
					neighbor1 = this.swIADBlyHtnCRdnytPiIcGxBOWeu[this.swIADBlyHtnCRdnytPiIcGxBOWeu.Length - 1];
				}
				if (num >= this.swIADBlyHtnCRdnytPiIcGxBOWeu.Length - 1)
				{
					neighbor2 = this.swIADBlyHtnCRdnytPiIcGxBOWeu[0];
					return;
				}
				neighbor2 = this.swIADBlyHtnCRdnytPiIcGxBOWeu[num + 1];
			}

			// Token: 0x0600018F RID: 399 RVA: 0x00038E74 File Offset: 0x00037074
			public bool IsCardinal(int button)
			{
				int num = this.IndexOf(button);
				return num >= 0 && MathTools.IsEven(num);
			}

			// Token: 0x06000190 RID: 400 RVA: 0x00038E98 File Offset: 0x00037098
			public bool IsCorner(int button)
			{
				int num = this.IndexOf(button);
				return num >= 0 && !MathTools.IsEven(num);
			}

			// Token: 0x06000191 RID: 401 RVA: 0x00038EBC File Offset: 0x000370BC
			public int IndexOf(int button)
			{
				for (int i = 0; i < this.swIADBlyHtnCRdnytPiIcGxBOWeu.Length; i++)
				{
					if (this.swIADBlyHtnCRdnytPiIcGxBOWeu[i] == button)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00012419 File Offset: 0x00010619
			public bool Contains(int button)
			{
				return this.IndexOf(button) >= 0;
			}

			// Token: 0x04000098 RID: 152
			private int[] swIADBlyHtnCRdnytPiIcGxBOWeu;
		}
	}
}

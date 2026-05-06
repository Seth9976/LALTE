using System;
using System.Collections.Generic;

namespace Rewired
{
	// Token: 0x0200014E RID: 334
	public struct PlayerSaveData
	{
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0001BA26 File Offset: 0x00019C26
		public JoystickMapSaveData[] joystickMapSaveData
		{
			get
			{
				return this.kvKgHSahckSXxQeXLTPAalAnFfVfb;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0001BA2E File Offset: 0x00019C2E
		public KeyboardMapSaveData[] keyboardMapSaveData
		{
			get
			{
				return this.GPqSteZHVzvnKCXpmGbvQLhdXjnh;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0001BA36 File Offset: 0x00019C36
		public MouseMapSaveData[] mouseMapSaveData
		{
			get
			{
				return this.sTlQVzelyRVwgXUAyDmjArBSFNTl;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0001BA3E File Offset: 0x00019C3E
		public CustomControllerMapSaveData[] customControllerMapSaveData
		{
			get
			{
				return this.weupQzXFBGYfUxqoYpfxIepeYBjm;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0001BA46 File Offset: 0x00019C46
		public InputBehavior[] inputBehaviors
		{
			get
			{
				return this.HXwnveCpxrWNnRVUxarftuCGTvmc;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0001BA4E File Offset: 0x00019C4E
		public int joystickMapCount
		{
			get
			{
				if (this.kvKgHSahckSXxQeXLTPAalAnFfVfb == null)
				{
					return 0;
				}
				return this.kvKgHSahckSXxQeXLTPAalAnFfVfb.Length;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0001BA62 File Offset: 0x00019C62
		public int keyboardMapCount
		{
			get
			{
				if (this.GPqSteZHVzvnKCXpmGbvQLhdXjnh == null)
				{
					return 0;
				}
				return this.GPqSteZHVzvnKCXpmGbvQLhdXjnh.Length;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0001BA76 File Offset: 0x00019C76
		public int mouseMapCount
		{
			get
			{
				if (this.sTlQVzelyRVwgXUAyDmjArBSFNTl == null)
				{
					return 0;
				}
				return this.sTlQVzelyRVwgXUAyDmjArBSFNTl.Length;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0001BA8A File Offset: 0x00019C8A
		public int customControllerMapCount
		{
			get
			{
				if (this.weupQzXFBGYfUxqoYpfxIepeYBjm == null)
				{
					return 0;
				}
				return this.weupQzXFBGYfUxqoYpfxIepeYBjm.Length;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0001BA9E File Offset: 0x00019C9E
		public int inputBehaviorCount
		{
			get
			{
				if (this.HXwnveCpxrWNnRVUxarftuCGTvmc == null)
				{
					return 0;
				}
				return this.HXwnveCpxrWNnRVUxarftuCGTvmc.Length;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0001BAB2 File Offset: 0x00019CB2
		public IEnumerable<ControllerMapSaveData> AllControllerMapSaveData
		{
			get
			{
				if (this.kvKgHSahckSXxQeXLTPAalAnFfVfb != null)
				{
					int num;
					for (int i = 0; i < this.kvKgHSahckSXxQeXLTPAalAnFfVfb.Length; i = num + 1)
					{
						if (this.kvKgHSahckSXxQeXLTPAalAnFfVfb[i] != null)
						{
							yield return this.kvKgHSahckSXxQeXLTPAalAnFfVfb[i];
						}
						num = i;
					}
				}
				if (this.GPqSteZHVzvnKCXpmGbvQLhdXjnh != null)
				{
					int num;
					for (int i = 0; i < this.GPqSteZHVzvnKCXpmGbvQLhdXjnh.Length; i = num + 1)
					{
						if (this.GPqSteZHVzvnKCXpmGbvQLhdXjnh[i] != null)
						{
							yield return this.GPqSteZHVzvnKCXpmGbvQLhdXjnh[i];
						}
						num = i;
					}
				}
				if (this.sTlQVzelyRVwgXUAyDmjArBSFNTl != null)
				{
					int num;
					for (int i = 0; i < this.sTlQVzelyRVwgXUAyDmjArBSFNTl.Length; i = num + 1)
					{
						if (this.sTlQVzelyRVwgXUAyDmjArBSFNTl[i] != null)
						{
							yield return this.sTlQVzelyRVwgXUAyDmjArBSFNTl[i];
						}
						num = i;
					}
				}
				if (this.weupQzXFBGYfUxqoYpfxIepeYBjm != null)
				{
					int num;
					for (int i = 0; i < this.weupQzXFBGYfUxqoYpfxIepeYBjm.Length; i = num + 1)
					{
						if (this.weupQzXFBGYfUxqoYpfxIepeYBjm[i] != null)
						{
							yield return this.weupQzXFBGYfUxqoYpfxIepeYBjm[i];
						}
						num = i;
					}
				}
				yield break;
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0005E1D4 File Offset: 0x0005C3D4
		internal PlayerSaveData(JoystickMapSaveData[] A_1, KeyboardMapSaveData[] A_2, MouseMapSaveData[] A_3, CustomControllerMapSaveData[] A_4, IList<InputBehavior> A_5)
		{
			this.kvKgHSahckSXxQeXLTPAalAnFfVfb = A_1;
			this.GPqSteZHVzvnKCXpmGbvQLhdXjnh = A_2;
			this.sTlQVzelyRVwgXUAyDmjArBSFNTl = A_3;
			this.weupQzXFBGYfUxqoYpfxIepeYBjm = A_4;
			int num = ((A_5 != null) ? A_5.Count : 0);
			this.HXwnveCpxrWNnRVUxarftuCGTvmc = new InputBehavior[num];
			for (int i = 0; i < num; i++)
			{
				this.HXwnveCpxrWNnRVUxarftuCGTvmc[i] = A_5[i];
			}
		}

		// Token: 0x040008BC RID: 2236
		private JoystickMapSaveData[] kvKgHSahckSXxQeXLTPAalAnFfVfb;

		// Token: 0x040008BD RID: 2237
		private KeyboardMapSaveData[] GPqSteZHVzvnKCXpmGbvQLhdXjnh;

		// Token: 0x040008BE RID: 2238
		private MouseMapSaveData[] sTlQVzelyRVwgXUAyDmjArBSFNTl;

		// Token: 0x040008BF RID: 2239
		private CustomControllerMapSaveData[] weupQzXFBGYfUxqoYpfxIepeYBjm;

		// Token: 0x040008C0 RID: 2240
		private InputBehavior[] HXwnveCpxrWNnRVUxarftuCGTvmc;
	}
}

using System;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200003E RID: 62
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	internal static class ThreadSafeUnityInput
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00012B7A File Offset: 0x00010D7A
		public static ThreadSafeUnityInput.Mouse mouse
		{
			get
			{
				ThreadSafeUnityInput.Mouse mouse;
				if ((mouse = ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq) == null)
				{
					mouse = (ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq = new ThreadSafeUnityInput.Mouse());
				}
				return mouse;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00012B90 File Offset: 0x00010D90
		public static ThreadSafeUnityInput.Keyboard keyboard
		{
			get
			{
				ThreadSafeUnityInput.Keyboard keyboard;
				if ((keyboard = ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv) == null)
				{
					keyboard = (ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv = new ThreadSafeUnityInput.Keyboard());
				}
				return keyboard;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00011D31 File Offset: 0x0000FF31
		public static void Initialize()
		{
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00012BA6 File Offset: 0x00010DA6
		public static void PostInitialize()
		{
			if (ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv != null)
			{
				ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv.PostInitialize();
			}
			if (ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq != null)
			{
				ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq.PostInitialize();
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00011D31 File Offset: 0x0000FF31
		public static void PostInitialize2()
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00012BCA File Offset: 0x00010DCA
		public static void Deinitialize()
		{
			if (ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv != null)
			{
				ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv = null;
			}
			if (ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq != null)
			{
				ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq = null;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00012BE6 File Offset: 0x00010DE6
		public static void Update()
		{
			if (ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv != null)
			{
				ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv.enabled = ReInput.controllers.Keyboard.enabled;
				ThreadSafeUnityInput.THOezOuDGfmBBQUyXkuExOQtCoyv.Update();
			}
			if (ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq != null)
			{
				ThreadSafeUnityInput.eXAnOWOudwhovexVuxKMDgTJeClq.Update();
			}
		}

		// Token: 0x04000104 RID: 260
		private static ThreadSafeUnityInput.Mouse eXAnOWOudwhovexVuxKMDgTJeClq;

		// Token: 0x04000105 RID: 261
		private static ThreadSafeUnityInput.Keyboard THOezOuDGfmBBQUyXkuExOQtCoyv;

		// Token: 0x0200003F RID: 63
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
		[CustomObfuscation(rename = false)]
		public sealed class Keyboard
		{
			// Token: 0x1700008B RID: 139
			// (get) Token: 0x0600024E RID: 590 RVA: 0x00012C23 File Offset: 0x00010E23
			// (set) Token: 0x0600024F RID: 591 RVA: 0x00012C2B File Offset: 0x00010E2B
			public bool enabled
			{
				get
				{
					return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
				}
				set
				{
					if (value == this.rxtlvrHnUnMbylxERfREDYZtKkxg)
					{
						return;
					}
					this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
					if (!this.rxtlvrHnUnMbylxERfREDYZtKkxg)
					{
						this.Clear();
					}
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000250 RID: 592 RVA: 0x00012C4C File Offset: 0x00010E4C
			public bool monitoring
			{
				get
				{
					return this.bUCUgccXbeJWgBjSojrLCiGAsvBc > 0;
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06000251 RID: 593 RVA: 0x00012C57 File Offset: 0x00010E57
			public int keyCount
			{
				get
				{
					return 132;
				}
			}

			// Token: 0x06000252 RID: 594 RVA: 0x0003AB50 File Offset: 0x00038D50
			static Keyboard()
			{
				if (UnityTools.isAndroidPlatform)
				{
					int[] keyboardKeyValues = Consts._keyboardKeyValues;
					ThreadSafeUnityInput.Keyboard.eIvevtwMzfgwWbQZOoqOOILhldrL = new int[]
					{
						ThreadSafeUnityInput.Keyboard.keyValueIndex_Escape = ArrayTools.IndexOf(keyboardKeyValues, 27),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_Menu = ArrayTools.IndexOf(keyboardKeyValues, 319),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_F2 = ArrayTools.IndexOf(keyboardKeyValues, 283),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_UpArrow = ArrayTools.IndexOf(keyboardKeyValues, 273),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_RightArrow = ArrayTools.IndexOf(keyboardKeyValues, 275),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_DownArrow = ArrayTools.IndexOf(keyboardKeyValues, 274),
						ThreadSafeUnityInput.Keyboard.keyValueIndex_LeftArrow = ArrayTools.IndexOf(keyboardKeyValues, 276)
					};
				}
			}

			// Token: 0x06000253 RID: 595 RVA: 0x0003AC04 File Offset: 0x00038E04
			public Keyboard()
			{
				this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ = new bool[132];
				int[] keyboardKeyValues = Consts._keyboardKeyValues;
				int num = keyboardKeyValues.Length;
				for (int i = 0; i < num; i++)
				{
					if (keyboardKeyValues[i] > this.hEliaVKgAePHRiOJUTLiBSlkdjEpb)
					{
						this.hEliaVKgAePHRiOJUTLiBSlkdjEpb = keyboardKeyValues[i];
					}
				}
				this.nRACIIEJDrSpzlPGplNQgzpkFWckA = new int[this.hEliaVKgAePHRiOJUTLiBSlkdjEpb + 1];
				ArrayTools.Fill<int>(this.nRACIIEJDrSpzlPGplNQgzpkFWckA, -1);
				for (int j = 0; j < num; j++)
				{
					this.nRACIIEJDrSpzlPGplNQgzpkFWckA[keyboardKeyValues[j]] = j;
				}
			}

			// Token: 0x06000254 RID: 596 RVA: 0x00012C5E File Offset: 0x00010E5E
			public void Initialize()
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc != 0)
				{
					this.JyTrtOQaZupTOhMNJRqbQKtMyIjr();
				}
				this.mDXDqhePAJGzTIYxBhxUKrjetTkw();
			}

			// Token: 0x06000255 RID: 597 RVA: 0x00012C74 File Offset: 0x00010E74
			public void PostInitialize()
			{
				this.Update();
			}

			// Token: 0x06000256 RID: 598 RVA: 0x0003AC88 File Offset: 0x00038E88
			public void Update()
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					return;
				}
				if (Input.anyKey)
				{
					this.jKugjzCrbEJCVDJRlyqunXolAfTN = true;
					if (this.rxtlvrHnUnMbylxERfREDYZtKkxg)
					{
						int[] keyboardKeyValues = Consts._keyboardKeyValues;
						for (int i = 0; i < 132; i++)
						{
							this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[i] = Input.GetKey((KeyCode)keyboardKeyValues[i]);
						}
						return;
					}
					if (this.zmdYUvXZbOhmejnkFGZMhPDevtHsA)
					{
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_Escape] = this.GetKey(KeyCode.Escape);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_Menu] = this.GetKey(KeyCode.Menu);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_F2] = this.GetKey(KeyCode.F2);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_UpArrow] = this.GetKey(KeyCode.UpArrow);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_RightArrow] = this.GetKey(KeyCode.RightArrow);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_DownArrow] = this.GetKey(KeyCode.DownArrow);
						this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[ThreadSafeUnityInput.Keyboard.keyValueIndex_LeftArrow] = this.GetKey(KeyCode.LeftArrow);
						return;
					}
				}
				else if (this.jKugjzCrbEJCVDJRlyqunXolAfTN)
				{
					Array.Clear(this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ, 0, this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ.Length);
				}
			}

			// Token: 0x06000257 RID: 599 RVA: 0x0003ADA4 File Offset: 0x00038FA4
			public void Monitor(bool state)
			{
				if (state)
				{
					this.bUCUgccXbeJWgBjSojrLCiGAsvBc++;
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 1)
					{
						this.RfRySfXaURlRtJIhdeqUoaSahNIjA();
						return;
					}
				}
				else
				{
					this.bUCUgccXbeJWgBjSojrLCiGAsvBc--;
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc < 0)
					{
						this.bUCUgccXbeJWgBjSojrLCiGAsvBc = 0;
						this.MvJZIqRDSxdpREQTBfWHjXGdoZNSA();
					}
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
					{
						this.jakxLQiwaFLESxyhMKuNgLYBdgMf();
					}
				}
			}

			// Token: 0x06000258 RID: 600 RVA: 0x00012C7C File Offset: 0x00010E7C
			public bool GetKey(KeyCode keyCode)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.ebtFQcXOgTatJcKjOetYhLaHGRwr();
					return false;
				}
				return keyCode <= (KeyCode)this.hEliaVKgAePHRiOJUTLiBSlkdjEpb && this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[this.nRACIIEJDrSpzlPGplNQgzpkFWckA[(int)keyCode]];
			}

			// Token: 0x06000259 RID: 601 RVA: 0x00012CA8 File Offset: 0x00010EA8
			public void GetKeyValues(bool[] values)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.ebtFQcXOgTatJcKjOetYhLaHGRwr();
					return;
				}
				if (values == null || values.Length < 132)
				{
					return;
				}
				Array.Copy(this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ, values, 132);
			}

			// Token: 0x0600025A RID: 602 RVA: 0x0003AE04 File Offset: 0x00039004
			public void Clear()
			{
				if (this.zmdYUvXZbOhmejnkFGZMhPDevtHsA)
				{
					for (int i = 0; i < 132; i++)
					{
						if (Array.IndexOf<int>(ThreadSafeUnityInput.Keyboard.eIvevtwMzfgwWbQZOoqOOILhldrL, i) < 0)
						{
							this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ[i] = false;
						}
					}
					return;
				}
				Array.Clear(this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ, 0, 132);
			}

			// Token: 0x0600025B RID: 603 RVA: 0x00012CD8 File Offset: 0x00010ED8
			private void JyTrtOQaZupTOhMNJRqbQKtMyIjr()
			{
				Array.Clear(this.zEjvwsyPGgITXSNZjpGBfmYKWzVJ, 0, 132);
			}

			// Token: 0x0600025C RID: 604 RVA: 0x00012CEB File Offset: 0x00010EEB
			private void mDXDqhePAJGzTIYxBhxUKrjetTkw()
			{
				this.bUCUgccXbeJWgBjSojrLCiGAsvBc = 0;
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			}

			// Token: 0x0600025D RID: 605 RVA: 0x00011D31 File Offset: 0x0000FF31
			private void RfRySfXaURlRtJIhdeqUoaSahNIjA()
			{
			}

			// Token: 0x0600025E RID: 606 RVA: 0x00012CFB File Offset: 0x00010EFB
			private void jakxLQiwaFLESxyhMKuNgLYBdgMf()
			{
				this.JyTrtOQaZupTOhMNJRqbQKtMyIjr();
			}

			// Token: 0x0600025F RID: 607 RVA: 0x00012D03 File Offset: 0x00010F03
			private void ebtFQcXOgTatJcKjOetYhLaHGRwr()
			{
				Logger.LogWarning("You are trying to use Keyboard without incrementing the monitor count.", true);
			}

			// Token: 0x06000260 RID: 608 RVA: 0x00012D10 File Offset: 0x00010F10
			private void MvJZIqRDSxdpREQTBfWHjXGdoZNSA()
			{
				Logger.LogWarning("You are decrementing the Keyboard monitor count more than you are incrementing it.", true);
			}

			// Token: 0x04000106 RID: 262
			private const int RfajnNvMMoSEWFoqHmimCwnFpkOI = 132;

			// Token: 0x04000107 RID: 263
			public static readonly int keyValueIndex_Escape;

			// Token: 0x04000108 RID: 264
			public static readonly int keyValueIndex_Menu;

			// Token: 0x04000109 RID: 265
			public static readonly int keyValueIndex_F2;

			// Token: 0x0400010A RID: 266
			public static readonly int keyValueIndex_UpArrow;

			// Token: 0x0400010B RID: 267
			public static readonly int keyValueIndex_RightArrow;

			// Token: 0x0400010C RID: 268
			public static readonly int keyValueIndex_DownArrow;

			// Token: 0x0400010D RID: 269
			public static readonly int keyValueIndex_LeftArrow;

			// Token: 0x0400010E RID: 270
			private static readonly int[] eIvevtwMzfgwWbQZOoqOOILhldrL;

			// Token: 0x0400010F RID: 271
			private readonly int hEliaVKgAePHRiOJUTLiBSlkdjEpb;

			// Token: 0x04000110 RID: 272
			private readonly int[] nRACIIEJDrSpzlPGplNQgzpkFWckA;

			// Token: 0x04000111 RID: 273
			private readonly bool[] zEjvwsyPGgITXSNZjpGBfmYKWzVJ;

			// Token: 0x04000112 RID: 274
			private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

			// Token: 0x04000113 RID: 275
			private int bUCUgccXbeJWgBjSojrLCiGAsvBc;

			// Token: 0x04000114 RID: 276
			private readonly bool zmdYUvXZbOhmejnkFGZMhPDevtHsA;

			// Token: 0x04000115 RID: 277
			private bool jKugjzCrbEJCVDJRlyqunXolAfTN;
		}

		// Token: 0x02000040 RID: 64
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
		[CustomObfuscation(rename = false)]
		public sealed class Mouse
		{
			// Token: 0x1700008E RID: 142
			// (get) Token: 0x06000261 RID: 609 RVA: 0x00012D1D File Offset: 0x00010F1D
			public bool monitoring
			{
				get
				{
					return this.bUCUgccXbeJWgBjSojrLCiGAsvBc > 0;
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06000262 RID: 610 RVA: 0x00012D28 File Offset: 0x00010F28
			public Vector3 mousePosition
			{
				get
				{
					return this.luGdwHFMRfaGkDQbDfjfFbzLxeDNB;
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x06000263 RID: 611 RVA: 0x00012D30 File Offset: 0x00010F30
			public bool mousePresent
			{
				get
				{
					return this.mAkKTPtqxRANSFPYILPOncVUEHPbA;
				}
			}

			// Token: 0x06000264 RID: 612 RVA: 0x00012D38 File Offset: 0x00010F38
			public Mouse()
			{
				this.DjYEgoNYKVFcoboLKtuOGTsAeCRX = new bool[7];
				this.kWwYHAKmxwCdWptGgFbXApHKrLGj = new float[4];
				this.mDXDqhePAJGzTIYxBhxUKrjetTkw();
			}

			// Token: 0x06000265 RID: 613 RVA: 0x00012D5E File Offset: 0x00010F5E
			public void PostInitialize()
			{
				this.Update();
			}

			// Token: 0x06000266 RID: 614 RVA: 0x0003AE54 File Offset: 0x00039054
			public void Update()
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					return;
				}
				if (!this.ghWuYMlAgGzitLHNqfieHicgUocy)
				{
					try
					{
						for (int i = 0; i < 7; i++)
						{
							this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[i] = Input.GetButton(Consts.mouseButtonUnityNames[i]);
						}
						for (int j = 0; j < 3; j++)
						{
							this.kWwYHAKmxwCdWptGgFbXApHKrLGj[j] = Input.GetAxisRaw(Consts.mouseAxisUnityNames[j]);
						}
					}
					catch
					{
						Logger.LogError("Unity Input Manager mouse entries are missing. Rewired was not installed properly or was canceled during installation, preventing it from installing the necessary Unity Input Manager entries for mouse input or the input manager entries may have been overwritten by another package installed in your project. Mouse input will not function if native mouse input is disabled or is unavailable on this platform.");
						this.ghWuYMlAgGzitLHNqfieHicgUocy = true;
					}
				}
				this.kWwYHAKmxwCdWptGgFbXApHKrLGj[3] = Input.mouseScrollDelta.x;
				this.luGdwHFMRfaGkDQbDfjfFbzLxeDNB = Input.mousePosition;
				this.mAkKTPtqxRANSFPYILPOncVUEHPbA = Input.mousePresent;
			}

			// Token: 0x06000267 RID: 615 RVA: 0x0003AF08 File Offset: 0x00039108
			public void Monitor(bool state)
			{
				if (state)
				{
					this.bUCUgccXbeJWgBjSojrLCiGAsvBc++;
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 1)
					{
						this.RfRySfXaURlRtJIhdeqUoaSahNIjA();
						return;
					}
				}
				else
				{
					this.bUCUgccXbeJWgBjSojrLCiGAsvBc--;
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc < 0)
					{
						this.bUCUgccXbeJWgBjSojrLCiGAsvBc = 0;
						this.MvJZIqRDSxdpREQTBfWHjXGdoZNSA();
					}
					if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
					{
						this.jakxLQiwaFLESxyhMKuNgLYBdgMf();
					}
				}
			}

			// Token: 0x06000268 RID: 616 RVA: 0x00012D66 File Offset: 0x00010F66
			public bool GetButton(int index)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.eYHagELVtGmIpNoBOjljGATNflLgb();
					return false;
				}
				return index < 7 && this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[index];
			}

			// Token: 0x06000269 RID: 617 RVA: 0x00012D86 File Offset: 0x00010F86
			public float GetAxisRaw(int index)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.eYHagELVtGmIpNoBOjljGATNflLgb();
					return 0f;
				}
				if (index >= 4)
				{
					return 0f;
				}
				return this.kWwYHAKmxwCdWptGgFbXApHKrLGj[index];
			}

			// Token: 0x0600026A RID: 618 RVA: 0x00012DAE File Offset: 0x00010FAE
			public void GetButtonValues(bool[] buttons)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.eYHagELVtGmIpNoBOjljGATNflLgb();
					return;
				}
				if (buttons == null || buttons.Length < 7)
				{
					return;
				}
				Array.Copy(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX, buttons, 7);
			}

			// Token: 0x0600026B RID: 619 RVA: 0x00012DD6 File Offset: 0x00010FD6
			public void GetAxisRawValues(float[] axes)
			{
				if (this.bUCUgccXbeJWgBjSojrLCiGAsvBc == 0)
				{
					this.eYHagELVtGmIpNoBOjljGATNflLgb();
					return;
				}
				if (axes == null || axes.Length < 4)
				{
					return;
				}
				Array.Copy(this.kWwYHAKmxwCdWptGgFbXApHKrLGj, axes, 4);
			}

			// Token: 0x0600026C RID: 620 RVA: 0x00012DFE File Offset: 0x00010FFE
			private void JyTrtOQaZupTOhMNJRqbQKtMyIjr()
			{
				Array.Clear(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX, 0, 7);
				Array.Clear(this.kWwYHAKmxwCdWptGgFbXApHKrLGj, 0, 4);
			}

			// Token: 0x0600026D RID: 621 RVA: 0x00012E1A File Offset: 0x0001101A
			private void mDXDqhePAJGzTIYxBhxUKrjetTkw()
			{
				this.bUCUgccXbeJWgBjSojrLCiGAsvBc = 0;
				this.luGdwHFMRfaGkDQbDfjfFbzLxeDNB = Vector3.zero;
				this.mAkKTPtqxRANSFPYILPOncVUEHPbA = false;
			}

			// Token: 0x0600026E RID: 622 RVA: 0x00011D31 File Offset: 0x0000FF31
			private void RfRySfXaURlRtJIhdeqUoaSahNIjA()
			{
			}

			// Token: 0x0600026F RID: 623 RVA: 0x00012E35 File Offset: 0x00011035
			private void jakxLQiwaFLESxyhMKuNgLYBdgMf()
			{
				this.JyTrtOQaZupTOhMNJRqbQKtMyIjr();
			}

			// Token: 0x06000270 RID: 624 RVA: 0x00012E3D File Offset: 0x0001103D
			private void eYHagELVtGmIpNoBOjljGATNflLgb()
			{
				Logger.LogWarning("You are trying to use Mouse without incrementing the monitor count.", true);
			}

			// Token: 0x06000271 RID: 625 RVA: 0x00012E4A File Offset: 0x0001104A
			private void MvJZIqRDSxdpREQTBfWHjXGdoZNSA()
			{
				Logger.LogWarning("You are decrementing the Mouse monitor count more than you are incrementing it.", true);
			}

			// Token: 0x04000116 RID: 278
			private const int CZuGMGjdgCkhHLWWvWNipdabIysD = 7;

			// Token: 0x04000117 RID: 279
			private const int ENvTtTmoMzBddRuYNWlHewXkIvwh = 4;

			// Token: 0x04000118 RID: 280
			private readonly bool[] DjYEgoNYKVFcoboLKtuOGTsAeCRX;

			// Token: 0x04000119 RID: 281
			private readonly float[] kWwYHAKmxwCdWptGgFbXApHKrLGj;

			// Token: 0x0400011A RID: 282
			private int bUCUgccXbeJWgBjSojrLCiGAsvBc;

			// Token: 0x0400011B RID: 283
			private Vector3 luGdwHFMRfaGkDQbDfjfFbzLxeDNB;

			// Token: 0x0400011C RID: 284
			private bool mAkKTPtqxRANSFPYILPOncVUEHPbA;

			// Token: 0x0400011D RID: 285
			private bool ghWuYMlAgGzitLHNqfieHicgUocy;
		}
	}
}

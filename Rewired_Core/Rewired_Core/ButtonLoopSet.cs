using System;
using Rewired.Config;
using Rewired.Utils;

namespace Rewired
{
	// Token: 0x02000034 RID: 52
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	internal class ButtonLoopSet : UpdateLoopDataSet<ButtonLoopSet.ButtonData>
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0003A2B4 File Offset: 0x000384B4
		public ButtonLoopSet(UpdateLoopSetting A_1, int A_2)
			: base(A_1)
		{
			this.buttonCount = A_2;
			for (int i = 0; i < base.Count; i++)
			{
				base[i] = new ButtonLoopSet.ButtonData(A_2, base.GetUpdateLoopType(i));
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0003A2F4 File Offset: 0x000384F4
		public void SetValue(int index, bool value, double timestamp)
		{
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				base[i].SetValue(index, value);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0003A324 File Offset: 0x00038524
		public void Clear()
		{
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				base[i].Clear();
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0003A350 File Offset: 0x00038550
		public void Import(ButtonLoopSet set)
		{
			if (set == null)
			{
				throw new ArgumentNullException("set");
			}
			if (set.buttonCount != this.buttonCount)
			{
				throw new Exception("Cannot import from a set with a different button count.");
			}
			for (int i = 0; i < base.Count; i++)
			{
				base[i].Import(set[i]);
			}
		}

		// Token: 0x040000E2 RID: 226
		public readonly int buttonCount;

		// Token: 0x02000035 RID: 53
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
		public class ButtonData
		{
			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001F6 RID: 502 RVA: 0x000128B4 File Offset: 0x00010AB4
			public bool[] effectiveValue
			{
				get
				{
					if (this.updateLoop == UpdateLoopType.FixedUpdate)
					{
						this.xqCegKejijxrjGtuTnhZhawHEkof();
					}
					return this.SioigfcbKOsJaBOigUtaWdtjoTXV;
				}
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x0003A3A8 File Offset: 0x000385A8
			public ButtonData(int A_1, UpdateLoopType A_2)
			{
				this.updateLoop = A_2;
				this.values = new bool[A_1];
				this.VtMvQToIOuxBFymhGAozkkWcbrul = new bool[A_1];
				this.wasTrueThisFrame = new bool[A_1];
				this.eKjbBkAtvQmQhOZgtogXHHaNZeNY = new bool[A_1];
				this.SioigfcbKOsJaBOigUtaWdtjoTXV = new bool[A_1];
				this.VLFjmInYjGQksODXlDLeISTYWPleA = ReInput.timeScalePauseChangedCount;
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0003A40C File Offset: 0x0003860C
			public void SetValue(int index, bool value)
			{
				if (this.updateLoop == UpdateLoopType.FixedUpdate)
				{
					this.xqCegKejijxrjGtuTnhZhawHEkof();
				}
				this.values[index] = value;
				if (value)
				{
					this.wasTrueThisFrame[index] = true;
					if (!this.VtMvQToIOuxBFymhGAozkkWcbrul[index])
					{
						this.eKjbBkAtvQmQhOZgtogXHHaNZeNY[index] = true;
					}
				}
				this.SioigfcbKOsJaBOigUtaWdtjoTXV[index] = value | this.eKjbBkAtvQmQhOZgtogXHHaNZeNY[index];
				this.VtMvQToIOuxBFymhGAozkkWcbrul[index] = value;
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x0003A46C File Offset: 0x0003866C
			public void ClearWasTrueThisFrame()
			{
				for (int i = 0; i < this.values.Length; i++)
				{
					this.wasTrueThisFrame[i] = false;
					this.eKjbBkAtvQmQhOZgtogXHHaNZeNY[i] = false;
					this.SioigfcbKOsJaBOigUtaWdtjoTXV[i] = this.values[i];
				}
			}

			// Token: 0x060001FA RID: 506 RVA: 0x0003A4B0 File Offset: 0x000386B0
			public void Clear()
			{
				Array.Clear(this.values, 0, this.values.Length);
				Array.Clear(this.VtMvQToIOuxBFymhGAozkkWcbrul, 0, this.values.Length);
				Array.Clear(this.wasTrueThisFrame, 0, this.wasTrueThisFrame.Length);
				Array.Clear(this.eKjbBkAtvQmQhOZgtogXHHaNZeNY, 0, this.eKjbBkAtvQmQhOZgtogXHHaNZeNY.Length);
				Array.Clear(this.SioigfcbKOsJaBOigUtaWdtjoTXV, 0, this.SioigfcbKOsJaBOigUtaWdtjoTXV.Length);
				this.VLFjmInYjGQksODXlDLeISTYWPleA = ReInput.timeScalePauseChangedCount;
			}

			// Token: 0x060001FB RID: 507 RVA: 0x0003A52C File Offset: 0x0003872C
			public void Import(ButtonLoopSet.ButtonData source)
			{
				if (source == null)
				{
					return;
				}
				int num = MathTools.Min(this.values.Length, source.values.Length);
				for (int i = 0; i < num; i++)
				{
					this.values[i] = source.values[i];
					this.VtMvQToIOuxBFymhGAozkkWcbrul[i] = source.VtMvQToIOuxBFymhGAozkkWcbrul[i];
					this.wasTrueThisFrame[i] = source.wasTrueThisFrame[i];
					this.eKjbBkAtvQmQhOZgtogXHHaNZeNY[i] = source.eKjbBkAtvQmQhOZgtogXHHaNZeNY[i];
					this.SioigfcbKOsJaBOigUtaWdtjoTXV[i] = source.SioigfcbKOsJaBOigUtaWdtjoTXV[i];
					this.VLFjmInYjGQksODXlDLeISTYWPleA = source.VLFjmInYjGQksODXlDLeISTYWPleA;
				}
			}

			// Token: 0x060001FC RID: 508 RVA: 0x000128CB File Offset: 0x00010ACB
			private void xqCegKejijxrjGtuTnhZhawHEkof()
			{
				if (ReInput.timeScalePauseChangedCount != this.VLFjmInYjGQksODXlDLeISTYWPleA)
				{
					this.ClearWasTrueThisFrame();
					this.VLFjmInYjGQksODXlDLeISTYWPleA = ReInput.timeScalePauseChangedCount;
				}
			}

			// Token: 0x040000E3 RID: 227
			public readonly UpdateLoopType updateLoop;

			// Token: 0x040000E4 RID: 228
			public readonly bool[] values;

			// Token: 0x040000E5 RID: 229
			public readonly bool[] wasTrueThisFrame;

			// Token: 0x040000E6 RID: 230
			private bool[] SioigfcbKOsJaBOigUtaWdtjoTXV;

			// Token: 0x040000E7 RID: 231
			private int VLFjmInYjGQksODXlDLeISTYWPleA;

			// Token: 0x040000E8 RID: 232
			private readonly bool[] eKjbBkAtvQmQhOZgtogXHHaNZeNY;

			// Token: 0x040000E9 RID: 233
			private readonly bool[] VtMvQToIOuxBFymhGAozkkWcbrul;
		}
	}
}

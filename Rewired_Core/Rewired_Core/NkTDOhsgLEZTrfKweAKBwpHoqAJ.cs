using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Config;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

// Token: 0x020000E2 RID: 226
internal class NkTDOhsgLEZTrfKweAKBwpHoqAJ
{
	// Token: 0x06000751 RID: 1873 RVA: 0x00047CD8 File Offset: 0x00045ED8
	public NkTDOhsgLEZTrfKweAKBwpHoqAJ(UpdateLoopSetting A_1, Keyboard A_2)
	{
		this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA = A_2;
		this.YUCfAreIdquXoBcCphMdKoWBeFuSA = new NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm[3];
		int num = 0;
		using (TempListPool.TList<UpdateLoopType> tlist = TempListPool.GetTList<UpdateLoopType>(3))
		{
			List<UpdateLoopType> list = tlist.list;
			EnumConverter.ToUpdateLoopTypes(A_1, list);
			for (int i = 0; i < list.Count; i++)
			{
				NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm fFmOCfdSUTtitenUmKaHdrnqCBKm = new NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm(A_2);
				this.YUCfAreIdquXoBcCphMdKoWBeFuSA[(int)list[i]] = fFmOCfdSUTtitenUmKaHdrnqCBKm;
				num++;
				if (num == 1)
				{
					this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = fFmOCfdSUTtitenUmKaHdrnqCBKm;
				}
			}
		}
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x00017233 File Offset: 0x00015433
	public void mCOoPmlqmXBcfzoXPbliQNisdEYfA(UpdateLoopType A_1)
	{
		if (this.HIKEzoEdGpNEQfkipkxcWkjdmhcN != A_1)
		{
			this.HIKEzoEdGpNEQfkipkxcWkjdmhcN = A_1;
			this.VRdhmsDTgHDxxhMhuNwmSoLJNySB = this.YUCfAreIdquXoBcCphMdKoWBeFuSA[(int)A_1];
		}
		this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.mCOoPmlqmXBcfzoXPbliQNisdEYfA();
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00047D70 File Offset: 0x00045F70
	public void YGUBJJJwfGyTAfXmgJucAtMlEjQCb(KeyboardMap A_1)
	{
		if (A_1 == null)
		{
			return;
		}
		AList<ActionElementMap> alist = A_1.lTilxJeikQpexWaOkiMyZsCwvQsv;
		int count = alist._count;
		for (int i = 0; i < count; i++)
		{
			ActionElementMap actionElementMap = alist._items[i];
			if (actionElementMap.hasModifiers)
			{
				this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.nbQDbeFPbOcnOqeOoijVhKKzlpVc(actionElementMap);
			}
		}
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x0001725E File Offset: 0x0001545E
	public bool tvJGSAtWiWgKfKMEfvUQHWQFjZCX(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
	{
		return this.VRdhmsDTgHDxxhMhuNwmSoLJNySB.tvJGSAtWiWgKfKMEfvUQHWQFjZCX(A_1, A_2);
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x00047DB8 File Offset: 0x00045FB8
	public void OZVDaFRsVlRllGdttvUMFdoyvTvs()
	{
		for (int i = 0; i < this.YUCfAreIdquXoBcCphMdKoWBeFuSA.Length; i++)
		{
			if (this.YUCfAreIdquXoBcCphMdKoWBeFuSA[i] != null)
			{
				this.YUCfAreIdquXoBcCphMdKoWBeFuSA[i].XAirnyQMgVEOfKycQSuOAyFtPbzG();
			}
		}
	}

	// Token: 0x04000602 RID: 1538
	private readonly NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm[] YUCfAreIdquXoBcCphMdKoWBeFuSA;

	// Token: 0x04000603 RID: 1539
	private UpdateLoopType HIKEzoEdGpNEQfkipkxcWkjdmhcN;

	// Token: 0x04000604 RID: 1540
	private readonly Keyboard TaGVvMqBzHDfauNfVaJTKAOQpSBmA;

	// Token: 0x04000605 RID: 1541
	private NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm VRdhmsDTgHDxxhMhuNwmSoLJNySB;

	// Token: 0x020000E3 RID: 227
	public class fFmOCfdSUTtitenUmKaHdrnqCBKm
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x0001726D File Offset: 0x0001546D
		public fFmOCfdSUTtitenUmKaHdrnqCBKm(Keyboard A_1)
		{
			this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA = A_1;
			this.PuiCQMkjFlJFGDbnlRMVIGolmpAsA = ModifierKeyFlags.None;
			this.IBWzEizMJNbCWbEdUCBRAeHoVsWP = new ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA>(132, false, 132);
			this.JaBvdUvMUJcTVevbrtKNDckHAepZ = new ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA>(5, false, 5);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00047DF0 File Offset: 0x00045FF0
		public void mCOoPmlqmXBcfzoXPbliQNisdEYfA()
		{
			this.PuiCQMkjFlJFGDbnlRMVIGolmpAsA = ModifierKeyFlags.None;
			this.IBWzEizMJNbCWbEdUCBRAeHoVsWP.Clear();
			for (int i = this.JaBvdUvMUJcTVevbrtKNDckHAepZ.Length - 1; i >= 0; i--)
			{
				NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA kCWqQLxjnGEvVheSRFiOTzFerXlAA = this.JaBvdUvMUJcTVevbrtKNDckHAepZ[i];
				if (!this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.EeFvLuWgNoofNKcslzpicKYsYkcq(kCWqQLxjnGEvVheSRFiOTzFerXlAA.dLGgGxcLhslIfjmiEcDLMsnsjVIOb))
				{
					this.JaBvdUvMUJcTVevbrtKNDckHAepZ.RemoveAt(i);
				}
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00047E54 File Offset: 0x00046054
		public void nbQDbeFPbOcnOqeOoijVhKKzlpVc(ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.PuiCQMkjFlJFGDbnlRMVIGolmpAsA |= A_1.modifierKeyFlags;
			this.IBWzEizMJNbCWbEdUCBRAeHoVsWP.injector.NZcHunOZCJickppIGyDyvVCUUohB(A_1._keyboardKeyCode, A_1.modifierKeyFlags);
			this.IBWzEizMJNbCWbEdUCBRAeHoVsWP.Inject();
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00047EA0 File Offset: 0x000460A0
		public bool tvJGSAtWiWgKfKMEfvUQHWQFjZCX(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
		{
			if (this.PuiCQMkjFlJFGDbnlRMVIGolmpAsA == ModifierKeyFlags.None && A_2 == ModifierKeyFlags.None)
			{
				return false;
			}
			int num = Keyboard.OJxARjahDxeYuBofillbftosddPnA(A_2);
			if (this.tvJGSAtWiWgKfKMEfvUQHWQFjZCX(this.IBWzEizMJNbCWbEdUCBRAeHoVsWP, A_1, A_2, num, NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.lxwKMRTIllImsIgyyFREBxsXhHzh.Map))
			{
				return true;
			}
			if (this.tvJGSAtWiWgKfKMEfvUQHWQFjZCX(this.JaBvdUvMUJcTVevbrtKNDckHAepZ, A_1, A_2, num, NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.lxwKMRTIllImsIgyyFREBxsXhHzh.ActiveSet))
			{
				return true;
			}
			if (A_2 != ModifierKeyFlags.None)
			{
				this.JaBvdUvMUJcTVevbrtKNDckHAepZ.injector.NZcHunOZCJickppIGyDyvVCUUohB(A_1, A_2);
				this.JaBvdUvMUJcTVevbrtKNDckHAepZ.InjectIfUnique();
			}
			return false;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00047F0C File Offset: 0x0004610C
		private bool tvJGSAtWiWgKfKMEfvUQHWQFjZCX(ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA> A_1, KeyboardKeyCode A_2, ModifierKeyFlags A_3, int A_4, NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.lxwKMRTIllImsIgyyFREBxsXhHzh A_5)
		{
			bool flag = Keyboard.kdrEjNdHAagwLXOyLgONjvbJxirf(A_2);
			int length = A_1.Length;
			for (int i = 0; i < length; i++)
			{
				NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA kCWqQLxjnGEvVheSRFiOTzFerXlAA = A_1[i];
				bool flag2 = kCWqQLxjnGEvVheSRFiOTzFerXlAA.dLGgGxcLhslIfjmiEcDLMsnsjVIOb == A_2;
				if ((!flag2 || kCWqQLxjnGEvVheSRFiOTzFerXlAA.yggDRxXEhwbepHFAujHgAUGgPOVLA != A_3) && (flag2 || Keyboard.ModifierKeyFlagsContain(kCWqQLxjnGEvVheSRFiOTzFerXlAA.yggDRxXEhwbepHFAujHgAUGgPOVLA, (KeyCode)A_2) || MathTools.tLsvUiCnetkDIziDDxcJHBztaqdh((int)kCWqQLxjnGEvVheSRFiOTzFerXlAA.yggDRxXEhwbepHFAujHgAUGgPOVLA, (int)A_3)) && (flag || kCWqQLxjnGEvVheSRFiOTzFerXlAA.dLGgGxcLhslIfjmiEcDLMsnsjVIOb == A_2) && Keyboard.OJxARjahDxeYuBofillbftosddPnA(kCWqQLxjnGEvVheSRFiOTzFerXlAA.yggDRxXEhwbepHFAujHgAUGgPOVLA) > A_4)
				{
					if (A_5 != NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.lxwKMRTIllImsIgyyFREBxsXhHzh.Map)
					{
						return true;
					}
					if (this.TaGVvMqBzHDfauNfVaJTKAOQpSBmA.kgfYlqQHkOqgWYnFFpXBQKTQqZNA(kCWqQLxjnGEvVheSRFiOTzFerXlAA.dLGgGxcLhslIfjmiEcDLMsnsjVIOb, kCWqQLxjnGEvVheSRFiOTzFerXlAA.yggDRxXEhwbepHFAujHgAUGgPOVLA))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000172A7 File Offset: 0x000154A7
		public void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.PuiCQMkjFlJFGDbnlRMVIGolmpAsA = ModifierKeyFlags.None;
			this.IBWzEizMJNbCWbEdUCBRAeHoVsWP.Clear();
			this.JaBvdUvMUJcTVevbrtKNDckHAepZ.Clear();
		}

		// Token: 0x04000606 RID: 1542
		private ModifierKeyFlags PuiCQMkjFlJFGDbnlRMVIGolmpAsA;

		// Token: 0x04000607 RID: 1543
		private ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA> IBWzEizMJNbCWbEdUCBRAeHoVsWP;

		// Token: 0x04000608 RID: 1544
		private ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA> JaBvdUvMUJcTVevbrtKNDckHAepZ;

		// Token: 0x04000609 RID: 1545
		private Keyboard TaGVvMqBzHDfauNfVaJTKAOQpSBmA;

		// Token: 0x020000E4 RID: 228
		private class kCWqQLxjnGEvVheSRFiOTzFerXlAA : ExpandableArray_DataContainer<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA>.hndpJSWuaNqqZJFxIPCaRplWdAiEA, IComparable<NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA>
		{
			// Token: 0x0600075C RID: 1884 RVA: 0x000172C6 File Offset: 0x000154C6
			public void NZcHunOZCJickppIGyDyvVCUUohB(KeyboardKeyCode A_1, ModifierKeyFlags A_2)
			{
				this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb = A_1;
				this.yggDRxXEhwbepHFAujHgAUGgPOVLA = A_2;
			}

			// Token: 0x0600075D RID: 1885 RVA: 0x000172D6 File Offset: 0x000154D6
			public void Set(NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA A_1)
			{
				this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb = A_1.dLGgGxcLhslIfjmiEcDLMsnsjVIOb;
				this.yggDRxXEhwbepHFAujHgAUGgPOVLA = A_1.yggDRxXEhwbepHFAujHgAUGgPOVLA;
			}

			// Token: 0x0600075E RID: 1886 RVA: 0x000172F0 File Offset: 0x000154F0
			public bool Equals(NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA A_1)
			{
				return this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb == A_1.dLGgGxcLhslIfjmiEcDLMsnsjVIOb && this.yggDRxXEhwbepHFAujHgAUGgPOVLA == A_1.yggDRxXEhwbepHFAujHgAUGgPOVLA;
			}

			// Token: 0x0600075F RID: 1887 RVA: 0x00017311 File Offset: 0x00015511
			public void Clear()
			{
				this.dLGgGxcLhslIfjmiEcDLMsnsjVIOb = KeyboardKeyCode.None;
				this.yggDRxXEhwbepHFAujHgAUGgPOVLA = ModifierKeyFlags.None;
			}

			// Token: 0x06000760 RID: 1888 RVA: 0x00012B63 File Offset: 0x00010D63
			public int CompareTo(NkTDOhsgLEZTrfKweAKBwpHoqAJ.fFmOCfdSUTtitenUmKaHdrnqCBKm.kCWqQLxjnGEvVheSRFiOTzFerXlAA other)
			{
				return 0;
			}

			// Token: 0x0400060A RID: 1546
			public KeyboardKeyCode dLGgGxcLhslIfjmiEcDLMsnsjVIOb;

			// Token: 0x0400060B RID: 1547
			public ModifierKeyFlags yggDRxXEhwbepHFAujHgAUGgPOVLA;
		}

		// Token: 0x020000E5 RID: 229
		private enum lxwKMRTIllImsIgyyFREBxsXhHzh
		{
			// Token: 0x0400060D RID: 1549
			Map,
			// Token: 0x0400060E RID: 1550
			ActiveSet
		}
	}
}

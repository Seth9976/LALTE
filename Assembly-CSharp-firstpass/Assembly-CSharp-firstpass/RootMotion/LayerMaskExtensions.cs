using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x0200019C RID: 412
	public static class LayerMaskExtensions
	{
		// Token: 0x06000B0B RID: 2827 RVA: 0x0000CE06 File Offset: 0x0000B006
		public static bool Contains(LayerMask mask, int layer)
		{
			return mask == (mask | (1 << layer));
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0000CE1D File Offset: 0x0000B01D
		public static LayerMask Create(params string[] layerNames)
		{
			return LayerMaskExtensions.NamesToMask(layerNames);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0000CE25 File Offset: 0x0000B025
		public static LayerMask Create(params int[] layerNumbers)
		{
			return LayerMaskExtensions.LayerNumbersToMask(layerNumbers);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0000CE30 File Offset: 0x0000B030
		public static LayerMask NamesToMask(params string[] layerNames)
		{
			LayerMask layerMask = 0;
			foreach (string text in layerNames)
			{
				layerMask |= 1 << LayerMask.NameToLayer(text);
			}
			return layerMask;
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0000CE74 File Offset: 0x0000B074
		public static LayerMask LayerNumbersToMask(params int[] layerNumbers)
		{
			LayerMask layerMask = 0;
			foreach (int num in layerNumbers)
			{
				layerMask |= 1 << num;
			}
			return layerMask;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		public static LayerMask Inverse(this LayerMask original)
		{
			return ~original;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0000CEBE File Offset: 0x0000B0BE
		public static LayerMask AddToMask(this LayerMask original, params string[] layerNames)
		{
			return original | LayerMaskExtensions.NamesToMask(layerNames);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0000CED7 File Offset: 0x0000B0D7
		public static LayerMask RemoveFromMask(this LayerMask original, params string[] layerNames)
		{
			return ~(~original | LayerMaskExtensions.NamesToMask(layerNames));
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public static string[] MaskToNames(this LayerMask original)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < 32; i++)
			{
				int num = 1 << i;
				if ((original & num) == num)
				{
					string text = LayerMask.LayerToName(i);
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0000CF4C File Offset: 0x0000B14C
		public static int[] MaskToNumbers(this LayerMask original)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < 32; i++)
			{
				int num = 1 << i;
				if ((original & num) == num)
				{
					list.Add(i);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0000CF8B File Offset: 0x0000B18B
		public static string MaskToString(this LayerMask original)
		{
			return original.MaskToString(", ");
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0000CF98 File Offset: 0x0000B198
		public static string MaskToString(this LayerMask original, string delimiter)
		{
			return string.Join(delimiter, original.MaskToNames());
		}
	}
}

using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x020000B5 RID: 181
	public static class ListExtensions
	{
		// Token: 0x060007EB RID: 2027 RVA: 0x00034DFC File Offset: 0x00032FFC
		public static T[] ToArrayFromPool<T>(this List<T> list)
		{
			T[] array = ArrayPool<T>.ClaimWithExactLength(list.Count);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = list[i];
			}
			return array;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00034E32 File Offset: 0x00033032
		public static void ClearFast<T>(this List<T> list)
		{
			if (list.Count * 2 < list.Capacity)
			{
				list.RemoveRange(0, list.Count);
				return;
			}
			list.Clear();
		}
	}
}

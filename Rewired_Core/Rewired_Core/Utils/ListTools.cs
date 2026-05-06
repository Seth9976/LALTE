using System;
using System.Collections.Generic;

namespace Rewired.Utils
{
	// Token: 0x0200045C RID: 1116
	public static class ListTools
	{
		// Token: 0x06002C36 RID: 11318 RVA: 0x000ABA28 File Offset: 0x000A9C28
		public static bool OffsetAtIndex<T>(IList<T> list, int index, bool offsetDown, bool offsetNow = true)
		{
			if (list == null)
			{
				return false;
			}
			int count = list.Count;
			if (index < 0 || index >= count)
			{
				return false;
			}
			if (index == count - 1 && offsetDown)
			{
				return false;
			}
			if (index == 0 && !offsetDown)
			{
				return false;
			}
			if (!offsetNow)
			{
				return true;
			}
			T t = list[index];
			list.RemoveAt(index);
			int num = (offsetDown ? 1 : (-1));
			if (offsetDown && index + num >= count)
			{
				list.Add(t);
				return true;
			}
			list.Insert(index + num, t);
			return true;
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000ABA98 File Offset: 0x000A9C98
		public static List<T> ShallowCopy<T>(List<T> list)
		{
			if (list == null)
			{
				return null;
			}
			int count = list.Count;
			List<T> list2 = new List<T>(count);
			for (int i = 0; i < count; i++)
			{
				list2.Add(list[i]);
			}
			return list2;
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x00030070 File Offset: 0x0002E270
		public static bool CopyTo<T>(IList<T> fromList, IList<T> toList)
		{
			return ListTools.CopyTo<T>(fromList, toList, 0, -1);
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x0003007B File Offset: 0x0002E27B
		public static bool CopyTo<T>(IList<T> fromList, IList<T> toList, int fromListStartIndex)
		{
			return ListTools.CopyTo<T>(fromList, toList, fromListStartIndex, -1);
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000ABAD4 File Offset: 0x000A9CD4
		public static bool CopyTo<T>(IList<T> fromList, IList<T> toList, int fromListStartIndex, int count)
		{
			if (fromList == null || toList == null)
			{
				return false;
			}
			int count2 = fromList.Count;
			if (fromListStartIndex < 0)
			{
				fromListStartIndex = 0;
			}
			if (fromListStartIndex >= count2)
			{
				return false;
			}
			if (count <= 0)
			{
				count = count2 - fromListStartIndex;
			}
			for (int i = fromListStartIndex; i < count; i++)
			{
				toList.Add(fromList[i]);
			}
			return true;
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000ABB20 File Offset: 0x000A9D20
		public static T[] ToArray<T>(IList<T> list)
		{
			if (list == null)
			{
				return null;
			}
			int count = list.Count;
			T[] array = new T[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = list[i];
			}
			return array;
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000ABB5C File Offset: 0x000A9D5C
		public static List<T> Combine<T>(IList<T> list1, IList<T> list2)
		{
			int num = ((list1 != null) ? list1.Count : 0);
			int num2 = ((list2 != null) ? list2.Count : 0);
			List<T> list3 = new List<T>(num + num2);
			for (int i = 0; i < num; i++)
			{
				list3.Add(list1[i]);
			}
			for (int j = 0; j < num2; j++)
			{
				list3.Add(list2[j]);
			}
			return list3;
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x000ABBC4 File Offset: 0x000A9DC4
		public static bool IsNullOrEmpty<T>(IList<T> list)
		{
			if (list == null)
			{
				return true;
			}
			int count = list.Count;
			if (count == 0)
			{
				return true;
			}
			if (!typeof(T).IsClass)
			{
				return false;
			}
			for (int i = 0; i < count; i++)
			{
				if (list[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000ABC14 File Offset: 0x000A9E14
		public static List<object> ConvertToObjeclist<T>(IList<T> list)
		{
			List<object> list2 = new List<object>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(list[i]);
			}
			return list2;
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000ABC54 File Offset: 0x000A9E54
		public static void Concat<T>(IList<T> list1, IList<T> list2)
		{
			if (list1 == null || list2 == null)
			{
				return;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				list1.Add(list2[i]);
			}
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x00030086 File Offset: 0x0002E286
		public static bool AddIfUnique<T>(IList<T> list, T item)
		{
			if (list == null)
			{
				return false;
			}
			if (list.Contains(item))
			{
				return false;
			}
			list.Add(item);
			return true;
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000ABC88 File Offset: 0x000A9E88
		public static int Count<T>(IList<T> list, Predicate<T> predicate)
		{
			if (list == null)
			{
				return 0;
			}
			int count = list.Count;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				if (predicate.Invoke(list[i]))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000300A0 File Offset: 0x0002E2A0
		public static void TryClear<T>(IList<T> list)
		{
			if (list == null)
			{
				return;
			}
			list.Clear();
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000300AC File Offset: 0x0002E2AC
		private static bool MHmQSONmtpZVgpJGmpZTNxrjuQGx<\u0001>(IList<\u0001> A_0, \u0001 A_1)
		{
			if (A_0 == null)
			{
				return false;
			}
			A_0.Add(A_1);
			return true;
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000300BB File Offset: 0x0002E2BB
		public static int AddAndCreateList<T>(ref IList<T> list, T item)
		{
			if (list == null)
			{
				list = new List<T>();
			}
			list.Add(item);
			return list.Count - 1;
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000ABCC4 File Offset: 0x000A9EC4
		public static T Find<T>(IList<T> list, Predicate<T> predicate)
		{
			if (list == null || predicate == null)
			{
				return default(T);
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				if (predicate.Invoke(list[i]))
				{
					return list[i];
				}
			}
			return default(T);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000ABD14 File Offset: 0x000A9F14
		public static int FindIndex<T>(IList<T> list, Predicate<T> predicate)
		{
			if (list == null || predicate == null)
			{
				return -1;
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				if (predicate.Invoke(list[i]))
				{
					return i;
				}
			}
			return -1;
		}
	}
}

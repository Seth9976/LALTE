using System;
using System.Collections.Generic;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x02000456 RID: 1110
	public static class ArrayTools
	{
		// Token: 0x06002BC9 RID: 11209 RVA: 0x000A9CE8 File Offset: 0x000A7EE8
		public static int[] ConvertToIntArray(Array array)
		{
			if (array == null || array.Length == 0)
			{
				return null;
			}
			int[] array2 = new int[array.Length];
			int num = 0;
			foreach (object obj in array)
			{
				array2[num++] = Convert.ToInt32(obj);
			}
			return array2;
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000A9D60 File Offset: 0x000A7F60
		public static T[] DeepClone<T>(T[] array) where T : class, IDeepCloneable
		{
			if (array == null)
			{
				return null;
			}
			T[] array2 = new T[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					array2[i] = array[i].DeepClone() as T;
				}
			}
			return array2;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x000A9DBC File Offset: 0x000A7FBC
		public static T[] ShallowCopy<T>(T[] array)
		{
			if (array == null)
			{
				return null;
			}
			T[] array2 = new T[array.Length];
			Array.Copy(array, array2, array.Length);
			return array2;
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
		public static void ShallowCopy<T>(T[] sourceArray, T[] targetArray)
		{
			if (sourceArray == null)
			{
				return;
			}
			if (targetArray == null)
			{
				return;
			}
			int num = Math.Min(sourceArray.Length, targetArray.Length);
			Array.Copy(sourceArray, targetArray, num);
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
		public static void ShallowCopy(int[] sourceArray, int[] targetArray)
		{
			if (sourceArray == null)
			{
				return;
			}
			if (targetArray == null)
			{
				return;
			}
			int num = Math.Min(sourceArray.Length, targetArray.Length);
			Array.Copy(sourceArray, targetArray, num);
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
		public static void ShallowCopy(float[] sourceArray, float[] targetArray)
		{
			if (sourceArray == null)
			{
				return;
			}
			if (targetArray == null)
			{
				return;
			}
			int num = Math.Min(sourceArray.Length, targetArray.Length);
			Array.Copy(sourceArray, targetArray, num);
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000A9DE4 File Offset: 0x000A7FE4
		public static void ShallowCopy(bool[] sourceArray, bool[] targetArray)
		{
			if (sourceArray == null)
			{
				return;
			}
			if (targetArray == null)
			{
				return;
			}
			int num = Math.Min(sourceArray.Length, targetArray.Length);
			Array.Copy(sourceArray, targetArray, num);
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000A9E10 File Offset: 0x000A8010
		public static byte[] CopyRange(byte[] inArray, int startPos, int length)
		{
			if (inArray == null || length < 1 || startPos < 0)
			{
				return null;
			}
			byte[] array = new byte[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = inArray[startPos + i];
			}
			return array;
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000A9E48 File Offset: 0x000A8048
		public static int[] CopyRange(int[] inArray, int startPos, int length)
		{
			if (inArray == null || length < 1 || startPos < 0)
			{
				return null;
			}
			int[] array = new int[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = inArray[startPos + i];
			}
			return array;
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000A9E80 File Offset: 0x000A8080
		public static float[] CopyRange(float[] inArray, int startPos, int length)
		{
			if (inArray == null || length < 1 || startPos < 0)
			{
				return null;
			}
			float[] array = new float[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = inArray[startPos + i];
			}
			return array;
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000A9EB8 File Offset: 0x000A80B8
		public static string[] CopyRange(string[] inArray, int startPos, int length)
		{
			if (inArray == null || length < 1 || startPos < 0)
			{
				return null;
			}
			string[] array = new string[length];
			for (int i = 0; i < length; i++)
			{
				array[i] = inArray[startPos + i];
			}
			return array;
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000A9EF0 File Offset: 0x000A80F0
		public static byte[] Combine(byte[] inArray1, byte[] inArray2)
		{
			byte[] array = null;
			int num;
			if (inArray1 == null)
			{
				num = 0;
			}
			else
			{
				num = inArray1.Length;
			}
			int num2;
			if (inArray2 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = inArray2.Length;
			}
			if (num == 0 && num2 == 0)
			{
				return array;
			}
			array = new byte[num + num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				array[num3] = inArray1[i];
				num3++;
			}
			for (int j = 0; j < num2; j++)
			{
				array[num3] = inArray2[j];
				num3++;
			}
			return array;
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000A9F60 File Offset: 0x000A8160
		public static int[] Combine(int[] inArray1, int[] inArray2)
		{
			int[] array = null;
			int num;
			if (inArray1 == null)
			{
				num = 0;
			}
			else
			{
				num = inArray1.Length;
			}
			int num2;
			if (inArray2 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = inArray2.Length;
			}
			if (num == 0 && num2 == 0)
			{
				return array;
			}
			array = new int[num + num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				array[num3] = inArray1[i];
				num3++;
			}
			for (int j = 0; j < num2; j++)
			{
				array[num3] = inArray2[j];
				num3++;
			}
			return array;
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000A9FD0 File Offset: 0x000A81D0
		public static float[] Combine(float[] inArray1, float[] inArray2)
		{
			float[] array = null;
			int num;
			if (inArray1 == null)
			{
				num = 0;
			}
			else
			{
				num = inArray1.Length;
			}
			int num2;
			if (inArray2 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = inArray2.Length;
			}
			if (num == 0 && num2 == 0)
			{
				return array;
			}
			array = new float[num + num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				array[num3] = inArray1[i];
				num3++;
			}
			for (int j = 0; j < num2; j++)
			{
				array[num3] = inArray2[j];
				num3++;
			}
			return array;
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000AA040 File Offset: 0x000A8240
		public static string[] Combine(string[] inArray1, string[] inArray2)
		{
			string[] array = null;
			int num;
			if (inArray1 == null)
			{
				num = 0;
			}
			else
			{
				num = inArray1.Length;
			}
			int num2;
			if (inArray2 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = inArray2.Length;
			}
			if (num == 0 && num2 == 0)
			{
				return array;
			}
			array = new string[num + num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				array[num3] = inArray1[i];
				num3++;
			}
			for (int j = 0; j < num2; j++)
			{
				array[num3] = inArray2[j];
				num3++;
			}
			return array;
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000AA0B0 File Offset: 0x000A82B0
		public static T[] ParseArray<T>(string line)
		{
			line = line.Replace("{", "");
			line = line.Replace("}", "");
			string[] array = line.Split(new char[] { ',' });
			int num = array.Length;
			T[] array2 = new T[num];
			if (num == 1)
			{
				string text = array[0].Trim().ToLower();
				if (text == "" || text == "null")
				{
					return null;
				}
			}
			for (int i = 0; i < num; i++)
			{
				string text2 = array[i].Trim();
				array2[i] = (T)((object)Convert.ChangeType(text2, typeof(T)));
			}
			return array2;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000AA168 File Offset: 0x000A8368
		public static T[] SortAscending<T>(T[] array, out int[] sortedIndices) where T : IComparable<T>
		{
			if (array == null)
			{
				sortedIndices = null;
				return null;
			}
			int num = array.Length;
			if (num == 0)
			{
				sortedIndices = new int[0];
				return array;
			}
			if (num == 1)
			{
				sortedIndices = new int[1];
				return array;
			}
			T[] array2 = new T[num];
			sortedIndices = new int[num];
			bool[] array3 = new bool[num];
			for (int i = 0; i < num; i++)
			{
				T t = default(T);
				int num2 = -1;
				for (int j = 0; j < num; j++)
				{
					if (!array3[j])
					{
						T t2 = array[j];
						if (num2 == -1 || t2.CompareTo(t) < 0)
						{
							t = t2;
							num2 = j;
						}
					}
				}
				array2[i] = t;
				sortedIndices[i] = num2;
				array3[num2] = true;
			}
			return array2;
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000AA168 File Offset: 0x000A8368
		public static T[] SortDescending<T>(T[] array, out int[] sortedIndices, bool ascending = true) where T : IComparable<T>
		{
			if (array == null)
			{
				sortedIndices = null;
				return null;
			}
			int num = array.Length;
			if (num == 0)
			{
				sortedIndices = new int[0];
				return array;
			}
			if (num == 1)
			{
				sortedIndices = new int[1];
				return array;
			}
			T[] array2 = new T[num];
			sortedIndices = new int[num];
			bool[] array3 = new bool[num];
			for (int i = 0; i < num; i++)
			{
				T t = default(T);
				int num2 = -1;
				for (int j = 0; j < num; j++)
				{
					if (!array3[j])
					{
						T t2 = array[j];
						if (num2 == -1 || t2.CompareTo(t) < 0)
						{
							t = t2;
							num2 = j;
						}
					}
				}
				array2[i] = t;
				sortedIndices[i] = num2;
				array3[num2] = true;
			}
			return array2;
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000AA220 File Offset: 0x000A8420
		public static int Add<T>(ref T[] array, T item)
		{
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			T[] array2 = new T[num + 1];
			int i;
			for (i = 0; i < num; i++)
			{
				array2[i] = array[i];
			}
			array2[i] = item;
			array = array2;
			return i;
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0002FE56 File Offset: 0x0002E056
		public static int AddIfUnique<T>(ref T[] array, T item)
		{
			if (array == null || array.Length == 0 || !ArrayTools.Contains<T>(array, item))
			{
				return ArrayTools.Add<T>(ref array, item);
			}
			return -1;
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000AA26C File Offset: 0x000A846C
		public static int Insert<T>(ref T[] array, int index, T item)
		{
			if (index < 0)
			{
				index = 0;
			}
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			int num2 = num - 1;
			if (index > num2)
			{
				return ArrayTools.Add<T>(ref array, item);
			}
			int num3 = num + 1;
			T[] array2 = new T[num3];
			int i;
			for (i = 0; i < index; i++)
			{
				array2[i] = array[i];
			}
			array2[i] = item;
			int num4 = index;
			for (i++; i < num3; i++)
			{
				array2[i] = array[num4];
				num4++;
			}
			array = array2;
			return index;
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000AA304 File Offset: 0x000A8504
		public static bool RemoveAt<T>(ref T[] array, int index)
		{
			if (array == null)
			{
				return false;
			}
			if (index < 0)
			{
				index = 0;
			}
			int num = array.Length;
			int num2 = num - 1;
			if (index > num2)
			{
				index = num2;
			}
			T[] array2 = new T[num - 1];
			for (int i = 0; i < index; i++)
			{
				array2[i] = array[i];
			}
			for (int i = index + 1; i < num; i++)
			{
				array2[i - 1] = array[i];
			}
			array = array2;
			return true;
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000AA378 File Offset: 0x000A8578
		public static bool Remove<T>(ref T[] array, T item)
		{
			if (array == null)
			{
				return false;
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (EqualityComparer<T>.Default.Equals(array[i], item))
				{
					ArrayTools.RemoveAt<T>(ref array, i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000AA3BC File Offset: 0x000A85BC
		public static void Combine<T>(ref T[] array1, T[] array2)
		{
			if (array1 == null)
			{
				if (array2 == null)
				{
					return;
				}
				array1 = (T[])array2.Clone();
				return;
			}
			else
			{
				if (array1.Length == 0 && (array2 == null || array2.Length == 0))
				{
					return;
				}
				if (array2 == null || array2.Length == 0)
				{
					return;
				}
				int num = array1.Length;
				int num2 = array2.Length;
				T[] array3 = new T[num + num2];
				int num3 = 0;
				for (int i = 0; i < num; i++)
				{
					array3[num3++] = array1[i];
				}
				for (int j = 0; j < num2; j++)
				{
					array3[num3++] = array2[j];
				}
				array1 = array3;
				return;
			}
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000AA454 File Offset: 0x000A8654
		public static T[] Add<T>(T[] array, T item)
		{
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			T[] array2 = new T[num + 1];
			int i;
			for (i = 0; i < num; i++)
			{
				array2[i] = array[i];
			}
			array2[i] = item;
			return array2;
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x0002FE74 File Offset: 0x0002E074
		public static T[] AddIfUnique<T>(T[] array, T item)
		{
			if (array == null || array.Length == 0 || !ArrayTools.Contains<T>(array, item))
			{
				return ArrayTools.Add<T>(array, item);
			}
			return array;
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000AA498 File Offset: 0x000A8698
		public static T[] Insert<T>(T[] array, int index, T item)
		{
			if (index < 0)
			{
				index = 0;
			}
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			int num2 = num - 1;
			if (index > num2)
			{
				return ArrayTools.Add<T>(array, item);
			}
			int num3 = num + 1;
			T[] array2 = new T[num3];
			int i;
			for (i = 0; i < index; i++)
			{
				array2[i] = array[i];
			}
			array2[i] = item;
			int num4 = index;
			for (i++; i < num3; i++)
			{
				array2[i] = array[num4];
				num4++;
			}
			return array2;
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000AA528 File Offset: 0x000A8728
		public static T[] RemoveAt<T>(T[] array, int index)
		{
			if (array == null)
			{
				return null;
			}
			if (index < 0)
			{
				index = 0;
			}
			int num = array.Length;
			int num2 = num - 1;
			if (index > num2)
			{
				index = num2;
			}
			T[] array2 = new T[num - 1];
			for (int i = 0; i < index; i++)
			{
				array2[i] = array[i];
			}
			for (int i = index + 1; i < num; i++)
			{
				array2[i - 1] = array[i];
			}
			return array2;
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000AA594 File Offset: 0x000A8794
		public static T[] Remove<T>(T[] array, T item)
		{
			if (array == null)
			{
				return array;
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (EqualityComparer<T>.Default.Equals(array[i], item))
				{
					return ArrayTools.RemoveAt<T>(array, i);
				}
			}
			return array;
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000AA5D4 File Offset: 0x000A87D4
		public static T[] Combine<T>(T[] array1, T[] array2)
		{
			if (array1 == null && array2 == null)
			{
				return null;
			}
			int num = ((array1 != null) ? array1.Length : 0);
			int num2 = ((array2 != null) ? array2.Length : 0);
			T[] array3 = new T[num + num2];
			int num3 = 0;
			for (int i = 0; i < num; i++)
			{
				array3[num3++] = array1[i];
			}
			for (int j = 0; j < num2; j++)
			{
				array3[num3++] = array2[j];
			}
			return array3;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000AA650 File Offset: 0x000A8850
		public static int IndexOf<T>(T[] array, T item)
		{
			if (array == null)
			{
				return -1;
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (EqualityComparer<T>.Default.Equals(array[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000AA68C File Offset: 0x000A888C
		public static bool Contains<T>(T[] array, T item)
		{
			if (array == null)
			{
				return false;
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (EqualityComparer<T>.Default.Equals(array[i], item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000AA6C8 File Offset: 0x000A88C8
		public static T Find<T>(T[] array, Predicate<T> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (array == null)
			{
				return default(T);
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (predicate.Invoke(array[i]))
				{
					return array[i];
				}
			}
			return default(T);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000AA720 File Offset: 0x000A8920
		public static bool SubArray<T>(ref T[] array, int startIndex)
		{
			if (array == null)
			{
				return false;
			}
			if (array.Length == 0)
			{
				return false;
			}
			if (startIndex < 0)
			{
				startIndex = 0;
			}
			int num = array.Length;
			int num2 = num - 1;
			if (startIndex >= num2)
			{
				return false;
			}
			T[] array2 = new T[num - startIndex];
			int num3 = 0;
			for (int i = startIndex; i < num; i++)
			{
				array2[num3++] = array[i];
			}
			array = array2;
			return true;
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000AA784 File Offset: 0x000A8984
		public static bool SubArray<T>(ref T[] array, int startIndex, int count)
		{
			if (array == null)
			{
				return false;
			}
			if (array.Length == 0)
			{
				return false;
			}
			if (count <= 0)
			{
				return false;
			}
			if (startIndex < 0)
			{
				startIndex = 0;
			}
			int num = array.Length;
			if (startIndex >= num - 1)
			{
				return false;
			}
			if (count > num - startIndex)
			{
				count = num - startIndex;
			}
			T[] array2 = new T[count];
			int num2 = startIndex + count - 1;
			int num3 = 0;
			for (int i = startIndex; i <= num2; i++)
			{
				array2[num3++] = array[i];
			}
			array = array2;
			return true;
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000AA7FC File Offset: 0x000A89FC
		public static void Expand<T>(ref T[] array, int length)
		{
			if (length <= 0)
			{
				return;
			}
			int num;
			if (array == null)
			{
				num = 0;
			}
			else
			{
				num = array.Length;
			}
			T[] array2 = new T[num + length];
			if (num > 0)
			{
				Array.Copy(array, array2, num);
			}
			array = array2;
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000AA834 File Offset: 0x000A8A34
		public static void Trim(string[] array)
		{
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num == 0)
			{
				return;
			}
			for (int i = 0; i < num; i++)
			{
				array[i].Trim();
			}
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000AA864 File Offset: 0x000A8A64
		public static RaycastHit[] SortNearToFar(RaycastHit[] hits)
		{
			int num = hits.Length;
			if (hits == null || num == 0)
			{
				return null;
			}
			float[] array = new float[num];
			int[] array2 = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = hits[i].distance;
			}
			for (int j = 0; j < num; j++)
			{
				bool flag = true;
				float num2 = -1f;
				int num3 = -1;
				for (int k = 0; k < num; k++)
				{
					float num4 = array[k];
					if (num4 >= 0f && (flag || num4 < num2))
					{
						if (flag)
						{
							flag = false;
						}
						num2 = num4;
						num3 = k;
					}
				}
				array2[j] = num3;
				array[num3] = -1f;
			}
			RaycastHit[] array3 = new RaycastHit[num];
			for (int l = 0; l < num; l++)
			{
				array3[l] = hits[array2[l]];
			}
			return array3;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000AA93C File Offset: 0x000A8B3C
		public static void MoveEntryUp<T>(T[] array, int index)
		{
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num <= 1)
			{
				return;
			}
			if (index <= 0 || index >= num)
			{
				return;
			}
			int num2 = index - 1;
			T t = array[num2];
			array[num2] = array[index];
			array[index] = t;
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000AA984 File Offset: 0x000A8B84
		public static void MoveEntryDown<T>(T[] array, int index)
		{
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num <= 1)
			{
				return;
			}
			if (index < 0 || index >= num - 1)
			{
				return;
			}
			int num2 = index + 1;
			T t = array[num2];
			array[num2] = array[index];
			array[index] = t;
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000AA9CC File Offset: 0x000A8BCC
		public static void Compact<T>(ref T[] array) where T : class
		{
			int num = ((array != null) ? array.Length : 0);
			if (num == 0)
			{
				return;
			}
			T[] array2 = null;
			for (int i = 0; i < num; i++)
			{
				if (array[i] != null)
				{
					ArrayTools.Add<T>(ref array2, array[i]);
				}
			}
			array = array2;
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000AAA1C File Offset: 0x000A8C1C
		public static int IndexOf(int[] array, int value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000AAA48 File Offset: 0x000A8C48
		public static int IndexOf(float[] array, float value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000AAA74 File Offset: 0x000A8C74
		public static int IndexOf(short[] array, short value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000AAAA0 File Offset: 0x000A8CA0
		public static int IndexOf(ushort[] array, ushort value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000AAACC File Offset: 0x000A8CCC
		public static int IndexOf(uint[] array, uint value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000AAAF8 File Offset: 0x000A8CF8
		public static int IndexOf(double[] array, double value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000AAB24 File Offset: 0x000A8D24
		public static int IndexOf(bool[] array, bool value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000AAB50 File Offset: 0x000A8D50
		public static int IndexOf(string[] array, string value)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000AAB80 File Offset: 0x000A8D80
		public static int IndexOf(string[] array, string value, StringComparison stringComparison)
		{
			if (array == null)
			{
				return -1;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Equals(value, stringComparison))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x000AABB0 File Offset: 0x000A8DB0
		public static void Fill<T>(T[] array, T value)
		{
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = value;
			}
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000AABD8 File Offset: 0x000A8DD8
		public static void Fill<T>(T[] array, T value, int startIndex)
		{
			if (array == null)
			{
				return;
			}
			if (startIndex < 0 || startIndex >= array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			for (int i = startIndex; i < array.Length; i++)
			{
				array[i] = value;
			}
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x000AAC14 File Offset: 0x000A8E14
		public static void Fill<T>(T[] array, T value, int startIndex, int length)
		{
			if (array == null)
			{
				return;
			}
			if (startIndex < 0 || startIndex >= array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			length = MathTools.Clamp(startIndex + length, 0, array.Length);
			for (int i = startIndex; i < array.Length; i++)
			{
				array[i] = value;
			}
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x000AAC60 File Offset: 0x000A8E60
		public static void Populate<T>(T[] array, int startIndex, int length, Func<T> instantiator)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (length <= 0)
			{
				return;
			}
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex must be >= 0");
			}
			if (startIndex >= length)
			{
				throw new ArgumentOutOfRangeException("startIndex must be < length");
			}
			if (length > array.Length)
			{
				throw new ArgumentOutOfRangeException("length must be <= array.Length");
			}
			if (startIndex + length > array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex + length must be <= array.Length");
			}
			for (int i = startIndex; i < startIndex + length; i++)
			{
				array[i] = instantiator.Invoke();
			}
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000AACE0 File Offset: 0x000A8EE0
		public static void Populate<T>(T[] array, int startIndex, int length) where T : class, new()
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (length <= 0)
			{
				return;
			}
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex must be >= 0");
			}
			if (startIndex >= length)
			{
				throw new ArgumentOutOfRangeException("startIndex must be < length");
			}
			if (length > array.Length)
			{
				throw new ArgumentOutOfRangeException("length must be <= array.Length");
			}
			if (startIndex + length > array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex + length must be <= array.Length");
			}
			for (int i = startIndex; i < startIndex + length; i++)
			{
				array[i] = new T();
			}
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x0002FE8F File Offset: 0x0002E08F
		public static void Populate<T>(T[] array) where T : class, new()
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			ArrayTools.Populate<T>(array, 0, array.Length);
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x0002FEA9 File Offset: 0x0002E0A9
		public static void Populate<T>(T[] array, Func<T> instantiator)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			ArrayTools.Populate<T>(array, 0, array.Length, instantiator);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x000AAD5C File Offset: 0x000A8F5C
		public static int Count<T>(T[] array, Predicate<T> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			if (array == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (predicate.Invoke(array[i]))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000AADA0 File Offset: 0x000A8FA0
		public static bool IsEqual(byte[] a1, byte[] a2)
		{
			if (a1 == a2)
			{
				return true;
			}
			if (a1.Length != a2.Length)
			{
				return false;
			}
			for (int i = 0; i < a1.Length; i++)
			{
				if (a1[i] != a2[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000AADD8 File Offset: 0x000A8FD8
		public static bool Contains(string[] array, string item, bool ignoreCase)
		{
			if (array == null)
			{
				return false;
			}
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				if (ignoreCase)
				{
					if (array[i].Equals(item, 5))
					{
						return true;
					}
				}
				else if (array[i] == item)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x0002FEC4 File Offset: 0x0002E0C4
		public static int AddIfUnique(ref string[] array, string item, bool ignoreCase)
		{
			if (array == null || array.Length == 0 || !ArrayTools.Contains(array, item, ignoreCase))
			{
				return ArrayTools.Add<string>(ref array, item);
			}
			return -1;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000AAE1C File Offset: 0x000A901C
		public static void RemoveDuplicates(ref string[] array, bool ignoreCase)
		{
			int num = ((array != null) ? array.Length : 0);
			if (num == 0)
			{
				return;
			}
			string[] array2 = null;
			for (int i = 0; i < num; i++)
			{
				ArrayTools.AddIfUnique(ref array2, array[i], ignoreCase);
			}
			array = array2;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000AAE58 File Offset: 0x000A9058
		public static bool Remove(ref string[] array, string item, bool ignoreCase)
		{
			if (array == null)
			{
				return false;
			}
			int num = array.Length;
			if (item == null)
			{
				for (int i = 0; i < num; i++)
				{
					if (array[i] == null)
					{
						ArrayTools.RemoveAt<string>(ref array, i);
						return true;
					}
				}
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					if (ignoreCase)
					{
						if (array[j] != null && array[j].Equals(item, 5))
						{
							ArrayTools.RemoveAt<string>(ref array, j);
							return true;
						}
					}
					else if (array[j] == item)
					{
						ArrayTools.RemoveAt<string>(ref array, j);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000AAED4 File Offset: 0x000A90D4
		public static string[] ToLowerStripSpaces(string[] array)
		{
			if (array == null)
			{
				return null;
			}
			if (array.Length == 0)
			{
				return null;
			}
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					array2[i] = array[i].ToLower().Replace(" ", "");
				}
			}
			return array2;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x000AAF24 File Offset: 0x000A9124
		public static int ToBitmask(bool[] array, int startIndex, int count = 32)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (startIndex < 0 || startIndex >= array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			if (count <= 0 || startIndex + count > array.Length + 1)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (count > 32)
			{
				throw new ArgumentOutOfRangeException("count must be <= 32");
			}
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i])
				{
					num |= 1 << i;
				}
			}
			return num;
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x000AAF9C File Offset: 0x000A919C
		public static bool IsNullOrEmpty<T>(T[] array)
		{
			if (array == null)
			{
				return true;
			}
			if (array.Length == 0)
			{
				return true;
			}
			if (!typeof(T).IsClass)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					return false;
				}
			}
			return true;
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x020000BD RID: 189
	public static class StackPool<T>
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x00036214 File Offset: 0x00034414
		public static Stack<T> Claim()
		{
			List<Stack<T>> list = StackPool<T>.pool;
			lock (list)
			{
				if (StackPool<T>.pool.Count > 0)
				{
					Stack<T> stack = StackPool<T>.pool[StackPool<T>.pool.Count - 1];
					StackPool<T>.pool.RemoveAt(StackPool<T>.pool.Count - 1);
					return stack;
				}
			}
			return new Stack<T>();
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00036290 File Offset: 0x00034490
		public static void Warmup(int count)
		{
			Stack<T>[] array = new Stack<T>[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = StackPool<T>.Claim();
			}
			for (int j = 0; j < count; j++)
			{
				StackPool<T>.Release(array[j]);
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000362CC File Offset: 0x000344CC
		public static void Release(Stack<T> stack)
		{
			stack.Clear();
			List<Stack<T>> list = StackPool<T>.pool;
			lock (list)
			{
				for (int i = 0; i < StackPool<T>.pool.Count; i++)
				{
					if (StackPool<T>.pool[i] == stack)
					{
						Debug.LogError("The Stack is released even though it is inside the pool");
					}
				}
				StackPool<T>.pool.Add(stack);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00036344 File Offset: 0x00034544
		public static void Clear()
		{
			List<Stack<T>> list = StackPool<T>.pool;
			lock (list)
			{
				StackPool<T>.pool.Clear();
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00036388 File Offset: 0x00034588
		public static int GetSize()
		{
			return StackPool<T>.pool.Count;
		}

		// Token: 0x040004C3 RID: 1219
		private static readonly List<Stack<T>> pool = new List<Stack<T>>();
	}
}

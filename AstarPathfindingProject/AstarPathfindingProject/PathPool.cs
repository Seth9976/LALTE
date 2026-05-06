using System;
using System.Collections.Generic;

namespace Pathfinding
{
	// Token: 0x02000043 RID: 67
	public static class PathPool
	{
		// Token: 0x0600031D RID: 797 RVA: 0x00011DFC File Offset: 0x0000FFFC
		public static void Pool(Path path)
		{
			Dictionary<Type, Stack<Path>> dictionary = PathPool.pool;
			lock (dictionary)
			{
				if (((IPathInternals)path).Pooled)
				{
					throw new ArgumentException("The path is already pooled.");
				}
				Stack<Path> stack;
				if (!PathPool.pool.TryGetValue(path.GetType(), out stack))
				{
					stack = new Stack<Path>();
					PathPool.pool[path.GetType()] = stack;
				}
				((IPathInternals)path).Pooled = true;
				((IPathInternals)path).OnEnterPool();
				stack.Push(path);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00011E88 File Offset: 0x00010088
		public static int GetTotalCreated(Type type)
		{
			int num;
			if (PathPool.totalCreated.TryGetValue(type, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00011EA8 File Offset: 0x000100A8
		public static int GetSize(Type type)
		{
			Stack<Path> stack;
			if (PathPool.pool.TryGetValue(type, out stack))
			{
				return stack.Count;
			}
			return 0;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00011ECC File Offset: 0x000100CC
		public static T GetPath<T>() where T : Path, new()
		{
			Dictionary<Type, Stack<Path>> dictionary = PathPool.pool;
			T t2;
			lock (dictionary)
			{
				Stack<Path> stack;
				T t;
				if (PathPool.pool.TryGetValue(typeof(T), out stack) && stack.Count > 0)
				{
					t = stack.Pop() as T;
				}
				else
				{
					t = new T();
					if (!PathPool.totalCreated.ContainsKey(typeof(T)))
					{
						PathPool.totalCreated[typeof(T)] = 0;
					}
					Dictionary<Type, int> dictionary2 = PathPool.totalCreated;
					Type typeFromHandle = typeof(T);
					int num = dictionary2[typeFromHandle];
					dictionary2[typeFromHandle] = num + 1;
				}
				t.Pooled = false;
				t.Reset();
				t2 = t;
			}
			return t2;
		}

		// Token: 0x04000208 RID: 520
		private static readonly Dictionary<Type, Stack<Path>> pool = new Dictionary<Type, Stack<Path>>();

		// Token: 0x04000209 RID: 521
		private static readonly Dictionary<Type, int> totalCreated = new Dictionary<Type, int>();
	}
}

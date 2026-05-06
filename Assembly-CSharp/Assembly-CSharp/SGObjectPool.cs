using System;
using System.Collections.Generic;

// Token: 0x02000075 RID: 117
public class SGObjectPool<T> where T : class, new()
{
	// Token: 0x0600050E RID: 1294 RVA: 0x000203C9 File Offset: 0x0001E5C9
	public SGObjectPool(SGObjectPool<T>.ResetFunction hResetFunction = null)
	{
		this.m_hResetFunction = hResetFunction;
		this.AddInstances(16);
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x000203EB File Offset: 0x0001E5EB
	public SGObjectPool(int nInstances, SGObjectPool<T>.ResetFunction hResetFunction = null)
	{
		this.m_hResetFunction = hResetFunction;
		this.AddInstances(nInstances);
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x0002040C File Offset: 0x0001E60C
	private void AddInstances(int nCount)
	{
		for (int i = 0; i < nCount; i++)
		{
			T t = new T();
			if (this.m_hResetFunction != null)
			{
				this.m_hResetFunction(t);
			}
			this.m_hObjectPool.Add(t);
		}
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x0002044B File Offset: 0x0001E64B
	public T GetInstance()
	{
		if (this.m_hObjectPool.Count == 0)
		{
			this.AddInstances(4);
		}
		return this.m_hObjectPool.PopAtIndex(this.m_hObjectPool.Count - 1);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00020479 File Offset: 0x0001E679
	public void ReturnInstance(T hInstance)
	{
		if (this.m_hResetFunction != null)
		{
			this.m_hResetFunction(hInstance);
		}
		this.m_hObjectPool.Add(hInstance);
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0002049C File Offset: 0x0001E69C
	public void ReturnInstances(List<T> hInstances)
	{
		if (this.m_hResetFunction != null)
		{
			int i = 0;
			int count = hInstances.Count;
			while (i < count)
			{
				this.m_hResetFunction(hInstances[i]);
				i++;
			}
		}
		this.m_hObjectPool.AddRange(hInstances);
		hInstances.Clear();
	}

	// Token: 0x04000691 RID: 1681
	private List<T> m_hObjectPool = new List<T>();

	// Token: 0x04000692 RID: 1682
	private SGObjectPool<T>.ResetFunction m_hResetFunction;

	// Token: 0x02000268 RID: 616
	// (Invoke) Token: 0x06001BF1 RID: 7153
	public delegate void ResetFunction(T hInstance);
}

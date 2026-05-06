using System;
using System.Collections.Generic;

// Token: 0x02000076 RID: 118
public class SGPooledList<T> where T : class, new()
{
	// Token: 0x06000514 RID: 1300 RVA: 0x000204E8 File Offset: 0x0001E6E8
	public SGPooledList(SGObjectPool<T> hPool)
	{
		this.m_hPool = hPool;
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00020504 File Offset: 0x0001E704
	public T AddInstance()
	{
		T instance = this.m_hPool.GetInstance();
		this.m_hList.Add(instance);
		return instance;
	}

	// Token: 0x17000030 RID: 48
	public T this[int index]
	{
		get
		{
			return this.m_hList[index];
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000517 RID: 1303 RVA: 0x00020538 File Offset: 0x0001E738
	public int Count
	{
		get
		{
			return this.m_hList.Count;
		}
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x00020548 File Offset: 0x0001E748
	public void Clear()
	{
		int i = 0;
		int count = this.m_hList.Count;
		while (i < count)
		{
			this.m_hPool.ReturnInstance(this.m_hList[i]);
			i++;
		}
		this.m_hList.Clear();
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x00020590 File Offset: 0x0001E790
	public void RemoveAt(int index)
	{
		T t = this.m_hList[index];
		this.m_hPool.ReturnInstance(t);
		this.m_hList.RemoveAt(index);
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x000205C2 File Offset: 0x0001E7C2
	public void Remove(T hInstance)
	{
		if (this.m_hList.Remove(hInstance))
		{
			this.m_hPool.ReturnInstance(hInstance);
		}
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x000205DE File Offset: 0x0001E7DE
	public void Sort(Comparison<T> hSorter)
	{
		this.m_hList.Sort(hSorter);
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x000205EC File Offset: 0x0001E7EC
	public void Sort(IComparer<T> hComparer)
	{
		this.m_hList.Sort(hComparer);
	}

	// Token: 0x04000693 RID: 1683
	private SGObjectPool<T> m_hPool;

	// Token: 0x04000694 RID: 1684
	private List<T> m_hList = new List<T>(16);
}

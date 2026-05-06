using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200005B RID: 91
public class SGUniqueList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	// Token: 0x0600039E RID: 926 RVA: 0x00016F45 File Offset: 0x00015145
	public SGUniqueList()
	{
		this.m_hInternalList = new List<T>();
		this.m_hInternalHashSet = new HashSet<T>();
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00016F63 File Offset: 0x00015163
	public SGUniqueList(int nCapacity)
	{
		this.m_hInternalList = new List<T>(nCapacity);
		this.m_hInternalHashSet = new HashSet<T>(nCapacity);
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00016F84 File Offset: 0x00015184
	public void AddRange(IEnumerable<T> hItems)
	{
		foreach (T t in hItems)
		{
			if (this.m_hInternalHashSet.Add(t))
			{
				this.m_hInternalList.Add(t);
			}
		}
	}

	// Token: 0x1700002B RID: 43
	public T this[int index]
	{
		get
		{
			return this.m_hInternalList[index];
		}
		set
		{
			throw new InvalidOperationException("Cannot modify by index");
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x060003A3 RID: 931 RVA: 0x00016FFA File Offset: 0x000151FA
	public int Count
	{
		get
		{
			return this.m_hInternalList.Count;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060003A4 RID: 932 RVA: 0x00017007 File Offset: 0x00015207
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x0001700A File Offset: 0x0001520A
	public void Add(T item)
	{
		if (this.m_hInternalHashSet.Add(item))
		{
			this.m_hInternalList.Add(item);
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00017026 File Offset: 0x00015226
	public bool AddUnique(T item)
	{
		if (this.m_hInternalHashSet.Add(item))
		{
			this.m_hInternalList.Add(item);
			return true;
		}
		return false;
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00017045 File Offset: 0x00015245
	public void Clear()
	{
		this.m_hInternalHashSet.Clear();
		this.m_hInternalList.Clear();
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x0001705D File Offset: 0x0001525D
	public bool Contains(T item)
	{
		return this.m_hInternalHashSet.Contains(item);
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x0001706B File Offset: 0x0001526B
	public void CopyTo(T[] array, int arrayIndex)
	{
		this.m_hInternalList.CopyTo(array, arrayIndex);
	}

	// Token: 0x060003AA RID: 938 RVA: 0x0001707A File Offset: 0x0001527A
	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return this.m_hInternalList.GetEnumerator();
	}

	// Token: 0x060003AB RID: 939 RVA: 0x0001708C File Offset: 0x0001528C
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.m_hInternalList.GetEnumerator();
	}

	// Token: 0x060003AC RID: 940 RVA: 0x0001709E File Offset: 0x0001529E
	public int IndexOf(T item)
	{
		if (this.m_hInternalHashSet.Contains(item))
		{
			return this.m_hInternalList.IndexOf(item);
		}
		return -1;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x000170BC File Offset: 0x000152BC
	public void Insert(int index, T item)
	{
		throw new InvalidOperationException("Cannot modify by index");
	}

	// Token: 0x060003AE RID: 942 RVA: 0x000170C8 File Offset: 0x000152C8
	public bool Remove(T item)
	{
		if (this.m_hInternalHashSet.Remove(item))
		{
			this.m_hInternalList.Remove(item);
			return true;
		}
		return false;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x000170E8 File Offset: 0x000152E8
	public void RemoveAt(int index)
	{
		T t = this.m_hInternalList[index];
		this.m_hInternalList.RemoveAt(index);
		this.m_hInternalHashSet.Remove(t);
	}

	// Token: 0x04000567 RID: 1383
	private List<T> m_hInternalList;

	// Token: 0x04000568 RID: 1384
	private HashSet<T> m_hInternalHashSet;
}

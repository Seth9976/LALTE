using System;
using System.Collections.Generic;

// Token: 0x0200005A RID: 90
public struct SGScopedTempList<ContentType> : IDisposable
{
	// Token: 0x06000397 RID: 919 RVA: 0x00016DF8 File Offset: 0x00014FF8
	public static void EnsureCacheSize(int nCount = 4)
	{
		if (SGScopedTempList<ContentType>.l_hListCache.Count < nCount)
		{
			for (int i = 0; i < nCount; i++)
			{
				SGScopedTempList<ContentType>.l_hListCache.Add(new List<ContentType>(32));
			}
		}
	}

	// Token: 0x06000398 RID: 920 RVA: 0x00016E30 File Offset: 0x00015030
	public SGScopedTempList(List<ContentType> hListToCopy)
	{
		int num = SGScopedTempList<ContentType>.l_hListCache.Count;
		if (num == 0)
		{
			SGScopedTempList<ContentType>.EnsureCacheSize(4);
			num = 4;
		}
		int num2 = num - 1;
		this.m_hList = SGScopedTempList<ContentType>.l_hListCache[num2];
		SGScopedTempList<ContentType>.l_hListCache.RemoveAt(num2);
		if (hListToCopy != null)
		{
			this.m_hList.AddRange(hListToCopy);
		}
	}

	// Token: 0x06000399 RID: 921 RVA: 0x00016E84 File Offset: 0x00015084
	public SGScopedTempList(out List<ContentType> hInternalListInstance)
	{
		int num = SGScopedTempList<ContentType>.l_hListCache.Count;
		if (num == 0)
		{
			SGScopedTempList<ContentType>.EnsureCacheSize(4);
			num = 4;
		}
		int num2 = num - 1;
		this.m_hList = SGScopedTempList<ContentType>.l_hListCache[num2];
		SGScopedTempList<ContentType>.l_hListCache.RemoveAt(num2);
		hInternalListInstance = this.m_hList;
	}

	// Token: 0x0600039A RID: 922 RVA: 0x00016ECF File Offset: 0x000150CF
	public List<ContentType> GetInternalList()
	{
		return this.m_hList;
	}

	// Token: 0x0600039B RID: 923 RVA: 0x00016ED7 File Offset: 0x000150D7
	public static implicit operator List<ContentType>(SGScopedTempList<ContentType> scopedList)
	{
		return scopedList.m_hList;
	}

	// Token: 0x0600039C RID: 924 RVA: 0x00016EDF File Offset: 0x000150DF
	void IDisposable.Dispose()
	{
		if (this.m_hList != null)
		{
			this.m_hList.Clear();
			SGScopedTempList<ContentType>.l_hListCache.Add(this.m_hList);
			this.m_hList = null;
		}
	}

	// Token: 0x04000565 RID: 1381
	private static List<List<ContentType>> l_hListCache = new List<List<ContentType>>(new List<ContentType>[]
	{
		new List<ContentType>(32),
		new List<ContentType>(32),
		new List<ContentType>(32),
		new List<ContentType>(32)
	});

	// Token: 0x04000566 RID: 1382
	private List<ContentType> m_hList;
}

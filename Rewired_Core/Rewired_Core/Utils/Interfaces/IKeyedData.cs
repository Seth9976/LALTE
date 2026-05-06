using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E7 RID: 1255
	public interface IKeyedData<TKey>
	{
		// Token: 0x060033C6 RID: 13254
		bool TryGetValue<T>(TKey key, out T value);

		// Token: 0x060033C7 RID: 13255
		bool TrySetValue<T>(TKey key, T value);
	}
}

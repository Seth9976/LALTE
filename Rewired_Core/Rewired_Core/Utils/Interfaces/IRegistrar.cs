using System;

namespace Rewired.Utils.Interfaces
{
	// Token: 0x020004E5 RID: 1253
	public interface IRegistrar<T> where T : class
	{
		// Token: 0x060033C2 RID: 13250
		void Register(T registrant);

		// Token: 0x060033C3 RID: 13251
		void Deregister(T registrant);
	}
}

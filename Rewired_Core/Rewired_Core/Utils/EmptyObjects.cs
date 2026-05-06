using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Rewired.Utils
{
	// Token: 0x02000441 RID: 1089
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal static class EmptyObjects<T>
	{
		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x0002F8A1 File Offset: 0x0002DAA1
		public static T[] array
		{
			get
			{
				T[] array;
				if ((array = EmptyObjects<T>.guziNXFswduYALdMLlVlImffYoDk) == null)
				{
					array = (EmptyObjects<T>.guziNXFswduYALdMLlVlImffYoDk = new T[0]);
				}
				return array;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002B49 RID: 11081 RVA: 0x0002F8B8 File Offset: 0x0002DAB8
		public static IList<T> EmptyReadOnlyIListT
		{
			get
			{
				IList<T> list;
				if ((list = EmptyObjects<T>.lLUbsZmtXsRAWpWrAIkEoEsWLsiT) == null)
				{
					list = (EmptyObjects<T>.lLUbsZmtXsRAWpWrAIkEoEsWLsiT = new ReadOnlyCollection<T>(new List<T>()));
				}
				return list;
			}
		}

		// Token: 0x04001A64 RID: 6756
		private static T[] guziNXFswduYALdMLlVlImffYoDk;

		// Token: 0x04001A65 RID: 6757
		private static IList<T> lLUbsZmtXsRAWpWrAIkEoEsWLsiT;
	}
}

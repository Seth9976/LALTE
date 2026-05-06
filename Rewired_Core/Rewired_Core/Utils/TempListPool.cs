using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils.Classes.Data;

namespace Rewired.Utils
{
	// Token: 0x02000452 RID: 1106
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal static class TempListPool
	{
		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002BB0 RID: 11184 RVA: 0x0002FCDE File Offset: 0x0002DEDE
		private static ADictionary<Type, List<IList>> lists
		{
			get
			{
				if (TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw == null)
				{
					return TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw = new ADictionary<Type, List<IList>>();
				}
				return TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw;
			}
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x0002FCF8 File Offset: 0x0002DEF8
		public static TempListPool.TList<T> GetTList<T>()
		{
			return TempListPool.GetTList<T>(0);
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0002FD00 File Offset: 0x0002DF00
		public static TempListPool.TList<T> GetTList<T>(int capacity)
		{
			return TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.xOidpaDhOofwHUoPlgMnaUrdPPkBc<T>(TempListPool.Get<T>(capacity));
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0002FD0D File Offset: 0x0002DF0D
		public static void ReturnTList<T>(TempListPool.TList<T> tList)
		{
			if (tList == null)
			{
				return;
			}
			tList.Dispose();
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0002FD19 File Offset: 0x0002DF19
		public static List<T> Get<T>()
		{
			return TempListPool.Get<T>(0);
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000A9A9C File Offset: 0x000A7C9C
		public static List<T> Get<T>(int capacity)
		{
			if (capacity < 0)
			{
				capacity = 0;
			}
			if (!TempListPool.lists.ContainsKey(typeof(T)))
			{
				TempListPool.lists.Add(typeof(T), new List<IList>(3));
			}
			List<IList> list = TempListPool.lists[typeof(T)];
			if (list.Count == 0)
			{
				return new List<T>((capacity == 0) ? 10 : capacity);
			}
			if (capacity > 0)
			{
				int count = list.Count;
				int num = -1;
				int num2 = -1;
				List<T> list2;
				for (int i = 0; i < count; i++)
				{
					list2 = list[i] as List<T>;
					int capacity2 = list2.Capacity;
					if (capacity2 > num)
					{
						num = capacity2;
						num2 = i;
					}
					if (capacity2 >= capacity)
					{
						list.RemoveAt(i);
						return list2;
					}
				}
				list2 = list[num2] as List<T>;
				list.RemoveAt(num2);
				return list2;
			}
			int num3 = list.Count - 1;
			IList list3 = list[num3];
			list.RemoveAt(num3);
			return list3 as List<T>;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000A9B98 File Offset: 0x000A7D98
		public static void Return<T>(List<T> list)
		{
			if (list == null)
			{
				return;
			}
			list.Clear();
			List<IList> list2;
			if (!TempListPool.lists.TryGetValue(typeof(T), out list2))
			{
				list2 = new List<IList>(3);
				TempListPool.lists.Add(typeof(T), list2);
			}
			if (list2.Count >= 3)
			{
				return;
			}
			ListTools.AddIfUnique<IList>(list2, list);
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0002FD21 File Offset: 0x0002DF21
		public static void Return<T>(List<T> list1, List<T> list2)
		{
			TempListPool.Return<T>(list1);
			TempListPool.Return<T>(list2);
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0002FD2F File Offset: 0x0002DF2F
		public static void Return<T>(List<T> list1, List<T> list2, List<T> list3)
		{
			TempListPool.Return<T>(list1);
			TempListPool.Return<T>(list2);
			TempListPool.Return<T>(list3);
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x0002FD43 File Offset: 0x0002DF43
		public static void Clear()
		{
			TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw = null;
			TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.XAirnyQMgVEOfKycQSuOAyFtPbzG();
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x0002FD50 File Offset: 0x0002DF50
		public static void Clear(Type listType)
		{
			if (listType == null)
			{
				throw new ArgumentNullException("listType");
			}
			if (TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw == null)
			{
				return;
			}
			if (!TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw.ContainsKey(listType))
			{
				return;
			}
			TempListPool.yNFSYQXNDWnajTGDluTiLyWCPnPw.Remove(listType);
			TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.XAirnyQMgVEOfKycQSuOAyFtPbzG(listType);
		}

		// Token: 0x04001A87 RID: 6791
		private const int mClCicCCEognTMLUrANSQCAlFXIFb = 3;

		// Token: 0x04001A88 RID: 6792
		private const int yBMCBQTTJqFHDypXPeWHPjxKgqXkA = 10;

		// Token: 0x04001A89 RID: 6793
		private static ADictionary<Type, List<IList>> yNFSYQXNDWnajTGDluTiLyWCPnPw;

		// Token: 0x02000453 RID: 1107
		private static class oRVFpLxWeofMYbaAcOKwLXhjxpiz
		{
			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x06002BBB RID: 11195 RVA: 0x0002FD88 File Offset: 0x0002DF88
			private static ADictionary<Type, List<object>> aGhTXQJqormIGryrwRVaaNhltGtf
			{
				get
				{
					if (TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA == null)
					{
						return TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA = new ADictionary<Type, List<object>>();
					}
					return TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA;
				}
			}

			// Token: 0x06002BBC RID: 11196 RVA: 0x000A9BF8 File Offset: 0x000A7DF8
			public static TempListPool.TList<\u0001> xOidpaDhOofwHUoPlgMnaUrdPPkBc<\u0001>(List<\u0001> A_0)
			{
				if (A_0 == null)
				{
					throw new ArgumentNullException("list");
				}
				if (!TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.aGhTXQJqormIGryrwRVaaNhltGtf.ContainsKey(typeof(\u0001)))
				{
					TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.aGhTXQJqormIGryrwRVaaNhltGtf.Add(typeof(\u0001), new List<object>(3));
				}
				List<object> list = TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.aGhTXQJqormIGryrwRVaaNhltGtf[typeof(\u0001)];
				if (list.Count == 0)
				{
					TempListPool.TList<\u0001> tlist = TempListPool.TList<\u0001>.Create();
					((TempListPool.ITListSetter<\u0001>)tlist).SetList(A_0);
					return tlist;
				}
				int num = list.Count - 1;
				TempListPool.TList<\u0001> tlist2 = list[num] as TempListPool.TList<\u0001>;
				list.RemoveAt(num);
				((TempListPool.ITListSetter<\u0001>)tlist2).SetList(A_0);
				return tlist2;
			}

			// Token: 0x06002BBD RID: 11197 RVA: 0x000A9C90 File Offset: 0x000A7E90
			public static void KdYbfqnfjLCmSkjMVMSgTJvMJQvAb<\u0001>(TempListPool.TList<\u0001> A_0)
			{
				if (A_0 == null)
				{
					return;
				}
				List<object> list;
				if (!TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.aGhTXQJqormIGryrwRVaaNhltGtf.TryGetValue(typeof(\u0001), out list))
				{
					list = new List<object>(3);
					TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.aGhTXQJqormIGryrwRVaaNhltGtf.Add(typeof(\u0001), list);
				}
				if (list.Count >= 3)
				{
					return;
				}
				ListTools.AddIfUnique<object>(list, A_0);
			}

			// Token: 0x06002BBE RID: 11198 RVA: 0x0002FDA2 File Offset: 0x0002DFA2
			public static void XAirnyQMgVEOfKycQSuOAyFtPbzG()
			{
				TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA = null;
			}

			// Token: 0x06002BBF RID: 11199 RVA: 0x0002FDAA File Offset: 0x0002DFAA
			public static void XAirnyQMgVEOfKycQSuOAyFtPbzG(Type A_0)
			{
				if (A_0 == null)
				{
					throw new ArgumentNullException("listType");
				}
				if (TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA == null)
				{
					return;
				}
				if (!TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA.ContainsKey(A_0))
				{
					return;
				}
				TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.ohnuJwWkxxdszDiycdJPbVHPDBYOA.Remove(A_0);
			}

			// Token: 0x04001A8A RID: 6794
			private static ADictionary<Type, List<object>> ohnuJwWkxxdszDiycdJPbVHPDBYOA;
		}

		// Token: 0x02000454 RID: 1108
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal sealed class TList<T> : IDisposable, TempListPool.ITListSetter<T>
		{
			// Token: 0x06002BC0 RID: 11200 RVA: 0x0002FDDC File Offset: 0x0002DFDC
			public static TempListPool.TList<T> Create()
			{
				return new TempListPool.TList<T>();
			}

			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x0002FDE3 File Offset: 0x0002DFE3
			public List<T> list
			{
				get
				{
					if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
					{
						TempListPool.TList<T>.DsuDkAnyDOijaHvavTwwwcXNrsrm();
					}
					return this.uliEJrhGmJOuMTHkekiPVAxpQQpi;
				}
			}

			// Token: 0x06002BC2 RID: 11202 RVA: 0x0001212C File Offset: 0x0001032C
			private TList()
			{
			}

			// Token: 0x06002BC3 RID: 11203 RVA: 0x0002FDF8 File Offset: 0x0002DFF8
			public void Dispose()
			{
				if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
				{
					return;
				}
				this.KdYbfqnfjLCmSkjMVMSgTJvMJQvAb();
				this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
			}

			// Token: 0x06002BC4 RID: 11204 RVA: 0x0002FE10 File Offset: 0x0002E010
			private void KdYbfqnfjLCmSkjMVMSgTJvMJQvAb()
			{
				if (this.uliEJrhGmJOuMTHkekiPVAxpQQpi != null)
				{
					TempListPool.Return<T>(this.uliEJrhGmJOuMTHkekiPVAxpQQpi);
				}
				this.uliEJrhGmJOuMTHkekiPVAxpQQpi = null;
				TempListPool.oRVFpLxWeofMYbaAcOKwLXhjxpiz.KdYbfqnfjLCmSkjMVMSgTJvMJQvAb<T>(this);
			}

			// Token: 0x06002BC5 RID: 11205 RVA: 0x0002FE32 File Offset: 0x0002E032
			void TempListPool.ITListSetter<T>.SetList(List<T> A_1)
			{
				this.uliEJrhGmJOuMTHkekiPVAxpQQpi = A_1;
				this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = false;
			}

			// Token: 0x06002BC6 RID: 11206 RVA: 0x0002FE42 File Offset: 0x0002E042
			private static void DsuDkAnyDOijaHvavTwwwcXNrsrm()
			{
				throw new Exception("The TList has been disposed.");
			}

			// Token: 0x06002BC7 RID: 11207 RVA: 0x0002FE4E File Offset: 0x0002E04E
			public static implicit operator List<T>(TempListPool.TList<T> obj)
			{
				return obj.list;
			}

			// Token: 0x04001A8B RID: 6795
			private List<T> uliEJrhGmJOuMTHkekiPVAxpQQpi;

			// Token: 0x04001A8C RID: 6796
			private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;
		}

		// Token: 0x02000455 RID: 1109
		[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
		[CustomObfuscation(rename = false)]
		internal interface ITListSetter<T>
		{
			// Token: 0x06002BC8 RID: 11208
			void SetList(List<T> list);
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Utils
{
	// Token: 0x0200044A RID: 1098
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal abstract class SafeDelegate<T> : SafeDelegate where T : class
	{
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x0002F994 File Offset: 0x0002DB94
		internal override int Count
		{
			get
			{
				return this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0002F9A1 File Offset: 0x0002DBA1
		// (set) Token: 0x06002B65 RID: 11109 RVA: 0x0002F9A9 File Offset: 0x0002DBA9
		internal override Action<Exception> ExceptionHandler
		{
			get
			{
				return this.TiTssjIWXlTUPwQzMOHvzXbdFAtS;
			}
			set
			{
				this.TiTssjIWXlTUPwQzMOHvzXbdFAtS = value;
			}
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000A9154 File Offset: 0x000A7354
		protected SafeDelegate()
		{
			if (!ReflectionTools.DoesTypeImplement(typeof(T), typeof(Delegate)))
			{
				throw new Exception(typeof(T).Name + " is not a delegate type! SafeDelegate only works with delegate types.");
			}
			this.psDYTJgkqBkPAUWrjlfEGcAjNTHV = new List<SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA>();
			this.gdIdGdWUGsUeFnRATBnedyFqRWJtA = new List<SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA>();
			if (this.TiTssjIWXlTUPwQzMOHvzXbdFAtS == null)
			{
				this.TiTssjIWXlTUPwQzMOHvzXbdFAtS = SafeDelegate.S_ExceptionHandler;
			}
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x0002F9B2 File Offset: 0x0002DBB2
		protected SafeDelegate(Action<Exception> A_1)
			: this()
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("exceptionHandler");
			}
			this.TiTssjIWXlTUPwQzMOHvzXbdFAtS = A_1;
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000A91CC File Offset: 0x000A73CC
		protected SafeDelegate(SafeDelegate<T> A_1)
			: this()
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			if (A_1.TiTssjIWXlTUPwQzMOHvzXbdFAtS != null)
			{
				this.TiTssjIWXlTUPwQzMOHvzXbdFAtS = A_1.TiTssjIWXlTUPwQzMOHvzXbdFAtS;
			}
			for (int i = 0; i < A_1.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count; i++)
			{
				this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Add(new SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA(A_1.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i]));
			}
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000A9234 File Offset: 0x000A7434
		public void AddDelegate(T @delegate)
		{
			if (@delegate == null)
			{
				return;
			}
			List<Delegate> list = SafeDelegate<T>.ZENeeQLYfdBcCEFJBRntebMLaZar((Delegate)((object)@delegate));
			if (list == null || list.Count == 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				T t = (T)((object)list[i]);
				if (!this.oirkpidGrGGBVBwILhlOiBoRmAJx(t))
				{
					this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Add(new SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA(t));
				}
			}
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000A92A0 File Offset: 0x000A74A0
		public void RemoveDelegate(T @delegate)
		{
			if (@delegate == null)
			{
				return;
			}
			List<Delegate> list = SafeDelegate<T>.ZENeeQLYfdBcCEFJBRntebMLaZar((Delegate)((object)@delegate));
			if (list == null || list.Count == 0)
			{
				return;
			}
			int count = this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count;
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = count - 1; j >= 0; j--)
				{
					if (EqualityComparer<T>.Default.Equals(this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[j].jNnGJKHNSsiPYfmiTSLkeXpdMqfA, (T)((object)list[i])))
					{
						this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.RemoveAt(j);
					}
				}
			}
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000A9334 File Offset: 0x000A7534
		internal override void RemoveDelegateOrAllDelegatesFromAnObject(object obj)
		{
			for (int i = this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count - 1; i >= 0; i--)
			{
				Delegate @delegate = SafeDelegate<T>.BrVFQobSCQCDShjUTojWLCbcTqfKA(obj, (Delegate)((object)this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i].jNnGJKHNSsiPYfmiTSLkeXpdMqfA));
				if (SafeDelegate<T>.HuhvXggQWjpymUKOyvjDrXhYvuQv(@delegate) == 0)
				{
					this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.RemoveAt(i);
				}
				else
				{
					this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i] = new SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA((T)((object)@delegate));
				}
			}
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x0002F9CF File Offset: 0x0002DBCF
		internal override void Clear()
		{
			this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Clear();
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000A93A8 File Offset: 0x000A75A8
		protected void Invoke(Action<object, T> invokeCallback)
		{
			if (invokeCallback == null)
			{
				throw new ArgumentNullException("invokeCallback");
			}
			int count = this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count;
			if (count == 0)
			{
				return;
			}
			this.gdIdGdWUGsUeFnRATBnedyFqRWJtA.Clear();
			for (int i = 0; i < count; i++)
			{
				this.gdIdGdWUGsUeFnRATBnedyFqRWJtA.Add(this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i]);
			}
			List<int> list = null;
			for (int j = 0; j < count; j++)
			{
				SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA gmEGweOJFZEKafaXpjXjhuEEfAZpA = this.gdIdGdWUGsUeFnRATBnedyFqRWJtA[j];
				if (gmEGweOJFZEKafaXpjXjhuEEfAZpA.AaNDdcLLxYksWaHfbrFRwuzACZAB && gmEGweOJFZEKafaXpjXjhuEEfAZpA.KYEcaGbDMfrkJardvlaqcAGwpFhyA())
				{
					if (list == null)
					{
						list = TempListPool.Get<int>();
					}
					list.Add(j);
				}
				else
				{
					try
					{
						invokeCallback.Invoke(this, gmEGweOJFZEKafaXpjXjhuEEfAZpA.jNnGJKHNSsiPYfmiTSLkeXpdMqfA);
					}
					catch (Exception ex)
					{
						if (this.TiTssjIWXlTUPwQzMOHvzXbdFAtS != null)
						{
							this.TiTssjIWXlTUPwQzMOHvzXbdFAtS.Invoke(ex);
						}
						else if (ex.InnerException != null)
						{
							Logger.LogError(ex.InnerException, true);
						}
						if (list == null)
						{
							list = TempListPool.Get<int>();
						}
						list.Add(j);
					}
				}
			}
			if (list != null)
			{
				for (int k = list.Count - 1; k >= 0; k--)
				{
					this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.RemoveAt(list[k]);
				}
				TempListPool.Return<int>(list);
			}
			if (count > 0)
			{
				this.gdIdGdWUGsUeFnRATBnedyFqRWJtA.Clear();
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000A94EC File Offset: 0x000A76EC
		protected T GetCombinedDelegate()
		{
			if (this.psDYTJgkqBkPAUWrjlfEGcAjNTHV == null)
			{
				return default(T);
			}
			T t = default(T);
			for (int i = 0; i < this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count; i++)
			{
				T jNnGJKHNSsiPYfmiTSLkeXpdMqfA = this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i].jNnGJKHNSsiPYfmiTSLkeXpdMqfA;
				if (t == null)
				{
					t = jNnGJKHNSsiPYfmiTSLkeXpdMqfA;
				}
				else
				{
					try
					{
						t = (T)((object)Delegate.Combine((Delegate)((object)t), (Delegate)((object)jNnGJKHNSsiPYfmiTSLkeXpdMqfA)));
					}
					catch
					{
					}
				}
			}
			return t;
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x0002F9DC File Offset: 0x0002DBDC
		private bool oirkpidGrGGBVBwILhlOiBoRmAJx(T A_1)
		{
			return this.oduEuuzBeozCZJTpbQBXwPaWLmhB(A_1) >= 0;
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000A9580 File Offset: 0x000A7780
		private int oduEuuzBeozCZJTpbQBXwPaWLmhB(T A_1)
		{
			int count = this.psDYTJgkqBkPAUWrjlfEGcAjNTHV.Count;
			for (int i = 0; i < count; i++)
			{
				if (EqualityComparer<T>.Default.Equals(this.psDYTJgkqBkPAUWrjlfEGcAjNTHV[i].jNnGJKHNSsiPYfmiTSLkeXpdMqfA, A_1))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000A95C8 File Offset: 0x000A77C8
		private static Delegate BrVFQobSCQCDShjUTojWLCbcTqfKA(object A_0, Delegate A_1)
		{
			if (A_1 == null || A_0 == null)
			{
				return A_1;
			}
			if (A_0 is Delegate)
			{
				return SafeDelegate<T>.BrVFQobSCQCDShjUTojWLCbcTqfKA((Delegate)A_0, A_1);
			}
			try
			{
				Delegate[] invocationList = A_1.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					if (invocationList[i].Target == A_0 || ReflectionTools.GetMethodInfo(invocationList[i]) == A_0)
					{
						if (A_1 == null)
						{
							return A_1;
						}
						A_1 = Delegate.RemoveAll(A_1, invocationList[i]);
					}
				}
			}
			catch (Exception ex)
			{
				string text = "Exception caught while removing delegates from list (1):\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
			return A_1;
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000A9664 File Offset: 0x000A7864
		private static Delegate BrVFQobSCQCDShjUTojWLCbcTqfKA(Delegate A_0, Delegate A_1)
		{
			if (A_0 == null || A_1 == null)
			{
				return A_1;
			}
			if (A_0.GetType() != A_0.GetType())
			{
				return A_1;
			}
			try
			{
				Delegate[] invocationList = A_0.GetInvocationList();
				Delegate[] invocationList2 = A_1.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					object methodInfo = ReflectionTools.GetMethodInfo(invocationList[i]);
					foreach (Delegate @delegate in invocationList2)
					{
						object methodInfo2 = ReflectionTools.GetMethodInfo(@delegate);
						if (methodInfo == methodInfo2)
						{
							if (A_1 == null)
							{
								return A_1;
							}
							A_1 = Delegate.RemoveAll(A_1, @delegate);
						}
					}
				}
			}
			catch (Exception ex)
			{
				string text = "Exception caught while removing delegates from list (2):\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
			return A_1;
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000A9720 File Offset: 0x000A7920
		private static int HuhvXggQWjpymUKOyvjDrXhYvuQv(Delegate A_0)
		{
			if (A_0 == null)
			{
				return 0;
			}
			Delegate[] invocationList = A_0.GetInvocationList();
			if (invocationList == null)
			{
				return 0;
			}
			return invocationList.Length;
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000A9744 File Offset: 0x000A7944
		private static List<Delegate> ZENeeQLYfdBcCEFJBRntebMLaZar(Delegate A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			Delegate[] invocationList = ((Delegate)A_0).GetInvocationList();
			if (invocationList == null)
			{
				return null;
			}
			List<Delegate> list = new List<Delegate>(invocationList.Length);
			for (int i = 0; i < invocationList.Length; i++)
			{
				list.Add(invocationList[i]);
			}
			return list;
		}

		// Token: 0x04001A73 RID: 6771
		private Action<Exception> TiTssjIWXlTUPwQzMOHvzXbdFAtS;

		// Token: 0x04001A74 RID: 6772
		private readonly List<SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA> psDYTJgkqBkPAUWrjlfEGcAjNTHV;

		// Token: 0x04001A75 RID: 6773
		private readonly List<SafeDelegate<T>.GmEGweOJFZEKafaXpjXjhuEEfAZpA> gdIdGdWUGsUeFnRATBnedyFqRWJtA;

		// Token: 0x0200044B RID: 1099
		private class GmEGweOJFZEKafaXpjXjhuEEfAZpA
		{
			// Token: 0x06002B75 RID: 11125 RVA: 0x000A9788 File Offset: 0x000A7988
			public GmEGweOJFZEKafaXpjXjhuEEfAZpA(\u0001 A_1)
			{
				this.jNnGJKHNSsiPYfmiTSLkeXpdMqfA = A_1;
				this.VZYIYEXtxwuCcbyIvjnMiefmaupr = ((Delegate)((object)A_1)).Target;
				try
				{
					this.ToRCdgKpeLWpWgvOMMpDuwvCwMaX = ReflectionTools.GetMethodInfo((Delegate)((object)A_1));
				}
				catch
				{
					this.ToRCdgKpeLWpWgvOMMpDuwvCwMaX = null;
				}
				this.AaNDdcLLxYksWaHfbrFRwuzACZAB = this.VZYIYEXtxwuCcbyIvjnMiefmaupr != null && this.VZYIYEXtxwuCcbyIvjnMiefmaupr is Object;
			}

			// Token: 0x06002B76 RID: 11126 RVA: 0x0002F9EB File Offset: 0x0002DBEB
			public GmEGweOJFZEKafaXpjXjhuEEfAZpA(SafeDelegate<\u0001>.GmEGweOJFZEKafaXpjXjhuEEfAZpA A_1)
				: this(MiscTools.Clone(A_1.jNnGJKHNSsiPYfmiTSLkeXpdMqfA) as \u0001)
			{
			}

			// Token: 0x06002B77 RID: 11127 RVA: 0x0002FA0D File Offset: 0x0002DC0D
			public bool KYEcaGbDMfrkJardvlaqcAGwpFhyA()
			{
				return this.VZYIYEXtxwuCcbyIvjnMiefmaupr == null || (this.VZYIYEXtxwuCcbyIvjnMiefmaupr is Object && (Object)this.VZYIYEXtxwuCcbyIvjnMiefmaupr == null);
			}

			// Token: 0x04001A76 RID: 6774
			public readonly \u0001 jNnGJKHNSsiPYfmiTSLkeXpdMqfA;

			// Token: 0x04001A77 RID: 6775
			public readonly object VZYIYEXtxwuCcbyIvjnMiefmaupr;

			// Token: 0x04001A78 RID: 6776
			public readonly object ToRCdgKpeLWpWgvOMMpDuwvCwMaX;

			// Token: 0x04001A79 RID: 6777
			public readonly bool AaNDdcLLxYksWaHfbrFRwuzACZAB;
		}
	}
}

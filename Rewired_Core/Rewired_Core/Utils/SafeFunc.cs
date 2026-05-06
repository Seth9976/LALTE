using System;

namespace Rewired.Utils
{
	// Token: 0x0200044F RID: 1103
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class SafeFunc<T, TResult> : SafeDelegate<Func<T, TResult>>
	{
		// Token: 0x06002B99 RID: 11161 RVA: 0x0002FBCB File Offset: 0x0002DDCB
		public SafeFunc()
		{
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x0002FBD3 File Offset: 0x0002DDD3
		public SafeFunc(Action<Exception> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x0002FBDC File Offset: 0x0002DDDC
		protected SafeFunc(SafeFunc<T, TResult> A_1)
			: base(A_1)
		{
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x000A995C File Offset: 0x000A7B5C
		public TResult Invoke(T arg0)
		{
			this.hOKERRcToafmbyWXIjufGhVpqHeYA = arg0;
			TResult tresult;
			try
			{
				base.Invoke(SafeFunc<T, TResult>.invokeDelegate);
				tresult = this.yrBrMGMfjCjVxaNOJyJYhmeWErPS;
			}
			catch
			{
				Logger.LogError("Error invoking SafeFunc base class.");
				tresult = default(TResult);
			}
			finally
			{
				this.hOKERRcToafmbyWXIjufGhVpqHeYA = default(T);
				this.yrBrMGMfjCjVxaNOJyJYhmeWErPS = default(TResult);
			}
			return tresult;
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x0002FBE5 File Offset: 0x0002DDE5
		public override object Clone()
		{
			return new SafeFunc<T, TResult>(this);
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0002FBED File Offset: 0x0002DDED
		private static Action<object, Func<T, TResult>> invokeDelegate
		{
			get
			{
				Action<object, Func<T, TResult>> action;
				if ((action = SafeFunc<T, TResult>.lMmGGKGuaoIYZcbYxlvdnEALtesI) == null)
				{
					action = (SafeFunc<T, TResult>.lMmGGKGuaoIYZcbYxlvdnEALtesI = new Action<object, Func<T, TResult>>(SafeFunc<T, TResult>.ZsgrRNXzBHOoVFlnMbyITGSaFCpu));
				}
				return action;
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000A99D4 File Offset: 0x000A7BD4
		private static void ZsgrRNXzBHOoVFlnMbyITGSaFCpu(object A_0, Func<T, TResult> A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			SafeFunc<T, TResult> safeFunc = A_0 as SafeFunc<T, TResult>;
			if (safeFunc == null)
			{
				return;
			}
			safeFunc.yrBrMGMfjCjVxaNOJyJYhmeWErPS = A_1.Invoke(safeFunc.hOKERRcToafmbyWXIjufGhVpqHeYA);
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x0002FC0A File Offset: 0x0002DE0A
		public static SafeFunc<T, TResult>operator +(SafeFunc<T, TResult> eventList, Func<T, TResult> func)
		{
			if (eventList == null)
			{
				eventList = new SafeFunc<T, TResult>();
			}
			eventList.AddDelegate(func);
			return eventList;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x0002FC1E File Offset: 0x0002DE1E
		public static SafeFunc<T, TResult>operator -(SafeFunc<T, TResult> eventList, Func<T, TResult> func)
		{
			if (eventList == null)
			{
				return null;
			}
			eventList.RemoveDelegate(func);
			return eventList;
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x0002FC2D File Offset: 0x0002DE2D
		public static implicit operator Func<T, TResult>(SafeFunc<T, TResult> obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.GetCombinedDelegate();
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x0002FC3A File Offset: 0x0002DE3A
		public static implicit operator SafeFunc<T, TResult>(Func<T, TResult> obj)
		{
			if (obj == null)
			{
				return null;
			}
			SafeFunc<T, TResult> safeFunc = new SafeFunc<T, TResult>();
			safeFunc.AddDelegate(obj);
			return safeFunc;
		}

		// Token: 0x04001A80 RID: 6784
		private T hOKERRcToafmbyWXIjufGhVpqHeYA;

		// Token: 0x04001A81 RID: 6785
		private TResult yrBrMGMfjCjVxaNOJyJYhmeWErPS;

		// Token: 0x04001A82 RID: 6786
		private static Action<object, Func<T, TResult>> lMmGGKGuaoIYZcbYxlvdnEALtesI;
	}
}

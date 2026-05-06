using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;
using Valve.Steamworks;

// Token: 0x02000012 RID: 18
public class SGSteamCallback
{
	// Token: 0x0400002A RID: 42
	private const ulong InvalidSteamApiHandle = 0UL;

	// Token: 0x0200021B RID: 539
	public abstract class CCallbackImpl<T> : SGSteamCallback.CCallbackBase<T>
	{
		// Token: 0x06001066 RID: 4198 RVA: 0x000304EE File Offset: 0x0002E6EE
		internal CCallbackImpl(int nCallbackID)
			: base(nCallbackID)
		{
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x000304F7 File Offset: 0x0002E6F7
		protected override bool RunCallResult(IntPtr pvParam, bool bIOFailure, ulong hSteamAPICall)
		{
			this.Run(pvParam);
			return false;
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00030501 File Offset: 0x0002E701
		public void SetGameServerFlag()
		{
			base.m_nCallbackFlags |= 2;
		}
	}

	// Token: 0x0200021C RID: 540
	public sealed class CCallResult<T> : SGSteamCallback.CCallbackBase<T>
	{
		// Token: 0x06001069 RID: 4201 RVA: 0x00030512 File Offset: 0x0002E712
		public static SGSteamCallback.CCallResult<T> Create(int nCallbackID, SGSteamCallback.CCallResult<T>.CallbackResultFunc hFunction = null)
		{
			return new SGSteamCallback.CCallResult<T>(nCallbackID, hFunction);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600106A RID: 4202 RVA: 0x0003051C File Offset: 0x0002E71C
		// (remove) Token: 0x0600106B RID: 4203 RVA: 0x00030554 File Offset: 0x0002E754
		private event SGSteamCallback.CCallResult<T>.CallbackResultFunc m_Func;

		// Token: 0x0600106C RID: 4204 RVA: 0x00030589 File Offset: 0x0002E789
		private CCallResult(int nCallbackID, SGSteamCallback.CCallResult<T>.CallbackResultFunc hFunction)
			: base(nCallbackID)
		{
			this.m_Func = hFunction;
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0003059C File Offset: 0x0002E79C
		public bool Set(ulong nAPICall, SGSteamCallback.CCallResult<T>.CallbackResultFunc hFunction = null)
		{
			if (hFunction != null)
			{
				this.m_Func = hFunction;
			}
			if (this.m_Func == null)
			{
				return false;
			}
			this.Cancel();
			this.m_hAPICall = nAPICall;
			if (this.m_hAPICall != 0UL)
			{
				base.OnRegister();
				SteamAPI.SteamAPI_RegisterCallResult(this.m_hCCallbackBaseUnmanagedInstance.AddrOfPinnedObject(), this.m_hAPICall);
			}
			return this.m_hAPICall > 0UL;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x000305F8 File Offset: 0x0002E7F8
		public bool IsActive()
		{
			return this.m_hAPICall > 0UL;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00030604 File Offset: 0x0002E804
		public void Cancel()
		{
			if (this.m_hAPICall != 0UL)
			{
				base.OnUnregister();
				SteamAPI.SteamAPI_UnregisterCallResult(this.m_hCCallbackBaseUnmanagedInstance.AddrOfPinnedObject(), this.m_hAPICall);
				this.m_hAPICall = 0UL;
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00030632 File Offset: 0x0002E832
		public void SetGameServerFlag()
		{
			base.m_nCallbackFlags |= 2;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00030643 File Offset: 0x0002E843
		protected override void Run(IntPtr pvParam)
		{
			this.RunCallResult(pvParam, false, this.m_hAPICall);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00030654 File Offset: 0x0002E854
		protected override bool RunCallResult(IntPtr pvParam, bool bIOFailure, ulong hSteamAPICall)
		{
			if (this.m_hAPICall == hSteamAPICall)
			{
				this.m_hAPICall = 0UL;
				try
				{
					this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))), bIOFailure);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000306B4 File Offset: 0x0002E8B4
		protected override void Internal_Destructor()
		{
			this.Cancel();
		}

		// Token: 0x04000B68 RID: 2920
		private ulong m_hAPICall;

		// Token: 0x020002B4 RID: 692
		// (Invoke) Token: 0x06001347 RID: 4935
		public delegate void CallbackResultFunc(T param, bool bIOFailure);
	}

	// Token: 0x0200021D RID: 541
	public sealed class CCallback<T> : SGSteamCallback.CCallbackImpl<T>
	{
		// Token: 0x06001074 RID: 4212 RVA: 0x000306BC File Offset: 0x0002E8BC
		public static SGSteamCallback.CCallback<T> Create(int nCallbackID, SGSteamCallback.CCallback<T>.CallbackFunc hFunction)
		{
			return new SGSteamCallback.CCallback<T>(nCallbackID, hFunction);
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001075 RID: 4213 RVA: 0x000306C8 File Offset: 0x0002E8C8
		// (remove) Token: 0x06001076 RID: 4214 RVA: 0x00030700 File Offset: 0x0002E900
		private event SGSteamCallback.CCallback<T>.CallbackFunc m_Func;

		// Token: 0x06001077 RID: 4215 RVA: 0x00030735 File Offset: 0x0002E935
		private CCallback(int nCallbackID, SGSteamCallback.CCallback<T>.CallbackFunc hFunction)
			: base(nCallbackID)
		{
			this.Register(hFunction);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00030746 File Offset: 0x0002E946
		public bool Register(SGSteamCallback.CCallback<T>.CallbackFunc hFunction)
		{
			if (hFunction == null)
			{
				return false;
			}
			this.Unregister();
			this.m_Func = hFunction;
			SteamAPI.RegisterCallback(this.m_hCCallbackBaseUnmanagedInstance.AddrOfPinnedObject(), base.m_iCallback);
			if ((base.m_nCallbackFlags & 1) != 0)
			{
				base.OnRegister();
			}
			return true;
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00030781 File Offset: 0x0002E981
		public void Unregister()
		{
			if ((base.m_nCallbackFlags & 1) != 0)
			{
				SteamAPI.UnregisterCallback(this.m_hCCallbackBaseUnmanagedInstance.AddrOfPinnedObject());
				base.OnUnregister();
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x000307A4 File Offset: 0x0002E9A4
		protected override void Run(IntPtr pvParam)
		{
			try
			{
				this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))));
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
			}
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000307F0 File Offset: 0x0002E9F0
		protected override void Internal_Destructor()
		{
			this.Unregister();
		}

		// Token: 0x020002B5 RID: 693
		// (Invoke) Token: 0x0600134B RID: 4939
		public delegate void CallbackFunc(T param);
	}

	// Token: 0x0200021E RID: 542
	public abstract class CCallbackBase<T> : IDisposable
	{
		// Token: 0x0600107C RID: 4220 RVA: 0x000307F8 File Offset: 0x0002E9F8
		public void OnRegister()
		{
			SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances.Add(this);
			this.m_bIsRegistered = true;
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0003080C File Offset: 0x0002EA0C
		public void OnUnregister()
		{
			if (this.m_bIsRegistered)
			{
				SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances.Remove(this);
				this.m_bIsRegistered = false;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00030829 File Offset: 0x0002EA29
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x00030836 File Offset: 0x0002EA36
		protected int m_iCallback
		{
			get
			{
				return this.m_hCCallbackBase_Interop.m_iCallback;
			}
			set
			{
				this.m_hCCallbackBase_Interop.m_iCallback = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00030844 File Offset: 0x0002EA44
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x00030851 File Offset: 0x0002EA51
		protected byte m_nCallbackFlags
		{
			get
			{
				return this.m_hCCallbackBase_Interop.m_nCallbackFlags;
			}
			set
			{
				this.m_hCCallbackBase_Interop.m_nCallbackFlags = value;
			}
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00030860 File Offset: 0x0002EA60
		internal CCallbackBase(int nCallbackID)
		{
			this.m_hCCallbackBase_Interop = new SGSteamCallback.CCallbackBase_Interop();
			this.m_hCCallbackBase_Interop.m_iCallback = nCallbackID;
			this.m_hVirtualTableManaged = default(SGSteamCallback.CCallbackBase_InteropVirtualTable);
			this.m_hVirtualTableManaged.m_hRun = new SGSteamCallback.CCallbackBase_InteropVirtualTable.RunCallback(SGSteamCallback.CCallbackBase<T>.Run_Internal_Static);
			this.m_hVirtualTableManaged.m_hRunCallResult = new SGSteamCallback.CCallbackBase_InteropVirtualTable.RunCallbackResult(SGSteamCallback.CCallbackBase<T>.RunCallResult_Internal_Static);
			this.m_hVirtualTableManaged.m_hGetCallbackSizeBytes = new SGSteamCallback.CCallbackBase_InteropVirtualTable.GetCallbackSizeBytesCallback(SGSteamCallback.CCallbackBase<T>.GetCallbackSizeBytes);
			this.m_hCCallbackBase_Interop.m_pVirtualTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SGSteamCallback.CCallbackBase_InteropVirtualTable)));
			Marshal.StructureToPtr<SGSteamCallback.CCallbackBase_InteropVirtualTable>(this.m_hVirtualTableManaged, this.m_hCCallbackBase_Interop.m_pVirtualTable, false);
			this.m_hCCallbackBaseUnmanagedInstance = GCHandle.Alloc(this.m_hCCallbackBase_Interop, GCHandleType.Pinned);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00030924 File Offset: 0x0002EB24
		~CCallbackBase()
		{
			this.Dispose();
		}

		// Token: 0x06001084 RID: 4228
		protected abstract void Run(IntPtr pvParam);

		// Token: 0x06001085 RID: 4229
		protected abstract bool RunCallResult(IntPtr pvParam, bool bFailed, ulong hSteamAPICall);

		// Token: 0x06001086 RID: 4230 RVA: 0x00030950 File Offset: 0x0002EB50
		[MonoPInvokeCallback(typeof(UserStatsReceived_t))]
		[MonoPInvokeCallback(typeof(UserAchievementStored_t))]
		[MonoPInvokeCallback(typeof(GameOverlayActivated_t))]
		private static void Run_Internal_Static(IntPtr thisPtr, IntPtr pvParam)
		{
			int i = 0;
			int count = SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances.Count;
			while (i < count)
			{
				SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances[i].Run(pvParam);
				i++;
			}
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00030988 File Offset: 0x0002EB88
		[MonoPInvokeCallback(typeof(UserStatsReceived_t))]
		[MonoPInvokeCallback(typeof(UserAchievementStored_t))]
		[MonoPInvokeCallback(typeof(GameOverlayActivated_t))]
		private static void RunCallResult_Internal_Static(IntPtr thisPtr, IntPtr pvParam, bool bIOFailure, ulong hSteamAPICall)
		{
			int i = 0;
			int count = SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances.Count;
			while (i < count)
			{
				if (SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances[i].RunCallResult(pvParam, bIOFailure, hSteamAPICall))
				{
					SGSteamCallback.CCallbackBase<T>.l_hRegisteredInstances.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000309CE File Offset: 0x0002EBCE
		[MonoPInvokeCallback(typeof(UserStatsReceived_t))]
		[MonoPInvokeCallback(typeof(UserAchievementStored_t))]
		[MonoPInvokeCallback(typeof(GameOverlayActivated_t))]
		private static int GetCallbackSizeBytes(IntPtr thisPtr)
		{
			return Marshal.SizeOf(typeof(T));
		}

		// Token: 0x06001089 RID: 4233
		protected abstract void Internal_Destructor();

		// Token: 0x0600108A RID: 4234 RVA: 0x000309E0 File Offset: 0x0002EBE0
		public void Dispose()
		{
			if (this.m_bIsRegistered)
			{
				this.OnUnregister();
			}
			if (this.m_hCCallbackBase_Interop == null)
			{
				return;
			}
			GC.SuppressFinalize(this);
			this.Internal_Destructor();
			if (this.m_hCCallbackBase_Interop.m_pVirtualTable != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_hCCallbackBase_Interop.m_pVirtualTable);
				this.m_hCCallbackBase_Interop.m_pVirtualTable = IntPtr.Zero;
			}
			if (this.m_hCCallbackBaseUnmanagedInstance.IsAllocated)
			{
				this.m_hCCallbackBaseUnmanagedInstance.Free();
			}
			this.m_hCCallbackBase_Interop = null;
		}

		// Token: 0x04000B6B RID: 2923
		private static List<SGSteamCallback.CCallbackBase<T>> l_hRegisteredInstances = new List<SGSteamCallback.CCallbackBase<T>>(8);

		// Token: 0x04000B6C RID: 2924
		public const byte k_ECallbackFlagsRegistered = 1;

		// Token: 0x04000B6D RID: 2925
		public const byte k_ECallbackFlagsGameServer = 2;

		// Token: 0x04000B6E RID: 2926
		private static readonly int TypeSize = Marshal.SizeOf(typeof(T));

		// Token: 0x04000B6F RID: 2927
		protected GCHandle m_hCCallbackBaseUnmanagedInstance;

		// Token: 0x04000B70 RID: 2928
		private SGSteamCallback.CCallbackBase_InteropVirtualTable m_hVirtualTableManaged;

		// Token: 0x04000B71 RID: 2929
		private SGSteamCallback.CCallbackBase_Interop m_hCCallbackBase_Interop;

		// Token: 0x04000B72 RID: 2930
		private bool m_bIsRegistered;
	}

	// Token: 0x0200021F RID: 543
	[StructLayout(LayoutKind.Sequential)]
	protected internal class CCallbackBase_Interop
	{
		// Token: 0x04000B73 RID: 2931
		public IntPtr m_pVirtualTable;

		// Token: 0x04000B74 RID: 2932
		public byte m_nCallbackFlags;

		// Token: 0x04000B75 RID: 2933
		public int m_iCallback;
	}

	// Token: 0x02000220 RID: 544
	protected internal struct CCallbackBase_InteropVirtualTable
	{
		// Token: 0x04000B76 RID: 2934
		private const CallingConvention cc = CallingConvention.ThisCall;

		// Token: 0x04000B77 RID: 2935
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public SGSteamCallback.CCallbackBase_InteropVirtualTable.RunCallbackResult m_hRunCallResult;

		// Token: 0x04000B78 RID: 2936
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public SGSteamCallback.CCallbackBase_InteropVirtualTable.RunCallback m_hRun;

		// Token: 0x04000B79 RID: 2937
		[MarshalAs(UnmanagedType.FunctionPtr)]
		public SGSteamCallback.CCallbackBase_InteropVirtualTable.GetCallbackSizeBytesCallback m_hGetCallbackSizeBytes;

		// Token: 0x020002B6 RID: 694
		// (Invoke) Token: 0x0600134F RID: 4943
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void RunCallback(IntPtr thisPtr, IntPtr pvParam);

		// Token: 0x020002B7 RID: 695
		// (Invoke) Token: 0x06001353 RID: 4947
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void RunCallbackResult(IntPtr thisPtr, IntPtr pvParam, [MarshalAs(UnmanagedType.I1)] bool bIOFailure, ulong hSteamAPICall);

		// Token: 0x020002B8 RID: 696
		// (Invoke) Token: 0x06001357 RID: 4951
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate int GetCallbackSizeBytesCallback(IntPtr thisPtr);
	}
}

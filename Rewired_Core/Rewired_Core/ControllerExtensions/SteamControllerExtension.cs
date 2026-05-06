using System;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ControllerExtensions
{
	// Token: 0x020003D3 RID: 979
	[CustomObfuscation(rename = false)]
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	internal class SteamControllerExtension : Controller.Extension
	{
		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x00023228 File Offset: 0x00021428
		private Joystick joystick
		{
			get
			{
				return base.GetController<Joystick>();
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x0002A9B5 File Offset: 0x00028BB5
		internal ISteamControllerInternal internalController
		{
			get
			{
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA;
			}
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x0002A9C2 File Offset: 0x00028BC2
		internal SteamControllerExtension(ISteamControllerInternal A_1)
			: base(new SteamControllerExtension.uRspqdTMufTOZBRdjdfyUiiEswMe(A_1))
		{
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x0002A9D6 File Offset: 0x00028BD6
		private SteamControllerExtension(SteamControllerExtension A_1)
			: base(A_1)
		{
			this.ghcFXaeluEzFoqotslqiBdlfTausB();
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x0002A9E5 File Offset: 0x00028BE5
		public ulong GetActionSetHandle(string actionSetName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0UL;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetActionSetHandle(ref actionSetName);
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x0002AA15 File Offset: 0x00028C15
		public ulong GetAnalogActionHandle(string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0UL;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionHandle(ref actionName);
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x0002AA45 File Offset: 0x00028C45
		public ulong GetDigitalActionHandle(string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0UL;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionHandle(ref actionName);
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x0002AA75 File Offset: 0x00028C75
		public string GetActionSetName(ulong actionSetHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return string.Empty;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetActionSetName(actionSetHandle);
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0002AAA7 File Offset: 0x00028CA7
		public string GetAnalogActionName(ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return string.Empty;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionName(actionHandle);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x0002AAD9 File Offset: 0x00028CD9
		public string GetDigitalActionName(ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return string.Empty;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionName(actionHandle);
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x0002AB0B File Offset: 0x00028D0B
		public Vector2 GetAnalogActionValue(string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector2.zero;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionValue(ref actionName);
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x0002AB3E File Offset: 0x00028D3E
		public Vector2 GetAnalogActionValue(ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return Vector2.zero;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionValue(actionHandle);
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x0002AB70 File Offset: 0x00028D70
		public bool GetDigitalActionValue(string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionValue(ref actionName);
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x0002AB9F File Offset: 0x00028D9F
		public bool GetDigitalActionValue(ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionValue(actionHandle);
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x0002ABCD File Offset: 0x00028DCD
		public bool SetActiveActionSet(ulong actionSetHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.SetActiveActionSet(actionSetHandle);
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0002ABFB File Offset: 0x00028DFB
		public bool SetActiveActionSet(string actionSetName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return false;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.SetActiveActionSet(ref actionSetName);
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0002AC2A File Offset: 0x00028E2A
		public ulong GetActiveActionSetHandle()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return 0UL;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetActiveActionSetHandle();
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0002AC58 File Offset: 0x00028E58
		public string GetActiveActionSetName()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return string.Empty;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetActiveActionSetName();
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0002AC89 File Offset: 0x00028E89
		public void ShowBindingPanel()
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.ShowBindingPanel();
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0002ACB5 File Offset: 0x00028EB5
		public void SetHapticPulse(SteamControllerPadType targePad, float durationSeconds)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.SetHapticPulse(targePad, durationSeconds);
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0002ACE3 File Offset: 0x00028EE3
		public void SetHapticPulse(SteamControllerPadType targePad, ushort durationMicroSeconds)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return;
			}
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.SetHapticPulse(targePad, durationMicroSeconds);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x0002AD11 File Offset: 0x00028F11
		public IList<SteamControllerActionOrigin> GetDigitalActionOrigins(string actionSetName, string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return EmptyObjects<SteamControllerActionOrigin>.EmptyReadOnlyIListT;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionOrigins(ref actionSetName, ref actionName);
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x0002AD46 File Offset: 0x00028F46
		public IList<SteamControllerActionOrigin> GetDigitalActionOrigins(ulong actionSetHandle, ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return EmptyObjects<SteamControllerActionOrigin>.EmptyReadOnlyIListT;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetDigitalActionOrigins(actionSetHandle, actionHandle);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x0002AD79 File Offset: 0x00028F79
		public IList<SteamControllerActionOrigin> GetAnalogActionOrigins(string actionSetName, string actionName)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return EmptyObjects<SteamControllerActionOrigin>.EmptyReadOnlyIListT;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionOrigins(ref actionSetName, ref actionName);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x0002ADAE File Offset: 0x00028FAE
		public IList<SteamControllerActionOrigin> GetAnalogActionOrigins(ulong actionSetHandle, ulong actionHandle)
		{
			if (ReInput._id != this._reInputId)
			{
				ReInput.CheckInitialized(this._reInputId);
				return EmptyObjects<SteamControllerActionOrigin>.EmptyReadOnlyIListT;
			}
			return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA.GetAnalogActionOrigins(actionSetHandle, actionHandle);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal override void UpdateData(UpdateLoopType updateLoop)
		{
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x0002ADE1 File Offset: 0x00028FE1
		internal override void SourceUpdated(IControllerExtensionSource source)
		{
			this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA = source as SteamControllerExtension.uRspqdTMufTOZBRdjdfyUiiEswMe;
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x0002ADEF File Offset: 0x00028FEF
		internal override Controller.Extension Clone()
		{
			return new SteamControllerExtension(this);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x00011D31 File Offset: 0x0000FF31
		private void ghcFXaeluEzFoqotslqiBdlfTausB()
		{
		}

		// Token: 0x0400186C RID: 6252
		private SteamControllerExtension.uRspqdTMufTOZBRdjdfyUiiEswMe uzgwjpLnNgibHHMgpFXRrWZLSxeDA;

		// Token: 0x020003D4 RID: 980
		private class uRspqdTMufTOZBRdjdfyUiiEswMe : IControllerExtensionSource
		{
			// Token: 0x06002679 RID: 9849 RVA: 0x0002ADF7 File Offset: 0x00028FF7
			public uRspqdTMufTOZBRdjdfyUiiEswMe(ISteamControllerInternal A_1)
			{
				this.nrnfIhXOwhgtNbIHIcBzHsLCYuXmA = A_1;
			}

			// Token: 0x0400186D RID: 6253
			public readonly ISteamControllerInternal nrnfIhXOwhgtNbIHIcBzHsLCYuXmA;
		}
	}
}

using System;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003F8 RID: 1016
	[DisallowMultipleComponent]
	[AddComponentMenu("Rewired/Touch Controller")]
	[RequireComponent(typeof(RectTransform))]
	[Serializable]
	public sealed class TouchController : CustomController
	{
		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x0002C96E File Offset: 0x0002AB6E
		// (set) Token: 0x06002833 RID: 10291 RVA: 0x0002C976 File Offset: 0x0002AB76
		public bool disableMouseInputWhenEnabled
		{
			get
			{
				return this._disableMouseInputWhenEnabled;
			}
			set
			{
				if (this._disableMouseInputWhenEnabled == value)
				{
					return;
				}
				this._disableMouseInputWhenEnabled = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x0002C98F File Offset: 0x0002AB8F
		// (set) Token: 0x06002835 RID: 10293 RVA: 0x0002C997 File Offset: 0x0002AB97
		public bool useCustomController
		{
			get
			{
				return this._useCustomController;
			}
			set
			{
				if (this._useCustomController == value)
				{
					return;
				}
				this._useCustomController = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
				if (value)
				{
					this.xAFdvqSZtViXggfQqGyCYQuknntq();
				}
			}
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x0002C9BA File Offset: 0x0002ABBA
		[CustomObfuscation(rename = false)]
		private TouchController()
		{
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x0002C9D0 File Offset: 0x0002ABD0
		[CustomObfuscation(rename = false)]
		internal override void OnDisable()
		{
			base.OnDisable();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (ReInput.isReady)
			{
				this.jKIDvqiJZmzFzvEkhUoesJgDcavFA(true);
			}
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x0002C9EF File Offset: 0x0002ABEF
		internal override bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			if (!base.OnInitialize())
			{
				return false;
			}
			if (ReInput.isReady)
			{
				this.UBfZgErNcZzbSfgfeaUmodxlcFcq = ReInput.controllers.Mouse.enabled;
				this.jKIDvqiJZmzFzvEkhUoesJgDcavFA(false);
			}
			return true;
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x0002C98F File Offset: 0x0002AB8F
		[CustomObfuscation(rename = false)]
		internal override bool GetUseCustomController()
		{
			return this._useCustomController;
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x0002CA1F File Offset: 0x0002AC1F
		[CustomObfuscation(rename = false)]
		internal override void SetUseCustomController(bool value)
		{
			this._useCustomController = value;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0002CA28 File Offset: 0x0002AC28
		private void jKIDvqiJZmzFzvEkhUoesJgDcavFA(bool A_1)
		{
			if (!this._disableMouseInputWhenEnabled)
			{
				return;
			}
			if (A_1)
			{
				ReInput.controllers.Mouse.enabled = this.UBfZgErNcZzbSfgfeaUmodxlcFcq;
				return;
			}
			ReInput.controllers.Mouse.enabled = false;
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x00011D31 File Offset: 0x0000FF31
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0002CA5C File Offset: 0x0002AC5C
		private bool xAFdvqSZtViXggfQqGyCYQuknntq()
		{
			if (ReInput.isReady)
			{
				return true;
			}
			Logger.LogError("Rewired is not initialized. You must have an enabled Rewired Input Manager in the scene if using a Touch Controller. Custom Controller support will be disabled on this Touch Controller.");
			this.SetUseCustomController(false);
			return false;
		}

		// Token: 0x04001904 RID: 6404
		[Tooltip("If true, disables mouse input when the Touch Controller script is enabled or GameObject is activated and re-enables mouse input when the script is disabled or GameObject is deactivated. This is useful for disabling Mouse Look controls when using touch controls in an FPS for example.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _disableMouseInputWhenEnabled = true;

		// Token: 0x04001905 RID: 6405
		[SerializeField]
		[Tooltip("If true, a Custom Controller will be populated with the data from this controller.")]
		[CustomObfuscation(rename = false)]
		private bool _useCustomController = true;

		// Token: 0x04001906 RID: 6406
		[NonSerialized]
		private bool UBfZgErNcZzbSfgfeaUmodxlcFcq;
	}
}

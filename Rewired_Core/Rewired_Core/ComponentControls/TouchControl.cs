using System;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003F7 RID: 1015
	[RequireComponent(typeof(RectTransform))]
	[DisallowMultipleComponent]
	[Serializable]
	public abstract class TouchControl : CustomControllerControl
	{
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0002C8B1 File Offset: 0x0002AAB1
		internal TouchController buKSRmvqJTWLOhTVCUjYADwxvujg
		{
			get
			{
				return base.fhBJpCGkvbjNTQwsvPMHZRTpQSfb() as TouchController;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0002C8BE File Offset: 0x0002AABE
		internal Canvas ocDWHOwGPKzWPsVuyyfuaghWHdaP
		{
			get
			{
				return this._canvas;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x000A3AFC File Offset: 0x000A1CFC
		internal RectTransform fVFAzEDorobIGrwcoBmzFiQpZqoQA
		{
			get
			{
				Canvas canvas = this.ocDWHOwGPKzWPsVuyyfuaghWHdaP;
				if (canvas == null)
				{
					return null;
				}
				return canvas.transform as RectTransform;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x000A3B28 File Offset: 0x000A1D28
		internal RectTransform qupOcaEKCfrbpCMvCZOOiHnZFwKEA
		{
			get
			{
				RectTransform rectTransform;
				if ((rectTransform = this.__rectTransform) == null)
				{
					rectTransform = (this.__rectTransform = base.GetComponent<RectTransform>());
				}
				return rectTransform;
			}
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x0002C8C6 File Offset: 0x0002AAC6
		[CustomObfuscation(rename = false)]
		internal TouchControl()
		{
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0002C8CE File Offset: 0x0002AACE
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(true, false);
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0002C8E8 File Offset: 0x0002AAE8
		[CustomObfuscation(rename = false)]
		internal override void OnCanvasGroupChanged()
		{
			base.OnCanvasGroupChanged();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(false, true);
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0002C902 File Offset: 0x0002AB02
		[CustomObfuscation(rename = false)]
		internal override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(false, true);
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x0002C91C File Offset: 0x0002AB1C
		internal override bool ldcnOdEgUArlYDiFmxNwkiulDLNn
		{
			get
			{
				return base.fhBJpCGkvbjNTQwsvPMHZRTpQSfb() as TouchController != null;
			}
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0002C92F File Offset: 0x0002AB2F
		internal override bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			return base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA() && this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(true, true);
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x0002C948 File Offset: 0x0002AB48
		internal override void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			base.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.aRllIYMilXOPuDjqGaVXHOTUhiQGb(true, true);
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0002BCC3 File Offset: 0x00029EC3
		[CustomObfuscation(rename = false)]
		internal override IComponentController FindController()
		{
			return UnityTools.GetComponentInSelfOrParents<CustomController>(base.transform);
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x0002C962 File Offset: 0x0002AB62
		[CustomObfuscation(rename = false)]
		internal override Type GetRequiredControllerType()
		{
			return typeof(TouchController);
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000A3B50 File Offset: 0x000A1D50
		private bool aRllIYMilXOPuDjqGaVXHOTUhiQGb(bool A_1, bool A_2)
		{
			this._canvas = UnityTools.GetComponentInSelfOrParents<Canvas>(base.gameObject);
			if (this._canvas == null)
			{
				if (A_1)
				{
					Logger.LogError("No Canvas was found. Touch controls must be a child of a Canvas.");
				}
				return false;
			}
			if (this._canvas.renderMode == RenderMode.WorldSpace)
			{
				if (A_2)
				{
					Logger.LogError("Touch controls cannot be used with a world space Canvas. Change the canvas render mode to screen space.");
				}
				return false;
			}
			return true;
		}

		// Token: 0x04001902 RID: 6402
		private Canvas _canvas;

		// Token: 0x04001903 RID: 6403
		private RectTransform __rectTransform;
	}
}

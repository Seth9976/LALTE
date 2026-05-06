using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.ComponentControls.Data;
using Rewired.Internal;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Rewired.ComponentControls
{
	// Token: 0x020003EE RID: 1006
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[AddComponentMenu("Rewired/Touch Button")]
	[DisallowMultipleComponent]
	[Serializable]
	public sealed class TouchButton : TouchInteractable
	{
		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060027A3 RID: 10147 RVA: 0x0002BE90 File Offset: 0x0002A090
		// (remove) Token: 0x060027A4 RID: 10148 RVA: 0x0002BE9E File Offset: 0x0002A09E
		public event UnityAction<float> AxisValueChangedEvent
		{
			add
			{
				this._onAxisValueChanged.AddListener(value);
			}
			remove
			{
				this._onAxisValueChanged.RemoveListener(value);
			}
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060027A5 RID: 10149 RVA: 0x0002BEAC File Offset: 0x0002A0AC
		// (remove) Token: 0x060027A6 RID: 10150 RVA: 0x0002BEBA File Offset: 0x0002A0BA
		public event UnityAction<bool> ButtonValueChangedEvent
		{
			add
			{
				this._onButtonValueChanged.AddListener(value);
			}
			remove
			{
				this._onButtonValueChanged.RemoveListener(value);
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060027A7 RID: 10151 RVA: 0x0002BEC8 File Offset: 0x0002A0C8
		// (remove) Token: 0x060027A8 RID: 10152 RVA: 0x0002BED6 File Offset: 0x0002A0D6
		public event UnityAction ButtonDownEvent
		{
			add
			{
				this._onButtonDown.AddListener(value);
			}
			remove
			{
				this._onButtonDown.RemoveListener(value);
			}
		}

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060027A9 RID: 10153 RVA: 0x0002BEE4 File Offset: 0x0002A0E4
		// (remove) Token: 0x060027AA RID: 10154 RVA: 0x0002BEF2 File Offset: 0x0002A0F2
		public event UnityAction ButtonUpEvent
		{
			add
			{
				this._onButtonUp.AddListener(value);
			}
			remove
			{
				this._onButtonUp.RemoveListener(value);
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x0002BF00 File Offset: 0x0002A100
		public CustomControllerElementTargetSetForFloat targetCustomControllerElement
		{
			get
			{
				return this._targetCustomControllerElement;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x0002BF08 File Offset: 0x0002A108
		// (set) Token: 0x060027AD RID: 10157 RVA: 0x0002BF10 File Offset: 0x0002A110
		public TouchButton.ButtonType buttonType
		{
			get
			{
				return this._buttonType;
			}
			set
			{
				if (this._buttonType == value)
				{
					return;
				}
				this._buttonType = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x0002BF29 File Offset: 0x0002A129
		// (set) Token: 0x060027AF RID: 10159 RVA: 0x0002BF31 File Offset: 0x0002A131
		public bool activateOnSwipeIn
		{
			get
			{
				return this._activateOnSwipeIn;
			}
			set
			{
				if (this._activateOnSwipeIn == value)
				{
					return;
				}
				this._activateOnSwipeIn = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x0002BF4A File Offset: 0x0002A14A
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x0002BF5C File Offset: 0x0002A15C
		public bool stayActiveOnSwipeOut
		{
			get
			{
				return this.CsFvrzoOUsGBkiSbXIWfxIiDTSAi() || this._stayActiveOnSwipeOut;
			}
			set
			{
				if (this._stayActiveOnSwipeOut == value)
				{
					return;
				}
				this._stayActiveOnSwipeOut = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x0002BF75 File Offset: 0x0002A175
		// (set) Token: 0x060027B3 RID: 10163 RVA: 0x0002BF7D File Offset: 0x0002A17D
		public bool useDigitalAxisSimulation
		{
			get
			{
				return this._useDigitalAxisSimulation;
			}
			set
			{
				if (this._useDigitalAxisSimulation == value)
				{
					return;
				}
				this._useDigitalAxisSimulation = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060027B4 RID: 10164 RVA: 0x0002BF96 File Offset: 0x0002A196
		// (set) Token: 0x060027B5 RID: 10165 RVA: 0x0002BF9E File Offset: 0x0002A19E
		public float digitalAxisGravity
		{
			get
			{
				return this._digitalAxisGravity;
			}
			set
			{
				if (this._digitalAxisGravity == value)
				{
					return;
				}
				this._digitalAxisGravity = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x0002BFB7 File Offset: 0x0002A1B7
		// (set) Token: 0x060027B7 RID: 10167 RVA: 0x0002BFBF File Offset: 0x0002A1BF
		public float digitalAxisSensitivity
		{
			get
			{
				return this._digitalAxisSensitivity;
			}
			set
			{
				if (this._digitalAxisSensitivity == value)
				{
					return;
				}
				this._digitalAxisSensitivity = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x0002BFD8 File Offset: 0x0002A1D8
		// (set) Token: 0x060027B9 RID: 10169 RVA: 0x0002BFE0 File Offset: 0x0002A1E0
		public TouchRegion touchRegion
		{
			get
			{
				return this._touchRegion;
			}
			set
			{
				if (this._touchRegion == value)
				{
					return;
				}
				this._touchRegion = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x0002BFFE File Offset: 0x0002A1FE
		// (set) Token: 0x060027BB RID: 10171 RVA: 0x0002C006 File Offset: 0x0002A206
		public bool useTouchRegionOnly
		{
			get
			{
				return this._useTouchRegionOnly;
			}
			set
			{
				if (this._useTouchRegionOnly == value)
				{
					return;
				}
				this._useTouchRegionOnly = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060027BC RID: 10172 RVA: 0x0002C01F File Offset: 0x0002A21F
		// (set) Token: 0x060027BD RID: 10173 RVA: 0x0002C027 File Offset: 0x0002A227
		public bool moveToTouchPosition
		{
			get
			{
				return this._moveToTouchPosition;
			}
			set
			{
				if (this._moveToTouchPosition == value)
				{
					return;
				}
				this._moveToTouchPosition = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x0002C040 File Offset: 0x0002A240
		// (set) Token: 0x060027BF RID: 10175 RVA: 0x0002C048 File Offset: 0x0002A248
		public bool returnOnRelease
		{
			get
			{
				return this._returnOnRelease;
			}
			set
			{
				if (this._returnOnRelease == value)
				{
					return;
				}
				this._returnOnRelease = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x0002C061 File Offset: 0x0002A261
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x0002C069 File Offset: 0x0002A269
		public bool followTouchPosition
		{
			get
			{
				return this._followTouchPosition;
			}
			set
			{
				if (this._followTouchPosition == value)
				{
					return;
				}
				this._followTouchPosition = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x0002C082 File Offset: 0x0002A282
		// (set) Token: 0x060027C3 RID: 10179 RVA: 0x0002C08A File Offset: 0x0002A28A
		public bool animateOnMoveToTouch
		{
			get
			{
				return this._animateOnMoveToTouch;
			}
			set
			{
				if (this._animateOnMoveToTouch == value)
				{
					return;
				}
				this._animateOnMoveToTouch = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x0002C0A3 File Offset: 0x0002A2A3
		// (set) Token: 0x060027C5 RID: 10181 RVA: 0x0002C0AB File Offset: 0x0002A2AB
		public float moveToTouchSpeed
		{
			get
			{
				return this._moveToTouchSpeed;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, 20f);
				if (this._moveToTouchSpeed == value)
				{
					return;
				}
				this._moveToTouchSpeed = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x0002C0D6 File Offset: 0x0002A2D6
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x0002C0DE File Offset: 0x0002A2DE
		public bool animateOnReturn
		{
			get
			{
				return this._animateOnReturn;
			}
			set
			{
				if (this._animateOnReturn == value)
				{
					return;
				}
				this._animateOnReturn = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x0002C0F7 File Offset: 0x0002A2F7
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x0002C0FF File Offset: 0x0002A2FF
		public float returnSpeed
		{
			get
			{
				return this._returnSpeed;
			}
			set
			{
				value = MathTools.Clamp(value, 0f, 20f);
				if (this._returnSpeed == value)
				{
					return;
				}
				this._returnSpeed = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x0002C12A File Offset: 0x0002A32A
		// (set) Token: 0x060027CB RID: 10187 RVA: 0x0002C132 File Offset: 0x0002A332
		public bool manageRaycasting
		{
			get
			{
				return this._manageRaycasting;
			}
			set
			{
				if (this._manageRaycasting == value)
				{
					return;
				}
				this._manageRaycasting = value;
				if (value)
				{
					this.vlKphtYHCzAxeFcPkSanNsLbsQqlA();
				}
				else
				{
					this.UyAFWvnUXSbPtpmujmmJQOmxTTke.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				}
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060027CC RID: 10188 RVA: 0x0002C161 File Offset: 0x0002A361
		// (set) Token: 0x060027CD RID: 10189 RVA: 0x0002C169 File Offset: 0x0002A369
		public int pointerId
		{
			get
			{
				return this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu;
			}
			set
			{
				this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu = value;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x0002C172 File Offset: 0x0002A372
		public bool hasPointer
		{
			get
			{
				return this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu != int.MinValue;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x0002C184 File Offset: 0x0002A384
		internal StandaloneAxis axis
		{
			get
			{
				return this._axis;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000A2B98 File Offset: 0x000A0D98
		private Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF> moveStartedDelegate
		{
			get
			{
				if (this.ycqjFZcqnpRhrQUrHALoKOtUNErw == null)
				{
					return this.ycqjFZcqnpRhrQUrHALoKOtUNErw = new Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF>(this.WDaeOxEzWweROoINUazNCwWiiAAFc);
				}
				return this.ycqjFZcqnpRhrQUrHALoKOtUNErw;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060027D1 RID: 10193 RVA: 0x000A2BCC File Offset: 0x000A0DCC
		private Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF> moveEndedDelegate
		{
			get
			{
				if (this.VdrGzGbbnsGrCNuHraDZuaAhRiWvA == null)
				{
					return this.VdrGzGbbnsGrCNuHraDZuaAhRiWvA = new Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF>(this.PXFiGDJeeznjwDhrUCwcKkjDHTTv);
				}
				return this.VdrGzGbbnsGrCNuHraDZuaAhRiWvA;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x0002C18C File Offset: 0x0002A38C
		private float axisValue
		{
			get
			{
				if (!this._useDigitalAxisSimulation)
				{
					return this._axis.value;
				}
				return this.PkQEUlEgGYTanszedZaPUVBeFksb;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060027D3 RID: 10195 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
		private float axisValuePrev
		{
			get
			{
				if (!this._useDigitalAxisSimulation)
				{
					return this._axis.valuePrev;
				}
				return this.GLkCVSApxvjLBGjtFkUfCmIbmwedd;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x0002C1C4 File Offset: 0x0002A3C4
		private bool buttonValue
		{
			get
			{
				return this._axis.buttonValue;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060027D5 RID: 10197 RVA: 0x0002C1D1 File Offset: 0x0002A3D1
		private bool buttonValuePrev
		{
			get
			{
				return this._axis.buttonValuePrev;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060027D6 RID: 10198 RVA: 0x0002C1DE File Offset: 0x0002A3DE
		private int effectivePointerId
		{
			get
			{
				if (this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu == -2147483648)
				{
					return int.MinValue;
				}
				if (this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu != -2147483648)
				{
					return this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu;
				}
				return this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu;
			}
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x000A2C00 File Offset: 0x000A0E00
		[CustomObfuscation(rename = false)]
		private TouchButton()
		{
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x0002C20D File Offset: 0x0002A40D
		public void SetRawValue(float value)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._axis.SetRawValue(value);
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x0002C224 File Offset: 0x0002A424
		public void SetDefaultPosition()
		{
			this.NYGmVJqsnBffbCsURnHyACYuePwm(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.anchoredPosition);
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x0002C237 File Offset: 0x0002A437
		private void NYGmVJqsnBffbCsURnHyACYuePwm(Vector2 A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.qVEBmQtECOSxkeRNBlnrlNmwDoHJA = A_1;
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x0002C249 File Offset: 0x0002A449
		public void ReturnToDefaultPosition(bool instant)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.avYVmkTIsoWtTrTCUtGTLwvQPOqL(this.qVEBmQtECOSxkeRNBlnrlNmwDoHJA, PositionType.Anchored, !instant && this._animateOnReturn, this._returnSpeed, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardHome);
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x0002C274 File Offset: 0x0002A474
		public void ReturnToDefaultPosition()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.ReturnToDefaultPosition(false);
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x0002C286 File Offset: 0x0002A486
		[CustomObfuscation(rename = false)]
		internal override void Awake()
		{
			base.Awake();
			if (!Application.isPlaying)
			{
				return;
			}
			this.qVEBmQtECOSxkeRNBlnrlNmwDoHJA = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.anchoredPosition;
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x0002C2A7 File Offset: 0x0002A4A7
		[CustomObfuscation(rename = false)]
		internal override void OnEnable()
		{
			base.OnEnable();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x0002C2BE File Offset: 0x0002A4BE
		[CustomObfuscation(rename = false)]
		internal override void OnDisable()
		{
			base.OnDisable();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.whyElwjGWpdwYihEjDQCFRVEZuNc();
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x0002C2D5 File Offset: 0x0002A4D5
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x0002C2EC File Offset: 0x0002A4EC
		[CustomObfuscation(rename = false)]
		internal override void Reset()
		{
			base.Reset();
			base.transitionType = TouchInteractable.TransitionTypeFlags.ColorTint;
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x0002C2FB File Offset: 0x0002A4FB
		internal override void OnUpdate()
		{
			base.MNgFrCujKeCDBKGisUtItwvkrBAUA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.aitBuecngAXkBsCNdOJrtwAKXqPE();
			this.VeyglzAPfeZbCYsrslWTgdECriIn();
			this.diNoWrBggcpPldCjdIOrJXyQhwAF();
			if (this._followTouchPosition)
			{
				this.VASemwiCLwKTkieGLGGErPFwptPaA(this.effectivePointerId);
			}
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x0002C332 File Offset: 0x0002A532
		internal override bool OnInitialize()
		{
			return base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA();
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x0002C33F File Offset: 0x0002A53F
		internal override void OnCustomControllerUpdate()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._targetCustomControllerElement, this.axisValue, this._axis.buttonActivationThreshold);
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x000A2CE0 File Offset: 0x000A0EE0
		internal override void OnSubscribeEvents()
		{
			base.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
			this._axis.AxisValueChangedEvent += this.ptWzEsqAiFZTVmSqJkRSoUEvZeng;
			this._axis.ButtonValueChangedEvent += this.nuyCtkhaeSVLLSWoWdldVSDFUAKtA;
			this._axis.ButtonDownEvent += this.gZWUwQoKjxsjvxtuIzUXNCRXeTOV;
			this._axis.ButtonUpEvent += this.TXfUTtKEvIfPuXkYAgphlcFkIoeN;
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000A2D50 File Offset: 0x000A0F50
		internal override void OnUnsubscribeEvents()
		{
			base.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			this._axis.AxisValueChangedEvent -= this.ptWzEsqAiFZTVmSqJkRSoUEvZeng;
			this._axis.ButtonValueChangedEvent -= this.nuyCtkhaeSVLLSWoWdldVSDFUAKtA;
			this._axis.ButtonDownEvent -= this.gZWUwQoKjxsjvxtuIzUXNCRXeTOV;
			this._axis.ButtonUpEvent -= this.TXfUTtKEvIfPuXkYAgphlcFkIoeN;
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x0002C370 File Offset: 0x0002A570
		internal override void OnSetProperty()
		{
			base.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000A2DC0 File Offset: 0x000A0FC0
		internal override void OnClear()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu = int.MinValue;
			this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu = int.MinValue;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
			if (this._returnOnRelease && this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR && (this._moveToTouchPosition || this._followTouchPosition))
			{
				this.ReturnToDefaultPosition(true);
			}
			this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR = false;
			this.ePgBziqlefGTtKZIRyrLkDiUonZE = false;
			this.pyEUlgGUGQgwhVTksdqvkBFPXqkh = TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.None;
			this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
			this._axis.Clear();
			this.PkQEUlEgGYTanszedZaPUVBeFksb = 0f;
			this.GLkCVSApxvjLBGjtFkUfCmIbmwedd = 0f;
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x0002C387 File Offset: 0x0002A587
		public override void ClearValue()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._axis.Clear();
			this.PkQEUlEgGYTanszedZaPUVBeFksb = 0f;
			if (this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._targetCustomControllerElement);
			}
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x0002C3C1 File Offset: 0x0002A5C1
		internal override bool IsPressed()
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && base.PtSREMhhJXEmbrypczTShWxHWdzI() && (this._axis.buttonValue || this._axis.value != 0f);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x0002C3FB File Offset: 0x0002A5FB
		internal override bool IsThisOrTouchRegionGameObject(GameObject gameObject)
		{
			return !(gameObject == null) && (base.lLOwqVNMwzbEhScCtpPhjIxrQYoQ(gameObject) || (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && this.EScCQJnBwxLHtsXSgKUqfWnzWFQO.gameObject == gameObject));
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x0002C434 File Offset: 0x0002A634
		private void diNoWrBggcpPldCjdIOrJXyQhwAF()
		{
			if (!this._useDigitalAxisSimulation)
			{
				return;
			}
			if (this._axis.buttonValue)
			{
				this.TFUQzzlHJpYkFRBUpGxvtXiDBWVB();
				return;
			}
			this.rDMTEsOwvpjkLpiJMdrKNjZCQReW();
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000A2E64 File Offset: 0x000A1064
		private void TFUQzzlHJpYkFRBUpGxvtXiDBWVB()
		{
			float num = ((this._axis.value >= 0f) ? 1f : (-1f));
			float num2 = MathTools.Abs(this._digitalAxisSensitivity);
			num *= num2 * Time.unscaledDeltaTime;
			num += this.PkQEUlEgGYTanszedZaPUVBeFksb;
			num = MathTools.Clamp(num, -1f, 1f);
			this.NsyOaOLDVQBIfaURWxohaXuyBgEhA(num, true);
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000A2EC8 File Offset: 0x000A10C8
		private void rDMTEsOwvpjkLpiJMdrKNjZCQReW()
		{
			float digitalAxisGravity = this._digitalAxisGravity;
			if (digitalAxisGravity == 0f)
			{
				return;
			}
			float pkQEUlEgGYTanszedZaPUVBeFksb = this.PkQEUlEgGYTanszedZaPUVBeFksb;
			if (pkQEUlEgGYTanszedZaPUVBeFksb == 0f)
			{
				return;
			}
			float num = digitalAxisGravity * Time.unscaledDeltaTime;
			float num2;
			if (MathTools.Abs(num) >= MathTools.Abs(pkQEUlEgGYTanszedZaPUVBeFksb))
			{
				num2 = 0f;
			}
			else
			{
				float num3 = ((pkQEUlEgGYTanszedZaPUVBeFksb > 0f) ? (-1f) : 1f);
				num2 = pkQEUlEgGYTanszedZaPUVBeFksb + num3 * num;
			}
			this.NsyOaOLDVQBIfaURWxohaXuyBgEhA(num2, true);
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x0002C459 File Offset: 0x0002A659
		private void NsyOaOLDVQBIfaURWxohaXuyBgEhA(float A_1, bool A_2)
		{
			this.GLkCVSApxvjLBGjtFkUfCmIbmwedd = this.PkQEUlEgGYTanszedZaPUVBeFksb;
			this.PkQEUlEgGYTanszedZaPUVBeFksb = A_1;
			if (A_1 != this.GLkCVSApxvjLBGjtFkUfCmIbmwedd)
			{
				base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			}
			if (A_2 && A_1 != this.GLkCVSApxvjLBGjtFkUfCmIbmwedd)
			{
				this._onAxisValueChanged.Invoke(A_1);
			}
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000A2F38 File Offset: 0x000A1138
		private void chNNQCaTIHBRUuZKIfpRsOvHcHez()
		{
			if (this._buttonType != TouchButton.ButtonType.ToggleSwitch)
			{
				if (this._buttonType == TouchButton.ButtonType.Standard)
				{
					this._axis.SetRawValue(this._axis.rawMax);
				}
				return;
			}
			if (this.buttonValue)
			{
				this._axis.SetRawValue(this._axis.rawZero);
				return;
			}
			this._axis.SetRawValue(this._axis.rawMax);
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x0002C496 File Offset: 0x0002A696
		private void sSYfTUjWfnzvXGsyluBCHLPsNwvR()
		{
			if (this._buttonType == TouchButton.ButtonType.Standard)
			{
				this._axis.SetRawValue(this._axis.rawZero);
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x0002C4B6 File Offset: 0x0002A6B6
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			this._targetCustomControllerElement.ClearElementCaches();
			this.VeyglzAPfeZbCYsrslWTgdECriIn();
			this.vlKphtYHCzAxeFcPkSanNsLbsQqlA();
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x0002C4CF File Offset: 0x0002A6CF
		private void vlKphtYHCzAxeFcPkSanNsLbsQqlA()
		{
			if (!this._manageRaycasting)
			{
				return;
			}
			this.UyAFWvnUXSbPtpmujmmJQOmxTTke.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, this.DoUWEVLQJCcwjOzGxXuvsgMBXXwL());
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x0002C4F1 File Offset: 0x0002A6F1
		private bool DoUWEVLQJCcwjOzGxXuvsgMBXXwL()
		{
			return !(this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null) || !this._useTouchRegionOnly;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000A2FA4 File Offset: 0x000A11A4
		private void gjQyONBDBvHXXAFZqCESgSjJnIkX(TouchRegion A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.iZJjjzLsDvTzfKfatfqynYlJZOYj(A_1);
			A_1.PointerDownEvent += this.mgaDRbVdnHnTTmaLDeJvBRbmbcmiA;
			A_1.PointerUpEvent += this.HHeWdkUNuGbtYkDiFckpZQtTKLuMA;
			A_1.PointerEnterEvent += this.TzareGPoHyrHappnZIxKAzvtZGKgA;
			A_1.PointerExitEvent += this.UBnEGhKennjahkdOOhdPgJpJeIybc;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x000A300C File Offset: 0x000A120C
		private void iZJjjzLsDvTzfKfatfqynYlJZOYj(TouchRegion A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			A_1.PointerDownEvent -= this.mgaDRbVdnHnTTmaLDeJvBRbmbcmiA;
			A_1.PointerUpEvent -= this.HHeWdkUNuGbtYkDiFckpZQtTKLuMA;
			A_1.PointerEnterEvent -= this.TzareGPoHyrHappnZIxKAzvtZGKgA;
			A_1.PointerExitEvent -= this.UBnEGhKennjahkdOOhdPgJpJeIybc;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x0002C50C File Offset: 0x0002A70C
		private void VeyglzAPfeZbCYsrslWTgdECriIn()
		{
			if (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO == this._touchRegion)
			{
				return;
			}
			this.iZJjjzLsDvTzfKfatfqynYlJZOYj(this.EScCQJnBwxLHtsXSgKUqfWnzWFQO);
			this.EScCQJnBwxLHtsXSgKUqfWnzWFQO = this._touchRegion;
			this.gjQyONBDBvHXXAFZqCESgSjJnIkX(this.EScCQJnBwxLHtsXSgKUqfWnzWFQO);
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x000A306C File Offset: 0x000A126C
		private void kQaheBjPWxmfwxTTPPBRekYtKbTDb(Vector2 A_1, bool A_2, float A_3, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_4)
		{
			RectTransform rectTransform = base.transform.parent as RectTransform;
			Vector2 vector = ntEqAWozubCYBOHPNreMGLkDFYgV.SNonaEPAWvlIEgNRBfcQEwLfgIew(base.ocDWHOwGPKzWPsVuyyfuaghWHdaP, rectTransform, A_1);
			Vector2 pivot = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.pivot;
			Vector2 sizeDelta = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.sizeDelta;
			Vector3 localScale = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.localScale;
			vector += new Vector2((pivot.x - 0.5f) * sizeDelta.x * localScale.x, (pivot.y - 0.5f) * sizeDelta.y * localScale.y);
			this.avYVmkTIsoWtTrTCUtGTLwvQPOqL(vector, PositionType.Local, A_2, A_3, A_4);
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000A310C File Offset: 0x000A130C
		private void avYVmkTIsoWtTrTCUtGTLwvQPOqL(Vector2 A_1, PositionType A_2, bool A_3, float A_4, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_5)
		{
			if (this.ePgBziqlefGTtKZIRyrLkDiUonZE && A_3 && this.pyEUlgGUGQgwhVTksdqvkBFPXqkh == A_5)
			{
				return;
			}
			if (this.ePgBziqlefGTtKZIRyrLkDiUonZE && this.MmUEpbOdxZmftrEySNRNqdwuRorS != null)
			{
				this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
				this.ePgBziqlefGTtKZIRyrLkDiUonZE = false;
				this.pyEUlgGUGQgwhVTksdqvkBFPXqkh = TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.None;
			}
			if (base.ocDWHOwGPKzWPsVuyyfuaghWHdaP == null)
			{
				Logger.LogWarning("Animation cannot be used without a Canvas.");
				A_3 = false;
			}
			else if (base.ocDWHOwGPKzWPsVuyyfuaghWHdaP.renderMode == RenderMode.WorldSpace)
			{
				Logger.LogWarning("Animation can only be used with a screen space Canvas.");
				A_3 = false;
			}
			if (A_3)
			{
				Transform transform = base.transform;
				RectTransform rectTransform = base.fVFAzEDorobIGrwcoBmzFiQpZqoQA;
				Vector2 one = Vector2.one;
				while ((transform = transform.parent) != rectTransform && !(transform == null))
				{
					one.x *= transform.localScale.x;
					one.y *= transform.localScale.y;
				}
				Vector2 sizeDelta = rectTransform.sizeDelta;
				bool flag = sizeDelta.x < sizeDelta.y;
				float num = MathTools.Max(sizeDelta.x, sizeDelta.y);
				float num2 = (flag ? one.y : one.x);
				if (num2 == 0f)
				{
					num2 = 0.0001f;
				}
				A_4 = A_4 / num2 * num;
				this.MmUEpbOdxZmftrEySNRNqdwuRorS = this.aNrjnOycNzDVrtcqBKHpfgNHrxtA(A_1, A_2, A_4, A_5);
				base.StartCoroutine(this.MmUEpbOdxZmftrEySNRNqdwuRorS);
				this.pyEUlgGUGQgwhVTksdqvkBFPXqkh = A_5;
				this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR = true;
				this.moveStartedDelegate.Invoke(A_5);
				return;
			}
			this.moveStartedDelegate.Invoke(A_5);
			this.GdKtxFvqvPyfNuEehatGxmzmiqoL(A_5, A_1, A_2);
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x0002C546 File Offset: 0x0002A746
		private IEnumerator aNrjnOycNzDVrtcqBKHpfgNHrxtA(Vector2 A_1, PositionType A_2, float A_3, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_4)
		{
			if (A_3 > 0f)
			{
				RectTransform rectTransform = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA;
				Vector2 vector = ntEqAWozubCYBOHPNreMGLkDFYgV.jCUfplpuREMIolmRnJbMyiCzddLdA(rectTransform, A_2);
				float magnitude = (A_1 - vector).magnitude;
				if (magnitude >= 0.01f)
				{
					this.ePgBziqlefGTtKZIRyrLkDiUonZE = true;
					float num = magnitude / A_3;
					float num2 = 0f;
					while (num2 <= 1f)
					{
						num2 += Time.unscaledDeltaTime / num;
						ntEqAWozubCYBOHPNreMGLkDFYgV.cSzbDoAqHvYnBVSFtIeeChrDJDugB(rectTransform, Vector2.Lerp(vector, A_1, Mathf.SmoothStep(0f, 1f, num2)), A_2);
						yield return null;
					}
				}
			}
			this.GdKtxFvqvPyfNuEehatGxmzmiqoL(A_4, A_1, A_2);
			yield break;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x000A3294 File Offset: 0x000A1494
		private void GdKtxFvqvPyfNuEehatGxmzmiqoL(TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_1, Vector2 A_2, PositionType A_3)
		{
			ntEqAWozubCYBOHPNreMGLkDFYgV.cSzbDoAqHvYnBVSFtIeeChrDJDugB(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA, A_2, A_3);
			this.ePgBziqlefGTtKZIRyrLkDiUonZE = false;
			this.pyEUlgGUGQgwhVTksdqvkBFPXqkh = TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.None;
			if (A_1 == TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardHome)
			{
				this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR = false;
			}
			else if (A_1 == TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardTouch)
			{
				this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR = true;
			}
			this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
			this.moveEndedDelegate.Invoke(A_1);
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x000A32EC File Offset: 0x000A14EC
		private void WDaeOxEzWweROoINUazNCwWiiAAFc(TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_1)
		{
			if (this._manageRaycasting)
			{
				bool flag = false;
				bool flag2 = false;
				if (((this._followTouchPosition && this.stayActiveOnSwipeOut) || (!this._followTouchPosition && this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && !this._useTouchRegionOnly && this._moveToTouchPosition)) && this._returnOnRelease && A_1 == TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardTouch)
				{
					flag = true;
					flag2 = false;
				}
				if (flag)
				{
					this.UyAFWvnUXSbPtpmujmmJQOmxTTke.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, flag2);
				}
			}
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x000A3360 File Offset: 0x000A1560
		private void PXFiGDJeeznjwDhrUCwcKkjDHTTv(TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF A_1)
		{
			if (this._manageRaycasting)
			{
				bool flag = false;
				bool flag2 = false;
				if (((this._followTouchPosition && this.stayActiveOnSwipeOut) || (!this._followTouchPosition && this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && !this._useTouchRegionOnly && this._moveToTouchPosition)) && this._returnOnRelease && A_1 == TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardHome)
				{
					flag = true;
					flag2 = this.DoUWEVLQJCcwjOzGxXuvsgMBXXwL();
				}
				if (flag)
				{
					this.UyAFWvnUXSbPtpmujmmJQOmxTTke.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, flag2);
				}
			}
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x0002C572 File Offset: 0x0002A772
		private void VASemwiCLwKTkieGLGGErPFwptPaA(int A_1)
		{
			if (!TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(A_1))
			{
				return;
			}
			this.kQaheBjPWxmfwxTTPPBRekYtKbTDb(TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(A_1), false, 0f, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardTouch);
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x000A33DC File Offset: 0x000A15DC
		private void sdkqMAINBpYwZzEkyTcQwJtltKjx()
		{
			if (this.MmUEpbOdxZmftrEySNRNqdwuRorS != null)
			{
				try
				{
					base.StopCoroutine(this.MmUEpbOdxZmftrEySNRNqdwuRorS);
				}
				catch
				{
				}
				this.MmUEpbOdxZmftrEySNRNqdwuRorS = null;
			}
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000A341C File Offset: 0x000A161C
		private void aitBuecngAXkBsCNdOJrtwAKXqPE()
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (!TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.effectivePointerId))
			{
				PointerEventData pointerEventData = this.KlomyffNAnmiwUWVDhraEcgrhlHi(this.effectivePointerId);
				if (pointerEventData != null && pointerEventData.pointerPress != null)
				{
					this.KErBFncgFzTjniHpqHplHwvcjZzcB(pointerEventData);
					return;
				}
				this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
			}
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x0002C595 File Offset: 0x0002A795
		private bool CsFvrzoOUsGBkiSbXIWfxIiDTSAi()
		{
			return this._followTouchPosition && (!(this._touchRegion != null) || !this._useTouchRegionOnly);
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x0002C5BA File Offset: 0x0002A7BA
		private void csEyVivDQzoGlrweKQuMQFGaLJti()
		{
			this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu = int.MinValue;
			this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu = int.MinValue;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000A346C File Offset: 0x000A166C
		private bool VnPsMEieSsXbltNOUOAXFWiLesGx(int A_1)
		{
			return A_1 != int.MinValue && this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu != int.MinValue && (this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu == A_1 || (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1) && this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu != int.MinValue && A_1 == this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu));
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x000A34C0 File Offset: 0x000A16C0
		private PointerEventData pEHzKIQsOeXuPFkzKuTwxzpEyDlC(int A_1, GameObject A_2)
		{
			PointerEventData pointerEventData = this.KlomyffNAnmiwUWVDhraEcgrhlHi(A_1);
			if (pointerEventData == null)
			{
				return null;
			}
			pointerEventData.position = TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(A_1);
			if (TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_1))
			{
				pointerEventData.eligibleForClick = true;
				pointerEventData.delta = Vector2.zero;
				pointerEventData.dragging = false;
				pointerEventData.useDragThreshold = true;
				pointerEventData.pressPosition = pointerEventData.position;
				pointerEventData.pointerPressRaycast = pointerEventData.pointerCurrentRaycast;
				if (pointerEventData.pointerEnter != A_2)
				{
					pointerEventData.pointerEnter = A_2;
				}
				float unscaledTime = Time.unscaledTime;
				if (A_2 == pointerEventData.lastPress)
				{
					if (unscaledTime - pointerEventData.clickTime < 0.3f)
					{
						PointerEventData pointerEventData2 = pointerEventData;
						int num = pointerEventData2.clickCount + 1;
						pointerEventData2.clickCount = num;
					}
					else
					{
						pointerEventData.clickCount = 1;
					}
					pointerEventData.clickTime = unscaledTime;
				}
				else
				{
					pointerEventData.clickCount = 1;
				}
				pointerEventData.pointerPress = A_2;
				pointerEventData.rawPointerPress = A_2;
				pointerEventData.clickTime = unscaledTime;
				pointerEventData.pointerDrag = A_2;
			}
			else
			{
				if (!TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1))
				{
					Logger.LogWarning("Unsupported pointerId: " + A_1.ToString());
					return null;
				}
				pointerEventData.eligibleForClick = true;
				pointerEventData.delta = Vector2.zero;
				pointerEventData.dragging = false;
				pointerEventData.useDragThreshold = true;
				pointerEventData.pressPosition = pointerEventData.position;
				pointerEventData.pointerPressRaycast = pointerEventData.pointerCurrentRaycast;
				float unscaledTime2 = Time.unscaledTime;
				if (A_2 == pointerEventData.lastPress)
				{
					if (unscaledTime2 - pointerEventData.clickTime < 0.3f)
					{
						PointerEventData pointerEventData3 = pointerEventData;
						int num = pointerEventData3.clickCount + 1;
						pointerEventData3.clickCount = num;
					}
					else
					{
						pointerEventData.clickCount = 1;
					}
					pointerEventData.clickTime = unscaledTime2;
				}
				else
				{
					pointerEventData.clickCount = 1;
				}
				pointerEventData.pointerPress = A_2;
				pointerEventData.rawPointerPress = A_2;
				pointerEventData.clickTime = unscaledTime2;
				pointerEventData.pointerDrag = A_2;
			}
			return pointerEventData;
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x000A3688 File Offset: 0x000A1888
		private PointerEventData oJPYSntjVRnmoRwVDgZQdPydPVKo(int A_1)
		{
			PointerEventData pointerEventData = this.KlomyffNAnmiwUWVDhraEcgrhlHi(A_1);
			if (pointerEventData == null)
			{
				return null;
			}
			if (TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_1))
			{
				pointerEventData.eligibleForClick = false;
				pointerEventData.pointerPress = null;
				pointerEventData.rawPointerPress = null;
				pointerEventData.dragging = false;
				pointerEventData.pointerDrag = null;
				pointerEventData.pointerEnter = null;
			}
			else
			{
				if (!TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1))
				{
					Logger.LogWarning("Unsupported pointerId: " + A_1.ToString());
					return null;
				}
				pointerEventData.eligibleForClick = false;
				pointerEventData.pointerPress = null;
				pointerEventData.rawPointerPress = null;
				pointerEventData.dragging = false;
				pointerEventData.pointerDrag = null;
			}
			return pointerEventData;
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x0002C5D2 File Offset: 0x0002A7D2
		private void KErBFncgFzTjniHpqHplHwvcjZzcB(PointerEventData A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.OnPointerUp(A_1);
			this.oJPYSntjVRnmoRwVDgZQdPydPVKo(this.effectivePointerId);
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x000A371C File Offset: 0x000A191C
		private PointerEventData KlomyffNAnmiwUWVDhraEcgrhlHi(int A_1)
		{
			if (A_1 == -2147483648)
			{
				return null;
			}
			if (this.VqzqBVHNyASzoMpwiNRuSuIWyKki == null)
			{
				this.VqzqBVHNyASzoMpwiNRuSuIWyKki = new Dictionary<int, PointerEventData>();
			}
			PointerEventData pointerEventData;
			if (!this.VqzqBVHNyASzoMpwiNRuSuIWyKki.TryGetValue(A_1, ref pointerEventData))
			{
				pointerEventData = new PointerEventData(EventSystem.current);
				pointerEventData.pointerId = A_1;
				this.VqzqBVHNyASzoMpwiNRuSuIWyKki.Add(A_1, pointerEventData);
				if (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1))
				{
					PointerEventData.InputButton inputButton;
					switch (A_1)
					{
					case -3:
						inputButton = PointerEventData.InputButton.Middle;
						break;
					case -2:
						inputButton = PointerEventData.InputButton.Right;
						break;
					case -1:
						inputButton = PointerEventData.InputButton.Left;
						break;
					default:
						throw new NotImplementedException();
					}
					pointerEventData.button = inputButton;
				}
			}
			return pointerEventData;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x000A37B0 File Offset: 0x000A19B0
		private void lqDoqcndTvruwhYpnHAXdEQagVMC(PointerEventData A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT A_2)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			if (base.PtSREMhhJXEmbrypczTShWxHWdzI() && base.IsInteractable())
			{
				this.IbIWQekyIbpkIumUVLeKKunNGaBb(A_1.pointerId, A_1.pressPosition, A_2);
			}
			base.OnPointerDown(A_1);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x0002C5EC File Offset: 0x0002A7EC
		private void WvNcmgePStUtZhITXyKynGnGuBtp(PointerEventData A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT A_2)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			if (TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.effectivePointerId))
			{
				return;
			}
			this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
			base.OnPointerUp(A_1);
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x000A3800 File Offset: 0x000A1A00
		private void EJqoRlAeUcGNtDBijjhqZRJQvDqAA(PointerEventData A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT A_2)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			bool flag = TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1.pointerId);
			bool flag2 = false;
			TouchInteractable.MouseButtonFlags mouseButtonFlags;
			if (A_2 != TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local)
			{
				if (A_2 != TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion)
				{
					throw new NotImplementedException();
				}
				mouseButtonFlags = this._touchRegion.allowedMouseButtons;
			}
			else
			{
				mouseButtonFlags = base.allowedMouseButtons;
			}
			if (this._activateOnSwipeIn && base.PtSREMhhJXEmbrypczTShWxHWdzI() && base.IsInteractable() && (!flag || TouchInteractable.KFsMRtiMzUiKAWiNJgNmOqwtbwRhA(mouseButtonFlags)) && !this.BBvDIMAOAiufojeDYfLqIKXgaFHyB)
			{
				if (flag)
				{
					int num;
					if (TouchInteractable.ONiKnVPKzvUsWmlmqMjPDDRHfZlQ(mouseButtonFlags, out num))
					{
						this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu = num;
					}
					else
					{
						this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu = A_1.pointerId;
					}
				}
				flag2 = true;
			}
			base.OnPointerEnter(A_1);
			if (flag2)
			{
				GameObject gameObject;
				if (A_2 != TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local)
				{
					if (A_2 != TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion)
					{
						throw new NotImplementedException();
					}
					gameObject = this.EScCQJnBwxLHtsXSgKUqfWnzWFQO.gameObject;
				}
				else
				{
					gameObject = base.gameObject;
				}
				PointerEventData pointerEventData = this.pEHzKIQsOeXuPFkzKuTwxzpEyDlC((this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu != int.MinValue) ? this.SGoHhrxQIlnKCYtDwNoJDPWNdoMu : A_1.pointerId, gameObject);
				if (pointerEventData != null)
				{
					this.lqDoqcndTvruwhYpnHAXdEQagVMC(pointerEventData, A_2);
				}
			}
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = true;
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x000A3918 File Offset: 0x000A1B18
		private void guCiGGtGbaNJNtSFtadDjJOHDpUKA(PointerEventData A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT A_2)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				base.OnPointerExit(A_1);
				return;
			}
			if (!this.stayActiveOnSwipeOut && this.BBvDIMAOAiufojeDYfLqIKXgaFHyB)
			{
				this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
			}
			base.OnPointerExit(A_1);
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x000A3968 File Offset: 0x000A1B68
		private void IbIWQekyIbpkIumUVLeKKunNGaBb(int A_1, Vector2 A_2, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT A_3)
		{
			this.ljgNCVbtRjgnTnGrMPKhtmnxZKRu = A_1;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = true;
			if (this._followTouchPosition)
			{
				this.VASemwiCLwKTkieGLGGErPFwptPaA(A_1);
			}
			else if (A_3 == TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion && this._moveToTouchPosition)
			{
				this.kQaheBjPWxmfwxTTPPBRekYtKbTDb(A_2, this._animateOnMoveToTouch, this._moveToTouchSpeed, TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF.TowardTouch);
			}
			this.chNNQCaTIHBRUuZKIfpRsOvHcHez();
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x0002C620 File Offset: 0x0002A820
		private void FUkTmnyDEEMmBDbQCLKRLJFZufUA()
		{
			this.csEyVivDQzoGlrweKQuMQFGaLJti();
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			if ((this._followTouchPosition || this._moveToTouchPosition) && this._returnOnRelease && this.lHCvpVTmRyPCrWVtIeyVbyyxcdoR)
			{
				this.ReturnToDefaultPosition();
			}
			this.sSYfTUjWfnzvXGsyluBCHLPsNwvR();
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x0002C65B File Offset: 0x0002A85B
		internal override void OnPointerDown(PointerEventData eventData)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, base.allowedMouseButtons, EventTriggerType.PointerDown))
			{
				return;
			}
			if (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.lqDoqcndTvruwhYpnHAXdEQagVMC(eventData, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local);
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x0002C69A File Offset: 0x0002A89A
		internal override void OnPointerUp(PointerEventData eventData)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, base.allowedMouseButtons, EventTriggerType.PointerUp))
			{
				return;
			}
			if (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.WvNcmgePStUtZhITXyKynGnGuBtp(eventData, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local);
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0002C6D9 File Offset: 0x0002A8D9
		internal override void OnPointerEnter(PointerEventData eventData)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, base.allowedMouseButtons, EventTriggerType.PointerEnter))
			{
				return;
			}
			if (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.EJqoRlAeUcGNtDBijjhqZRJQvDqAA(eventData, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0002C718 File Offset: 0x0002A918
		internal override void OnPointerExit(PointerEventData eventData)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, base.allowedMouseButtons, EventTriggerType.PointerExit))
			{
				return;
			}
			if (this.EScCQJnBwxLHtsXSgKUqfWnzWFQO != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.guCiGGtGbaNJNtSFtadDjJOHDpUKA(eventData, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.Local);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0002C757 File Offset: 0x0002A957
		private void mgaDRbVdnHnTTmaLDeJvBRbmbcmiA(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.PointerDown))
			{
				return;
			}
			this.lqDoqcndTvruwhYpnHAXdEQagVMC(A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion);
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x0002C784 File Offset: 0x0002A984
		private void HHeWdkUNuGbtYkDiFckpZQtTKLuMA(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.PointerUp))
			{
				return;
			}
			this.WvNcmgePStUtZhITXyKynGnGuBtp(A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion);
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0002C7B1 File Offset: 0x0002A9B1
		private void TzareGPoHyrHappnZIxKAzvtZGKgA(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.PointerEnter))
			{
				return;
			}
			this.EJqoRlAeUcGNtDBijjhqZRJQvDqAA(A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion);
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0002C7DE File Offset: 0x0002A9DE
		private void UBnEGhKennjahkdOOhdPgJpJeIybc(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.PointerExit))
			{
				return;
			}
			this.guCiGGtGbaNJNtSFtadDjJOHDpUKA(A_1, TouchButton.FzSMGGSPhjNwvbZgqwfROQaXvUqT.TouchRegion);
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x0002C80B File Offset: 0x0002AA0B
		private void ptWzEsqAiFZTVmSqJkRSoUEvZeng(float A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (this._useDigitalAxisSimulation)
			{
				return;
			}
			base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			this._onAxisValueChanged.Invoke(A_1);
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x0002C832 File Offset: 0x0002AA32
		private void nuyCtkhaeSVLLSWoWdldVSDFUAKtA(bool A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			this._onButtonValueChanged.Invoke(A_1);
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x0002C850 File Offset: 0x0002AA50
		private void gZWUwQoKjxsjvxtuIzUXNCRXeTOV()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			this._onButtonDown.Invoke();
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x0002C86D File Offset: 0x0002AA6D
		private void TXfUTtKEvIfPuXkYAgphlcFkIoeN()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			this._onButtonUp.Invoke();
		}

		// Token: 0x040018C6 RID: 6342
		private const float HNmoSGcsSSDxbiGrZDPkTsIeMdTR = 20f;

		// Token: 0x040018C7 RID: 6343
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Custom Controller element that will receive input values from this control.")]
		private CustomControllerElementTargetSetForFloat _targetCustomControllerElement = new CustomControllerElementTargetSetForFloat(new CustomControllerElementTarget(new CustomControllerElementSelector
		{
			elementType = CustomControllerElementSelector.ElementType.Button
		}));

		// Token: 0x040018C8 RID: 6344
		[CustomObfuscation(rename = false)]
		[Tooltip("The type of button.\nStandard: A momentary switch. Returns True while the button is pressed down.\nToggle Switch: Alternately turns on and off with each press.")]
		[SerializeField]
		private TouchButton.ButtonType _buttonType;

		// Token: 0x040018C9 RID: 6345
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the button can be turned on by a touch swipe that began in an area outside the button region. If false, the button can only be turned on by a direct press.")]
		private bool _activateOnSwipeIn;

		// Token: 0x040018CA RID: 6346
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the button will stay on even if the touch that activated it moves outside the button region. If false, the button will turn off once the touch that activated it moves outside the button region.")]
		private bool _stayActiveOnSwipeOut = true;

		// Token: 0x040018CB RID: 6347
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Makes the axis value gradually change over time based on gravity and sensitivity as the button is pressed.")]
		private bool _useDigitalAxisSimulation;

		// Token: 0x040018CC RID: 6348
		[CustomObfuscation(rename = false)]
		[FieldRange(0f, float.PositiveInfinity)]
		[Tooltip("Speed (units/sec) that the axis value falls toward 0 when not pressed. A value of 1.0 means an axis value of 1 will drain to 0 over 1 second. A value of 3 equates to 1/3 of a second, and so on.")]
		[SerializeField]
		private float _digitalAxisGravity = 3f;

		// Token: 0x040018CD RID: 6349
		[FieldRange(0f, float.PositiveInfinity)]
		[Tooltip("Speed to move toward an axis value of 1.0 in units/sec when pressed. A value of 1.0 means an axis value of 0 will reach 1 over 1 second. A value of 3 equates to 1/3 of a second, and so on.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _digitalAxisSensitivity = 3f;

		// Token: 0x040018CE RID: 6350
		[Tooltip("The internal axis of the button. The axis is used for all value calculations.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private StandaloneAxis _axis = new StandaloneAxis();

		// Token: 0x040018CF RID: 6351
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Optional external region to use for hover/click/touch detection. If set, this region will be used for touch detection instead of or in addition to the button's RectTransform. This can be useful if you want a larger area of the screen to act as a button.")]
		private TouchRegion _touchRegion;

		// Token: 0x040018D0 RID: 6352
		[Tooltip("If True, hovers/clicks/touches on the local button will be ignored and only Touch Region touches will be used. Otherwise, both touches on the button and on the Touch Region will be used. This also applies to mouse hover. This setting has no effect if no Touch Region is set.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _useTouchRegionOnly = true;

		// Token: 0x040018D1 RID: 6353
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If True, the button will move to the location of the current touch in the Touch Region. This can be used to designate an area of the screen as a hot-spot for a button and have the button graphics follow the users touches. This only has an effect if a Touch Region is set.")]
		private bool _moveToTouchPosition;

		// Token: 0x040018D2 RID: 6354
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If Move To Touch Position is enabled, this will make the button return to its original position after the press is released. This only has an effect if a Touch Region is set.")]
		private bool _returnOnRelease = true;

		// Token: 0x040018D3 RID: 6355
		[SerializeField]
		[Tooltip("If True, the button will follow the touch around until released. This setting overrides Move To Touch Position.")]
		[CustomObfuscation(rename = false)]
		private bool _followTouchPosition;

		// Token: 0x040018D4 RID: 6356
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Should the button animate when moving to the touch point? This only has an effect if Move To Touch Position is True and a Touch Region is set. This setting is ignored if Follow Touch Position is True.")]
		private bool _animateOnMoveToTouch = true;

		// Token: 0x040018D5 RID: 6357
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Range(0f, 20f)]
		[Tooltip("The speed at which the button will move toward the touch position measured in screens per second (based on the larger of width and height). [1.0 = Move 1 screen/sec]. This only has an effect if Move To Touch Position is True, Animate On Move To Touch is true, and a Touch Region is set. This setting is ignored if Follow Touch Position is True.")]
		private float _moveToTouchSpeed = 2f;

		// Token: 0x040018D6 RID: 6358
		[Tooltip("Should the button animate when moving back to its original position? This only has an effect if Follow Touch Position is True, or if Move To Touch Position is True and a Touch Region is set, and Return on Release is True.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _animateOnReturn = true;

		// Token: 0x040018D7 RID: 6359
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Range(0f, 20f)]
		[Tooltip("The speed at which the button will move back toward its original position measured in screens per second (based on the larger of width and height). [1.0 = Move 1 screen/sec]. This only has an effect if Follow Touch Position is True, or if Move To Touch Position is True and a Touch Region is set, and Return on Release and Animate on Return are both True.")]
		private float _returnSpeed = 2f;

		// Token: 0x040018D8 RID: 6360
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("If True, it will attempt to automatically manage Graphic component raycasting for best results based on your current settings.")]
		private bool _manageRaycasting = true;

		// Token: 0x040018D9 RID: 6361
		private float PkQEUlEgGYTanszedZaPUVBeFksb;

		// Token: 0x040018DA RID: 6362
		private float GLkCVSApxvjLBGjtFkUfCmIbmwedd;

		// Token: 0x040018DB RID: 6363
		private TouchRegion EScCQJnBwxLHtsXSgKUqfWnzWFQO;

		// Token: 0x040018DC RID: 6364
		private Vector2 qVEBmQtECOSxkeRNBlnrlNmwDoHJA;

		// Token: 0x040018DD RID: 6365
		private bool ePgBziqlefGTtKZIRyrLkDiUonZE;

		// Token: 0x040018DE RID: 6366
		private bool lHCvpVTmRyPCrWVtIeyVbyyxcdoR;

		// Token: 0x040018DF RID: 6367
		private TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF pyEUlgGUGQgwhVTksdqvkBFPXqkh;

		// Token: 0x040018E0 RID: 6368
		private int ljgNCVbtRjgnTnGrMPKhtmnxZKRu = int.MinValue;

		// Token: 0x040018E1 RID: 6369
		private int SGoHhrxQIlnKCYtDwNoJDPWNdoMu = int.MinValue;

		// Token: 0x040018E2 RID: 6370
		[NonSerialized]
		private bool BBvDIMAOAiufojeDYfLqIKXgaFHyB;

		// Token: 0x040018E3 RID: 6371
		[NonSerialized]
		private bool qafvYGRXmqwZgtgTNXYADIPlzJpE;

		// Token: 0x040018E4 RID: 6372
		private IEnumerator MmUEpbOdxZmftrEySNRNqdwuRorS;

		// Token: 0x040018E5 RID: 6373
		private bAkicnbjiGccdcHHlHDgpUAohcsZA UyAFWvnUXSbPtpmujmmJQOmxTTke = new bAkicnbjiGccdcHHlHDgpUAohcsZA();

		// Token: 0x040018E6 RID: 6374
		private Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF> ycqjFZcqnpRhrQUrHALoKOtUNErw;

		// Token: 0x040018E7 RID: 6375
		private Action<TouchButton.FBEjLWHcveYpjmcKvQiqCPROygmF> VdrGzGbbnsGrCNuHraDZuaAhRiWvA;

		// Token: 0x040018E8 RID: 6376
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Event sent when the axis value changes.")]
		private TouchButton.AxisValueChangedEventHandler _onAxisValueChanged = new TouchButton.AxisValueChangedEventHandler();

		// Token: 0x040018E9 RID: 6377
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Event sent when the button value changes.")]
		private TouchButton.ButtonValueChangedEventHandler _onButtonValueChanged = new TouchButton.ButtonValueChangedEventHandler();

		// Token: 0x040018EA RID: 6378
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Event sent when the button is pressed.")]
		private TouchButton.ButtonDownEventHandler _onButtonDown = new TouchButton.ButtonDownEventHandler();

		// Token: 0x040018EB RID: 6379
		[CustomObfuscation(rename = false)]
		[Tooltip("Event sent when the button is released.")]
		[SerializeField]
		private TouchButton.ButtonUpEventHandler _onButtonUp = new TouchButton.ButtonUpEventHandler();

		// Token: 0x040018EC RID: 6380
		private Dictionary<int, PointerEventData> VqzqBVHNyASzoMpwiNRuSuIWyKki;

		// Token: 0x020003EF RID: 1007
		public enum ButtonType
		{
			// Token: 0x040018EE RID: 6382
			Standard,
			// Token: 0x040018EF RID: 6383
			ToggleSwitch
		}

		// Token: 0x020003F0 RID: 1008
		private enum FBEjLWHcveYpjmcKvQiqCPROygmF
		{
			// Token: 0x040018F1 RID: 6385
			None,
			// Token: 0x040018F2 RID: 6386
			TowardTouch,
			// Token: 0x040018F3 RID: 6387
			TowardHome
		}

		// Token: 0x020003F1 RID: 1009
		private enum FzSMGGSPhjNwvbZgqwfROQaXvUqT
		{
			// Token: 0x040018F5 RID: 6389
			Local,
			// Token: 0x040018F6 RID: 6390
			TouchRegion
		}

		// Token: 0x020003F2 RID: 1010
		[Serializable]
		public class AxisValueChangedEventHandler : UnityEvent<float>
		{
		}

		// Token: 0x020003F3 RID: 1011
		[Serializable]
		public class ButtonValueChangedEventHandler : UnityEvent<bool>
		{
		}

		// Token: 0x020003F4 RID: 1012
		[Serializable]
		public class ButtonDownEventHandler : UnityEvent
		{
		}

		// Token: 0x020003F5 RID: 1013
		[Serializable]
		public class ButtonUpEventHandler : UnityEvent
		{
		}
	}
}

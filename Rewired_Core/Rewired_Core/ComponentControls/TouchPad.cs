using System;
using System.Collections.Generic;
using Rewired.ComponentControls.Data;
using Rewired.Internal;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.ComponentControls
{
	// Token: 0x02000412 RID: 1042
	[RequireComponent(typeof(Image))]
	[DisallowMultipleComponent]
	[AddComponentMenu("Rewired/Touch Pad")]
	[Serializable]
	public sealed class TouchPad : TouchInteractable, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06002953 RID: 10579 RVA: 0x0002DD90 File Offset: 0x0002BF90
		// (remove) Token: 0x06002954 RID: 10580 RVA: 0x0002DD9E File Offset: 0x0002BF9E
		public event UnityAction<Vector2> ValueChangedEvent
		{
			add
			{
				this._onValueChanged.AddListener(value);
			}
			remove
			{
				this._onValueChanged.RemoveListener(value);
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06002955 RID: 10581 RVA: 0x0002DDAC File Offset: 0x0002BFAC
		// (remove) Token: 0x06002956 RID: 10582 RVA: 0x0002DDBA File Offset: 0x0002BFBA
		public event UnityAction TapEvent
		{
			add
			{
				this._onTap.AddListener(value);
			}
			remove
			{
				this._onTap.RemoveListener(value);
			}
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06002957 RID: 10583 RVA: 0x0002DDC8 File Offset: 0x0002BFC8
		// (remove) Token: 0x06002958 RID: 10584 RVA: 0x0002DDD6 File Offset: 0x0002BFD6
		public event UnityAction PressDownEvent
		{
			add
			{
				this._onPressDown.AddListener(value);
			}
			remove
			{
				this._onPressDown.RemoveListener(value);
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06002959 RID: 10585 RVA: 0x0002DDE4 File Offset: 0x0002BFE4
		// (remove) Token: 0x0600295A RID: 10586 RVA: 0x0002DDF2 File Offset: 0x0002BFF2
		public event UnityAction PressUpEvent
		{
			add
			{
				this._onPressUp.AddListener(value);
			}
			remove
			{
				this._onPressUp.RemoveListener(value);
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600295B RID: 10587 RVA: 0x0002DE00 File Offset: 0x0002C000
		public CustomControllerElementTargetSetForFloat horizontalAxisCustomControllerElement
		{
			get
			{
				return this._horizontalAxisCustomControllerElement;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x0002DE08 File Offset: 0x0002C008
		public CustomControllerElementTargetSetForFloat verticalAxisCustomControllerElement
		{
			get
			{
				return this._verticalAxisCustomControllerElement;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x0002DE10 File Offset: 0x0002C010
		public CustomControllerElementTargetSetForBoolean tapCustomControllerElement
		{
			get
			{
				return this._tapCustomControllerElement;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x0002DE18 File Offset: 0x0002C018
		public CustomControllerElementTargetSetForBoolean pressCustomControllerElement
		{
			get
			{
				return this._pressCustomControllerElement;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x0600295F RID: 10591 RVA: 0x0002DE20 File Offset: 0x0002C020
		// (set) Token: 0x06002960 RID: 10592 RVA: 0x0002DE28 File Offset: 0x0002C028
		public TouchPad.AxisDirection axesToUse
		{
			get
			{
				return this._axesToUse;
			}
			set
			{
				if (this._axesToUse == value)
				{
					return;
				}
				this.VvprdUXsRpoGZcyGTjtAuYGobjeO(value);
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002961 RID: 10593 RVA: 0x0002DE41 File Offset: 0x0002C041
		// (set) Token: 0x06002962 RID: 10594 RVA: 0x0002DE49 File Offset: 0x0002C049
		public TouchPad.TouchPadMode touchPadMode
		{
			get
			{
				return this._touchPadMode;
			}
			set
			{
				if (this._touchPadMode == value)
				{
					return;
				}
				this._touchPadMode = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x0002DE62 File Offset: 0x0002C062
		// (set) Token: 0x06002964 RID: 10596 RVA: 0x0002DE6A File Offset: 0x0002C06A
		public TouchPad.ValueFormat valueFormat
		{
			get
			{
				return this._valueFormat;
			}
			set
			{
				if (this._valueFormat == value)
				{
					return;
				}
				this._valueFormat = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x0002DE83 File Offset: 0x0002C083
		// (set) Token: 0x06002966 RID: 10598 RVA: 0x0002DE8B File Offset: 0x0002C08B
		public bool useInertia
		{
			get
			{
				return this._useInertia;
			}
			set
			{
				if (this._useInertia == value)
				{
					return;
				}
				this._useInertia = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002967 RID: 10599 RVA: 0x0002DEA4 File Offset: 0x0002C0A4
		// (set) Token: 0x06002968 RID: 10600 RVA: 0x0002DEAC File Offset: 0x0002C0AC
		public float inertiaFriction
		{
			get
			{
				return this._inertiaFriction;
			}
			set
			{
				value = MathTools.Max(0f, value);
				if (this._inertiaFriction == value)
				{
					return;
				}
				this._inertiaFriction = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x0002DED2 File Offset: 0x0002C0D2
		// (set) Token: 0x0600296A RID: 10602 RVA: 0x0002DEDA File Offset: 0x0002C0DA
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

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x0002DEF3 File Offset: 0x0002C0F3
		// (set) Token: 0x0600296C RID: 10604 RVA: 0x0002DEFB File Offset: 0x0002C0FB
		public bool stayActiveOnSwipeOut
		{
			get
			{
				return this._stayActiveOnSwipeOut;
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

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x0002DF14 File Offset: 0x0002C114
		// (set) Token: 0x0600296E RID: 10606 RVA: 0x0002DF1C File Offset: 0x0002C11C
		public bool allowTap
		{
			get
			{
				return this._allowTap;
			}
			set
			{
				if (this._allowTap == value)
				{
					return;
				}
				this._allowTap = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x0600296F RID: 10607 RVA: 0x0002DF35 File Offset: 0x0002C135
		// (set) Token: 0x06002970 RID: 10608 RVA: 0x0002DF3D File Offset: 0x0002C13D
		public float tapTimeout
		{
			get
			{
				return this._tapTimeout;
			}
			set
			{
				value = MathTools.Max(0f, value);
				if (this._tapTimeout == value)
				{
					return;
				}
				this._tapTimeout = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x0002DF63 File Offset: 0x0002C163
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x0002DF6B File Offset: 0x0002C16B
		public int tapDistanceLimit
		{
			get
			{
				return this._tapDistanceLimit;
			}
			set
			{
				value = MathTools.Max(-1, value);
				if (this._tapDistanceLimit == value)
				{
					return;
				}
				this._tapDistanceLimit = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x0002DF8D File Offset: 0x0002C18D
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x0002DF95 File Offset: 0x0002C195
		public bool allowPress
		{
			get
			{
				return this._allowPress;
			}
			set
			{
				if (this._allowPress == value)
				{
					return;
				}
				this._allowPress = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x0002DFAE File Offset: 0x0002C1AE
		// (set) Token: 0x06002976 RID: 10614 RVA: 0x0002DFB6 File Offset: 0x0002C1B6
		public float pressStartDelay
		{
			get
			{
				return this._pressStartDelay;
			}
			set
			{
				value = Mathf.Max(0f, value);
				if (this._pressStartDelay == value)
				{
					return;
				}
				this._pressStartDelay = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x0002DFDC File Offset: 0x0002C1DC
		// (set) Token: 0x06002978 RID: 10616 RVA: 0x0002DFE4 File Offset: 0x0002C1E4
		public int pressDistanceLimit
		{
			get
			{
				return this._pressDistanceLimit;
			}
			set
			{
				value = MathTools.Max(-1, value);
				if (this._pressDistanceLimit == value)
				{
					return;
				}
				this._pressDistanceLimit = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x0002E006 File Offset: 0x0002C206
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x000A5F94 File Offset: 0x000A4194
		public bool hideAtRuntime
		{
			get
			{
				return this._hideAtRuntime;
			}
			set
			{
				this._hideAtRuntime = value;
				if (value)
				{
					return;
				}
				this._hideAtRuntime = true;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x0002E00E File Offset: 0x0002C20E
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x0002E016 File Offset: 0x0002C216
		public int pointerId
		{
			get
			{
				return this._pointerId;
			}
			set
			{
				this._pointerId = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x0002E01F File Offset: 0x0002C21F
		public bool hasPointer
		{
			get
			{
				return this._pointerId != int.MinValue;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600297E RID: 10622 RVA: 0x0002E031 File Offset: 0x0002C231
		public Vector2 touchStartPosition
		{
			get
			{
				if (!this.hasPointer)
				{
					return Vector2.zero;
				}
				return this._touchStartPosition;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x0002E047 File Offset: 0x0002C247
		public Vector2 touchPosition
		{
			get
			{
				if (!TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.MsgdEBGapkfASGpoJIgdgUlvDKAw))
				{
					return Vector2.zero;
				}
				return TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x0002E06C File Offset: 0x0002C26C
		public AxisCalibration horizontalAxisCalibration
		{
			get
			{
				return this._axis2D.xAxis.calibration;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x0002E07E File Offset: 0x0002C27E
		public AxisCalibration verticalAxisCalibration
		{
			get
			{
				return this._axis2D.yAxis.calibration;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002982 RID: 10626 RVA: 0x0002E090 File Offset: 0x0002C290
		public Axis2DCalibration axis2DCalibration
		{
			get
			{
				return this._axis2D.calibration;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06002983 RID: 10627 RVA: 0x0002E09D File Offset: 0x0002C29D
		internal StandaloneAxis2D TqleqsfoDfTnvAttaCArtubYFGdWA
		{
			get
			{
				return this._axis2D;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002984 RID: 10628 RVA: 0x0002E0A5 File Offset: 0x0002C2A5
		private int MsgdEBGapkfASGpoJIgdgUlvDKAw
		{
			get
			{
				if (this._pointerId == -2147483648)
				{
					return int.MinValue;
				}
				if (this._realMousePointerId != -2147483648)
				{
					return this._realMousePointerId;
				}
				return this._pointerId;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002985 RID: 10629 RVA: 0x0002E0D4 File Offset: 0x0002C2D4
		private bool dYKAXDtULodcXEHiEijWOnLQvFEaA
		{
			get
			{
				return this._lastTapFrame == Time.frameCount;
			}
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000A5FBC File Offset: 0x000A41BC
		[CustomObfuscation(rename = false)]
		private TouchPad()
		{
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x0002E0E3 File Offset: 0x0002C2E3
		[CustomObfuscation(rename = false)]
		internal override void Awake()
		{
			base.Awake();
			if (!Application.isPlaying)
			{
				return;
			}
			if (this._hideAtRuntime)
			{
				base.visible = false;
			}
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x0002E102 File Offset: 0x0002C302
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.HnPbWgIFJNBDanJGpxEXZxtFNDPT();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x0002E11F File Offset: 0x0002C31F
		internal override bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			if (!base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return false;
			}
			this.HnPbWgIFJNBDanJGpxEXZxtFNDPT();
			return true;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x0002E132 File Offset: 0x0002C332
		internal override void MNgFrCujKeCDBKGisUtItwvkrBAUA()
		{
			base.MNgFrCujKeCDBKGisUtItwvkrBAUA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.zMqlLncLIXPIJipAKdtpXUVZEdnA();
			this.aitBuecngAXkBsCNdOJrtwAKXqPE();
			this.jdMPPcZqUMawOoCXzETRxwhgCRzM();
			this.ccGtCNppjBSQptvpJGyFNhfJjERs();
			this.nHuyrXSEbPicXqPYqdmRnRDQmFIh();
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000A6094 File Offset: 0x000A4294
		internal override void iWpgjtHAjzPWaqRcNdtziJcgtGEPA()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			Vector2 vector = ((this._touchPadMode == TouchPad.TouchPadMode.ScreenPosition) ? this._axis2D.rawValue : this._axis2D.value);
			if (this._useXAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._horizontalAxisCustomControllerElement, vector.x, this._axis2D.xAxis.buttonActivationThreshold);
			}
			if (this._useYAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._verticalAxisCustomControllerElement, vector.y, this._axis2D.xAxis.buttonActivationThreshold);
			}
			if (this._allowTap)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._tapCustomControllerElement, this.dYKAXDtULodcXEHiEijWOnLQvFEaA);
			}
			if (this._allowPress)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._pressCustomControllerElement, this._pressValue);
			}
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x0002E161 File Offset: 0x0002C361
		internal override void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			base.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.HnPbWgIFJNBDanJGpxEXZxtFNDPT();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000A6160 File Offset: 0x000A4360
		internal override void whyElwjGWpdwYihEjDQCFRVEZuNc()
		{
			base.whyElwjGWpdwYihEjDQCFRVEZuNc();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._pointerId = int.MinValue;
			this._realMousePointerId = int.MinValue;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
			this._pointerDownIsFake = false;
			this._currentCenter = Vector2.zero;
			this._previousTouchPosition = Vector2.zero;
			this._axis2D.Clear();
			this._lastTapFrame = -1;
			this._pressValue = false;
			this._isEligibleForTap = false;
			this._isEligibleForPress = false;
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000A61EC File Offset: 0x000A43EC
		public override void ClearValue()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._axis2D.Clear();
			this._lastTapFrame = -1;
			this._pressValue = false;
			if (this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalAxisCustomControllerElement);
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._verticalAxisCustomControllerElement);
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._tapCustomControllerElement);
			}
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x0002E17E File Offset: 0x0002C37E
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			this._horizontalAxisCustomControllerElement.ClearElementCaches();
			this._verticalAxisCustomControllerElement.ClearElementCaches();
			this._tapCustomControllerElement.ClearElementCaches();
			this._pressCustomControllerElement.ClearElementCaches();
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000A6258 File Offset: 0x000A4458
		private void HnPbWgIFJNBDanJGpxEXZxtFNDPT()
		{
			this.VvprdUXsRpoGZcyGTjtAuYGobjeO(this._axesToUse);
			if (!this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				return;
			}
			if (!base.buKSRmvqJTWLOhTVCUjYADwxvujg.useCustomController)
			{
				return;
			}
			if (this._useXAxis)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._horizontalAxisCustomControllerElement);
			}
			if (this._useYAxis)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._verticalAxisCustomControllerElement);
			}
			if (this._allowTap)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._tapCustomControllerElement);
			}
			if (this._allowPress)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ValidateElements(this._pressCustomControllerElement);
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000A62F0 File Offset: 0x000A44F0
		private void VvprdUXsRpoGZcyGTjtAuYGobjeO(TouchPad.AxisDirection A_1)
		{
			bool flag = A_1 == TouchPad.AxisDirection.Both || A_1 == TouchPad.AxisDirection.Horizontal;
			if (this._useXAxis != flag)
			{
				this._useXAxis = flag;
				if (!flag && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalAxisCustomControllerElement);
				}
			}
			bool flag2 = A_1 == TouchPad.AxisDirection.Both || A_1 == TouchPad.AxisDirection.Vertical;
			if (this._useYAxis != flag2)
			{
				this._useYAxis = flag2;
				if (!flag2 && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._verticalAxisCustomControllerElement);
				}
			}
			this._axesToUse = A_1;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000A6374 File Offset: 0x000A4574
		private void aitBuecngAXkBsCNdOJrtwAKXqPE()
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (!TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.MsgdEBGapkfASGpoJIgdgUlvDKAw))
			{
				PointerEventData pointerEventData = this.KlomyffNAnmiwUWVDhraEcgrhlHi(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
				if (pointerEventData != null && pointerEventData.pointerPress != null)
				{
					this.KErBFncgFzTjniHpqHplHwvcjZzcB(pointerEventData);
					return;
				}
				this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
			}
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000A63C4 File Offset: 0x000A45C4
		private void jdMPPcZqUMawOoCXzETRxwhgCRzM()
		{
			if (this._touchPadMode == TouchPad.TouchPadMode.VectorFromCenter)
			{
				Graphic targetGraphic = base.targetGraphic;
				RectTransform rectTransform = ((targetGraphic != null) ? (targetGraphic.transform as RectTransform) : base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA);
				this._currentCenter = rectTransform.TransformPoint(rectTransform.rect.center);
				this._currentCenter = RectTransformUtility.WorldToScreenPoint(base.ocDWHOwGPKzWPsVuyyfuaghWHdaP.worldCamera, this._currentCenter);
			}
			if (!this.hasPointer || !TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.MsgdEBGapkfASGpoJIgdgUlvDKAw))
			{
				return;
			}
			Vector3 vector = TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
			Vector2 vector2;
			if (this._touchPadMode == TouchPad.TouchPadMode.ScreenPosition)
			{
				vector2 = vector;
			}
			else
			{
				if (this._touchPadMode == TouchPad.TouchPadMode.Delta)
				{
					this._currentCenter = this._previousTouchPosition;
				}
				vector2 = new Vector2(vector.x - this._currentCenter.x, vector.y - this._currentCenter.y);
			}
			vector2 = this.tqQlCavNbPJgjfcoRaKPWuLdKCrJ(vector2);
			this._axis2D.SetRawValue(vector2.x, vector2.y);
			if (this._touchPadMode == TouchPad.TouchPadMode.Delta)
			{
				this._smoothDelta.omLoNjSdvJomxtDINazTcOlWPflHA(vector2.x, vector2.y);
			}
			this._previousTouchPosition = vector;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000A6504 File Offset: 0x000A4704
		private void ccGtCNppjBSQptvpJGyFNhfJjERs()
		{
			if (this._touchPadMode != TouchPad.TouchPadMode.Delta || !this._useInertia)
			{
				return;
			}
			if (this.hasPointer)
			{
				return;
			}
			Vector2 rawValue = this._axis2D.rawValue;
			float smoothDeltaTime = Time.smoothDeltaTime;
			float num = Mathf.Lerp(rawValue.x, 0f, this._inertiaFriction * smoothDeltaTime);
			float num2 = Mathf.Lerp(rawValue.y, 0f, this._inertiaFriction * smoothDeltaTime);
			if (MathTools.IsNearZero(num, 0.0001f))
			{
				num = 0f;
			}
			if (MathTools.IsNearZero(num2, 0.0001f))
			{
				num2 = 0f;
			}
			this._axis2D.SetRawValue(num, num2);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000A65A0 File Offset: 0x000A47A0
		private void zMqlLncLIXPIJipAKdtpXUVZEdnA()
		{
			if (!this.hasPointer)
			{
				return;
			}
			Vector2 vector = TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
			this.JUdDpzQaVLIKEJqnmZNcDgbtqybk(ref vector);
			this.eEfVMDTAqkzFhlctmcvADEwoslwt(ref vector);
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000A65D8 File Offset: 0x000A47D8
		private void JUdDpzQaVLIKEJqnmZNcDgbtqybk(ref Vector2 A_1)
		{
			if (!this._allowTap || !this._isEligibleForTap)
			{
				return;
			}
			if ((this._tapTimeout > 0f && Time.realtimeSinceStartup - this._touchStartTime > this._tapTimeout) || (this._tapDistanceLimit >= 0 && Vector2.Distance(this._touchStartPosition, A_1) > (float)this._tapDistanceLimit))
			{
				this._isEligibleForTap = false;
			}
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000A6644 File Offset: 0x000A4844
		private void eEfVMDTAqkzFhlctmcvADEwoslwt(ref Vector2 A_1)
		{
			if (!this._allowPress || !this._isEligibleForPress)
			{
				return;
			}
			if (this._pressDistanceLimit >= 0 && Vector2.Distance(this._touchStartPosition, A_1) > (float)this._pressDistanceLimit)
			{
				this._isEligibleForPress = false;
				this.RxdBzcplqTWVzTLCWhWqAKubxFqaA(false);
				return;
			}
			if (this._pressStartDelay > 0f && Time.realtimeSinceStartup - this._touchStartTime < this._pressStartDelay)
			{
				return;
			}
			this.RxdBzcplqTWVzTLCWhWqAKubxFqaA(true);
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000A66C0 File Offset: 0x000A48C0
		private void nHuyrXSEbPicXqPYqdmRnRDQmFIh()
		{
			if (this._touchPadMode == TouchPad.TouchPadMode.Delta)
			{
				Vector2 value = this._axis2D.value;
				Vector2 valuePrev = this._axis2D.valuePrev;
				if (value.x != 0f || value.y != 0f || valuePrev.x != 0f || valuePrev.y != 0f)
				{
					this._onValueChanged.Invoke(this._axis2D.value);
					return;
				}
			}
			else
			{
				Vector2 valueDelta = this._axis2D.valueDelta;
				if (valueDelta.x != 0f || valueDelta.y != 0f)
				{
					this._onValueChanged.Invoke(this._axis2D.value);
				}
			}
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000A6774 File Offset: 0x000A4974
		private Vector2 tqQlCavNbPJgjfcoRaKPWuLdKCrJ(Vector2 A_1)
		{
			switch (this._valueFormat)
			{
			case TouchPad.ValueFormat.Pixels:
				break;
			case TouchPad.ValueFormat.Screen:
				A_1.x /= (float)Screen.width;
				A_1.y /= (float)Screen.height;
				break;
			case TouchPad.ValueFormat.Physical:
			{
				float num = Screen.dpi;
				if (num < 10f)
				{
					num = 96f;
				}
				A_1 = A_1 / num * 100f;
				break;
			}
			case TouchPad.ValueFormat.Direction:
				A_1.Normalize();
				break;
			default:
				throw new NotImplementedException();
			}
			return A_1;
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x0002E1AC File Offset: 0x0002C3AC
		private void RxdBzcplqTWVzTLCWhWqAKubxFqaA(bool A_1)
		{
			if (A_1 == this._pressValue)
			{
				return;
			}
			this._pressValue = A_1;
			if (A_1)
			{
				this._onPressDown.Invoke();
				return;
			}
			this._onPressUp.Invoke();
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000A6800 File Offset: 0x000A4A00
		private void lqDoqcndTvruwhYpnHAXdEQagVMC(PointerEventData A_1)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			if (base.PtSREMhhJXEmbrypczTShWxHWdzI() && base.IsInteractable())
			{
				this.IbIWQekyIbpkIumUVLeKKunNGaBb(A_1.pointerId, A_1.pressPosition);
			}
			base.OnPointerDown(A_1);
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x0002E1D9 File Offset: 0x0002C3D9
		private void WvNcmgePStUtZhITXyKynGnGuBtp(PointerEventData A_1)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			if (TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.MsgdEBGapkfASGpoJIgdgUlvDKAw))
			{
				return;
			}
			this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
			base.OnPointerUp(A_1);
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000A6850 File Offset: 0x000A4A50
		private void EJqoRlAeUcGNtDBijjhqZRJQvDqAA(PointerEventData A_1)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			bool flag = TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1.pointerId);
			bool flag2 = false;
			if (this._activateOnSwipeIn && base.PtSREMhhJXEmbrypczTShWxHWdzI() && base.IsInteractable() && (!flag || TouchInteractable.KFsMRtiMzUiKAWiNJgNmOqwtbwRhA(base.allowedMouseButtons)) && !this.BBvDIMAOAiufojeDYfLqIKXgaFHyB)
			{
				if (flag)
				{
					int num;
					if (TouchInteractable.ONiKnVPKzvUsWmlmqMjPDDRHfZlQ(base.allowedMouseButtons, out num))
					{
						this._realMousePointerId = num;
					}
					else
					{
						this._realMousePointerId = A_1.pointerId;
					}
				}
				flag2 = true;
			}
			base.OnPointerEnter(A_1);
			if (flag2)
			{
				GameObject gameObject = base.gameObject;
				PointerEventData pointerEventData = this.pEHzKIQsOeXuPFkzKuTwxzpEyDlC((this._realMousePointerId != int.MinValue) ? this._realMousePointerId : A_1.pointerId, gameObject);
				if (pointerEventData != null)
				{
					this.lqDoqcndTvruwhYpnHAXdEQagVMC(pointerEventData);
					if (this.BBvDIMAOAiufojeDYfLqIKXgaFHyB)
					{
						this._pointerDownIsFake = true;
					}
				}
			}
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = true;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000A6938 File Offset: 0x000A4B38
		private void guCiGGtGbaNJNtSFtadDjJOHDpUKA(PointerEventData A_1)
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

		// Token: 0x0600299F RID: 10655 RVA: 0x000A6988 File Offset: 0x000A4B88
		private void IbIWQekyIbpkIumUVLeKKunNGaBb(int A_1, Vector2 A_2)
		{
			this._pointerId = A_1;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = true;
			this._isEligibleForTap = true;
			this._isEligibleForPress = true;
			if (this._touchPadMode != TouchPad.TouchPadMode.VectorFromCenter)
			{
				this._currentCenter = A_2;
			}
			if (this._touchPadMode == TouchPad.TouchPadMode.Delta)
			{
				this._previousTouchPosition = A_2;
			}
			this._touchStartTime = Time.realtimeSinceStartup;
			this._touchStartPosition = A_2;
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000A69E8 File Offset: 0x000A4BE8
		private void FUkTmnyDEEMmBDbQCLKRLJFZufUA()
		{
			bool flag = this._allowTap && this._isEligibleForTap;
			this.csEyVivDQzoGlrweKQuMQFGaLJti();
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			if (this._useInertia && this._touchPadMode == TouchPad.TouchPadMode.Delta)
			{
				this._axis2D.SetRawValue(this._smoothDelta.yGwNxdKuYMbSsgmYrLFRlApcNgQi());
			}
			else
			{
				this._axis2D.SetRawValue(0f, 0f);
			}
			this.RxdBzcplqTWVzTLCWhWqAKubxFqaA(false);
			this._isEligibleForTap = false;
			this._isEligibleForPress = false;
			if (flag)
			{
				this._lastTapFrame = Time.frameCount + 1;
				this._onTap.Invoke();
			}
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x0002E20D File Offset: 0x0002C40D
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
			this.WvNcmgePStUtZhITXyKynGnGuBtp(eventData);
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0002E234 File Offset: 0x0002C434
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
			this.lqDoqcndTvruwhYpnHAXdEQagVMC(eventData);
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x0002E25B File Offset: 0x0002C45B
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
			this.EJqoRlAeUcGNtDBijjhqZRJQvDqAA(eventData);
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x0002E282 File Offset: 0x0002C482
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
			this.guCiGGtGbaNJNtSFtadDjJOHDpUKA(eventData);
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x0002E2A9 File Offset: 0x0002C4A9
		private void csEyVivDQzoGlrweKQuMQFGaLJti()
		{
			this._pointerId = int.MinValue;
			this._realMousePointerId = int.MinValue;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000A6A80 File Offset: 0x000A4C80
		private bool VnPsMEieSsXbltNOUOAXFWiLesGx(int A_1)
		{
			return A_1 != int.MinValue && this._pointerId != int.MinValue && (this._pointerId == A_1 || (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1) && this._realMousePointerId != int.MinValue && A_1 == this._realMousePointerId));
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000A6AD4 File Offset: 0x000A4CD4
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

		// Token: 0x060029A8 RID: 10664 RVA: 0x000A6C9C File Offset: 0x000A4E9C
		private PointerEventData eUxXWhsPOfxAahXvwMgNOkgNuuhN(int A_1, GameObject A_2)
		{
			PointerEventData pointerEventData = this.KlomyffNAnmiwUWVDhraEcgrhlHi(A_1);
			if (pointerEventData == null)
			{
				return null;
			}
			Vector2 vector = TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(A_1);
			pointerEventData.delta = vector - pointerEventData.position;
			pointerEventData.position = vector;
			pointerEventData.dragging = true;
			pointerEventData.pointerDrag = A_2;
			pointerEventData.useDragThreshold = true;
			pointerEventData.pointerPress = null;
			pointerEventData.rawPointerPress = null;
			return pointerEventData;
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000A6D04 File Offset: 0x000A4F04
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

		// Token: 0x060029AA RID: 10666 RVA: 0x0002E2C1 File Offset: 0x0002C4C1
		private void KErBFncgFzTjniHpqHplHwvcjZzcB(PointerEventData A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.OnPointerUp(A_1);
			this.oJPYSntjVRnmoRwVDgZQdPydPVKo(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000A6D98 File Offset: 0x000A4F98
		private PointerEventData KlomyffNAnmiwUWVDhraEcgrhlHi(int A_1)
		{
			if (A_1 == -2147483648)
			{
				return null;
			}
			if (this.__fakePointerEventData == null)
			{
				this.__fakePointerEventData = new Dictionary<int, PointerEventData>();
			}
			PointerEventData pointerEventData;
			if (!this.__fakePointerEventData.TryGetValue(A_1, ref pointerEventData))
			{
				pointerEventData = new PointerEventData(EventSystem.current);
				pointerEventData.pointerId = A_1;
				this.__fakePointerEventData.Add(A_1, pointerEventData);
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

		// Token: 0x040019A4 RID: 6564
		private const int SMOOTH_DELTA_FRAME_COUNT = 3;

		// Token: 0x040019A5 RID: 6565
		[CustomObfuscation(rename = false)]
		[Tooltip("The Custom Controller element that will receive input values from the touch pad's X axis.")]
		[SerializeField]
		private CustomControllerElementTargetSetForFloat _horizontalAxisCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x040019A6 RID: 6566
		[SerializeField]
		[Tooltip("The Custom Controller element that will receive input values from the touch pad's Y axis.")]
		[CustomObfuscation(rename = false)]
		private CustomControllerElementTargetSetForFloat _verticalAxisCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x040019A7 RID: 6567
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The Custom Controller element that will receive input values from touch pad taps.")]
		private CustomControllerElementTargetSetForBoolean _tapCustomControllerElement = new CustomControllerElementTargetSetForBoolean();

		// Token: 0x040019A8 RID: 6568
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Custom Controller element that will receive input values from touch pad presses.")]
		private CustomControllerElementTargetSetForBoolean _pressCustomControllerElement = new CustomControllerElementTargetSetForBoolean();

		// Token: 0x040019A9 RID: 6569
		[CustomObfuscation(rename = false)]
		[Tooltip("The axis directions in which movement is allowed. You can restrict movement to one or both axes.")]
		[SerializeField]
		private TouchPad.AxisDirection _axesToUse;

		// Token: 0x040019AA RID: 6570
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The mode of the touch pad.\n\nDelta - Returns the change in position of the touch from the previous to the current frame.\n\nScreen Position - Returns the absolute position of the touch  on the screen.\n\nVector From Center - Returns a vector from the center of the Touch Pad to the current touch position.\n\nVector From Initial Touch - Returns a vector from the intial touch position to the current touch position.")]
		private TouchPad.TouchPadMode _touchPadMode;

		// Token: 0x040019AB RID: 6571
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The format of the resulting data generated by the touch pad.\n\nPixels - Screen pixels.\n\nScreen - The proportion of the value to screen size in the corresponding dimension. 1 unit = 1 screen length (width for X, height for Y).\n\nPhysical - 1 unit = 1/100th of an inch. The resulting value will be consistent across different screen resolutions and sizes. IMPORTANT: This relies on the value returned by UnityEngine.Screen.dpi. If the device does not return a value, a reference resolution of 96 dpi will be used.\n\nDirection - A normalized direction vector.")]
		private TouchPad.ValueFormat _valueFormat;

		// Token: 0x040019AC RID: 6572
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If enabled, when swiped and released, the value will slowly fall toward zero based on the Friction value. This only has an effect if Touch Pad Mode is set to Position Delta.")]
		private bool _useInertia;

		// Token: 0x040019AD RID: 6573
		[CustomObfuscation(rename = false)]
		[FieldRange(0f, 3.4028235E+38f)]
		[Tooltip("Determines how quickly a swipe value will fall toward zero when Use Inertia is enabled.")]
		[SerializeField]
		private float _inertiaFriction = 3f;

		// Token: 0x040019AE RID: 6574
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("If true, the touch pad can be activated by a touch swipe that began in an area outside the touch pad region. If false, the touch pad can only be activated by a direct touch.")]
		private bool _activateOnSwipeIn;

		// Token: 0x040019AF RID: 6575
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the touch pad will stay engaged even if the touch that activated it moves outside the touch pad region. If false, the touch pad will be released once the touch that activated it moves outside the touch pad region.")]
		private bool _stayActiveOnSwipeOut = true;

		// Token: 0x040019B0 RID: 6576
		[Tooltip("Should taps on the touch pad be processed?")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _allowTap;

		// Token: 0x040019B1 RID: 6577
		[FieldRange(0f, 3.4028235E+38f)]
		[CustomObfuscation(rename = false)]
		[Tooltip("The maximum touch duration allowed for the touch to be considered a tap. A touch that lasts longer than this value will not trigger a tap when released.")]
		[SerializeField]
		private float _tapTimeout = 0.25f;

		// Token: 0x040019B2 RID: 6578
		[FieldRange(-1, 2147483647)]
		[CustomObfuscation(rename = false)]
		[Tooltip("The maximum movement distance allowed in pixels since the touch began for the touch to be considered a tap. [-1 = no limit]")]
		[SerializeField]
		private int _tapDistanceLimit = 10;

		// Token: 0x040019B3 RID: 6579
		[CustomObfuscation(rename = false)]
		[Tooltip("Should presses (continual press like a button) on the touch pad be processed?")]
		[SerializeField]
		private bool _allowPress;

		// Token: 0x040019B4 RID: 6580
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Time the touch pad must be touched before it will be considered a press.")]
		private float _pressStartDelay = 0.1f;

		// Token: 0x040019B5 RID: 6581
		[Tooltip("The maximum movement distance allowed in pixels since the touch began for the touch to be considered a press. Any movement beyond this value will cancel the press. [-1 = no limit]")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[FieldRange(-1, 2147483647)]
		private int _pressDistanceLimit = 10;

		// Token: 0x040019B6 RID: 6582
		[Tooltip("If enabled, the control will be hidden when gameplay starts.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _hideAtRuntime;

		// Token: 0x040019B7 RID: 6583
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The underlying Axis 2D.")]
		private StandaloneAxis2D _axis2D = StandaloneAxis2D.CreateRelative();

		// Token: 0x040019B8 RID: 6584
		[Tooltip("Event sent when the value changes.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private TouchPad.ValueChangedEventHandler _onValueChanged = new TouchPad.ValueChangedEventHandler();

		// Token: 0x040019B9 RID: 6585
		[CustomObfuscation(rename = false)]
		[Tooltip("Event sent when the touch pad is tapped. This event will only be sent if allowTap is True.")]
		[SerializeField]
		private TouchPad.TapEventHandler _onTap = new TouchPad.TapEventHandler();

		// Token: 0x040019BA RID: 6586
		[Tooltip("Event sent when the touch pad is initally pressed. This event is for the Press button simulation which must be enabled by setting Press Allowed to True. This event will only be sent if allowPress is True.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchPad.PressDownEventHandler _onPressDown = new TouchPad.PressDownEventHandler();

		// Token: 0x040019BB RID: 6587
		[Tooltip("Event sent when the touch pad is released after a press. This event is for the Press button simulation which must be enabled by setting Press Allowed to True. This event will only be sent if allowPress is True.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private TouchPad.PressUpEventHandler _onPressUp = new TouchPad.PressUpEventHandler();

		// Token: 0x040019BC RID: 6588
		private bool _useXAxis;

		// Token: 0x040019BD RID: 6589
		private bool _useYAxis;

		// Token: 0x040019BE RID: 6590
		private int _pointerId = int.MinValue;

		// Token: 0x040019BF RID: 6591
		private int _realMousePointerId = int.MinValue;

		// Token: 0x040019C0 RID: 6592
		[NonSerialized]
		private bool BBvDIMAOAiufojeDYfLqIKXgaFHyB;

		// Token: 0x040019C1 RID: 6593
		[NonSerialized]
		private bool qafvYGRXmqwZgtgTNXYADIPlzJpE;

		// Token: 0x040019C2 RID: 6594
		private bool _pointerDownIsFake;

		// Token: 0x040019C3 RID: 6595
		private Vector2 _touchStartPosition;

		// Token: 0x040019C4 RID: 6596
		private float _touchStartTime;

		// Token: 0x040019C5 RID: 6597
		private Vector3 _currentCenter;

		// Token: 0x040019C6 RID: 6598
		private Vector2 _previousTouchPosition;

		// Token: 0x040019C7 RID: 6599
		private int _lastTapFrame = -1;

		// Token: 0x040019C8 RID: 6600
		private bool _isEligibleForTap;

		// Token: 0x040019C9 RID: 6601
		private bool _isEligibleForPress;

		// Token: 0x040019CA RID: 6602
		private bool _pressValue;

		// Token: 0x040019CB RID: 6603
		private TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN _smoothDelta = new TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN(3);

		// Token: 0x040019CC RID: 6604
		private Dictionary<int, PointerEventData> __fakePointerEventData;

		// Token: 0x02000413 RID: 1043
		public enum AxisDirection
		{
			// Token: 0x040019CE RID: 6606
			Both,
			// Token: 0x040019CF RID: 6607
			Horizontal,
			// Token: 0x040019D0 RID: 6608
			Vertical
		}

		// Token: 0x02000414 RID: 1044
		public enum TouchPadMode
		{
			// Token: 0x040019D2 RID: 6610
			Delta,
			// Token: 0x040019D3 RID: 6611
			ScreenPosition,
			// Token: 0x040019D4 RID: 6612
			VectorFromCenter,
			// Token: 0x040019D5 RID: 6613
			VectorFromInitialTouch
		}

		// Token: 0x02000415 RID: 1045
		public enum ValueFormat
		{
			// Token: 0x040019D7 RID: 6615
			Pixels,
			// Token: 0x040019D8 RID: 6616
			Screen,
			// Token: 0x040019D9 RID: 6617
			Physical,
			// Token: 0x040019DA RID: 6618
			Direction
		}

		// Token: 0x02000416 RID: 1046
		private class TnVKQKGOhNPlIGmjLGANhCTQlKrN
		{
			// Token: 0x060029AC RID: 10668 RVA: 0x0002E2DB File Offset: 0x0002C4DB
			public TnVKQKGOhNPlIGmjLGANhCTQlKrN(int A_1)
			{
				if (A_1 < 2)
				{
					throw new ArgumentOutOfRangeException("maxSmoothFrames must be >= 2");
				}
				this.WVZdbqSeqAmurXeunOiHTnlxvHOX = A_1;
				this.vYjHnCQVbkvuRaWxMeLGuWEpchOV = new TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI[A_1];
				ArrayTools.Populate<TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI>(this.vYjHnCQVbkvuRaWxMeLGuWEpchOV);
			}

			// Token: 0x060029AD RID: 10669 RVA: 0x000A6E2C File Offset: 0x000A502C
			public void omLoNjSdvJomxtDINazTcOlWPflHA(float A_1, float A_2)
			{
				uint currentFrame = ReInput.currentFrame;
				if (this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA >= 0 && this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA].QWiRhYxwDJvOPSdSPRgflCMHgDmV == currentFrame)
				{
					return;
				}
				this.oIXyIfQBTCLHMhyYEYYIjpmYWhrI();
				TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI aXKwHjQMQBAIFvkzojmsATAOikdI = this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA];
				aXKwHjQMQBAIFvkzojmsATAOikdI.LCxdVoIkoaAsJuFHUjDjUELQvoWX = A_1;
				aXKwHjQMQBAIFvkzojmsATAOikdI.hpcuSyyHjElHoNQNrHdPMkUcdFQcA = A_2;
				aXKwHjQMQBAIFvkzojmsATAOikdI.QWiRhYxwDJvOPSdSPRgflCMHgDmV = currentFrame;
			}

			// Token: 0x060029AE RID: 10670 RVA: 0x000A6E88 File Offset: 0x000A5088
			public Vector2 yGwNxdKuYMbSsgmYrLFRlApcNgQi()
			{
				if (this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA < 0)
				{
					return default(Vector2);
				}
				int num = this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA;
				TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI aXKwHjQMQBAIFvkzojmsATAOikdI = this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[num];
				Vector2 vector = new Vector2(aXKwHjQMQBAIFvkzojmsATAOikdI.LCxdVoIkoaAsJuFHUjDjUELQvoWX, aXKwHjQMQBAIFvkzojmsATAOikdI.hpcuSyyHjElHoNQNrHdPMkUcdFQcA);
				uint num2 = aXKwHjQMQBAIFvkzojmsATAOikdI.QWiRhYxwDJvOPSdSPRgflCMHgDmV;
				int num3 = num;
				int num4 = 1;
				while ((num3 = this.rZYOvLMZTykIVQTQOuovKGvJNLFp(num3, this.WVZdbqSeqAmurXeunOiHTnlxvHOX)) != num)
				{
					TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI aXKwHjQMQBAIFvkzojmsATAOikdI2 = this.vYjHnCQVbkvuRaWxMeLGuWEpchOV[num3];
					if (!TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.reunphnOJMFYjhGPZHOTeUsslxAKA(aXKwHjQMQBAIFvkzojmsATAOikdI2.QWiRhYxwDJvOPSdSPRgflCMHgDmV, num2))
					{
						break;
					}
					vector.x += aXKwHjQMQBAIFvkzojmsATAOikdI2.LCxdVoIkoaAsJuFHUjDjUELQvoWX;
					vector.y += aXKwHjQMQBAIFvkzojmsATAOikdI2.hpcuSyyHjElHoNQNrHdPMkUcdFQcA;
					num2 = aXKwHjQMQBAIFvkzojmsATAOikdI2.QWiRhYxwDJvOPSdSPRgflCMHgDmV;
					num4++;
				}
				if (num4 > 0)
				{
					vector.x /= (float)num4;
					vector.y /= (float)num4;
				}
				return vector;
			}

			// Token: 0x060029AF RID: 10671 RVA: 0x0002E317 File Offset: 0x0002C517
			private void oIXyIfQBTCLHMhyYEYYIjpmYWhrI()
			{
				this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA = TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.KSDhjyuooxTyPplSfnsBuSfEjyxh(this.hkiZjHxwdfxkUuPzzdczkVNkQyIHA, this.WVZdbqSeqAmurXeunOiHTnlxvHOX);
			}

			// Token: 0x060029B0 RID: 10672 RVA: 0x0002E330 File Offset: 0x0002C530
			private static int KSDhjyuooxTyPplSfnsBuSfEjyxh(int A_0, int A_1)
			{
				if (A_0 >= A_1 - 1)
				{
					return 0;
				}
				return ++A_0;
			}

			// Token: 0x060029B1 RID: 10673 RVA: 0x0002E340 File Offset: 0x0002C540
			private int rZYOvLMZTykIVQTQOuovKGvJNLFp(int A_1, int A_2)
			{
				if (A_1 > 0)
				{
					return --A_1;
				}
				return A_2 - 1;
			}

			// Token: 0x060029B2 RID: 10674 RVA: 0x0002E350 File Offset: 0x0002C550
			private static bool reunphnOJMFYjhGPZHOTeUsslxAKA(uint A_0, uint A_1)
			{
				if (A_1 == 0U)
				{
					return A_0 == uint.MaxValue;
				}
				return A_0 == A_1 - 1U;
			}

			// Token: 0x040019DB RID: 6619
			private int WVZdbqSeqAmurXeunOiHTnlxvHOX;

			// Token: 0x040019DC RID: 6620
			private TouchPad.TnVKQKGOhNPlIGmjLGANhCTQlKrN.aXKwHjQMQBAIFvkzojmsATAOikdI[] vYjHnCQVbkvuRaWxMeLGuWEpchOV;

			// Token: 0x040019DD RID: 6621
			private int hkiZjHxwdfxkUuPzzdczkVNkQyIHA = -1;

			// Token: 0x02000417 RID: 1047
			private class aXKwHjQMQBAIFvkzojmsATAOikdI
			{
				// Token: 0x040019DE RID: 6622
				public float LCxdVoIkoaAsJuFHUjDjUELQvoWX;

				// Token: 0x040019DF RID: 6623
				public float hpcuSyyHjElHoNQNrHdPMkUcdFQcA;

				// Token: 0x040019E0 RID: 6624
				public uint QWiRhYxwDJvOPSdSPRgflCMHgDmV;
			}
		}

		// Token: 0x02000418 RID: 1048
		[Serializable]
		public class ValueChangedEventHandler : UnityEvent<Vector2>
		{
		}

		// Token: 0x02000419 RID: 1049
		[Serializable]
		public class TapEventHandler : UnityEvent
		{
		}

		// Token: 0x0200041A RID: 1050
		[Serializable]
		public class PressDownEventHandler : UnityEvent
		{
		}

		// Token: 0x0200041B RID: 1051
		[Serializable]
		public class PressUpEventHandler : UnityEvent
		{
		}
	}
}

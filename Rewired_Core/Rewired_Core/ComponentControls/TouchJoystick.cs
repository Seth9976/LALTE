using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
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
	// Token: 0x02000402 RID: 1026
	[AddComponentMenu("Rewired/Touch Joystick")]
	[DisallowMultipleComponent]
	[Serializable]
	public sealed class TouchJoystick : TouchInteractable
	{
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x0002D120 File Offset: 0x0002B320
		public CustomControllerElementTargetSetForFloat horizontalAxisCustomControllerElement
		{
			get
			{
				return this._horizontalAxisCustomControllerElement;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060028A9 RID: 10409 RVA: 0x0002D128 File Offset: 0x0002B328
		public CustomControllerElementTargetSetForFloat verticalAxisCustomControllerElement
		{
			get
			{
				return this._verticalAxisCustomControllerElement;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x0002D130 File Offset: 0x0002B330
		public CustomControllerElementTargetSetForBoolean tapCustomControllerElement
		{
			get
			{
				return this._tapCustomControllerElement;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060028AB RID: 10411 RVA: 0x0002D138 File Offset: 0x0002B338
		// (set) Token: 0x060028AC RID: 10412 RVA: 0x0002D140 File Offset: 0x0002B340
		public RectTransform stickTransform
		{
			get
			{
				return this._stickTransform;
			}
			set
			{
				if (this._stickTransform == value)
				{
					return;
				}
				this._stickTransform = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060028AD RID: 10413 RVA: 0x0002D15E File Offset: 0x0002B35E
		// (set) Token: 0x060028AE RID: 10414 RVA: 0x0002D166 File Offset: 0x0002B366
		public TouchJoystick.JoystickMode joystickMode
		{
			get
			{
				return this._joystickMode;
			}
			set
			{
				if (this._joystickMode == value)
				{
					return;
				}
				this._joystickMode = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060028AF RID: 10415 RVA: 0x0002D17F File Offset: 0x0002B37F
		// (set) Token: 0x060028B0 RID: 10416 RVA: 0x0002D187 File Offset: 0x0002B387
		public float digitalModeDeadZone
		{
			get
			{
				return this._digitalModeDeadZone;
			}
			set
			{
				value = MathTools.Clamp01(value);
				if (this._digitalModeDeadZone == value)
				{
					return;
				}
				this._digitalModeDeadZone = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x0002D1A8 File Offset: 0x0002B3A8
		// (set) Token: 0x060028B2 RID: 10418 RVA: 0x0002D1B0 File Offset: 0x0002B3B0
		public float stickRange
		{
			get
			{
				return this._stickRange;
			}
			set
			{
				value = MathTools.Clamp(value, 1f, 1000f);
				if (this._stickRange == value)
				{
					return;
				}
				this._stickRange = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060028B3 RID: 10419 RVA: 0x0002D1DB File Offset: 0x0002B3DB
		// (set) Token: 0x060028B4 RID: 10420 RVA: 0x0002D1E3 File Offset: 0x0002B3E3
		public bool scaleStickRange
		{
			get
			{
				return this._scaleStickRange;
			}
			set
			{
				if (this._scaleStickRange == value)
				{
					return;
				}
				this._scaleStickRange = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060028B5 RID: 10421 RVA: 0x0002D1FC File Offset: 0x0002B3FC
		// (set) Token: 0x060028B6 RID: 10422 RVA: 0x0002D204 File Offset: 0x0002B404
		private TouchJoystick.StickBounds brjAtZbVsMFxMbbVCQmXYAktRQUac
		{
			get
			{
				return this._stickBounds;
			}
			set
			{
				if (this._stickBounds == value)
				{
					return;
				}
				this._stickBounds = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x0002D21D File Offset: 0x0002B41D
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x0002D225 File Offset: 0x0002B425
		public TouchJoystick.AxisDirection axesToUse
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

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x0002D23E File Offset: 0x0002B43E
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x0002D246 File Offset: 0x0002B446
		public TouchJoystick.SnapDirections snapDirections
		{
			get
			{
				return this._snapDirections;
			}
			set
			{
				if (this._snapDirections == value)
				{
					return;
				}
				this._snapDirections = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x0002D25F File Offset: 0x0002B45F
		// (set) Token: 0x060028BC RID: 10428 RVA: 0x0002D267 File Offset: 0x0002B467
		public bool snapStickToTouch
		{
			get
			{
				return this._snapStickToTouch;
			}
			set
			{
				if (this._snapStickToTouch == value)
				{
					return;
				}
				this._snapStickToTouch = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x0002D280 File Offset: 0x0002B480
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x0002D288 File Offset: 0x0002B488
		public bool centerStickOnRelease
		{
			get
			{
				return this._centerStickOnRelease;
			}
			set
			{
				if (this._centerStickOnRelease == value)
				{
					return;
				}
				this._centerStickOnRelease = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060028BF RID: 10431 RVA: 0x0002D2A1 File Offset: 0x0002B4A1
		// (set) Token: 0x060028C0 RID: 10432 RVA: 0x0002D2A9 File Offset: 0x0002B4A9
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

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060028C1 RID: 10433 RVA: 0x0002D2C2 File Offset: 0x0002B4C2
		// (set) Token: 0x060028C2 RID: 10434 RVA: 0x0002D2D4 File Offset: 0x0002B4D4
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

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x0002D2ED File Offset: 0x0002B4ED
		// (set) Token: 0x060028C4 RID: 10436 RVA: 0x0002D2F5 File Offset: 0x0002B4F5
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

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x0002D30E File Offset: 0x0002B50E
		// (set) Token: 0x060028C6 RID: 10438 RVA: 0x0002D316 File Offset: 0x0002B516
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

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x0002D33C File Offset: 0x0002B53C
		// (set) Token: 0x060028C8 RID: 10440 RVA: 0x0002D344 File Offset: 0x0002B544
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

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x0002D366 File Offset: 0x0002B566
		// (set) Token: 0x060028CA RID: 10442 RVA: 0x0002D36E File Offset: 0x0002B56E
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

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x0002D38C File Offset: 0x0002B58C
		// (set) Token: 0x060028CC RID: 10444 RVA: 0x0002D394 File Offset: 0x0002B594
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

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x0002D3AD File Offset: 0x0002B5AD
		// (set) Token: 0x060028CE RID: 10446 RVA: 0x0002D3B5 File Offset: 0x0002B5B5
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

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x0002D3CE File Offset: 0x0002B5CE
		// (set) Token: 0x060028D0 RID: 10448 RVA: 0x0002D3D6 File Offset: 0x0002B5D6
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

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x0002D3EF File Offset: 0x0002B5EF
		// (set) Token: 0x060028D2 RID: 10450 RVA: 0x0002D3F7 File Offset: 0x0002B5F7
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

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x0002D410 File Offset: 0x0002B610
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x0002D418 File Offset: 0x0002B618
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

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x0002D431 File Offset: 0x0002B631
		// (set) Token: 0x060028D6 RID: 10454 RVA: 0x0002D439 File Offset: 0x0002B639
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

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x0002D464 File Offset: 0x0002B664
		// (set) Token: 0x060028D8 RID: 10456 RVA: 0x0002D46C File Offset: 0x0002B66C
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

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x0002D485 File Offset: 0x0002B685
		// (set) Token: 0x060028DA RID: 10458 RVA: 0x0002D48D File Offset: 0x0002B68D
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

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x0002D4B8 File Offset: 0x0002B6B8
		// (set) Token: 0x060028DC RID: 10460 RVA: 0x0002D4C0 File Offset: 0x0002B6C0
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
					this._imageRaycastHelper.XAirnyQMgVEOfKycQSuOAyFtPbzG();
				}
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x0002D4EF File Offset: 0x0002B6EF
		public AxisCalibration horizontalAxisCalibration
		{
			get
			{
				return this._axis2D.xAxis.calibration;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x0002D501 File Offset: 0x0002B701
		public AxisCalibration verticalAxisCalibration
		{
			get
			{
				return this._axis2D.yAxis.calibration;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060028DF RID: 10463 RVA: 0x0002D513 File Offset: 0x0002B713
		[Obsolete("Use axis2DCalibration instead.", false)]
		public Axis2DCalibration deadZoneType
		{
			get
			{
				return this._axis2D.calibration;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x0002D513 File Offset: 0x0002B713
		public Axis2DCalibration axis2DCalibration
		{
			get
			{
				return this._axis2D.calibration;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x0002D520 File Offset: 0x0002B720
		// (set) Token: 0x060028E2 RID: 10466 RVA: 0x0002D528 File Offset: 0x0002B728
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

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060028E3 RID: 10467 RVA: 0x0002D531 File Offset: 0x0002B731
		public bool hasPointer
		{
			get
			{
				return this._pointerId != int.MinValue;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x0002D543 File Offset: 0x0002B743
		private bool dYKAXDtULodcXEHiEijWOnLQvFEaA
		{
			get
			{
				return this._lastTapFrame == Time.frameCount;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x0002D552 File Offset: 0x0002B752
		internal StandaloneAxis2D TqleqsfoDfTnvAttaCArtubYFGdWA
		{
			get
			{
				return this._axis2D;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x000A449C File Offset: 0x000A269C
		private Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV> nkwoCnNINWjVhVUFBBGyJbtkpgtdA
		{
			get
			{
				if (this.__moveStartedDelegate == null)
				{
					return this.__moveStartedDelegate = new Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV>(this.WDaeOxEzWweROoINUazNCwWiiAAFc);
				}
				return this.__moveStartedDelegate;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000A44D0 File Offset: 0x000A26D0
		private Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV> qmnjaWmGJnnzMFPtxkFFsRmsbTgb
		{
			get
			{
				if (this.__moveEndedDelegate == null)
				{
					return this.__moveEndedDelegate = new Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV>(this.PXFiGDJeeznjwDhrUCwcKkjDHTTv);
				}
				return this.__moveEndedDelegate;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060028E8 RID: 10472 RVA: 0x0002D55A File Offset: 0x0002B75A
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

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x0002D589 File Offset: 0x0002B789
		private RectTransform PrWUpMcDfvTzDVfVTJNiZBqPqAzN
		{
			get
			{
				if (this._lastClaimSource != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
				{
					return base.transform as RectTransform;
				}
				return base.transform.parent as RectTransform;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x000A4504 File Offset: 0x000A2704
		private float TzGKvLixaAphnxEGiGSYdqdqvbth
		{
			get
			{
				if (Time.frameCount == this._calculatedStickRange_lastUpdatedFrame)
				{
					return this.__calculatedStickRange_cachedValue;
				}
				RectTransform rectTransform = base.fVFAzEDorobIGrwcoBmzFiQpZqoQA;
				RectTransform rectTransform2 = this.PrWUpMcDfvTzDVfVTJNiZBqPqAzN;
				Vector3 vector = new Vector3(0f, this._stickRange, 0f);
				Vector3 vector2 = rectTransform.TransformPoint(vector) - rectTransform.position;
				Vector3 vector3 = rectTransform2.InverseTransformPoint(vector2 + rectTransform2.position);
				float num;
				if (this._scaleStickRange)
				{
					Vector3 lossyScale = rectTransform.lossyScale;
					Vector3 lossyScale2 = rectTransform2.lossyScale;
					if (lossyScale.x != 0f)
					{
						lossyScale2.x /= lossyScale.x;
					}
					if (lossyScale.y != 0f)
					{
						lossyScale2.y /= lossyScale.y;
					}
					if (lossyScale.z != 0f)
					{
						lossyScale2.z /= lossyScale.z;
					}
					if (this._lastClaimSource == TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
					{
						lossyScale2.Scale(base.transform.localScale);
					}
					num = Vector3.Scale(vector3, lossyScale2).magnitude;
				}
				else
				{
					num = vector3.magnitude;
				}
				this.__calculatedStickRange_cachedValue = num;
				this._calculatedStickRange_lastUpdatedFrame = Time.frameCount;
				return num;
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x060028EB RID: 10475 RVA: 0x0002D5B0 File Offset: 0x0002B7B0
		// (remove) Token: 0x060028EC RID: 10476 RVA: 0x0002D5BE File Offset: 0x0002B7BE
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

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x060028ED RID: 10477 RVA: 0x0002D5CC File Offset: 0x0002B7CC
		// (remove) Token: 0x060028EE RID: 10478 RVA: 0x0002D5DA File Offset: 0x0002B7DA
		public event UnityAction<Vector2> StickPositionChangedEvent
		{
			add
			{
				this._onStickPositionChanged.AddListener(value);
			}
			remove
			{
				this._onStickPositionChanged.RemoveListener(value);
			}
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x060028EF RID: 10479 RVA: 0x0002D5E8 File Offset: 0x0002B7E8
		// (remove) Token: 0x060028F0 RID: 10480 RVA: 0x0002D5F6 File Offset: 0x0002B7F6
		public event UnityAction TouchDownEvent
		{
			add
			{
				this._onTouchStarted.AddListener(value);
			}
			remove
			{
				this._onTouchStarted.RemoveListener(value);
			}
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x060028F1 RID: 10481 RVA: 0x0002D604 File Offset: 0x0002B804
		// (remove) Token: 0x060028F2 RID: 10482 RVA: 0x0002D612 File Offset: 0x0002B812
		public event UnityAction TouchUpEvent
		{
			add
			{
				this._onTouchEnded.AddListener(value);
			}
			remove
			{
				this._onTouchEnded.RemoveListener(value);
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x060028F3 RID: 10483 RVA: 0x0002D620 File Offset: 0x0002B820
		// (remove) Token: 0x060028F4 RID: 10484 RVA: 0x0002D62E File Offset: 0x0002B82E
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

		// Token: 0x060028F5 RID: 10485 RVA: 0x000A463C File Offset: 0x000A283C
		[CustomObfuscation(rename = false)]
		private TouchJoystick()
		{
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0002D63C File Offset: 0x0002B83C
		public Vector2 GetValue()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return this._axis2D.rawZero;
			}
			return this._axis2D.value;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x0002D65D File Offset: 0x0002B85D
		public Vector2 GetRawValue()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return this._axis2D.rawZero;
			}
			return this._axis2D.rawValue;
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000A4758 File Offset: 0x000A2958
		public void SetRawValue(Vector2 value)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (this._joystickMode == TouchJoystick.JoystickMode.Digital)
			{
				if (value.sqrMagnitude <= this._digitalModeDeadZone * this._digitalModeDeadZone)
				{
					value.x = 0f;
					value.y = 0f;
				}
				else
				{
					value.Normalize();
				}
			}
			if (this._snapDirections != TouchJoystick.SnapDirections.None)
			{
				value = MathTools.SnapVectorToNearestAngle(value, 360f / (float)this._snapDirections);
				if (value.x != 0f)
				{
					if (MathTools.IsNearZero(value.x, 0.0001f))
					{
						value.x = 0f;
					}
					else if (MathTools.IsNear(value.x, 1f, 0.0001f))
					{
						value.x = 1f;
					}
					else if (MathTools.IsNear(value.x, -1f, 0.0001f))
					{
						value.x = -1f;
					}
				}
				if (value.y != 0f)
				{
					if (MathTools.IsNearZero(value.y, 0.0001f))
					{
						value.y = 0f;
					}
					else if (MathTools.IsNear(value.y, 1f, 0.0001f))
					{
						value.y = 1f;
					}
					else if (MathTools.IsNear(value.y, -1f, 0.0001f))
					{
						value.y = -1f;
					}
				}
			}
			if (this._useXAxis || this._useYAxis)
			{
				this._axis2D.SetRawValue(this._useXAxis ? value.x : 0f, this._useYAxis ? value.y : 0f);
			}
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x0002D67E File Offset: 0x0002B87E
		public void SetDefaultPosition()
		{
			this.NYGmVJqsnBffbCsURnHyACYuePwm(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.anchoredPosition);
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x0002D691 File Offset: 0x0002B891
		private void NYGmVJqsnBffbCsURnHyACYuePwm(Vector2 A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._origAnchoredPosition = A_1;
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x0002D6A3 File Offset: 0x0002B8A3
		public void ReturnToDefaultPosition(bool instant)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.avYVmkTIsoWtTrTCUtGTLwvQPOqL(this._origAnchoredPosition, PositionType.Anchored, !instant && this._animateOnReturn, this._returnSpeed, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardHome);
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x0002D6CE File Offset: 0x0002B8CE
		public void ReturnToDefaultPosition()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.ReturnToDefaultPosition(false);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x000A4900 File Offset: 0x000A2B00
		[CustomObfuscation(rename = false)]
		internal override void Awake()
		{
			base.Awake();
			if (!Application.isPlaying)
			{
				return;
			}
			this._origAnchoredPosition = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.anchoredPosition;
			if (this._stickTransform != null)
			{
				this._origStickAnchoredPosition = this._stickTransform.anchoredPosition;
			}
			this.SetRawValue(this.TqleqsfoDfTnvAttaCArtubYFGdWA.rawZero);
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0002D6E0 File Offset: 0x0002B8E0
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

		// Token: 0x060028FF RID: 10495 RVA: 0x0002D6F7 File Offset: 0x0002B8F7
		[CustomObfuscation(rename = false)]
		internal override void OnDisable()
		{
			base.OnDisable();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._axis2D.Deinitialize();
			this.whyElwjGWpdwYihEjDQCFRVEZuNc();
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x0002D719 File Offset: 0x0002B919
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

		// Token: 0x06002901 RID: 10497 RVA: 0x0002D736 File Offset: 0x0002B936
		internal override void MNgFrCujKeCDBKGisUtItwvkrBAUA()
		{
			base.MNgFrCujKeCDBKGisUtItwvkrBAUA();
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this.zMqlLncLIXPIJipAKdtpXUVZEdnA();
			this.aitBuecngAXkBsCNdOJrtwAKXqPE();
			this.VeyglzAPfeZbCYsrslWTgdECriIn();
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0002D759 File Offset: 0x0002B959
		internal override bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			if (!base.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return false;
			}
			this.HnPbWgIFJNBDanJGpxEXZxtFNDPT();
			this._axis2D.Initialize();
			return true;
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000A495C File Offset: 0x000A2B5C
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
			Vector2 value = this._axis2D.value;
			if (this._useXAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._horizontalAxisCustomControllerElement, value.x, this._axis2D.xAxis.buttonActivationThreshold);
			}
			if (this._useYAxis)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._verticalAxisCustomControllerElement, value.y, this._axis2D.yAxis.buttonActivationThreshold);
			}
			if (this._allowTap)
			{
				base.TFzSnmRAgIGZGStLrHZVKKJWEGUS(this._tapCustomControllerElement, this.dYKAXDtULodcXEHiEijWOnLQvFEaA);
			}
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0002D777 File Offset: 0x0002B977
		internal override void pTenyXLBTjpRqwpCEsqjEcNOYEcP()
		{
			base.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
			this._axis2D.ValueChangedEvent += this.ptWzEsqAiFZTVmSqJkRSoUEvZeng;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x0002D796 File Offset: 0x0002B996
		internal override void UoLSJoiBIheYPTxGTPWfzYvWsanT()
		{
			base.UoLSJoiBIheYPTxGTPWfzYvWsanT();
			this._axis2D.ValueChangedEvent -= this.ptWzEsqAiFZTVmSqJkRSoUEvZeng;
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0002D7B5 File Offset: 0x0002B9B5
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

		// Token: 0x06002907 RID: 10503 RVA: 0x000A49F8 File Offset: 0x000A2BF8
		internal override void whyElwjGWpdwYihEjDQCFRVEZuNc()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._pointerId = int.MinValue;
			this._realMousePointerId = int.MinValue;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
			this._pointerDownIsFake = false;
			this._lastPressAnchoredPosition = Vector2.zero;
			this._lastPressStartingValue = Vector2.zero;
			this._calculatedStickRange_lastUpdatedFrame = -1;
			this._lastTapFrame = -1;
			this._isEligibleForTap = false;
			if (this._returnOnRelease && this._isMovedFromDefaultPosition && (this._moveToTouchPosition || this._followTouchPosition))
			{
				this.ReturnToDefaultPosition(true);
			}
			this._isMovedFromDefaultPosition = false;
			this._isMoving = false;
			this._moveDirection = TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.None;
			this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
			this._axis2D.Clear();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000A4AB8 File Offset: 0x000A2CB8
		internal override void BEwfxtQDOyGzCpjunENyQsrcIqeU()
		{
			base.BEwfxtQDOyGzCpjunENyQsrcIqeU();
			if (this._hierarchyValueChangedHandlers == null)
			{
				this._hierarchyValueChangedHandlers = new inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchJoystick.IValueChangedHandler, Vector2>(TouchJoystick.xEMGAkMhhbeFziwKeepgtEvLAJDsA);
			}
			this._hierarchyValueChangedHandlers.GetHandlers(base.transform);
			if (this._hierarchyStickPositionChangedHandlers == null)
			{
				this._hierarchyStickPositionChangedHandlers = new inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchJoystick.IStickPositionChangedHandler, Vector2>(TouchJoystick.TaUGMiDJqqcpkcJAiLUoqPeBEyBZe);
			}
			this._hierarchyStickPositionChangedHandlers.GetHandlers(base.transform);
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000A4B20 File Offset: 0x000A2D20
		public override void ClearValue()
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			this._axis2D.Clear();
			this._lastTapFrame = -1;
			if (this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
			{
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalAxisCustomControllerElement);
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._verticalAxisCustomControllerElement);
				base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._tapCustomControllerElement);
			}
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0002D7D2 File Offset: 0x0002B9D2
		internal override bool izarFWTvJGEwmJMjWUHnnhQLXhBF()
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && base.PtSREMhhJXEmbrypczTShWxHWdzI() && this.BBvDIMAOAiufojeDYfLqIKXgaFHyB;
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x0002D7EE File Offset: 0x0002B9EE
		internal override bool lLOwqVNMwzbEhScCtpPhjIxrQYoQ(GameObject A_1)
		{
			return !(A_1 == null) && (base.lLOwqVNMwzbEhScCtpPhjIxrQYoQ(A_1) || (this._workingTouchRegion != null && this._workingTouchRegion.gameObject == A_1));
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0002D827 File Offset: 0x0002BA27
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			this._horizontalAxisCustomControllerElement.ClearElementCaches();
			this._verticalAxisCustomControllerElement.ClearElementCaches();
			this._tapCustomControllerElement.ClearElementCaches();
			this.VeyglzAPfeZbCYsrslWTgdECriIn();
			this.vlKphtYHCzAxeFcPkSanNsLbsQqlA();
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x0002D856 File Offset: 0x0002BA56
		private void vlKphtYHCzAxeFcPkSanNsLbsQqlA()
		{
			if (!this._manageRaycasting)
			{
				return;
			}
			this._imageRaycastHelper.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, this.DoUWEVLQJCcwjOzGxXuvsgMBXXwL());
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0002D878 File Offset: 0x0002BA78
		private bool DoUWEVLQJCcwjOzGxXuvsgMBXXwL()
		{
			return !(this._workingTouchRegion != null) || !this._useTouchRegionOnly;
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x000A4B84 File Offset: 0x000A2D84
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
			A_1.BeginDragEvent += this.DlenwdtyiNrdtRTvXsXPvUhuPxaB;
			A_1.DragEvent += this.zWPHszpjmCYSVEevhPWrVlMyfsus;
			A_1.EndDragEvent += this.kPFcEyFEAHgdJydwbyDzvUeFtyLy;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000A4C20 File Offset: 0x000A2E20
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
			A_1.BeginDragEvent -= this.DlenwdtyiNrdtRTvXsXPvUhuPxaB;
			A_1.DragEvent -= this.zWPHszpjmCYSVEevhPWrVlMyfsus;
			A_1.EndDragEvent -= this.kPFcEyFEAHgdJydwbyDzvUeFtyLy;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x0002D893 File Offset: 0x0002BA93
		private void VeyglzAPfeZbCYsrslWTgdECriIn()
		{
			if (this._workingTouchRegion == this._touchRegion)
			{
				return;
			}
			this.iZJjjzLsDvTzfKfatfqynYlJZOYj(this._workingTouchRegion);
			this._workingTouchRegion = this._touchRegion;
			this.gjQyONBDBvHXXAFZqCESgSjJnIkX(this._workingTouchRegion);
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000A4CB8 File Offset: 0x000A2EB8
		private void kQaheBjPWxmfwxTTPPBRekYtKbTDb(Vector2 A_1, bool A_2, float A_3, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_4)
		{
			RectTransform rectTransform = base.transform.parent as RectTransform;
			Vector2 vector = ntEqAWozubCYBOHPNreMGLkDFYgV.SNonaEPAWvlIEgNRBfcQEwLfgIew(base.ocDWHOwGPKzWPsVuyyfuaghWHdaP, rectTransform, A_1);
			Vector2 pivot = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.pivot;
			Vector2 sizeDelta = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.sizeDelta;
			Vector3 localScale = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.localScale;
			vector += new Vector2((pivot.x - 0.5f) * sizeDelta.x * localScale.x, (pivot.y - 0.5f) * sizeDelta.y * localScale.y);
			this.avYVmkTIsoWtTrTCUtGTLwvQPOqL(vector, PositionType.Local, A_2, A_3, A_4);
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000A4D58 File Offset: 0x000A2F58
		private void avYVmkTIsoWtTrTCUtGTLwvQPOqL(Vector2 A_1, PositionType A_2, bool A_3, float A_4, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_5)
		{
			if (this._isMoving && A_3 && this._moveDirection == A_5)
			{
				return;
			}
			if (this._isMoving && this._coroutineMove != null)
			{
				this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
				this._isMoving = false;
				this._moveDirection = TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.None;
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
				this._coroutineMove = this.aNrjnOycNzDVrtcqBKHpfgNHrxtA(A_1, A_2, A_4, A_5);
				base.StartCoroutine(this._coroutineMove);
				this._moveDirection = A_5;
				this._isMovedFromDefaultPosition = true;
				this.nkwoCnNINWjVhVUFBBGyJbtkpgtdA.Invoke(A_5);
				return;
			}
			this.nkwoCnNINWjVhVUFBBGyJbtkpgtdA.Invoke(A_5);
			this.GdKtxFvqvPyfNuEehatGxmzmiqoL(A_5, A_1, A_2);
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x0002D8CD File Offset: 0x0002BACD
		private IEnumerator aNrjnOycNzDVrtcqBKHpfgNHrxtA(Vector2 A_1, PositionType A_2, float A_3, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_4)
		{
			if (A_3 > 0f)
			{
				RectTransform rectTransform = base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA;
				Vector2 vector = ntEqAWozubCYBOHPNreMGLkDFYgV.jCUfplpuREMIolmRnJbMyiCzddLdA(rectTransform, A_2);
				float magnitude = (A_1 - vector).magnitude;
				if (magnitude >= 0.01f)
				{
					this._isMoving = true;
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

		// Token: 0x06002915 RID: 10517 RVA: 0x000A4EE0 File Offset: 0x000A30E0
		private void GdKtxFvqvPyfNuEehatGxmzmiqoL(TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_1, Vector2 A_2, PositionType A_3)
		{
			ntEqAWozubCYBOHPNreMGLkDFYgV.cSzbDoAqHvYnBVSFtIeeChrDJDugB(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA, A_2, A_3);
			this._isMoving = false;
			this._moveDirection = TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.None;
			if (A_1 == TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardHome)
			{
				this._isMovedFromDefaultPosition = false;
			}
			else if (A_1 == TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardTouch)
			{
				this._isMovedFromDefaultPosition = true;
			}
			this.sdkqMAINBpYwZzEkyTcQwJtltKjx();
			this.qmnjaWmGJnnzMFPtxkFFsRmsbTgb.Invoke(A_1);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000A4F38 File Offset: 0x000A3138
		private void WDaeOxEzWweROoINUazNCwWiiAAFc(TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_1)
		{
			if (this._manageRaycasting)
			{
				bool flag = false;
				bool flag2 = false;
				if (((this._followTouchPosition && this.stayActiveOnSwipeOut) || (!this._followTouchPosition && this._workingTouchRegion != null && !this._useTouchRegionOnly && this._moveToTouchPosition)) && this._returnOnRelease && A_1 == TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardTouch)
				{
					flag = true;
					flag2 = false;
				}
				if (flag)
				{
					this._imageRaycastHelper.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, flag2);
				}
			}
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000A4FAC File Offset: 0x000A31AC
		private void PXFiGDJeeznjwDhrUCwcKkjDHTTv(TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV A_1)
		{
			if (this._manageRaycasting)
			{
				bool flag = false;
				bool flag2 = false;
				if (((this._followTouchPosition && this.stayActiveOnSwipeOut) || (!this._followTouchPosition && this._workingTouchRegion != null && !this._useTouchRegionOnly && this._moveToTouchPosition)) && this._returnOnRelease && A_1 == TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardHome)
				{
					flag = true;
					flag2 = this.DoUWEVLQJCcwjOzGxXuvsgMBXXwL();
				}
				if (flag)
				{
					this._imageRaycastHelper.rZfBBNEQFIJnyJbjOpHjttOxYOHO(base.transform, flag2);
				}
			}
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000A5028 File Offset: 0x000A3228
		private void sdkqMAINBpYwZzEkyTcQwJtltKjx()
		{
			if (this._coroutineMove != null)
			{
				try
				{
					base.StopCoroutine(this._coroutineMove);
				}
				catch
				{
				}
				this._coroutineMove = null;
			}
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000A5068 File Offset: 0x000A3268
		private void VASemwiCLwKTkieGLGGErPFwptPaA(int A_1, Vector2 A_2, PositionType A_3)
		{
			if (!TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(A_1))
			{
				return;
			}
			this.avYVmkTIsoWtTrTCUtGTLwvQPOqL(ntEqAWozubCYBOHPNreMGLkDFYgV.jCUfplpuREMIolmRnJbMyiCzddLdA(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA, A_3) + A_2, A_3, false, 0f, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardTouch);
			if (this._lastClaimSource == TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
			{
				this._lastPressAnchoredPosition += A_2;
			}
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000A50C0 File Offset: 0x000A32C0
		private void aitBuecngAXkBsCNdOJrtwAKXqPE()
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (TouchInteractable.hLWxlndKHDyTvyZmwBGHsCAVMvIQ(this.MsgdEBGapkfASGpoJIgdgUlvDKAw))
			{
				if (this._pointerDownIsFake)
				{
					PointerEventData pointerEventData = this.eUxXWhsPOfxAahXvwMgNOkgNuuhN(this.MsgdEBGapkfASGpoJIgdgUlvDKAw, (this._workingTouchRegion != null && this._useTouchRegionOnly) ? this._workingTouchRegion.gameObject : ((this._stickTransform != null) ? this._stickTransform.gameObject : base.gameObject));
					if (pointerEventData != null)
					{
						this.DiljxyzdavxTImgGeVhYsMaDmEfp(pointerEventData, this._lastClaimSource);
					}
				}
				return;
			}
			PointerEventData pointerEventData2 = this.KlomyffNAnmiwUWVDhraEcgrhlHi(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
			if (pointerEventData2 != null && pointerEventData2.pointerPress != null)
			{
				this.KErBFncgFzTjniHpqHplHwvcjZzcB(pointerEventData2);
				return;
			}
			this.FUkTmnyDEEMmBDbQCLKRLJFZufUA();
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000A517C File Offset: 0x000A337C
		private void zMqlLncLIXPIJipAKdtpXUVZEdnA()
		{
			if (!this.hasPointer)
			{
				return;
			}
			Vector2 vector = TouchInteractable.YSeCPzwFZCIeiPLMtdsYKAtoRUpd(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
			this.JUdDpzQaVLIKEJqnmZNcDgbtqybk(ref vector);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000A51AC File Offset: 0x000A33AC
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

		// Token: 0x0600291D RID: 10525 RVA: 0x0002D8F9 File Offset: 0x0002BAF9
		private bool CsFvrzoOUsGBkiSbXIWfxIiDTSAi()
		{
			return this._followTouchPosition && (!(this._touchRegion != null) || !this._useTouchRegionOnly);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x0002D91E File Offset: 0x0002BB1E
		private void csEyVivDQzoGlrweKQuMQFGaLJti()
		{
			this._pointerId = int.MinValue;
			this._realMousePointerId = int.MinValue;
			this._lastClaimSource = TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local;
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000A5218 File Offset: 0x000A3418
		private bool VnPsMEieSsXbltNOUOAXFWiLesGx(int A_1)
		{
			return A_1 != int.MinValue && this._pointerId != int.MinValue && (this._pointerId == A_1 || (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1) && this._realMousePointerId != int.MinValue && A_1 == this._realMousePointerId));
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000A526C File Offset: 0x000A346C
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

		// Token: 0x06002921 RID: 10529 RVA: 0x000A5434 File Offset: 0x000A3634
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

		// Token: 0x06002922 RID: 10530 RVA: 0x000A549C File Offset: 0x000A369C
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

		// Token: 0x06002923 RID: 10531 RVA: 0x0002D93D File Offset: 0x0002BB3D
		private void KErBFncgFzTjniHpqHplHwvcjZzcB(PointerEventData A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.OnPointerUp(A_1);
			this.oJPYSntjVRnmoRwVDgZQdPydPVKo(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0002D957 File Offset: 0x0002BB57
		private void DiljxyzdavxTImgGeVhYsMaDmEfp(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
		{
			if (A_1 == null)
			{
				return;
			}
			if (A_2 == TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local)
			{
				this.OnDrag(A_1);
			}
			else
			{
				if (A_2 != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
				{
					throw new NotImplementedException();
				}
				this.zWPHszpjmCYSVEevhPWrVlMyfsus(A_1);
			}
			this.oJPYSntjVRnmoRwVDgZQdPydPVKo(this.MsgdEBGapkfASGpoJIgdgUlvDKAw);
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000A5530 File Offset: 0x000A3730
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

		// Token: 0x06002926 RID: 10534 RVA: 0x000A55C4 File Offset: 0x000A37C4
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
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000A5644 File Offset: 0x000A3844
		private void VvprdUXsRpoGZcyGTjtAuYGobjeO(TouchJoystick.AxisDirection A_1)
		{
			bool flag = A_1 == TouchJoystick.AxisDirection.Both || A_1 == TouchJoystick.AxisDirection.Horizontal;
			if (this._useXAxis != flag)
			{
				this._useXAxis = flag;
				if (!flag && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					int targetCount = this._horizontalAxisCustomControllerElement.targetCount;
					for (int i = 0; i < targetCount; i++)
					{
						base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._horizontalAxisCustomControllerElement[i]);
					}
				}
			}
			bool flag2 = A_1 == TouchJoystick.AxisDirection.Both || A_1 == TouchJoystick.AxisDirection.Vertical;
			if (this._useYAxis != flag2)
			{
				this._useYAxis = flag2;
				if (!flag2 && this.ldcnOdEgUArlYDiFmxNwkiulDLNn)
				{
					int targetCount2 = this._verticalAxisCustomControllerElement.targetCount;
					for (int j = 0; j < targetCount2; j++)
					{
						base.RSWmlfbhZHOlNoAFouVXPmljbOsJA.ClearElementValue(this._verticalAxisCustomControllerElement[j]);
					}
				}
			}
			this._axesToUse = A_1;
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000A570C File Offset: 0x000A390C
		private void lqDoqcndTvruwhYpnHAXdEQagVMC(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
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

		// Token: 0x06002929 RID: 10537 RVA: 0x0002D989 File Offset: 0x0002BB89
		private void WvNcmgePStUtZhITXyKynGnGuBtp(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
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

		// Token: 0x0600292A RID: 10538 RVA: 0x000A575C File Offset: 0x000A395C
		private void EJqoRlAeUcGNtDBijjhqZRJQvDqAA(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
		{
			if (this.hasPointer && !this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			bool flag = TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1.pointerId);
			bool flag2 = false;
			TouchInteractable.MouseButtonFlags mouseButtonFlags;
			if (A_2 != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local)
			{
				if (A_2 != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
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
				GameObject gameObject;
				if (A_2 != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local)
				{
					if (A_2 != TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion)
					{
						throw new NotImplementedException();
					}
					gameObject = this._workingTouchRegion.gameObject;
				}
				else
				{
					gameObject = base.gameObject;
				}
				PointerEventData pointerEventData = this.pEHzKIQsOeXuPFkzKuTwxzpEyDlC((this._realMousePointerId != int.MinValue) ? this._realMousePointerId : A_1.pointerId, gameObject);
				if (pointerEventData != null)
				{
					this.lqDoqcndTvruwhYpnHAXdEQagVMC(pointerEventData, A_2);
					if (this.BBvDIMAOAiufojeDYfLqIKXgaFHyB)
					{
						this._pointerDownIsFake = true;
					}
				}
			}
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = true;
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000A5880 File Offset: 0x000A3A80
		private void guCiGGtGbaNJNtSFtadDjJOHDpUKA(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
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

		// Token: 0x0600292C RID: 10540 RVA: 0x0002D9BD File Offset: 0x0002BBBD
		private void hvmGcLxlJgaboAxrYRcmBRizMzql(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (!this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			base.OnBeginDrag(A_1);
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000A58D0 File Offset: 0x000A3AD0
		private void IwPttcUjytAWPapQeYiubqPpvXWu(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (!this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			RectTransform rectTransform = this.PrWUpMcDfvTzDVfVTJNiZBqPqAzN;
			Vector2 vector;
			if (this._snapStickToTouch)
			{
				vector = ntEqAWozubCYBOHPNreMGLkDFYgV.HSpMaOTUrGAFqwamhNSFWwRchkLb(base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA, rectTransform, base.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.rect.center);
			}
			else
			{
				vector = this._lastPressAnchoredPosition;
			}
			if (!this._centerStickOnRelease && !this._snapStickToTouch)
			{
				vector -= this._lastPressStartingValue * this.TzGKvLixaAphnxEGiGSYdqdqvbth;
			}
			Vector2 vector2 = ntEqAWozubCYBOHPNreMGLkDFYgV.morqGqRdBomUoBulvbEIRiSwPRxv(base.ocDWHOwGPKzWPsVuyyfuaghWHdaP, rectTransform, A_1.position);
			Vector2 vector3 = new Vector2(this._useXAxis ? (vector2.x - vector.x) : 0f, this._useYAxis ? (vector2.y - vector.y) : 0f);
			Vector2 vector4;
			if (this._stickBounds == TouchJoystick.StickBounds.Circle)
			{
				vector4 = Vector2.ClampMagnitude(vector3, this.TzGKvLixaAphnxEGiGSYdqdqvbth);
			}
			else
			{
				if (this._stickBounds != TouchJoystick.StickBounds.Square)
				{
					throw new NotImplementedException();
				}
				vector4 = MathTools.Clamp(vector3, -this.TzGKvLixaAphnxEGiGSYdqdqvbth, this.TzGKvLixaAphnxEGiGSYdqdqvbth);
			}
			Vector2 vector5 = vector4 / this.TzGKvLixaAphnxEGiGSYdqdqvbth;
			this.SetRawValue(vector5);
			if (this._followTouchPosition)
			{
				if (this._stickBounds == TouchJoystick.StickBounds.Circle)
				{
					if (vector3.sqrMagnitude > this.TzGKvLixaAphnxEGiGSYdqdqvbth)
					{
						Vector2 vector6 = new Vector2(this._useXAxis ? (vector3.x - vector4.x) : 0f, this._useXAxis ? (vector3.y - vector4.y) : 0f);
						this.VASemwiCLwKTkieGLGGErPFwptPaA(this.MsgdEBGapkfASGpoJIgdgUlvDKAw, vector6, PositionType.Anchored);
					}
				}
				else
				{
					if (this._stickBounds != TouchJoystick.StickBounds.Square)
					{
						throw new NotImplementedException();
					}
					bool flag = Mathf.Abs(vector3.x) > this.TzGKvLixaAphnxEGiGSYdqdqvbth;
					bool flag2 = Mathf.Abs(vector3.y) > this.TzGKvLixaAphnxEGiGSYdqdqvbth;
					if (flag || flag2)
					{
						Vector2 vector7 = new Vector2((this._useXAxis && flag) ? (vector3.x - vector4.x) : 0f, (this._useXAxis && flag2) ? (vector3.y - vector4.y) : 0f);
						this.VASemwiCLwKTkieGLGGErPFwptPaA(this.MsgdEBGapkfASGpoJIgdgUlvDKAw, vector7, PositionType.Anchored);
					}
				}
			}
			base.OnDrag(A_1);
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0002D9DE File Offset: 0x0002BBDE
		private void GaJAdwhESbNifLxnGYLXjycTqbwaA(PointerEventData A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_2)
		{
			if (!this.hasPointer)
			{
				return;
			}
			if (!this.VnPsMEieSsXbltNOUOAXFWiLesGx(A_1.pointerId))
			{
				return;
			}
			base.OnEndDrag(A_1);
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000A5B1C File Offset: 0x000A3D1C
		private void IbIWQekyIbpkIumUVLeKKunNGaBb(int A_1, Vector2 A_2, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA A_3)
		{
			this._pointerId = A_1;
			this._lastClaimSource = A_3;
			this._isEligibleForTap = true;
			this._lastPressAnchoredPosition = ntEqAWozubCYBOHPNreMGLkDFYgV.morqGqRdBomUoBulvbEIRiSwPRxv(base.ocDWHOwGPKzWPsVuyyfuaghWHdaP, this.PrWUpMcDfvTzDVfVTJNiZBqPqAzN, A_2);
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = true;
			this._lastPressStartingValue.x = MathTools.Clamp(this._axis2D.value.x, -1f, 1f);
			this._lastPressStartingValue.y = MathTools.Clamp(this._axis2D.value.y, -1f, 1f);
			this._touchStartTime = Time.realtimeSinceStartup;
			this._touchStartPosition = A_2;
			if (A_3 == TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion && (this._moveToTouchPosition || this._followTouchPosition))
			{
				if (this._followTouchPosition)
				{
					this.kQaheBjPWxmfwxTTPPBRekYtKbTDb(A_2, false, 0f, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardTouch);
				}
				else
				{
					this.kQaheBjPWxmfwxTTPPBRekYtKbTDb(A_2, this._animateOnMoveToTouch, this._moveToTouchSpeed, TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV.TowardTouch);
				}
			}
			if (this._onTouchStarted != null)
			{
				this._onTouchStarted.Invoke();
			}
			PointerEventData pointerEventData = this.eUxXWhsPOfxAahXvwMgNOkgNuuhN(this._pointerId, (A_3 == TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion) ? this._workingTouchRegion.gameObject : ((this._stickTransform != null) ? this._stickTransform.gameObject : base.gameObject));
			if (pointerEventData != null)
			{
				this.DiljxyzdavxTImgGeVhYsMaDmEfp(pointerEventData, A_3);
			}
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000A5C60 File Offset: 0x000A3E60
		private void FUkTmnyDEEMmBDbQCLKRLJFZufUA()
		{
			this.csEyVivDQzoGlrweKQuMQFGaLJti();
			bool flag = this._allowTap && this._isEligibleForTap;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			this._pointerDownIsFake = false;
			this._lastPressAnchoredPosition = Vector2.zero;
			this._lastPressStartingValue = Vector2.zero;
			if ((this._followTouchPosition || this._moveToTouchPosition) && this._returnOnRelease && this._isMovedFromDefaultPosition)
			{
				this.ReturnToDefaultPosition();
			}
			if (this._centerStickOnRelease)
			{
				this.SetRawValue(this._axis2D.rawZero);
			}
			if (this._onTouchEnded != null)
			{
				this._onTouchEnded.Invoke();
			}
			this._isEligibleForTap = false;
			if (flag)
			{
				this._lastTapFrame = Time.frameCount + 1;
				this._onTap.Invoke();
			}
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x0002D9FF File Offset: 0x0002BBFF
		internal override void HMxoPQOVTNLMIXIDuYscGjpevZmp(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerUp))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.WvNcmgePStUtZhITXyKynGnGuBtp(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x0002DA3E File Offset: 0x0002BC3E
		internal override void oPvOuLscCMSFKXeryZOZpQgrWXas(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerDown))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.lqDoqcndTvruwhYpnHAXdEQagVMC(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x0002DA7D File Offset: 0x0002BC7D
		internal override void yccrWvNOZsEZhvnmUoHRAdiYWVtE(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerEnter))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.EJqoRlAeUcGNtDBijjhqZRJQvDqAA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x0002DABC File Offset: 0x0002BCBC
		internal override void ZqGdrlsnRUQURhknGrjcdjvhfxJT(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerExit))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.guCiGGtGbaNJNtSFtadDjJOHDpUKA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x0002DAFB File Offset: 0x0002BCFB
		internal override void ROkgLYHKLylShjdayGaTcaHktJbS(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.BeginDrag))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.hvmGcLxlJgaboAxrYRcmBRizMzql(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x0002DB3B File Offset: 0x0002BD3B
		internal override void OIVzOMEqKfLkndybfbOaETwDLclU(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.Drag))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.IwPttcUjytAWPapQeYiubqPpvXWu(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x0002DB7A File Offset: 0x0002BD7A
		internal override void GtjidFxOoksophquabNnNwCzpHWh(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.EndDrag))
			{
				return;
			}
			if (this._workingTouchRegion != null && this._useTouchRegionOnly)
			{
				return;
			}
			this.GaJAdwhESbNifLxnGYLXjycTqbwaA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.Local);
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x0002DBBA File Offset: 0x0002BDBA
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
			this.lqDoqcndTvruwhYpnHAXdEQagVMC(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x0002DBE7 File Offset: 0x0002BDE7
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
			this.WvNcmgePStUtZhITXyKynGnGuBtp(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x0002DC14 File Offset: 0x0002BE14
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
			this.EJqoRlAeUcGNtDBijjhqZRJQvDqAA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x0002DC41 File Offset: 0x0002BE41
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
			this.guCiGGtGbaNJNtSFtadDjJOHDpUKA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x0002DC6E File Offset: 0x0002BE6E
		private void DlenwdtyiNrdtRTvXsXPvUhuPxaB(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.BeginDrag))
			{
				return;
			}
			this.hvmGcLxlJgaboAxrYRcmBRizMzql(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		private void zWPHszpjmCYSVEevhPWrVlMyfsus(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.Drag))
			{
				return;
			}
			this.IwPttcUjytAWPapQeYiubqPpvXWu(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x0002DCC9 File Offset: 0x0002BEC9
		private void kPFcEyFEAHgdJydwbyDzvUeFtyLy(PointerEventData A_1)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, this._touchRegion.allowedMouseButtons, EventTriggerType.EndDrag))
			{
				return;
			}
			this.GaJAdwhESbNifLxnGYLXjycTqbwaA(A_1, TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA.TouchRegion);
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000A5D1C File Offset: 0x000A3F1C
		private void ptWzEsqAiFZTVmSqJkRSoUEvZeng(Vector2 A_1)
		{
			base.VmrZeetyJfLoqSfZtCECVTqtWwGQ(null);
			Vector2 vector = A_1;
			if (this._axis2D.xAxis.calibration.invert)
			{
				vector.x *= -1f;
			}
			if (this._axis2D.yAxis.calibration.invert)
			{
				vector.y *= -1f;
			}
			vector = MathTools.Clamp(vector, -1f, 1f);
			if (this._stickTransform != null)
			{
				RectTransform rectTransform = this.PrWUpMcDfvTzDVfVTJNiZBqPqAzN;
				Vector3 vector2 = vector * this.TzGKvLixaAphnxEGiGSYdqdqvbth;
				vector2 += rectTransform.InverseTransformPoint(base.transform.position);
				Vector3 vector3 = rectTransform.TransformPoint(vector2);
				Vector3 vector4 = this._stickTransform.parent.InverseTransformPoint(vector3);
				Vector2 vector5 = ntEqAWozubCYBOHPNreMGLkDFYgV.WMTUhhRdiZqlNvdBmwFvYYvBhLlw(this._stickTransform.parent as RectTransform, vector4);
				vector5 += this._origStickAnchoredPosition;
				this._stickTransform.anchoredPosition = vector5;
			}
			this._hierarchyValueChangedHandlers.ExecuteOnAll(A_1);
			this._hierarchyStickPositionChangedHandlers.ExecuteOnAll(vector);
			this._onValueChanged.Invoke(A_1);
			this._onStickPositionChanged.Invoke(vector);
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002940 RID: 10560 RVA: 0x0002DCF7 File Offset: 0x0002BEF7
		internal static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IValueChangedHandler, Vector2> xEMGAkMhhbeFziwKeepgtEvLAJDsA
		{
			get
			{
				if (TouchJoystick.__valueChangedHandlerDelegate == null)
				{
					TouchJoystick.__valueChangedHandlerDelegate = new inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IValueChangedHandler, Vector2>(TouchJoystick.gVHhLBjfsOFwvZLGmhULWymnQrnN.<>9.rAguZRVGznMswxSLeBGWBaZXfFTn);
				}
				return TouchJoystick.__valueChangedHandlerDelegate;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002941 RID: 10561 RVA: 0x0002DD29 File Offset: 0x0002BF29
		internal static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IStickPositionChangedHandler, Vector2> TaUGMiDJqqcpkcJAiLUoqPeBEyBZe
		{
			get
			{
				if (TouchJoystick.__stickPositionChangedHandlerDelegate == null)
				{
					TouchJoystick.__stickPositionChangedHandlerDelegate = new inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IStickPositionChangedHandler, Vector2>(TouchJoystick.gVHhLBjfsOFwvZLGmhULWymnQrnN.<>9.OTxaCrLjrsGlgLPhEBBdpqMHhsOr);
				}
				return TouchJoystick.__stickPositionChangedHandlerDelegate;
			}
		}

		// Token: 0x0400193C RID: 6460
		private const float MAX_MOVE_SPEED = 20f;

		// Token: 0x0400193D RID: 6461
		[Tooltip("The Custom Controller element(s) that will receive input values from the joystick's X axis.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private CustomControllerElementTargetSetForFloat _horizontalAxisCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x0400193E RID: 6462
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The Custom Controller element(s) that will receive input values from the joystick's Y axis.")]
		private CustomControllerElementTargetSetForFloat _verticalAxisCustomControllerElement = new CustomControllerElementTargetSetForFloat();

		// Token: 0x0400193F RID: 6463
		[Tooltip("The Custom Controller element that will receive input values from taps.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private CustomControllerElementTargetSetForBoolean _tapCustomControllerElement = new CustomControllerElementTargetSetForBoolean();

		// Token: 0x04001940 RID: 6464
		[Tooltip("The Rect Transform of the stick disc. This is moved around by the user when manipulating the joystick.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private RectTransform _stickTransform;

		// Token: 0x04001941 RID: 6465
		[Tooltip("The joystick's mode of operation. Set this to Digital to simulate a D-Pad which has only On/Off states. If you want mimic a real D-Pad, you should also set Snap Directions to 8.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private TouchJoystick.JoystickMode _joystickMode;

		// Token: 0x04001942 RID: 6466
		[CustomObfuscation(rename = false)]
		[Tooltip("A dead zone which is applied when Stick Mode is set to Digital. This is used to filter out tiny stick movements near 0, 0.")]
		[Range(0f, 1f)]
		[SerializeField]
		private float _digitalModeDeadZone = 0.3f;

		// Token: 0x04001943 RID: 6467
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The range of movement of the stick in Canvas pixels. The larger the number, the further the stick must be moved from center to register movement.")]
		[Range(0.01f, 1000f)]
		private float _stickRange = 60f;

		// Token: 0x04001944 RID: 6468
		[Tooltip("If enabled, the stick range will scale with parent controls. Otherwise, the stick range will remain constant.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _scaleStickRange = true;

		// Token: 0x04001945 RID: 6469
		[SerializeField]
		[Tooltip("The shape of the range of movement of the joystick.")]
		[CustomObfuscation(rename = false)]
		private TouchJoystick.StickBounds _stickBounds;

		// Token: 0x04001946 RID: 6470
		[Tooltip("The axis directions in which movement is allowed. You can restrict movement to one or both axes.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchJoystick.AxisDirection _axesToUse;

		// Token: 0x04001947 RID: 6471
		[Tooltip("Snaps joystick movement to a fixed number of directions. This can be used to create a D-Pad, for example, setting it to 4 or 8 directions. If you want a true D-Pad, Stick Mode should be set to digital.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private TouchJoystick.SnapDirections _snapDirections;

		// Token: 0x04001948 RID: 6472
		[Tooltip("If true, the stick disc will snap immediately to the touch position when initially touched. This results in the stick disc being centered to the touch position. This will cause the stick to generate input immediately when touched if not touched perfectly centered.If false, the stick disc will remain in its current position on touch, and when dragged will retain the same offset. The stick's center point will be set to the position of the touch. The initial touch will not cause the stick to pop in any direction.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _snapStickToTouch;

		// Token: 0x04001949 RID: 6473
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the stick will return to the center after it is released. Otherwise, the stick will remain in the last position and continue to return input.")]
		private bool _centerStickOnRelease = true;

		// Token: 0x0400194A RID: 6474
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The underlying Axis 2D.")]
		private StandaloneAxis2D _axis2D = new StandaloneAxis2D();

		// Token: 0x0400194B RID: 6475
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the joystick can be activated by a touch swipe that began in an area outside the joystick region. If false, the joystick can only be activated by a direct touch.")]
		private bool _activateOnSwipeIn;

		// Token: 0x0400194C RID: 6476
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If true, the joystick will stay engaged even if the touch that activated it moves outside the joystick region. If false, the joystick will be released once the touch that activated it moves outside the joystick region.")]
		private bool _stayActiveOnSwipeOut = true;

		// Token: 0x0400194D RID: 6477
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Should taps on the touch pad be processed?")]
		private bool _allowTap;

		// Token: 0x0400194E RID: 6478
		[CustomObfuscation(rename = false)]
		[FieldRange(0f, 3.4028235E+38f)]
		[Tooltip("The maximum touch duration allowed for the touch to be considered a tap. A touch that lasts longer than this value will not trigger a tap when released.")]
		[SerializeField]
		private float _tapTimeout = 0.25f;

		// Token: 0x0400194F RID: 6479
		[CustomObfuscation(rename = false)]
		[FieldRange(-1, 2147483647)]
		[Tooltip("The maximum movement distance allowed in pixels since the touch began for the touch to be considered a tap. [-1 = no limit]")]
		[SerializeField]
		private int _tapDistanceLimit = 10;

		// Token: 0x04001950 RID: 6480
		[Tooltip("Optional external region to use for hover/click/touch detection. If set, this region will be used for touch detection instead of or in addition to the joystick's RectTransform. This can be useful if you want a larger area of the screen to act as a joystick.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchRegion _touchRegion;

		// Token: 0x04001951 RID: 6481
		[Tooltip("If True, hovers/clicks/touches on the local joystick will be ignored and only Touch Region touches will be used. Otherwise, both touches on the joystick and on the Touch Region will be used. This also applies to mouse hover. This setting has no effect if no Touch Region is set.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _useTouchRegionOnly = true;

		// Token: 0x04001952 RID: 6482
		[Tooltip("If True, the joystick will move to the location of the current touch in the Touch Region. This can be used to designate an area of the screen as a hot-spot for a joystick and have the joystick graphics follow the users touches. This only has an effect if a Touch Region is set.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _moveToTouchPosition;

		// Token: 0x04001953 RID: 6483
		[SerializeField]
		[Tooltip("If Move To Touch Position is enabled, this will make the joystick return to its original position after the press is released. This only has an effect if a Touch Region is set.")]
		[CustomObfuscation(rename = false)]
		private bool _returnOnRelease = true;

		// Token: 0x04001954 RID: 6484
		[Tooltip("If True, the joystick will follow the touch around until released. This setting overrides Move To Touch Position.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _followTouchPosition;

		// Token: 0x04001955 RID: 6485
		[Tooltip("Should the joystick animate when moving to the touch point? This only has an effect if Move To Touch Position is True and a Touch Region is set. This setting is ignored if Follow Touch Position is True.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _animateOnMoveToTouch = true;

		// Token: 0x04001956 RID: 6486
		[SerializeField]
		[Tooltip("The speed at which the joystick will move toward the touch position measured in screens per second (based on the larger of width and height). [1.0 = Move 1 screen/sec]. This only has an effect if Move To Touch Position is True, Animate On Move To Touch is true, and a Touch Region is set. This setting is ignored if Follow Touch Position is True.")]
		[CustomObfuscation(rename = false)]
		[Range(0f, 20f)]
		private float _moveToTouchSpeed = 2f;

		// Token: 0x04001957 RID: 6487
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Should the joystick animate when moving back to its original position? This only has an effect if Follow Touch Position is True, or if Move To Touch Position is True and a Touch Region is set, and Return on Release is True.")]
		private bool _animateOnReturn = true;

		// Token: 0x04001958 RID: 6488
		[CustomObfuscation(rename = false)]
		[Range(0f, 20f)]
		[SerializeField]
		[Tooltip("The speed at which the joystick will move back toward its original position measured in screens per second (based on the larger of width and height). [1.0 = Move 1 screen/sec]. This only has an effect if Follow Touch Position is True, or if Move To Touch Position is True and a Touch Region is set, and Return on Release and Animate on Return are both True.")]
		private float _returnSpeed = 2f;

		// Token: 0x04001959 RID: 6489
		[Tooltip("If True, it will attempt to automatically manage Graphic component raycasting for best results based on your current settings.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _manageRaycasting = true;

		// Token: 0x0400195A RID: 6490
		private bool _useXAxis;

		// Token: 0x0400195B RID: 6491
		private bool _useYAxis;

		// Token: 0x0400195C RID: 6492
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchJoystick.IValueChangedHandler, Vector2> _hierarchyValueChangedHandlers;

		// Token: 0x0400195D RID: 6493
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchJoystick.IStickPositionChangedHandler, Vector2> _hierarchyStickPositionChangedHandlers;

		// Token: 0x0400195E RID: 6494
		private TouchRegion _workingTouchRegion;

		// Token: 0x0400195F RID: 6495
		private Vector2 _origAnchoredPosition;

		// Token: 0x04001960 RID: 6496
		private Vector2 _origStickAnchoredPosition;

		// Token: 0x04001961 RID: 6497
		private Vector2 _lastPressAnchoredPosition;

		// Token: 0x04001962 RID: 6498
		private bool _isMoving;

		// Token: 0x04001963 RID: 6499
		private bool _isMovedFromDefaultPosition;

		// Token: 0x04001964 RID: 6500
		private TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV _moveDirection;

		// Token: 0x04001965 RID: 6501
		private int _pointerId = int.MinValue;

		// Token: 0x04001966 RID: 6502
		private int _realMousePointerId = int.MinValue;

		// Token: 0x04001967 RID: 6503
		[NonSerialized]
		private bool BBvDIMAOAiufojeDYfLqIKXgaFHyB;

		// Token: 0x04001968 RID: 6504
		[NonSerialized]
		private bool qafvYGRXmqwZgtgTNXYADIPlzJpE;

		// Token: 0x04001969 RID: 6505
		private bool _pointerDownIsFake;

		// Token: 0x0400196A RID: 6506
		private Vector2 _lastPressStartingValue;

		// Token: 0x0400196B RID: 6507
		private TouchJoystick.TcylobKEUoEfscGEoSpBPCVmsfSVA _lastClaimSource;

		// Token: 0x0400196C RID: 6508
		private float _touchStartTime;

		// Token: 0x0400196D RID: 6509
		private Vector2 _touchStartPosition;

		// Token: 0x0400196E RID: 6510
		private IEnumerator _coroutineMove;

		// Token: 0x0400196F RID: 6511
		private bAkicnbjiGccdcHHlHDgpUAohcsZA _imageRaycastHelper = new bAkicnbjiGccdcHHlHDgpUAohcsZA();

		// Token: 0x04001970 RID: 6512
		private int _calculatedStickRange_lastUpdatedFrame = -1;

		// Token: 0x04001971 RID: 6513
		private int _lastTapFrame = -1;

		// Token: 0x04001972 RID: 6514
		private bool _isEligibleForTap;

		// Token: 0x04001973 RID: 6515
		private float __calculatedStickRange_cachedValue;

		// Token: 0x04001974 RID: 6516
		private Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV> __moveStartedDelegate;

		// Token: 0x04001975 RID: 6517
		private Action<TouchJoystick.SCVMeKoHUmVRyjnViilYXXOJbrV> __moveEndedDelegate;

		// Token: 0x04001976 RID: 6518
		[SerializeField]
		[Tooltip("Event sent when the joystick value changes.")]
		[CustomObfuscation(rename = false)]
		private TouchJoystick.ValueChangedEventHandler _onValueChanged = new TouchJoystick.ValueChangedEventHandler();

		// Token: 0x04001977 RID: 6519
		[Tooltip("Event sent when the joystick's stick position changes.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchJoystick.ValueChangedEventHandler _onStickPositionChanged = new TouchJoystick.ValueChangedEventHandler();

		// Token: 0x04001978 RID: 6520
		[CustomObfuscation(rename = false)]
		[Tooltip("Event sent when the joystick is touched.")]
		[SerializeField]
		private TouchJoystick.TouchStartedEventHandler _onTouchStarted = new TouchJoystick.TouchStartedEventHandler();

		// Token: 0x04001979 RID: 6521
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchJoystick.TouchEndedEventHandler _onTouchEnded = new TouchJoystick.TouchEndedEventHandler();

		// Token: 0x0400197A RID: 6522
		[SerializeField]
		[Tooltip("Event sent when the touch pad is tapped. This event will only be sent if allowTap is True.")]
		[CustomObfuscation(rename = false)]
		private TouchJoystick.TapEventHandler _onTap = new TouchJoystick.TapEventHandler();

		// Token: 0x0400197B RID: 6523
		private Dictionary<int, PointerEventData> __fakePointerEventData;

		// Token: 0x0400197C RID: 6524
		private static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IValueChangedHandler, Vector2> __valueChangedHandlerDelegate;

		// Token: 0x0400197D RID: 6525
		private static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IStickPositionChangedHandler, Vector2> __stickPositionChangedHandlerDelegate;

		// Token: 0x02000403 RID: 1027
		public enum AxisDirection
		{
			// Token: 0x0400197F RID: 6527
			Both,
			// Token: 0x04001980 RID: 6528
			Horizontal,
			// Token: 0x04001981 RID: 6529
			Vertical
		}

		// Token: 0x02000404 RID: 1028
		public enum JoystickMode
		{
			// Token: 0x04001983 RID: 6531
			Analog,
			// Token: 0x04001984 RID: 6532
			Digital
		}

		// Token: 0x02000405 RID: 1029
		public enum SnapDirections
		{
			// Token: 0x04001986 RID: 6534
			None,
			// Token: 0x04001987 RID: 6535
			Four = 4,
			// Token: 0x04001988 RID: 6536
			Eight = 8,
			// Token: 0x04001989 RID: 6537
			Sixteen = 16,
			// Token: 0x0400198A RID: 6538
			ThirtyTwo = 32,
			// Token: 0x0400198B RID: 6539
			SixtyFour = 64
		}

		// Token: 0x02000406 RID: 1030
		private enum SCVMeKoHUmVRyjnViilYXXOJbrV
		{
			// Token: 0x0400198D RID: 6541
			None,
			// Token: 0x0400198E RID: 6542
			TowardTouch,
			// Token: 0x0400198F RID: 6543
			TowardHome
		}

		// Token: 0x02000407 RID: 1031
		private enum TcylobKEUoEfscGEoSpBPCVmsfSVA
		{
			// Token: 0x04001991 RID: 6545
			Local,
			// Token: 0x04001992 RID: 6546
			TouchRegion
		}

		// Token: 0x02000408 RID: 1032
		public enum StickBounds
		{
			// Token: 0x04001994 RID: 6548
			Circle,
			// Token: 0x04001995 RID: 6549
			Square
		}

		// Token: 0x02000409 RID: 1033
		[Serializable]
		public class ValueChangedEventHandler : UnityEvent<Vector2>
		{
		}

		// Token: 0x0200040A RID: 1034
		[Serializable]
		public class StickPositionChangedEventHandler : UnityEvent<Vector2>
		{
		}

		// Token: 0x0200040B RID: 1035
		[Serializable]
		public class TapEventHandler : UnityEvent
		{
		}

		// Token: 0x0200040C RID: 1036
		[Serializable]
		public class TouchStartedEventHandler : UnityEvent
		{
		}

		// Token: 0x0200040D RID: 1037
		[Serializable]
		public class TouchEndedEventHandler : UnityEvent
		{
		}

		// Token: 0x0200040E RID: 1038
		public interface IValueChangedHandler
		{
			// Token: 0x06002947 RID: 10567
			void OnValueChanged(Vector2 value);
		}

		// Token: 0x0200040F RID: 1039
		public interface IStickPositionChangedHandler
		{
			// Token: 0x06002948 RID: 10568
			void OnStickPositionChanged(Vector2 value);
		}

		// Token: 0x02000410 RID: 1040
		[CompilerGenerated]
		[Serializable]
		private sealed class gVHhLBjfsOFwvZLGmhULWymnQrnN
		{
			// Token: 0x0600294B RID: 10571 RVA: 0x0002DD67 File Offset: 0x0002BF67
			internal void rAguZRVGznMswxSLeBGWBaZXfFTn(TouchJoystick.IValueChangedHandler A_1, Vector2 A_2)
			{
				A_1.OnValueChanged(A_2);
			}

			// Token: 0x0600294C RID: 10572 RVA: 0x0002DD70 File Offset: 0x0002BF70
			internal void OTxaCrLjrsGlgLPhEBBdpqMHhsOr(TouchJoystick.IStickPositionChangedHandler A_1, Vector2 A_2)
			{
				A_1.OnStickPositionChanged(A_2);
			}

			// Token: 0x04001996 RID: 6550
			public static readonly TouchJoystick.gVHhLBjfsOFwvZLGmhULWymnQrnN <>9 = new TouchJoystick.gVHhLBjfsOFwvZLGmhULWymnQrnN();

			// Token: 0x04001997 RID: 6551
			public static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IValueChangedHandler, Vector2> <>9__277_0;

			// Token: 0x04001998 RID: 6552
			public static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchJoystick.IStickPositionChangedHandler, Vector2> <>9__280_0;
		}
	}
}

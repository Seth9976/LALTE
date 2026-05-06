using System;
using System.Collections.Generic;
using Rewired.UI;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Rewired.Components
{
	// Token: 0x020003E0 RID: 992
	[AddComponentMenu("Rewired/Player Mouse")]
	[Serializable]
	public sealed class PlayerMouse : PlayerController, IPlayerController, IPlayerMouse, IMouseInputSource
	{
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x0002B32E File Offset: 0x0002952E
		private new PlayerMouse uzgwjpLnNgibHHMgpFXRrWZLSxeDA
		{
			get
			{
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA as PlayerMouse;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x0002B33B File Offset: 0x0002953B
		// (set) Token: 0x060026DC RID: 9948 RVA: 0x0002B357 File Offset: 0x00029557
		public bool defaultToCenter
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._defaultToCenter;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.defaultToCenter;
			}
			set
			{
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA == null)
				{
					this._defaultToCenter = value;
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.defaultToCenter = value;
				this._defaultToCenter = this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.defaultToCenter;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x0002B386 File Offset: 0x00029586
		// (set) Token: 0x060026DE RID: 9950 RVA: 0x0002B3A2 File Offset: 0x000295A2
		public bool clampToMovementArea
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._clampToMovementArea;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.clampToMovementArea;
			}
			set
			{
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA == null)
				{
					this._clampToMovementArea = value;
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.clampToMovementArea = value;
				this._clampToMovementArea = this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.clampToMovementArea;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x000A17EC File Offset: 0x0009F9EC
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x000A1840 File Offset: 0x0009FA40
		public ScreenRect movementArea
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return new ScreenRect(this._movementArea.xMin, this._movementArea.yMin, this._movementArea.width, this._movementArea.height);
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea;
			}
			set
			{
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA == null)
				{
					this._movementArea = new Rect(value.xMin, value.yMin, value.width, value.height);
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea = value;
				this._movementArea = new Rect(this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea.xMin, this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea.yMin, this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea.width, this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementArea.height);
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x0002B3D1 File Offset: 0x000295D1
		// (set) Token: 0x060026E2 RID: 9954 RVA: 0x0002B3ED File Offset: 0x000295ED
		public PlayerMouse.MovementAreaUnit movementAreaUnit
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._movementAreaUnit;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementAreaUnit;
			}
			set
			{
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA == null)
				{
					this._movementAreaUnit = value;
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementAreaUnit = value;
				this._movementAreaUnit = this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.movementAreaUnit;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x0002B41C File Offset: 0x0002961C
		// (set) Token: 0x060026E4 RID: 9956 RVA: 0x0002B437 File Offset: 0x00029637
		public Vector2 screenPosition
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.screenPosition;
			}
			set
			{
				if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA == null)
				{
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.screenPosition = value;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x0002B44E File Offset: 0x0002964E
		public Vector2 screenPositionPrev
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.screenPositionPrev;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x0002B469 File Offset: 0x00029669
		public Vector2 screenPositionDelta
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.screenPositionDelta;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0002B484 File Offset: 0x00029684
		public PlayerController.MouseAxis xAxis
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.xAxis;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x0002B49B File Offset: 0x0002969B
		public PlayerController.MouseAxis yAxis
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.yAxis;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x0002B4B2 File Offset: 0x000296B2
		public PlayerController.MouseWheel wheel
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.wheel;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x0002B4C9 File Offset: 0x000296C9
		public PlayerController.Button leftButton
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.leftButton;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x0002B4E0 File Offset: 0x000296E0
		public PlayerController.Button rightButton
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.rightButton;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x0002B4F7 File Offset: 0x000296F7
		public PlayerController.Button middleButton
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return null;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.middleButton;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x060026ED RID: 9965 RVA: 0x0002B50E File Offset: 0x0002970E
		// (set) Token: 0x060026EE RID: 9966 RVA: 0x0002B52A File Offset: 0x0002972A
		public float pointerSpeed
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._pointerSpeed;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.pointerSpeed;
			}
			set
			{
				if (value < 0f)
				{
					value = 0f;
				}
				this._pointerSpeed = value;
				if (base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.pointerSpeed = value;
					this._pointerSpeed = this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.pointerSpeed;
				}
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x0002B567 File Offset: 0x00029767
		// (set) Token: 0x060026F0 RID: 9968 RVA: 0x0002B583 File Offset: 0x00029783
		public bool useHardwarePointerPosition
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._useHardwarePointerPosition;
				}
				return this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.useHardwarePointerPosition;
			}
			set
			{
				this._useHardwarePointerPosition = value;
				if (base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.useHardwarePointerPosition = value;
				}
			}
		}

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x060026F1 RID: 9969 RVA: 0x0002B5A0 File Offset: 0x000297A0
		// (remove) Token: 0x060026F2 RID: 9970 RVA: 0x0002B5B7 File Offset: 0x000297B7
		public event Action<Vector2> ScreenPositionChangedEvent
		{
			add
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ScreenPositionChangedEvent += value;
			}
			remove
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ScreenPositionChangedEvent -= value;
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000A18D0 File Offset: 0x0009FAD0
		protected override void OnValidated()
		{
			base.OnValidated();
			this.defaultToCenter = this._defaultToCenter;
			this.clampToMovementArea = this._clampToMovementArea;
			this.movementArea = new ScreenRect(this._movementArea.xMin, this._movementArea.yMin, this._movementArea.width, this._movementArea.height);
			this.movementAreaUnit = this._movementAreaUnit;
			this.pointerSpeed = this._pointerSpeed;
			this.useHardwarePointerPosition = this._useHardwarePointerPosition;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x000A1958 File Offset: 0x0009FB58
		protected override void OnReset()
		{
			base.OnReset();
			this._clampToMovementArea = true;
			this._defaultToCenter = true;
			this._pointerSpeed = 1f;
			this._useHardwarePointerPosition = true;
			this._movementArea = new Rect(0f, 0f, 1f, 1f);
			this._movementAreaUnit = PlayerMouse.MovementAreaUnit.Screen;
			this._onScreenPositionChanged = new PlayerMouse.ScreenPositionChangedHandler();
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000A19BC File Offset: 0x0009FBBC
		protected override PlayerController CreateSource(object args)
		{
			IList<PlayerController.ElementInfo> list = args as IList<PlayerController.ElementInfo>;
			if (list == null || list.Count == 0)
			{
				Logger.LogWarning("Invalid element information. Did you configure elements in the inspector? Using defaults.");
				list = this.AGxwmGJkjdCEyuAzhzGHWtIqRBBq();
			}
			List<PlayerController.Element.Definition> list2 = new List<PlayerController.Element.Definition>(list.Count);
			foreach (PlayerController.ElementInfo elementInfo in list)
			{
				list2.Add(elementInfo.ToDefinition());
			}
			return PlayerMouse.Factory.Create(new PlayerMouse.Definition
			{
				playerId = base.playerId,
				elements = list2,
				defaultToCenter = this._defaultToCenter,
				clampToMovementArea = this._clampToMovementArea,
				movementArea = new ScreenRect(this._movementArea.xMin, this._movementArea.yMin, this._movementArea.width, this._movementArea.height),
				movementAreaUnit = this._movementAreaUnit,
				pointerSpeed = this._pointerSpeed,
				useHardwarePointerPosition = this._useHardwarePointerPosition
			});
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0002B5CE File Offset: 0x000297CE
		protected override void Deinitialize()
		{
			base.Deinitialize();
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x0002B5D6 File Offset: 0x000297D6
		protected override void Subscribe()
		{
			base.Subscribe();
			if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA != null)
			{
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ScreenPositionChangedEvent += new Action<Vector2>(this.TzGYvnXfzdkDNDPBhlelamonLlRk);
			}
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x0002B5FD File Offset: 0x000297FD
		protected override void Unsubscribe()
		{
			base.Unsubscribe();
			if (this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA != null)
			{
				this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ScreenPositionChangedEvent -= new Action<Vector2>(this.TzGYvnXfzdkDNDPBhlelamonLlRk);
			}
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x000A1AC8 File Offset: 0x0009FCC8
		internal override List<PlayerController.ElementInfo> AGxwmGJkjdCEyuAzhzGHWtIqRBBq()
		{
			List<PlayerController.ElementInfo> list = new List<PlayerController.ElementInfo>();
			list.Add(new PlayerController.ElementInfo
			{
				name = "Movement",
				elementType = PlayerController.Element.Type.MouseAxis2D,
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Horizontal",
						elementType = PlayerController.Element.TypeWithSource.MouseAxis,
						coordinateMode = AxisCoordinateMode.Relative,
						absoluteSourceSensitivity = 600f
					},
					new PlayerController.ElementWithSourceInfo
					{
						name = "Vertical",
						elementType = PlayerController.Element.TypeWithSource.MouseAxis,
						coordinateMode = AxisCoordinateMode.Relative,
						absoluteSourceSensitivity = 600f
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				name = "Wheel",
				elementType = PlayerController.Element.Type.MouseWheel,
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Wheel Horizontal",
						elementType = PlayerController.Element.TypeWithSource.MouseWheelAxis,
						coordinateMode = AxisCoordinateMode.Relative
					},
					new PlayerController.ElementWithSourceInfo
					{
						name = "Wheel Vertical",
						elementType = PlayerController.Element.TypeWithSource.MouseWheelAxis,
						coordinateMode = AxisCoordinateMode.Relative
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Left Button",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Right Button",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Middle Button",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			return list;
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000A1C68 File Offset: 0x0009FE68
		private void TzGYvnXfzdkDNDPBhlelamonLlRk(Vector2 A_1)
		{
			if (!UnityTools.IsActiveAndEnabled(this))
			{
				return;
			}
			try
			{
				if (this._onScreenPositionChanged != null)
				{
					this._onScreenPositionChanged.Invoke(A_1);
				}
			}
			catch (Exception ex)
			{
				string text = "An exception occurred in a listener of ScreenPositionChangedEvent. This means an exception was thrown by your code.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x060026FB RID: 9979 RVA: 0x0002B624 File Offset: 0x00029824
		bool IMouseInputSource.enabled
		{
			get
			{
				return base.gndUKWRWorcSDOnRbQywHuwZeDut && ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).enabled;
			}
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x0002B63B File Offset: 0x0002983B
		bool IMouseInputSource.GetButtonDown(int button)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).GetButtonDown(button);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0002B653 File Offset: 0x00029853
		bool IMouseInputSource.GetButtonUp(int button)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).GetButtonUp(button);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0002B66B File Offset: 0x0002986B
		bool IMouseInputSource.GetButton(int button)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).GetButton(button);
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x0002B683 File Offset: 0x00029883
		Vector2 IMouseInputSource.screenPosition
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).screenPosition;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x0002B69E File Offset: 0x0002989E
		Vector2 IMouseInputSource.screenPositionDelta
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).screenPositionDelta;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x0002B6B9 File Offset: 0x000298B9
		Vector2 IMouseInputSource.wheelDelta
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return Vector2.zero;
				}
				return ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).wheelDelta;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002702 RID: 9986 RVA: 0x0002B6D4 File Offset: 0x000298D4
		bool IMouseInputSource.locked
		{
			get
			{
				return base.gndUKWRWorcSDOnRbQywHuwZeDut && ((IMouseInputSource)this.uzgwjpLnNgibHHMgpFXRrWZLSxeDA).locked;
			}
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0002B203 File Offset: 0x00029403
		bool IPlayerController.get_enabled()
		{
			return base.enabled;
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0002B20B File Offset: 0x0002940B
		void IPlayerController.set_enabled(bool value)
		{
			base.enabled = value;
		}

		// Token: 0x04001894 RID: 6292
		[SerializeField]
		[Tooltip("If enabled, the screen position will default to the center of the allowed movement area. Otherwise, it will default to the lower-left corner of the allowed movement area.")]
		[CustomObfuscation(rename = false)]
		private bool _defaultToCenter = true;

		// Token: 0x04001895 RID: 6293
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The pointer speed. This does not affect the speed of input from the mouse x/y axes if useHardwarePointerPosition is enabled. It only affects the speed from input sources other than mouse x/y or if mouse x/y are mapped to Actions assigned to Axes. ")]
		private float _pointerSpeed = 1f;

		// Token: 0x04001896 RID: 6294
		[SerializeField]
		[Tooltip("If enabled, the hardware pointer position will be used for mouse input. Otherwise, the position of the pointer will be calculated only from the Axis Action values. The Player that owns this Player Mouse must have the physical mouse assigned to it in order for the hardware position to be used, ex: player.controllers.hasMouse == true.")]
		[CustomObfuscation(rename = false)]
		private bool _useHardwarePointerPosition = true;

		// Token: 0x04001897 RID: 6295
		[CustomObfuscation(rename = false)]
		[Tooltip("If enabled, movement will be clamped to the Movement Area.")]
		[SerializeField]
		private bool _clampToMovementArea = true;

		// Token: 0x04001898 RID: 6296
		[Tooltip("The allowed movement area for the mouse pointer. Set Movement Area Unit to determine the data format of this value. This rect is a screen-space rect with 0, 0 at the lower-left corner.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private Rect _movementArea = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04001899 RID: 6297
		[SerializeField]
		[Tooltip("The unit format of the movement area. This is used to determine the data format of Movement Area.")]
		[CustomObfuscation(rename = false)]
		private PlayerMouse.MovementAreaUnit _movementAreaUnit;

		// Token: 0x0400189A RID: 6298
		[SerializeField]
		[Tooltip("Triggered when the screen position changes. Link this to your pointer to drive its position.")]
		[CustomObfuscation(rename = false)]
		private PlayerMouse.ScreenPositionChangedHandler _onScreenPositionChanged = new PlayerMouse.ScreenPositionChangedHandler();

		// Token: 0x020003E1 RID: 993
		[Serializable]
		public class ScreenPositionChangedHandler : UnityEvent<Vector2>
		{
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired.UI;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x020000AF RID: 175
	public sealed class PlayerMouse : PlayerController, IPlayerController, IPlayerMouse, IMouseInputSource
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x000460F0 File Offset: 0x000442F0
		private PlayerMouse(PlayerMouse.Definition A_1)
			: base(A_1)
		{
			this.nNMZlotEBVojWhngWAmoZcqKdMiD = A_1.defaultToCenter;
			this.yYBPpPFZXUzVNnHzhIPzAoxlDQpE = A_1.clampToMovementArea;
			this.mSzgkuLUCpzntGUDGOyGiUJfXuZB = A_1.movementArea;
			this.JZkGbbQvXrpIejxyfxjDDMjauKpf = A_1.movementAreaUnit;
			this.RtnwMStfzzeGSwFFBFyIfyaExOvtA = A_1.pointerSpeed;
			this.ENheoXnFvoGAyGdSsVnlPdddLvXzA = A_1.useHardwarePointerPosition;
			int elementCount = base.elementCount;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < elementCount; i++)
			{
				if (num < 2 && base.elements[i].GetType() == typeof(PlayerController.MouseAxis))
				{
					if (num == 0)
					{
						this.WqeoCxRvPieVdmcKbdDRFOZcuUWkA = base.axes.IndexOf((PlayerController.MouseAxis)base.elements[i]);
					}
					else
					{
						this.eBPrLTKigMDoivNHdWGXpBBEEmyv = base.axes.IndexOf((PlayerController.MouseAxis)base.elements[i]);
					}
					num++;
				}
				else if (this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA < 0 && base.elements[i] is PlayerController.MouseWheel)
				{
					this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA = i;
				}
				else if (num2 < 3 && base.elements[i].GetType() == typeof(PlayerController.Button))
				{
					if (num2 == 0)
					{
						this.otMhLENfvqeuNTMoeIajyZNnCBGt = base.buttons.IndexOf((PlayerController.Button)base.elements[i]);
					}
					else if (num2 == 1)
					{
						this.UKfpFqwqdTHhJjCLXjqiLjkFenjj = base.buttons.IndexOf((PlayerController.Button)base.elements[i]);
					}
					else if (num2 == 2)
					{
						this.NbHdeIaYZawxJqVNLeEaZJhkguzn = base.buttons.IndexOf((PlayerController.Button)base.elements[i]);
					}
					num2++;
				}
			}
			if (this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA < 0)
			{
				int num3 = PlayerController.MBwjBdeDEqknWEQpDMoWdYsuIIuyA<PlayerController.Axis>(base.axes, new Predicate<PlayerController.Axis>(PlayerMouse.PCNKJoupeAJlKHYzOaoxnUCcZgBX.<>9.cflHZxhMGgBuIyzIGuirVpJIaAWS), 1);
				int num4 = PlayerController.MBwjBdeDEqknWEQpDMoWdYsuIIuyA<PlayerController.Axis>(base.axes, new Predicate<PlayerController.Axis>(PlayerMouse.PCNKJoupeAJlKHYzOaoxnUCcZgBX.<>9.OtgtAaeXDZLFmuoVrLVVatyziGJt), 2);
				if (num3 >= 0 || num4 >= 0)
				{
					PlayerController.MouseWheel mouseWheel = new PlayerController.MouseWheel(this, new PlayerController.MouseWheel.Definition
					{
						name = "Wheel"
					});
					base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(mouseWheel);
					this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA = base.elements.Count - 1;
					if (num3 < 0 || num4 < 0)
					{
						PlayerController.Element element = new PlayerController.MouseWheelAxis(this, new PlayerController.MouseWheelAxis.Definition
						{
							name = "Wheel Horizontal",
							coordinateMode = AxisCoordinateMode.Relative
						});
						base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(element);
						mouseWheel.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(element);
						mouseWheel.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb((num3 < 0) ? base.axes[num4] : base.axes[num3]);
					}
					else
					{
						mouseWheel.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(base.axes[num3]);
						mouseWheel.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(base.axes[num4]);
					}
				}
			}
			if (this.nNMZlotEBVojWhngWAmoZcqKdMiD)
			{
				ScreenRect screenRect = this.IEmCswfuDwpRmvsovCOnffgRwFyI();
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr = new Vector2(screenRect.center.x, screenRect.center.y);
				return;
			}
			this.MWZulQcCDCJJOGKDVSkEjsUGfwLr = Vector2.zero;
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001682D File Offset: 0x00014A2D
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00016850 File Offset: 0x00014A50
		public bool defaultToCenter
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.nNMZlotEBVojWhngWAmoZcqKdMiD;
			}
			set
			{
				this.nNMZlotEBVojWhngWAmoZcqKdMiD = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00016859 File Offset: 0x00014A59
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00016861 File Offset: 0x00014A61
		public bool clampToMovementArea
		{
			get
			{
				return this.yYBPpPFZXUzVNnHzhIPzAoxlDQpE;
			}
			set
			{
				this.yYBPpPFZXUzVNnHzhIPzAoxlDQpE = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0004643C File Offset: 0x0004463C
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0001686A File Offset: 0x00014A6A
		public ScreenRect movementArea
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return default(ScreenRect);
				}
				return this.mSzgkuLUCpzntGUDGOyGiUJfXuZB;
			}
			set
			{
				this.mSzgkuLUCpzntGUDGOyGiUJfXuZB = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00016873 File Offset: 0x00014A73
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x00016896 File Offset: 0x00014A96
		public PlayerMouse.MovementAreaUnit movementAreaUnit
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return PlayerMouse.MovementAreaUnit.Screen;
				}
				return this.JZkGbbQvXrpIejxyfxjDDMjauKpf;
			}
			set
			{
				this.JZkGbbQvXrpIejxyfxjDDMjauKpf = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0001689F File Offset: 0x00014A9F
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x000168D4 File Offset: 0x00014AD4
		public Vector2 screenPosition
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				if (!base.enabled)
				{
					return Vector2.zero;
				}
				return this.MWZulQcCDCJJOGKDVSkEjsUGfwLr;
			}
			set
			{
				this.sFVRJTYkpaDQbPiXuljlCvnIsHul(value);
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000168DD File Offset: 0x00014ADD
		public Vector2 screenPositionPrev
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				if (!base.enabled)
				{
					return Vector2.zero;
				}
				return this.SaIvKAiSeOJLjsvQmJwrHUqihgyk;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00016912 File Offset: 0x00014B12
		public Vector2 screenPositionDelta
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Vector2.zero;
				}
				if (!base.enabled)
				{
					return Vector2.zero;
				}
				return this.LpMzgGTDskBfHKLMFJnnuEkriZjS;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00016947 File Offset: 0x00014B47
		public PlayerController.MouseAxis xAxis
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.WqeoCxRvPieVdmcKbdDRFOZcuUWkA < 0)
				{
					return null;
				}
				return (PlayerController.MouseAxis)base.axes[this.WqeoCxRvPieVdmcKbdDRFOZcuUWkA];
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00016985 File Offset: 0x00014B85
		public PlayerController.MouseAxis yAxis
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.eBPrLTKigMDoivNHdWGXpBBEEmyv < 0)
				{
					return null;
				}
				return (PlayerController.MouseAxis)base.axes[this.eBPrLTKigMDoivNHdWGXpBBEEmyv];
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000169C3 File Offset: 0x00014BC3
		public PlayerController.MouseWheel wheel
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA < 0)
				{
					return null;
				}
				return (PlayerController.MouseWheel)base.elements[this.mJCmKYdHKWIBGrdqVCgjBXlASkwkA];
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00016A01 File Offset: 0x00014C01
		public PlayerController.Button leftButton
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.otMhLENfvqeuNTMoeIajyZNnCBGt < 0)
				{
					return null;
				}
				return base.buttons[this.otMhLENfvqeuNTMoeIajyZNnCBGt];
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00016A3A File Offset: 0x00014C3A
		public PlayerController.Button rightButton
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.UKfpFqwqdTHhJjCLXjqiLjkFenjj < 0)
				{
					return null;
				}
				return base.buttons[this.UKfpFqwqdTHhJjCLXjqiLjkFenjj];
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00016A73 File Offset: 0x00014C73
		public PlayerController.Button middleButton
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				if (this.NbHdeIaYZawxJqVNLeEaZJhkguzn < 0)
				{
					return null;
				}
				return base.buttons[this.NbHdeIaYZawxJqVNLeEaZJhkguzn];
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00016AAC File Offset: 0x00014CAC
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00016AD3 File Offset: 0x00014CD3
		public float pointerSpeed
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0f;
				}
				return this.RtnwMStfzzeGSwFFBFyIfyaExOvtA;
			}
			set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				if (value < 0f)
				{
					value = 0f;
				}
				this.RtnwMStfzzeGSwFFBFyIfyaExOvtA = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00016B05 File Offset: 0x00014D05
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00016B28 File Offset: 0x00014D28
		public bool useHardwarePointerPosition
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.ENheoXnFvoGAyGdSsVnlPdddLvXzA;
			}
			set
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.ENheoXnFvoGAyGdSsVnlPdddLvXzA = value;
				if (!value)
				{
					this.CMOngWyZQAupCAckncoTFYreoLLrA();
				}
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060006BE RID: 1726 RVA: 0x00016B54 File Offset: 0x00014D54
		// (remove) Token: 0x060006BF RID: 1727 RVA: 0x00016B87 File Offset: 0x00014D87
		public event Action<Vector2> ScreenPositionChangedEvent
		{
			add
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return;
				}
				this.cYHiUPoJoyzBIUATMcNmgsgYiliGA = (Action<Vector2>)Delegate.Combine(this.cYHiUPoJoyzBIUATMcNmgsgYiliGA, value);
			}
			remove
			{
				this.cYHiUPoJoyzBIUATMcNmgsgYiliGA = (Action<Vector2>)Delegate.Remove(this.cYHiUPoJoyzBIUATMcNmgsgYiliGA, value);
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00046474 File Offset: 0x00044674
		protected override bool Update(UpdateLoopType updateLoop)
		{
			if (!base.Update(updateLoop))
			{
				return false;
			}
			if (updateLoop != UpdateLoopType.Update)
			{
				return false;
			}
			Player player;
			if (this.ENheoXnFvoGAyGdSsVnlPdddLvXzA && (player = base.QoPzDigcAwRaeDvSAhRZwZAfJjYR) != null)
			{
				if (!player.controllers.hasMouse)
				{
					this.CMOngWyZQAupCAckncoTFYreoLLrA();
				}
				else
				{
					this.pnFnitVWoGKinDxGXjowXFANuEyH = ReInput.controllers.Mouse.screenPosition;
					if (this.pnFnitVWoGKinDxGXjowXFANuEyH.x != this.uDDYOXkIGJiELwNlhWYQITjwhvGv.x || this.pnFnitVWoGKinDxGXjowXFANuEyH.y != this.uDDYOXkIGJiELwNlhWYQITjwhvGv.y)
					{
						this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x = this.pnFnitVWoGKinDxGXjowXFANuEyH.x;
						this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y = this.pnFnitVWoGKinDxGXjowXFANuEyH.y;
					}
					this.uDDYOXkIGJiELwNlhWYQITjwhvGv.x = this.pnFnitVWoGKinDxGXjowXFANuEyH.x;
					this.uDDYOXkIGJiELwNlhWYQITjwhvGv.y = this.pnFnitVWoGKinDxGXjowXFANuEyH.y;
				}
			}
			if (this.WqeoCxRvPieVdmcKbdDRFOZcuUWkA >= 0)
			{
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x = PlayerMouse.ffYIVBCpbCwgSirIAgJwuEMBHaRq(base.axes[this.WqeoCxRvPieVdmcKbdDRFOZcuUWkA], this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x, this.RtnwMStfzzeGSwFFBFyIfyaExOvtA);
			}
			if (this.eBPrLTKigMDoivNHdWGXpBBEEmyv >= 0)
			{
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y = PlayerMouse.ffYIVBCpbCwgSirIAgJwuEMBHaRq(base.axes[this.eBPrLTKigMDoivNHdWGXpBBEEmyv], this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y, this.RtnwMStfzzeGSwFFBFyIfyaExOvtA);
			}
			this.sFVRJTYkpaDQbPiXuljlCvnIsHul(this.MWZulQcCDCJJOGKDVSkEjsUGfwLr);
			this.LpMzgGTDskBfHKLMFJnnuEkriZjS.x = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x - this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.x;
			this.LpMzgGTDskBfHKLMFJnnuEkriZjS.y = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y - this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.y;
			this.ildFkbULtWmyBqhibbHESBKuEDSh = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x != this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.x || this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y != this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.y;
			this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.x = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x;
			this.SaIvKAiSeOJLjsvQmJwrHUqihgyk.y = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y;
			return true;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00046690 File Offset: 0x00044890
		protected override void UpdateFinished()
		{
			base.UpdateFinished();
			if (this.ildFkbULtWmyBqhibbHESBKuEDSh && this.cYHiUPoJoyzBIUATMcNmgsgYiliGA != null)
			{
				try
				{
					this.cYHiUPoJoyzBIUATMcNmgsgYiliGA.Invoke(this.MWZulQcCDCJJOGKDVSkEjsUGfwLr);
				}
				catch (Exception ex)
				{
					string text = "An exception occurred in a listener of ScreenPositionChangedEvent. This means an exception was thrown by your code.\n";
					Exception ex2 = ex;
					Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
				}
				this.ildFkbULtWmyBqhibbHESBKuEDSh = false;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00016BA0 File Offset: 0x00014DA0
		protected override void ClearVars()
		{
			base.ClearVars();
			this.SaIvKAiSeOJLjsvQmJwrHUqihgyk = this.MWZulQcCDCJJOGKDVSkEjsUGfwLr;
			this.LpMzgGTDskBfHKLMFJnnuEkriZjS = Vector2.zero;
			this.CMOngWyZQAupCAckncoTFYreoLLrA();
			this.ildFkbULtWmyBqhibbHESBKuEDSh = false;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000466FC File Offset: 0x000448FC
		private void sFVRJTYkpaDQbPiXuljlCvnIsHul(Vector2 A_1)
		{
			if (!this.yYBPpPFZXUzVNnHzhIPzAoxlDQpE)
			{
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr = A_1;
				return;
			}
			if (this.JZkGbbQvXrpIejxyfxjDDMjauKpf == PlayerMouse.MovementAreaUnit.Screen)
			{
				float num = (float)Screen.width;
				float num2 = (float)Screen.height;
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x = Mathf.Clamp(A_1.x, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.xMin * num, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.xMax * num);
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y = Mathf.Clamp(A_1.y, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.yMin * num2, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.yMax * num2);
				return;
			}
			if (this.JZkGbbQvXrpIejxyfxjDDMjauKpf == PlayerMouse.MovementAreaUnit.Pixel)
			{
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.x = Mathf.Clamp(A_1.x, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.xMin, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.xMax);
				this.MWZulQcCDCJJOGKDVSkEjsUGfwLr.y = Mathf.Clamp(A_1.y, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.yMin, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.yMax);
				return;
			}
			throw new NotImplementedException();
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000467F8 File Offset: 0x000449F8
		private ScreenRect IEmCswfuDwpRmvsovCOnffgRwFyI()
		{
			if (this.JZkGbbQvXrpIejxyfxjDDMjauKpf == PlayerMouse.MovementAreaUnit.Screen)
			{
				return new ScreenRect(this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.xMin * (float)Screen.width, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.yMin * (float)Screen.height, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.width * (float)Screen.width, this.mSzgkuLUCpzntGUDGOyGiUJfXuZB.height * (float)Screen.height);
			}
			if (this.JZkGbbQvXrpIejxyfxjDDMjauKpf == PlayerMouse.MovementAreaUnit.Pixel)
			{
				return this.mSzgkuLUCpzntGUDGOyGiUJfXuZB;
			}
			throw new NotImplementedException();
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00016BCC File Offset: 0x00014DCC
		private void CMOngWyZQAupCAckncoTFYreoLLrA()
		{
			this.pnFnitVWoGKinDxGXjowXFANuEyH = Vector2.zero;
			this.uDDYOXkIGJiELwNlhWYQITjwhvGv = Vector2.zero;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00046870 File Offset: 0x00044A70
		private static float ffYIVBCpbCwgSirIAgJwuEMBHaRq(PlayerController.Axis A_0, float A_1, float A_2)
		{
			if (A_0 == null)
			{
				return A_1;
			}
			AxisCoordinateMode coordinateMode = A_0.coordinateMode;
			if (coordinateMode == AxisCoordinateMode.Absolute)
			{
				return A_0.value;
			}
			if (coordinateMode != AxisCoordinateMode.Relative)
			{
				throw new NotImplementedException();
			}
			return A_1 + A_0.value * A_2;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00016BE4 File Offset: 0x00014DE4
		bool IMouseInputSource.enabled
		{
			get
			{
				return base.enabled;
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00016BEC File Offset: 0x00014DEC
		bool IMouseInputSource.GetButtonDown(int button)
		{
			return base.GetButtonDown(button);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00016BF5 File Offset: 0x00014DF5
		bool IMouseInputSource.GetButtonUp(int button)
		{
			return base.GetButtonUp(button);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00016BFE File Offset: 0x00014DFE
		bool IMouseInputSource.GetButton(int button)
		{
			return base.GetButton(button);
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00016C07 File Offset: 0x00014E07
		Vector2 IMouseInputSource.screenPosition
		{
			get
			{
				return this.MWZulQcCDCJJOGKDVSkEjsUGfwLr;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00016C0F File Offset: 0x00014E0F
		Vector2 IMouseInputSource.screenPositionDelta
		{
			get
			{
				return this.LpMzgGTDskBfHKLMFJnnuEkriZjS;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00016C17 File Offset: 0x00014E17
		Vector2 IMouseInputSource.wheelDelta
		{
			get
			{
				if (this.wheel == null)
				{
					return Vector2.zero;
				}
				return this.wheel.value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IMouseInputSource.locked
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040003E0 RID: 992
		internal const bool hgHcGsiRwKKJahxujdUOYJCzqbiab = true;

		// Token: 0x040003E1 RID: 993
		internal const float JBaXSceNjmzswrKIkefUHmLjbpAFb = 1f;

		// Token: 0x040003E2 RID: 994
		internal const bool QNJzaXJpTofGeATmbHvEDtkgUaxT = true;

		// Token: 0x040003E3 RID: 995
		internal const bool NGZCNTHttLMUCfHdMEaWGrGeOzcA = true;

		// Token: 0x040003E4 RID: 996
		internal const PlayerMouse.MovementAreaUnit aLJYicSbUWEwEbTtjTXvCHFdaxcy = PlayerMouse.MovementAreaUnit.Screen;

		// Token: 0x040003E5 RID: 997
		internal static readonly ScreenRect qVdAYaSawRSBKCxXpApbfKhKvWLI = new ScreenRect(0f, 0f, 1f, 1f);

		// Token: 0x040003E6 RID: 998
		private const int ByIUCvqhRrXpGZlxAiswONoRjlCCA = 3;

		// Token: 0x040003E7 RID: 999
		private const int TFfIoEQtjqRyDthFXKohIiPrdzkX = 3;

		// Token: 0x040003E8 RID: 1000
		internal const string XngQiwDOozEIKqmmBhRLabjCuPtlA = "Movement";

		// Token: 0x040003E9 RID: 1001
		internal const string sFNhHeXcYCbQVBOnyakxNKELeyRlA = "Horizontal";

		// Token: 0x040003EA RID: 1002
		internal const string FSaEazDJcVbLeeVXFivTISrJhWtwB = "Vertical";

		// Token: 0x040003EB RID: 1003
		internal const string TbLftzhONMxRXxpoFccJRCtvzsfA = "Wheel";

		// Token: 0x040003EC RID: 1004
		internal const string gQZXLVUvlPCXELAeoIpGebOakcTDA = "Wheel Horizontal";

		// Token: 0x040003ED RID: 1005
		internal const string rtcIqYKLxiICSoXdAIfVsqtVcbLL = "Wheel Vertical";

		// Token: 0x040003EE RID: 1006
		internal const string utqhkVNAmBEXyprodwLkUyeHYNCc = "Left Button";

		// Token: 0x040003EF RID: 1007
		internal const string bMecvviOSQvCMRkuGTfZwwjWwLawA = "Right Button";

		// Token: 0x040003F0 RID: 1008
		internal const string DKnKyRNVHHPLDuxiLDOVjagLwOJI = "Middle Button";

		// Token: 0x040003F1 RID: 1009
		private readonly int mJCmKYdHKWIBGrdqVCgjBXlASkwkA = -1;

		// Token: 0x040003F2 RID: 1010
		private readonly int WqeoCxRvPieVdmcKbdDRFOZcuUWkA = -1;

		// Token: 0x040003F3 RID: 1011
		private readonly int eBPrLTKigMDoivNHdWGXpBBEEmyv = -1;

		// Token: 0x040003F4 RID: 1012
		private readonly int otMhLENfvqeuNTMoeIajyZNnCBGt = -1;

		// Token: 0x040003F5 RID: 1013
		private readonly int UKfpFqwqdTHhJjCLXjqiLjkFenjj = -1;

		// Token: 0x040003F6 RID: 1014
		private readonly int NbHdeIaYZawxJqVNLeEaZJhkguzn = -1;

		// Token: 0x040003F7 RID: 1015
		private bool ildFkbULtWmyBqhibbHESBKuEDSh;

		// Token: 0x040003F8 RID: 1016
		private Vector2 pnFnitVWoGKinDxGXjowXFANuEyH;

		// Token: 0x040003F9 RID: 1017
		private Vector2 uDDYOXkIGJiELwNlhWYQITjwhvGv;

		// Token: 0x040003FA RID: 1018
		private Vector2 MWZulQcCDCJJOGKDVSkEjsUGfwLr;

		// Token: 0x040003FB RID: 1019
		private Vector2 SaIvKAiSeOJLjsvQmJwrHUqihgyk;

		// Token: 0x040003FC RID: 1020
		private Vector2 LpMzgGTDskBfHKLMFJnnuEkriZjS;

		// Token: 0x040003FD RID: 1021
		private float RtnwMStfzzeGSwFFBFyIfyaExOvtA;

		// Token: 0x040003FE RID: 1022
		private bool ENheoXnFvoGAyGdSsVnlPdddLvXzA;

		// Token: 0x040003FF RID: 1023
		private Action<Vector2> cYHiUPoJoyzBIUATMcNmgsgYiliGA;

		// Token: 0x04000400 RID: 1024
		private bool nNMZlotEBVojWhngWAmoZcqKdMiD;

		// Token: 0x04000401 RID: 1025
		private ScreenRect mSzgkuLUCpzntGUDGOyGiUJfXuZB;

		// Token: 0x04000402 RID: 1026
		private bool yYBPpPFZXUzVNnHzhIPzAoxlDQpE;

		// Token: 0x04000403 RID: 1027
		private PlayerMouse.MovementAreaUnit JZkGbbQvXrpIejxyfxjDDMjauKpf;

		// Token: 0x020000B0 RID: 176
		public new sealed class Definition : PlayerController.Definition
		{
			// Token: 0x060006D0 RID: 1744 RVA: 0x00016C52 File Offset: 0x00014E52
			internal Definition()
			{
			}

			// Token: 0x04000404 RID: 1028
			public bool defaultToCenter = true;

			// Token: 0x04000405 RID: 1029
			public bool clampToMovementArea = true;

			// Token: 0x04000406 RID: 1030
			public ScreenRect movementArea = PlayerMouse.qVdAYaSawRSBKCxXpApbfKhKvWLI;

			// Token: 0x04000407 RID: 1031
			public PlayerMouse.MovementAreaUnit movementAreaUnit;

			// Token: 0x04000408 RID: 1032
			public float pointerSpeed = 1f;

			// Token: 0x04000409 RID: 1033
			public bool useHardwarePointerPosition = true;
		}

		// Token: 0x020000B1 RID: 177
		public new static class Factory
		{
			// Token: 0x060006D1 RID: 1745 RVA: 0x00016C85 File Offset: 0x00014E85
			public static PlayerMouse Create()
			{
				return PlayerMouse.Factory.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(3, 3);
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x000468AC File Offset: 0x00044AAC
			private static PlayerMouse cAHKDQxRzrFTQhvTGuCoLfSLJeXq(int A_0, int A_1)
			{
				if (A_0 < 0)
				{
					A_0 = 0;
				}
				if (A_1 < 0)
				{
					A_1 = 0;
				}
				List<PlayerController.Element.Definition> list = new List<PlayerController.Element.Definition>(A_0 + A_1);
				if (A_1 >= 1)
				{
					list.Add(new PlayerController.MouseAxis2D.Definition
					{
						name = "Movement",
						xAxis = new PlayerController.MouseAxis.Definition
						{
							name = "Horizontal"
						},
						yAxis = new PlayerController.MouseAxis.Definition
						{
							name = "Vertical"
						}
					});
				}
				if (A_1 >= 3)
				{
					list.Add(new PlayerController.MouseWheel.Definition
					{
						name = "Wheel",
						xAxis = new PlayerController.MouseWheelAxis.Definition
						{
							name = "Wheel Horizontal"
						},
						yAxis = new PlayerController.MouseWheelAxis.Definition
						{
							name = "Wheel Vertical"
						}
					});
				}
				for (int i = 4; i < A_1; i++)
				{
					list.Add(new PlayerController.Axis.Definition
					{
						coordinateMode = AxisCoordinateMode.Relative
					});
				}
				if (A_0 >= 1)
				{
					list.Add(new PlayerController.Button.Definition
					{
						name = "Left Button"
					});
				}
				if (A_0 >= 2)
				{
					list.Add(new PlayerController.Button.Definition
					{
						name = "Right Button"
					});
				}
				if (A_0 >= 3)
				{
					list.Add(new PlayerController.Button.Definition
					{
						name = "Middle Button"
					});
				}
				for (int j = 3; j < A_0; j++)
				{
					list.Add(new PlayerController.Button.Definition());
				}
				return new PlayerMouse(new PlayerMouse.Definition
				{
					elements = list
				});
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x00016C8E File Offset: 0x00014E8E
			public static PlayerMouse Create(PlayerMouse.Definition definition)
			{
				return new PlayerMouse(definition);
			}
		}

		// Token: 0x020000B2 RID: 178
		public enum MovementAreaUnit
		{
			// Token: 0x0400040B RID: 1035
			Screen,
			// Token: 0x0400040C RID: 1036
			Pixel
		}

		// Token: 0x020000B3 RID: 179
		[CompilerGenerated]
		[Serializable]
		private sealed class PCNKJoupeAJlKHYzOaoxnUCcZgBX
		{
			// Token: 0x060006D6 RID: 1750 RVA: 0x00016CA2 File Offset: 0x00014EA2
			internal bool cflHZxhMGgBuIyzIGuirVpJIaAWS(PlayerController.Axis A_1)
			{
				return A_1.GetType() == typeof(PlayerController.MouseWheelAxis) && !A_1.IZwdVbfeoKsLFJZxkxFxCpvyWmuoA;
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x00016CA2 File Offset: 0x00014EA2
			internal bool OtgtAaeXDZLFmuoVrLVVatyziGJt(PlayerController.Axis A_1)
			{
				return A_1.GetType() == typeof(PlayerController.MouseWheelAxis) && !A_1.IZwdVbfeoKsLFJZxkxFxCpvyWmuoA;
			}

			// Token: 0x0400040D RID: 1037
			public static readonly PlayerMouse.PCNKJoupeAJlKHYzOaoxnUCcZgBX <>9 = new PlayerMouse.PCNKJoupeAJlKHYzOaoxnUCcZgBX();

			// Token: 0x0400040E RID: 1038
			public static Predicate<PlayerController.Axis> <>9__18_0;

			// Token: 0x0400040F RID: 1039
			public static Predicate<PlayerController.Axis> <>9__18_1;
		}
	}
}

using System;
using Rewired.UI;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.ComponentControls.Effects
{
	// Token: 0x02000428 RID: 1064
	[RequireComponent(typeof(RectTransform))]
	[ExecuteInEditMode]
	[RequireComponent(typeof(Image))]
	[AddComponentMenu("Rewired/Touch Joystick Angle Indicator")]
	[DisallowMultipleComponent]
	public sealed class TouchJoystickAngleIndicator : MonoBehaviour, TouchJoystick.IStickPositionChangedHandler, IVisibilityChangedHandler
	{
		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x0002E729 File Offset: 0x0002C929
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x0002E731 File Offset: 0x0002C931
		public bool visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				if (this.visible == value)
				{
					return;
				}
				this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(value, false);
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x0002E74B File Offset: 0x0002C94B
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x0002E753 File Offset: 0x0002C953
		public bool targetAngleFromRotation
		{
			get
			{
				return this._targetAngleFromRotation;
			}
			set
			{
				if (this._targetAngleFromRotation == value)
				{
					return;
				}
				this._targetAngleFromRotation = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x0002E76C File Offset: 0x0002C96C
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x0002E78D File Offset: 0x0002C98D
		public float targetAngle
		{
			get
			{
				if (!this._targetAngleFromRotation)
				{
					return this._targetAngle;
				}
				return base.transform.localEulerAngles.z;
			}
			set
			{
				if (this._targetAngle == value)
				{
					return;
				}
				this._targetAngle = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x0002E7A6 File Offset: 0x0002C9A6
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x0002E7AE File Offset: 0x0002C9AE
		public bool fadeWithValue
		{
			get
			{
				return this._fadeWithValue;
			}
			set
			{
				if (this._fadeWithValue == value)
				{
					return;
				}
				this._fadeWithValue = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x0002E7C7 File Offset: 0x0002C9C7
		// (set) Token: 0x06002A1B RID: 10779 RVA: 0x0002E7CF File Offset: 0x0002C9CF
		public bool fadeWithAngle
		{
			get
			{
				return this._fadeWithAngle;
			}
			set
			{
				if (this._fadeWithAngle == value)
				{
					return;
				}
				this._fadeWithAngle = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x0002E7E8 File Offset: 0x0002C9E8
		// (set) Token: 0x06002A1D RID: 10781 RVA: 0x0002E7F0 File Offset: 0x0002C9F0
		public float fadeRange
		{
			get
			{
				return this._fadeRange;
			}
			set
			{
				if (this._fadeRange == value)
				{
					return;
				}
				this._fadeRange = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x0002E809 File Offset: 0x0002CA09
		// (set) Token: 0x06002A1F RID: 10783 RVA: 0x0002E811 File Offset: 0x0002CA11
		public Color activeColor
		{
			get
			{
				return this._activeColor;
			}
			set
			{
				this._activeColor = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x0002E820 File Offset: 0x0002CA20
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x0002E828 File Offset: 0x0002CA28
		public Color normalColor
		{
			get
			{
				return this._normalColor;
			}
			set
			{
				this._normalColor = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x000A76F8 File Offset: 0x000A58F8
		internal Image NcfVmWRcmJBQbprqYAxMWLhhPnOs
		{
			get
			{
				Image image;
				if ((image = this.cHyXvjwezEdyMDgBaEzOKygcAnAz) == null)
				{
					image = (this.cHyXvjwezEdyMDgBaEzOKygcAnAz = base.GetComponent<Image>());
				}
				return image;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x0002E837 File Offset: 0x0002CA37
		internal Sprite OcSnzezCZPYKYDUyQnQQnoOYBcPv
		{
			get
			{
				if (this.NcfVmWRcmJBQbprqYAxMWLhhPnOs == null)
				{
					return null;
				}
				if (this.cHyXvjwezEdyMDgBaEzOKygcAnAz.overrideSprite != null)
				{
					return this.cHyXvjwezEdyMDgBaEzOKygcAnAz.overrideSprite;
				}
				return this.cHyXvjwezEdyMDgBaEzOKygcAnAz.sprite;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x000A7720 File Offset: 0x000A5920
		internal RectTransform qupOcaEKCfrbpCMvCZOOiHnZFwKEA
		{
			get
			{
				RectTransform rectTransform;
				if ((rectTransform = this.LtocQSQZwZpCLTvDlPoCQhXSWloK) == null)
				{
					rectTransform = (this.LtocQSQZwZpCLTvDlPoCQhXSWloK = base.GetComponent<RectTransform>());
				}
				return rectTransform;
			}
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000A7748 File Offset: 0x000A5948
		[CustomObfuscation(rename = false)]
		private TouchJoystickAngleIndicator()
		{
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000A77C0 File Offset: 0x000A59C0
		internal bool zUiHOJtjoFfXouXiSvYdHLGwDjER(out Vector2 A_1)
		{
			A_1 = Vector2.zero;
			if (this.NcfVmWRcmJBQbprqYAxMWLhhPnOs == null)
			{
				return false;
			}
			Sprite sprite = this.cHyXvjwezEdyMDgBaEzOKygcAnAz.overrideSprite ?? this.cHyXvjwezEdyMDgBaEzOKygcAnAz.sprite;
			if (sprite == null)
			{
				return false;
			}
			Rect textureRect = sprite.textureRect;
			A_1.x = textureRect.width;
			A_1.y = textureRect.height;
			return true;
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x0002E873 File Offset: 0x0002CA73
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			this.OnTouchJoystickStickPositionChanged(Vector2.zero);
			this.EBlJLrPTMnFJHkWWwfVEGlvJuNll();
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x0002E886 File Offset: 0x0002CA86
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			if (!Application.isPlaying)
			{
				this.EBlJLrPTMnFJHkWWwfVEGlvJuNll();
				this.WYUefLodGyshCXhlJwUbWofuaMvT();
			}
			this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(this.nGavDQHuKZoFddfYiyhMqtZTTmZj);
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x0002E8A7 File Offset: 0x0002CAA7
		[CustomObfuscation(rename = false)]
		private void OnDisable()
		{
			this.buVeGDWNQkguxFAVtfSvlassRBbg();
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x0002E8AF File Offset: 0x0002CAAF
		[CustomObfuscation(rename = false)]
		private void OnValidate()
		{
			this.YSoCuiFuqXOHflgUiNlEbvVkJzFG();
			this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(this.nGavDQHuKZoFddfYiyhMqtZTTmZj);
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x0002E8C3 File Offset: 0x0002CAC3
		[CustomObfuscation(rename = false)]
		private void OnTransformParentChanged()
		{
			this.WYUefLodGyshCXhlJwUbWofuaMvT();
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x000A7830 File Offset: 0x000A5A30
		private void cZbUYYVakbfykEbpRoiFvpEMsQCFb(bool A_1, bool A_2)
		{
			if (this._visible == A_1 && !A_2)
			{
				return;
			}
			this._visible = A_1;
			if (!A_1)
			{
				Color normalColor = this._normalColor;
				normalColor.a = 0f;
				this.NcfVmWRcmJBQbprqYAxMWLhhPnOs.CrossFadeColor(normalColor, 0f, true, true);
				return;
			}
			this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(this.nGavDQHuKZoFddfYiyhMqtZTTmZj);
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000A7888 File Offset: 0x000A5A88
		private void moTDhKJsKgZYrjCiXBeZAfIyHjSDA(Vector2 A_1)
		{
			if (!this._visible)
			{
				Color normalColor = this._normalColor;
				normalColor.a = 0f;
				this.NcfVmWRcmJBQbprqYAxMWLhhPnOs.CrossFadeColor(normalColor, 0f, true, true);
				return;
			}
			if (!MathTools.ApproximatelyZero(A_1.sqrMagnitude))
			{
				float magnitude = A_1.magnitude;
				float num = Vector2.Angle(Vector2.up, A_1);
				float num2 = (this._targetAngleFromRotation ? base.transform.localEulerAngles.z : this._targetAngle) * -1f;
				float num3 = ((A_1.x < 0f) ? (360f - num) : num);
				Color color;
				if (this._fadeWithAngle || this._fadeWithValue)
				{
					float num4 = 1f;
					if (this._fadeWithValue)
					{
						num4 *= magnitude;
					}
					if (this._fadeWithAngle)
					{
						float num5 = Mathf.Abs(MathTools.DeltaAngle(num3, num2));
						float num6 = ((this._fadeRange != 0f) ? MathTools.Clamp01(1f - num5 / this._fadeRange) : 1f);
						num4 *= num6;
					}
					color = Color.Lerp(this._normalColor, this._activeColor, num4);
				}
				else
				{
					color = (MathTools.AngleIsNear(num3, num2, this._fadeRange) ? this._activeColor : this._normalColor);
				}
				this.NcfVmWRcmJBQbprqYAxMWLhhPnOs.CrossFadeColor(color, 0f, true, true);
				return;
			}
			this.NcfVmWRcmJBQbprqYAxMWLhhPnOs.CrossFadeColor(this._normalColor, 0f, true, true);
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x0002E8CB File Offset: 0x0002CACB
		private void EBlJLrPTMnFJHkWWwfVEGlvJuNll()
		{
			this.LxCmhYFIxXkhtnfJhulQzelVAsNA = this._visible;
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x0002E8D9 File Offset: 0x0002CAD9
		private void YSoCuiFuqXOHflgUiNlEbvVkJzFG()
		{
			if (this.LxCmhYFIxXkhtnfJhulQzelVAsNA != this._visible)
			{
				this.LxCmhYFIxXkhtnfJhulQzelVAsNA = this._visible;
				this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(this._visible, true);
			}
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x00011D31 File Offset: 0x0000FF31
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000A79FC File Offset: 0x000A5BFC
		private void WYUefLodGyshCXhlJwUbWofuaMvT()
		{
			this.buVeGDWNQkguxFAVtfSvlassRBbg();
			IRegistrar<TouchJoystickAngleIndicator> componentInSelfOrParents = UnityTools.GetComponentInSelfOrParents<IRegistrar<TouchJoystickAngleIndicator>>(base.transform);
			if (componentInSelfOrParents.IsNullOrDestroyed())
			{
				return;
			}
			componentInSelfOrParents.Register(this);
			this.iyIfdeaEEikGTPDxCYncdxAknIEEA = componentInSelfOrParents;
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x0002E902 File Offset: 0x0002CB02
		private void buVeGDWNQkguxFAVtfSvlassRBbg()
		{
			if (this.iyIfdeaEEikGTPDxCYncdxAknIEEA.IsNullOrDestroyed())
			{
				if (this.iyIfdeaEEikGTPDxCYncdxAknIEEA != null)
				{
					this.iyIfdeaEEikGTPDxCYncdxAknIEEA = null;
				}
				return;
			}
			this.iyIfdeaEEikGTPDxCYncdxAknIEEA.Deregister(this);
			this.iyIfdeaEEikGTPDxCYncdxAknIEEA = null;
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x0002E934 File Offset: 0x0002CB34
		public void OnVisibilityChanged(bool state)
		{
			this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(state, false);
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x0002E93E File Offset: 0x0002CB3E
		public void OnTouchJoystickStickPositionChanged(Vector2 value)
		{
			if (this == null)
			{
				return;
			}
			this.nGavDQHuKZoFddfYiyhMqtZTTmZj = value;
			if (!UnityTools.IsActiveAndEnabled(this))
			{
				return;
			}
			if (!this._visible)
			{
				return;
			}
			this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(value);
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x0002E96A File Offset: 0x0002CB6A
		void TouchJoystick.IStickPositionChangedHandler.OnStickPositionChanged(Vector2 value)
		{
			this.OnTouchJoystickStickPositionChanged(value);
		}

		// Token: 0x04001A00 RID: 6656
		[Tooltip("Toggles visibility.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _visible = true;

		// Token: 0x04001A01 RID: 6657
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("If enabled, the target angle will be determined by the transform's Local Rotation Z. Otherwise, the activation angle must be manually set.")]
		private bool _targetAngleFromRotation = true;

		// Token: 0x04001A02 RID: 6658
		[CustomObfuscation(rename = false)]
		[Range(0f, -360f)]
		[SerializeField]
		[Tooltip("The joystick angle at which this object should be considered fully active.\n0 = up with negative values increase rotating clockwise. Example: -45 degrees = up-right.")]
		private float _targetAngle;

		// Token: 0x04001A03 RID: 6659
		[CustomObfuscation(rename = false)]
		[Tooltip("If enabled, the color will fade in and out based on the current joystick value.")]
		[SerializeField]
		private bool _fadeWithValue = true;

		// Token: 0x04001A04 RID: 6660
		[Tooltip("If enabled, the color will fade in and out based on the current joystick angle. As the angle approaches the Target Angle, the color will become more intense.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _fadeWithAngle = true;

		// Token: 0x04001A05 RID: 6661
		[Range(0f, 360f)]
		[Tooltip("The angle of rotation away from the Target Angle where the color fully fades out. If Fade with Angle is enabled, this is used to determine when the color will fully fade out when the joystick angle rotates away from the the Target Angle. This should be set to 1/2 of the complete rotation arc. Example: A value of 45 degrees would make the color fully fade out when the joystick angle is 45 degrees away from the Target Angle on either side, giving a complete arc of 90 degrees.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private float _fadeRange = 45f;

		// Token: 0x04001A06 RID: 6662
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The color when fully active.")]
		private Color _activeColor = new Color(1f, 1f, 1f, 1f);

		// Token: 0x04001A07 RID: 6663
		[CustomObfuscation(rename = false)]
		[Tooltip("The color when not active.")]
		[SerializeField]
		private Color _normalColor = new Color(1f, 1f, 1f, 0.3f);

		// Token: 0x04001A08 RID: 6664
		private Image cHyXvjwezEdyMDgBaEzOKygcAnAz;

		// Token: 0x04001A09 RID: 6665
		private RectTransform LtocQSQZwZpCLTvDlPoCQhXSWloK;

		// Token: 0x04001A0A RID: 6666
		private Vector2 nGavDQHuKZoFddfYiyhMqtZTTmZj;

		// Token: 0x04001A0B RID: 6667
		private bool LxCmhYFIxXkhtnfJhulQzelVAsNA;

		// Token: 0x04001A0C RID: 6668
		private IRegistrar<TouchJoystickAngleIndicator> iyIfdeaEEikGTPDxCYncdxAknIEEA;
	}
}

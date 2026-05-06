using System;
using Rewired.UI;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.ComponentControls.Effects
{
	// Token: 0x02000427 RID: 1063
	[RequireComponent(typeof(RectTransform))]
	[AddComponentMenu("Rewired/Touch Interactable Transitioner")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public sealed class TouchInteractableTransitioner : MonoBehaviour, TouchInteractable.IInteractionStateTransitionHandler, IVisibilityChangedHandler
	{
		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x0002E506 File Offset: 0x0002C706
		// (set) Token: 0x060029EC RID: 10732 RVA: 0x0002E50E File Offset: 0x0002C70E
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

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x0002E528 File Offset: 0x0002C728
		// (set) Token: 0x060029EE RID: 10734 RVA: 0x0002E530 File Offset: 0x0002C730
		public TouchInteractable.TransitionTypeFlags transitionType
		{
			get
			{
				return this._transitionType;
			}
			set
			{
				if (this._transitionType == value)
				{
					return;
				}
				this._transitionType = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060029EF RID: 10735 RVA: 0x0002E549 File Offset: 0x0002C749
		// (set) Token: 0x060029F0 RID: 10736 RVA: 0x0002E551 File Offset: 0x0002C751
		public ColorBlock transitionColorTint
		{
			get
			{
				return this._transitionColorTint;
			}
			set
			{
				this._transitionColorTint = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060029F1 RID: 10737 RVA: 0x0002E560 File Offset: 0x0002C760
		// (set) Token: 0x060029F2 RID: 10738 RVA: 0x0002E568 File Offset: 0x0002C768
		public SpriteState transitionSpriteState
		{
			get
			{
				return this._transitionSpriteState;
			}
			set
			{
				if (this._transitionSpriteState.Equals(value))
				{
					return;
				}
				this._transitionSpriteState = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060029F3 RID: 10739 RVA: 0x0002E586 File Offset: 0x0002C786
		// (set) Token: 0x060029F4 RID: 10740 RVA: 0x0002E58E File Offset: 0x0002C78E
		public AnimationTriggers transitionAnimationTriggers
		{
			get
			{
				return this._transitionAnimationTriggers;
			}
			set
			{
				if (this._transitionAnimationTriggers == value)
				{
					return;
				}
				this._transitionAnimationTriggers = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x0002E5A7 File Offset: 0x0002C7A7
		// (set) Token: 0x060029F6 RID: 10742 RVA: 0x0002E5AF File Offset: 0x0002C7AF
		public Graphic targetGraphic
		{
			get
			{
				return this._targetGraphic;
			}
			set
			{
				if (this._targetGraphic == value)
				{
					return;
				}
				this._targetGraphic = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060029F7 RID: 10743 RVA: 0x0002E5CD File Offset: 0x0002C7CD
		// (set) Token: 0x060029F8 RID: 10744 RVA: 0x0002E5D5 File Offset: 0x0002C7D5
		public bool syncFadeDurationWithTransitionEvent
		{
			get
			{
				return this._syncFadeDurationWithTransitionEvent;
			}
			set
			{
				if (this._syncFadeDurationWithTransitionEvent == value)
				{
					return;
				}
				this._syncFadeDurationWithTransitionEvent = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x0002E5EE File Offset: 0x0002C7EE
		// (set) Token: 0x060029FA RID: 10746 RVA: 0x0002E5F6 File Offset: 0x0002C7F6
		public bool syncColorTintWithTransitionEvent
		{
			get
			{
				return this._syncColorTintWithTransitionEvent;
			}
			set
			{
				if (this._syncColorTintWithTransitionEvent == value)
				{
					return;
				}
				this._syncColorTintWithTransitionEvent = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060029FB RID: 10747 RVA: 0x0002E60F File Offset: 0x0002C80F
		// (set) Token: 0x060029FC RID: 10748 RVA: 0x0002E5AF File Offset: 0x0002C7AF
		public Image image
		{
			get
			{
				return this._targetGraphic as Image;
			}
			set
			{
				if (this._targetGraphic == value)
				{
					return;
				}
				this._targetGraphic = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x0002CCBA File Offset: 0x0002AEBA
		public Animator animator
		{
			get
			{
				return base.gameObject.GetComponent<Animator>();
			}
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000A7324 File Offset: 0x000A5524
		[CustomObfuscation(rename = false)]
		private TouchInteractableTransitioner()
		{
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x0002E61C File Offset: 0x0002C81C
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (this._targetGraphic == null)
			{
				this._targetGraphic = base.gameObject.GetComponent<Graphic>();
			}
			this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(this._visible, true);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x0002E652 File Offset: 0x0002C852
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			if (!Application.isPlaying)
			{
				this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(this._visible, true);
			}
			this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x0002E66F File Offset: 0x0002C86F
		[CustomObfuscation(rename = false)]
		private void OnDisable()
		{
			this.ZXUjEwRETsTPakSWZFvowSvwBxXL();
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000A73BC File Offset: 0x000A55BC
		[CustomObfuscation(rename = false)]
		private void OnValidate()
		{
			this._transitionColorTint.fadeDuration = Mathf.Max(this._transitionColorTint.fadeDuration, 0f);
			if (UnityTools.IsActiveAndEnabled(this))
			{
				this.vxxAuTbGFHsfyqEpWLQrrQxyDzPK(null);
				this.obCfeILKXHfApgAliilCwQTXibeoA(Color.white, true);
				this.aQVRhgKhsSWIlVivzKpbhNajqPHO(this._transitionAnimationTriggers.normalTrigger);
				this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
			}
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x0002E677 File Offset: 0x0002C877
		[CustomObfuscation(rename = false)]
		private void Reset()
		{
			this._targetGraphic = base.gameObject.GetComponent<Graphic>();
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x0002E68A File Offset: 0x0002C88A
		[CustomObfuscation(rename = false)]
		private void OnCanvasGroupWasChanged()
		{
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x0002E68A File Offset: 0x0002C88A
		[CustomObfuscation(rename = false)]
		private void OnAnimationPropertiesWereApplied()
		{
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x0002E68A File Offset: 0x0002C88A
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x0002E692 File Offset: 0x0002C892
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			if (!Application.isPlaying)
			{
				this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
				return;
			}
			this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(false);
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x0002E6AA File Offset: 0x0002C8AA
		private void TVZAHFKQyBubTXzHJvwnFbMYQlrE(bool A_1)
		{
			this.uReSOugQvyLkMghcKBRmLtlLUFJA(this.UeHBcROwhRtoTeMKyJuUdaCwcSYZ, A_1);
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x0002E6B9 File Offset: 0x0002C8B9
		private void cZbUYYVakbfykEbpRoiFvpEMsQCFb(bool A_1, bool A_2)
		{
			if (this._visible == A_1 && !A_2)
			{
				return;
			}
			this._visible = A_1;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x0002B7F9 File Offset: 0x000299F9
		private bool FLuZGdGaOjGaIYfmnKkmrJVltefj()
		{
			return UnityTools.IsActiveAndEnabled(this);
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000A7424 File Offset: 0x000A5624
		private void ZXUjEwRETsTPakSWZFvowSvwBxXL()
		{
			string normalTrigger = this._transitionAnimationTriggers.normalTrigger;
			if ((this._transitionType & TouchInteractable.TransitionTypeFlags.ColorTint) != TouchInteractable.TransitionTypeFlags.None)
			{
				this.obCfeILKXHfApgAliilCwQTXibeoA(Color.white, true);
			}
			if ((this._transitionType & TouchInteractable.TransitionTypeFlags.SpriteSwap) != TouchInteractable.TransitionTypeFlags.None)
			{
				this.vxxAuTbGFHsfyqEpWLQrrQxyDzPK(null);
			}
			if ((this._transitionType & TouchInteractable.TransitionTypeFlags.Animation) != TouchInteractable.TransitionTypeFlags.None)
			{
				this.aQVRhgKhsSWIlVivzKpbhNajqPHO(normalTrigger);
			}
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000A7478 File Offset: 0x000A5678
		private void uReSOugQvyLkMghcKBRmLtlLUFJA(TouchInteractable.InteractionState A_1, bool A_2)
		{
			Color color;
			Sprite sprite;
			string text;
			switch (A_1)
			{
			case TouchInteractable.InteractionState.Normal:
				color = this._transitionColorTint.normalColor;
				sprite = null;
				text = this._transitionAnimationTriggers.normalTrigger;
				break;
			case TouchInteractable.InteractionState.Highlighted:
				color = this._transitionColorTint.highlightedColor;
				sprite = this._transitionSpriteState.highlightedSprite;
				text = this._transitionAnimationTriggers.highlightedTrigger;
				break;
			case TouchInteractable.InteractionState.Pressed:
				color = this._transitionColorTint.pressedColor;
				sprite = this._transitionSpriteState.pressedSprite;
				text = this._transitionAnimationTriggers.pressedTrigger;
				break;
			case TouchInteractable.InteractionState.Disabled:
				color = this._transitionColorTint.disabledColor;
				sprite = this._transitionSpriteState.disabledSprite;
				text = this._transitionAnimationTriggers.disabledTrigger;
				break;
			default:
				color = Color.black;
				sprite = null;
				text = string.Empty;
				break;
			}
			bool flag = (this._transitionType & TouchInteractable.TransitionTypeFlags.ColorTint) > TouchInteractable.TransitionTypeFlags.None;
			if (!flag)
			{
				color = Color.white;
			}
			if (!this._visible)
			{
				color.a = 0f;
			}
			if (base.gameObject.activeInHierarchy)
			{
				if (flag)
				{
					this.obCfeILKXHfApgAliilCwQTXibeoA(color * this._transitionColorTint.colorMultiplier, A_2);
				}
				else
				{
					this.obCfeILKXHfApgAliilCwQTXibeoA(color, A_2);
				}
				if ((this._transitionType & TouchInteractable.TransitionTypeFlags.SpriteSwap) != TouchInteractable.TransitionTypeFlags.None)
				{
					this.vxxAuTbGFHsfyqEpWLQrrQxyDzPK(sprite);
				}
				if ((this._transitionType & TouchInteractable.TransitionTypeFlags.Animation) != TouchInteractable.TransitionTypeFlags.None)
				{
					this.aQVRhgKhsSWIlVivzKpbhNajqPHO(text);
				}
			}
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x0002E6CF File Offset: 0x0002C8CF
		private void obCfeILKXHfApgAliilCwQTXibeoA(Color A_1, bool A_2)
		{
			if (this._targetGraphic == null)
			{
				return;
			}
			this._targetGraphic.CrossFadeColor(A_1, A_2 ? 0f : this._transitionColorTint.fadeDuration, true, true);
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x0002E703 File Offset: 0x0002C903
		private void vxxAuTbGFHsfyqEpWLQrrQxyDzPK(Sprite A_1)
		{
			if (this.image == null)
			{
				return;
			}
			this.image.overrideSprite = A_1;
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000A75BC File Offset: 0x000A57BC
		private void aQVRhgKhsSWIlVivzKpbhNajqPHO(string A_1)
		{
			if ((this._transitionType & TouchInteractable.TransitionTypeFlags.Animation) == TouchInteractable.TransitionTypeFlags.None || this.animator == null || !UnityTools.IsActiveAndEnabled(this.animator) || this.animator.runtimeAnimatorController == null || string.IsNullOrEmpty(A_1))
			{
				return;
			}
			this.animator.ResetTrigger(this._transitionAnimationTriggers.normalTrigger);
			this.animator.ResetTrigger(this._transitionAnimationTriggers.pressedTrigger);
			this.animator.ResetTrigger(this._transitionAnimationTriggers.highlightedTrigger);
			this.animator.ResetTrigger(this._transitionAnimationTriggers.disabledTrigger);
			this.animator.SetTrigger(A_1);
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000A7670 File Offset: 0x000A5870
		public void OnInteractionStateTransition(TouchInteractable.InteractionStateTransitionArgs args)
		{
			this.UeHBcROwhRtoTeMKyJuUdaCwcSYZ = args.state;
			if (this._syncFadeDurationWithTransitionEvent)
			{
				this._transitionColorTint.fadeDuration = args.duration;
			}
			if (this._syncColorTintWithTransitionEvent)
			{
				if ((this._transitionType & TouchInteractable.TransitionTypeFlags.ColorTint) == TouchInteractable.TransitionTypeFlags.None)
				{
					this._transitionType |= TouchInteractable.TransitionTypeFlags.ColorTint;
				}
				if (args.sender != null)
				{
					this._transitionColorTint = args.sender.transitionColorTint;
				}
			}
			if (Application.isPlaying)
			{
				this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(false);
				return;
			}
			this.OnValidate();
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0002E720 File Offset: 0x0002C920
		public void OnVisibilityChanged(bool state)
		{
			this.visible = state;
		}

		// Token: 0x040019F7 RID: 6647
		[Tooltip("Toggles visibility. An invisible control can still be interacted with. This property only has any effect when used with an Image Component.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _visible = true;

		// Token: 0x040019F8 RID: 6648
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Bitmask(typeof(TouchInteractable.TransitionTypeFlags))]
		[Tooltip("The transition type(s) to be used when transitioning to various states. Multiple transition types can be used simultaneously.")]
		private TouchInteractable.TransitionTypeFlags _transitionType;

		// Token: 0x040019F9 RID: 6649
		[SerializeField]
		[Tooltip("Settings using for Color Tint transitions.")]
		[CustomObfuscation(rename = false)]
		private ColorBlock _transitionColorTint = new ColorBlock
		{
			colorMultiplier = 1f,
			disabledColor = new Color(0.78125f, 0.78125f, 0.78125f, 0.5f),
			highlightedColor = Color.white,
			normalColor = Color.white,
			pressedColor = Color.white,
			fadeDuration = 0.1f
		};

		// Token: 0x040019FA RID: 6650
		[Tooltip("Settings using for Sprite State transitions.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private SpriteState _transitionSpriteState;

		// Token: 0x040019FB RID: 6651
		[Tooltip("Settings using for Animation Trigger transitions.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private AnimationTriggers _transitionAnimationTriggers = new AnimationTriggers();

		// Token: 0x040019FC RID: 6652
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The target Graphic component for interaction state transitions. This should normally be set to an Image component on this GameObject.")]
		private Graphic _targetGraphic;

		// Token: 0x040019FD RID: 6653
		[SerializeField]
		[Tooltip("Toggles whether the fade duration is set by incoming transition events. If enabled, the duration of fades for visibility and Color Tint transitions will be synchronized with the event sender.")]
		[CustomObfuscation(rename = false)]
		private bool _syncFadeDurationWithTransitionEvent = true;

		// Token: 0x040019FE RID: 6654
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Toggles whether the color tint is set by incoming transition events. If enabled, the color tint transition of the event sender will override any color tint setting here. This setting overrides Sync Fade Duration With Transition Event.")]
		private bool _syncColorTintWithTransitionEvent;

		// Token: 0x040019FF RID: 6655
		private TouchInteractable.InteractionState UeHBcROwhRtoTeMKyJuUdaCwcSYZ;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Rewired.UI;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Classes.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.ComponentControls
{
	// Token: 0x020003F9 RID: 1017
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[Serializable]
	public abstract class TouchInteractable : TouchControl, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600283E RID: 10302 RVA: 0x0002CA79 File Offset: 0x0002AC79
		// (remove) Token: 0x0600283F RID: 10303 RVA: 0x0002CA87 File Offset: 0x0002AC87
		public event UnityAction<TouchInteractable.InteractionStateTransitionArgs> InteractionStateSetEvent
		{
			add
			{
				this._onInteractionStateTransition.AddListener(value);
			}
			remove
			{
				this._onInteractionStateTransition.RemoveListener(value);
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002840 RID: 10304 RVA: 0x0002CA95 File Offset: 0x0002AC95
		// (remove) Token: 0x06002841 RID: 10305 RVA: 0x0002CAA3 File Offset: 0x0002ACA3
		public event UnityAction<bool> VisibilityChangedEvent
		{
			add
			{
				this._onVisibilityChanged.AddListener(value);
			}
			remove
			{
				this._onVisibilityChanged.RemoveListener(value);
			}
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002842 RID: 10306 RVA: 0x0002CAB1 File Offset: 0x0002ACB1
		// (remove) Token: 0x06002843 RID: 10307 RVA: 0x0002CABF File Offset: 0x0002ACBF
		public event UnityAction InteractionStateChangedToNormal
		{
			add
			{
				this._onInteractionStateChangedToNormal.AddListener(value);
			}
			remove
			{
				this._onInteractionStateChangedToNormal.RemoveListener(value);
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06002844 RID: 10308 RVA: 0x0002CACD File Offset: 0x0002ACCD
		// (remove) Token: 0x06002845 RID: 10309 RVA: 0x0002CADB File Offset: 0x0002ACDB
		public event UnityAction InteractionStateChangedToHighlighted
		{
			add
			{
				this._onInteractionStateChangedToHighlighted.AddListener(value);
			}
			remove
			{
				this._onInteractionStateChangedToHighlighted.RemoveListener(value);
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06002846 RID: 10310 RVA: 0x0002CAE9 File Offset: 0x0002ACE9
		// (remove) Token: 0x06002847 RID: 10311 RVA: 0x0002CAF7 File Offset: 0x0002ACF7
		public event UnityAction InteractionStateChangedToPressed
		{
			add
			{
				this._onInteractionStateChangedToPressed.AddListener(value);
			}
			remove
			{
				this._onInteractionStateChangedToPressed.RemoveListener(value);
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06002848 RID: 10312 RVA: 0x0002CB05 File Offset: 0x0002AD05
		// (remove) Token: 0x06002849 RID: 10313 RVA: 0x0002CB13 File Offset: 0x0002AD13
		public event UnityAction InteractionStateChangedToDisabled
		{
			add
			{
				this._onInteractionStateChangedToDisabled.AddListener(value);
			}
			remove
			{
				this._onInteractionStateChangedToDisabled.RemoveListener(value);
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x0002CB21 File Offset: 0x0002AD21
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<IVisibilityChangedHandler, bool> bbmDiEZVkkdskBgfFEBieeNbZAGyB
		{
			get
			{
				if (this.__hierarchyVisibilityChangedHandlers == null)
				{
					this.__hierarchyVisibilityChangedHandlers = new inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<IVisibilityChangedHandler, bool>(WUHSeDyJSOhVeSowLzlGQvJvBUxc.uWgLTxGhcktAaPUceeZMUBSESbyD);
					this.__hierarchyVisibilityChangedHandlers.GetHandlers(base.transform);
				}
				return this.__hierarchyVisibilityChangedHandlers;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x0002CB52 File Offset: 0x0002AD52
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs> iqHgEOlrGLiIfWJKqKTKZvfyjSsn
		{
			get
			{
				if (this.__hierarchyInteractionStateTransitionHandlers == null)
				{
					this.__hierarchyInteractionStateTransitionHandlers = new inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs>(TouchInteractable.daABAMavLEhtqfymdUSEeHWanwcg);
					this.__hierarchyInteractionStateTransitionHandlers.GetHandlers(base.transform);
				}
				return this.__hierarchyInteractionStateTransitionHandlers;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0002CB83 File Offset: 0x0002AD83
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x0002CB8B File Offset: 0x0002AD8B
		public bool interactable
		{
			get
			{
				return this._interactable;
			}
			set
			{
				if (this._interactable == value)
				{
					return;
				}
				this._interactable = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0002CBA4 File Offset: 0x0002ADA4
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x0002CBAC File Offset: 0x0002ADAC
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

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0002CBC6 File Offset: 0x0002ADC6
		// (set) Token: 0x06002851 RID: 10321 RVA: 0x0002CBCE File Offset: 0x0002ADCE
		public bool hideWhenIdle
		{
			get
			{
				return this._hideWhenIdle;
			}
			set
			{
				if (this._hideWhenIdle == value)
				{
					return;
				}
				this._hideWhenIdle = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x0002CBE7 File Offset: 0x0002ADE7
		// (set) Token: 0x06002853 RID: 10323 RVA: 0x0002CBEF File Offset: 0x0002ADEF
		public TouchInteractable.MouseButtonFlags allowedMouseButtons
		{
			get
			{
				return this._allowedMouseButtons;
			}
			set
			{
				if (this._allowedMouseButtons == value)
				{
					return;
				}
				this._allowedMouseButtons = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x0002CC08 File Offset: 0x0002AE08
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x0002CC10 File Offset: 0x0002AE10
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

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x0002CC29 File Offset: 0x0002AE29
		// (set) Token: 0x06002857 RID: 10327 RVA: 0x0002CC31 File Offset: 0x0002AE31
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

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x0002CC40 File Offset: 0x0002AE40
		// (set) Token: 0x06002859 RID: 10329 RVA: 0x0002CC48 File Offset: 0x0002AE48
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

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x0002CC66 File Offset: 0x0002AE66
		// (set) Token: 0x0600285B RID: 10331 RVA: 0x0002CC6E File Offset: 0x0002AE6E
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

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x0002CC87 File Offset: 0x0002AE87
		// (set) Token: 0x0600285D RID: 10333 RVA: 0x0002CC8F File Offset: 0x0002AE8F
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

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x0002CCAD File Offset: 0x0002AEAD
		// (set) Token: 0x0600285F RID: 10335 RVA: 0x0002CC8F File Offset: 0x0002AE8F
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

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x0002CCBA File Offset: 0x0002AEBA
		public Animator animator
		{
			get
			{
				return base.gameObject.GetComponent<Animator>();
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002861 RID: 10337 RVA: 0x0002CCC7 File Offset: 0x0002AEC7
		public TouchInteractable.InteractionState interactionState
		{
			get
			{
				return this._interactionState;
			}
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x000A3BAC File Offset: 0x000A1DAC
		[CustomObfuscation(rename = false)]
		internal TouchInteractable()
		{
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x0002CCCF File Offset: 0x0002AECF
		[CustomObfuscation(rename = false)]
		internal override void Awake()
		{
			base.Awake();
			if (!Application.isPlaying)
			{
				return;
			}
			if (this._targetGraphic == null)
			{
				this._targetGraphic = base.gameObject.GetComponent<Graphic>();
			}
			this.EBlJLrPTMnFJHkWWwfVEGlvJuNll();
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x000A3CA8 File Offset: 0x000A1EA8
		[CustomObfuscation(rename = false)]
		internal override void OnCanvasGroupChanged()
		{
			base.OnCanvasGroupChanged();
			bool flag = true;
			Transform transform = base.transform;
			while (transform != null)
			{
				transform.GetComponents<CanvasGroup>(this._canvasGroupCache);
				bool flag2 = false;
				for (int i = 0; i < this._canvasGroupCache.Count; i++)
				{
					if (!this._canvasGroupCache[i].interactable)
					{
						flag = false;
						flag2 = true;
					}
					if (this._canvasGroupCache[i].ignoreParentGroups)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					break;
				}
				transform = transform.parent;
			}
			if (flag != this._groupsAllowInteraction)
			{
				this._groupsAllowInteraction = flag;
				this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
			}
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x0002CD04 File Offset: 0x0002AF04
		[CustomObfuscation(rename = false)]
		internal override void OnDidApplyAnimationProperties()
		{
			base.OnDidApplyAnimationProperties();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x0002CD12 File Offset: 0x0002AF12
		[CustomObfuscation(rename = false)]
		internal override void OnEnable()
		{
			base.OnEnable();
			if (!Application.isPlaying)
			{
				this.EBlJLrPTMnFJHkWWwfVEGlvJuNll();
			}
			this.aOcaifcZxMWHnaOaolVFFPQdHRqeA(TouchInteractable.InteractionState.Normal);
			this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x0002CD36 File Offset: 0x0002AF36
		[CustomObfuscation(rename = false)]
		internal override void OnDisable()
		{
			this.ZXUjEwRETsTPakSWZFvowSvwBxXL();
			base.OnDisable();
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x000A3D40 File Offset: 0x000A1F40
		[CustomObfuscation(rename = false)]
		internal override void OnValidate()
		{
			base.OnValidate();
			this._transitionColorTint.fadeDuration = Mathf.Max(this._transitionColorTint.fadeDuration, 0f);
			if (base.PtSREMhhJXEmbrypczTShWxHWdzI())
			{
				if (!this._interactable && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == base.gameObject)
				{
					EventSystem.current.SetSelectedGameObject(null);
				}
				this.vxxAuTbGFHsfyqEpWLQrrQxyDzPK(null);
				this.obCfeILKXHfApgAliilCwQTXibeoA(Color.white, true);
				this.aQVRhgKhsSWIlVivzKpbhNajqPHO(this._transitionAnimationTriggers.normalTrigger);
				this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
			}
			this.GTadFoeLGybBIWbDzmFlpxEgJBXP();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x0002CD44 File Offset: 0x0002AF44
		[CustomObfuscation(rename = false)]
		internal override void Reset()
		{
			this._targetGraphic = base.gameObject.GetComponent<Graphic>();
			this._allowedMouseButtons = TouchInteractable.MouseButtonFlags.LeftButton;
			base.Reset();
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x0002CD64 File Offset: 0x0002AF64
		internal override void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			base.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			this.pIKeBTRWAlqXZehfjdzxHdvPSPgA();
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x0002CD72 File Offset: 0x0002AF72
		internal override void BEwfxtQDOyGzCpjunENyQsrcIqeU()
		{
			base.BEwfxtQDOyGzCpjunENyQsrcIqeU();
			this.GTadFoeLGybBIWbDzmFlpxEgJBXP();
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000A3DEC File Offset: 0x000A1FEC
		private void ZXUjEwRETsTPakSWZFvowSvwBxXL()
		{
			string normalTrigger = this._transitionAnimationTriggers.normalTrigger;
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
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

		// Token: 0x0600286D RID: 10349 RVA: 0x000A3E4C File Offset: 0x000A204C
		private void uReSOugQvyLkMghcKBRmLtlLUFJA(TouchInteractable.InteractionState A_1, bool A_2)
		{
			Color color;
			Sprite sprite;
			string text;
			UnityEvent unityEvent;
			switch (A_1)
			{
			case TouchInteractable.InteractionState.Normal:
				color = this._transitionColorTint.normalColor;
				sprite = null;
				text = this._transitionAnimationTriggers.normalTrigger;
				unityEvent = this._onInteractionStateChangedToNormal;
				break;
			case TouchInteractable.InteractionState.Highlighted:
				color = this._transitionColorTint.highlightedColor;
				sprite = this._transitionSpriteState.highlightedSprite;
				text = this._transitionAnimationTriggers.highlightedTrigger;
				unityEvent = this._onInteractionStateChangedToHighlighted;
				break;
			case TouchInteractable.InteractionState.Pressed:
				color = this._transitionColorTint.pressedColor;
				sprite = this._transitionSpriteState.pressedSprite;
				text = this._transitionAnimationTriggers.pressedTrigger;
				unityEvent = this._onInteractionStateChangedToPressed;
				break;
			case TouchInteractable.InteractionState.Disabled:
				color = this._transitionColorTint.disabledColor;
				sprite = this._transitionSpriteState.disabledSprite;
				text = this._transitionAnimationTriggers.disabledTrigger;
				unityEvent = this._onInteractionStateChangedToDisabled;
				break;
			default:
				color = Color.black;
				sprite = null;
				text = string.Empty;
				unityEvent = null;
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
			if (this._allowSendingEvents)
			{
				TouchInteractable._transitionArgs.NZcHunOZCJickppIGyDyvVCUUohB(this, A_1, A_2 ? 0f : this._transitionColorTint.fadeDuration);
				this.iqHgEOlrGLiIfWJKqKTKZvfyjSsn.ExecuteOnAll(TouchInteractable._transitionArgs);
				if (this._onInteractionStateTransition != null)
				{
					this._onInteractionStateTransition.Invoke(TouchInteractable._transitionArgs);
				}
				if (unityEvent != null)
				{
					unityEvent.Invoke();
				}
			}
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x0002CD80 File Offset: 0x0002AF80
		private void obCfeILKXHfApgAliilCwQTXibeoA(Color A_1, bool A_2)
		{
			if (this._targetGraphic == null)
			{
				return;
			}
			this._targetGraphic.CrossFadeColor(A_1, A_2 ? 0f : this._transitionColorTint.fadeDuration, true, true);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x0002CDB4 File Offset: 0x0002AFB4
		private void vxxAuTbGFHsfyqEpWLQrrQxyDzPK(Sprite A_1)
		{
			if (this.image == null)
			{
				return;
			}
			this.image.overrideSprite = A_1;
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000A400C File Offset: 0x000A220C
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

		// Token: 0x06002871 RID: 10353 RVA: 0x000A40C0 File Offset: 0x000A22C0
		private void TVZAHFKQyBubTXzHJvwnFbMYQlrE(bool A_1)
		{
			TouchInteractable.InteractionState interactionState = this._interactionState;
			if (base.PtSREMhhJXEmbrypczTShWxHWdzI() && !this.IsInteractable())
			{
				interactionState = TouchInteractable.InteractionState.Disabled;
			}
			this.uReSOugQvyLkMghcKBRmLtlLUFJA(interactionState, A_1);
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0002CDD1 File Offset: 0x0002AFD1
		public bool IsInteractable()
		{
			return this._groupsAllowInteraction && this._interactable;
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x0002CDE3 File Offset: 0x0002AFE3
		internal virtual bool izarFWTvJGEwmJMjWUHnnhQLXhBF()
		{
			return base.PtSREMhhJXEmbrypczTShWxHWdzI() && this.qafvYGRXmqwZgtgTNXYADIPlzJpE && this.BBvDIMAOAiufojeDYfLqIKXgaFHyB;
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x000A40F0 File Offset: 0x000A22F0
		internal void VmrZeetyJfLoqSfZtCECVTqtWwGQ(BaseEventData A_1)
		{
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !this.IsInteractable())
			{
				return;
			}
			TouchInteractable.InteractionState interactionState = this.CDcIyCmYjIiocrrFiGPyCohcMOXk(A_1);
			if (interactionState == this._interactionState)
			{
				return;
			}
			this.aOcaifcZxMWHnaOaolVFFPQdHRqeA(interactionState);
			this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(false);
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x0002CDFF File Offset: 0x0002AFFF
		internal virtual bool lLOwqVNMwzbEhScCtpPhjIxrQYoQ(GameObject A_1)
		{
			return base.gameObject == A_1;
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x000A4130 File Offset: 0x000A2330
		private bool laMzKiHKVOkCPIOiQozqVQCPlkjM(BaseEventData A_1)
		{
			bool flag = A_1 is PointerEventData;
			return this.laMzKiHKVOkCPIOiQozqVQCPlkjM(flag, flag ? (A_1 as PointerEventData).pointerPress : null);
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000A4160 File Offset: 0x000A2360
		private bool laMzKiHKVOkCPIOiQozqVQCPlkjM(bool A_1, GameObject A_2)
		{
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI())
			{
				return false;
			}
			if (this.izarFWTvJGEwmJMjWUHnnhQLXhBF())
			{
				return false;
			}
			bool flag = false;
			if (A_1)
			{
				flag |= (this.BBvDIMAOAiufojeDYfLqIKXgaFHyB && !this.qafvYGRXmqwZgtgTNXYADIPlzJpE && this.lLOwqVNMwzbEhScCtpPhjIxrQYoQ(A_2)) || (!this.BBvDIMAOAiufojeDYfLqIKXgaFHyB && this.qafvYGRXmqwZgtgTNXYADIPlzJpE && this.lLOwqVNMwzbEhScCtpPhjIxrQYoQ(A_2)) || (!this.BBvDIMAOAiufojeDYfLqIKXgaFHyB && this.qafvYGRXmqwZgtgTNXYADIPlzJpE && A_2 == null);
			}
			else
			{
				flag |= this.qafvYGRXmqwZgtgTNXYADIPlzJpE;
			}
			return flag;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x0002CE0D File Offset: 0x0002B00D
		private TouchInteractable.InteractionState CDcIyCmYjIiocrrFiGPyCohcMOXk(BaseEventData A_1)
		{
			if (this.izarFWTvJGEwmJMjWUHnnhQLXhBF())
			{
				return TouchInteractable.InteractionState.Pressed;
			}
			if (this.laMzKiHKVOkCPIOiQozqVQCPlkjM(A_1))
			{
				return TouchInteractable.InteractionState.Highlighted;
			}
			return TouchInteractable.InteractionState.Normal;
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x0002CE25 File Offset: 0x0002B025
		private bool aOcaifcZxMWHnaOaolVFFPQdHRqeA(TouchInteractable.InteractionState A_1)
		{
			if (this._interactionState == A_1)
			{
				return false;
			}
			this._interactionState = A_1;
			this.xlZYKvCSXPPZRWaKrtWZMQWZcvjJ();
			return true;
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x0002CE40 File Offset: 0x0002B040
		private void xlZYKvCSXPPZRWaKrtWZMQWZcvjJ()
		{
			this.dxrTSqmjqjgzWPniroBuvOcKNFSe();
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x0002CE48 File Offset: 0x0002B048
		private void dxrTSqmjqjgzWPniroBuvOcKNFSe()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (!this._hideWhenIdle)
			{
				return;
			}
			this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(this._interactionState == TouchInteractable.InteractionState.Pressed, false);
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000A41E4 File Offset: 0x000A23E4
		private void cZbUYYVakbfykEbpRoiFvpEMsQCFb(bool A_1, bool A_2)
		{
			if (this._visible == A_1 && !A_2)
			{
				return;
			}
			this._visible = A_1;
			this._varWatch_visible = A_1;
			if (this._allowSendingEvents)
			{
				this.bbmDiEZVkkdskBgfFEBieeNbZAGyB.ExecuteOnAll(A_1);
				if (this._onVisibilityChanged != null)
				{
					this._onVisibilityChanged.Invoke(A_1);
				}
			}
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000A4234 File Offset: 0x000A2434
		private void EBlJLrPTMnFJHkWWwfVEGlvJuNll()
		{
			this._varWatch_visible = this._visible;
			this._varWatch_interactable = this.IsInteractable();
			using (new SetAndRestoreVar<bool>(this._allowSendingEvents, false, new Action<bool>(this.aOATLjcuReODiBFwcHpSrShTReaP)))
			{
				this.cZbUYYVakbfykEbpRoiFvpEMsQCFb(this._visible, true);
				this.dxrTSqmjqjgzWPniroBuvOcKNFSe();
			}
			this.GTadFoeLGybBIWbDzmFlpxEgJBXP();
			if (this._allowSendingEvents)
			{
				this.bbmDiEZVkkdskBgfFEBieeNbZAGyB.ExecuteOnAll(this._visible);
				if (this._onVisibilityChanged != null)
				{
					this._onVisibilityChanged.Invoke(this._visible);
				}
			}
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000A42E0 File Offset: 0x000A24E0
		private void YSoCuiFuqXOHflgUiNlEbvVkJzFG()
		{
			if (this._varWatch_visible != this._visible)
			{
				this._varWatch_visible = this._visible;
				if (this._allowSendingEvents && this._onVisibilityChanged != null)
				{
					this.bbmDiEZVkkdskBgfFEBieeNbZAGyB.ExecuteOnAll(this._visible);
					this._onVisibilityChanged.Invoke(this._visible);
				}
			}
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x0002CE6B File Offset: 0x0002B06B
		private void pIKeBTRWAlqXZehfjdzxHdvPSPgA()
		{
			this.YSoCuiFuqXOHflgUiNlEbvVkJzFG();
			this.dxrTSqmjqjgzWPniroBuvOcKNFSe();
			if (!Application.isPlaying)
			{
				this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(true);
				return;
			}
			this.TVZAHFKQyBubTXzHJvwnFbMYQlrE(false);
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x0002CE8F File Offset: 0x0002B08F
		private void GTadFoeLGybBIWbDzmFlpxEgJBXP()
		{
			this.bbmDiEZVkkdskBgfFEBieeNbZAGyB.GetHandlers(base.transform);
			this.iqHgEOlrGLiIfWJKqKTKZvfyjSsn.GetHandlers(base.transform);
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x0002CEB3 File Offset: 0x0002B0B3
		internal virtual void OnPointerDown(PointerEventData eventData)
		{
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.PointerDown))
			{
				return;
			}
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = true;
			this.VmrZeetyJfLoqSfZtCECVTqtWwGQ(eventData);
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x0002CED8 File Offset: 0x0002B0D8
		internal virtual void OnPointerUp(PointerEventData eventData)
		{
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.PointerUp))
			{
				return;
			}
			this.BBvDIMAOAiufojeDYfLqIKXgaFHyB = false;
			this.VmrZeetyJfLoqSfZtCECVTqtWwGQ(eventData);
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x0002CEFD File Offset: 0x0002B0FD
		internal virtual void OnPointerEnter(PointerEventData eventData)
		{
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.PointerEnter))
			{
				return;
			}
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = true;
			this.VmrZeetyJfLoqSfZtCECVTqtWwGQ(eventData);
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x0002CF22 File Offset: 0x0002B122
		internal virtual void OnPointerExit(PointerEventData eventData)
		{
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.PointerExit))
			{
				return;
			}
			this.qafvYGRXmqwZgtgTNXYADIPlzJpE = false;
			this.VmrZeetyJfLoqSfZtCECVTqtWwGQ(eventData);
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x0002CF47 File Offset: 0x0002B147
		internal virtual void OnBeginDrag(PointerEventData eventData)
		{
			TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.BeginDrag);
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x0002CF5D File Offset: 0x0002B15D
		internal virtual void OnDrag(PointerEventData eventData)
		{
			TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.Drag);
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0002CF72 File Offset: 0x0002B172
		internal virtual void OnEndDrag(PointerEventData eventData)
		{
			TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(eventData.pointerId, this._allowedMouseButtons, EventTriggerType.EndDrag);
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x0002CF88 File Offset: 0x0002B188
		void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
		{
			this.OnPointerDown(eventData);
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x0002CF91 File Offset: 0x0002B191
		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
			this.OnPointerUp(eventData);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x0002CF9A File Offset: 0x0002B19A
		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
			this.OnPointerEnter(eventData);
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x0002CFA3 File Offset: 0x0002B1A3
		void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
		{
			this.OnPointerExit(eventData);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x0002CFAC File Offset: 0x0002B1AC
		void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
		{
			this.OnBeginDrag(eventData);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0002CFB5 File Offset: 0x0002B1B5
		void IDragHandler.OnDrag(PointerEventData eventData)
		{
			this.OnDrag(eventData);
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0002CFBE File Offset: 0x0002B1BE
		void IEndDragHandler.OnEndDrag(PointerEventData eventData)
		{
			this.OnEndDrag(eventData);
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x000A433C File Offset: 0x000A253C
		internal static bool hLWxlndKHDyTvyZmwBGHsCAVMvIQ(int A_0)
		{
			if (A_0 == -2147483648)
			{
				return false;
			}
			if (!TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_0))
			{
				if (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_0) && Input.mousePresent)
				{
					int num = TouchInteractable.GokvLcwzJCntpPoOUDYAHIrffCtXA(A_0);
					if (num >= 0)
					{
						return Input.GetMouseButton(num);
					}
				}
				return false;
			}
			int num2 = TouchInteractable.HecRCqFghHudooBMvyWadbSSgwMe(A_0);
			if (num2 < 0)
			{
				return false;
			}
			Touch touch = Input.GetTouch(num2);
			return touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x000A43AC File Offset: 0x000A25AC
		internal static Vector3 YSeCPzwFZCIeiPLMtdsYKAtoRUpd(int A_0)
		{
			if (TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_0))
			{
				int num = TouchInteractable.HecRCqFghHudooBMvyWadbSSgwMe(A_0);
				if (num >= 0 && Input.touchCount > num)
				{
					return Input.touches[num].position;
				}
			}
			else if (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_0) && Input.mousePresent)
			{
				return Input.mousePosition;
			}
			return Vector3.zero;
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x0002CFC7 File Offset: 0x0002B1C7
		internal static bool cxIPQGlJyWakwKcWHTVODrJGlude(int A_0)
		{
			return A_0 >= 0;
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
		internal static bool nmrdyYCKGWqsrFKcsJaeCEYtkcREb(int A_0)
		{
			return A_0 == -1 || A_0 == -3 || A_0 == -2;
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000A4404 File Offset: 0x000A2604
		private static int HecRCqFghHudooBMvyWadbSSgwMe(int A_0)
		{
			if (!TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_0))
			{
				return -1;
			}
			int touchCount = Input.touchCount;
			for (int i = 0; i < touchCount; i++)
			{
				if (Input.GetTouch(i).fingerId == A_0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x0002CFE2 File Offset: 0x0002B1E2
		internal static bool RuEBwjkqGBMqihIyaAVCsdZpxfzp(TouchInteractable.MouseButtonFlags A_0, int A_1)
		{
			if (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_1))
			{
				if (!Cursor.visible)
				{
					return false;
				}
				if (!Input.mousePresent)
				{
					return false;
				}
			}
			return TouchInteractable.cxIPQGlJyWakwKcWHTVODrJGlude(A_1) || TouchInteractable.foFTeptCdBFvVAuvhPxqaFCyiYguA(A_0, A_1);
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x0002D014 File Offset: 0x0002B214
		private static bool foFTeptCdBFvVAuvhPxqaFCyiYguA(TouchInteractable.MouseButtonFlags A_0, int A_1)
		{
			switch (A_1)
			{
			case -3:
				return (A_0 & TouchInteractable.MouseButtonFlags.MiddleButton) > TouchInteractable.MouseButtonFlags.None;
			case -2:
				return (A_0 & TouchInteractable.MouseButtonFlags.RightButton) > TouchInteractable.MouseButtonFlags.None;
			case -1:
				return (A_0 & TouchInteractable.MouseButtonFlags.LeftButton) > TouchInteractable.MouseButtonFlags.None;
			default:
				return false;
			}
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x0002D043 File Offset: 0x0002B243
		private static int GokvLcwzJCntpPoOUDYAHIrffCtXA(int A_0)
		{
			if (!TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_0))
			{
				return -1;
			}
			switch (A_0)
			{
			case -3:
				return 2;
			case -2:
				return 1;
			case -1:
				return 0;
			default:
				return -1;
			}
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000A4444 File Offset: 0x000A2644
		internal static bool ONiKnVPKzvUsWmlmqMjPDDRHfZlQ(TouchInteractable.MouseButtonFlags A_0, out int A_1)
		{
			for (int i = 0; i < 3; i++)
			{
				if ((A_0 & (TouchInteractable.MouseButtonFlags)(1 << i)) != TouchInteractable.MouseButtonFlags.None && Input.GetMouseButton(i))
				{
					A_1 = (i + 1) * -1;
					return true;
				}
			}
			A_1 = int.MinValue;
			return false;
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x0002D06D File Offset: 0x0002B26D
		internal static bool RuEBwjkqGBMqihIyaAVCsdZpxfzp(int A_0, TouchInteractable.MouseButtonFlags A_1, EventTriggerType A_2)
		{
			if (TouchInteractable.nmrdyYCKGWqsrFKcsJaeCEYtkcREb(A_0) && (A_2 == EventTriggerType.PointerEnter || A_2 == EventTriggerType.PointerExit) && A_1 != TouchInteractable.MouseButtonFlags.None)
			{
				A_1 |= TouchInteractable.MouseButtonFlags.LeftButton;
			}
			return TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1, A_0);
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000A4484 File Offset: 0x000A2684
		internal static bool KFsMRtiMzUiKAWiNJgNmOqwtbwRhA(TouchInteractable.MouseButtonFlags A_0)
		{
			int num;
			return TouchInteractable.ONiKnVPKzvUsWmlmqMjPDDRHfZlQ(A_0, out num);
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x0002D08D File Offset: 0x0002B28D
		internal static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs> daABAMavLEhtqfymdUSEeHWanwcg
		{
			get
			{
				if (TouchInteractable.__interactionStateTransitionHandlerDelegate == null)
				{
					TouchInteractable.__interactionStateTransitionHandlerDelegate = new inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs>(TouchInteractable.hPqdONjRPcignOywtYmJODHGYlMNA.<>9.fwUHQUcndBoAMWlwabnUvoHXanoIA);
				}
				return TouchInteractable.__interactionStateTransitionHandlerDelegate;
			}
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x0002D0CB File Offset: 0x0002B2CB
		[CompilerGenerated]
		private void aOATLjcuReODiBFwcHpSrShTReaP(bool A_1)
		{
			this._allowSendingEvents = A_1;
		}

		// Token: 0x04001907 RID: 6407
		public const int POINTER_ID_NULL = -2147483648;

		// Token: 0x04001908 RID: 6408
		public const int POINTER_ID_MOUSE_LEFT_BUTTON = -1;

		// Token: 0x04001909 RID: 6409
		public const int POINTER_ID_MOUSE_RIGHT_BUTTON = -2;

		// Token: 0x0400190A RID: 6410
		public const int POINTER_ID_MOUSE_MIDDLE_BUTTON = -3;

		// Token: 0x0400190B RID: 6411
		internal const int MAX_MOUSE_BUTTONS = 3;

		// Token: 0x0400190C RID: 6412
		[Tooltip("Toggles whether the control can be interacted with by the user.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _interactable = true;

		// Token: 0x0400190D RID: 6413
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Toggles visibility. An invisible control can still be interacted with. This property only has any effect when used with an Image Component.")]
		private bool _visible = true;

		// Token: 0x0400190E RID: 6414
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Sets visibility to False when the control is idle. When the control is no longer idle, visibility will be set to True again.")]
		private bool _hideWhenIdle;

		// Token: 0x0400190F RID: 6415
		[CustomObfuscation(rename = false)]
		[Bitmask(typeof(TouchInteractable.MouseButtonFlags))]
		[SerializeField]
		[Tooltip("The mouse buttons that are allowed to interact with this control.")]
		private TouchInteractable.MouseButtonFlags _allowedMouseButtons = TouchInteractable.MouseButtonFlags.LeftButton;

		// Token: 0x04001910 RID: 6416
		[Tooltip("The transition type(s) to be used when transitioning to various states. Multiple transition types can be used simultaneously.")]
		[Bitmask(typeof(TouchInteractable.TransitionTypeFlags))]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private TouchInteractable.TransitionTypeFlags _transitionType;

		// Token: 0x04001911 RID: 6417
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Settings using for Color Tint transitions.")]
		private ColorBlock _transitionColorTint = new ColorBlock
		{
			colorMultiplier = 1f,
			disabledColor = new Color(0.78125f, 0.78125f, 0.78125f, 0.5f),
			highlightedColor = Color.white,
			normalColor = Color.white,
			pressedColor = Color.white,
			fadeDuration = 0.1f
		};

		// Token: 0x04001912 RID: 6418
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Settings using for Sprite State transitions.")]
		private SpriteState _transitionSpriteState;

		// Token: 0x04001913 RID: 6419
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Settings using for Animation Trigger transitions.")]
		private AnimationTriggers _transitionAnimationTriggers = new AnimationTriggers();

		// Token: 0x04001914 RID: 6420
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The target Graphic component for interaction state transitions. This should normally be set to an Image component on this GameObject.")]
		private Graphic _targetGraphic;

		// Token: 0x04001915 RID: 6421
		[Tooltip("Event sent when the Interaction State changes.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchInteractable.InteractionStateTransitionEventHandler _onInteractionStateTransition = new TouchInteractable.InteractionStateTransitionEventHandler();

		// Token: 0x04001916 RID: 6422
		[Tooltip("Event sent when visibility changes.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private TouchInteractable.VisibilityChangedEventHandler _onVisibilityChanged = new TouchInteractable.VisibilityChangedEventHandler();

		// Token: 0x04001917 RID: 6423
		[Tooltip("Event sent when interaction state changes to Normal.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private UnityEvent _onInteractionStateChangedToNormal = new UnityEvent();

		// Token: 0x04001918 RID: 6424
		[Tooltip("Event sent when interaction state changes to Highlighted.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private UnityEvent _onInteractionStateChangedToHighlighted = new UnityEvent();

		// Token: 0x04001919 RID: 6425
		[Tooltip("Event sent when interaction state changes to Pressed.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private UnityEvent _onInteractionStateChangedToPressed = new UnityEvent();

		// Token: 0x0400191A RID: 6426
		[Tooltip("Event sent when interaction state changes to Disabled.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private UnityEvent _onInteractionStateChangedToDisabled = new UnityEvent();

		// Token: 0x0400191B RID: 6427
		private readonly List<CanvasGroup> _canvasGroupCache = new List<CanvasGroup>();

		// Token: 0x0400191C RID: 6428
		private bool _groupsAllowInteraction = true;

		// Token: 0x0400191D RID: 6429
		private TouchInteractable.InteractionState _interactionState;

		// Token: 0x0400191E RID: 6430
		[NonSerialized]
		private bool qafvYGRXmqwZgtgTNXYADIPlzJpE;

		// Token: 0x0400191F RID: 6431
		[NonSerialized]
		private bool BBvDIMAOAiufojeDYfLqIKXgaFHyB;

		// Token: 0x04001920 RID: 6432
		private bool _varWatch_visible;

		// Token: 0x04001921 RID: 6433
		private bool _varWatch_interactable;

		// Token: 0x04001922 RID: 6434
		private bool _allowSendingEvents = true;

		// Token: 0x04001923 RID: 6435
		private static TouchInteractable.InteractionStateTransitionArgs _transitionArgs = new TouchInteractable.InteractionStateTransitionArgs();

		// Token: 0x04001924 RID: 6436
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<IVisibilityChangedHandler, bool> __hierarchyVisibilityChangedHandlers;

		// Token: 0x04001925 RID: 6437
		private inaObZCgfBvMcyvKsthgRNfAcFCR.HierarchyEventHelper<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs> __hierarchyInteractionStateTransitionHandlers;

		// Token: 0x04001926 RID: 6438
		private static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs> __interactionStateTransitionHandlerDelegate;

		// Token: 0x020003FA RID: 1018
		public enum InteractionState
		{
			// Token: 0x04001928 RID: 6440
			Normal,
			// Token: 0x04001929 RID: 6441
			Highlighted,
			// Token: 0x0400192A RID: 6442
			Pressed,
			// Token: 0x0400192B RID: 6443
			Disabled
		}

		// Token: 0x020003FB RID: 1019
		[Flags]
		public enum TransitionTypeFlags
		{
			// Token: 0x0400192D RID: 6445
			None = 0,
			// Token: 0x0400192E RID: 6446
			ColorTint = 1,
			// Token: 0x0400192F RID: 6447
			SpriteSwap = 2,
			// Token: 0x04001930 RID: 6448
			Animation = 4
		}

		// Token: 0x020003FC RID: 1020
		[Flags]
		public enum MouseButtonFlags
		{
			// Token: 0x04001932 RID: 6450
			None = 0,
			// Token: 0x04001933 RID: 6451
			LeftButton = 1,
			// Token: 0x04001934 RID: 6452
			RightButton = 2,
			// Token: 0x04001935 RID: 6453
			MiddleButton = 4,
			// Token: 0x04001936 RID: 6454
			AnyButton = -1
		}

		// Token: 0x020003FD RID: 1021
		[Serializable]
		public class InteractionStateTransitionEventHandler : UnityEvent<TouchInteractable.InteractionStateTransitionArgs>
		{
		}

		// Token: 0x020003FE RID: 1022
		[Serializable]
		public class VisibilityChangedEventHandler : UnityEvent<bool>
		{
		}

		// Token: 0x020003FF RID: 1023
		public class InteractionStateTransitionArgs
		{
			// Token: 0x17000915 RID: 2325
			// (get) Token: 0x0600289F RID: 10399 RVA: 0x0002D0DC File Offset: 0x0002B2DC
			public TouchInteractable sender
			{
				get
				{
					return this.bsbDWzGwBPxOHTDgqAEjpOcsXVUSA;
				}
			}

			// Token: 0x17000916 RID: 2326
			// (get) Token: 0x060028A0 RID: 10400 RVA: 0x0002D0E4 File Offset: 0x0002B2E4
			public TouchInteractable.InteractionState state
			{
				get
				{
					return this.LPnVArMOVfJktoMZDMkDJTKUmGWH;
				}
			}

			// Token: 0x17000917 RID: 2327
			// (get) Token: 0x060028A1 RID: 10401 RVA: 0x0002D0EC File Offset: 0x0002B2EC
			public float duration
			{
				get
				{
					return this.etpwvIQhvwHzdTVeInTrQmwDqxtM;
				}
			}

			// Token: 0x060028A2 RID: 10402 RVA: 0x0001212C File Offset: 0x0001032C
			internal InteractionStateTransitionArgs()
			{
			}

			// Token: 0x060028A3 RID: 10403 RVA: 0x0002D0F4 File Offset: 0x0002B2F4
			internal void NZcHunOZCJickppIGyDyvVCUUohB(TouchInteractable A_1, TouchInteractable.InteractionState A_2, float A_3)
			{
				this.bsbDWzGwBPxOHTDgqAEjpOcsXVUSA = A_1;
				this.LPnVArMOVfJktoMZDMkDJTKUmGWH = A_2;
				this.etpwvIQhvwHzdTVeInTrQmwDqxtM = A_3;
			}

			// Token: 0x04001937 RID: 6455
			private TouchInteractable bsbDWzGwBPxOHTDgqAEjpOcsXVUSA;

			// Token: 0x04001938 RID: 6456
			private TouchInteractable.InteractionState LPnVArMOVfJktoMZDMkDJTKUmGWH;

			// Token: 0x04001939 RID: 6457
			private float etpwvIQhvwHzdTVeInTrQmwDqxtM;
		}

		// Token: 0x02000400 RID: 1024
		public interface IInteractionStateTransitionHandler
		{
			// Token: 0x060028A4 RID: 10404
			void OnInteractionStateTransition(TouchInteractable.InteractionStateTransitionArgs data);
		}

		// Token: 0x02000401 RID: 1025
		[CompilerGenerated]
		[Serializable]
		private sealed class hPqdONjRPcignOywtYmJODHGYlMNA
		{
			// Token: 0x060028A7 RID: 10407 RVA: 0x0002D117 File Offset: 0x0002B317
			internal void fwUHQUcndBoAMWlwabnUvoHXanoIA(TouchInteractable.IInteractionStateTransitionHandler A_1, TouchInteractable.InteractionStateTransitionArgs A_2)
			{
				A_1.OnInteractionStateTransition(A_2);
			}

			// Token: 0x0400193A RID: 6458
			public static readonly TouchInteractable.hPqdONjRPcignOywtYmJODHGYlMNA <>9 = new TouchInteractable.hPqdONjRPcignOywtYmJODHGYlMNA();

			// Token: 0x0400193B RID: 6459
			public static inaObZCgfBvMcyvKsthgRNfAcFCR.EventFunction<TouchInteractable.IInteractionStateTransitionHandler, TouchInteractable.InteractionStateTransitionArgs> <>9__152_0;
		}
	}
}

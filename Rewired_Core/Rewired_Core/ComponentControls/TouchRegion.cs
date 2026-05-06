using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Rewired.ComponentControls
{
	// Token: 0x0200041C RID: 1052
	[DisallowMultipleComponent]
	[AddComponentMenu("Rewired/Touch Region")]
	[Serializable]
	public sealed class TouchRegion : TouchInteractable
	{
		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x0002E360 File Offset: 0x0002C560
		// (set) Token: 0x060029B9 RID: 10681 RVA: 0x000A6F60 File Offset: 0x000A5160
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

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x060029BA RID: 10682 RVA: 0x0002E368 File Offset: 0x0002C568
		// (remove) Token: 0x060029BB RID: 10683 RVA: 0x0002E376 File Offset: 0x0002C576
		public event UnityAction<PointerEventData> PointerDownEvent
		{
			add
			{
				this._onPointerDown.AddListener(value);
			}
			remove
			{
				this._onPointerDown.RemoveListener(value);
			}
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x060029BC RID: 10684 RVA: 0x0002E384 File Offset: 0x0002C584
		// (remove) Token: 0x060029BD RID: 10685 RVA: 0x0002E392 File Offset: 0x0002C592
		public event UnityAction<PointerEventData> PointerUpEvent
		{
			add
			{
				this._onPointerUp.AddListener(value);
			}
			remove
			{
				this._onPointerUp.RemoveListener(value);
			}
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x060029BE RID: 10686 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		// (remove) Token: 0x060029BF RID: 10687 RVA: 0x0002E3AE File Offset: 0x0002C5AE
		public event UnityAction<PointerEventData> PointerEnterEvent
		{
			add
			{
				this._onPointerEnter.AddListener(value);
			}
			remove
			{
				this._onPointerEnter.RemoveListener(value);
			}
		}

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060029C0 RID: 10688 RVA: 0x0002E3BC File Offset: 0x0002C5BC
		// (remove) Token: 0x060029C1 RID: 10689 RVA: 0x0002E3CA File Offset: 0x0002C5CA
		public event UnityAction<PointerEventData> PointerExitEvent
		{
			add
			{
				this._onPointerExit.AddListener(value);
			}
			remove
			{
				this._onPointerExit.RemoveListener(value);
			}
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060029C2 RID: 10690 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
		// (remove) Token: 0x060029C3 RID: 10691 RVA: 0x0002E3E6 File Offset: 0x0002C5E6
		public event UnityAction<PointerEventData> BeginDragEvent
		{
			add
			{
				this._onBeginDrag.AddListener(value);
			}
			remove
			{
				this._onBeginDrag.RemoveListener(value);
			}
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060029C4 RID: 10692 RVA: 0x0002E3F4 File Offset: 0x0002C5F4
		// (remove) Token: 0x060029C5 RID: 10693 RVA: 0x0002E402 File Offset: 0x0002C602
		public event UnityAction<PointerEventData> DragEvent
		{
			add
			{
				this._onDrag.AddListener(value);
			}
			remove
			{
				this._onDrag.RemoveListener(value);
			}
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060029C6 RID: 10694 RVA: 0x0002E410 File Offset: 0x0002C610
		// (remove) Token: 0x060029C7 RID: 10695 RVA: 0x0002E41E File Offset: 0x0002C61E
		public event UnityAction<PointerEventData> EndDragEvent
		{
			add
			{
				this._onEndDrag.AddListener(value);
			}
			remove
			{
				this._onEndDrag.RemoveListener(value);
			}
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000A6F88 File Offset: 0x000A5188
		[CustomObfuscation(rename = false)]
		private TouchRegion()
		{
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0002E42C File Offset: 0x0002C62C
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

		// Token: 0x060029CA RID: 10698 RVA: 0x00011D31 File Offset: 0x0000FF31
		public override void ClearValue()
		{
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal override void iWpgjtHAjzPWaqRcNdtziJcgtGEPA()
		{
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000A6FF0 File Offset: 0x000A51F0
		internal override void oPvOuLscCMSFKXeryZOZpQgrWXas(PointerEventData A_1)
		{
			base.OnPointerDown(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerDown))
			{
				return;
			}
			if (this._onPointerDown != null)
			{
				this._onPointerDown.Invoke(A_1);
			}
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000A7048 File Offset: 0x000A5248
		internal override void HMxoPQOVTNLMIXIDuYscGjpevZmp(PointerEventData A_1)
		{
			base.OnPointerUp(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerUp))
			{
				return;
			}
			if (this._onPointerUp != null)
			{
				this._onPointerUp.Invoke(A_1);
			}
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000A70A0 File Offset: 0x000A52A0
		internal override void yccrWvNOZsEZhvnmUoHRAdiYWVtE(PointerEventData A_1)
		{
			base.OnPointerEnter(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerEnter))
			{
				return;
			}
			if (this._onPointerEnter != null)
			{
				this._onPointerEnter.Invoke(A_1);
			}
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000A70F8 File Offset: 0x000A52F8
		internal override void ZqGdrlsnRUQURhknGrjcdjvhfxJT(PointerEventData A_1)
		{
			base.OnPointerExit(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.PointerExit))
			{
				return;
			}
			if (this._onPointerExit != null)
			{
				this._onPointerExit.Invoke(A_1);
			}
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000A7150 File Offset: 0x000A5350
		internal override void ROkgLYHKLylShjdayGaTcaHktJbS(PointerEventData A_1)
		{
			base.OnBeginDrag(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.BeginDrag))
			{
				return;
			}
			if (this._onBeginDrag != null)
			{
				this._onBeginDrag.Invoke(A_1);
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000A71A8 File Offset: 0x000A53A8
		internal override void OIVzOMEqKfLkndybfbOaETwDLclU(PointerEventData A_1)
		{
			base.OnDrag(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.Drag))
			{
				return;
			}
			if (this._onDrag != null)
			{
				this._onDrag.Invoke(A_1);
			}
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000A7200 File Offset: 0x000A5400
		internal override void GtjidFxOoksophquabNnNwCzpHWh(PointerEventData A_1)
		{
			base.OnEndDrag(A_1);
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return;
			}
			if (!base.PtSREMhhJXEmbrypczTShWxHWdzI() || !base.IsInteractable())
			{
				return;
			}
			if (!TouchInteractable.RuEBwjkqGBMqihIyaAVCsdZpxfzp(A_1.pointerId, base.allowedMouseButtons, EventTriggerType.EndDrag))
			{
				return;
			}
			if (this._onEndDrag != null)
			{
				this._onEndDrag.Invoke(A_1);
			}
		}

		// Token: 0x040019E1 RID: 6625
		[SerializeField]
		[Tooltip("If enabled, the Touch Region will be hidden when gameplay starts.")]
		[CustomObfuscation(rename = false)]
		private bool _hideAtRuntime = true;

		// Token: 0x040019E2 RID: 6626
		private TouchRegion.nVrasyjJRdbQQOEMzGqTFyNdhsZV _onPointerDown = new TouchRegion.nVrasyjJRdbQQOEMzGqTFyNdhsZV();

		// Token: 0x040019E3 RID: 6627
		private TouchRegion.qegkJQOVQJxpdeIIhrLtMGOCqzxm _onPointerUp = new TouchRegion.qegkJQOVQJxpdeIIhrLtMGOCqzxm();

		// Token: 0x040019E4 RID: 6628
		private TouchRegion.ZXljHVZekkFYoDiiWGLIWDkqnpFSA _onPointerEnter = new TouchRegion.ZXljHVZekkFYoDiiWGLIWDkqnpFSA();

		// Token: 0x040019E5 RID: 6629
		private TouchRegion.vARGXuugdRgPqpwdRGGLCuYgvpmhA _onPointerExit = new TouchRegion.vARGXuugdRgPqpwdRGGLCuYgvpmhA();

		// Token: 0x040019E6 RID: 6630
		private TouchRegion.saTdmaeDZCjwcgLVDjBwYufgfZCHB _onBeginDrag = new TouchRegion.saTdmaeDZCjwcgLVDjBwYufgfZCHB();

		// Token: 0x040019E7 RID: 6631
		private TouchRegion.MsLmHqvWYcRhywpAMWCZKcZdWYfs _onDrag = new TouchRegion.MsLmHqvWYcRhywpAMWCZKcZdWYfs();

		// Token: 0x040019E8 RID: 6632
		private TouchRegion.VcjlULNbUmmOjIdDSGKMwSaLpjvg _onEndDrag = new TouchRegion.VcjlULNbUmmOjIdDSGKMwSaLpjvg();

		// Token: 0x0200041D RID: 1053
		[Serializable]
		private class nVrasyjJRdbQQOEMzGqTFyNdhsZV : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x0200041E RID: 1054
		[Serializable]
		private class qegkJQOVQJxpdeIIhrLtMGOCqzxm : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x0200041F RID: 1055
		[Serializable]
		private class ZXljHVZekkFYoDiiWGLIWDkqnpFSA : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x02000420 RID: 1056
		[Serializable]
		private class vARGXuugdRgPqpwdRGGLCuYgvpmhA : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x02000421 RID: 1057
		[Serializable]
		private class saTdmaeDZCjwcgLVDjBwYufgfZCHB : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x02000422 RID: 1058
		[Serializable]
		private class MsLmHqvWYcRhywpAMWCZKcZdWYfs : UnityEvent<PointerEventData>
		{
		}

		// Token: 0x02000423 RID: 1059
		[Serializable]
		private class VcjlULNbUmmOjIdDSGKMwSaLpjvg : UnityEvent<PointerEventData>
		{
		}
	}
}

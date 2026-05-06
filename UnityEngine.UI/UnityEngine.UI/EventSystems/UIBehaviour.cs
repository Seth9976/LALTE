using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000073 RID: 115
	public abstract class UIBehaviour : MonoBehaviour
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x0001BA43 File Offset: 0x00019C43
		protected virtual void Awake()
		{
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001BA45 File Offset: 0x00019C45
		protected virtual void OnEnable()
		{
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001BA47 File Offset: 0x00019C47
		protected virtual void Start()
		{
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001BA49 File Offset: 0x00019C49
		protected virtual void OnDisable()
		{
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001BA4B File Offset: 0x00019C4B
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001BA4D File Offset: 0x00019C4D
		public virtual bool IsActive()
		{
			return base.isActiveAndEnabled;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001BA55 File Offset: 0x00019C55
		protected virtual void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001BA57 File Offset: 0x00019C57
		protected virtual void OnBeforeTransformParentChanged()
		{
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001BA59 File Offset: 0x00019C59
		protected virtual void OnTransformParentChanged()
		{
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001BA5B File Offset: 0x00019C5B
		protected virtual void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001BA5D File Offset: 0x00019C5D
		protected virtual void OnCanvasGroupChanged()
		{
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001BA5F File Offset: 0x00019C5F
		protected virtual void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001BA61 File Offset: 0x00019C61
		public bool IsDestroyed()
		{
			return this == null;
		}
	}
}

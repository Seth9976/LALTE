using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E7 RID: 743
	public abstract class UxmlTraits
	{
		// Token: 0x060018B0 RID: 6320 RVA: 0x0006551D File Offset: 0x0006371D
		protected UxmlTraits()
		{
			this.canHaveAnyAttribute = true;
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0006552F File Offset: 0x0006372F
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x00065537 File Offset: 0x00063737
		public bool canHaveAnyAttribute { get; protected set; }

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x00065540 File Offset: 0x00063740
		public virtual IEnumerable<UxmlAttributeDescription> uxmlAttributesDescription
		{
			get
			{
				foreach (UxmlAttributeDescription attributeDescription in this.GetAllAttributeDescriptionForType(base.GetType()))
				{
					yield return attributeDescription;
					attributeDescription = null;
				}
				IEnumerator<UxmlAttributeDescription> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00065560 File Offset: 0x00063760
		public virtual IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00002166 File Offset: 0x00000366
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
		{
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0006557F File Offset: 0x0006377F
		private IEnumerable<UxmlAttributeDescription> GetAllAttributeDescriptionForType(Type t)
		{
			Type baseType = t.BaseType;
			bool flag = baseType != null;
			if (flag)
			{
				foreach (UxmlAttributeDescription ident in this.GetAllAttributeDescriptionForType(baseType))
				{
					yield return ident;
					ident = null;
				}
				IEnumerator<UxmlAttributeDescription> enumerator = null;
			}
			foreach (FieldInfo fieldInfo in Enumerable.Where<FieldInfo>(t.GetFields(54), (FieldInfo f) => typeof(UxmlAttributeDescription).IsAssignableFrom(f.FieldType)))
			{
				yield return (UxmlAttributeDescription)fieldInfo.GetValue(this);
				fieldInfo = null;
			}
			IEnumerator<FieldInfo> enumerator2 = null;
			yield break;
			yield break;
		}
	}
}

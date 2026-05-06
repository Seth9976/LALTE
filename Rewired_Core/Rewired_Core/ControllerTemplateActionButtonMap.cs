using System;
using System.Collections.Generic;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000076 RID: 118
	public sealed class ControllerTemplateActionButtonMap : ControllerTemplateActionElementMap
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x000158B8 File Offset: 0x00013AB8
		internal ControllerTemplateActionButtonMap(SerializedObject A_1)
			: base(ControllerTemplateElementType.Button)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("serializedObject");
			}
			this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000158D6 File Offset: 0x00013AD6
		internal ControllerTemplateActionButtonMap(int A_1, ActionElementMap A_2)
			: base(ControllerTemplateElementType.Button, A_1, A_2)
		{
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = A_2.axisContribution;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000158ED File Offset: 0x00013AED
		internal ControllerTemplateActionButtonMap(int A_1, int A_2, Pole A_3, bool A_4)
			: base(ControllerTemplateElementType.Button, A_1, A_2, A_4)
		{
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = A_3;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00015901 File Offset: 0x00013B01
		public Pole axisContribution
		{
			get
			{
				return this.xuKuVEvEGghCgAAqEAvDbnwloItfb;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00015909 File Offset: 0x00013B09
		internal override void OJELLTcbTjFhSTQFZfrZDCWoifPjb(SerializedObject A_1)
		{
			base.OJELLTcbTjFhSTQFZfrZDCWoifPjb(A_1);
			A_1.Add<Pole>("axisContribution", this.xuKuVEvEGghCgAAqEAvDbnwloItfb, SerializedObject.FieldOptions.None);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00015924 File Offset: 0x00013B24
		internal override void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			base.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
			A_1.TryGetDeserializedValueByRef<Pole>("axisContribution", ref this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001593F File Offset: 0x00013B3F
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = Pole.Positive;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00044818 File Offset: 0x00042A18
		internal override int xLjiYgwbwGceqzBlVgjofAGmdkcl(IControllerTemplateElementSource A_1, List<ActionElementMap> A_2, bool A_3)
		{
			IControllerTemplateButtonSource controllerTemplateButtonSource = A_1 as IControllerTemplateButtonSource;
			if (controllerTemplateButtonSource == null)
			{
				return 0;
			}
			int num = 0;
			ActionElementMap actionElementMap = this.iorjuAOhaBIuPrJoeeaAJhrdGMdBb(controllerTemplateButtonSource.target, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
			if (actionElementMap != null)
			{
				A_2.Add(actionElementMap);
				num++;
			}
			return num;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00044858 File Offset: 0x00042A58
		private ActionElementMap iorjuAOhaBIuPrJoeeaAJhrdGMdBb(IControllerElementTarget A_1, Pole A_2)
		{
			if (A_1 == null || A_1.element == null)
			{
				return null;
			}
			ControllerElementType elementType = A_1.elementType;
			AxisRange axisRange = A_1.axisRange;
			ActionElementMap actionElementMap = new ActionElementMap();
			actionElementMap._elementIdentifierId = A_1.elementIdentifierId;
			actionElementMap._elementType = elementType;
			actionElementMap._axisRange = axisRange;
			if ((elementType != ControllerElementType.Axis || axisRange != AxisRange.Full) && (elementType == ControllerElementType.Axis || elementType == ControllerElementType.Button))
			{
				actionElementMap._axisContribution = A_2;
			}
			return actionElementMap;
		}

		// Token: 0x0400036F RID: 879
		private Pole xuKuVEvEGghCgAAqEAvDbnwloItfb;
	}
}

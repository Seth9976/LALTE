using System;
using System.Collections.Generic;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000077 RID: 119
	public sealed class ControllerTemplateActionAxisMap : ControllerTemplateActionElementMap
	{
		// Token: 0x0600053A RID: 1338 RVA: 0x00015948 File Offset: 0x00013B48
		internal ControllerTemplateActionAxisMap(SerializedObject A_1)
			: base(ControllerTemplateElementType.Axis)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("serializedObject");
			}
			this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00015966 File Offset: 0x00013B66
		internal ControllerTemplateActionAxisMap(int A_1, AxisRange A_2, ActionElementMap A_3)
			: base(ControllerTemplateElementType.Axis, A_1, A_3)
		{
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_2;
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = A_3.axisContribution;
			this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv = A_3._invert;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00015990 File Offset: 0x00013B90
		internal ControllerTemplateActionAxisMap(int A_1, int A_2, AxisRange A_3, Pole A_4, bool A_5, bool A_6)
			: base(ControllerTemplateElementType.Axis, A_1, A_2, A_6)
		{
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_3;
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = A_4;
			this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv = A_5;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000159B4 File Offset: 0x00013BB4
		public AxisRange axisRange
		{
			get
			{
				return this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x000159BC File Offset: 0x00013BBC
		public Pole axisContribution
		{
			get
			{
				return this.xuKuVEvEGghCgAAqEAvDbnwloItfb;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x000159C4 File Offset: 0x00013BC4
		public bool invert
		{
			get
			{
				return this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv;
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000159CC File Offset: 0x00013BCC
		internal override void OJELLTcbTjFhSTQFZfrZDCWoifPjb(SerializedObject A_1)
		{
			base.OJELLTcbTjFhSTQFZfrZDCWoifPjb(A_1);
			A_1.Add<Pole>("axisContribution", this.xuKuVEvEGghCgAAqEAvDbnwloItfb, SerializedObject.FieldOptions.None);
			A_1.Add<AxisRange>("axisRange", this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA, SerializedObject.FieldOptions.None);
			A_1.Add<bool>("invert", this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv, SerializedObject.FieldOptions.None);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00015A0B File Offset: 0x00013C0B
		internal override void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			base.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_1);
			A_1.TryGetDeserializedValueByRef<Pole>("axisContribution", ref this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
			A_1.TryGetDeserializedValueByRef<AxisRange>("axisRange", ref this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA);
			A_1.TryGetDeserializedValueByRef<bool>("invert", ref this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00015A4A File Offset: 0x00013C4A
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = AxisRange.Full;
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = Pole.Positive;
			this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv = false;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000448B8 File Offset: 0x00042AB8
		internal override int xLjiYgwbwGceqzBlVgjofAGmdkcl(IControllerTemplateElementSource A_1, List<ActionElementMap> A_2, bool A_3)
		{
			IControllerTemplateAxisSource controllerTemplateAxisSource = A_1 as IControllerTemplateAxisSource;
			if (controllerTemplateAxisSource == null)
			{
				return 0;
			}
			int num = 0;
			if (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Full)
			{
				if (controllerTemplateAxisSource.splitAxis)
				{
					ActionElementMap actionElementMap = this.QyRvxVwCUXUgiXWgxDLiLNsemrqT(controllerTemplateAxisSource.positiveTarget, this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv ? AxisRange.Negative : AxisRange.Positive, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
					if (actionElementMap != null)
					{
						A_2.Add(actionElementMap);
						num++;
					}
					actionElementMap = this.QyRvxVwCUXUgiXWgxDLiLNsemrqT(controllerTemplateAxisSource.negativeTarget, this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv ? AxisRange.Positive : AxisRange.Negative, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
					if (actionElementMap != null)
					{
						A_2.Add(actionElementMap);
						num++;
					}
				}
				else
				{
					ActionElementMap actionElementMap = this.QyRvxVwCUXUgiXWgxDLiLNsemrqT(controllerTemplateAxisSource.fullTarget, AxisRange.Full, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
					if (actionElementMap != null)
					{
						A_2.Add(actionElementMap);
						num++;
					}
				}
			}
			else if (controllerTemplateAxisSource.splitAxis)
			{
				if (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Positive)
				{
					ActionElementMap actionElementMap = this.bHdbvQGJEMGyluPhJMuDIKINrNlR(controllerTemplateAxisSource.positiveTarget, Pole.Positive, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
					if (actionElementMap != null)
					{
						A_2.Add(actionElementMap);
						num++;
					}
				}
				else
				{
					ActionElementMap actionElementMap = this.bHdbvQGJEMGyluPhJMuDIKINrNlR(controllerTemplateAxisSource.negativeTarget, Pole.Negative, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
					if (actionElementMap != null)
					{
						A_2.Add(actionElementMap);
						num++;
					}
				}
			}
			else
			{
				ActionElementMap actionElementMap = this.bHdbvQGJEMGyluPhJMuDIKINrNlR(controllerTemplateAxisSource.fullTarget, (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Negative) ? Pole.Negative : Pole.Positive, this.xuKuVEvEGghCgAAqEAvDbnwloItfb);
				if (actionElementMap != null)
				{
					A_2.Add(actionElementMap);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000449FC File Offset: 0x00042BFC
		private ActionElementMap QyRvxVwCUXUgiXWgxDLiLNsemrqT(IControllerElementTarget A_1, AxisRange A_2, Pole A_3)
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
			if (axisRange == AxisRange.Full)
			{
				if (elementType == ControllerElementType.Axis)
				{
					actionElementMap._invert = this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv;
				}
				else if (elementType == ControllerElementType.Button)
				{
					actionElementMap._axisContribution = A_3;
				}
			}
			else if (elementType == ControllerElementType.Axis || elementType == ControllerElementType.Button)
			{
				Pole pole = ((A_2 == AxisRange.Negative) ? Pole.Negative : Pole.Positive);
				actionElementMap._axisContribution = pole;
			}
			return actionElementMap;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00044A80 File Offset: 0x00042C80
		private ActionElementMap bHdbvQGJEMGyluPhJMuDIKINrNlR(IControllerElementTarget A_1, Pole A_2, Pole A_3)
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
			if (elementType == ControllerElementType.Axis && axisRange == AxisRange.Full)
			{
				actionElementMap._axisRange = ((A_2 == Pole.Positive) ? AxisRange.Positive : AxisRange.Negative);
				actionElementMap._axisContribution = A_3;
			}
			else if (elementType == ControllerElementType.Axis || elementType == ControllerElementType.Button)
			{
				actionElementMap._axisContribution = A_3;
			}
			return actionElementMap;
		}

		// Token: 0x04000370 RID: 880
		private AxisRange eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;

		// Token: 0x04000371 RID: 881
		private Pole xuKuVEvEGghCgAAqEAvDbnwloItfb;

		// Token: 0x04000372 RID: 882
		private bool FnLuBwFLEIgsaUNkPFeMKCFXzRSv;
	}
}

using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000075 RID: 117
	public abstract class ControllerTemplateActionElementMap
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x00044554 File Offset: 0x00042754
		internal ControllerTemplateActionElementMap(ControllerTemplateElementType A_1)
		{
			if (!InputTools.IsMappableType(A_1))
			{
				throw new ArgumentException(A_1.ToString() + " is not a supported mappable Controller Template element type.");
			}
			this.QGMouvoHimcMgybItOPcFnXFejRhA = A_1;
			this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = ControllerTemplateActionElementMap.ySHHbOLflUjleMJXcAEtVtALVAdG++;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000157CB File Offset: 0x000139CB
		internal ControllerTemplateActionElementMap(ControllerTemplateElementType A_1, int A_2, ActionElementMap A_3)
			: this(A_1)
		{
			if (A_3 == null)
			{
				throw new ArgumentNullException("actionElementMap");
			}
			this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_3._actionId;
			this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_2;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = A_3.rxtlvrHnUnMbylxERfREDYZtKkxg;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00015801 File Offset: 0x00013A01
		internal ControllerTemplateActionElementMap(ControllerTemplateElementType A_1, int A_2, int A_3, bool A_4)
			: this(A_1)
		{
			this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_3;
			this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_2;
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = A_4;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001212C File Offset: 0x0001032C
		protected ControllerTemplateActionElementMap(ActionElementMap A_1)
		{
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00015820 File Offset: 0x00013A20
		public int id
		{
			get
			{
				return this.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00015828 File Offset: 0x00013A28
		public ControllerTemplateElementType elementType
		{
			get
			{
				return this.QGMouvoHimcMgybItOPcFnXFejRhA;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00015830 File Offset: 0x00013A30
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00015838 File Offset: 0x00013A38
		public bool enabled
		{
			get
			{
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00015841 File Offset: 0x00013A41
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00015849 File Offset: 0x00013A49
		public int actionId
		{
			get
			{
				return this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
			}
			set
			{
				this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00015852 File Offset: 0x00013A52
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001585A File Offset: 0x00013A5A
		public int elementIdentifierId
		{
			get
			{
				return this.GMCfhPDQGHVYePTmYCeGLnrvPnD;
			}
			set
			{
				this.GMCfhPDQGHVYePTmYCeGLnrvPnD = value;
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000445A8 File Offset: 0x000427A8
		internal int OrfNUrlQReRvMNxJeeqvbCwkIerw(IControllerTemplate A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("controllerTemplate");
			}
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_3)
			{
				A_2.Clear();
			}
			int num = this.ZyobYQFyGXfhtCOGZlmkBfeEmLSG(A_1, A_2, A_3);
			if (num == 0)
			{
				return 0;
			}
			int num2 = A_2.Count - num;
			for (int i = 0; i < num; i++)
			{
				int num3 = num2 + i;
				A_2[num3].rxtlvrHnUnMbylxERfREDYZtKkxg = this.rxtlvrHnUnMbylxERfREDYZtKkxg;
				A_2[num3]._actionId = this.WGaCwMFnzJIRwKFtVSKYoRxdFCic;
			}
			return num;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00044628 File Offset: 0x00042828
		internal SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			this.OJELLTcbTjFhSTQFZfrZDCWoifPjb(serializedObject);
			return serializedObject;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0004464C File Offset: 0x0004284C
		internal virtual void OJELLTcbTjFhSTQFZfrZDCWoifPjb(SerializedObject A_1)
		{
			A_1.Add<ControllerTemplateElementType>("elementType", this.QGMouvoHimcMgybItOPcFnXFejRhA, SerializedObject.FieldOptions.None);
			A_1.Add<bool>("enabled", this.rxtlvrHnUnMbylxERfREDYZtKkxg, SerializedObject.FieldOptions.None);
			A_1.Add<int>("elementIdentifierId", this.GMCfhPDQGHVYePTmYCeGLnrvPnD, SerializedObject.FieldOptions.None);
			A_1.Add<int>("actionId", this.WGaCwMFnzJIRwKFtVSKYoRxdFCic, SerializedObject.FieldOptions.None);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00015863 File Offset: 0x00013A63
		internal virtual void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this.rxtlvrHnUnMbylxERfREDYZtKkxg);
			A_1.TryGetDeserializedValueByRef<int>("elementIdentifierId", ref this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
			A_1.TryGetDeserializedValueByRef<int>("actionId", ref this.WGaCwMFnzJIRwKFtVSKYoRxdFCic);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000158A1 File Offset: 0x00013AA1
		internal virtual void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			this.GMCfhPDQGHVYePTmYCeGLnrvPnD = -1;
			this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = -1;
		}

		// Token: 0x0600052C RID: 1324
		internal abstract int xLjiYgwbwGceqzBlVgjofAGmdkcl(IControllerTemplateElementSource, List<ActionElementMap>, bool);

		// Token: 0x0600052D RID: 1325 RVA: 0x000446A4 File Offset: 0x000428A4
		private int ZyobYQFyGXfhtCOGZlmkBfeEmLSG(IControllerTemplate A_1, List<ActionElementMap> A_2, bool A_3)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException("results");
			}
			if (!A_3)
			{
				A_2.Clear();
			}
			IControllerTemplateElement element = A_1.GetElement(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
			if (element == null)
			{
				return 0;
			}
			IControllerTemplateElementSource source = element.source;
			if (source == null)
			{
				return 0;
			}
			return this.xLjiYgwbwGceqzBlVgjofAGmdkcl(source, A_2, A_3);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000446F0 File Offset: 0x000428F0
		internal static ControllerTemplateActionElementMap cAHKDQxRzrFTQhvTGuCoLfSLJeXq(SerializedObject A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			ControllerTemplateElementType controllerTemplateElementType;
			if (!A_0.TryGetDeserializedValue<ControllerTemplateElementType>("elementType", out controllerTemplateElementType))
			{
				return null;
			}
			if (controllerTemplateElementType == ControllerTemplateElementType.Axis)
			{
				return new ControllerTemplateActionAxisMap(A_0);
			}
			if (controllerTemplateElementType != ControllerTemplateElementType.Button)
			{
				throw new NotImplementedException();
			}
			return new ControllerTemplateActionButtonMap(A_0);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00044730 File Offset: 0x00042930
		internal static ControllerTemplateActionElementMap cAHKDQxRzrFTQhvTGuCoLfSLJeXq(ControllerTemplateElementTarget A_0, ActionElementMap A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("actionElementMap");
			}
			if (A_0.elementType == ControllerTemplateElementType.Axis)
			{
				return new ControllerTemplateActionAxisMap(A_0.element.id, A_0.axisRange, A_1);
			}
			if (A_0.elementType == ControllerTemplateElementType.Button)
			{
				return new ControllerTemplateActionButtonMap(A_0.element.id, A_1);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00044790 File Offset: 0x00042990
		internal static ControllerTemplateActionElementMap cAHKDQxRzrFTQhvTGuCoLfSLJeXq(ActionElementMap A_0)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("actionElementMap");
			}
			ControllerTemplateElementType controllerTemplateElementType = HlJJhrOCNRZFbalBBztYxXocpltn.fLRNNPBTUDRCREUOypFEUpDFmQBe(A_0._elementType, false);
			if (!InputTools.IsMappableType(controllerTemplateElementType))
			{
				return null;
			}
			if (controllerTemplateElementType == ControllerTemplateElementType.Axis)
			{
				return new ControllerTemplateActionAxisMap(A_0._elementIdentifierId, A_0._actionId, A_0._axisRange, A_0._axisContribution, A_0._invert, A_0.rxtlvrHnUnMbylxERfREDYZtKkxg);
			}
			if (controllerTemplateElementType == ControllerTemplateElementType.Button)
			{
				return new ControllerTemplateActionButtonMap(A_0._elementIdentifierId, A_0._actionId, A_0._axisContribution, A_0.rxtlvrHnUnMbylxERfREDYZtKkxg);
			}
			throw new NotImplementedException();
		}

		// Token: 0x04000369 RID: 873
		private readonly int HmgGGbdglhzdnCdelKEWIQOfpoRbc;

		// Token: 0x0400036A RID: 874
		private readonly ControllerTemplateElementType QGMouvoHimcMgybItOPcFnXFejRhA;

		// Token: 0x0400036B RID: 875
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x0400036C RID: 876
		private int WGaCwMFnzJIRwKFtVSKYoRxdFCic;

		// Token: 0x0400036D RID: 877
		private int GMCfhPDQGHVYePTmYCeGLnrvPnD;

		// Token: 0x0400036E RID: 878
		private static int ySHHbOLflUjleMJXcAEtVtALVAdG;
	}
}

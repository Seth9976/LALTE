using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;

namespace Rewired
{
	// Token: 0x02000091 RID: 145
	public class ControllerTemplateMap
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00044D24 File Offset: 0x00042F24
		internal ControllerTemplateMap(Guid A_1)
		{
			this.HmgGGbdglhzdnCdelKEWIQOfpoRbc = ControllerTemplateMap.ySHHbOLflUjleMJXcAEtVtALVAdG++;
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput._id;
			this.bsswVkIdWxwkhbEzddVdqtuEyhUT = A_1;
			this.yYwEHfHCqxntApAhNdGivFhpdxHzA = new List<ControllerTemplateActionElementMap>();
			this.ZyWLCEVBWPjMawfOAEwOadJIzyDsA = new ReadOnlyCollection<ControllerTemplateActionElementMap>(this.yYwEHfHCqxntApAhNdGivFhpdxHzA);
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00015DDB File Offset: 0x00013FDB
		internal ControllerTemplateMap(Guid A_1, int A_2, int A_3, int A_4)
			: this(A_1)
		{
			this.pOIdqoRdyOQFdsiawWBluAvYVGRI = A_2;
			this.QudQTGqegHuKriqrbAIgtGSZePYQ = A_3;
			this.zfxpEOtYQkWjeyAKIyBXenOYzUBm = A_4;
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00015DFA File Offset: 0x00013FFA
		public int id
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.HmgGGbdglhzdnCdelKEWIQOfpoRbc;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00015E1D File Offset: 0x0001401D
		public Guid templateTypeGuid
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return Guid.Empty;
				}
				return this.bsswVkIdWxwkhbEzddVdqtuEyhUT;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00015E44 File Offset: 0x00014044
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00015E67 File Offset: 0x00014067
		public bool enabled
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return false;
				}
				return this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			}
			set
			{
				this.rxtlvrHnUnMbylxERfREDYZtKkxg = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00015E70 File Offset: 0x00014070
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x00015E93 File Offset: 0x00014093
		public int categoryId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.pOIdqoRdyOQFdsiawWBluAvYVGRI;
			}
			internal set
			{
				this.pOIdqoRdyOQFdsiawWBluAvYVGRI = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00015E9C File Offset: 0x0001409C
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00015EBF File Offset: 0x000140BF
		public int layoutId
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return -1;
				}
				return this.QudQTGqegHuKriqrbAIgtGSZePYQ;
			}
			internal set
			{
				this.QudQTGqegHuKriqrbAIgtGSZePYQ = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00015EC8 File Offset: 0x000140C8
		public IList<ControllerTemplateActionElementMap> ElementMaps
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ControllerTemplateActionElementMap>.EmptyReadOnlyIListT;
				}
				return this.ZyWLCEVBWPjMawfOAEwOadJIzyDsA;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00044D88 File Offset: 0x00042F88
		public string ToXmlString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToXmlString(true);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to XML. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00044E04 File Offset: 0x00043004
		public string ToJsonString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string text;
			try
			{
				text = this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToJsonString();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing " + base.GetType().Name + " to JSON. " + ex.Message);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00044E80 File Offset: 0x00043080
		public ControllerMap ToControllerMap(Controller controller)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (controller == null)
			{
				throw new ArgumentNullException("controller");
			}
			IControllerTemplate template = controller.GetTemplate(this.bsswVkIdWxwkhbEzddVdqtuEyhUT);
			if (template == null)
			{
				Logger.LogError("The Controller does not implement the expected Controller Template.");
				return null;
			}
			ControllerMap controllerMap = ControllerMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(controller.type);
			controllerMap.categoryId = this.pOIdqoRdyOQFdsiawWBluAvYVGRI;
			controllerMap.layoutId = this.QudQTGqegHuKriqrbAIgtGSZePYQ;
			if (this.zfxpEOtYQkWjeyAKIyBXenOYzUBm >= 0)
			{
				controllerMap.sourceMapId = this.zfxpEOtYQkWjeyAKIyBXenOYzUBm;
			}
			controllerMap.controllerId = controller.id;
			controllerMap.enabled = this.rxtlvrHnUnMbylxERfREDYZtKkxg;
			controllerMap.hardwareGuid = controller.uWTHzqvHitNGSXrSNRJmKzfnpnfX;
			using (TempListPool.TList<ActionElementMap> tlist = TempListPool.GetTList<ActionElementMap>())
			{
				List<ActionElementMap> list = tlist.list;
				for (int i = 0; i < this.yYwEHfHCqxntApAhNdGivFhpdxHzA.Count; i++)
				{
					this.yYwEHfHCqxntApAhNdGivFhpdxHzA[i].OrfNUrlQReRvMNxJeeqvbCwkIerw(template, list, false);
					for (int j = 0; j < list.Count; j++)
					{
						controllerMap.keyVcwaaUbFEQGpgSepEkWTAQRXjA(list[j]);
					}
				}
			}
			return controllerMap;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00044FB0 File Offset: 0x000431B0
		internal virtual void pFVQOtgFncFGEWHPrisDJFpuUFSSA(SerializedObject A_1)
		{
			if (A_1.xmlInfo == null)
			{
				A_1.xmlInfo = new SerializedObject.XmlInfo();
			}
			A_1.Add<int>("dataVersion", 1, SerializedObject.FieldOptions.ExculdeFromXml);
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "dataVersion",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = 1.ToString()
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "templateTypeGuid",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = this.bsswVkIdWxwkhbEzddVdqtuEyhUT.ToString()
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xmlns",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "xsi",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = "http://www.w3.org/2001/XMLSchema-instance"
			});
			A_1.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xsi",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "schemaLocation",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = string.Format("{0} {1}{2}{3}{4}{5}", new object[]
				{
					"http://guavaman.com/rewired",
					"http://guavaman.com/schemas/rewired/",
					"1.0",
					"/",
					base.GetType().Name,
					".xsd"
				})
			});
			A_1.Add<Guid>("templateTypeGuid", this.bsswVkIdWxwkhbEzddVdqtuEyhUT, SerializedObject.FieldOptions.None);
			A_1.Add<bool>("enabled", this.rxtlvrHnUnMbylxERfREDYZtKkxg, SerializedObject.FieldOptions.None);
			A_1.Add<int>("categoryId", this.pOIdqoRdyOQFdsiawWBluAvYVGRI, SerializedObject.FieldOptions.None);
			A_1.Add<int>("layoutId", this.QudQTGqegHuKriqrbAIgtGSZePYQ, SerializedObject.FieldOptions.None);
			A_1.Add<int>("sourceMapId", this.zfxpEOtYQkWjeyAKIyBXenOYzUBm, SerializedObject.FieldOptions.None);
			int count = this.yYwEHfHCqxntApAhNdGivFhpdxHzA.Count;
			List<object> list = new List<object>();
			A_1.Add<List<object>>("elementMaps", list, SerializedObject.FieldOptions.None);
			for (int i = 0; i < count; i++)
			{
				if (this.yYwEHfHCqxntApAhNdGivFhpdxHzA[i] != null)
				{
					list.Add(this.yYwEHfHCqxntApAhNdGivFhpdxHzA[i].OJELLTcbTjFhSTQFZfrZDCWoifPjb());
				}
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000451BC File Offset: 0x000433BC
		internal virtual void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			this.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			A_1.TryGetDeserializedValueByRef<bool>("enabled", ref this.rxtlvrHnUnMbylxERfREDYZtKkxg);
			A_1.TryGetDeserializedValueByRef<int>("categoryId", ref this.pOIdqoRdyOQFdsiawWBluAvYVGRI);
			A_1.TryGetDeserializedValueByRef<int>("layoutId", ref this.QudQTGqegHuKriqrbAIgtGSZePYQ);
			A_1.TryGetDeserializedValueByRef<int>("sourceMapId", ref this.zfxpEOtYQkWjeyAKIyBXenOYzUBm);
			SerializedObject serializedObject = null;
			if (A_1.TryGetDeserializedValueByRef<SerializedObject>("elementMaps", ref serializedObject) && serializedObject != null)
			{
				for (int i = 0; i < serializedObject.count; i++)
				{
					SerializedObject serializedObject2;
					if (serializedObject.TryGetDeserializedValue<SerializedObject>(i, out serializedObject2) || serializedObject2 == null)
					{
						ControllerTemplateActionElementMap controllerTemplateActionElementMap = ControllerTemplateActionElementMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(serializedObject2);
						if (controllerTemplateActionElementMap != null)
						{
							this.CKARhTOaFelHmSmkgDunaMctpNZVA(controllerTemplateActionElementMap);
						}
					}
				}
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00015EEF File Offset: 0x000140EF
		private void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			this.rxtlvrHnUnMbylxERfREDYZtKkxg = true;
			this.pOIdqoRdyOQFdsiawWBluAvYVGRI = -1;
			this.QudQTGqegHuKriqrbAIgtGSZePYQ = -1;
			this.zfxpEOtYQkWjeyAKIyBXenOYzUBm = -1;
			this.yYwEHfHCqxntApAhNdGivFhpdxHzA.Clear();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0004525C File Offset: 0x0004345C
		private SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			this.pFVQOtgFncFGEWHPrisDJFpuUFSSA(serializedObject);
			return serializedObject;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00015F18 File Offset: 0x00014118
		internal void CKARhTOaFelHmSmkgDunaMctpNZVA(ControllerTemplateActionElementMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			this.yYwEHfHCqxntApAhNdGivFhpdxHzA.Add(A_1);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00045280 File Offset: 0x00043480
		internal static ControllerTemplateMap QFmfaxKsHrQkVjcUrJWGzYctUNlj(IControllerTemplate A_0, ControllerMap A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("controllerMap");
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException("controllerTemplate");
			}
			if (!ReInput.isReady)
			{
				throw new Exception("Rewired is not initialized.");
			}
			Controller controller = ReInput.controllers.GetController(A_1.controllerType, A_1.controllerId);
			if (controller == null)
			{
				Logger.LogError("The Controller Map is not associated with a Controller. This method can only be used with a Controller Map that is associated with a Controller.", true);
				return null;
			}
			if (!controller.ImplementsTemplate(A_0.typeGuid))
			{
				Logger.LogError("The Controller does not implement the Controller Template.", true);
				return null;
			}
			ControllerTemplateMap controllerTemplateMap = new ControllerTemplateMap(A_0.typeGuid);
			controllerTemplateMap.rxtlvrHnUnMbylxERfREDYZtKkxg = A_1.enabled;
			controllerTemplateMap.pOIdqoRdyOQFdsiawWBluAvYVGRI = A_1.categoryId;
			controllerTemplateMap.QudQTGqegHuKriqrbAIgtGSZePYQ = A_1.layoutId;
			controllerTemplateMap.zfxpEOtYQkWjeyAKIyBXenOYzUBm = A_1.sourceMapId;
			using (TempListPool.TList<ControllerTemplateElementTarget> tlist = TempListPool.GetTList<ControllerTemplateElementTarget>())
			{
				List<ControllerTemplateElementTarget> list = tlist.list;
				foreach (ActionElementMap actionElementMap in A_1.AllMaps)
				{
					if (A_0.GetElementTargets(actionElementMap, list) > 0)
					{
						for (int i = 0; i < list.Count; i++)
						{
							controllerTemplateMap.CKARhTOaFelHmSmkgDunaMctpNZVA(ControllerTemplateActionElementMap.cAHKDQxRzrFTQhvTGuCoLfSLJeXq(list[i], actionElementMap));
						}
					}
				}
			}
			return controllerTemplateMap;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000453D8 File Offset: 0x000435D8
		public static ControllerTemplateMap FromXml(string xmlString)
		{
			ControllerTemplateMap controllerTemplateMap;
			try
			{
				controllerTemplateMap = ControllerTemplateMap.DsNazwDpuZpdMHRoTmFXkrVkMPHLA(SerializedObject.FromXml(typeof(ControllerTemplateMap), xmlString));
			}
			catch (Exception ex)
			{
				Logger.LogError("Error creating ControllerTemplateMap from XML! " + ex.Message);
				controllerTemplateMap = null;
			}
			return controllerTemplateMap;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00045428 File Offset: 0x00043628
		public static ControllerTemplateMap FromJson(string jsonString)
		{
			ControllerTemplateMap controllerTemplateMap;
			try
			{
				controllerTemplateMap = ControllerTemplateMap.DsNazwDpuZpdMHRoTmFXkrVkMPHLA(SerializedObject.FromJson(typeof(ControllerTemplateMap), jsonString));
			}
			catch (Exception ex)
			{
				Logger.LogError("Error creating ControllerTemplateMap from JSON! " + ex.Message);
				controllerTemplateMap = null;
			}
			return controllerTemplateMap;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00045478 File Offset: 0x00043678
		private static ControllerTemplateMap DsNazwDpuZpdMHRoTmFXkrVkMPHLA(SerializedObject A_0)
		{
			Guid guid;
			if (!A_0.TryGetDeserializedValue<Guid>("templateTypeGuid", out guid))
			{
				throw new Exception();
			}
			ControllerTemplateMap controllerTemplateMap = new ControllerTemplateMap(guid);
			controllerTemplateMap.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(A_0);
			return controllerTemplateMap;
		}

		// Token: 0x04000391 RID: 913
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;

		// Token: 0x04000392 RID: 914
		private readonly int HmgGGbdglhzdnCdelKEWIQOfpoRbc;

		// Token: 0x04000393 RID: 915
		private readonly Guid bsswVkIdWxwkhbEzddVdqtuEyhUT;

		// Token: 0x04000394 RID: 916
		private readonly List<ControllerTemplateActionElementMap> yYwEHfHCqxntApAhNdGivFhpdxHzA;

		// Token: 0x04000395 RID: 917
		private readonly ReadOnlyCollection<ControllerTemplateActionElementMap> ZyWLCEVBWPjMawfOAEwOadJIzyDsA;

		// Token: 0x04000396 RID: 918
		private bool rxtlvrHnUnMbylxERfREDYZtKkxg;

		// Token: 0x04000397 RID: 919
		private int pOIdqoRdyOQFdsiawWBluAvYVGRI;

		// Token: 0x04000398 RID: 920
		private int QudQTGqegHuKriqrbAIgtGSZePYQ;

		// Token: 0x04000399 RID: 921
		private int zfxpEOtYQkWjeyAKIyBXenOYzUBm = -1;

		// Token: 0x0400039A RID: 922
		private static int ySHHbOLflUjleMJXcAEtVtALVAdG;
	}
}

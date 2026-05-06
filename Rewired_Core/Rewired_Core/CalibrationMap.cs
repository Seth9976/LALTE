using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Utils;
using Rewired.Utils.Classes.Data;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000108 RID: 264
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	public sealed class CalibrationMap
	{
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00018CE3 File Offset: 0x00016EE3
		public IList<AxisCalibration> Axes
		{
			get
			{
				return this.ThpwTdDLPZFFgcntauOXpkzEzjWL;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00018CEB File Offset: 0x00016EEB
		public int axisCount
		{
			get
			{
				if (this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA == null)
				{
					return 0;
				}
				return this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length;
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00018CFF File Offset: 0x00016EFF
		private CalibrationMap()
		{
			this.TJBlqEMqdAobgIXGnGqmmgxkkdye = ReInput.id;
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00050C98 File Offset: 0x0004EE98
		internal CalibrationMap(AxisCalibrationData[] A_1, Func<int, int> A_2)
			: this()
		{
			int num = ((A_1 != null) ? A_1.Length : 0);
			this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA = new AxisCalibration[num];
			this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC = new MappedArray<AxisCalibration>(this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA, A_2);
			for (int i = 0; i < num; i++)
			{
				this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i] = new AxisCalibration(A_1[i]);
			}
			this.ThpwTdDLPZFFgcntauOXpkzEzjWL = new ReadOnlyCollection<AxisCalibration>(this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00018D12 File Offset: 0x00016F12
		public CalibrationMap(AxisCalibration[] A_1)
			: this()
		{
			this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA = A_1;
			this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC = new MappedArray<AxisCalibration>(this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA, null);
			this.ThpwTdDLPZFFgcntauOXpkzEzjWL = new ReadOnlyCollection<AxisCalibration>(this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00050D04 File Offset: 0x0004EF04
		public void Reset()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return;
			}
			for (int i = 0; i < this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length; i++)
			{
				this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i].Reset();
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00018D44 File Offset: 0x00016F44
		public AxisCalibration GetAxis(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (index < 0 || index >= this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length)
			{
				return null;
			}
			return this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC[index];
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00050D4C File Offset: 0x0004EF4C
		public float GetCalibratedValue(int axisIndex, float value)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (axisIndex < 0 || axisIndex >= this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length)
			{
				return value;
			}
			return this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC[axisIndex].GetCalibratedValue(value);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00050D9C File Offset: 0x0004EF9C
		public bool SetAxisData(int index, AxisCalibrationData data)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (index < 0 || index >= this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length)
			{
				return false;
			}
			this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC[index].SetData(data);
			return true;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00050DE8 File Offset: 0x0004EFE8
		public AxisCalibrationData GetAxisData(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return default(AxisCalibrationData);
			}
			if (index < 0 || index >= this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length)
			{
				return default(AxisCalibrationData);
			}
			return this.ATuTjZgpWcxuMMdhNpEYBMnnMbuC[index].GetData();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00050E44 File Offset: 0x0004F044
		internal void CopyFrom(CalibrationMap map, bool copyHardwareDeadzone)
		{
			if (map == null)
			{
				return;
			}
			if (map.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length != this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length)
			{
				Logger.LogError("Calibration map data does not match the number of elements in the hardware!");
				return;
			}
			for (int i = 0; i < this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length; i++)
			{
				this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i].CopyFrom(map.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i], copyHardwareDeadzone);
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00050E9C File Offset: 0x0004F09C
		public string ToXmlString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			string empty = string.Empty;
			try
			{
				return this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToXmlString(true);
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing CalibrationMap to XML! " + ex.Message);
			}
			return empty;
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00050F08 File Offset: 0x0004F108
		public string ToJsonString()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return string.Empty;
			}
			try
			{
				return this.OJELLTcbTjFhSTQFZfrZDCWoifPjb().ToJsonString();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error writing CalibrationMap to JSON! " + ex.Message);
			}
			return string.Empty;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00050F74 File Offset: 0x0004F174
		public bool ImportXmlString(string xmlString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (string.IsNullOrEmpty(xmlString))
			{
				return false;
			}
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromXml(base.GetType(), xmlString));
				return true;
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error creating CalibrationMap from XML! " + ex.Message);
			}
			return false;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00050FE8 File Offset: 0x0004F1E8
		public bool ImportJsonString(string jsonString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			if (string.IsNullOrEmpty(jsonString))
			{
				return false;
			}
			try
			{
				this.xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject.FromJson(base.GetType(), jsonString));
				return true;
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Error creating CalibrationMap from JSON! " + ex.Message);
			}
			return false;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0005105C File Offset: 0x0004F25C
		private SerializedObject OJELLTcbTjFhSTQFZfrZDCWoifPjb()
		{
			SerializedObject serializedObject = new SerializedObject(base.GetType(), SerializedObject.ObjectType.Object);
			serializedObject.Add<int>("dataVersion", 4, SerializedObject.FieldOptions.ExculdeFromXml);
			serializedObject.xmlInfo = new SerializedObject.XmlInfo();
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "dataVersion",
				tkanFLmeRPeexFzEtxjzudHDkIbNA = 4.ToString()
			});
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xmlns",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "xsi",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = "http://www.w3.org/2001/XMLSchema-instance"
			});
			serializedObject.xmlInfo.attributes.Add(new SerializedObject.XmlInfo.qVWOrqoFjiwaGGvztqCrYKekvqas
			{
				jSQaoMdUbcZHdjuyEZNmSRNtEtrCb = "xsi",
				RIvUnhOoLgGRqvqnaPPwnhzDAlHn = "schemaLocation",
				ShvZpgLDzWtPyvvsPCGDGlWtqlYc = null,
				tkanFLmeRPeexFzEtxjzudHDkIbNA = string.Format("{0} {1}{2}{3}{4}{5}", new object[]
				{
					"http://guavaman.com/rewired",
					"http://guavaman.com/schemas/rewired/",
					"1.3",
					"/",
					base.GetType().Name,
					".xsd"
				})
			});
			List<object> list = new List<object>();
			serializedObject.Add<List<object>>("axes", list, SerializedObject.FieldOptions.None);
			int num = ((this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA != null) ? this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length : 0);
			for (int i = 0; i < num; i++)
			{
				if (this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i] != null)
				{
					list.Add(this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i].ExportData());
				}
			}
			return serializedObject;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x000511D8 File Offset: 0x0004F3D8
		private void xvjEpchaKEbiUHSDNCdUFCQfqFiEB(SerializedObject A_1)
		{
			SerializedObject serializedObject = null;
			if (A_1.TryGetDeserializedValueByRef<SerializedObject>("axes", ref serializedObject))
			{
				int num = MathTools.Min(serializedObject.count, this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA.Length);
				for (int i = 0; i < num; i++)
				{
					if (serializedObject[i].value is SerializedObject && this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i] != null)
					{
						this.ZJCEfIzfwOETEnKFemUnfHFDjTJaA[i].Import((SerializedObject)serializedObject[i].value);
					}
				}
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00018D7E File Offset: 0x00016F7E
		internal Vector2 GetCalibrated2DValue(int xAxisIndex, int yAxisIndex, float valueRawX, float valueRawY, DeadZone2DType deadZoneType, AxisSensitivity2DType sensitivityType)
		{
			return Axis2DCalibration.GetCalibrated2DValue(valueRawX, valueRawY, this.GetAxis(xAxisIndex), this.GetAxis(yAxisIndex), deadZoneType, sensitivityType);
		}

		// Token: 0x04000717 RID: 1815
		private AxisCalibration[] ZJCEfIzfwOETEnKFemUnfHFDjTJaA;

		// Token: 0x04000718 RID: 1816
		private MappedArray<AxisCalibration> ATuTjZgpWcxuMMdhNpEYBMnnMbuC;

		// Token: 0x04000719 RID: 1817
		private IList<AxisCalibration> ThpwTdDLPZFFgcntauOXpkzEzjWL;

		// Token: 0x0400071A RID: 1818
		private readonly int TJBlqEMqdAobgIXGnGqmmgxkkdye;
	}
}

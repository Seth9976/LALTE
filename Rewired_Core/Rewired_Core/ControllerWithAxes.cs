using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x02000057 RID: 87
	public abstract class ControllerWithAxes : ControllerWithMap
	{
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00014648 File Offset: 0x00012848
		public int axisCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this._axisCount;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0001466B File Offset: 0x0001286B
		public int axis2DCount
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return 0;
				}
				return this._axis2DCount;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0001468E File Offset: 0x0001288E
		public IList<Controller.Axis> Axes
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.Axis>.EmptyReadOnlyIListT;
				}
				return this.axes_readOnly;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000146B5 File Offset: 0x000128B5
		public IList<Controller.Axis2D> Axes2D
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<Controller.Axis2D>.EmptyReadOnlyIListT;
				}
				return this.axes2D_readOnly;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x000146DC File Offset: 0x000128DC
		public CalibrationMap calibrationMap
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return null;
				}
				return this._calibrationMap;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x000146FF File Offset: 0x000128FF
		public IList<ControllerElementIdentifier> AxisElementIdentifiers
		{
			get
			{
				if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
				{
					ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
					return EmptyObjects<ControllerElementIdentifier>.EmptyReadOnlyIListT;
				}
				return this.jFRrwseBEkEHprWciuqausBhNhMQ.axisElementIdentifiers_readOnly;
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0003E574 File Offset: 0x0003C774
		internal ControllerWithAxes(int A_1, InputSource A_2, string A_3, string A_4, string A_5, ControllerType A_6, Guid A_7, int A_8, int A_9, bool[] A_10, HardwareControllerMap_Game A_11, Controller.Extension A_12, ControllerDataUpdater A_13)
			: base(A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_9, A_10, A_11, A_12, A_13)
		{
			this._axisCount = A_8;
			this.axes = new Controller.Axis[A_8];
			for (int i = 0; i < A_8; i++)
			{
				this.axes[i] = new Controller.Axis(this, A_11.axisElementIdentifierIds[i], "Axis " + i.ToString(), A_11.hwAxisRanges[i], A_11.hwAxisInfo[i]);
				base.ElGtcUxjqhgSUaUMbQQWjeWJOKIAb(this.axes[i]);
			}
			this.axes_readOnly = new ReadOnlyCollection<Controller.Axis>(this.axes);
			Func<int, int> func = null;
			if (base.extension is IAxisCalibrationIndexMap)
			{
				func = new Func<int, int>(this.CEqlNnIunAJkcXzHgkemqgDPIoKB);
			}
			this._calibrationMap = new CalibrationMap(A_11.hwAxisCalibrationData, func);
			this._axis2DCount = A_11.axis2DCount;
			this.axes2D = new Controller.Axis2D[this._axis2DCount];
			for (int j = 0; j < this._axis2DCount; j++)
			{
				try
				{
					HardwareJoystickMap.CompoundElement axis2DData = A_11.GetAxis2DData(j);
					if (axis2DData == null)
					{
						Logger.LogError("Error creating Axis2D from hardware map! CompoundElement is null!");
						this.axes2D[j] = new Controller.Axis2D(this, axis2DData.elementIdentifier, "Axis 2D " + j.ToString(), null, null, 0, 0, null);
					}
					else
					{
						int axisIndex = A_11.GetAxisIndex(axis2DData.componentElementIdentifiers[0]);
						int axisIndex2 = A_11.GetAxisIndex(axis2DData.componentElementIdentifiers[1]);
						if (axisIndex < 0 || axisIndex >= this._axisCount || axisIndex2 < 0 || axisIndex2 >= this._axisCount)
						{
							this.axes2D[j] = new Controller.Axis2D(this, axis2DData.elementIdentifier, "Axis 2D " + j.ToString(), null, null, 0, 0, null);
						}
						else
						{
							this.axes2D[j] = new Controller.Axis2D(this, axis2DData.elementIdentifier, "Axis 2D " + j.ToString(), this.axes[axisIndex], this.axes[axisIndex2], axisIndex, axisIndex2, this._calibrationMap);
						}
					}
				}
				catch
				{
					Logger.LogError("Error creating Axis2D from hardware map! An exception was thrown.");
					this.axes2D[j] = new Controller.Axis2D(this, -1, "Axis 2D " + j.ToString(), null, null, 0, 0, null);
				}
				finally
				{
					base.lAnEKMKWhzCTolofBLMXEuxNuhwFb(this.axes2D[j]);
				}
			}
			this.axes2D_readOnly = new ReadOnlyCollection<Controller.Axis2D>(this.axes2D);
			this.NIVdLmjBoZpNUjLnxNbJInTZVDAkA();
			this.cecEMpkvZVtcqZwOPYrrfGCbFBeY = new Func<int, int>(A_11.GetAxisIndex);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0003E81C File Offset: 0x0003CA1C
		public override Controller.Element GetElementById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return null;
			}
			if (this.jFRrwseBEkEHprWciuqausBhNhMQ == null)
			{
				return null;
			}
			Controller.Element elementById = base.GetElementById(elementIdentifierId);
			if (elementById != null)
			{
				return elementById;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0)
			{
				return null;
			}
			return this.axes[axisIndex];
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001472B File Offset: 0x0001292B
		public int GetAxisIndexById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return -1;
			}
			return this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0003E878 File Offset: 0x0003CA78
		public float GetAxis(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[index].value;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0003E8C4 File Offset: 0x0003CAC4
		public float GetAxisPrev(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[index].valuePrev;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0003E910 File Offset: 0x0003CB10
		public float GetAxisRaw(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[index].valueRaw;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0003E95C File Offset: 0x0003CB5C
		public float GetAxisRawPrev(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[index].valueRawPrev;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0003E9A8 File Offset: 0x0003CBA8
		public double GetAxisTimeActive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].timeActive;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0003E9FC File Offset: 0x0003CBFC
		public double GetAxisTimeInactive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].timeInactive;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0003EA50 File Offset: 0x0003CC50
		public double GetAxisLastTimeActive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].lastTimeActive;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0003EAA4 File Offset: 0x0003CCA4
		public double GetAxisLastTimeInactive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].lastTimeInactive;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0003EAF8 File Offset: 0x0003CCF8
		public double GetAxisRawTimeActive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].timeActiveRaw;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0003EB4C File Offset: 0x0003CD4C
		public double GetAxisRawTimeInactive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].timeInactiveRaw;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0003EBA0 File Offset: 0x0003CDA0
		public double GetAxisRawLastTimeActive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].lastTimeActiveRaw;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0003EBF4 File Offset: 0x0003CDF4
		public double GetAxisRawLastTimeInactive(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (index < 0 || index >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[index].lastTimeInactiveRaw;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0003EC48 File Offset: 0x0003CE48
		public float GetAxisById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[axisIndex].value;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0003ECA4 File Offset: 0x0003CEA4
		public float GetAxisPrevById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[axisIndex].valuePrev;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0003ED00 File Offset: 0x0003CF00
		public float GetAxisRawById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[axisIndex].valueRaw;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0003ED5C File Offset: 0x0003CF5C
		public float GetAxisRawPrevById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0f;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0f;
			}
			return this.axes[axisIndex].valueRawPrev;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0003EDB8 File Offset: 0x0003CFB8
		public double GetAxisTimeActiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].timeActive;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0003EE1C File Offset: 0x0003D01C
		public double GetAxisTimeInactiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].timeInactive;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0003EE80 File Offset: 0x0003D080
		public double GetAxisLastTimeActiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].lastTimeActive;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0003EEE4 File Offset: 0x0003D0E4
		public double GetAxisLastTimeInactiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].lastTimeInactive;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0003EF48 File Offset: 0x0003D148
		public double GetAxisRawTimeActiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].timeActiveRaw;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0003EFAC File Offset: 0x0003D1AC
		public double GetAxisRawTimeInactiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].timeInactiveRaw;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0003F010 File Offset: 0x0003D210
		public double GetAxisRawLastTimeActiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].lastTimeActiveRaw;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0003F074 File Offset: 0x0003D274
		public double GetAxisRawLastTimeInactiveById(int elementIdentifierId)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			int axisIndex = this.jFRrwseBEkEHprWciuqausBhNhMQ.GetAxisIndex(elementIdentifierId);
			if (axisIndex < 0 || axisIndex >= this._axisCount)
			{
				return 0.0;
			}
			return this.axes[axisIndex].lastTimeInactiveRaw;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0003F0D8 File Offset: 0x0003D2D8
		public Vector2 GetAxis2D(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			if (index < 0 || index >= this._axis2DCount)
			{
				return default(Vector2);
			}
			return this.axes2D[index].value;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0003F128 File Offset: 0x0003D328
		public Vector2 GetAxis2DPrev(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			if (index < 0 || index >= this._axis2DCount)
			{
				return default(Vector2);
			}
			return this.axes2D[index].valuePrev;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0003F178 File Offset: 0x0003D378
		public Vector2 GetAxis2DRaw(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			if (index < 0 || index >= this._axis2DCount)
			{
				return default(Vector2);
			}
			return this.axes2D[index].valueRaw;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0003F1C8 File Offset: 0x0003D3C8
		public Vector2 GetAxis2DRawPrev(int index)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return Vector2.zero;
			}
			if (index < 0 || index >= this._axis2DCount)
			{
				return default(Vector2);
			}
			return this.axes2D[index].valueRawPrev;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000135A1 File Offset: 0x000117A1
		public override double GetLastTimeActive()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return this.GetLastTimeActive(false);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00014754 File Offset: 0x00012954
		public override double GetLastTimeActive(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return MathTools.Max(base.GetLastTimeActive(useRawValues), this.GetLastTimeAnyAxisActive(useRawValues));
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001478C File Offset: 0x0001298C
		public override double GetLastTimeAnyElementChanged()
		{
			return this.GetLastTimeAnyElementChanged(false);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00014795 File Offset: 0x00012995
		public override double GetLastTimeAnyElementChanged(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			return MathTools.Max(base.GetLastTimeAnyElementChanged(useRawValues), this.GetLastTimeAnyAxisChanged(useRawValues));
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000147CD File Offset: 0x000129CD
		public double GetLastTimeAnyAxisActive()
		{
			return this.GetLastTimeAnyAxisActive(false);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0003F218 File Offset: 0x0003D418
		public double GetLastTimeAnyAxisActive(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (this.axes == null)
			{
				return 0.0;
			}
			double num = 0.0;
			for (int i = 0; i < this.axes.Length; i++)
			{
				double num2 = (useRawValues ? this.axes[i].lastTimeActiveRaw : this.axes[i].lastTimeActive);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000147D6 File Offset: 0x000129D6
		public double GetLastTimeAnyAxisChanged()
		{
			return this.GetLastTimeAnyAxisChanged(false);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0003F2A0 File Offset: 0x0003D4A0
		public double GetLastTimeAnyAxisChanged(bool useRawValues)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return 0.0;
			}
			if (this.axes == null)
			{
				return 0.0;
			}
			double num = 0.0;
			for (int i = 0; i < this.axes.Length; i++)
			{
				double num2 = (useRawValues ? this.axes[i].lastTimeValueChangedRaw : this.axes[i].lastTimeValueChanged);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0003F328 File Offset: 0x0003D528
		public override ControllerPollingInfo PollForFirstElement()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			ControllerPollingInfo controllerPollingInfo = base.PollForFirstElement();
			if (controllerPollingInfo.success)
			{
				return controllerPollingInfo;
			}
			return this.PollForFirstAxis();
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0003F36C File Offset: 0x0003D56C
		public override ControllerPollingInfo PollForFirstElementDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			ControllerPollingInfo controllerPollingInfo = base.PollForFirstElementDown();
			if (controllerPollingInfo.success)
			{
				return controllerPollingInfo;
			}
			return this.PollForFirstAxis();
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0003F3B0 File Offset: 0x0003D5B0
		public ControllerPollingInfo PollForFirstAxis()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
			}
			base.UpdatePollingFrameTracking();
			this.jRprDUKoCXDgPscWcYueZUaLHtNB();
			for (int i = 0; i < this._axisCount; i++)
			{
				Pole pole;
				int num;
				if (this.IsPolledAxisActive(i, out pole, out num))
				{
					return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Axis, i, pole, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
			}
			return ControllerPollingInfo.AGyBJufunJhIzqmwxAbhHbBuooKx();
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000147DF File Offset: 0x000129DF
		public override IEnumerable<ControllerPollingInfo> PollForAllElements()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			foreach (ControllerPollingInfo controllerPollingInfo in this.qNqdRaFYglUMNtUMLsPzPoHCFcoMA())
			{
				yield return controllerPollingInfo;
			}
			IEnumerator<ControllerPollingInfo> enumerator = null;
			foreach (ControllerPollingInfo controllerPollingInfo2 in this.PollForAllAxes())
			{
				yield return controllerPollingInfo2;
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000147EF File Offset: 0x000129EF
		public override IEnumerable<ControllerPollingInfo> PollForAllElementsDown()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			foreach (ControllerPollingInfo controllerPollingInfo in this.ngwbwzEKSXumNZPzsOYOiQiUAojT())
			{
				yield return controllerPollingInfo;
			}
			IEnumerator<ControllerPollingInfo> enumerator = null;
			foreach (ControllerPollingInfo controllerPollingInfo2 in this.PollForAllAxes())
			{
				yield return controllerPollingInfo2;
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000147FF File Offset: 0x000129FF
		public IEnumerable<ControllerPollingInfo> PollForAllAxes()
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				yield break;
			}
			base.UpdatePollingFrameTracking();
			this.jRprDUKoCXDgPscWcYueZUaLHtNB();
			int num2;
			for (int i = 0; i < this._axisCount; i = num2 + 1)
			{
				Pole pole;
				int num;
				if (this.IsPolledAxisActive(i, out pole, out num))
				{
					yield return new ControllerPollingInfo(true, -1, this.id, this._name, this._type, ControllerElementType.Axis, i, pole, this.jFRrwseBEkEHprWciuqausBhNhMQ.GetElementIdentifierName(num), num, KeyCode.None);
				}
				num2 = i;
			}
			yield break;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0003F438 File Offset: 0x0003D638
		private void jRprDUKoCXDgPscWcYueZUaLHtNB()
		{
			if (this.CTJkXNItYoocCoLWWAEJwuXGURZT == null)
			{
				this.CTJkXNItYoocCoLWWAEJwuXGURZT = new float[this._axisCount];
			}
			if (this.fmZyNaYGDuWPooeoKXRAcfmNnZCt != this.xEnqeSlCyWQenNByFjfFGlIEJONs)
			{
				this.xEnqeSlCyWQenNByFjfFGlIEJONs = this.fmZyNaYGDuWPooeoKXRAcfmNnZCt;
				UpdateLoopType currentUpdateLoop = ReInput.currentUpdateLoop;
				for (int i = 0; i < this._axisCount; i++)
				{
					this.CTJkXNItYoocCoLWWAEJwuXGURZT[i] = this.axes[i].oKVDtWppiygVcHrmAUaUIvgubKLdb(currentUpdateLoop, this._calibrationMap.GetAxis(i));
				}
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0003F4B4 File Offset: 0x0003D6B4
		protected virtual bool IsPolledAxisActive(int index, out Pole pole, out int elementIdentifierId)
		{
			pole = Pole.Positive;
			elementIdentifierId = -1;
			if (this.axes[index].LvfJqOLIbTPMOoCLtuLbRVmWCilB != null)
			{
				if (this.axes[index].LvfJqOLIbTPMOoCLtuLbRVmWCilB._excludeFromPolling)
				{
					return false;
				}
				if (this.axes[index].LvfJqOLIbTPMOoCLtuLbRVmWCilB._dataFormat == AxisCoordinateMode.Relative)
				{
					return false;
				}
			}
			float num = this.axes[index].oKVDtWppiygVcHrmAUaUIvgubKLdb(ReInput.currentUpdateLoop, this._calibrationMap.GetAxis(index)) - this.CTJkXNItYoocCoLWWAEJwuXGURZT[index];
			if (MathTools.Abs(num) <= this.axes[index].kIQBGOImgFOTyZNLrMICEHtCVcTUb)
			{
				return false;
			}
			pole = ((MathTools.Sign(num) >= 0f) ? Pole.Positive : Pole.Negative);
			elementIdentifierId = this.jFRrwseBEkEHprWciuqausBhNhMQ.axisElementIdentifierIds[index];
			return elementIdentifierId >= 0;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001480F File Offset: 0x00012A0F
		public bool ImportCalibrationMapFromXmlString(string xmlString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.calibrationMap.ImportXmlString(xmlString);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00014838 File Offset: 0x00012A38
		public bool ImportCalibrationMapFromJsonString(string jsonString)
		{
			if (ReInput._id != this.TJBlqEMqdAobgIXGnGqmmgxkkdye)
			{
				ReInput.CheckInitialized(this.TJBlqEMqdAobgIXGnGqmmgxkkdye);
				return false;
			}
			return this.calibrationMap.ImportJsonString(jsonString);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0003F56C File Offset: 0x0003D76C
		internal override void OicMCWIVGBeRHNWpUanMWQUIFeoy(UpdateLoopType A_1)
		{
			base.OicMCWIVGBeRHNWpUanMWQUIFeoy(A_1);
			bool flag = ReInput.IsInputAllowed(this._type);
			bool flag2 = this._type == ControllerType.Joystick || this._type == ControllerType.Custom;
			bool flag3 = this._type == ControllerType.Joystick && ReInput.checkNeverPressed;
			bool flag4 = this._type == ControllerType.Joystick && !this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.hasReceivedInput;
			for (int i = 0; i < this._axisCount; i++)
			{
				this.axes[i].PCVKsukydTZxJWbzDAipQFFMAUGp(A_1);
				if (!flag || flag4 || (flag3 && !this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisHasBeenPressedOSXLinux[i]))
				{
					this.axes[i].valueRaw = this._calibrationMap.GetAxis(i).calibratedZero;
					this.axes[i].VTvGxhduqswUzpcliqqJBJxhjLemA();
				}
				else
				{
					this.axes[i].valueRaw = this.SXmuuKnphwDgBhAKwmqzFkxqMfpib.axisValues[i];
					if (flag2)
					{
						this.axes[i].cCcWDCsEtaErfcwwfFYTQdFLrKDG(this._calibrationMap.GetAxis(i));
					}
					else
					{
						this.axes[i].cCcWDCsEtaErfcwwfFYTQdFLrKDG();
					}
				}
			}
			for (int j = 0; j < this._axis2DCount; j++)
			{
				this.axes2D[j].BYndhcCjoGLFQtoyXbjVnEIBOAscb();
			}
			for (int k = 0; k < this._axisCount; k++)
			{
				this.axes[k].PLFmCGApCAMrqOhbAJMJCKKLnbfb();
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0003F6D8 File Offset: 0x0003D8D8
		internal bool tKdnOZdtlHvpRvXMdGlykwGzzcsd(ActionElementMap A_1, int A_2, bool A_3, bool A_4, out float A_5)
		{
			A_5 = 0f;
			ControllerElementType elementType = A_1._elementType;
			if (A_2 != A_1._actionId)
			{
				return false;
			}
			int kqwXGEWavZsSiXfNxwxbVwhwPtzs = A_1.KqwXGEWavZsSiXfNxwxbVwhwPtzs;
			if (kqwXGEWavZsSiXfNxwxbVwhwPtzs < 0 || kqwXGEWavZsSiXfNxwxbVwhwPtzs >= this._axisCount)
			{
				return false;
			}
			float num;
			if (A_4)
			{
				num = (A_3 ? this.axes[kqwXGEWavZsSiXfNxwxbVwhwPtzs].valueRawPrev : this.axes[kqwXGEWavZsSiXfNxwxbVwhwPtzs].valuePrev);
			}
			else
			{
				num = (A_3 ? this.axes[kqwXGEWavZsSiXfNxwxbVwhwPtzs].valueRaw : this.axes[kqwXGEWavZsSiXfNxwxbVwhwPtzs].value);
			}
			if (MathTools.Approximately(num, 0f))
			{
				return true;
			}
			if (elementType == ControllerElementType.Axis)
			{
				if (A_1._axisRange == AxisRange.Full)
				{
					if (A_1._invert)
					{
						num *= -1f;
					}
				}
				else
				{
					bool flag = MathTools.Sign(num) > 0f;
					if (flag && A_1._axisRange == AxisRange.Positive)
					{
						num = ((num >= 0f) ? num : 0f);
						if (A_1._axisContribution == Pole.Negative)
						{
							num *= -1f;
						}
					}
					else if (!flag && A_1._axisRange == AxisRange.Negative)
					{
						num = ((num <= 0f) ? num : 0f);
						if (A_1._axisContribution == Pole.Positive)
						{
							num *= -1f;
						}
					}
					else
					{
						num = 0f;
					}
				}
			}
			else if (elementType == ControllerElementType.Button && A_1._axisContribution == Pole.Negative)
			{
				num *= -1f;
			}
			A_5 = num;
			return true;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0003F824 File Offset: 0x0003DA24
		internal override void oFwEfFgnmlESdpkpOewmfVhuuCKJ(ControllerMap A_1)
		{
			if (A_1 == null)
			{
				return;
			}
			ControllerMapWithAxes controllerMapWithAxes = A_1 as ControllerMapWithAxes;
			if (controllerMapWithAxes == null)
			{
				Logger.LogWarning("Map type must inherit from ControllerMapWithAxes!");
				return;
			}
			base.oFwEfFgnmlESdpkpOewmfVhuuCKJ(A_1);
			IList<ActionElementMap> axisMaps = controllerMapWithAxes.AxisMaps;
			for (int i = 0; i < axisMaps.Count; i++)
			{
				this.KCPUtbEmKNFoZAkoxilSEpINlBaCA(A_1, axisMaps[i]);
			}
			for (int j = axisMaps.Count - 1; j >= 0; j--)
			{
				if (axisMaps[j].elementIndex < 0)
				{
					A_1.DeleteElementMap(axisMaps[j].HmgGGbdglhzdnCdelKEWIQOfpoRbc);
				}
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00014861 File Offset: 0x00012A61
		internal override void KCPUtbEmKNFoZAkoxilSEpINlBaCA(ControllerMap A_1, ActionElementMap A_2)
		{
			if (A_2 == null)
			{
				return;
			}
			base.KCPUtbEmKNFoZAkoxilSEpINlBaCA(A_1, A_2);
			if (A_2._elementType != ControllerElementType.Axis)
			{
				return;
			}
			A_2.ooaKGGgAtqXRxOiqOJCJQwAmxMUg(A_1);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0003F8AC File Offset: 0x0003DAAC
		internal void NIVdLmjBoZpNUjLnxNbJInTZVDAkA()
		{
			for (int i = 0; i < this.axisCount; i++)
			{
				SpecialAxisType specialAxisType = this.axes[i].LvfJqOLIbTPMOoCLtuLbRVmWCilB._specialAxisType;
				if (specialAxisType != SpecialAxisType.None)
				{
					if (specialAxisType != SpecialAxisType.Throttle)
					{
						throw new NotImplementedException();
					}
					this._calibrationMap.Axes[i].calibrationMode = EnumConverter.ToAlternateAxisCalibrationType(ReInput.configVars.throttleCalibrationMode);
				}
				else
				{
					this._calibrationMap.Axes[i].calibrationMode = AlternateAxisCalibrationType.Default;
				}
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0003F92C File Offset: 0x0003DB2C
		internal override void XAirnyQMgVEOfKycQSuOAyFtPbzG()
		{
			base.XAirnyQMgVEOfKycQSuOAyFtPbzG();
			for (int i = 0; i < this._axisCount; i++)
			{
				if (this.axes[i] != null)
				{
					this.axes[i].Reset();
				}
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0003F968 File Offset: 0x0003DB68
		[CompilerGenerated]
		private int CEqlNnIunAJkcXzHgkemqgDPIoKB(int A_1)
		{
			IAxisCalibrationIndexMap axisCalibrationIndexMap = base.extension as IAxisCalibrationIndexMap;
			if (axisCalibrationIndexMap != null)
			{
				return axisCalibrationIndexMap.GetMappedAxisIndex(A_1);
			}
			return A_1;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001487F File Offset: 0x00012A7F
		[CompilerGenerated]
		[DebuggerHidden]
		private IEnumerable<ControllerPollingInfo> qNqdRaFYglUMNtUMLsPzPoHCFcoMA()
		{
			return base.PollForAllElements();
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00014887 File Offset: 0x00012A87
		[CompilerGenerated]
		[DebuggerHidden]
		private IEnumerable<ControllerPollingInfo> ngwbwzEKSXumNZPzsOYOiQiUAojT()
		{
			return base.PollForAllElementsDown();
		}

		// Token: 0x040002E4 RID: 740
		protected readonly int _axisCount;

		// Token: 0x040002E5 RID: 741
		protected readonly int _axis2DCount;

		// Token: 0x040002E6 RID: 742
		protected readonly Controller.Axis[] axes;

		// Token: 0x040002E7 RID: 743
		protected readonly ReadOnlyCollection<Controller.Axis> axes_readOnly;

		// Token: 0x040002E8 RID: 744
		protected readonly Controller.Axis2D[] axes2D;

		// Token: 0x040002E9 RID: 745
		protected readonly ReadOnlyCollection<Controller.Axis2D> axes2D_readOnly;

		// Token: 0x040002EA RID: 746
		protected readonly CalibrationMap _calibrationMap;

		// Token: 0x040002EB RID: 747
		private float[] CTJkXNItYoocCoLWWAEJwuXGURZT;

		// Token: 0x040002EC RID: 748
		private uint xEnqeSlCyWQenNByFjfFGlIEJONs = uint.MaxValue;

		// Token: 0x040002ED RID: 749
		private Func<int, int> cecEMpkvZVtcqZwOPYrrfGCbFBeY;
	}
}

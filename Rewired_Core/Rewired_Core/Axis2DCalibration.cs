using System;
using Rewired.Utils;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200010B RID: 267
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	[Serializable]
	public sealed class Axis2DCalibration
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x00018E8D File Offset: 0x0001708D
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x00018E95 File Offset: 0x00017095
		public DeadZone2DType deadZoneType
		{
			get
			{
				return this._deadZoneType;
			}
			set
			{
				this._deadZoneType = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00018E9E File Offset: 0x0001709E
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x00018EA6 File Offset: 0x000170A6
		public AxisSensitivity2DType sensitivityType
		{
			get
			{
				return this._sensitivityType;
			}
			set
			{
				this._sensitivityType = value;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00018EAF File Offset: 0x000170AF
		internal Axis2DCalibration()
		{
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00018EBE File Offset: 0x000170BE
		internal Vector2 GetCalibrated2DValue(float valueRawX, float valueRawY, AxisCalibration xAxis, AxisCalibration yAxis)
		{
			return Axis2DCalibration.GetCalibrated2DValue(valueRawX, valueRawY, xAxis, yAxis, this._deadZoneType, this._sensitivityType);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00051CC0 File Offset: 0x0004FEC0
		internal static Vector2 GetCalibrated2DValue(float valueRawX, float valueRawY, AxisCalibration xAxis, AxisCalibration yAxis, DeadZone2DType deadZoneType, AxisSensitivity2DType sensitivityType)
		{
			Vector2 vector = default(Vector2);
			bool flag = xAxis != null;
			bool flag2 = yAxis != null;
			if (deadZoneType != DeadZone2DType.Radial)
			{
				if (deadZoneType != DeadZone2DType.Axial)
				{
					throw new NotImplementedException();
				}
				vector.x = (flag ? xAxis.GetCalibratedValue(valueRawX, xAxis.deadZone, false, false) : valueRawX);
				vector.y = (flag2 ? yAxis.GetCalibratedValue(valueRawY, yAxis.deadZone, false, false) : valueRawY);
			}
			else
			{
				float num = (flag ? xAxis.deadZone : (flag2 ? yAxis.deadZone : 0f));
				if (MathTools.ApproximatelyZero(num))
				{
					vector.x = (flag ? xAxis.GetCalibratedValue(valueRawX, xAxis.deadZone, false, false) : valueRawX);
					vector.y = (flag2 ? yAxis.GetCalibratedValue(valueRawY, yAxis.deadZone, false, false) : valueRawY);
				}
				else
				{
					vector.x = (flag ? InputTools.TransformAxis2DComponentValue(valueRawX, xAxis.calibratedZero, xAxis.calibratedMin, xAxis.calibratedMax) : valueRawX);
					vector.y = (flag2 ? InputTools.TransformAxis2DComponentValue(valueRawY, yAxis.calibratedZero, yAxis.calibratedMin, yAxis.calibratedMax) : valueRawY);
					vector = InputTools.ApplyRadialDeadZone(vector.x, vector.y, num);
				}
			}
			if (sensitivityType != AxisSensitivity2DType.Radial)
			{
				if (sensitivityType != AxisSensitivity2DType.Axial)
				{
					throw new NotImplementedException();
				}
				if (flag)
				{
					vector.x = InputTools.ApplySensitivity(vector.x, xAxis.sensitivityType, xAxis.sensitivity, xAxis.sensitivityCurve);
				}
				if (flag2)
				{
					vector.y = InputTools.ApplySensitivity(vector.y, yAxis.sensitivityType, yAxis.sensitivity, yAxis.sensitivityCurve);
				}
			}
			else
			{
				AxisCalibration axisCalibration = (flag ? xAxis : yAxis);
				if (axisCalibration != null)
				{
					InputTools.ApplyRadialSensitivity(ref vector, axisCalibration.sensitivityType, axisCalibration.sensitivity, axisCalibration.sensitivityCurve);
				}
			}
			if (flag && xAxis.applyRangeCalibration)
			{
				if (vector.x > 0f)
				{
					if (vector.x > 1f || 1f - vector.x <= 0.001f)
					{
						vector.x = 1f;
					}
				}
				else if (vector.x < 0f && (vector.x < -1f || vector.x + 1f <= 0.001f))
				{
					vector.x = -1f;
				}
			}
			if (flag2 && yAxis.applyRangeCalibration)
			{
				if (vector.y > 0f)
				{
					if (vector.y > 1f || 1f - vector.y <= 0.001f)
					{
						vector.y = 1f;
					}
				}
				else if (vector.y < 0f && (vector.y < -1f || vector.y + 1f <= 0.001f))
				{
					vector.y = -1f;
				}
			}
			if (flag && xAxis.invert)
			{
				vector.x *= -1f;
			}
			if (flag2 && yAxis.invert)
			{
				vector.y *= -1f;
			}
			return vector;
		}

		// Token: 0x04000732 RID: 1842
		[Tooltip("The calculation type for the dead zone.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private DeadZone2DType _deadZoneType = DeadZone2DType.Radial;

		// Token: 0x04000733 RID: 1843
		[SerializeField]
		[Tooltip("Calculation type for sensitivity on 2D axes.")]
		[CustomObfuscation(rename = false)]
		private AxisSensitivity2DType _sensitivityType;
	}
}

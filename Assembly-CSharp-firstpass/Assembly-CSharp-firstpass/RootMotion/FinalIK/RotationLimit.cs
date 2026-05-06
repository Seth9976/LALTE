using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x020001E7 RID: 487
	public abstract class RotationLimit : MonoBehaviour
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x000236DC File Offset: 0x000218DC
		public void SetDefaultLocalRotation()
		{
			this.defaultLocalRotation = base.transform.localRotation;
			this.defaultLocalRotationSet = true;
			this.defaultLocalRotationOverride = false;
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000236FD File Offset: 0x000218FD
		public void SetDefaultLocalRotation(Quaternion localRotation)
		{
			this.defaultLocalRotation = localRotation;
			this.defaultLocalRotationSet = true;
			this.defaultLocalRotationOverride = true;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00023714 File Offset: 0x00021914
		public Quaternion GetLimitedLocalRotation(Quaternion localRotation, out bool changed)
		{
			if (!this.initiated)
			{
				this.Awake();
			}
			Quaternion quaternion = Quaternion.Inverse(this.defaultLocalRotation) * localRotation;
			Quaternion quaternion2 = this.LimitRotation(quaternion);
			quaternion2 = Quaternion.Normalize(quaternion2);
			changed = quaternion2 != quaternion;
			if (!changed)
			{
				return localRotation;
			}
			return this.defaultLocalRotation * quaternion2;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0002376C File Offset: 0x0002196C
		public bool Apply()
		{
			bool flag = false;
			base.transform.localRotation = this.GetLimitedLocalRotation(base.transform.localRotation, out flag);
			return flag;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0002379A File Offset: 0x0002199A
		public void Disable()
		{
			if (this.initiated)
			{
				base.enabled = false;
				return;
			}
			this.Awake();
			base.enabled = false;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x000237B9 File Offset: 0x000219B9
		public Vector3 secondaryAxis
		{
			get
			{
				return new Vector3(this.axis.y, this.axis.z, this.axis.x);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000237E1 File Offset: 0x000219E1
		public Vector3 crossAxis
		{
			get
			{
				return Vector3.Cross(this.axis, this.secondaryAxis);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x000237F4 File Offset: 0x000219F4
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x000237FC File Offset: 0x000219FC
		public bool defaultLocalRotationOverride { get; private set; }

		// Token: 0x06000E94 RID: 3732
		protected abstract Quaternion LimitRotation(Quaternion rotation);

		// Token: 0x06000E95 RID: 3733 RVA: 0x00023805 File Offset: 0x00021A05
		private void Awake()
		{
			if (!this.defaultLocalRotationSet)
			{
				this.SetDefaultLocalRotation();
			}
			if (this.axis == Vector3.zero)
			{
				Debug.LogError("Axis is Vector3.zero.");
			}
			this.initiated = true;
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00023838 File Offset: 0x00021A38
		private void LateUpdate()
		{
			this.Apply();
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00023841 File Offset: 0x00021A41
		public void LogWarning(string message)
		{
			Warning.Log(message, base.transform, false);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00023850 File Offset: 0x00021A50
		protected static Quaternion Limit1DOF(Quaternion rotation, Vector3 axis)
		{
			return Quaternion.FromToRotation(rotation * axis, axis) * rotation;
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00023868 File Offset: 0x00021A68
		protected static Quaternion LimitTwist(Quaternion rotation, Vector3 axis, Vector3 orthoAxis, float twistLimit)
		{
			twistLimit = Mathf.Clamp(twistLimit, 0f, 180f);
			if (twistLimit >= 180f)
			{
				return rotation;
			}
			Vector3 vector = rotation * axis;
			Vector3 vector2 = orthoAxis;
			Vector3.OrthoNormalize(ref vector, ref vector2);
			Vector3 vector3 = rotation * orthoAxis;
			Vector3.OrthoNormalize(ref vector, ref vector3);
			Quaternion quaternion = Quaternion.FromToRotation(vector3, vector2) * rotation;
			if (twistLimit <= 0f)
			{
				return quaternion;
			}
			return Quaternion.RotateTowards(quaternion, rotation, twistLimit);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000238D5 File Offset: 0x00021AD5
		protected static float GetOrthogonalAngle(Vector3 v1, Vector3 v2, Vector3 normal)
		{
			Vector3.OrthoNormalize(ref normal, ref v1);
			Vector3.OrthoNormalize(ref normal, ref v2);
			return Vector3.Angle(v1, v2);
		}

		// Token: 0x04000A38 RID: 2616
		public Vector3 axis = Vector3.forward;

		// Token: 0x04000A39 RID: 2617
		[HideInInspector]
		public Quaternion defaultLocalRotation;

		// Token: 0x04000A3B RID: 2619
		private bool initiated;

		// Token: 0x04000A3C RID: 2620
		private bool applicationQuit;

		// Token: 0x04000A3D RID: 2621
		private bool defaultLocalRotationSet;
	}
}

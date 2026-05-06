using System;
using UnityEngine;

namespace Rewired.ComponentControls.Effects
{
	// Token: 0x02000424 RID: 1060
	[AddComponentMenu("Rewired/Rotate Around Axis")]
	public class RotateAroundAxis : MonoBehaviour
	{
		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x0002E453 File Offset: 0x0002C653
		// (set) Token: 0x060029DB RID: 10715 RVA: 0x0002E45B File Offset: 0x0002C65B
		public RotateAroundAxis.Speed speed
		{
			get
			{
				return this._speed;
			}
			set
			{
				this._speed = value;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060029DC RID: 10716 RVA: 0x0002E464 File Offset: 0x0002C664
		// (set) Token: 0x060029DD RID: 10717 RVA: 0x0002E46C File Offset: 0x0002C66C
		public float slowRotationSpeed
		{
			get
			{
				return this._slowRotationSpeed;
			}
			set
			{
				this._slowRotationSpeed = value;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x0002E475 File Offset: 0x0002C675
		// (set) Token: 0x060029DF RID: 10719 RVA: 0x0002E47D File Offset: 0x0002C67D
		public float fastRotationSpeed
		{
			get
			{
				return this._fastRotationSpeed;
			}
			set
			{
				this._fastRotationSpeed = value;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060029E0 RID: 10720 RVA: 0x0002E486 File Offset: 0x0002C686
		// (set) Token: 0x060029E1 RID: 10721 RVA: 0x0002E48E File Offset: 0x0002C68E
		public RotateAroundAxis.RotationAxis rotateAroundAxis
		{
			get
			{
				return this._rotateAroundAxis;
			}
			set
			{
				this._rotateAroundAxis = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060029E2 RID: 10722 RVA: 0x0002E497 File Offset: 0x0002C697
		// (set) Token: 0x060029E3 RID: 10723 RVA: 0x0002E49F File Offset: 0x0002C69F
		public Space relativeTo
		{
			get
			{
				return this._relativeTo;
			}
			set
			{
				this._relativeTo = value;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x0002E4A8 File Offset: 0x0002C6A8
		// (set) Token: 0x060029E5 RID: 10725 RVA: 0x0002E4B0 File Offset: 0x0002C6B0
		public bool reverse
		{
			get
			{
				return this._reverse;
			}
			set
			{
				this._reverse = value;
			}
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000A7258 File Offset: 0x000A5458
		[CustomObfuscation(rename = false)]
		private void Update()
		{
			if (this._speed == RotateAroundAxis.Speed.Stopped)
			{
				return;
			}
			float num = ((this._speed == RotateAroundAxis.Speed.Fast) ? this._fastRotationSpeed : this._slowRotationSpeed);
			if (this._reverse)
			{
				num *= -1f;
			}
			base.transform.Rotate(RotateAroundAxis.XndkavqzecTZYhvkXoGakojRmDQX(this._rotateAroundAxis), num * Time.deltaTime, this._relativeTo);
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000A72BC File Offset: 0x000A54BC
		private static Vector3 XndkavqzecTZYhvkXoGakojRmDQX(RotateAroundAxis.RotationAxis A_0)
		{
			switch (A_0)
			{
			case RotateAroundAxis.RotationAxis.X:
				return new Vector3(1f, 0f, 0f);
			case RotateAroundAxis.RotationAxis.Y:
				return new Vector3(0f, 1f, 0f);
			case RotateAroundAxis.RotationAxis.Z:
				return new Vector3(0f, 0f, 1f);
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x0002E45B File Offset: 0x0002C65B
		public void SetSpeed(RotateAroundAxis.Speed speed)
		{
			this._speed = speed;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x0002E4B9 File Offset: 0x0002C6B9
		public void SetSpeed(int speed)
		{
			if (!Enum.IsDefined(typeof(RotateAroundAxis.Speed), speed))
			{
				return;
			}
			this._speed = (RotateAroundAxis.Speed)speed;
		}

		// Token: 0x040019E9 RID: 6633
		[SerializeField]
		[Tooltip("The current speed of rotation.")]
		[CustomObfuscation(rename = false)]
		private RotateAroundAxis.Speed _speed;

		// Token: 0x040019EA RID: 6634
		[SerializeField]
		[Tooltip("The speed of rotation when Speed is set to Slow. This measured in degrees per second.")]
		[CustomObfuscation(rename = false)]
		private float _slowRotationSpeed = 5f;

		// Token: 0x040019EB RID: 6635
		[Tooltip("The speed of rotation when Speed is set to Fast. This measured in degrees per second.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private float _fastRotationSpeed = 20f;

		// Token: 0x040019EC RID: 6636
		[Tooltip("The axis around which rotation will occur.")]
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private RotateAroundAxis.RotationAxis _rotateAroundAxis = RotateAroundAxis.RotationAxis.Z;

		// Token: 0x040019ED RID: 6637
		[SerializeField]
		[Tooltip("The space in which rotation will occur.")]
		[CustomObfuscation(rename = false)]
		private Space _relativeTo = Space.Self;

		// Token: 0x040019EE RID: 6638
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Reverses the rotation direction.")]
		private bool _reverse;

		// Token: 0x02000425 RID: 1061
		public enum Speed
		{
			// Token: 0x040019F0 RID: 6640
			Stopped,
			// Token: 0x040019F1 RID: 6641
			Slow,
			// Token: 0x040019F2 RID: 6642
			Fast
		}

		// Token: 0x02000426 RID: 1062
		public enum RotationAxis
		{
			// Token: 0x040019F4 RID: 6644
			X,
			// Token: 0x040019F5 RID: 6645
			Y,
			// Token: 0x040019F6 RID: 6646
			Z
		}
	}
}

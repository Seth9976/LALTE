using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Rewired.Platforms.Custom
{
	// Token: 0x02000242 RID: 578
	public abstract class CustomInputSource : IDisposable
	{
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x0002344A File Offset: 0x0002164A
		// (set) Token: 0x060019A5 RID: 6565 RVA: 0x00023452 File Offset: 0x00021652
		public bool useApproximateMatching
		{
			get
			{
				return this.NxUpyIUMAfsmZvjBLEBqfuCQScMX;
			}
			protected set
			{
				this.NxUpyIUMAfsmZvjBLEBqfuCQScMX = value;
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060019A6 RID: 6566 RVA: 0x0007DAB0 File Offset: 0x0007BCB0
		// (remove) Token: 0x060019A7 RID: 6567 RVA: 0x0007DAE8 File Offset: 0x0007BCE8
		private event Action gcsrvEOqWmhvVkJcKQALqPjWFNQQ;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060019A8 RID: 6568 RVA: 0x0007DB20 File Offset: 0x0007BD20
		// (remove) Token: 0x060019A9 RID: 6569 RVA: 0x0007DB58 File Offset: 0x0007BD58
		private event Action DZjzjyXoKzIrzfYbXJNTDoQBvRap;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060019AA RID: 6570 RVA: 0x0002345B File Offset: 0x0002165B
		// (remove) Token: 0x060019AB RID: 6571 RVA: 0x00023464 File Offset: 0x00021664
		internal event Action HXthKcBabojwhJZinuNzYUXyTYNo
		{
			add
			{
				this.gcsrvEOqWmhvVkJcKQALqPjWFNQQ += value;
			}
			remove
			{
				this.gcsrvEOqWmhvVkJcKQALqPjWFNQQ -= value;
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x060019AC RID: 6572 RVA: 0x0002346D File Offset: 0x0002166D
		// (remove) Token: 0x060019AD RID: 6573 RVA: 0x00023476 File Offset: 0x00021676
		internal event Action aOaxiPrKWBeBhzuDASrUlKoTqAqF
		{
			add
			{
				this.DZjzjyXoKzIrzfYbXJNTDoQBvRap += value;
			}
			remove
			{
				this.DZjzjyXoKzIrzfYbXJNTDoQBvRap -= value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x0002347F File Offset: 0x0002167F
		internal InputSource wlZLrdRieZhXTiSIujorIzkcOGmQ
		{
			get
			{
				return this.lbgElRDstpGLBfPKnzuDSMRuLeIbA;
			}
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0007DB90 File Offset: 0x0007BD90
		public CustomInputSource(int A_1)
		{
			if (!Enum.IsDefined(typeof(InputSource), A_1))
			{
				Logger.LogError("Unknown InputSource (" + A_1.ToString() + ")!");
			}
			this.lbgElRDstpGLBfPKnzuDSMRuLeIbA = (InputSource)A_1;
			this.ckIuXSowsIptprTdruLvXAcQNbnA = new List<CustomInputSource.Joystick>();
			this.THriXPGxhWxFnEXQIRpUJetbyrKl = new ReadOnlyCollection<CustomInputSource.Joystick>(this.ckIuXSowsIptprTdruLvXAcQNbnA);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00023487 File Offset: 0x00021687
		public void AddJoystick(CustomInputSource.Joystick joystick)
		{
			if (joystick == null)
			{
				return;
			}
			if (this.ckIuXSowsIptprTdruLvXAcQNbnA.Contains(joystick))
			{
				Logger.LogWarning("The joystick is already in the list. Cannot add again.");
				return;
			}
			this.ckIuXSowsIptprTdruLvXAcQNbnA.Add(joystick);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x000234B2 File Offset: 0x000216B2
		public void RemoveJoystick(CustomInputSource.Joystick joystick)
		{
			if (joystick == null)
			{
				return;
			}
			if (!this.ckIuXSowsIptprTdruLvXAcQNbnA.Contains(joystick))
			{
				Logger.LogWarning("The joystick was not found in the list. Cannot remove.");
				return;
			}
			this.ckIuXSowsIptprTdruLvXAcQNbnA.Remove(joystick);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x000234DE File Offset: 0x000216DE
		public IList<CustomInputSource.Joystick> GetJoysticks()
		{
			return this.THriXPGxhWxFnEXQIRpUJetbyrKl;
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x000234E6 File Offset: 0x000216E6
		protected virtual void OnJoystickConnected()
		{
			if (this.gcsrvEOqWmhvVkJcKQALqPjWFNQQ != null)
			{
				this.gcsrvEOqWmhvVkJcKQALqPjWFNQQ.Invoke();
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x000234FB File Offset: 0x000216FB
		protected virtual void OnJoystickDisconnected()
		{
			if (this.DZjzjyXoKzIrzfYbXJNTDoQBvRap != null)
			{
				this.DZjzjyXoKzIrzfYbXJNTDoQBvRap.Invoke();
			}
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0007DC00 File Offset: 0x0007BE00
		internal CustomInputSource.Joystick[] EZKypCYZOeRqjzPDloKzjvuLbYMV()
		{
			List<CustomInputSource.Joystick> list = new List<CustomInputSource.Joystick>(this.ckIuXSowsIptprTdruLvXAcQNbnA.Count);
			for (int i = 0; i < this.ckIuXSowsIptprTdruLvXAcQNbnA.Count; i++)
			{
				CustomInputSource.Joystick joystick = this.ckIuXSowsIptprTdruLvXAcQNbnA[i];
				if (joystick != null && joystick.isConnected)
				{
					list.Add(joystick);
				}
			}
			return list.ToArray();
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x00023510 File Offset: 0x00021710
		public virtual void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0007DC5C File Offset: 0x0007BE5C
		~CustomInputSource()
		{
			this.Dispose(false);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0002351F File Offset: 0x0002171F
		protected virtual void Dispose(bool disposing)
		{
			if (this.POqOKvQRngCnqBcPVbWzFcBtBPGPA)
			{
				return;
			}
			this.POqOKvQRngCnqBcPVbWzFcBtBPGPA = true;
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060019B9 RID: 6585
		public abstract bool isReady { get; }

		// Token: 0x060019BA RID: 6586
		public abstract void Update();

		// Token: 0x04001081 RID: 4225
		private readonly InputSource lbgElRDstpGLBfPKnzuDSMRuLeIbA;

		// Token: 0x04001082 RID: 4226
		private readonly List<CustomInputSource.Joystick> ckIuXSowsIptprTdruLvXAcQNbnA;

		// Token: 0x04001083 RID: 4227
		private readonly ReadOnlyCollection<CustomInputSource.Joystick> THriXPGxhWxFnEXQIRpUJetbyrKl;

		// Token: 0x04001084 RID: 4228
		private bool NxUpyIUMAfsmZvjBLEBqfuCQScMX = true;

		// Token: 0x04001087 RID: 4231
		private bool POqOKvQRngCnqBcPVbWzFcBtBPGPA;

		// Token: 0x02000243 RID: 579
		public abstract class Controller
		{
			// Token: 0x170005AE RID: 1454
			// (get) Token: 0x060019BB RID: 6587 RVA: 0x00023533 File Offset: 0x00021733
			public string customName
			{
				get
				{
					return this._customName;
				}
			}

			// Token: 0x170005AF RID: 1455
			// (get) Token: 0x060019BC RID: 6588 RVA: 0x0002353B File Offset: 0x0002173B
			// (set) Token: 0x060019BD RID: 6589 RVA: 0x00023543 File Offset: 0x00021743
			public bool isConnected
			{
				get
				{
					return this._isConnected;
				}
				set
				{
					if (value == this._isConnected)
					{
						return;
					}
					bool isConnected = this._isConnected;
					this._isConnected = value;
				}
			}

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x060019BE RID: 6590 RVA: 0x0002355F File Offset: 0x0002175F
			public string deviceName
			{
				get
				{
					return this._deviceName;
				}
			}

			// Token: 0x060019BF RID: 6591 RVA: 0x00023567 File Offset: 0x00021767
			protected Controller(string A_1)
			{
				this._deviceName = A_1;
			}

			// Token: 0x060019C0 RID: 6592 RVA: 0x00023576 File Offset: 0x00021776
			public void Disconnect()
			{
				if (!this._isConnected)
				{
					return;
				}
				this._isConnected = false;
			}

			// Token: 0x060019C1 RID: 6593 RVA: 0x00023588 File Offset: 0x00021788
			public void Connect()
			{
				if (this._isConnected)
				{
					return;
				}
				this._isConnected = true;
			}

			// Token: 0x060019C2 RID: 6594
			public abstract void Update();

			// Token: 0x04001088 RID: 4232
			protected bool _isConnected;

			// Token: 0x04001089 RID: 4233
			protected string _deviceName;

			// Token: 0x0400108A RID: 4234
			protected string _customName;
		}

		// Token: 0x02000244 RID: 580
		public abstract class Joystick : CustomInputSource.Controller
		{
			// Token: 0x170005B1 RID: 1457
			// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0002359A File Offset: 0x0002179A
			// (set) Token: 0x060019C4 RID: 6596 RVA: 0x000235A2 File Offset: 0x000217A2
			public long? systemId
			{
				get
				{
					return this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;
				}
				protected set
				{
					this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc = value;
				}
			}

			// Token: 0x170005B2 RID: 1458
			// (get) Token: 0x060019C5 RID: 6597 RVA: 0x000235AB File Offset: 0x000217AB
			// (set) Token: 0x060019C6 RID: 6598 RVA: 0x000235B3 File Offset: 0x000217B3
			public int unityId
			{
				get
				{
					return this.oymfhKIAXGXvWtCjgDEBTdNTyWbH;
				}
				protected set
				{
					this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = value;
				}
			}

			// Token: 0x170005B3 RID: 1459
			// (get) Token: 0x060019C7 RID: 6599 RVA: 0x000235BC File Offset: 0x000217BC
			public IList<CustomInputSource.Axis> Axes
			{
				get
				{
					return this.rmqhsrVDIEQFFqeQIQyXHAPlWDRn;
				}
			}

			// Token: 0x170005B4 RID: 1460
			// (get) Token: 0x060019C8 RID: 6600 RVA: 0x000235C4 File Offset: 0x000217C4
			public IList<CustomInputSource.Button> Buttons
			{
				get
				{
					return this.eYSGyrFbYlbevaAiJYMDRKFjfJdDb;
				}
			}

			// Token: 0x170005B5 RID: 1461
			// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000235CC File Offset: 0x000217CC
			// (set) Token: 0x060019CA RID: 6602 RVA: 0x000235D4 File Offset: 0x000217D4
			public bool supportsVibration
			{
				get
				{
					return this.NXPrvLIxLbngDnYCgPfuzOYYMzPs;
				}
				set
				{
					this.NXPrvLIxLbngDnYCgPfuzOYYMzPs = value;
				}
			}

			// Token: 0x170005B6 RID: 1462
			// (get) Token: 0x060019CB RID: 6603 RVA: 0x000235DD File Offset: 0x000217DD
			// (set) Token: 0x060019CC RID: 6604 RVA: 0x000235E5 File Offset: 0x000217E5
			public Rewired.Controller.Extension extension
			{
				get
				{
					return this.pOzQHFNghsxaWYhslJtrJkCHccVH;
				}
				set
				{
					this.pOzQHFNghsxaWYhslJtrJkCHccVH = value;
				}
			}

			// Token: 0x170005B7 RID: 1463
			// (get) Token: 0x060019CD RID: 6605 RVA: 0x000235EE File Offset: 0x000217EE
			public int buttonCount
			{
				get
				{
					return this.DjYEgoNYKVFcoboLKtuOGTsAeCRX.Length;
				}
			}

			// Token: 0x170005B8 RID: 1464
			// (get) Token: 0x060019CE RID: 6606 RVA: 0x000235F8 File Offset: 0x000217F8
			public int axisCount
			{
				get
				{
					return this.fYDUBBFgLarFSKFpRbMRQqSmBLICA.Length;
				}
			}

			// Token: 0x060019CF RID: 6607 RVA: 0x0007DC8C File Offset: 0x0007BE8C
			public Joystick(string A_1, long? A_2, int A_3, int A_4, int A_5)
				: base(A_1)
			{
				if (A_4 < 0)
				{
					A_4 = 0;
				}
				if (A_5 < 0)
				{
					A_5 = 0;
				}
				this.rGqGtUBhGfYDHpMQSoLSEkEeiHCcc = A_2;
				this.oymfhKIAXGXvWtCjgDEBTdNTyWbH = A_3;
				this.fYDUBBFgLarFSKFpRbMRQqSmBLICA = new CustomInputSource.Axis[A_4];
				this.DjYEgoNYKVFcoboLKtuOGTsAeCRX = new CustomInputSource.Button[A_5];
				for (int i = 0; i < A_4; i++)
				{
					this.fYDUBBFgLarFSKFpRbMRQqSmBLICA[i] = new CustomInputSource.Axis();
				}
				for (int j = 0; j < A_5; j++)
				{
					this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[j] = new CustomInputSource.Button();
				}
				this.rmqhsrVDIEQFFqeQIQyXHAPlWDRn = new ReadOnlyCollection<CustomInputSource.Axis>(this.fYDUBBFgLarFSKFpRbMRQqSmBLICA);
				this.eYSGyrFbYlbevaAiJYMDRKFjfJdDb = new ReadOnlyCollection<CustomInputSource.Button>(this.DjYEgoNYKVFcoboLKtuOGTsAeCRX);
			}

			// Token: 0x060019D0 RID: 6608 RVA: 0x00023602 File Offset: 0x00021802
			public virtual float GetAxisValue(int index)
			{
				if (index < 0 || index >= this.fYDUBBFgLarFSKFpRbMRQqSmBLICA.Length)
				{
					return 0f;
				}
				return this.fYDUBBFgLarFSKFpRbMRQqSmBLICA[index].value;
			}

			// Token: 0x060019D1 RID: 6609 RVA: 0x00023626 File Offset: 0x00021826
			public virtual bool GetButtonValue(int index)
			{
				return index >= 0 && index < this.DjYEgoNYKVFcoboLKtuOGTsAeCRX.Length && this.DjYEgoNYKVFcoboLKtuOGTsAeCRX[index].value;
			}

			// Token: 0x0400108B RID: 4235
			private long? rGqGtUBhGfYDHpMQSoLSEkEeiHCcc;

			// Token: 0x0400108C RID: 4236
			private int oymfhKIAXGXvWtCjgDEBTdNTyWbH;

			// Token: 0x0400108D RID: 4237
			private readonly CustomInputSource.Axis[] fYDUBBFgLarFSKFpRbMRQqSmBLICA;

			// Token: 0x0400108E RID: 4238
			private readonly CustomInputSource.Button[] DjYEgoNYKVFcoboLKtuOGTsAeCRX;

			// Token: 0x0400108F RID: 4239
			private readonly ReadOnlyCollection<CustomInputSource.Axis> rmqhsrVDIEQFFqeQIQyXHAPlWDRn;

			// Token: 0x04001090 RID: 4240
			private readonly ReadOnlyCollection<CustomInputSource.Button> eYSGyrFbYlbevaAiJYMDRKFjfJdDb;

			// Token: 0x04001091 RID: 4241
			private bool NXPrvLIxLbngDnYCgPfuzOYYMzPs;

			// Token: 0x04001092 RID: 4242
			private Rewired.Controller.Extension pOzQHFNghsxaWYhslJtrJkCHccVH;
		}

		// Token: 0x02000245 RID: 581
		public abstract class Element
		{
		}

		// Token: 0x02000246 RID: 582
		public sealed class Axis : CustomInputSource.Element
		{
			// Token: 0x04001093 RID: 4243
			public float value;
		}

		// Token: 0x02000247 RID: 583
		public sealed class Button : CustomInputSource.Element
		{
			// Token: 0x04001094 RID: 4244
			public bool value;
		}
	}
}

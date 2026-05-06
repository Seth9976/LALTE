using System;
using System.Collections.Generic;
using System.ComponentModel;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x02000261 RID: 609
	[EditorBrowsable(1)]
	[Browsable(false)]
	[Serializable]
	public sealed class Player_Editor
	{
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x00023F8C File Offset: 0x0002218C
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x00023F94 File Offset: 0x00022194
		public int id
		{
			get
			{
				return this._id;
			}
			internal set
			{
				this._id = value;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00023F9D File Offset: 0x0002219D
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x00023FA5 File Offset: 0x000221A5
		public string name
		{
			get
			{
				return this._name;
			}
			internal set
			{
				this._name = value;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00023FAE File Offset: 0x000221AE
		// (set) Token: 0x06001ADE RID: 6878 RVA: 0x00023FB6 File Offset: 0x000221B6
		public string descriptiveName
		{
			get
			{
				return this._descriptiveName;
			}
			internal set
			{
				this._descriptiveName = value;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x00023FBF File Offset: 0x000221BF
		// (set) Token: 0x06001AE0 RID: 6880 RVA: 0x00023FC7 File Offset: 0x000221C7
		public bool startPlaying
		{
			get
			{
				return this._startPlaying;
			}
			internal set
			{
				this._startPlaying = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x00023FD0 File Offset: 0x000221D0
		// (set) Token: 0x06001AE2 RID: 6882 RVA: 0x00023FD8 File Offset: 0x000221D8
		public List<Player_Editor.Mapping> defaultJoystickMaps
		{
			get
			{
				return this._defaultJoystickMaps;
			}
			internal set
			{
				this._defaultJoystickMaps = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00023FE1 File Offset: 0x000221E1
		// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x00023FE9 File Offset: 0x000221E9
		public List<Player_Editor.Mapping> defaultMouseMaps
		{
			get
			{
				return this._defaultMouseMaps;
			}
			internal set
			{
				this._defaultMouseMaps = value;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00023FF2 File Offset: 0x000221F2
		// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x00023FFA File Offset: 0x000221FA
		public List<Player_Editor.Mapping> defaultKeyboardMaps
		{
			get
			{
				return this._defaultKeyboardMaps;
			}
			internal set
			{
				this._defaultKeyboardMaps = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00024003 File Offset: 0x00022203
		// (set) Token: 0x06001AE8 RID: 6888 RVA: 0x0002400B File Offset: 0x0002220B
		public List<Player_Editor.Mapping> defaultCustomControllerMaps
		{
			get
			{
				return this._defaultCustomControllerMaps;
			}
			internal set
			{
				this._defaultCustomControllerMaps = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00024014 File Offset: 0x00022214
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x0002401C File Offset: 0x0002221C
		public List<Player_Editor.CreateControllerInfo> startingCustomControllers
		{
			get
			{
				return this._startingCustomControllers;
			}
			internal set
			{
				this._startingCustomControllers = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x00024025 File Offset: 0x00022225
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x0002402D File Offset: 0x0002222D
		public bool assignMouseOnStart
		{
			get
			{
				return this._assignMouseOnStart;
			}
			internal set
			{
				this._assignMouseOnStart = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00024036 File Offset: 0x00022236
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x0002403E File Offset: 0x0002223E
		public bool assignKeyboardOnStart
		{
			get
			{
				return this._assignKeyboardOnStart;
			}
			internal set
			{
				this._assignKeyboardOnStart = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00024047 File Offset: 0x00022247
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x0002404F File Offset: 0x0002224F
		public bool excludeFromControllerAutoAssignment
		{
			get
			{
				return this._excludeFromControllerAutoAssignment;
			}
			internal set
			{
				this._excludeFromControllerAutoAssignment = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00024058 File Offset: 0x00022258
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00024060 File Offset: 0x00022260
		public Player_Editor.ControllerMapLayoutManagerSettings controllerMapLayoutManagerSettings
		{
			get
			{
				return this._controllerMapLayoutManagerSettings;
			}
			set
			{
				this._controllerMapLayoutManagerSettings = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00024069 File Offset: 0x00022269
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x00024071 File Offset: 0x00022271
		public Player_Editor.ControllerMapEnablerSettings controllerMapEnablerSettings
		{
			get
			{
				return this._controllerMapEnablerSettings;
			}
			set
			{
				this._controllerMapEnablerSettings = value;
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x000809B8 File Offset: 0x0007EBB8
		public Player_Editor()
		{
			this._defaultKeyboardMaps = new List<Player_Editor.Mapping>();
			this._defaultJoystickMaps = new List<Player_Editor.Mapping>();
			this._defaultMouseMaps = new List<Player_Editor.Mapping>();
			this._defaultCustomControllerMaps = new List<Player_Editor.Mapping>();
			this._startingCustomControllers = new List<Player_Editor.CreateControllerInfo>();
			this._excludeFromControllerAutoAssignment = false;
			this._controllerMapLayoutManagerSettings = new Player_Editor.ControllerMapLayoutManagerSettings();
			this._controllerMapEnablerSettings = new Player_Editor.ControllerMapEnablerSettings();
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x00080A28 File Offset: 0x0007EC28
		public Player_Editor(Player_Editor A_1)
		{
			this._id = A_1._id;
			this._name = A_1._name;
			this._descriptiveName = A_1._descriptiveName;
			this._startPlaying = A_1._startPlaying;
			this._defaultJoystickMaps = new List<Player_Editor.Mapping>();
			if (A_1._defaultJoystickMaps != null)
			{
				for (int i = 0; i < A_1._defaultJoystickMaps.Count; i++)
				{
					this._defaultJoystickMaps.Add(A_1._defaultJoystickMaps[i].Clone());
				}
			}
			this._defaultKeyboardMaps = new List<Player_Editor.Mapping>();
			if (A_1._defaultKeyboardMaps != null)
			{
				for (int j = 0; j < A_1._defaultKeyboardMaps.Count; j++)
				{
					this._defaultKeyboardMaps.Add(A_1._defaultKeyboardMaps[j].Clone());
				}
			}
			this._defaultMouseMaps = new List<Player_Editor.Mapping>();
			if (A_1._defaultMouseMaps != null)
			{
				for (int k = 0; k < A_1._defaultMouseMaps.Count; k++)
				{
					this._defaultMouseMaps.Add(A_1._defaultMouseMaps[k].Clone());
				}
			}
			this._defaultCustomControllerMaps = new List<Player_Editor.Mapping>();
			if (A_1._defaultCustomControllerMaps != null)
			{
				for (int l = 0; l < A_1._defaultCustomControllerMaps.Count; l++)
				{
					this._defaultCustomControllerMaps.Add(A_1._defaultCustomControllerMaps[l].Clone());
				}
			}
			this._startingCustomControllers = new List<Player_Editor.CreateControllerInfo>();
			if (A_1._startingCustomControllers != null)
			{
				for (int m = 0; m < A_1._startingCustomControllers.Count; m++)
				{
					this._startingCustomControllers.Add(new Player_Editor.CreateControllerInfo(A_1._startingCustomControllers[m]));
				}
			}
			this._controllerMapLayoutManagerSettings = MiscTools.DeepClone<Player_Editor.ControllerMapLayoutManagerSettings>(A_1._controllerMapLayoutManagerSettings) ?? new Player_Editor.ControllerMapLayoutManagerSettings();
			this._controllerMapEnablerSettings = MiscTools.DeepClone<Player_Editor.ControllerMapEnablerSettings>(A_1._controllerMapEnablerSettings) ?? new Player_Editor.ControllerMapEnablerSettings();
			this._assignMouseOnStart = A_1._assignMouseOnStart;
			this._assignKeyboardOnStart = A_1._assignKeyboardOnStart;
			this._excludeFromControllerAutoAssignment = A_1._excludeFromControllerAutoAssignment;
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0002407A File Offset: 0x0002227A
		public Player_Editor Clone()
		{
			return new Player_Editor(this);
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00080C28 File Offset: 0x0007EE28
		internal bbMuRPYWjKCvjepVeNbEOzLQMFvp kbojyeETnnbbUABnnhvXGWjZRhAE()
		{
			fXytzGLnGwrJspIfBSYixpOzHpCt[] array = null;
			if (this._defaultJoystickMaps != null)
			{
				array = new fXytzGLnGwrJspIfBSYixpOzHpCt[this._defaultJoystickMaps.Count];
				for (int i = 0; i < this._defaultJoystickMaps.Count; i++)
				{
					array[i] = this._defaultJoystickMaps[i].wrqtTMHkPuLYVGnwaqWXBkaBArBq();
				}
			}
			fXytzGLnGwrJspIfBSYixpOzHpCt[] array2 = null;
			if (this._defaultKeyboardMaps != null)
			{
				array2 = new fXytzGLnGwrJspIfBSYixpOzHpCt[this._defaultKeyboardMaps.Count];
				for (int j = 0; j < this._defaultKeyboardMaps.Count; j++)
				{
					array2[j] = this._defaultKeyboardMaps[j].wrqtTMHkPuLYVGnwaqWXBkaBArBq();
				}
			}
			fXytzGLnGwrJspIfBSYixpOzHpCt[] array3 = null;
			if (this._defaultMouseMaps != null)
			{
				array3 = new fXytzGLnGwrJspIfBSYixpOzHpCt[this._defaultMouseMaps.Count];
				for (int k = 0; k < this._defaultMouseMaps.Count; k++)
				{
					array3[k] = this._defaultMouseMaps[k].wrqtTMHkPuLYVGnwaqWXBkaBArBq();
				}
			}
			fXytzGLnGwrJspIfBSYixpOzHpCt[] array4 = null;
			if (this._defaultCustomControllerMaps != null)
			{
				array4 = new fXytzGLnGwrJspIfBSYixpOzHpCt[this._defaultCustomControllerMaps.Count];
				for (int l = 0; l < this._defaultCustomControllerMaps.Count; l++)
				{
					array4[l] = this._defaultCustomControllerMaps[l].wrqtTMHkPuLYVGnwaqWXBkaBArBq();
				}
			}
			return new bbMuRPYWjKCvjepVeNbEOzLQMFvp(array, array2, array3, array4);
		}

		// Token: 0x04001159 RID: 4441
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _id;

		// Token: 0x0400115A RID: 4442
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _name;

		// Token: 0x0400115B RID: 4443
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _descriptiveName;

		// Token: 0x0400115C RID: 4444
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _startPlaying;

		// Token: 0x0400115D RID: 4445
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private List<Player_Editor.Mapping> _defaultJoystickMaps;

		// Token: 0x0400115E RID: 4446
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<Player_Editor.Mapping> _defaultMouseMaps;

		// Token: 0x0400115F RID: 4447
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<Player_Editor.Mapping> _defaultKeyboardMaps;

		// Token: 0x04001160 RID: 4448
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<Player_Editor.Mapping> _defaultCustomControllerMaps;

		// Token: 0x04001161 RID: 4449
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private List<Player_Editor.CreateControllerInfo> _startingCustomControllers;

		// Token: 0x04001162 RID: 4450
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _assignMouseOnStart;

		// Token: 0x04001163 RID: 4451
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _assignKeyboardOnStart = true;

		// Token: 0x04001164 RID: 4452
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private bool _excludeFromControllerAutoAssignment;

		// Token: 0x04001165 RID: 4453
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private Player_Editor.ControllerMapLayoutManagerSettings _controllerMapLayoutManagerSettings;

		// Token: 0x04001166 RID: 4454
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private Player_Editor.ControllerMapEnablerSettings _controllerMapEnablerSettings;

		// Token: 0x02000262 RID: 610
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class Mapping
		{
			// Token: 0x170005DC RID: 1500
			// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00024082 File Offset: 0x00022282
			// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0002408A File Offset: 0x0002228A
			public int categoryId
			{
				get
				{
					return this._categoryId;
				}
				internal set
				{
					this._categoryId = value;
				}
			}

			// Token: 0x170005DD RID: 1501
			// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00024093 File Offset: 0x00022293
			// (set) Token: 0x06001AFC RID: 6908 RVA: 0x0002409B File Offset: 0x0002229B
			public int layoutId
			{
				get
				{
					return this._layoutId;
				}
				internal set
				{
					this._layoutId = value;
				}
			}

			// Token: 0x170005DE RID: 1502
			// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000240A4 File Offset: 0x000222A4
			// (set) Token: 0x06001AFE RID: 6910 RVA: 0x000240AC File Offset: 0x000222AC
			public bool enabled
			{
				get
				{
					return this._enabled;
				}
				internal set
				{
					this._enabled = value;
				}
			}

			// Token: 0x06001AFF RID: 6911 RVA: 0x000240B5 File Offset: 0x000222B5
			public Mapping()
			{
				this.Clear();
			}

			// Token: 0x06001B00 RID: 6912 RVA: 0x000240C3 File Offset: 0x000222C3
			public Mapping(bool A_1, int A_2, int A_3)
			{
				this._enabled = A_1;
				this._categoryId = A_2;
				this._layoutId = A_3;
			}

			// Token: 0x06001B01 RID: 6913 RVA: 0x000240E0 File Offset: 0x000222E0
			public void Clear()
			{
				this._categoryId = 0;
				this._layoutId = 0;
				this._enabled = true;
			}

			// Token: 0x06001B02 RID: 6914 RVA: 0x000240F7 File Offset: 0x000222F7
			public Player_Editor.Mapping Clone()
			{
				return new Player_Editor.Mapping(this._enabled, this._categoryId, this._layoutId);
			}

			// Token: 0x06001B03 RID: 6915 RVA: 0x00024110 File Offset: 0x00022310
			internal fXytzGLnGwrJspIfBSYixpOzHpCt wrqtTMHkPuLYVGnwaqWXBkaBArBq()
			{
				return new fXytzGLnGwrJspIfBSYixpOzHpCt(this._categoryId, this._layoutId, this._enabled);
			}

			// Token: 0x04001167 RID: 4455
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private bool _enabled;

			// Token: 0x04001168 RID: 4456
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private int _categoryId;

			// Token: 0x04001169 RID: 4457
			[SerializeField]
			[CustomObfuscation(rename = false)]
			private int _layoutId;
		}

		// Token: 0x02000263 RID: 611
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class ControllerMapLayoutManagerSettings : IDeepCloneable
		{
			// Token: 0x170005DF RID: 1503
			// (get) Token: 0x06001B04 RID: 6916 RVA: 0x00024129 File Offset: 0x00022329
			// (set) Token: 0x06001B05 RID: 6917 RVA: 0x00024131 File Offset: 0x00022331
			public bool enabled
			{
				get
				{
					return this._enabled;
				}
				set
				{
					this._enabled = value;
				}
			}

			// Token: 0x170005E0 RID: 1504
			// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0002413A File Offset: 0x0002233A
			// (set) Token: 0x06001B07 RID: 6919 RVA: 0x00024142 File Offset: 0x00022342
			public bool loadFromUserDataStore
			{
				get
				{
					return this._loadFromUserDataStore;
				}
				set
				{
					this._loadFromUserDataStore = value;
				}
			}

			// Token: 0x170005E1 RID: 1505
			// (get) Token: 0x06001B08 RID: 6920 RVA: 0x0002414B File Offset: 0x0002234B
			// (set) Token: 0x06001B09 RID: 6921 RVA: 0x00080D6C File Offset: 0x0007EF6C
			public List<Player_Editor.RuleSetMapping> ruleSets
			{
				get
				{
					return this._ruleSets;
				}
				set
				{
					this._ruleSets = value ?? (this._ruleSets = new List<Player_Editor.RuleSetMapping>());
				}
			}

			// Token: 0x06001B0A RID: 6922 RVA: 0x00024153 File Offset: 0x00022353
			public ControllerMapLayoutManagerSettings()
			{
				this._ruleSets = new List<Player_Editor.RuleSetMapping>();
				this._enabled = true;
				this._loadFromUserDataStore = true;
			}

			// Token: 0x06001B0B RID: 6923 RVA: 0x00080D94 File Offset: 0x0007EF94
			public ControllerMapLayoutManagerSettings(Player_Editor.ControllerMapLayoutManagerSettings A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._enabled = A_1._enabled;
				this._loadFromUserDataStore = A_1._loadFromUserDataStore;
				this._ruleSets = MiscTools.DeepClone<Player_Editor.RuleSetMapping>(A_1._ruleSets) ?? new List<Player_Editor.RuleSetMapping>();
			}

			// Token: 0x06001B0C RID: 6924 RVA: 0x00024182 File Offset: 0x00022382
			internal ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA zAwAtaSXJDjPOBiUoKggHhsGIkXDb()
			{
				return new ControllerMapLayoutManager.nOtansuTQNETpiIAFLyWZtWaFGBxA(this._enabled, this._loadFromUserDataStore, this.kOpvKpEVOgHqpAYarrjfhXgAwqfo());
			}

			// Token: 0x06001B0D RID: 6925 RVA: 0x00080DF8 File Offset: 0x0007EFF8
			private qYZGSNhzhfHBsaddbKpVGUusyOYD[] kOpvKpEVOgHqpAYarrjfhXgAwqfo()
			{
				List<qYZGSNhzhfHBsaddbKpVGUusyOYD> list = new List<qYZGSNhzhfHBsaddbKpVGUusyOYD>();
				int num = ((this._ruleSets != null) ? this._ruleSets.Count : 0);
				for (int i = 0; i < num; i++)
				{
					if (this._ruleSets[i] != null)
					{
						list.Add(this._ruleSets[i].RKcRzYpeRiOrQfliXEMKyEdYAamN());
					}
				}
				return list.ToArray();
			}

			// Token: 0x06001B0E RID: 6926 RVA: 0x0002419B File Offset: 0x0002239B
			object IDeepCloneable.DeepClone()
			{
				return new Player_Editor.ControllerMapLayoutManagerSettings(this);
			}

			// Token: 0x0400116A RID: 4458
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private bool _enabled = true;

			// Token: 0x0400116B RID: 4459
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private bool _loadFromUserDataStore = true;

			// Token: 0x0400116C RID: 4460
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private List<Player_Editor.RuleSetMapping> _ruleSets;
		}

		// Token: 0x02000264 RID: 612
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class ControllerMapEnablerSettings : IDeepCloneable
		{
			// Token: 0x170005E2 RID: 1506
			// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000241A3 File Offset: 0x000223A3
			// (set) Token: 0x06001B10 RID: 6928 RVA: 0x000241AB File Offset: 0x000223AB
			public bool enabled
			{
				get
				{
					return this._enabled;
				}
				set
				{
					this._enabled = value;
				}
			}

			// Token: 0x170005E3 RID: 1507
			// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000241B4 File Offset: 0x000223B4
			// (set) Token: 0x06001B12 RID: 6930 RVA: 0x00080E5C File Offset: 0x0007F05C
			public List<Player_Editor.RuleSetMapping> ruleSets
			{
				get
				{
					return this._ruleSets;
				}
				set
				{
					this._ruleSets = value ?? (this._ruleSets = new List<Player_Editor.RuleSetMapping>());
				}
			}

			// Token: 0x06001B13 RID: 6931 RVA: 0x000241BC File Offset: 0x000223BC
			public ControllerMapEnablerSettings()
			{
				this._ruleSets = new List<Player_Editor.RuleSetMapping>();
				this._enabled = true;
			}

			// Token: 0x06001B14 RID: 6932 RVA: 0x00080E84 File Offset: 0x0007F084
			public ControllerMapEnablerSettings(Player_Editor.ControllerMapEnablerSettings A_1)
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._enabled = A_1._enabled;
				this._ruleSets = MiscTools.DeepClone<Player_Editor.RuleSetMapping>(A_1._ruleSets) ?? new List<Player_Editor.RuleSetMapping>();
			}

			// Token: 0x06001B15 RID: 6933 RVA: 0x000241DD File Offset: 0x000223DD
			internal ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp zAwAtaSXJDjPOBiUoKggHhsGIkXDb()
			{
				return new ControllerMapEnabler.lrBwLqLFedzNwAsPkFqzHmQVXoDp(this._enabled, this.kOpvKpEVOgHqpAYarrjfhXgAwqfo());
			}

			// Token: 0x06001B16 RID: 6934 RVA: 0x00080ED4 File Offset: 0x0007F0D4
			private qYZGSNhzhfHBsaddbKpVGUusyOYD[] kOpvKpEVOgHqpAYarrjfhXgAwqfo()
			{
				List<qYZGSNhzhfHBsaddbKpVGUusyOYD> list = new List<qYZGSNhzhfHBsaddbKpVGUusyOYD>();
				int num = ((this._ruleSets != null) ? this._ruleSets.Count : 0);
				for (int i = 0; i < num; i++)
				{
					if (this._ruleSets[i] != null)
					{
						list.Add(this._ruleSets[i].RKcRzYpeRiOrQfliXEMKyEdYAamN());
					}
				}
				return list.ToArray();
			}

			// Token: 0x06001B17 RID: 6935 RVA: 0x000241F0 File Offset: 0x000223F0
			object IDeepCloneable.DeepClone()
			{
				return new Player_Editor.ControllerMapEnablerSettings(this);
			}

			// Token: 0x0400116D RID: 4461
			[SerializeField]
			[CustomObfuscation(rename = false)]
			private bool _enabled = true;

			// Token: 0x0400116E RID: 4462
			[SerializeField]
			[CustomObfuscation(rename = false)]
			private List<Player_Editor.RuleSetMapping> _ruleSets;
		}

		// Token: 0x02000265 RID: 613
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class RuleSetMapping : IDeepCloneable
		{
			// Token: 0x170005E4 RID: 1508
			// (get) Token: 0x06001B18 RID: 6936 RVA: 0x000241F8 File Offset: 0x000223F8
			// (set) Token: 0x06001B19 RID: 6937 RVA: 0x00024200 File Offset: 0x00022400
			public int id
			{
				get
				{
					return this._id;
				}
				internal set
				{
					this._id = value;
				}
			}

			// Token: 0x170005E5 RID: 1509
			// (get) Token: 0x06001B1A RID: 6938 RVA: 0x00024209 File Offset: 0x00022409
			// (set) Token: 0x06001B1B RID: 6939 RVA: 0x00024211 File Offset: 0x00022411
			public bool enabled
			{
				get
				{
					return this._enabled;
				}
				internal set
				{
					this._enabled = value;
				}
			}

			// Token: 0x06001B1C RID: 6940 RVA: 0x0002421A File Offset: 0x0002241A
			public RuleSetMapping()
			{
				this.Clear();
			}

			// Token: 0x06001B1D RID: 6941 RVA: 0x00024228 File Offset: 0x00022428
			public RuleSetMapping(Player_Editor.RuleSetMapping A_1)
				: this()
			{
				if (A_1 == null)
				{
					throw new ArgumentNullException("source");
				}
				this._enabled = A_1._enabled;
				this._id = A_1._id;
			}

			// Token: 0x06001B1E RID: 6942 RVA: 0x00024256 File Offset: 0x00022456
			public RuleSetMapping(bool A_1, int A_2)
			{
				this._enabled = A_1;
				this._id = A_2;
			}

			// Token: 0x06001B1F RID: 6943 RVA: 0x0002426C File Offset: 0x0002246C
			public void Clear()
			{
				this._id = 0;
				this._enabled = true;
			}

			// Token: 0x06001B20 RID: 6944 RVA: 0x0002427C File Offset: 0x0002247C
			public Player_Editor.RuleSetMapping Clone()
			{
				return new Player_Editor.RuleSetMapping(this._enabled, this._id);
			}

			// Token: 0x06001B21 RID: 6945 RVA: 0x0002428F File Offset: 0x0002248F
			internal qYZGSNhzhfHBsaddbKpVGUusyOYD RKcRzYpeRiOrQfliXEMKyEdYAamN()
			{
				return new qYZGSNhzhfHBsaddbKpVGUusyOYD(this._id, this._enabled);
			}

			// Token: 0x06001B22 RID: 6946 RVA: 0x000242A2 File Offset: 0x000224A2
			object IDeepCloneable.DeepClone()
			{
				return new Player_Editor.RuleSetMapping(this);
			}

			// Token: 0x0400116F RID: 4463
			[SerializeField]
			[CustomObfuscation(rename = false)]
			private bool _enabled;

			// Token: 0x04001170 RID: 4464
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private int _id;
		}

		// Token: 0x02000266 RID: 614
		[EditorBrowsable(1)]
		[Browsable(false)]
		[Serializable]
		public sealed class CreateControllerInfo
		{
			// Token: 0x170005E6 RID: 1510
			// (get) Token: 0x06001B23 RID: 6947 RVA: 0x000242AA File Offset: 0x000224AA
			// (set) Token: 0x06001B24 RID: 6948 RVA: 0x000242B2 File Offset: 0x000224B2
			public int sourceId
			{
				get
				{
					return this._sourceId;
				}
				internal set
				{
					this._sourceId = value;
				}
			}

			// Token: 0x170005E7 RID: 1511
			// (get) Token: 0x06001B25 RID: 6949 RVA: 0x000242BB File Offset: 0x000224BB
			// (set) Token: 0x06001B26 RID: 6950 RVA: 0x000242C3 File Offset: 0x000224C3
			public string tag
			{
				get
				{
					return this._tag;
				}
				internal set
				{
					this._tag = value;
				}
			}

			// Token: 0x06001B27 RID: 6951 RVA: 0x0001212C File Offset: 0x0001032C
			public CreateControllerInfo()
			{
			}

			// Token: 0x06001B28 RID: 6952 RVA: 0x000242CC File Offset: 0x000224CC
			public CreateControllerInfo(int A_1, string A_2)
			{
				this._sourceId = A_1;
				this._tag = A_2;
			}

			// Token: 0x06001B29 RID: 6953 RVA: 0x000242E2 File Offset: 0x000224E2
			public CreateControllerInfo(Player_Editor.CreateControllerInfo A_1)
			{
				this._sourceId = A_1._sourceId;
				this._tag = A_1._tag;
			}

			// Token: 0x04001171 RID: 4465
			[CustomObfuscation(rename = false)]
			[SerializeField]
			private int _sourceId;

			// Token: 0x04001172 RID: 4466
			[SerializeField]
			[CustomObfuscation(rename = false)]
			private string _tag;
		}
	}
}

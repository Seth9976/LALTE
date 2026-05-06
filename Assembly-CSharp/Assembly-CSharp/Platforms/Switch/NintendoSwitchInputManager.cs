using System;
using System.Collections.Generic;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Platforms.Switch
{
	// Token: 0x020001C1 RID: 449
	[AddComponentMenu("Rewired/Nintendo Switch Input Manager")]
	[RequireComponent(typeof(InputManager))]
	public sealed class NintendoSwitchInputManager : MonoBehaviour, IExternalInputManager
	{
		// Token: 0x06001917 RID: 6423 RVA: 0x000D9DF5 File Offset: 0x000D7FF5
		object IExternalInputManager.Initialize(Platform platform, object configVars)
		{
			return null;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000D9DF8 File Offset: 0x000D7FF8
		void IExternalInputManager.Deinitialize()
		{
		}

		// Token: 0x04001E6C RID: 7788
		[SerializeField]
		private NintendoSwitchInputManager.UserData _userData = new NintendoSwitchInputManager.UserData();

		// Token: 0x020004C2 RID: 1218
		[Serializable]
		private class UserData : IKeyedData<int>
		{
			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x060020DF RID: 8415 RVA: 0x000FAFED File Offset: 0x000F91ED
			// (set) Token: 0x060020E0 RID: 8416 RVA: 0x000FAFF5 File Offset: 0x000F91F5
			public int allowedNpadStyles
			{
				get
				{
					return this._allowedNpadStyles;
				}
				set
				{
					this._allowedNpadStyles = value;
				}
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000FAFFE File Offset: 0x000F91FE
			// (set) Token: 0x060020E2 RID: 8418 RVA: 0x000FB006 File Offset: 0x000F9206
			public int joyConGripStyle
			{
				get
				{
					return this._joyConGripStyle;
				}
				set
				{
					this._joyConGripStyle = value;
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x060020E3 RID: 8419 RVA: 0x000FB00F File Offset: 0x000F920F
			// (set) Token: 0x060020E4 RID: 8420 RVA: 0x000FB017 File Offset: 0x000F9217
			public bool adjustIMUsForGripStyle
			{
				get
				{
					return this._adjustIMUsForGripStyle;
				}
				set
				{
					this._adjustIMUsForGripStyle = value;
				}
			}

			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x060020E5 RID: 8421 RVA: 0x000FB020 File Offset: 0x000F9220
			// (set) Token: 0x060020E6 RID: 8422 RVA: 0x000FB028 File Offset: 0x000F9228
			public int handheldActivationMode
			{
				get
				{
					return this._handheldActivationMode;
				}
				set
				{
					this._handheldActivationMode = value;
				}
			}

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x060020E7 RID: 8423 RVA: 0x000FB031 File Offset: 0x000F9231
			// (set) Token: 0x060020E8 RID: 8424 RVA: 0x000FB039 File Offset: 0x000F9239
			public bool assignJoysticksByNpadId
			{
				get
				{
					return this._assignJoysticksByNpadId;
				}
				set
				{
					this._assignJoysticksByNpadId = value;
				}
			}

			// Token: 0x170002A7 RID: 679
			// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000FB042 File Offset: 0x000F9242
			// (set) Token: 0x060020EA RID: 8426 RVA: 0x000FB04A File Offset: 0x000F924A
			public bool useVibrationThread
			{
				get
				{
					return this._useVibrationThread;
				}
				set
				{
					this._useVibrationThread = value;
				}
			}

			// Token: 0x170002A8 RID: 680
			// (get) Token: 0x060020EB RID: 8427 RVA: 0x000FB053 File Offset: 0x000F9253
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo1
			{
				get
				{
					return this._npadNo1;
				}
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x060020EC RID: 8428 RVA: 0x000FB05B File Offset: 0x000F925B
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo2
			{
				get
				{
					return this._npadNo2;
				}
			}

			// Token: 0x170002AA RID: 682
			// (get) Token: 0x060020ED RID: 8429 RVA: 0x000FB063 File Offset: 0x000F9263
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo3
			{
				get
				{
					return this._npadNo3;
				}
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x060020EE RID: 8430 RVA: 0x000FB06B File Offset: 0x000F926B
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo4
			{
				get
				{
					return this._npadNo4;
				}
			}

			// Token: 0x170002AC RID: 684
			// (get) Token: 0x060020EF RID: 8431 RVA: 0x000FB073 File Offset: 0x000F9273
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo5
			{
				get
				{
					return this._npadNo5;
				}
			}

			// Token: 0x170002AD RID: 685
			// (get) Token: 0x060020F0 RID: 8432 RVA: 0x000FB07B File Offset: 0x000F927B
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo6
			{
				get
				{
					return this._npadNo6;
				}
			}

			// Token: 0x170002AE RID: 686
			// (get) Token: 0x060020F1 RID: 8433 RVA: 0x000FB083 File Offset: 0x000F9283
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo7
			{
				get
				{
					return this._npadNo7;
				}
			}

			// Token: 0x170002AF RID: 687
			// (get) Token: 0x060020F2 RID: 8434 RVA: 0x000FB08B File Offset: 0x000F928B
			private NintendoSwitchInputManager.NpadSettings_Internal npadNo8
			{
				get
				{
					return this._npadNo8;
				}
			}

			// Token: 0x170002B0 RID: 688
			// (get) Token: 0x060020F3 RID: 8435 RVA: 0x000FB093 File Offset: 0x000F9293
			private NintendoSwitchInputManager.NpadSettings_Internal npadHandheld
			{
				get
				{
					return this._npadHandheld;
				}
			}

			// Token: 0x170002B1 RID: 689
			// (get) Token: 0x060020F4 RID: 8436 RVA: 0x000FB09B File Offset: 0x000F929B
			public NintendoSwitchInputManager.DebugPadSettings_Internal debugPad
			{
				get
				{
					return this._debugPad;
				}
			}

			// Token: 0x170002B2 RID: 690
			// (get) Token: 0x060020F5 RID: 8437 RVA: 0x000FB0A4 File Offset: 0x000F92A4
			private Dictionary<int, object[]> delegates
			{
				get
				{
					if (this.__delegates != null)
					{
						return this.__delegates;
					}
					Dictionary<int, object[]> dictionary = new Dictionary<int, object[]>();
					dictionary.Add(0, new object[]
					{
						new Func<int>(() => this.allowedNpadStyles),
						new Action<int>(delegate(int x)
						{
							this.allowedNpadStyles = x;
						})
					});
					dictionary.Add(1, new object[]
					{
						new Func<int>(() => this.joyConGripStyle),
						new Action<int>(delegate(int x)
						{
							this.joyConGripStyle = x;
						})
					});
					dictionary.Add(2, new object[]
					{
						new Func<bool>(() => this.adjustIMUsForGripStyle),
						new Action<bool>(delegate(bool x)
						{
							this.adjustIMUsForGripStyle = x;
						})
					});
					dictionary.Add(3, new object[]
					{
						new Func<int>(() => this.handheldActivationMode),
						new Action<int>(delegate(int x)
						{
							this.handheldActivationMode = x;
						})
					});
					dictionary.Add(4, new object[]
					{
						new Func<bool>(() => this.assignJoysticksByNpadId),
						new Action<bool>(delegate(bool x)
						{
							this.assignJoysticksByNpadId = x;
						})
					});
					Dictionary<int, object[]> dictionary2 = dictionary;
					int num = 5;
					object[] array = new object[2];
					array[0] = new Func<object>(() => this.npadNo1);
					dictionary2.Add(num, array);
					Dictionary<int, object[]> dictionary3 = dictionary;
					int num2 = 6;
					object[] array2 = new object[2];
					array2[0] = new Func<object>(() => this.npadNo2);
					dictionary3.Add(num2, array2);
					Dictionary<int, object[]> dictionary4 = dictionary;
					int num3 = 7;
					object[] array3 = new object[2];
					array3[0] = new Func<object>(() => this.npadNo3);
					dictionary4.Add(num3, array3);
					Dictionary<int, object[]> dictionary5 = dictionary;
					int num4 = 8;
					object[] array4 = new object[2];
					array4[0] = new Func<object>(() => this.npadNo4);
					dictionary5.Add(num4, array4);
					Dictionary<int, object[]> dictionary6 = dictionary;
					int num5 = 9;
					object[] array5 = new object[2];
					array5[0] = new Func<object>(() => this.npadNo5);
					dictionary6.Add(num5, array5);
					Dictionary<int, object[]> dictionary7 = dictionary;
					int num6 = 10;
					object[] array6 = new object[2];
					array6[0] = new Func<object>(() => this.npadNo6);
					dictionary7.Add(num6, array6);
					Dictionary<int, object[]> dictionary8 = dictionary;
					int num7 = 11;
					object[] array7 = new object[2];
					array7[0] = new Func<object>(() => this.npadNo7);
					dictionary8.Add(num7, array7);
					Dictionary<int, object[]> dictionary9 = dictionary;
					int num8 = 12;
					object[] array8 = new object[2];
					array8[0] = new Func<object>(() => this.npadNo8);
					dictionary9.Add(num8, array8);
					Dictionary<int, object[]> dictionary10 = dictionary;
					int num9 = 13;
					object[] array9 = new object[2];
					array9[0] = new Func<object>(() => this.npadHandheld);
					dictionary10.Add(num9, array9);
					Dictionary<int, object[]> dictionary11 = dictionary;
					int num10 = 14;
					object[] array10 = new object[2];
					array10[0] = new Func<object>(() => this.debugPad);
					dictionary11.Add(num10, array10);
					dictionary.Add(15, new object[]
					{
						new Func<bool>(() => this.useVibrationThread),
						new Action<bool>(delegate(bool x)
						{
							this.useVibrationThread = x;
						})
					});
					return this.__delegates = dictionary;
				}
			}

			// Token: 0x060020F6 RID: 8438 RVA: 0x000FB2F4 File Offset: 0x000F94F4
			bool IKeyedData<int>.TryGetValue<T>(int key, out T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					value = default(T);
					return false;
				}
				Func<T> func = array[0] as Func<T>;
				if (func == null)
				{
					value = default(T);
					return false;
				}
				value = func();
				return true;
			}

			// Token: 0x060020F7 RID: 8439 RVA: 0x000FB33C File Offset: 0x000F953C
			bool IKeyedData<int>.TrySetValue<T>(int key, T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					return false;
				}
				Action<T> action = array[1] as Action<T>;
				if (action == null)
				{
					return false;
				}
				action(value);
				return true;
			}

			// Token: 0x04002E2D RID: 11821
			[SerializeField]
			private int _allowedNpadStyles = -1;

			// Token: 0x04002E2E RID: 11822
			[SerializeField]
			private int _joyConGripStyle = 1;

			// Token: 0x04002E2F RID: 11823
			[SerializeField]
			private bool _adjustIMUsForGripStyle = true;

			// Token: 0x04002E30 RID: 11824
			[SerializeField]
			private int _handheldActivationMode;

			// Token: 0x04002E31 RID: 11825
			[SerializeField]
			private bool _assignJoysticksByNpadId = true;

			// Token: 0x04002E32 RID: 11826
			[SerializeField]
			private bool _useVibrationThread = true;

			// Token: 0x04002E33 RID: 11827
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo1 = new NintendoSwitchInputManager.NpadSettings_Internal(0);

			// Token: 0x04002E34 RID: 11828
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo2 = new NintendoSwitchInputManager.NpadSettings_Internal(1);

			// Token: 0x04002E35 RID: 11829
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo3 = new NintendoSwitchInputManager.NpadSettings_Internal(2);

			// Token: 0x04002E36 RID: 11830
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo4 = new NintendoSwitchInputManager.NpadSettings_Internal(3);

			// Token: 0x04002E37 RID: 11831
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo5 = new NintendoSwitchInputManager.NpadSettings_Internal(4);

			// Token: 0x04002E38 RID: 11832
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo6 = new NintendoSwitchInputManager.NpadSettings_Internal(5);

			// Token: 0x04002E39 RID: 11833
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo7 = new NintendoSwitchInputManager.NpadSettings_Internal(6);

			// Token: 0x04002E3A RID: 11834
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadNo8 = new NintendoSwitchInputManager.NpadSettings_Internal(7);

			// Token: 0x04002E3B RID: 11835
			[SerializeField]
			private NintendoSwitchInputManager.NpadSettings_Internal _npadHandheld = new NintendoSwitchInputManager.NpadSettings_Internal(0);

			// Token: 0x04002E3C RID: 11836
			[SerializeField]
			private NintendoSwitchInputManager.DebugPadSettings_Internal _debugPad = new NintendoSwitchInputManager.DebugPadSettings_Internal(0);

			// Token: 0x04002E3D RID: 11837
			private Dictionary<int, object[]> __delegates;
		}

		// Token: 0x020004C3 RID: 1219
		[Serializable]
		private sealed class NpadSettings_Internal : IKeyedData<int>
		{
			// Token: 0x170002B3 RID: 691
			// (get) Token: 0x0600210F RID: 8463 RVA: 0x000FB4D8 File Offset: 0x000F96D8
			// (set) Token: 0x06002110 RID: 8464 RVA: 0x000FB4E0 File Offset: 0x000F96E0
			private bool isAllowed
			{
				get
				{
					return this._isAllowed;
				}
				set
				{
					this._isAllowed = value;
				}
			}

			// Token: 0x170002B4 RID: 692
			// (get) Token: 0x06002111 RID: 8465 RVA: 0x000FB4E9 File Offset: 0x000F96E9
			// (set) Token: 0x06002112 RID: 8466 RVA: 0x000FB4F1 File Offset: 0x000F96F1
			private int rewiredPlayerId
			{
				get
				{
					return this._rewiredPlayerId;
				}
				set
				{
					this._rewiredPlayerId = value;
				}
			}

			// Token: 0x170002B5 RID: 693
			// (get) Token: 0x06002113 RID: 8467 RVA: 0x000FB4FA File Offset: 0x000F96FA
			// (set) Token: 0x06002114 RID: 8468 RVA: 0x000FB502 File Offset: 0x000F9702
			private int joyConAssignmentMode
			{
				get
				{
					return this._joyConAssignmentMode;
				}
				set
				{
					this._joyConAssignmentMode = value;
				}
			}

			// Token: 0x06002115 RID: 8469 RVA: 0x000FB50B File Offset: 0x000F970B
			internal NpadSettings_Internal(int playerId)
			{
				this._rewiredPlayerId = playerId;
			}

			// Token: 0x170002B6 RID: 694
			// (get) Token: 0x06002116 RID: 8470 RVA: 0x000FB528 File Offset: 0x000F9728
			private Dictionary<int, object[]> delegates
			{
				get
				{
					if (this.__delegates != null)
					{
						return this.__delegates;
					}
					return this.__delegates = new Dictionary<int, object[]>
					{
						{
							0,
							new object[]
							{
								new Func<bool>(() => this.isAllowed),
								new Action<bool>(delegate(bool x)
								{
									this.isAllowed = x;
								})
							}
						},
						{
							1,
							new object[]
							{
								new Func<int>(() => this.rewiredPlayerId),
								new Action<int>(delegate(int x)
								{
									this.rewiredPlayerId = x;
								})
							}
						},
						{
							2,
							new object[]
							{
								new Func<int>(() => this.joyConAssignmentMode),
								new Action<int>(delegate(int x)
								{
									this.joyConAssignmentMode = x;
								})
							}
						}
					};
				}
			}

			// Token: 0x06002117 RID: 8471 RVA: 0x000FB5D8 File Offset: 0x000F97D8
			bool IKeyedData<int>.TryGetValue<T>(int key, out T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					value = default(T);
					return false;
				}
				Func<T> func = array[0] as Func<T>;
				if (func == null)
				{
					value = default(T);
					return false;
				}
				value = func();
				return true;
			}

			// Token: 0x06002118 RID: 8472 RVA: 0x000FB620 File Offset: 0x000F9820
			bool IKeyedData<int>.TrySetValue<T>(int key, T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					return false;
				}
				Action<T> action = array[1] as Action<T>;
				if (action == null)
				{
					return false;
				}
				action(value);
				return true;
			}

			// Token: 0x04002E3E RID: 11838
			[Tooltip("Determines whether this Npad id is allowed to be used by the system.")]
			[SerializeField]
			private bool _isAllowed = true;

			// Token: 0x04002E3F RID: 11839
			[Tooltip("The Rewired Player Id assigned to this Npad id.")]
			[SerializeField]
			private int _rewiredPlayerId;

			// Token: 0x04002E40 RID: 11840
			[Tooltip("Determines how Joy-Cons should be handled.\n\nUnmodified: Joy-Con assignment mode will be left at the system default.\nDual: Joy-Cons pairs are handled as a single controller.\nSingle: Joy-Cons are handled as individual controllers.")]
			[SerializeField]
			private int _joyConAssignmentMode = -1;

			// Token: 0x04002E41 RID: 11841
			private Dictionary<int, object[]> __delegates;
		}

		// Token: 0x020004C4 RID: 1220
		[Serializable]
		private sealed class DebugPadSettings_Internal : IKeyedData<int>
		{
			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x0600211F RID: 8479 RVA: 0x000FB688 File Offset: 0x000F9888
			// (set) Token: 0x06002120 RID: 8480 RVA: 0x000FB690 File Offset: 0x000F9890
			private int rewiredPlayerId
			{
				get
				{
					return this._rewiredPlayerId;
				}
				set
				{
					this._rewiredPlayerId = value;
				}
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x06002121 RID: 8481 RVA: 0x000FB699 File Offset: 0x000F9899
			// (set) Token: 0x06002122 RID: 8482 RVA: 0x000FB6A1 File Offset: 0x000F98A1
			private bool enabled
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

			// Token: 0x06002123 RID: 8483 RVA: 0x000FB6AA File Offset: 0x000F98AA
			internal DebugPadSettings_Internal(int playerId)
			{
				this._rewiredPlayerId = playerId;
			}

			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x06002124 RID: 8484 RVA: 0x000FB6BC File Offset: 0x000F98BC
			private Dictionary<int, object[]> delegates
			{
				get
				{
					if (this.__delegates != null)
					{
						return this.__delegates;
					}
					return this.__delegates = new Dictionary<int, object[]>
					{
						{
							0,
							new object[]
							{
								new Func<bool>(() => this.enabled),
								new Action<bool>(delegate(bool x)
								{
									this.enabled = x;
								})
							}
						},
						{
							1,
							new object[]
							{
								new Func<int>(() => this.rewiredPlayerId),
								new Action<int>(delegate(int x)
								{
									this.rewiredPlayerId = x;
								})
							}
						}
					};
				}
			}

			// Token: 0x06002125 RID: 8485 RVA: 0x000FB740 File Offset: 0x000F9940
			bool IKeyedData<int>.TryGetValue<T>(int key, out T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					value = default(T);
					return false;
				}
				Func<T> func = array[0] as Func<T>;
				if (func == null)
				{
					value = default(T);
					return false;
				}
				value = func();
				return true;
			}

			// Token: 0x06002126 RID: 8486 RVA: 0x000FB788 File Offset: 0x000F9988
			bool IKeyedData<int>.TrySetValue<T>(int key, T value)
			{
				object[] array;
				if (!this.delegates.TryGetValue(key, out array))
				{
					return false;
				}
				Action<T> action = array[1] as Action<T>;
				if (action == null)
				{
					return false;
				}
				action(value);
				return true;
			}

			// Token: 0x04002E42 RID: 11842
			[Tooltip("Determines whether the Debug Pad will be enabled.")]
			[SerializeField]
			private bool _enabled;

			// Token: 0x04002E43 RID: 11843
			[Tooltip("The Rewired Player Id to which the Debug Pad will be assigned.")]
			[SerializeField]
			private int _rewiredPlayerId;

			// Token: 0x04002E44 RID: 11844
			private Dictionary<int, object[]> __delegates;
		}
	}
}

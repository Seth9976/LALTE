using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using UnityEngine;
using UnityEngine.Events;

namespace Rewired.Components
{
	// Token: 0x020003DA RID: 986
	[AddComponentMenu("Rewired/Player Controller")]
	[Serializable]
	public class PlayerController : ComponentWrapper<PlayerController>, IPlayerController
	{
		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x0002AF3C File Offset: 0x0002913C
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x000A10C8 File Offset: 0x0009F2C8
		public int playerId
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return this._playerId;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.playerId;
			}
			set
			{
				if (ReInput.isReady && ReInput.players.GetPlayer(value) == null)
				{
					Logger.LogWarning("Player id " + value.ToString() + " does not exist.");
					return;
				}
				this._playerId = value;
				if (base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.playerId = value;
				}
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x0002AF58 File Offset: 0x00029158
		public IList<PlayerController.Button> buttons
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return EmptyObjects<PlayerController.Button>.EmptyReadOnlyIListT;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.buttons;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06002699 RID: 9881 RVA: 0x0002AF73 File Offset: 0x00029173
		public IList<PlayerController.Axis> axes
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return EmptyObjects<PlayerController.Axis>.EmptyReadOnlyIListT;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.axes;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x0002AF8E File Offset: 0x0002918E
		public IList<PlayerController.Element> elements
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return EmptyObjects<PlayerController.Element>.EmptyReadOnlyIListT;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.elements;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x0002AFA9 File Offset: 0x000291A9
		public int buttonCount
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return 0;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.buttonCount;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x0002AFC0 File Offset: 0x000291C0
		public int axisCount
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return 0;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.axisCount;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x0002AFD7 File Offset: 0x000291D7
		public int elementCount
		{
			get
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return 0;
				}
				return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.elementCount;
			}
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x0600269E RID: 9886 RVA: 0x0002AFEE File Offset: 0x000291EE
		// (remove) Token: 0x0600269F RID: 9887 RVA: 0x0002B005 File Offset: 0x00029205
		public event Action<int, bool> ButtonStateChangedEvent
		{
			add
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ButtonStateChangedEvent += value;
			}
			remove
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ButtonStateChangedEvent -= value;
			}
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060026A0 RID: 9888 RVA: 0x0002B01C File Offset: 0x0002921C
		// (remove) Token: 0x060026A1 RID: 9889 RVA: 0x0002B033 File Offset: 0x00029233
		public event Action<int, float> AxisValueChangedEvent
		{
			add
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.AxisValueChangedEvent += value;
			}
			remove
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.AxisValueChangedEvent -= value;
			}
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x060026A2 RID: 9890 RVA: 0x0002B04A File Offset: 0x0002924A
		// (remove) Token: 0x060026A3 RID: 9891 RVA: 0x0002B061 File Offset: 0x00029261
		public event Action<bool> EnabledStateChangedEvent
		{
			add
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.EnabledStateChangedEvent += value;
			}
			remove
			{
				if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
				{
					return;
				}
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.EnabledStateChangedEvent -= value;
			}
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x0002B078 File Offset: 0x00029278
		public bool GetButton(int index)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetButton(index);
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0002B090 File Offset: 0x00029290
		public bool GetButtonDown(int index)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetButtonDown(index);
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0002B0A8 File Offset: 0x000292A8
		public bool GetButtonUp(int index)
		{
			return base.gndUKWRWorcSDOnRbQywHuwZeDut && base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetButtonUp(index);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x0002B0C0 File Offset: 0x000292C0
		public float GetAxis(int index)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return 0f;
			}
			return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetAxis(index);
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0002B0DC File Offset: 0x000292DC
		public float GetAxisRaw(int index)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return 0f;
			}
			return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetAxisRaw(index);
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0002B0F8 File Offset: 0x000292F8
		public PlayerController.Element GetElement(int index)
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return null;
			}
			return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetElement(index);
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000A1120 File Offset: 0x0009F320
		public T GetElement<T>(int index) where T : PlayerController.Element
		{
			if (!base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				return default(T);
			}
			return base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.GetElement<T>(index);
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0002B110 File Offset: 0x00029310
		protected override void OnAwake()
		{
			this.oJeAihIncgCbXGTlsIoHCXtcilsob();
			base.OnAwake();
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0002B11E File Offset: 0x0002931E
		protected override void OnAwakeFinished()
		{
			base.OnAwakeFinished();
			if (base.gndUKWRWorcSDOnRbQywHuwZeDut)
			{
				this.UCKqXNSLstSkQHyYTNkJQiezIoWc(true);
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0002B135 File Offset: 0x00029335
		protected override void OnEnabled()
		{
			base.OnEnabled();
			if (base.gndUKWRWorcSDOnRbQywHuwZeDut && ReInput.isReady)
			{
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.enabled = true;
			}
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0002B158 File Offset: 0x00029358
		protected override void OnDisabled()
		{
			base.OnDisabled();
			if (base.gndUKWRWorcSDOnRbQywHuwZeDut && ReInput.isReady)
			{
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.enabled = false;
			}
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0002B17B File Offset: 0x0002937B
		protected override void OnValidated()
		{
			base.OnValidated();
			this.playerId = this._playerId;
			this._playerId = this.playerId;
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x000A114C File Offset: 0x0009F34C
		protected override void OnReset()
		{
			base.OnReset();
			this._rewiredInputManager = null;
			this._playerId = -1;
			this._elements = new List<PlayerController.ElementInfo>();
			this._onButtonStateChanged = new PlayerController.ButtonStateChangedHandler();
			this._onAxisValueChanged = new PlayerController.AxisValueChangedHandler();
			this._onEnabledStateChanged = new PlayerController.EnabledStateChangedHandler();
			this.oJeAihIncgCbXGTlsIoHCXtcilsob();
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x000A11A0 File Offset: 0x0009F3A0
		protected override void Subscribe()
		{
			base.Subscribe();
			if (base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA != null)
			{
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ButtonStateChangedEvent += new Action<int, bool>(this.KbyDdCKwpwxjNConHCZfwVYmiJFh);
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.AxisValueChangedEvent += new Action<int, float>(this.ptWzEsqAiFZTVmSqJkRSoUEvZeng);
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.EnabledStateChangedEvent += new Action<bool>(this.UCKqXNSLstSkQHyYTNkJQiezIoWc);
			}
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x000A1200 File Offset: 0x0009F400
		protected override void Unsubscribe()
		{
			base.Unsubscribe();
			if (base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA != null)
			{
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.ButtonStateChangedEvent -= new Action<int, bool>(this.KbyDdCKwpwxjNConHCZfwVYmiJFh);
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.AxisValueChangedEvent -= new Action<int, float>(this.ptWzEsqAiFZTVmSqJkRSoUEvZeng);
				base.uzgwjpLnNgibHHMgpFXRrWZLSxeDA.EnabledStateChangedEvent -= new Action<bool>(this.UCKqXNSLstSkQHyYTNkJQiezIoWc);
			}
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x0002B19B File Offset: 0x0002939B
		protected override object GetCreateSourceArgs()
		{
			return this._elements;
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000A1260 File Offset: 0x0009F460
		protected override PlayerController CreateSource(object args)
		{
			IList<PlayerController.ElementInfo> list = args as IList<PlayerController.ElementInfo>;
			if (list == null || list.Count == 0)
			{
				Logger.LogWarning("Invalid element information. Did you configure elements in the inspector? Using defaults.");
				list = this.AGxwmGJkjdCEyuAzhzGHWtIqRBBq();
			}
			List<PlayerController.Element.Definition> list2 = new List<PlayerController.Element.Definition>(list.Count);
			foreach (PlayerController.ElementInfo elementInfo in list)
			{
				list2.Add(elementInfo.ToDefinition());
			}
			return PlayerController.Factory.Create(new PlayerController.Definition
			{
				playerId = this._playerId,
				elements = list2
			});
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x000A12FC File Offset: 0x0009F4FC
		internal virtual List<PlayerController.ElementInfo> AGxwmGJkjdCEyuAzhzGHWtIqRBBq()
		{
			List<PlayerController.ElementInfo> list = new List<PlayerController.ElementInfo>();
			list.Add(new PlayerController.ElementInfo
			{
				name = "Stick",
				elementType = PlayerController.Element.Type.Axis2D,
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Stick Horizontal",
						elementType = PlayerController.Element.TypeWithSource.Axis,
						coordinateMode = AxisCoordinateMode.Absolute
					},
					new PlayerController.ElementWithSourceInfo
					{
						name = "Stick Vertical",
						elementType = PlayerController.Element.TypeWithSource.Axis,
						coordinateMode = AxisCoordinateMode.Absolute
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Button 1",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Button 2",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Button 3",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			list.Add(new PlayerController.ElementInfo
			{
				elements = new PlayerController.ElementWithSourceInfo[]
				{
					new PlayerController.ElementWithSourceInfo
					{
						name = "Button 4",
						elementType = PlayerController.Element.TypeWithSource.Button
					}
				}
			});
			return list;
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x000A144C File Offset: 0x0009F64C
		private void KbyDdCKwpwxjNConHCZfwVYmiJFh(int A_1, bool A_2)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			try
			{
				if (this._onButtonStateChanged != null)
				{
					this._onButtonStateChanged.Invoke(A_1, A_2);
				}
			}
			catch (Exception ex)
			{
				string text = "An exception occurred in a listener of ButtonStateChangedEvent. This means an exception was thrown by your code.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x000A14AC File Offset: 0x0009F6AC
		private void ptWzEsqAiFZTVmSqJkRSoUEvZeng(int A_1, float A_2)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			try
			{
				if (this._onAxisValueChanged != null)
				{
					this._onAxisValueChanged.Invoke(A_1, A_2);
				}
			}
			catch (Exception ex)
			{
				string text = "An exception occurred in a listener of AxisValueChangedEvent. This means an exception was thrown by your code.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x000A150C File Offset: 0x0009F70C
		private void UCKqXNSLstSkQHyYTNkJQiezIoWc(bool A_1)
		{
			try
			{
				if (this._onEnabledStateChanged != null)
				{
					this._onEnabledStateChanged.Invoke(A_1);
				}
			}
			catch (Exception ex)
			{
				string text = "An exception occurred in a listener of EnabledStateChangedEvent. This means an exception was thrown by your code.\n";
				Exception ex2 = ex;
				Logger.LogError(text + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x0002B1A3 File Offset: 0x000293A3
		private void oJeAihIncgCbXGTlsIoHCXtcilsob()
		{
			if (this._elements != null && this._elements.Count > 0)
			{
				return;
			}
			this._elements = this.AGxwmGJkjdCEyuAzhzGHWtIqRBBq();
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0002B203 File Offset: 0x00029403
		bool IPlayerController.get_enabled()
		{
			return base.enabled;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x0002B20B File Offset: 0x0002940B
		void IPlayerController.set_enabled(bool value)
		{
			base.enabled = value;
		}

		// Token: 0x04001883 RID: 6275
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("(Optional) Link the Rewired Input Manager here for easier access to Action ids, Player ids, etc.")]
		private InputManager_Base _rewiredInputManager;

		// Token: 0x04001884 RID: 6276
		[CustomObfuscation(rename = false)]
		[Tooltip("The Player id of the Player used for the source of input.")]
		[SerializeField]
		private int _playerId = -1;

		// Token: 0x04001885 RID: 6277
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("The elements that will be created in the controller.")]
		private List<PlayerController.ElementInfo> _elements = new List<PlayerController.ElementInfo>();

		// Token: 0x04001886 RID: 6278
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Triggered the first frame the button is pressed or released.")]
		private PlayerController.ButtonStateChangedHandler _onButtonStateChanged = new PlayerController.ButtonStateChangedHandler();

		// Token: 0x04001887 RID: 6279
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("Triggered when the axis value changes.")]
		private PlayerController.AxisValueChangedHandler _onAxisValueChanged = new PlayerController.AxisValueChangedHandler();

		// Token: 0x04001888 RID: 6280
		[SerializeField]
		[CustomObfuscation(rename = false)]
		[Tooltip("Triggered when the controller is enabled or disabled.")]
		private PlayerController.EnabledStateChangedHandler _onEnabledStateChanged = new PlayerController.EnabledStateChangedHandler();

		// Token: 0x020003DB RID: 987
		[Serializable]
		public class ButtonStateChangedHandler : UnityEvent<int, bool>
		{
		}

		// Token: 0x020003DC RID: 988
		[Serializable]
		public class AxisValueChangedHandler : UnityEvent<int, float>
		{
		}

		// Token: 0x020003DD RID: 989
		[Serializable]
		public class EnabledStateChangedHandler : UnityEvent<bool>
		{
		}

		// Token: 0x020003DE RID: 990
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
		[Serializable]
		internal sealed class ElementWithSourceInfo
		{
			// Token: 0x170008A5 RID: 2213
			// (get) Token: 0x060026C0 RID: 9920 RVA: 0x0002B22C File Offset: 0x0002942C
			// (set) Token: 0x060026C1 RID: 9921 RVA: 0x0002B234 File Offset: 0x00029434
			public string name
			{
				get
				{
					return this._name;
				}
				set
				{
					this._name = value;
				}
			}

			// Token: 0x170008A6 RID: 2214
			// (get) Token: 0x060026C2 RID: 9922 RVA: 0x0002B23D File Offset: 0x0002943D
			// (set) Token: 0x060026C3 RID: 9923 RVA: 0x0002B245 File Offset: 0x00029445
			public PlayerController.Element.TypeWithSource elementType
			{
				get
				{
					return this._elementType;
				}
				set
				{
					this._elementType = value;
				}
			}

			// Token: 0x170008A7 RID: 2215
			// (get) Token: 0x060026C4 RID: 9924 RVA: 0x0002B24E File Offset: 0x0002944E
			// (set) Token: 0x060026C5 RID: 9925 RVA: 0x0002B256 File Offset: 0x00029456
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

			// Token: 0x170008A8 RID: 2216
			// (get) Token: 0x060026C6 RID: 9926 RVA: 0x0002B25F File Offset: 0x0002945F
			// (set) Token: 0x060026C7 RID: 9927 RVA: 0x0002B267 File Offset: 0x00029467
			public int actionId
			{
				get
				{
					return this._actionId;
				}
				set
				{
					this._actionId = value;
				}
			}

			// Token: 0x170008A9 RID: 2217
			// (get) Token: 0x060026C8 RID: 9928 RVA: 0x0002B270 File Offset: 0x00029470
			// (set) Token: 0x060026C9 RID: 9929 RVA: 0x0002B278 File Offset: 0x00029478
			public AxisCoordinateMode coordinateMode
			{
				get
				{
					return this._coordinateMode;
				}
				set
				{
					this._coordinateMode = value;
				}
			}

			// Token: 0x170008AA RID: 2218
			// (get) Token: 0x060026CA RID: 9930 RVA: 0x0002B281 File Offset: 0x00029481
			// (set) Token: 0x060026CB RID: 9931 RVA: 0x0002B289 File Offset: 0x00029489
			public float absoluteSourceSensitivity
			{
				get
				{
					return this._absoluteToRelativeSensitivity;
				}
				set
				{
					this._absoluteToRelativeSensitivity = value;
				}
			}

			// Token: 0x170008AB RID: 2219
			// (get) Token: 0x060026CC RID: 9932 RVA: 0x0002B292 File Offset: 0x00029492
			// (set) Token: 0x060026CD RID: 9933 RVA: 0x0002B29A File Offset: 0x0002949A
			public float repeatRate
			{
				get
				{
					return this._repeatRate;
				}
				set
				{
					this._repeatRate = value;
				}
			}

			// Token: 0x060026CE RID: 9934 RVA: 0x000A1560 File Offset: 0x0009F760
			public PlayerController.Element.Definition ToDefinition()
			{
				PlayerController.Element.Definition definition = PlayerController.Element.CreateDefinition((PlayerController.Element.Type)this.elementType);
				if (definition is PlayerController.ElementWithSource.Definition)
				{
					((PlayerController.ElementWithSource.Definition)definition).actionId = this.actionId;
				}
				if (definition is PlayerController.Axis.Definition)
				{
					PlayerController.Axis.Definition definition2 = (PlayerController.Axis.Definition)definition;
					definition2.coordinateMode = this.coordinateMode;
					definition2.absoluteToRelativeSensitivity = this.absoluteSourceSensitivity;
				}
				if (definition is PlayerController.MouseWheelAxis.Definition)
				{
					((PlayerController.MouseWheelAxis.Definition)definition).repeatRate = this.repeatRate;
				}
				definition.enabled = this.enabled;
				definition.name = this.name;
				return definition;
			}

			// Token: 0x04001889 RID: 6281
			[SerializeField]
			[Tooltip("The name of the element.")]
			private string _name;

			// Token: 0x0400188A RID: 6282
			[SerializeField]
			[Tooltip("The element type.")]
			private PlayerController.Element.TypeWithSource _elementType;

			// Token: 0x0400188B RID: 6283
			[Tooltip("Is this element enabled? Disabled elements return no value.")]
			[SerializeField]
			private bool _enabled = true;

			// Token: 0x0400188C RID: 6284
			[Tooltip("The Action id of the Action which will be used as the input source for the Element.")]
			[SerializeField]
			private int _actionId = -1;

			// Token: 0x0400188D RID: 6285
			[SerializeField]
			[Tooltip("The output coordinate mode of the axis. An Absolute axis will only return value for input received from Absolute sources. A Relative axis will return value for input received from both Relative and Absolute sources. When converting from an Absolute input source to a Relative output, absoluteToRelativeSensitivity will be multiplied by the Absolute value to yield a simulated Relative value.")]
			private AxisCoordinateMode _coordinateMode;

			// Token: 0x0400188E RID: 6286
			[Tooltip("The absolute to relative sensitivity multiplier. This is only applied when the axis coordinate mode is set to Relative and the axis receives Absolute coordinate mode input (joystick axes, keyboard keys, etc.).")]
			[SerializeField]
			[FieldRange(0f, 3.4028235E+38f)]
			private float _absoluteToRelativeSensitivity = 1f;

			// Token: 0x0400188F RID: 6287
			[SerializeField]
			[Tooltip("The number of times per second the wheel ticks when the value source is an absolute axis value.")]
			[FieldRange(0f, 3.4028235E+38f)]
			private float _repeatRate = 4f;
		}

		// Token: 0x020003DF RID: 991
		[CustomObfuscation(rename = false)]
		[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = false)]
		[Serializable]
		internal sealed class ElementInfo
		{
			// Token: 0x170008AC RID: 2220
			// (get) Token: 0x060026D0 RID: 9936 RVA: 0x0002B2CF File Offset: 0x000294CF
			// (set) Token: 0x060026D1 RID: 9937 RVA: 0x0002B2D7 File Offset: 0x000294D7
			public string name
			{
				get
				{
					return this._name;
				}
				set
				{
					this._name = value;
				}
			}

			// Token: 0x170008AD RID: 2221
			// (get) Token: 0x060026D2 RID: 9938 RVA: 0x0002B2E0 File Offset: 0x000294E0
			// (set) Token: 0x060026D3 RID: 9939 RVA: 0x0002B2E8 File Offset: 0x000294E8
			public PlayerController.Element.Type elementType
			{
				get
				{
					return this._elementType;
				}
				set
				{
					this._elementType = value;
				}
			}

			// Token: 0x170008AE RID: 2222
			// (get) Token: 0x060026D4 RID: 9940 RVA: 0x0002B2F1 File Offset: 0x000294F1
			// (set) Token: 0x060026D5 RID: 9941 RVA: 0x0002B2F9 File Offset: 0x000294F9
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

			// Token: 0x170008AF RID: 2223
			// (get) Token: 0x060026D6 RID: 9942 RVA: 0x0002B302 File Offset: 0x00029502
			// (set) Token: 0x060026D7 RID: 9943 RVA: 0x0002B30A File Offset: 0x0002950A
			public PlayerController.ElementWithSourceInfo[] elements
			{
				get
				{
					return this._elements;
				}
				set
				{
					this._elements = value;
				}
			}

			// Token: 0x060026D8 RID: 9944 RVA: 0x000A15EC File Offset: 0x0009F7EC
			public PlayerController.Element.Definition ToDefinition()
			{
				PlayerController.Element.Definition definition = PlayerController.Element.CreateDefinition(this.elementType);
				if (definition is PlayerController.ElementWithSource.Definition)
				{
					if (this._elements == null || this._elements.Length == 0)
					{
						Logger.LogError("No element source was found for element with source definition.");
						return null;
					}
					PlayerController.ElementWithSource.Definition definition2 = (PlayerController.ElementWithSource.Definition)definition;
					definition2.name = this._elements[0].name;
					definition2.enabled = this._elements[0].enabled;
					definition2.actionId = this._elements[0].actionId;
				}
				if (definition is PlayerController.Axis.Definition)
				{
					PlayerController.Axis.Definition definition3 = (PlayerController.Axis.Definition)definition;
					definition3.coordinateMode = this._elements[0].coordinateMode;
					definition3.absoluteToRelativeSensitivity = this._elements[0].absoluteSourceSensitivity;
				}
				if (definition is PlayerController.MouseWheelAxis.Definition)
				{
					((PlayerController.MouseWheelAxis.Definition)definition).repeatRate = this._elements[0].repeatRate;
				}
				if (definition is PlayerController.CompoundElement.Definition)
				{
					definition.name = this.name;
					definition.enabled = this.enabled;
					if (this._elements == null || this._elements.Length == 0)
					{
						Logger.LogError("No element source was found for element with source definition.");
						return null;
					}
					if (definition is PlayerController.MouseWheel.Definition)
					{
						PlayerController.MouseWheel.Definition definition4 = definition as PlayerController.MouseWheel.Definition;
						try
						{
							if (this._elements.Length >= 1)
							{
								definition4.xAxis = (PlayerController.MouseWheelAxis.Definition)this._elements[0].ToDefinition();
							}
							if (this._elements.Length >= 2)
							{
								definition4.yAxis = (PlayerController.MouseWheelAxis.Definition)this._elements[1].ToDefinition();
							}
							return definition;
						}
						catch
						{
							Logger.LogError("Incorrect element source type found. Expecting MouseWheelAxis.");
							return null;
						}
					}
					if (definition is PlayerController.Axis2D.Definition)
					{
						PlayerController.Axis2D.Definition definition5 = definition as PlayerController.Axis2D.Definition;
						try
						{
							if (this._elements.Length >= 1)
							{
								definition5.xAxis = (PlayerController.Axis.Definition)this._elements[0].ToDefinition();
							}
							if (this._elements.Length >= 2)
							{
								definition5.yAxis = (PlayerController.Axis.Definition)this._elements[1].ToDefinition();
							}
							return definition;
						}
						catch
						{
							Logger.LogError("Incorrect element source type found. Expecting Axis.");
							return null;
						}
					}
					throw new NotImplementedException();
				}
				return definition;
			}

			// Token: 0x04001890 RID: 6288
			[Tooltip("The name of the element.")]
			[SerializeField]
			private string _name;

			// Token: 0x04001891 RID: 6289
			[SerializeField]
			[Tooltip("The element type.")]
			private PlayerController.Element.Type _elementType;

			// Token: 0x04001892 RID: 6290
			[SerializeField]
			[Tooltip("Is this element enabled? Disabled elements return no value.")]
			private bool _enabled = true;

			// Token: 0x04001893 RID: 6291
			[SerializeField]
			private PlayerController.ElementWithSourceInfo[] _elements = new PlayerController.ElementWithSourceInfo[0];
		}
	}
}

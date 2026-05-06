using System;
using System.Text;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200000E RID: 14
	[Preserve]
	[Serializable]
	public sealed class ControllerSetSelector : ISerializationCallbackReceiver, IDeepCloneable
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00011C0C File Offset: 0x0000FE0C
		internal ControllerSetSelector(ControllerSetSelector.Type A_1)
			: this()
		{
			this._type = A_1;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00011C1B File Offset: 0x0000FE1B
		public ControllerSetSelector()
		{
			this._controllerId = -1;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000380B4 File Offset: 0x000362B4
		public ControllerSetSelector(ControllerSetSelector A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._type = A_1._type;
			this._controllerType = A_1._controllerType;
			this._guid = A_1._guid;
			this._hardwareIdentifier = A_1._hardwareIdentifier;
			this._controllerId = A_1._controllerId;
			this.rRRqjJKNKiBxZNonxbHzONdUFBAh = A_1.rRRqjJKNKiBxZNonxbHzONdUFBAh;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00011C2A File Offset: 0x0000FE2A
		internal ControllerSetSelector(ControllerSetSelector.Type A_1, ControllerType A_2, string A_3, string A_4, int A_5)
		{
			this._type = A_1;
			this._controllerType = A_2;
			this._guid = A_3;
			this.rRRqjJKNKiBxZNonxbHzONdUFBAh = StringTools.ToGuid(A_3);
			this._hardwareIdentifier = A_4;
			this._controllerId = A_5;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00011C63 File Offset: 0x0000FE63
		internal bool HeVPfYMwHxoOWOhIBidqYIanFgGfA
		{
			get
			{
				return this._type > ControllerSetSelector.Type.All;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00011C6E File Offset: 0x0000FE6E
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00011C76 File Offset: 0x0000FE76
		public ControllerSetSelector.Type type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value != this._type)
				{
					this.cUzBqexPMYYiggwDZFmBPSxWDTYFA();
				}
				this._type = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00011C8E File Offset: 0x0000FE8E
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00011C96 File Offset: 0x0000FE96
		public ControllerType controllerType
		{
			get
			{
				return this._controllerType;
			}
			set
			{
				this._controllerType = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00011C9F File Offset: 0x0000FE9F
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00038120 File Offset: 0x00036320
		public Guid hardwareTypeGuid
		{
			get
			{
				if (this._type != ControllerSetSelector.Type.HardwareType)
				{
					return Guid.Empty;
				}
				return this.rRRqjJKNKiBxZNonxbHzONdUFBAh;
			}
			set
			{
				if (this._type != ControllerSetSelector.Type.ControllerTemplateType)
				{
					Logger.LogWarning("hardwareTypeGuid can only be set when type is " + ControllerSetSelector.Type.HardwareType.ToString() + ".", true);
					return;
				}
				this.rRRqjJKNKiBxZNonxbHzONdUFBAh = value;
				this._guid = value.ToString();
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00011CB6 File Offset: 0x0000FEB6
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00011CBE File Offset: 0x0000FEBE
		public string hardwareIdentifier
		{
			get
			{
				return this._hardwareIdentifier;
			}
			set
			{
				this._hardwareIdentifier = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00011CC7 File Offset: 0x0000FEC7
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00038178 File Offset: 0x00036378
		public Guid controllerTemplateTypeGuid
		{
			get
			{
				if (this._type != ControllerSetSelector.Type.ControllerTemplateType)
				{
					return Guid.Empty;
				}
				return this.rRRqjJKNKiBxZNonxbHzONdUFBAh;
			}
			set
			{
				if (this._type != ControllerSetSelector.Type.ControllerTemplateType)
				{
					Logger.LogWarning("controllerTemplateTypeGuid can only be set when type is " + ControllerSetSelector.Type.ControllerTemplateType.ToString() + ".", true);
					return;
				}
				this.rRRqjJKNKiBxZNonxbHzONdUFBAh = value;
				this._guid = value.ToString();
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00011CDE File Offset: 0x0000FEDE
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000381D0 File Offset: 0x000363D0
		public Guid deviceInstanceGuid
		{
			get
			{
				if (this._type != ControllerSetSelector.Type.PersistentControllerInstance)
				{
					return Guid.Empty;
				}
				return this.rRRqjJKNKiBxZNonxbHzONdUFBAh;
			}
			set
			{
				if (this._type != ControllerSetSelector.Type.PersistentControllerInstance)
				{
					Logger.LogWarning("deviceInstanceGuid can only be set when type is " + ControllerSetSelector.Type.PersistentControllerInstance.ToString() + ".", true);
					return;
				}
				this.rRRqjJKNKiBxZNonxbHzONdUFBAh = value;
				this._guid = value.ToString();
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00011CF5 File Offset: 0x0000FEF5
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00011CFD File Offset: 0x0000FEFD
		public int controllerId
		{
			get
			{
				return this._controllerId;
			}
			set
			{
				this._controllerId = value;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00038228 File Offset: 0x00036428
		public bool Matches(Controller controller)
		{
			if (controller == null)
			{
				return false;
			}
			if (this._type != ControllerSetSelector.Type.All && this._controllerType != controller.type)
			{
				return false;
			}
			switch (this._type)
			{
			case ControllerSetSelector.Type.All:
			case ControllerSetSelector.Type.ControllerType:
				return true;
			case ControllerSetSelector.Type.HardwareType:
				if (this.rRRqjJKNKiBxZNonxbHzONdUFBAh != Guid.Empty)
				{
					return this.rRRqjJKNKiBxZNonxbHzONdUFBAh == controller.hardwareTypeGuid;
				}
				return string.IsNullOrEmpty(this._hardwareIdentifier) || string.Equals(this._hardwareIdentifier, controller.hardwareIdentifier, 4);
			case ControllerSetSelector.Type.ControllerTemplateType:
				return controller.ImplementsTemplate(this.rRRqjJKNKiBxZNonxbHzONdUFBAh);
			case ControllerSetSelector.Type.PersistentControllerInstance:
				return controller.deviceInstanceGuid == this.rRRqjJKNKiBxZNonxbHzONdUFBAh;
			case ControllerSetSelector.Type.SessionControllerInstance:
				return controller.id == this._controllerId;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000382F4 File Offset: 0x000364F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringTools.WriteVar(stringBuilder, "Type", this._type.ToString());
			StringTools.WriteVar(stringBuilder, "Controller Type", this._controllerType.ToString());
			StringTools.WriteVar(stringBuilder, "Guid", this._guid.ToString());
			StringTools.WriteVar(stringBuilder, "Hardware Identifier", this._hardwareIdentifier.ToString());
			StringTools.WriteVar(stringBuilder, "Controller Id", this._controllerId.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00011D06 File Offset: 0x0000FF06
		private void cUzBqexPMYYiggwDZFmBPSxWDTYFA()
		{
			this._guid = string.Empty;
			this.rRRqjJKNKiBxZNonxbHzONdUFBAh = Guid.Empty;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00011D1E File Offset: 0x0000FF1E
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			this.rRRqjJKNKiBxZNonxbHzONdUFBAh = StringTools.ToGuid(this._guid);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00011D31 File Offset: 0x0000FF31
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00011D33 File Offset: 0x0000FF33
		object IDeepCloneable.DeepClone()
		{
			return new ControllerSetSelector(this);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00011D3B File Offset: 0x0000FF3B
		public static ControllerSetSelector SelectAll()
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.All);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00011D43 File Offset: 0x0000FF43
		public static ControllerSetSelector SelectControllerType(ControllerType controllerType)
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.ControllerType)
			{
				_controllerType = controllerType
			};
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00011D52 File Offset: 0x0000FF52
		public static ControllerSetSelector SelectHardwareType(ControllerType controllerType, Guid hardwareTypeGuid, string hardwareIdentifier)
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.HardwareType)
			{
				_controllerType = controllerType,
				hardwareTypeGuid = hardwareTypeGuid,
				_hardwareIdentifier = hardwareIdentifier
			};
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00011D6F File Offset: 0x0000FF6F
		public static ControllerSetSelector SelectHardwareType(Controller controller)
		{
			if (controller == null)
			{
				throw new ArgumentNullException("controller");
			}
			return ControllerSetSelector.SelectHardwareType(controller.type, controller.hardwareTypeGuid, controller.hardwareIdentifier);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00011D96 File Offset: 0x0000FF96
		public static ControllerSetSelector SelectControllerTemplateType(ControllerType controllerType, Guid controllerTemplateTypeGuid)
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.ControllerTemplateType)
			{
				_controllerType = controllerType,
				controllerTemplateTypeGuid = controllerTemplateTypeGuid
			};
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00011DAC File Offset: 0x0000FFAC
		public static ControllerSetSelector SelectControllerTemplateType(IControllerTemplate controllerTemplate)
		{
			if (controllerTemplate == null)
			{
				throw new ArgumentNullException("controllerTemplate");
			}
			return ControllerSetSelector.SelectControllerTemplateType(controllerTemplate.controller.type, controllerTemplate.typeGuid);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00011DD2 File Offset: 0x0000FFD2
		public static ControllerSetSelector SelectPersistentControllerInstance(ControllerType controllerType, Guid deviceInstanceGuid)
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.PersistentControllerInstance)
			{
				_controllerType = controllerType,
				deviceInstanceGuid = deviceInstanceGuid
			};
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00011DE8 File Offset: 0x0000FFE8
		public static ControllerSetSelector SelectPersistentControllerInstance(Controller controller)
		{
			if (controller == null)
			{
				throw new ArgumentNullException("controller");
			}
			return ControllerSetSelector.SelectPersistentControllerInstance(controller.type, controller.deviceInstanceGuid);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00011E09 File Offset: 0x00010009
		public static ControllerSetSelector SelectSessionControllerInstance(ControllerType controllerType, int controllerId)
		{
			return new ControllerSetSelector(ControllerSetSelector.Type.SessionControllerInstance)
			{
				_controllerType = controllerType,
				_controllerId = controllerId
			};
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00011E1F File Offset: 0x0001001F
		public static ControllerSetSelector SelectSessionControllerInstance(Controller controller)
		{
			if (controller == null)
			{
				throw new ArgumentNullException("controller");
			}
			return ControllerSetSelector.SelectSessionControllerInstance(controller.type, controller.id);
		}

		// Token: 0x0400004F RID: 79
		[Serialize(Name = "type")]
		[SerializeField]
		private ControllerSetSelector.Type _type;

		// Token: 0x04000050 RID: 80
		[Serialize(Name = "controllerType")]
		[SerializeField]
		private ControllerType _controllerType;

		// Token: 0x04000051 RID: 81
		[SerializeField]
		[Serialize(Name = "guid")]
		private string _guid;

		// Token: 0x04000052 RID: 82
		[Serialize(Name = "hardwareIdentifier")]
		[SerializeField]
		private string _hardwareIdentifier;

		// Token: 0x04000053 RID: 83
		[SerializeField]
		[Serialize(Name = "controllerId")]
		private int _controllerId;

		// Token: 0x04000054 RID: 84
		[NonSerialized]
		private Guid rRRqjJKNKiBxZNonxbHzONdUFBAh;

		// Token: 0x0200000F RID: 15
		public enum Type
		{
			// Token: 0x04000056 RID: 86
			All,
			// Token: 0x04000057 RID: 87
			ControllerType,
			// Token: 0x04000058 RID: 88
			HardwareType,
			// Token: 0x04000059 RID: 89
			ControllerTemplateType,
			// Token: 0x0400005A RID: 90
			PersistentControllerInstance,
			// Token: 0x0400005B RID: 91
			SessionControllerInstance
		}
	}
}

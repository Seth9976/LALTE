using System;
using Rewired.Utils;
using Rewired.Utils.Attributes;
using Rewired.Utils.Interfaces;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A9 RID: 681
	[Preserve]
	[Serializable]
	public sealed class ControllerSetSelector_Editor : IDeepCloneable
	{
		// Token: 0x06001E04 RID: 7684 RVA: 0x00025C8C File Offset: 0x00023E8C
		internal ControllerSetSelector_Editor(ControllerSetSelector.Type A_1)
			: this()
		{
			this._type = A_1;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x0008B670 File Offset: 0x00089870
		public ControllerSetSelector_Editor()
		{
			this._controllerId = -1;
			this._customControllerSourceId = -1;
			Guid empty = Guid.Empty;
			this._hardwareTypeGuidString = empty.ToString();
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x0008B6AC File Offset: 0x000898AC
		public ControllerSetSelector_Editor(ControllerSetSelector_Editor A_1)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("source");
			}
			this._type = A_1._type;
			this._controllerType = A_1._controllerType;
			this._hardwareTypeGuidString = A_1._hardwareTypeGuidString;
			this._controllerTemplateTypeGuidString = A_1._controllerTemplateTypeGuidString;
			this._deviceInstanceGuidString = A_1._deviceInstanceGuidString;
			this._hardwareIdentifier = A_1._hardwareIdentifier;
			this._customControllerSourceId = A_1._customControllerSourceId;
			this._controllerId = A_1._controllerId;
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x00025C9B File Offset: 0x00023E9B
		// (set) Token: 0x06001E08 RID: 7688 RVA: 0x00025CA3 File Offset: 0x00023EA3
		public ControllerSetSelector.Type type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x00025CAC File Offset: 0x00023EAC
		// (set) Token: 0x06001E0A RID: 7690 RVA: 0x00025CB4 File Offset: 0x00023EB4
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

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x00025CBD File Offset: 0x00023EBD
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x00025CCA File Offset: 0x00023ECA
		public Guid hardwareTypeGuid
		{
			get
			{
				return StringTools.ToGuid(this._hardwareTypeGuidString);
			}
			set
			{
				this._hardwareTypeGuidString = value.ToString();
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x00025CDF File Offset: 0x00023EDF
		// (set) Token: 0x06001E0E RID: 7694 RVA: 0x00025CE7 File Offset: 0x00023EE7
		public string hardwareTypeGuidString
		{
			get
			{
				return this._hardwareTypeGuidString;
			}
			set
			{
				this._hardwareTypeGuidString = value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x00025CF0 File Offset: 0x00023EF0
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x00025CF8 File Offset: 0x00023EF8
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

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x00025D01 File Offset: 0x00023F01
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x00025D0E File Offset: 0x00023F0E
		public Guid controllerTemplateTypeGuid
		{
			get
			{
				return StringTools.ToGuid(this._controllerTemplateTypeGuidString);
			}
			set
			{
				this._controllerTemplateTypeGuidString = value.ToString();
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x00025D23 File Offset: 0x00023F23
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x00025D2B File Offset: 0x00023F2B
		public string controllerTemplateTypeGuidString
		{
			get
			{
				return this._controllerTemplateTypeGuidString;
			}
			set
			{
				this._controllerTemplateTypeGuidString = value;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x00025D34 File Offset: 0x00023F34
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x00025D41 File Offset: 0x00023F41
		public Guid deviceInstanceGuid
		{
			get
			{
				return StringTools.ToGuid(this._deviceInstanceGuidString);
			}
			set
			{
				this._deviceInstanceGuidString = value.ToString();
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x00025D56 File Offset: 0x00023F56
		// (set) Token: 0x06001E18 RID: 7704 RVA: 0x00025D5E File Offset: 0x00023F5E
		public string deviceInstanceGuidString
		{
			get
			{
				return this._deviceInstanceGuidString;
			}
			set
			{
				this._deviceInstanceGuidString = value;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x00025D67 File Offset: 0x00023F67
		// (set) Token: 0x06001E1A RID: 7706 RVA: 0x00025D6F File Offset: 0x00023F6F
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

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00025D78 File Offset: 0x00023F78
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x00025D80 File Offset: 0x00023F80
		public int customControllerSourceId
		{
			get
			{
				return this._customControllerSourceId;
			}
			set
			{
				this._customControllerSourceId = value;
			}
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0008B730 File Offset: 0x00089930
		internal ControllerSetSelector VKKzSaTsfrEdjrdkGRROJUHSOjUp()
		{
			string text = string.Empty;
			if (this._type != ControllerSetSelector.Type.All && this._controllerType == ControllerType.Custom)
			{
				CustomController_Editor customControllerById = ReInput.UserData.GetCustomControllerById(this._controllerId);
				if (customControllerById != null)
				{
					text = customControllerById.typeGuidString;
				}
			}
			else
			{
				switch (this._type)
				{
				case ControllerSetSelector.Type.All:
				case ControllerSetSelector.Type.ControllerType:
				case ControllerSetSelector.Type.SessionControllerInstance:
					break;
				case ControllerSetSelector.Type.HardwareType:
					text = this._hardwareTypeGuidString;
					break;
				case ControllerSetSelector.Type.ControllerTemplateType:
					text = this._controllerTemplateTypeGuidString;
					break;
				case ControllerSetSelector.Type.PersistentControllerInstance:
					text = this._deviceInstanceGuidString;
					break;
				default:
					throw new NotImplementedException();
				}
			}
			return new ControllerSetSelector(this._type, this._controllerType, text, this._hardwareIdentifier, this._controllerId);
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00025D89 File Offset: 0x00023F89
		object IDeepCloneable.DeepClone()
		{
			return new ControllerSetSelector_Editor(this);
		}

		// Token: 0x040012C9 RID: 4809
		[Serialize]
		[SerializeField]
		private ControllerSetSelector.Type _type;

		// Token: 0x040012CA RID: 4810
		[Serialize]
		[SerializeField]
		private ControllerType _controllerType;

		// Token: 0x040012CB RID: 4811
		[Serialize]
		[SerializeField]
		private string _hardwareTypeGuidString;

		// Token: 0x040012CC RID: 4812
		[SerializeField]
		[Serialize]
		private string _hardwareIdentifier;

		// Token: 0x040012CD RID: 4813
		[SerializeField]
		[Serialize]
		private string _controllerTemplateTypeGuidString;

		// Token: 0x040012CE RID: 4814
		[SerializeField]
		[Serialize]
		private string _deviceInstanceGuidString;

		// Token: 0x040012CF RID: 4815
		[SerializeField]
		[Serialize]
		private int _customControllerSourceId;

		// Token: 0x040012D0 RID: 4816
		[Serialize]
		[SerializeField]
		private int _controllerId;
	}
}

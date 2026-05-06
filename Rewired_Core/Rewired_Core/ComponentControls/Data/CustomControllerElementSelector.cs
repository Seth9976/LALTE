using System;
using System.Collections.Generic;
using Rewired.Utils.Attributes;
using UnityEngine;

namespace Rewired.ComponentControls.Data
{
	// Token: 0x0200042F RID: 1071
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[Serializable]
	public sealed class CustomControllerElementSelector
	{
		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x0002ECCE File Offset: 0x0002CECE
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x0002ECD6 File Offset: 0x0002CED6
		public CustomControllerElementSelector.ElementType elementType
		{
			get
			{
				return this._elementType;
			}
			set
			{
				if (this._elementType == value)
				{
					return;
				}
				this._elementType = value;
				this.ClearCache();
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x0002ECEF File Offset: 0x0002CEEF
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x0002ECF7 File Offset: 0x0002CEF7
		public CustomControllerElementSelector.SelectorType selectorType
		{
			get
			{
				return this._selectorType;
			}
			set
			{
				if (this._selectorType == value)
				{
					return;
				}
				this._selectorType = value;
				this.ClearCache();
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002A72 RID: 10866 RVA: 0x0002ED10 File Offset: 0x0002CF10
		// (set) Token: 0x06002A73 RID: 10867 RVA: 0x0002ED18 File Offset: 0x0002CF18
		public string elementName
		{
			get
			{
				return this._elementName;
			}
			set
			{
				if (this._elementName == value)
				{
					return;
				}
				this._elementName = value;
				this.ClearCache();
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x0002ED36 File Offset: 0x0002CF36
		// (set) Token: 0x06002A75 RID: 10869 RVA: 0x0002ED3E File Offset: 0x0002CF3E
		public int elementIndex
		{
			get
			{
				return this._elementIndex;
			}
			set
			{
				if (this._elementIndex == value)
				{
					return;
				}
				this._elementIndex = value;
				this.ClearCache();
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002A76 RID: 10870 RVA: 0x0002ED57 File Offset: 0x0002CF57
		// (set) Token: 0x06002A77 RID: 10871 RVA: 0x0002ED5F File Offset: 0x0002CF5F
		public int elementId
		{
			get
			{
				return this._elementId;
			}
			set
			{
				if (this._elementId == value)
				{
					return;
				}
				this._elementId = value;
				this.ClearCache();
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002A78 RID: 10872 RVA: 0x000A7DE4 File Offset: 0x000A5FE4
		public bool isAssigned
		{
			get
			{
				switch (this.selectorType)
				{
				case CustomControllerElementSelector.SelectorType.Name:
					return !string.IsNullOrEmpty(this._elementName);
				case CustomControllerElementSelector.SelectorType.Index:
					return this._elementIndex >= 0;
				case CustomControllerElementSelector.SelectorType.Id:
					return this._elementId >= 0;
				default:
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000A7E3C File Offset: 0x000A603C
		public int GetElementIndex(CustomController customController)
		{
			if (customController == null)
			{
				return -1;
			}
			if (this.clhIZRAcTeGtRizKpjPpvQItjgrAb >= 0 && this.clhIZRAcTeGtRizKpjPpvQItjgrAb != customController.id)
			{
				this.ClearCache();
			}
			if (this.yHwNmbnsNDIqjRXspcLakZavjEuIA >= 0)
			{
				return this.yHwNmbnsNDIqjRXspcLakZavjEuIA;
			}
			this.clhIZRAcTeGtRizKpjPpvQItjgrAb = customController.id;
			switch (this._selectorType)
			{
			case CustomControllerElementSelector.SelectorType.Name:
			{
				if (this._elementName == null)
				{
					return -1;
				}
				IList<ControllerElementIdentifier> list = this.lGbmNbxxSsKAYSHEBdahGzPdJdWMA(customController, this._elementType);
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].name.Equals(this._elementName))
					{
						this.yHwNmbnsNDIqjRXspcLakZavjEuIA = i;
						break;
					}
				}
				break;
			}
			case CustomControllerElementSelector.SelectorType.Index:
			{
				if (this._elementIndex < 0)
				{
					return -1;
				}
				IList<ControllerElementIdentifier> list = this.lGbmNbxxSsKAYSHEBdahGzPdJdWMA(customController, this._elementType);
				if (this._elementIndex >= list.Count)
				{
					return -1;
				}
				this.yHwNmbnsNDIqjRXspcLakZavjEuIA = this._elementIndex;
				break;
			}
			case CustomControllerElementSelector.SelectorType.Id:
			{
				IList<ControllerElementIdentifier> list = this.lGbmNbxxSsKAYSHEBdahGzPdJdWMA(customController, this._elementType);
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].id == this._elementId)
					{
						this.yHwNmbnsNDIqjRXspcLakZavjEuIA = j;
						break;
					}
				}
				break;
			}
			default:
				throw new NotImplementedException();
			}
			return this.yHwNmbnsNDIqjRXspcLakZavjEuIA;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000A7F7C File Offset: 0x000A617C
		public string GetSelectorFormattedString()
		{
			switch (this.selectorType)
			{
			case CustomControllerElementSelector.SelectorType.Name:
				return "Name: " + this._elementName;
			case CustomControllerElementSelector.SelectorType.Index:
				return "Index: " + this._elementIndex.ToString();
			case CustomControllerElementSelector.SelectorType.Id:
				return "Id: " + this._elementId.ToString();
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x0002ED78 File Offset: 0x0002CF78
		private IList<ControllerElementIdentifier> lGbmNbxxSsKAYSHEBdahGzPdJdWMA(CustomController A_1, CustomControllerElementSelector.ElementType A_2)
		{
			if (A_2 == CustomControllerElementSelector.ElementType.Axis)
			{
				return A_1.AxisElementIdentifiers;
			}
			if (A_2 != CustomControllerElementSelector.ElementType.Button)
			{
				throw new NotImplementedException();
			}
			return A_1.ButtonElementIdentifiers;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x0002ED96 File Offset: 0x0002CF96
		public void ClearCache()
		{
			this.clhIZRAcTeGtRizKpjPpvQItjgrAb = -1;
			this.yHwNmbnsNDIqjRXspcLakZavjEuIA = -1;
		}

		// Token: 0x04001A24 RID: 6692
		[Tooltip("The target Custom Controller element type.")]
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private CustomControllerElementSelector.ElementType _elementType;

		// Token: 0x04001A25 RID: 6693
		[CustomObfuscation(rename = false)]
		[Tooltip("The method to use to look up the target Custom Controller element.")]
		[SerializeField]
		private CustomControllerElementSelector.SelectorType _selectorType = CustomControllerElementSelector.SelectorType.Id;

		// Token: 0x04001A26 RID: 6694
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[Tooltip("The target Custom Controller element name.")]
		private string _elementName;

		// Token: 0x04001A27 RID: 6695
		[CustomObfuscation(rename = false)]
		[FieldRange(-1, 2147483647)]
		[Tooltip("The target Custom Controller element index.")]
		[SerializeField]
		private int _elementIndex;

		// Token: 0x04001A28 RID: 6696
		[CustomObfuscation(rename = false)]
		[SerializeField]
		[FieldRange(-1, 2147483647)]
		[Tooltip("The target Custom Controller element id.")]
		private int _elementId = -1;

		// Token: 0x04001A29 RID: 6697
		[HideInInspector]
		private int clhIZRAcTeGtRizKpjPpvQItjgrAb = -1;

		// Token: 0x04001A2A RID: 6698
		[HideInInspector]
		private int yHwNmbnsNDIqjRXspcLakZavjEuIA = -1;

		// Token: 0x02000430 RID: 1072
		[CustomObfuscation(rename = false)]
		public enum ElementType
		{
			// Token: 0x04001A2C RID: 6700
			Axis,
			// Token: 0x04001A2D RID: 6701
			Button
		}

		// Token: 0x02000431 RID: 1073
		[CustomObfuscation(rename = false)]
		public enum SelectorType
		{
			// Token: 0x04001A2F RID: 6703
			Name,
			// Token: 0x04001A30 RID: 6704
			Index,
			// Token: 0x04001A31 RID: 6705
			Id
		}
	}
}

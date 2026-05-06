using System;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200010C RID: 268
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[Serializable]
	public sealed class ControllerElementIdentifier : IControllerElementIdentifierCommon_Internal
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00018ED6 File Offset: 0x000170D6
		public int id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00018EDE File Offset: 0x000170DE
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x00018EE6 File Offset: 0x000170E6
		public string name
		{
			get
			{
				return this._name;
			}
			internal set
			{
				this.kXtsgWbZmSWXAeRdCjWOPqecbNPM();
				this._name = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00018EF5 File Offset: 0x000170F5
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x00018EFD File Offset: 0x000170FD
		public string positiveName
		{
			get
			{
				return this._positiveName;
			}
			internal set
			{
				this.kXtsgWbZmSWXAeRdCjWOPqecbNPM();
				this._positiveName = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00018F0C File Offset: 0x0001710C
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x00018F14 File Offset: 0x00017114
		public string negativeName
		{
			get
			{
				return this._negativeName;
			}
			internal set
			{
				this.kXtsgWbZmSWXAeRdCjWOPqecbNPM();
				this._negativeName = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00018F23 File Offset: 0x00017123
		public ControllerElementType elementType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x00018F2B File Offset: 0x0001712B
		public CompoundControllerElementType compoundElementType
		{
			get
			{
				return this._compoundElementType;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x00018F33 File Offset: 0x00017133
		internal bool isCompoundElement
		{
			get
			{
				return this._elementType == ControllerElementType.CompoundElement;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0001212C File Offset: 0x0001032C
		public ControllerElementIdentifier()
		{
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00051FAC File Offset: 0x000501AC
		public ControllerElementIdentifier(ControllerElementIdentifier A_1)
		{
			this.isMappableOnPlatform = A_1.isMappableOnPlatform;
			this._id = A_1._id;
			this._name = A_1._name;
			this._positiveName = A_1._positiveName;
			this._negativeName = A_1._negativeName;
			this._elementType = A_1._elementType;
			this._compoundElementType = A_1._compoundElementType;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00018F3F File Offset: 0x0001713F
		internal ControllerElementIdentifier(int A_1, string A_2, string A_3, string A_4, ControllerElementType A_5, CompoundControllerElementType A_6, bool A_7)
		{
			this._id = A_1;
			this._name = A_2;
			this._positiveName = A_3;
			this._negativeName = A_4;
			this._elementType = A_5;
			this._compoundElementType = A_6;
			this.isMappableOnPlatform = A_7;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00018F7C File Offset: 0x0001717C
		internal ControllerElementIdentifier(int A_1, string A_2, string A_3, string A_4, ControllerElementType A_5, bool A_6)
		{
			this._id = A_1;
			this._name = A_2;
			this._positiveName = A_3;
			this._negativeName = A_4;
			this._elementType = A_5;
			this._compoundElementType = CompoundControllerElementType.Axis2D;
			this.isMappableOnPlatform = A_6;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00018FB8 File Offset: 0x000171B8
		internal ControllerElementIdentifier(ControllerElementIdentifier A_1, bool A_2, ControllerElementType A_3)
			: this(A_1)
		{
			this._elementType = A_3;
			this.isMappableOnPlatform = A_2;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00018FCF File Offset: 0x000171CF
		public ControllerElementIdentifier Clone()
		{
			return new ControllerElementIdentifier(this);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00052014 File Offset: 0x00050214
		public string GetDisplayName(ControllerElementType actualElementType, AxisRange axisRange)
		{
			if (actualElementType != ControllerElementType.Axis)
			{
				if (actualElementType == ControllerElementType.Button)
				{
					return this.name;
				}
				if (actualElementType != ControllerElementType.CompoundElement)
				{
					throw new NotImplementedException();
				}
				return this.name;
			}
			else
			{
				switch (axisRange)
				{
				case AxisRange.Full:
					return this.name;
				case AxisRange.Positive:
					if (string.IsNullOrEmpty(this.positiveName))
					{
						return this.name + " +";
					}
					return this.positiveName;
				case AxisRange.Negative:
					if (string.IsNullOrEmpty(this.negativeName))
					{
						return this.name + " -";
					}
					return this.negativeName;
				default:
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00018FD7 File Offset: 0x000171D7
		public string GetDisplayName(AxisRange axisRange)
		{
			return this.GetDisplayName(this._elementType, axisRange);
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00018FE6 File Offset: 0x000171E6
		object IControllerElementIdentifierCommon_Internal.elementType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00012B63 File Offset: 0x00010D63
		bool IControllerElementIdentifierCommon_Internal.useEditorElementTypeOverride
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00018F23 File Offset: 0x00017123
		ControllerElementType IControllerElementIdentifierCommon_Internal.editorElementTypeOverride
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00018FF3 File Offset: 0x000171F3
		private void kXtsgWbZmSWXAeRdCjWOPqecbNPM()
		{
			if (this.QLsCYgBQOxMYVmJgjvacTXlBQQxOA)
			{
				throw new Exception("The object is marked readonly and you are trying to modify its values.");
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00019008 File Offset: 0x00017208
		internal static ControllerElementIdentifier BlankReadOnly
		{
			get
			{
				if (ControllerElementIdentifier.ONCSKpvaHwIPryZmGXdajEkWWfhi == null)
				{
					ControllerElementIdentifier controllerElementIdentifier = new ControllerElementIdentifier();
					controllerElementIdentifier._id = -1;
					controllerElementIdentifier.QLsCYgBQOxMYVmJgjvacTXlBQQxOA = true;
					ControllerElementIdentifier.ONCSKpvaHwIPryZmGXdajEkWWfhi = controllerElementIdentifier;
					return controllerElementIdentifier;
				}
				return ControllerElementIdentifier.ONCSKpvaHwIPryZmGXdajEkWWfhi;
			}
		}

		// Token: 0x04000734 RID: 1844
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int _id;

		// Token: 0x04000735 RID: 1845
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _name;

		// Token: 0x04000736 RID: 1846
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _positiveName;

		// Token: 0x04000737 RID: 1847
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _negativeName;

		// Token: 0x04000738 RID: 1848
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private ControllerElementType _elementType;

		// Token: 0x04000739 RID: 1849
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private CompoundControllerElementType _compoundElementType;

		// Token: 0x0400073A RID: 1850
		internal readonly bool isMappableOnPlatform;

		// Token: 0x0400073B RID: 1851
		private bool QLsCYgBQOxMYVmJgjvacTXlBQQxOA;

		// Token: 0x0400073C RID: 1852
		private static ControllerElementIdentifier ONCSKpvaHwIPryZmGXdajEkWWfhi;
	}
}

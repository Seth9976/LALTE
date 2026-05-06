using System;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200010D RID: 269
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[Serializable]
	public class ControllerTemplateElementIdentifier : IControllerElementIdentifierCommon_Internal, IControllerTemplateElementIdentifier
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x00019030 File Offset: 0x00017230
		public int id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00019038 File Offset: 0x00017238
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x00019040 File Offset: 0x00017240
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00019049 File Offset: 0x00017249
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00019051 File Offset: 0x00017251
		public string positiveName
		{
			get
			{
				return this._positiveName;
			}
			internal set
			{
				this._positiveName = value;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0001905A File Offset: 0x0001725A
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x00019062 File Offset: 0x00017262
		public string negativeName
		{
			get
			{
				return this._negativeName;
			}
			internal set
			{
				this._negativeName = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0001906B File Offset: 0x0001726B
		public ControllerTemplateElementType elementType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00012B63 File Offset: 0x00010D63
		internal virtual bool useEditorElementTypeOverride
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0001272D File Offset: 0x0001092D
		internal virtual ControllerElementType editorElementTypeOverride
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0001212C File Offset: 0x0001032C
		public ControllerTemplateElementIdentifier()
		{
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000520B0 File Offset: 0x000502B0
		public ControllerTemplateElementIdentifier(ControllerTemplateElementIdentifier A_1)
		{
			this.isMappableOnPlatform = A_1.isMappableOnPlatform;
			this._id = A_1._id;
			this._name = A_1._name;
			this._positiveName = A_1._positiveName;
			this._negativeName = A_1._negativeName;
			this._elementType = A_1._elementType;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00019073 File Offset: 0x00017273
		internal ControllerTemplateElementIdentifier(int A_1, string A_2, string A_3, string A_4, ControllerTemplateElementType A_5, bool A_6)
		{
			this._id = A_1;
			this._name = A_2;
			this._positiveName = A_3;
			this._negativeName = A_4;
			this._elementType = A_5;
			this.isMappableOnPlatform = A_6;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000190A8 File Offset: 0x000172A8
		internal ControllerTemplateElementIdentifier(ControllerTemplateElementIdentifier A_1, ControllerTemplateElementType A_2, bool A_3)
			: this(A_1)
		{
			this._elementType = A_2;
			this.isMappableOnPlatform = A_3;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000190BF File Offset: 0x000172BF
		public virtual ControllerTemplateElementIdentifier Clone()
		{
			return new ControllerTemplateElementIdentifier(this);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0005210C File Offset: 0x0005030C
		public string GetDisplayName(AxisRange axisRange)
		{
			ControllerTemplateElementType elementType = this._elementType;
			if (elementType != ControllerTemplateElementType.Axis)
			{
				if (elementType != ControllerTemplateElementType.Button)
				{
					return this.name;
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

		// Token: 0x06000A19 RID: 2585 RVA: 0x000190C7 File Offset: 0x000172C7
		internal ControllerElementIdentifier ToControllerElementIdentifier()
		{
			return new ControllerElementIdentifier(this._id, this._name, this._positiveName, this._negativeName, HlJJhrOCNRZFbalBBztYxXocpltn.LBYuDfwiXVGXlSytTmsLapuaSgHr(this._elementType), CompoundControllerElementType.Axis2D, this.isMappableOnPlatform);
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x000190F8 File Offset: 0x000172F8
		object IControllerElementIdentifierCommon_Internal.elementType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00019105 File Offset: 0x00017305
		bool IControllerElementIdentifierCommon_Internal.useEditorElementTypeOverride
		{
			get
			{
				return this.useEditorElementTypeOverride;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0001910D File Offset: 0x0001730D
		ControllerElementType IControllerElementIdentifierCommon_Internal.editorElementTypeOverride
		{
			get
			{
				return this.editorElementTypeOverride;
			}
		}

		// Token: 0x0400073D RID: 1853
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private int _id;

		// Token: 0x0400073E RID: 1854
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _name;

		// Token: 0x0400073F RID: 1855
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _positiveName;

		// Token: 0x04000740 RID: 1856
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _negativeName;

		// Token: 0x04000741 RID: 1857
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private ControllerTemplateElementType _elementType;

		// Token: 0x04000742 RID: 1858
		internal readonly bool isMappableOnPlatform;
	}
}

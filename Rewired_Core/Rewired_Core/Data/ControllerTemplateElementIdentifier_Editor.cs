using System;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x020002A4 RID: 676
	[CustomClassObfuscation(renamePubIntMembers = false, renamePrivateMembers = true)]
	[CustomObfuscation(rename = false)]
	[Serializable]
	internal sealed class ControllerTemplateElementIdentifier_Editor : ControllerTemplateElementIdentifier, IControllerElementIdentifierCommon_Internal, IControllerTemplateElementIdentifier, IControllerTemplateElementIdentifier_Editor
	{
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x00025A2E File Offset: 0x00023C2E
		// (set) Token: 0x06001DC6 RID: 7622 RVA: 0x00025A36 File Offset: 0x00023C36
		internal string scriptingName
		{
			get
			{
				return this._scriptingName;
			}
			set
			{
				this._scriptingName = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x00025A3F File Offset: 0x00023C3F
		// (set) Token: 0x06001DC8 RID: 7624 RVA: 0x00025A47 File Offset: 0x00023C47
		internal string alternateScriptingName
		{
			get
			{
				return this._alternateScriptingName;
			}
			set
			{
				this._alternateScriptingName = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x00025A50 File Offset: 0x00023C50
		internal bool excludeFromExport
		{
			get
			{
				return this._excludeFromExport;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x00025A58 File Offset: 0x00023C58
		internal override bool useEditorElementTypeOverride
		{
			get
			{
				return this._useEditorElementTypeOverride;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x00025A60 File Offset: 0x00023C60
		internal override ControllerElementType editorElementTypeOverride
		{
			get
			{
				return this._editorElementTypeOverride;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x00025A68 File Offset: 0x00023C68
		internal ControllerTemplateElementType effectiveElementType
		{
			get
			{
				if (!this._useEditorElementTypeOverride)
				{
					return base.elementType;
				}
				return HlJJhrOCNRZFbalBBztYxXocpltn.fLRNNPBTUDRCREUOypFEUpDFmQBe(this._editorElementTypeOverride, false);
			}
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00025A85 File Offset: 0x00023C85
		public ControllerTemplateElementIdentifier_Editor()
		{
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x0008B380 File Offset: 0x00089580
		public ControllerTemplateElementIdentifier_Editor(ControllerTemplateElementIdentifier_Editor A_1)
			: base(A_1)
		{
			this._scriptingName = A_1._scriptingName;
			this._alternateScriptingName = A_1._alternateScriptingName;
			this._excludeFromExport = A_1._excludeFromExport;
			this._editorElementTypeOverride = A_1._editorElementTypeOverride;
			this._useEditorElementTypeOverride = A_1._useEditorElementTypeOverride;
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x00025A2E File Offset: 0x00023C2E
		string IControllerTemplateElementIdentifier_Editor.scriptingName
		{
			get
			{
				return this._scriptingName;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x00025A3F File Offset: 0x00023C3F
		string IControllerTemplateElementIdentifier_Editor.alternateScriptingName
		{
			get
			{
				return this._alternateScriptingName;
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x00025A8D File Offset: 0x00023C8D
		public override ControllerTemplateElementIdentifier Clone()
		{
			return new ControllerTemplateElementIdentifier_Editor(this);
		}

		// Token: 0x040012B3 RID: 4787
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string _scriptingName;

		// Token: 0x040012B4 RID: 4788
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string _alternateScriptingName;

		// Token: 0x040012B5 RID: 4789
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _excludeFromExport;

		// Token: 0x040012B6 RID: 4790
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _useEditorElementTypeOverride;

		// Token: 0x040012B7 RID: 4791
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private ControllerElementType _editorElementTypeOverride;
	}
}
